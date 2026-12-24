using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Mirroring;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The commands on mirrors (see <see cref="GroupShape.Mirror"/>) for the selection, and the changes of their settings. Each success is one
/// history step. A command that cannot run has its <c>Can...</c> property false, a command that fails tells the user and changes nothing.
/// </summary>
internal sealed class MirrorEditor
{
    private readonly EditorState _state;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<Guid> _newId;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="messages">Shows the message when a command did nothing.</param>
    /// <param name="localizer">Translates the messages.</param>
    /// <param name="idSource">Creates the ids of new shapes. Defaults to new GUIDs, tests pass their own.</param>
    public MirrorEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _newId = idSource ?? Guid.NewGuid;
    }

    /// <summary>Whether the selection can become the sources of a new mirror.</summary>
    public bool CanMake => CanStart && _state.HasSelection && MirrorOperations.Make(_state.Document, _state.SelectedShapeIds, Guid.NewGuid()).Succeeded;

    /// <summary>Whether the selection is one mirror and one or more shapes that can become its sources.</summary>
    public bool CanAdd => CanStart && AddPlan() is { } plan && MirrorOperations.Add(_state.Document, plan.Mirror, plan.Others).Succeeded;

    /// <summary>Whether every selected shape is a source that can be taken out of its mirror.</summary>
    public bool CanRemove => CanStart && _state.HasSelection && RemoveAll(_state.Document, _state.SelectedShapeIds).Succeeded;

    /// <summary>Whether one mirror that is shown and not locked is selected.</summary>
    public bool CanChange => CanStart && Selected is not null;

    /// <summary>Whether the selected mirror has a second axis whose side can be swapped.</summary>
    public bool CanSwapSecond => CanChange && Selected?.Mirror?.SecondAxis == true;

    /// <summary>The one selected mirror that is shown and not locked, or <c>null</c>.</summary>
    public GroupShape? Selected =>
        _state.SelectedShapeIds.Length == 1
        && _state.Document.FindShape(_state.SelectedShapeIds[0]) is { Shape: GroupShape { Mirror: not null } mirror, IsEffectivelyVisible: true, IsEffectivelyLocked: false }
            ? mirror
            : null;

    private bool CanStart => !_state.IsDragInProgress && _state.TextEdit is null;

    /// <summary>Replaces the selected shapes with a mirror.</summary>
    public Task MakeAsync() =>
        CanMake ? ApplyAsync(MirrorOperations.Make(_state.Document, _state.SelectedShapeIds, _newId()), HistoryStepType.MakeMirror) : Task.CompletedTask;

    /// <summary>Moves the selected shapes into the selected mirror.</summary>
    public Task AddAsync() =>
        CanAdd && AddPlan() is { } plan
            ? ApplyAsync(MirrorOperations.Add(_state.Document, plan.Mirror, plan.Others), HistoryStepType.AddToMirror)
            : Task.CompletedTask;

    /// <summary>Moves the selected sources out of their mirrors. They stay selected.</summary>
    public Task RemoveAsync()
    {
        if (!CanRemove)
        {
            return Task.CompletedTask;
        }

        var result = RemoveAll(_state.Document, _state.SelectedShapeIds);
        _state.LeaveAllGroups();
        return ApplyAsync(result, HistoryStepType.RemoveFromMirror);
    }

    /// <summary>Replaces the selected mirror with a group of its result.</summary>
    public Task ExpandAsync() =>
        CanChange && Selected is { } mirror
            ? ApplyAsync(MirrorOperations.Expand(_state.Document, mirror.Id, _newId), HistoryStepType.ExpandMirror)
            : Task.CompletedTask;

    /// <summary>Replaces the selected mirror with its sources.</summary>
    public Task ReleaseAsync() =>
        CanChange && Selected is { } mirror
            ? ApplyAsync(MirrorOperations.Release(_state.Document, mirror.Id), HistoryStepType.ReleaseMirror)
            : Task.CompletedTask;

    /// <summary>Keeps the other side of the first (0) or the second (1) axis.</summary>
    public void SwapSide(int axis) => Change(settings => axis == 0
        ? settings with { Keep1 = Other(settings.Keep1) }
        : settings with { Keep2 = Other(settings.Keep2) });

    /// <summary>Changes the settings of the selected mirror as one step.</summary>
    /// <returns>Whether the change could be made.</returns>
    public bool Change(Func<MirrorSettings, MirrorSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        if (!CanChange || Selected is not { Mirror: { } settings } mirror)
        {
            return false;
        }

        try
        {
            var result = MirrorOperations.SetSettings(_state.Document, mirror.Id, WithSides(mirror, change(settings)));
            if (!result.Succeeded)
            {
                return false;
            }

            _state.Edit(HistoryStepType.ChangeMirror, _ => result.Document!);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>
    /// The new settings with the kept sides that follow from them. An axis that moves while nothing crosses it takes the larger side at its
    /// new place, so the side is chosen when a shape is first cut. A second axis that is switched on takes the larger side.
    /// </summary>
    public static MirrorSettings WithSides(GroupShape start, MirrorSettings changed)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(changed);
        var before = start.Mirror ?? throw new ArgumentException("The group is not a mirror.", nameof(start));

        MirrorSide Side(int index, MirrorSide current)
        {
            var was = MirrorAxis.Of(before, index);
            var now = MirrorAxis.Of(changed, index);
            var added = index == 1 && changed.SecondAxis && !before.SecondAxis;
            return added || (was != now && !MirrorGeometry.IsCrossed(start.Children, was))
                ? MirrorGeometry.LargerSide(start.Children, now)
                : current;
        }

        return changed with { Keep1 = Side(0, changed.Keep1), Keep2 = changed.SecondAxis ? Side(1, changed.Keep2) : changed.Keep2 };
    }

    private static MirrorSide Other(MirrorSide side) => side == MirrorSide.Positive ? MirrorSide.Negative : MirrorSide.Positive;

    private static PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids)
    {
        var current = document;
        foreach (var id in ids)
        {
            var result = MirrorOperations.Remove(current, id);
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

            // The sources were selected while they moved inside, which opened the new mirror. It starts closed.
            if (step == HistoryStepType.MakeMirror && _state.EnteredGroupId is { } entered && result.NewShapeIds.Contains(entered))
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

    private (Guid Mirror, IReadOnlyList<Guid> Others)? AddPlan()
    {
        var mirrors = _state.SelectedShapeIds.Where(id => _state.Document.FindShape(id)?.Shape is GroupShape { Mirror: not null }).ToList();
        return mirrors.Count == 1 && _state.SelectedShapeIds.Length >= 2
            ? (mirrors[0], _state.SelectedShapeIds.Where(id => id != mirrors[0]).ToImmutableArray())
            : null;
    }
}
