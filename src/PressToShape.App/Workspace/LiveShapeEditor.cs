using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The commands on live shapes (see <see cref="GroupShape.IsLive"/>) for the selection: make one, add to it, take children out, expand it into a
/// path, release it into its children and change the mode of a child. Each success is one history step and sets the selection. A command that
/// cannot run has its <c>Can...</c> property false, a command that fails tells the user and changes nothing.
/// </summary>
internal sealed class LiveShapeEditor
{
    private readonly EditorState _state;
    private readonly CommandRunner _runner;
    private readonly Func<Guid> _newId;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="messages">Shows the message when a command did nothing.</param>
    /// <param name="localizer">Translates the messages.</param>
    /// <param name="idSource">Creates the id of a new live shape. Defaults to new GUIDs, tests pass their own.</param>
    /// <param name="background">Runs the work of Expand for a large live shape off the UI thread. Defaults to <see cref="Task.Run(Func{PathOperationResult})"/>.</param>
    public LiveShapeEditor(
        EditorState state,
        IMessageDialogs messages,
        ILocalizer localizer,
        Func<Guid>? idSource = null,
        Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _newId = idSource ?? Guid.NewGuid;
        _runner = new CommandRunner(state, messages, localizer, background);
    }

    /// <summary>Raised when <see cref="IsBusy"/> changes.</summary>
    public event EventHandler? BusyChanged
    {
        add => _runner.BusyChanged += value;
        remove => _runner.BusyChanged -= value;
    }

    /// <summary>
    /// Whether Expand is computing a large live shape off the UI thread. The editor state counts that as a drag in progress, which keeps
    /// undo, redo and the commands that edit from running meanwhile.
    /// </summary>
    public bool IsBusy => _runner.IsBusy;

    /// <summary>Whether the selection is two or more rectangles, ellipses or closed paths that can become the children of a new live shape.</summary>
    public bool CanMake => CanStart && _state.SelectedShapeIds.Length >= 2 && LiveShapeOperations.Make(_state.Document, _state.SelectedShapeIds, PathOperationType.Union, Guid.NewGuid()).Succeeded;

    /// <summary>Whether the selection is one live shape and one or more shapes that can become its children.</summary>
    public bool CanAdd => CanStart && AddPlan() is { } plan && LiveShapeOperations.Add(_state.Document, plan.Container, plan.Others, PathOperationType.Union).Succeeded;

    /// <summary>Whether every selected shape is a child of a live shape that can be taken out.</summary>
    public bool CanRemove => CanStart && _state.HasSelection && RemoveAll(_state.Document, _state.SelectedShapeIds).Succeeded;

    /// <summary>Whether one live shape that is shown and not locked is selected.</summary>
    public bool CanExpand => CanStart && SelectedLive() is { } live && Usable(live);

    /// <summary>Whether one live shape that is shown and not locked is selected.</summary>
    public bool CanRelease => CanExpand;

    /// <summary>Whether a selected shape is a child of a live shape that is shown and not locked, so its mode can change.</summary>
    public bool CanSetOperation => CanStart && SelectedChildren().Count > 0;

    /// <summary>Replaces the selected shapes with a live shape. The bottom one is the bottom child, the others get the operation.</summary>
    /// <param name="operation">The mode of every child above the bottom one.</param>
    public async Task MakeAsync(PathOperationType operation)
    {
        if (!CanMake)
        {
            return;
        }

        var document = _state.Document;
        var ids = _state.SelectedShapeIds;
        var id = _newId();
        await _runner.RunAsync(document, () => LiveShapeOperations.Make(document, ids, operation, id), HistoryStepType.MakeLiveShape).ConfigureAwait(true);
    }

    /// <summary>Moves the selected shapes into the selected live shape as its top children with the operation.</summary>
    /// <param name="operation">The mode of the added children.</param>
    public async Task AddAsync(PathOperationType operation)
    {
        if (!CanAdd || AddPlan() is not { } plan)
        {
            return;
        }

        var document = _state.Document;
        await _runner.RunAsync(document, () => LiveShapeOperations.Add(document, plan.Container, plan.Others, operation), HistoryStepType.AddToLiveShape).ConfigureAwait(true);
    }

