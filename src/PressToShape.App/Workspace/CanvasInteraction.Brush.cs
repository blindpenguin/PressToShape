using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// The Brush: the drag records positions and pressure and shows the stroke, and the release adds one path. Nothing snaps and the
/// document is not touched before the release, so cancelling or aborting the drag leaves no trace.
/// </summary>
internal sealed partial class CanvasInteraction
{
    // A line that ends this close to its start, in screen pixels, is closed.
    private const double CloseDistancePixels = 8;

    private readonly List<BrushSample> _brushSamples = [];

    /// <summary>Whether a brush stroke is being drawn.</summary>
    public bool IsBrushDragging => _drag == DragType.Brushing;

    private double PixelSize => 100 / _state.ZoomPercent;

    private BrushOptions BrushOptions => new(_state.Brush.Width, _state.Brush.TaperEnds, _state.Brush.UsePressure);

    // The line color: the current stroke, or the current fill without one.
    private Paint BrushPaint =>
        _state.DefaultAppearance.Stroke ?? _state.DefaultAppearance.Fill ?? Appearance.Default.Stroke!;

    private void PressWithBrush(double x, double y, double? pressure)
    {
        if (!_state.CanDraw)
        {
            return;
        }

        _state.ClearSelection();
        _brushSamples.Add(new BrushSample(x, y, pressure));
        BeginDrag(DragType.Brushing, x, y);
        ShowBrush();
    }

    private void MoveBrush(double x, double y, double? pressure)
    {
        _brushSamples.Add(new BrushSample(x, y, pressure));
        ShowBrush();
    }

    private void ReleaseBrush(double x, double y)
    {
        // A lifting stylus reports almost no pressure, so the end keeps the pressure of the last move.
        var last = _brushSamples[^1];
        if (x != last.X || y != last.Y)
        {
            _brushSamples.Add(last with { X = x, Y = y });
        }

        var shape = BrushShape();
        EndDrag();
        if (shape is not null && _state.CanDraw)
        {
            _state.Edit(HistoryStepType.DrawBrush, document => _state.WithDrawnShape(document, shape));
        }
    }

    // The path of the recorded stroke, or null if it makes none.
    private PathShape? BrushShape() => IsBrushClick()
        ? BrushDot()
        : LineShape(BrushStrokes.Line(_brushSamples, BrushOptions, _state.Brush.Smoothing, PixelSize, CloseDistancePixels * PixelSize));

    private bool IsBrushClick()
    {
        var first = _brushSamples[0];
        var reach = MinimumDragPixels * PixelSize;
        return _brushSamples.All(sample => PointMath.Distance(first.X, first.Y, sample.X, sample.Y) < reach);
    }

    // A click beside the artboard would leave a dot that is easy to miss, so it makes none.
    private bool IsOffArtboard(BrushSample sample) =>
        sample.X < 0 || sample.Y < 0 || sample.X > _state.Document.ArtboardWidth || sample.Y > _state.Document.ArtboardHeight;

    private PathShape? BrushDot()
    {
        var sample = _brushSamples[0];
        if (IsOffArtboard(sample))
        {
            return null;
        }

        return PathShape.Create([BrushStrokes.Dot(sample.X, sample.Y, _state.Brush.Width / 2)]) with
        {
            Appearance = _state.DefaultAppearance with { Fill = BrushPaint, Stroke = null },
        };
    }

    private PathShape? LineShape(DocumentSubPath? line) => line is null
        ? null
        : PathShape.Create([line]) with
        {
            Appearance = _state.DefaultAppearance with { Fill = null, Stroke = BrushPaint, StrokeWidth = _state.Brush.Width },
        };

    private void ShowBrush()
    {
        var preview = IsBrushClick()
            ? BrushDot()
            : LineShape(BrushStrokes.LinePreview(_brushSamples, BrushOptions, _state.Brush.Smoothing, PixelSize, CloseDistancePixels * PixelSize));
        _state.Draft = preview is null ? null : WithReflections(preview);
    }
}
