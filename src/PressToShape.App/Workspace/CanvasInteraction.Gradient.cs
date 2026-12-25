using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The Gradient tool: dragging a handle changes the gradient of one shape, dragging anywhere else sets that of all selected shapes. Every
// move is computed from the shapes at the press, and the release records one history step.
internal sealed partial class CanvasInteraction
{
    // How near a point of the box snaps and how near the line adds a stop, in screen pixels.
    private const double GradientSnapDistance = 8;
    private const double GradientLineDistance = 6;

    // The dragged handle, or null while a new line is drawn.
    private GradientHandle? _gradientHandle;
    private bool _gradientMoved;

    /// <summary>Whether a gradient handle or line is being dragged.</summary>
    public bool IsGradientDragging => _drag == DragType.Gradient;

    /// <summary>Whether a handle of one gradient is being dragged, not a new line.</summary>
    public bool IsGradientHandleDragging => IsGradientDragging && _gradientHandle is not null;

    /// <summary>Whether a press by a mouse here would take a gradient handle.</summary>
    public bool IsOverGradientHandle(double x, double y) =>
        !IsDragging && _state.ActiveTool == Tool.Gradient && GradientHandleAt(x, y, GradientHandles.GrabSize) is not null;

    // Later shapes are drawn on top, so their handles are tested first.
    private (Shape Shape, GradientHandle Handle)? GradientHandleAt(double x, double y, double grabSize)
    {
        var slot = _state.GradientSlot;
        foreach (var shape in GradientHandles.Shapes(_state.Document, _state.SelectedShapeIds, slot).Reverse())
        {
            if (GradientHandles.Hit(shape, (GradientPaint)GradientHandles.PaintOf(shape, slot)!, x, y, _state.ZoomPercent, grabSize) is { } handle)
            {
                return (shape, handle);
            }
        }

        return null;
    }

    private void PressWithGradientTool(double x, double y, InputPointerType inputType)
    {
        var grab = inputType == InputPointerType.Touch ? GradientHandles.TouchGrabSize : GradientHandles.GrabSize;
        _gradientHandle = null;
        _gradientMoved = false;

        if (GradientHandleAt(x, y, grab) is var (shape, handle))
        {
            _gradientHandle = handle;
            _grabOffsetX = handle.X - x;
            _grabOffsetY = handle.Y - y;
            if (handle.Stop >= 0)
            {
                SelectStop(shape.Id, handle.Stop);
            }

            BeginGradientDrag([shape], x, y);
            return;
        }

        if (!_state.HasSelection)
        {
            if (SelectableTargetAt(_state.Document, x, y) is not { } target)
            {
                return;
            }

            _state.SelectOnly(target.Id);
        }

        BeginGradientDrag(SelectionQueries.SelectedLeaves(_state.Document, _state.SelectedShapeIds), x, y);
    }

    private void BeginGradientDrag(IReadOnlyList<Shape> shapes, double x, double y)
    {
        _startShapes = shapes;
        _startDocument = _state.Document;
        BeginDrag(DragType.Gradient, x, y);
    }

    private void SelectStop(Guid shapeId, int stop)
    {
        _state.StopShapeId = shapeId;
        _state.SelectedStop = stop;
    }

    private void ShowGradientDrag(double x, double y, bool shift)
    {
        // A press that hardly moves is a click and changes nothing.
        _gradientMoved |= PointMath.Distance(_startX, _startY, x, y) * _state.ZoomPercent / 100 >= ClickPixels;
        if (!_gradientMoved)
        {
            return;
        }

        if (_gradientHandle is { } handle)
        {
            Show([Dragged(_startShapes[0], handle, x + _grabOffsetX, y + _grabOffsetY, shift)]);
            return;
        }

        var from = SnappedToBoxes(_startShapes, _startX, _startY);
        var to = shift ? LockedTo45(from, (x, y)) : SnappedToBoxes(_startShapes, x, y);
        if (from != to)
        {
            Show(_startShapes.Select(shape => WithLine(shape, _state.GradientSlot, from, to)).ToList());
        }
    }

    // The shape with the gradient of the slot laid from one point to the other. A flat or missing paint becomes a linear gradient.
    private static Shape WithLine(Shape shape, PaintSlot slot, (double X, double Y) from, (double X, double Y) to)
    {
        var box = GradientHandles.BoxOf(shape);
        var paint = GradientHandles.PaintOf(shape, slot);
        if (paint is not GradientPaint)
        {
            var color = paint?.FlatColor ?? (slot == PaintSlot.Fill ? Appearance.Default.Fill : Appearance.Default.Stroke)!.FlatColor;
            paint = GradientGeometry.Default(false, color, box);
        }

        BoxPoint Fraction((double X, double Y) point)
        {
            var (x, y) = GradientHandles.ToFrame(shape, box, point.X, point.Y);
            return GradientGeometry.ToFraction(x, y, box);
        }

        if (paint is LinearGradientPaint linear)
        {
            return WithPaint(shape, slot, linear with { Start = Fraction(from), End = Fraction(to) });
        }

        // The drag goes from the center to the end of the first axis; the second one is as long and square to it.
        var radial = (RadialGradientPaint)paint;
        var center = Fraction(from);
        var (dx, dy) = (to.X - from.X, to.Y - from.Y);
        var first = Fraction(to);
        var second = Fraction((from.X - dy, from.Y + dx));
        return WithPaint(shape, slot, radial with
        {
            Center = center,
            AxisX = new BoxPoint(first.X - center.X, first.Y - center.Y),
            AxisY = new BoxPoint(second.X - center.X, second.Y - center.Y),
            Focal = default,
        });
    }

