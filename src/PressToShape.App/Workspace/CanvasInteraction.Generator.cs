using System;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The drag of a layout handle of the one selected generator (Select tool). Every move is computed from the settings at the press, and the
// release records one history step.
internal sealed partial class CanvasInteraction
{
    private GroupShape? _generatorStart;
    private GeneratorHandleType _generatorHandle;

    // The way the pointer has gone around the center since the press, added up move by move, so it can be more than half a turn.
    private double _generatorTurned;
    private (double X, double Y) _generatorPointer;

    /// <summary>Whether a layout handle of a generator is being dragged.</summary>
    public bool IsGeneratorDragging => _drag == DragType.Generator;

    /// <summary>The layout handle being dragged, or <c>null</c>.</summary>
    public GeneratorHandleType? DraggedGeneratorHandle => IsGeneratorDragging ? _generatorHandle : null;

    /// <summary>The layout handle under the pointer while nothing is dragged, or <c>null</c>.</summary>
    public GeneratorHandleType? HoverGenerator(double x, double y) =>
        !IsDragging && _state.ActiveTool == Tool.Select && _state.EditedCopy == CopyEndType.None && SelectedGenerator() is { } generator
            ? GeneratorHandles.Hit(generator, x, y, _state.ZoomPercent, layout: HandleLayout)
            : null;

    // A press closer than this to where it is released is a click, in screen pixels.
    private const double MarkerClickPixels = 4;

    private CopyHandleType _copyHandle;

    // The marker the press was on, which opens its copy if the press stays a click, and whether the press closed an open copy.
    private CopyEndType _pressedMarker;
    private CopyEndType _closedCopy;

    /// <summary>Whether a handle of the first or last copy is being dragged.</summary>
    public bool IsCopyDragging => _drag == DragType.CopyHandle;

    public CopyHandleType? DraggedCopyHandle => IsCopyDragging ? _copyHandle : null;

    /// <summary>The handle of the open copy under the pointer while nothing is dragged, or <c>null</c>.</summary>
    public CopyHandle? HoverCopyHandle(double x, double y) =>
        !IsDragging && _state.ActiveTool == Tool.Select && SelectedGenerator() is { } generator
            ? GeneratorCopyHandles.Hit(generator, _state.EditedCopy, x, y, _state.ZoomPercent)
            : null;

    /// <summary>The marker under the pointer while nothing is dragged.</summary>
    public CopyEndType HoverMarker(double x, double y) =>
        !IsDragging && _state.ActiveTool == Tool.Select && SelectedGenerator() is { } generator
            ? GeneratorCopyHandles.MarkerAt(generator, x, y, _state.ZoomPercent)
            : CopyEndType.None;

    // A press with the Select tool: first the handles of an open copy, then those of the layout, then shapes and resize handles.
    private void PressWithSelectToolOnGenerator(double x, double y, bool shift, InputPointerType inputType)
    {
        var grab = inputType == InputPointerType.Touch ? TouchGrabSize : SelectionGeometry.GrabSize;
        if (TryBeginMirrorDrag(x, y, inputType))
        {
            return;
        }

        var closed = _state.EditedCopy;
        if (closed != CopyEndType.None && TryBeginCopyDrag(x, y, inputType))
        {
            return;
        }

        // Any other press closes the open copy. Its generator's handles were hidden, so none of them is pressed.
        _state.EditedCopy = CopyEndType.None;
        _closedCopy = closed;
        if (closed == CopyEndType.None && (TryBeginRadiusDrag(x, y, inputType) || TryBeginGeneratorDrag(x, y, inputType)))
        {
            return;
        }

        _pressedMarker = !shift && SelectedGenerator() is { } generator
            ? GeneratorCopyHandles.MarkerAt(generator, x, y, _state.ZoomPercent, inputType == InputPointerType.Touch ? RadiusHandles.TouchGrabSize : RadiusHandles.GrabSize)
            : CopyEndType.None;
        PressWithSelectTool(x, y, shift, grab, withHandles: closed == CopyEndType.None);
    }

