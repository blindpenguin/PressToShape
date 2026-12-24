using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The commands on mask groups (see <see cref="GroupShape.Mask"/>) for the selection, and the changes of their settings. Each success is one
/// history step. A command that cannot run has its <c>Can...</c> property false, a command that fails tells the user and changes nothing.
/// </summary>
internal sealed class MaskEditor
{
    private readonly EditorState _state;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<Guid> _newId;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="messages">Shows the message when a command did nothing.</param>
    /// <param name="localizer">Translates the messages.</param>
    /// <param name="idSource">Creates the ids of new shapes. Defaults to new GUIDs, tests pass their own.</param>
    public MaskEditor(EditorState state, IMessageDialogs messages, ILocalizer localizer, Func<Guid>? idSource = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _newId = idSource ?? Guid.NewGuid;
    }

    /// <summary>Whether the selection can become a new mask group.</summary>
    public bool CanMake => CanStart && _state.SelectedShapeIds.Length >= 2
        && MaskOperations.Make(_state.Document, _state.SelectedShapeIds, MaskType.Clipping, Guid.NewGuid()).Succeeded;

    /// <summary>Whether the selection is one mask group and one or more shapes that can become its content.</summary>
    public bool CanAdd => CanStart && AddPlan() is { } plan && MaskOperations.Add(_state.Document, plan.Masked, plan.Others).Succeeded;

    /// <summary>Whether every selected shape is content that can be taken out of its mask group.</summary>
    public bool CanRemove => CanStart && _state.HasSelection && RemoveAll(_state.Document, _state.SelectedShapeIds).Succeeded;

    /// <summary>Whether one mask group that is shown and not locked is selected.</summary>
    public bool CanChange => CanStart && Selected is not null;

    /// <summary>The one selected mask group that is shown and not locked, or <c>null</c>.</summary>
    public GroupShape? Selected =>
        _state.SelectedShapeIds.Length == 1
        && _state.Document.FindShape(_state.SelectedShapeIds[0]) is { Shape: GroupShape { Mask: not null } masked, IsEffectivelyVisible: true, IsEffectivelyLocked: false }
            ? masked
            : null;

    private bool CanStart => !_state.IsDragInProgress && _state.TextEdit is null;

    /// <summary>
    /// Replaces the selected shapes with a mask group, whose mask is the topmost one, or with a clip group
    /// (<see cref="MaskType.Base"/>), whose base is the bottommost one.
    /// </summary>
    public Task MakeAsync(MaskType type) =>
        CanMake
            ? ApplyAsync(MaskOperations.Make(_state.Document, _state.SelectedShapeIds, type, _newId()), type == MaskType.Base ? HistoryStepType.MakeClipGroup : HistoryStepType.MakeMask)
            : Task.CompletedTask;

    /// <summary>Moves the selected shapes into the selected mask group.</summary>
    public Task AddAsync() =>
        CanAdd && AddPlan() is { } plan
            ? ApplyAsync(MaskOperations.Add(_state.Document, plan.Masked, plan.Others), HistoryStepType.AddToMask)
            : Task.CompletedTask;

    /// <summary>Moves the selected content out of its mask group. It stays selected.</summary>
    public Task RemoveAsync()
    {
        if (!CanRemove)
        {
            return Task.CompletedTask;
        }

        var result = RemoveAll(_state.Document, _state.SelectedShapeIds);
        _state.LeaveAllGroups();
        return ApplyAsync(result, HistoryStepType.RemoveFromMask);
    }

    /// <summary>Replaces the selected mask group with its content and its mask.</summary>
    public Task ReleaseAsync() =>
        CanChange && Selected is { } masked
            ? ApplyAsync(MaskOperations.Release(_state.Document, masked.Id), HistoryStepType.ReleaseMask)
            : Task.CompletedTask;

    /// <summary>Changes the settings of the selected mask group as one step.</summary>
    /// <returns>Whether the change could be made.</returns>
    public bool Change(Func<MaskSettings, MaskSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        if (!CanChange || Selected is not { Mask: { } settings } masked)
        {
            return false;
        }

        var result = MaskOperations.SetSettings(_state.Document, masked.Id, change(settings));
        if (!result.Succeeded)
        {
            return false;
        }

        _state.Edit(HistoryStepType.ChangeMask, _ => result.Document!);
        return true;
    }

    // Each shape lands directly above its group, so the topmost one goes first and they keep their order.
    private static PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids)
    {
        var current = document;
        foreach (var id in ids.OrderByDescending(id => IndexInParent(document, id)))
        {
            var result = MaskOperations.Remove(current, id);
            if (!result.Succeeded)
            {
                return result;
            }

            current = result.Document!;
        }

        return PathOperationResult.Success(current, ids);
    }

    private static int IndexInParent(Document document, Guid id) =>
        document.FindShape(id) is { Parent: { } parent } found ? parent.Children.IndexOf(found.Shape) : -1;

    private async Task ApplyAsync(PathOperationResult result, HistoryStepType step)
    {
        if (result.Succeeded)
        {
            _state.Edit(step, _ => result.Document!);
            _state.SetSelection(result.NewShapeIds);

            // Selected shapes that moved inside opened the mask group. It starts closed.
            if (step is HistoryStepType.MakeMask or HistoryStepType.MakeClipGroup or HistoryStepType.AddToMask
                && _state.EnteredGroupId is { } entered && result.NewShapeIds.Contains(entered))
            {
                _state.LeaveGroup();
            }

            return;
        }

        await _messages.ShowErrorAsync(_localizer.T("The operation could not be done.")).ConfigureAwait(true);
    }

    private (Guid Masked, IReadOnlyList<Guid> Others)? AddPlan()
    {
        var masks = _state.SelectedShapeIds.Where(id => _state.Document.FindShape(id)?.Shape is GroupShape { Mask: not null }).ToList();
        return masks.Count == 1 && _state.SelectedShapeIds.Length >= 2
            ? (masks[0], _state.SelectedShapeIds.Where(id => id != masks[0]).ToImmutableArray())
            : null;
    }
}