    private static Shape WithPaint(Shape shape, PaintSlot slot, Paint paint) => shape with
    {
        Appearance = slot == PaintSlot.Fill ? shape.Appearance with { Fill = paint } : shape.Appearance with { Stroke = paint },
    };

    // The shape with the handle moved to the point.
    private Shape Dragged(Shape shape, GradientHandle handle, double x, double y, bool shift)
    {
        var slot = _state.GradientSlot;
        var paint = (GradientPaint)GradientHandles.PaintOf(shape, slot)!;
        var box = GradientHandles.BoxOf(shape);
        var positions = GradientHandles.Positions(shape, paint);

        if (handle.Type == GradientHandleType.Stop)
        {
            var (start, end) = GradientHandles.Line(paint, box);
            var (localX, localY) = GradientHandles.ToFrame(shape, box, x, y);
            var (dx, dy) = (end.X - start.X, end.Y - start.Y);
            var length = dx * dx + dy * dy;
            return length == 0 ? shape : WithPaint(shape, slot, WithStopAt(shape.Id, paint, handle.Stop, ((localX - start.X) * dx + (localY - start.Y) * dy) / length));
        }

        // Shift keeps the line from the other end of it in steps of 45 degrees.
        var anchorType = handle.Type switch
        {
            GradientHandleType.Start => GradientHandleType.End,
            GradientHandleType.End => GradientHandleType.Start,
            GradientHandleType.AxisX or GradientHandleType.AxisY => GradientHandleType.Center,
            _ => (GradientHandleType?)null,
        };
        var anchor = anchorType is { } type ? positions.First(other => other.Type == type) : default;
        var to = shift && anchorType is not null ? LockedTo45((anchor.X, anchor.Y), (x, y)) : SnappedToBoxes([shape], x, y);
        var (toX, toY) = GradientHandles.ToFrame(shape, box, to.X, to.Y);

        if (paint is LinearGradientPaint linear)
        {
            var fraction = GradientGeometry.ToFraction(toX, toY, box);
            return WithPaint(shape, slot, handle.Type == GradientHandleType.Start ? linear with { Start = fraction } : linear with { End = fraction });
        }

        var radial = (RadialGradientPaint)paint;
        var ellipse = GradientGeometry.Resolve(radial, box);
        if (handle.Type == GradientHandleType.Center)
        {
            return WithPaint(shape, slot, radial with { Center = GradientGeometry.ToFraction(toX, toY, box) });
        }

        var (offsetX, offsetY) = (toX - ellipse.CenterX, toY - ellipse.CenterY);
        if (handle.Type == GradientHandleType.Focal)
        {
            var determinant = ellipse.XX * ellipse.YY - ellipse.YX * ellipse.XY;
            if (determinant == 0)
            {
                return shape;
            }

            var focal = new BoxPoint((offsetX * ellipse.YY - offsetY * ellipse.YX) / determinant, (ellipse.XX * offsetY - ellipse.XY * offsetX) / determinant);
            return WithPaint(shape, slot, radial with { Focal = RadialGradientPaint.ClampFocal(focal) });
        }

        var length2 = PointMath.Length(offsetX, offsetY);
        if (length2 == 0)
        {
            return shape;
        }

        // The other axis turns along: it keeps its length, its side and stays square to the dragged one.
        var first = handle.Type == GradientHandleType.AxisX;
        var otherLength = first ? PointMath.Length(ellipse.YX, ellipse.YY) : PointMath.Length(ellipse.XX, ellipse.XY);
        var side = ellipse.XX * ellipse.YY - ellipse.XY * ellipse.YX < 0 ? -1 : 1;
        var turn = first ? side : -side;
        var (otherX, otherY) = (-offsetY / length2 * otherLength * turn, offsetX / length2 * otherLength * turn);

        BoxPoint Axis(double axisX, double axisY)
        {
            var end = GradientGeometry.ToFraction(ellipse.CenterX + axisX, ellipse.CenterY + axisY, box);
            return new BoxPoint(end.X - radial.Center.X, end.Y - radial.Center.Y);
        }

        return WithPaint(shape, slot, radial with
        {
            AxisX = first ? Axis(offsetX, offsetY) : Axis(otherX, otherY),
            AxisY = first ? Axis(otherX, otherY) : Axis(offsetX, offsetY),
        });
    }