    private bool TryBeginCopyDrag(double x, double y, InputPointerType inputType)
    {
        var grab = inputType == InputPointerType.Touch ? RadiusHandles.TouchGrabSize : RadiusHandles.GrabSize;
        if (SelectedGenerator() is not { } generator
            || GeneratorCopyHandles.Hit(generator, _state.EditedCopy, x, y, _state.ZoomPercent, grab) is not { } handle)
        {
            return false;
        }

        _startDocument = _state.Document;
        _generatorStart = generator;
        _copyHandle = handle.Type;
        (_generatorTurned, _generatorPointer) = (0, (x, y));
        BeginDrag(DragType.CopyHandle, x, y);
        return true;
    }

    private void ShowCopyDrag(double x, double y)
    {
        if (_startDocument is null || _generatorStart is null)
        {
            return;
        }

        var end = _state.EditedCopy;
        _generatorTurned += GeneratorCopyHandles.TurnAround(_generatorStart, end, _generatorPointer.X, _generatorPointer.Y, x, y);
        _generatorPointer = (x, y);

        var settings = GeneratorCopyHandles.Drag(_generatorStart, end, _copyHandle, _startX, _startY, x, y, _state.ZoomPercent, _generatorTurned);
        if ((x, y) == (_startX, _startY) || settings.Equals(_generatorStart.Generator))
        {
            _state.Preview(_startDocument);
        }
        else if (GeneratorOperations.SetSettings(_startDocument, _generatorStart.Id, settings) is { Succeeded: true, Document: { } document })
        {
            _state.Preview(document);
        }
    }

    // A click on a marker, or a click that closed a copy, moves nothing. A click on a marker opens its copy, or closes it if it was open.
    private bool TryEndAsCopyClick(double x, double y)
    {
        var scale = _state.ZoomPercent / 100;
        if ((_pressedMarker == CopyEndType.None && _closedCopy == CopyEndType.None)
            || Math.Abs(x - _startX) * scale > MarkerClickPixels || Math.Abs(y - _startY) * scale > MarkerClickPixels
            || _startDocument is not { } original)
        {
            return false;
        }

        _state.Preview(original);
        var open = _pressedMarker == _closedCopy ? CopyEndType.None : _pressedMarker;
        EndDrag();
        _state.EditedCopy = open;
        return true;
    }

    /// <summary>The one selected generator that can be edited, or <c>null</c>.</summary>
    public GroupShape? SelectedGenerator() =>
        SelectionQueries.SelectedSelectable(_state.Document, _state.SelectedShapeIds) is [GroupShape { Generator: not null } generator] ? generator : null;

    // Starts the drag if the press hits a layout handle. They are tested before the resize handles and the shapes. Returns false when
    // nothing was hit, and the caller goes on with its own press.
    private bool TryBeginGeneratorDrag(double x, double y, InputPointerType inputType)
    {
        if (SelectedGenerator() is not { } generator)
        {
            return false;
        }

        var grab = inputType == InputPointerType.Touch ? RadiusHandles.TouchGrabSize : RadiusHandles.GrabSize;
        if (GeneratorHandles.Hit(generator, x, y, _state.ZoomPercent, grab, HandleLayout) is not { } handle)
        {
            return false;
        }

        _startDocument = _state.Document;
        _generatorStart = generator;
        _generatorHandle = handle;
        (_generatorTurned, _generatorPointer) = (0, (x, y));
        BeginDrag(DragType.Generator, x, y);
        return true;
    }

    private void ShowGeneratorDrag(double x, double y)
    {
        if (_startDocument is null || _generatorStart is null)
        {
            return;
        }

        _generatorTurned += GeneratorHandles.TurnBetween(_generatorStart.Generator!, _generatorPointer.X, _generatorPointer.Y, x, y);
        _generatorPointer = (x, y);

        // A press without a move leaves the document as it was, without rounding noise.
        if (x == _startX && y == _startY)
        {
            _state.Preview(_startDocument);
            return;
        }

        var settings = GeneratorHandles.Drag(_generatorStart, _generatorHandle, _startX, _startY, x, y, _state.ZoomPercent, _generatorTurned);
        if (GeneratorOperations.SetSettings(_startDocument, _generatorStart.Id, settings) is { Succeeded: true, Document: { } document })
        {
            _state.Preview(document);
        }
    }
}
