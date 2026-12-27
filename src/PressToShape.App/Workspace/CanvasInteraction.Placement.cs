using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>
/// The lasso, and the floating picture it cuts out: a press on a handle resizes or turns it, a press inside moves it, and a press
/// outside places it.
/// </summary>
internal sealed partial class CanvasInteraction
{
    private readonly List<(double X, double Y)> _lasso = [];

    private FloatingSketch? _floatingAtPress;

    // The handle that is dragged, or null while the picture is moved.
    private HandleType? _floatingHandle;

    /// <summary>Whether a lasso outline or a floating picture is being dragged.</summary>
    public bool IsPlacementDragging => _drag is DragType.Lassoing or DragType.Placing;

    // Whether the press was for the floating picture. Outside of it the picture is placed.
    private bool PressOnPlacement(double x, double y)
    {
        if (_state.Placement is not { Floating: var floating })
        {
            return false;
        }

        var frame = SelectionGeometry.FrameOf([Box(floating)])!;
        var grabSize = _pressType == InputPointerType.Touch ? TouchGrabSize : SelectionGeometry.GrabSize;
        _floatingHandle = SelectionGeometry.HitHandle(frame, x, y, _state.ZoomPercent, grabSize, HandleLayout);
        var (dx, dy) = PointMath.Rotate(x - frame.CenterX, y - frame.CenterY, -frame.Rotation);
        if (_floatingHandle is null && (System.Math.Abs(dx) > frame.Width / 2 || System.Math.Abs(dy) > frame.Height / 2))
        {
            _state.PlaceAndContinue();

            // The lasso starts its next outline with this press. Other tools would leave a mark that was not meant.
            return _state.Placement is not null || _state.ActiveTool != Tool.Lasso;
        }

        _floatingAtPress = floating;
        BeginDrag(DragType.Placing, x, y);
        return true;
    }

    private void DragFloating(double x, double y, bool shift, bool alt)
    {
        if (_floatingAtPress is not { } start)
        {
            return;
        }

        if (_floatingHandle is not { } handle)
        {
            _state.MoveFloating(start with { X = start.X + x - _startX, Y = start.Y + y - _startY });
            return;
        }

        IReadOnlyList<Shape> box = [Box(start)];
        var frame = SelectionGeometry.FrameOf(box)!;
        var (directionX, directionY) = SelectionGeometry.Direction(handle);

        // As a picture: a corner keeps the proportions, unless Shift is held.
        var changed = (RectangleShape)(handle == HandleType.Rotate
            ? SelectionTransforms.Rotate(box, frame, _startX, _startY, x, y, shift)
            : SelectionTransforms.Resize(box, frame, handle, x, y, directionX != 0 && directionY != 0 ? !shift : shift, alt))[0];
        _state.MoveFloating(start with { X = changed.X, Y = changed.Y, Width = changed.Width, Height = changed.Height, Rotation = changed.Rotation });
    }

    // The floating picture as a shape, so that it is grabbed, resized and turned like one.
    internal static RectangleShape Box(FloatingSketch floating) =>
        new() { X = floating.X, Y = floating.Y, Width = floating.Width, Height = floating.Height, Rotation = floating.Rotation };

    private void PressWithLasso(double x, double y)
    {
        if (!_sketch.CanPaint)
        {
            return;
        }

        _lasso.Clear();
        _lasso.Add((x, y));
        BeginDrag(DragType.Lassoing, x, y);
    }

    private void DragLasso(double x, double y)
    {
        _lasso.Add((x, y));
        _state.LassoOutline = [.. _lasso];
    }

    private void ReleaseLasso()
    {
        IReadOnlyList<(double X, double Y)> outline = [.. _lasso];
        EndDrag();
        _sketch.Cut(outline);
    }
}