    // Moves a stop, keeping the stops in order, and keeps it selected.
    private GradientPaint WithStopAt(Guid shapeId, GradientPaint paint, int index, double position)
    {
        var moved = paint.Stops[index] with { Position = Math.Clamp(position, 0, 1) };
        var others = paint.Stops.RemoveAt(index);
        var to = Math.Clamp(index, others.Count(stop => stop.Position < moved.Position), others.Count(stop => stop.Position <= moved.Position));
        SelectStop(shapeId, to);
        return paint with { Stops = others.Insert(to, moved) };
    }

    // The nearest corner, edge middle or center of the boxes within reach, or the point itself. Ctrl suspends it.
    private (double X, double Y) SnappedToBoxes(IReadOnlyList<Shape> shapes, double x, double y)
    {
        var best = (x, y);
        var bestDistance = GradientSnapDistance / (_state.ZoomPercent / 100);
        if (_suspendSnap)
        {
            return best;
        }

        foreach (var shape in shapes)
        {
            var box = GradientHandles.BoxOf(shape);
            foreach (var u in new[] { 0, 0.5, 1 })
            {
                foreach (var v in new[] { 0, 0.5, 1 })
                {
                    var point = GradientHandles.ToDocument(shape, box, box.X + u * box.Width, box.Y + v * box.Height);
                    var distance = PointMath.Distance(x, y, point.X, point.Y);
                    if (distance <= bestDistance)
                    {
                        (best, bestDistance) = (point, distance);
                    }
                }
            }
        }

        return best;
    }

    private static (double X, double Y) LockedTo45((double X, double Y) from, (double X, double Y) to)
    {
        var (dx, dy) = (to.X - from.X, to.Y - from.Y);
        var length = PointMath.Length(dx, dy);
        var (sin, cos) = Math.SinCos(Math.Round(Math.Atan2(dy, dx) / (Math.PI / 4)) * (Math.PI / 4));
        return (from.X + length * cos, from.Y + length * sin);
    }

    private void ReleaseGradient(double x, double y, bool shift)
    {
        ShowGradientDrag(x, y, shift);
        var clicked = !_gradientMoved && _gradientHandle is null;
        EndDrag();
        if (clicked)
        {
            ClickWithGradientTool(x, y);
        }
    }

    // A click adds a stop on a gradient line, and otherwise selects what it hits.
    private void ClickWithGradientTool(double x, double y)
    {
        var slot = _state.GradientSlot;
        var tolerance = GradientLineDistance / (_state.ZoomPercent / 100);
        foreach (var shape in GradientHandles.Shapes(_state.Document, _state.SelectedShapeIds, slot).Reverse())
        {
            var paint = (GradientPaint)GradientHandles.PaintOf(shape, slot)!;
            if (paint.Stops.Length < GradientPaint.MaxStops && GradientHandles.LineHit(shape, paint, x, y, tolerance) is { } position)
            {
                var index = paint.Stops.Count(stop => stop.Position <= position);
                var stops = paint.Stops.Insert(index, new GradientStop(position, GradientGeometry.ColorOfStops(paint, position)));
                var changed = WithPaint(shape, slot, paint with { Stops = stops });
                _state.Edit(HistoryStepType.ChangeGradient, document => document.UpdateShapes(new Dictionary<Guid, Shape> { [changed.Id] = changed }));
                SelectStop(shape.Id, index);
                return;
            }
        }

        if (SelectableTargetAt(_state.Document, x, y) is { } target)
        {
            _state.SelectOnly(target.Id);
        }
        else
        {
            _state.ClearSelection();
        }
    }

    // Delete removes the stop that was last used on the canvas. Returns false if there is none, and the shapes are deleted as usual.
    private bool TryDeleteStop()
    {
        var slot = _state.GradientSlot;
        if (_state.ActiveTool != Tool.Gradient
            || GradientHandles.Shapes(_state.Document, _state.SelectedShapeIds, slot).FirstOrDefault(shape => shape.Id == _state.StopShapeId) is not { } shape)
        {
            return false;
        }

        var paint = (GradientPaint)GradientHandles.PaintOf(shape, slot)!;
        var index = Math.Clamp(_state.SelectedStop, 0, paint.Stops.Length - 1);
        if (paint.Stops.Length > GradientPaint.MinStops)
        {
            var changed = WithPaint(shape, slot, paint with { Stops = paint.Stops.RemoveAt(index) });
            _state.Edit(HistoryStepType.ChangeGradient, document => document.UpdateShapes(new Dictionary<Guid, Shape> { [changed.Id] = changed }));
            _state.SelectedStop = Math.Min(index, paint.Stops.Length - 2);
        }

        return true;
    }
}