    /// <summary>Moves the selected children out of their live shapes, directly above them. The shapes stay selected.</summary>
    public async Task RemoveAsync()
    {
        if (!CanRemove)
        {
            return;
        }

        var document = _state.Document;
        var ids = _state.SelectedShapeIds;
        await _runner.RunAsync(
            document,
            () => RemoveAll(document, ids),
            HistoryStepType.RemoveFromLiveShape,
            // The children land beside the entered live shape, so it is left.
            beforeEdit: () => _state.LeaveEntered(group => group.IsLive)).ConfigureAwait(true);
    }

    /// <summary>Replaces the selected live shape by one path with its result. A large result is computed off the UI thread.</summary>
    public async Task ExpandAsync()
    {
        if (!CanExpand || SelectedLive() is not { } live)
        {
            return;
        }

        var document = _state.Document;
        await _runner.RunAsync(document, () => LiveShapeOperations.Expand(document, live.Id), HistoryStepType.ExpandLiveShape, background: LiveShapeGeometry.IsLarge(live)).ConfigureAwait(true);
    }

    /// <summary>Replaces the selected live shape by its children as separate shapes, which become the selection.</summary>
    public async Task ReleaseAsync()
    {
        if (!CanRelease || SelectedLive() is not { } live)
        {
            return;
        }

        var document = _state.Document;
        await _runner.RunAsync(document, () => LiveShapeOperations.Release(document, live.Id), HistoryStepType.ReleaseLiveShape).ConfigureAwait(true);
    }

    /// <summary>Sets the mode of the selected children of live shapes, as one step. The selection stays.</summary>
    /// <param name="operation">The new mode.</param>
    public async Task SetOperationAsync(PathOperationType operation)
    {
        if (!CanSetOperation)
        {
            return;
        }

        var document = _state.Document;
        var ids = SelectedChildren().Select(child => child.Id).ToList();
        await _runner.RunAsync(
            document,
            () =>
            {
                var current = document;
                foreach (var id in ids)
                {
                    var result = LiveShapeOperations.SetOperation(current, id, operation);
                    if (!result.Succeeded)
                    {
                        return result;
                    }

                    current = result.Document!;
                }

                return PathOperationResult.Success(current, ids);
            },
            HistoryStepType.ChangeLiveOperation).ConfigureAwait(true);
    }

    private static PathOperationResult RemoveAll(Document document, IReadOnlyList<Guid> ids) =>
        ContainerSelection.RemoveAll(document, ids, LiveShapeOperations.Remove);

    private bool CanStart => !IsBusy && !_state.IsDragInProgress;

    private (Guid Container, IReadOnlyList<Guid> Others)? AddPlan() => ContainerSelection.AddPlan(_state, group => group.IsLive);

    private GroupShape? SelectedLive() =>
        _state.SelectedShapeIds.Length == 1 && _state.Document.FindShape(_state.SelectedShapeIds[0]) is { Shape: GroupShape { IsLive: true } live } ? live : null;

    private bool Usable(GroupShape live) =>
        _state.Document.FindShape(live.Id) is { IsEffectivelyVisible: true, IsEffectivelyLocked: false };

    private List<Shape> SelectedShapes() =>
        _state.SelectedShapeIds.Select(id => _state.Document.FindShape(id)?.Shape).OfType<Shape>().ToList();

    private List<Shape> SelectedChildren() =>
        _state.SelectedShapeIds
            .Select(id => _state.Document.FindShape(id))
            .OfType<ShapeLocation>()
            .Where(location => location.Parent is { IsLive: true } && _state.Document.FindShape(location.Parent.Id) is { IsEffectivelyVisible: true, IsEffectivelyLocked: false })
            .Select(location => location.Shape)
            .ToList();
}
