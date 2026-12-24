using System.Linq;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Picking from the canvas: the color painted at a point, or with Ctrl or a long press the whole paint of the shape there.
internal sealed partial class CanvasInteraction
{
    // A finger picks when it goes up, so that a long press can still ask for the whole paint.
    private (double X, double Y)? _pendingPick;

    /// <summary>Whether a finger is down that picks when it goes up.</summary>
    public bool HasPendingPick => _pendingPick is not null;

    /// <summary>Takes the whole paint at the point the finger is down on (a long press). Does nothing without a pending pick.</summary>
    public void PickPendingPaint()
    {
        if (_pendingPick is var (x, y))
        {
            _pendingPick = null;
            PickAt(x, y, wholePaint: true);
        }
    }

    private void PressToPick(double x, double y, InputPointerType inputType)
    {
        if (inputType == InputPointerType.Touch)
        {
            _pendingPick = (x, y);
        }
        else
        {
            PickAt(x, y, wholePaint: _suspendSnap);
        }
    }

    // The topmost visible shape gives its fill, or its stroke if it has no fill. The shape's own opacity does not count.
    private void PickAt(double x, double y, bool wholePaint)
    {
        var hit = _state.Document.HitTest(x, y, _state.EnteredGroupId).FirstOrDefault();

        // A hit on a generator that is not entered gives its source. The color to take is that of the copy at the point.
        var parent = hit is null ? null : _state.Document.FindShape(hit.Id)?.Parent;
        while (parent is { Generator: null, Mirror: null })
        {
            parent = _state.Document.FindShape(parent.Id)?.Parent;
        }

        var shape = parent is not null && parent.Id != _state.EnteredGroupId
            ? (parent.Mirror is not null ? MirrorGeometry.ShapeAt(parent, x, y) : GeneratorCopies.ShapeAt(parent, x, y)) ?? hit
            : hit;
        var paint = shape?.Appearance.Fill ?? shape?.Appearance.Stroke;

        // A stop takes one color only.
        if (wholePaint && _state.ColorPick != ColorPickTarget.Stop)
        {
            _state.CompletePaintPick(paint);
            return;
        }

        _state.CompleteColorPick(paint is null ? null : GradientGeometry.ColorAt(paint, GradientHandles.BoxOf(shape!), shape!.Rotation, x, y));
    }
}
