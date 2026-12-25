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
/// The path operations on the selection: the boolean operations, Combine and Break Apart. Each success is one history step and the new
/// shapes become the selection. A result that is empty or an operation that fails changes nothing and tells the user why. A command that
/// cannot run has its <c>Can...</c> property false.
/// </summary>
internal sealed class PathEditor
{
    // A path with more nodes than this has its stroke outlined off the UI thread.
    private const int StrokeNodeLimit = 500;

    private readonly EditorState _state;
    private readonly CommandRunner _runner;
    private readonly Func<Guid> _newId;
    private readonly int _backgroundNodeLimit;
    private readonly ITextOutliner? _textOutliner;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="messages">Shows the message when an operation did nothing.</param>
    /// <param name="localizer">Translates the messages.</param>
    /// <param name="idSource">Creates the ids of new shapes. Defaults to new GUIDs, tests pass their own.</param>
    /// <param name="backgroundNodeLimit">The total node count of the operands above which a boolean operation runs off the UI thread. Defaults to <see cref="BooleanEngine.BackgroundNodeLimit"/>.</param>
    /// <param name="background">Runs the work off the UI thread. Defaults to <see cref="Task.Run(Func{PathOperationResult})"/>, tests pass their own to control when the work ends.</param>
    /// <param name="textOutliner">Gives the glyph contours of texts. Without one texts cannot be converted.</param>
    public PathEditor(
        EditorState state,
        IMessageDialogs messages,
        ILocalizer localizer,
        Func<Guid>? idSource = null,
        int backgroundNodeLimit = BooleanEngine.BackgroundNodeLimit,
        Func<Func<PathOperationResult>, Task<PathOperationResult>>? background = null,
        ITextOutliner? textOutliner = null)
    {
        _textOutliner = textOutliner;
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _newId = idSource ?? Guid.NewGuid;
        _backgroundNodeLimit = backgroundNodeLimit;
        _runner = new CommandRunner(state, messages, localizer, background);
    }

    /// <summary>Raised when <see cref="IsBusy"/> changes.</summary>
    public event EventHandler? BusyChanged
    {
        add => _runner.BusyChanged += value;
        remove => _runner.BusyChanged -= value;
    }

    /// <summary>
    /// Whether a boolean operation is running off the UI thread. While it is, the path commands cannot run, and neither can undo, redo and the
    /// other edits that wait for a drag to end (the editor state counts it as a drag in progress).
    /// </summary>
    public bool IsBusy => _runner.IsBusy;

    /// <summary>Whether at least two rectangles, ellipses or closed paths that are shown and not locked are selected, and nothing else. False while busy or while a drag is going on.</summary>
    public bool CanBoolean => CanStart && Selected() is { Count: >= 2 } selected && selected.All(location => IsOperand(location) && IsClosedOutline(location.Shape));

    /// <summary>Whether at least two rectangles, ellipses or paths (open ones too) that are shown and not locked are selected, and nothing else.</summary>
    public bool CanCombine => CanStart && Selected() is { Count: >= 2 } selected && selected.All(location => IsOperand(location) && ToPathOrNull(location.Shape) is not null);

    /// <summary>Whether a path with several sub-paths that is shown and not locked is selected.</summary>
    public bool CanBreakApart => CanStart && Selected().Any(location => IsOperand(location) && location.Shape is PathShape { SubPaths.Length: > 1 });

    /// <summary>
    /// Whether a rectangle, an ellipse or a text is selected, also inside a selected group, that is shown and not locked. False while busy or
    /// while a drag is going on.
    /// </summary>
    public bool CanConvert => CanStart && (PathShapeOperations.ConvertibleShapeIds(_state.Document, _state.SelectedShapeIds).Count > 0 || HasTextToConvert());

    /// <summary>
    /// Whether a text is selected, also inside a selected group, that is shown, not locked and not empty. False while busy or while a drag is
    /// going on, and without an outliner. Whether the font gives outlines is only found out when the text is converted, because asking for
    /// the outlines of every selected text each time the selection changes would be slow.
    /// </summary>
    public bool CanConvertText => CanStart && HasTextToConvert();

    /// <summary>
    /// Whether a rectangle, ellipse or path with a drawn stroke is selected, also inside a selected group, that is shown and not locked.
    /// False while busy or while a drag is going on.
    /// </summary>
    public bool CanStrokeToPath => CanStart && PathShapeOperations.StrokedShapeIds(_state.Document, _state.SelectedShapeIds).Count > 0;

    /// <summary>Turns the strokes of the selection into filled paths, as one step, and selects the results.</summary>
    public async Task StrokeToPathAsync()
    {
        if (!CanStrokeToPath)
        {
            return;
        }

        var document = _state.Document;
        var ids = _state.SelectedShapeIds.ToList();

        // Dashes can make a long line into very many pieces, however few nodes it has.
        var background = PathShapeOperations.StrokedShapeIds(document, ids)
            .Select(id => document.FindShape(id)!.Shape)
            .Any(shape => shape.Appearance.Dash.Type != StrokeDashType.Solid || shape is PathShape { NodeCount: > StrokeNodeLimit });
        await _runner.RunAsync(document, () => PathShapeOperations.StrokeToPath(document, ids, _newId), HistoryStepType.StrokeToPath, background)
            .ConfigureAwait(true);
    }

