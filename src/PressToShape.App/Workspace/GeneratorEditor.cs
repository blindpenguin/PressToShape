using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The commands on generators (see <see cref="GroupShape.Generator"/>) for the selection, and the changes of their settings. Each success
/// is one history step. A command that cannot run has its <c>Can...</c> property false, a command that fails tells the user and changes
/// nothing. A drag of a setting shows every value with <see cref="Preview"/> and records one step with <see cref="Commit"/>.
/// </summary>
internal sealed class GeneratorEditor
{
    private readonly EditorState _state;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<Guid> _newId;
    private readonly Func<int> _newSeed;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="messages">Shows the message when a command did nothing.</param>
    /// <param name="localizer">Translates the messages.</param>
    /// <param name="idSource">Creates the ids of new shapes. Defaults to new GUIDs, tests pass their own.</param>
    /// <param name="seedSource">Creates the seeds. Defaults to random numbers, tests pass their own.</param>
    public GeneratorEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null, Func<int>? seedSource = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _newId = idSource ?? Guid.NewGuid;
        _newSeed = seedSource ?? (() => Random.Shared.Next());
    }

    /// <summary>Whether the selection can become the sources of a new generator.</summary>
    public bool CanMake => CanStart && _state.HasSelection
        && GeneratorOperations.Make(_state.Document, _state.SelectedShapeIds, Guid.NewGuid(), 0).Succeeded;

    /// <summary>Whether the selection is one generator and one or more shapes that can become its sources.</summary>
    public bool CanAdd => CanStart && AddPlan() is { } plan && GeneratorOperations.Add(_state.Document, plan.Generator, plan.Others).Succeeded;

    /// <summary>Whether every selected shape is a source that can be taken out of its generator.</summary>
    public bool CanRemove => CanStart && _state.HasSelection && RemoveAll(_state.Document, _state.SelectedShapeIds).Succeeded;

    /// <summary>Whether one generator that is shown and not locked is selected, so it can be shuffled, expanded, released and changed.</summary>
    public bool CanChange => CanStart && Selected is not null;

    /// <summary>The one selected generator that is shown and not locked, or <c>null</c>.</summary>
    public GroupShape? Selected =>
        _state.SelectedShapeIds.Length == 1
        && _state.Document.FindShape(_state.SelectedShapeIds[0]) is { Shape: GroupShape { Generator: not null } generator, IsEffectivelyVisible: true, IsEffectivelyLocked: false }
            ? generator
            : null;

    private bool CanStart => !_state.IsDragInProgress && _state.TextEdit is null;

    /// <summary>Replaces the selected shapes with a generator.</summary>
    public Task MakeAsync()
    {
        if (!CanMake)
        {
            return Task.CompletedTask;
        }

        return ApplyAsync(GeneratorOperations.Make(_state.Document, _state.SelectedShapeIds, _newId(), _newSeed()), HistoryStepType.MakeGenerator);
    }

    /// <summary>Moves the selected shapes into the selected generator.</summary>
    public Task AddAsync() =>
        CanAdd && AddPlan() is { } plan
            ? ApplyAsync(GeneratorOperations.Add(_state.Document, plan.Generator, plan.Others), HistoryStepType.AddToGenerator)
            : Task.CompletedTask;

    /// <summary>Moves the selected sources out of their generators. They stay selected.</summary>
    public Task RemoveAsync()
    {
        if (!CanRemove)
        {
            return Task.CompletedTask;
        }

        var result = RemoveAll(_state.Document, _state.SelectedShapeIds);
        LeaveGeneratorIfEntered();
        return ApplyAsync(result, HistoryStepType.RemoveFromGenerator);
    }

    /// <summary>Gives the selected generator a new seed.</summary>
    public Task ShuffleAsync() =>
        CanChange && Selected is { } generator
            ? ApplyAsync(GeneratorOperations.Shuffle(_state.Document, generator.Id, _newSeed()), HistoryStepType.ShuffleGenerator)
            : Task.CompletedTask;

    /// <summary>Replaces the selected generator with a group of its copies.</summary>
    public Task ExpandAsync() =>
        CanChange && Selected is { } generator
            ? ApplyAsync(GeneratorOperations.Expand(_state.Document, generator.Id, _newId), HistoryStepType.ExpandGenerator)
            : Task.CompletedTask;

    /// <summary>Replaces the selected generator with its sources.</summary>
    public Task ReleaseAsync() =>
        CanChange && Selected is { } generator
            ? ApplyAsync(GeneratorOperations.Release(_state.Document, generator.Id), HistoryStepType.ReleaseGenerator)
            : Task.CompletedTask;

    /// <summary>Changes the settings of the selected generator as one step.</summary>
    /// <returns>Whether the change could be made.</returns>
    public bool Change(Func<GeneratorSettings, GeneratorSettings> change)
    {
        if (!Preview(change))
        {
            return false;
        }

        Commit();
        return true;
    }

    /// <summary>
    /// Shows the changed settings of the selected generator without a history step, during a drag. A value that the settings do not accept
    /// changes nothing.
    /// </summary>
    /// <returns>Whether the change could be shown.</returns>
    public bool Preview(Func<GeneratorSettings, GeneratorSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        if (Selected is not { Generator: { } settings } generator)
        {
            return false;
        }

        try
        {
            var result = GeneratorOperations.SetSettings(_state.Document, generator.Id, change(settings));
            if (!result.Succeeded)
            {
                return false;
            }

            _state.Preview(result.Document!);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>Records what <see cref="Preview"/> showed as one step.</summary>
    public void Commit() => _state.Commit(HistoryStepType.ChangeGenerator);

    private static PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids)
    {
        var current = document;
        foreach (var id in ids)
        {
            var result = GeneratorOperations.Remove(current, id);
            if (!result.Succeeded)
            {
                return result;
            }

            current = result.Document!;
        }

        return PathOperationResult.Success(current, ids);
    }

    private async Task ApplyAsync(PathOperationResult result, HistoryStepType step)
    {
        if (result.Succeeded)
        {
            _state.Edit(step, _ => result.Document!);
            _state.SetSelection(result.NewShapeIds);

            // The sources were selected while they moved inside, which opened the new generator. It starts closed.
            if (step == HistoryStepType.MakeGenerator && _state.EnteredGroupId is { } entered && result.NewShapeIds.Contains(entered))
            {
                _state.LeaveGroup();
            }

            return;
        }

        var text = result.Failure == PathOperationFailure.Empty
            ? _localizer.T("The operation left nothing, so nothing was changed.")
            : _localizer.T("The operation could not be done.");
        await _messages.ShowErrorAsync(text).ConfigureAwait(true);
    }

    // The sources that are taken out land beside the entered generator, so it is left. Its parent group is entered if it has one.
    private void LeaveGeneratorIfEntered()
    {
        if (_state.EnteredGroupId is not { } entered
            || _state.Document.FindShape(entered) is not { Shape: GroupShape { Generator: not null } } location)
        {
            return;
        }

        _state.LeaveAllGroups();
        if (location.Parent is { } parent)
        {
            _state.EnterGroup(parent.Id);
        }
    }

    private (Guid Generator, IReadOnlyList<Guid> Others)? AddPlan()
    {
        var generators = _state.SelectedShapeIds.Where(id => _state.Document.FindShape(id)?.Shape is GroupShape { Generator: not null }).ToList();
        return generators.Count == 1 && _state.SelectedShapeIds.Length >= 2
            ? (generators[0], _state.SelectedShapeIds.Where(id => id != generators[0]).ToImmutableArray())
            : null;
    }
}
