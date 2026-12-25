using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// The drag of an axis handle of a mirror (Select tool), and the snapping to the axes while something is placed inside a mirror.
internal sealed partial class CanvasInteraction
{
    private GroupShape? _mirrorStart;
    private MirrorHandle _mirrorHandle;

    /// <summary>Whether an axis handle is being dragged.</summary>
    public bool IsMirrorDragging => _drag == DragType.Mirror;

    /// <summary>The axis handle being dragged, or <c>null</c>.</summary>
    public MirrorHandle? DraggedMirrorHandle => IsMirrorDragging ? _mirrorHandle : null;

    /// <summary>The mirror whose axes are shown, or <c>null</c>.</summary>
    public GroupShape? CurrentMirror() => MirrorHandles.Current(_state.Document, _state.SelectedShapeIds, _state.EnteredGroupId);

    /// <summary>The axis handle under the pointer while nothing is dragged, or <c>null</c>.</summary>
    public MirrorHandle? HoverMirror(double x, double y) =>
        !IsDragging && _state.ActiveTool == Tool.Select && CurrentMirror() is { } mirror
            ? MirrorHandles.Hit(mirror, x, y, _state.ZoomPercent, RadiusHandles.GrabSize, HandleLayout)
            : null;

    private bool TryBeginMirrorDrag(double x, double y, InputPointerType inputType)
    {
        var grab = inputType == InputPointerType.Touch ? RadiusHandles.TouchGrabSize : RadiusHandles.GrabSize;
        if (CurrentMirror() is not { } mirror || MirrorHandles.Hit(mirror, x, y, _state.ZoomPercent, grab, HandleLayout) is not { } handle)
        {
            return false;
        }

        // The mirror itself is no target, its sources and everything else are.
        BeginSnapSession([mirror]);
        _startDocument = _state.Document;
        _mirrorStart = mirror;
        _mirrorHandle = handle;
        BeginDrag(DragType.Mirror, x, y);
        return true;
    }

    private void ShowMirrorDrag(double x, double y, bool shift)
    {
        if (_startDocument is null || _mirrorStart?.Mirror is not { } start)
        {
            return;
        }

        // A press without a move leaves the document as it was.
        if (x == _startX && y == _startY)
        {
            _state.Preview(_startDocument);
            return;
        }

        var axis = _mirrorHandle.Axis;
        MirrorSettings settings;
        if (_mirrorHandle.Type == MirrorHandleType.Turn)
        {
            settings = MirrorHandles.Turn(start, axis, x, y, shift);
        }
        else
        {
            settings = MirrorHandles.Move(start, axis, x - _startX, y - _startY);

            // A vertical axis only snaps in x, a horizontal one in y, a slanted one with its point.
            var angle = (settings.Angle + 90 * axis) % 180;
            var snap = Snap(angle == 90 ? [] : [settings.X], angle == 0 ? [] : [settings.Y], null);
            settings = MirrorHandles.Move(settings, axis, snap.OffsetX, snap.OffsetY);
        }

        var result = MirrorOperations.SetSettings(_startDocument, _mirrorStart.Id, MirrorEditor.WithSides(_mirrorStart, settings));
        if (result is { Succeeded: true, Document: { } document })
        {
            _state.Preview(document);
        }
    }

    // The settings of the mirror that something is placed into, or null. Holding Ctrl turns this snapping off like all other.
    private MirrorSettings? SnapMirror => _suspendSnap ? null : _state.EnteredMirror?.Mirror;

    private double AxisTolerance => Snapper.TolerancePixels * 100 / _state.ZoomPercent;

    // The position on an axis if the snapped position or the pointer is near one, otherwise the snapped position.
    private (double X, double Y) SnappedToAxis(double pointerX, double pointerY, (double X, double Y) snapped)
    {
        if (SnapMirror is not { } settings)
        {
            return snapped;
        }

        return MirrorSnapping.Point(settings, snapped.X, snapped.Y, AxisTolerance)
            ?? MirrorSnapping.Point(settings, pointerX, pointerY, AxisTolerance)
            ?? snapped;
    }

    // The distance of a move, corrected so a node or a box corner of the moved shapes meets an axis.
    private (double Dx, double Dy) SnappedMoveToAxis(double dx, double dy)
    {
        if (SnapMirror is not { } settings)
        {
            return (dx, dy);
        }

        var points = _startShapes.SelectMany(AxisPoints).Select(point => (point.X + dx, point.Y + dy));
        var (axisX, axisY) = MirrorSnapping.Offset(settings, points, AxisTolerance);
        return (dx + axisX, dy + axisY);
    }

    private static IEnumerable<(double X, double Y)> AxisPoints(Shape shape)
    {
        foreach (var leaf in shape.Leaves())
        {
            if (leaf is PathShape path)
            {
                foreach (var node in path.WithRotationApplied().ToDocumentSubPaths().SelectMany(subPath => subPath.Nodes))
                {
                    yield return (node.X, node.Y);
                }

                continue;
            }

            var box = leaf.RotatedBounds;
            yield return (box.X, box.Y);
            yield return (box.X + box.Width, box.Y + box.Height);
        }
    }
}
