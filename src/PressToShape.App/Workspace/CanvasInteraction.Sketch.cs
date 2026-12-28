using System.Collections.Generic;
using PressToShape.Core.Brush;

namespace PressToShape.App.Workspace;

/// <summary>
/// The pencil, the eraser and the fill of a sketch layer. Like the Brush, the drag shows the stroke and only the release changes the document, so
/// cancelling or aborting it leaves no trace.
/// </summary>
internal sealed partial class CanvasInteraction
{
    private readonly SketchInteraction _sketch;

    private BrushSample _lastSketchPoint;

    /// <summary>Whether a stroke is being drawn on a sketch layer.</summary>
    public bool IsSketchDragging => _drag == DragType.Sketching;

    private void PressWithSketchTool(double x, double y, double? pressure, bool straight, bool erase = false)
    {
        if (_sketch.TryBegin(x, y, pressure, erase, straight))
        {
            BeginDrag(DragType.Sketching, x, y);
            _lastSketchPoint = new(x, y, pressure);
        }
    }

    // The fill waits for the release, so that a second finger can still turn the press into a pinch.
    private void PressWithFill(double x, double y)
    {
        if (_sketch.CanPaint)
        {
            BeginDrag(DragType.Filling, x, y);
        }
    }

    private void ReleaseFill()
    {
        var (x, y) = (_startX, _startY);
        EndDrag();
        _sketch.Fill(x, y);
    }

    private void SketchMoved(IReadOnlyList<BrushSample> samples, bool shift)
    {
        _lastSketchPoint = samples[^1];
        _sketch.MoveTo(samples, shift);
    }

    private void ReleaseSketch(double x, double y, bool shift)
    {
        // A lifting stylus reports almost no pressure, so the line ends where the last move left it unless the release is elsewhere.
        if (x != _lastSketchPoint.X || y != _lastSketchPoint.Y)
        {
            _sketch.MoveTo([new(x, y, _lastSketchPoint.Pressure)], shift);
        }
        else
        {
            _sketch.SetStraight(shift);
        }

        _sketch.Finish();
        EndDrag();
    }
}
