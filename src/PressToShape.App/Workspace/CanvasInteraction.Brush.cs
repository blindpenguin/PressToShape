using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Mirroring;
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

    private Paint BrushFill =>
        _state.DefaultAppearance.Fill ?? _state.DefaultAppearance.Stroke ?? Appearance.Default.Stroke!;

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
    private PathShape? BrushShape()
    {
        var isClick = IsBrushClick();
        if (_state.Brush.Mode == BrushModeType.Line)
        {
            return isClick ? null : BrushLine();
        }

        if (isClick && IsOffArtboard(_brushSamples[0]))
        {
            return null;
        }

        var outline = BrushStrokes.Filled(isClick ? [_brushSamples[0]] : _brushSamples, BrushOptions, _state.Brush.Smoothing, PixelSize);
        return outline.Count == 0
            ? null
            : PathShape.Create(outline) with { Appearance = _state.DefaultAppearance with { Fill = BrushFill, Stroke = null } };
    }

    private bool IsBrushClick()
    {
        var first = _brushSamples[0];
        var reach = MinimumDragPixels * PixelSize;
        return _brushSamples.All(sample => PointMath.Distance(first.X, first.Y, sample.X, sample.Y) < reach);
    }

    // A click beside the artboard would leave a dot that is easy to miss, so it makes none.
    private bool IsOffArtboard(BrushSample sample) =>
        sample.X < 0 || sample.Y < 0 || sample.X > _state.Document.ArtboardWidth || sample.Y > _state.Document.ArtboardHeight;

    private PathShape? BrushLine() =>
        BrushStrokes.Line(_brushSamples, _state.Brush.Smoothing, PixelSize, CloseDistancePixels * PixelSize) is { } line
            ? LineShape(line)
            : null;

    private PathShape LineShape(DocumentSubPath line) =>
        PathShape.Create([line]) with { Appearance = _state.DefaultAppearance with { Fill = null } };

    private void ShowBrush()
    {
        if (_state.Brush.Mode == BrushModeType.Line)
        {
            var preview = BrushStrokes.LinePreview(_brushSamples, _state.Brush.Smoothing, PixelSize, CloseDistancePixels * PixelSize);
            _state.Draft = preview is null ? null : WithReflections(LineShape(preview));
            return;
        }

        if (IsOffArtboard(_brushSamples[0]) && IsBrushClick())
        {
            _state.BrushStroke = null;
            return;
        }

        var pieces = BrushStrokes.Pieces(_brushSamples, BrushOptions, _state.Brush.Smoothing, PixelSize);
        _state.BrushStroke = new BrushPreview(WithReflections(pieces), BrushFill, _state.DefaultAppearance.Opacity);
    }

    // Inside a mirror the preview shows the reflections too. A reflection turns a piece around, so its points are reversed:
    // otherwise it would cancel the piece it lies on.
    private IReadOnlyList<IReadOnlyList<(double X, double Y)>> WithReflections(IReadOnlyList<IReadOnlyList<(double X, double Y)>> pieces)
    {
        if (_state.EnteredMirror?.Mirror is not { } settings)
        {
            return pieces;
        }

        var all = new List<IReadOnlyList<(double X, double Y)>>(pieces);
        for (var axis = 0; axis < (settings.SecondAxis ? 2 : 1); axis++)
        {
            var line = MirrorAxis.Of(settings, axis);
            all.AddRange(all.Select(piece => piece.Select(point => line.Reflect(point.X, point.Y)).Reverse().ToList()).ToList());
        }

        return all;
    }
}