    /// <summary>Converts the selected texts to paths, as one step. The selection stays.</summary>
    public void ConvertTextToPath()
    {
        if (!CanConvertText || _textOutliner is not { } outliner)
        {
            return;
        }

        var ids = _state.SelectedShapeIds;
        _state.Edit(HistoryStepType.ConvertTextToPath, document => TextOperations.ConvertToOutlines(document, ids, outliner));
    }

    private bool HasTextToConvert() =>
        _textOutliner is not null
        && SelectionQueries.SelectedLeaves(_state.Document, _state.SelectedShapeIds).OfType<TextShape>().Any(text =>
            text.Text.Trim().Length > 0 && _state.Document.FindShape(text.Id) is { IsEffectivelyVisible: true, IsEffectivelyLocked: false });

    /// <summary>Whether a path is selected, also inside a selected group, that is shown and not locked. False while busy or while a drag is going on.</summary>
    public bool CanReverse => CanStart && PathShapeOperations.ReversibleShapeIds(_state.Document, _state.SelectedShapeIds).Count > 0;

    /// <summary>Converts the selected rectangles, ellipses and texts to paths, as one step. The selection stays.</summary>
    public void ConvertToPath()
    {
        if (!CanConvert)
        {
            return;
        }

        var ids = _state.SelectedShapeIds;
        var hasShapes = PathShapeOperations.ConvertibleShapeIds(_state.Document, ids).Count > 0;
        var step = hasShapes ? HistoryStepType.ConvertToPath : HistoryStepType.ConvertTextToPath;
        _state.Edit(step, document =>
        {
            var converted = PathShapeOperations.ConvertToPaths(document, ids);
            return _textOutliner is { } outliner ? TextOperations.ConvertToOutlines(converted, ids, outliner) : converted;
        });
    }

    /// <summary>Reverses the direction of the selected paths, as one step. The selection stays.</summary>
    public void ReverseDirection()
    {
        if (!CanReverse)
        {
            return;
        }

        var ids = _state.SelectedShapeIds;
        _state.Edit(HistoryStepType.ReverseDirection, document => PathShapeOperations.ReverseDirections(document, ids));
    }

    /// <summary>Combines the selected shapes with the operation into one path, as one step.</summary>
    public async Task BooleanAsync(PathOperationType type)
    {
        if (!CanBoolean)
        {
            return;
        }

        var document = _state.Document;
        var ids = _state.SelectedShapeIds;
        var id = _newId();
        var nodes = Selected().Sum(location => ToPathOrNull(location.Shape)?.NodeCount ?? 0);
        await _runner.RunAsync(document, () => PathShapeOperations.Boolean(document, ids, type, id), StepOf(type), nodes > _backgroundNodeLimit).ConfigureAwait(true);
    }

    /// <summary>Joins the selected shapes into one compound path, as one step.</summary>
    public async Task CombineAsync()
    {
        if (!CanCombine)
        {
            return;
        }

        var document = _state.Document;
        var ids = _state.SelectedShapeIds;
        var id = _newId();
        await _runner.RunAsync(document, () => PathShapeOperations.Combine(document, ids, id), HistoryStepType.Combine).ConfigureAwait(true);
    }

    /// <summary>Splits every selected compound path into one path for each sub-path, as one step.</summary>
    public async Task BreakApartAsync()
    {
        if (!CanBreakApart)
        {
            return;
        }

        var start = _state.Document;
        var targets = Selected().Where(location => IsOperand(location) && location.Shape is PathShape { SubPaths.Length: > 1 }).Select(location => location.Shape.Id).ToList();
        await _runner.RunAsync(
            start,
            () =>
            {
                var document = start;
                var created = new List<Guid>();
                foreach (var target in targets)
                {
                    var result = PathShapeOperations.BreakApart(document, target, _newId);
                    if (!result.Succeeded)
                    {
                        return result;
                    }

                    document = result.Document!;
                    created.AddRange(result.NewShapeIds);
                }

                return PathOperationResult.Success(document, created);
            },
            HistoryStepType.BreakApart).ConfigureAwait(true);
    }

    private bool CanStart => !IsBusy && !_state.IsDragInProgress;

    private List<ShapeLocation> Selected() =>
        _state.SelectedShapeIds.Select(id => _state.Document.FindShape(id)).OfType<ShapeLocation>().ToList();

    // Shown and not locked, counting the layer and the groups around the shape. A group is not an operand.
    private static bool IsUsable(ShapeLocation location) =>
        location.Shape is not GroupShape && location.IsEffectivelyVisible && !location.IsEffectivelyLocked;

    // A mask keeps its place and its role, so it takes no part in an operation that replaces shapes.
    private bool IsOperand(ShapeLocation location) => IsUsable(location) && !_state.Document.IsMaskObject(location.Shape.Id);

    private static PathShape? ToPathOrNull(Shape shape) => shape as PathShape ?? ShapeConversion.ToPath(shape);

    private static bool IsClosedOutline(Shape shape) => ToPathOrNull(shape) is { } path && path.SubPaths.All(subPath => subPath.IsClosed);

    private static HistoryStepType StepOf(PathOperationType type) => type switch
    {
        PathOperationType.Union => HistoryStepType.Union,
        PathOperationType.Difference => HistoryStepType.Difference,
        PathOperationType.Intersection => HistoryStepType.Intersection,
        PathOperationType.Exclusion => HistoryStepType.Exclusion,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };
}
