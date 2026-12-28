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

    private BrushPreview? _brushPreview;

    // Whether the pointer left the press point, so it is a stroke and not a click.
    private bool _brushMoved;

    // Whether the stroke is a straight line from its start to the pen. The freehand samples are recorded all the same.
    private bool _brushStraight;

    // The distance between the points of a straight stroke, in screen pixels.
    private const double StraightSpacingPixels = 2;

    /// <summary>Whether a brush stroke is being drawn.</summary>
    public bool IsBrushDragging => _drag == DragType.Brushing;

    private double PixelSize => 100 / _state.ZoomPercent;

    private BrushOptions BrushOptions => _extendOptions ?? new(_state.Brush.Width, _state.Brush.TaperEnds, _state.Brush.UsePressure);

    // A stroke that carries on a line has its look, and does not close on itself.
    private Appearance BrushLine => _extendOptions is null
        ? _state.DefaultAppearance with { Fill = null, Stroke = BrushPaint, StrokeWidth = _state.Brush.Width }
        : _extendTarget!.Appearance with { Fill = null };

    private double BrushCloseDistance => _extendOptions is null ? CloseDistancePixels * PixelSize : -1;

    // The line color: the current stroke, or the current fill without one.
    private Paint BrushPaint =>
        _state.DefaultAppearance.Stroke ?? _state.DefaultAppearance.Fill ?? Appearance.Default.Stroke!;

    private void PressWithBrush(double x, double y, double? pressure, bool straight)
    {
        if (!_state.CanDraw)
        {
            return;
        }

        var target = _state.BrushTarget;
        _state.ClearSelection();
        _state.BrushTargetId = target?.Id;
        _brushMoved = false;
        _brushStraight = straight;
        _brushPreview = new BrushPreview(BrushOptions, _state.Brush.Smoothing, PixelSize, CloseDistancePixels * PixelSize);
        BeginDrag(DragType.Brushing, x, y);
        FindExtension(target, x, y);
        var sample = new BrushSample(x, y, pressure);
        _brushSamples.Add(sample);
        _brushPreview.Add([sample]);
        _state.Draft = BrushDot() is { } dot ? WithReflections(dot) : null;
    }

    /// <summary>
    /// The pointer of a stroke of the Brush, pencil or eraser moved through these positions, in document units. They give one update of
    /// the shown line. With <paramref name="shift"/> the line is straight.
    /// </summary>
    public void BrushMoved(IReadOnlyList<BrushSample> samples, bool shift = false)
    {
        if (IsSketchDragging && samples.Count > 0 && ContinueDrag())
        {
            SketchMoved(samples, shift);
            return;
        }

        if (!IsBrushDragging || samples.Count == 0 || !ContinueDrag())
        {
            return;
        }

        var reach = MinimumDragPixels * PixelSize;
        var first = _brushSamples[0];
        var taken = new List<BrushSample>(samples.Count);
        foreach (var sample in samples)
        {
            // As for single moves, nothing counts until the pointer has left the press point.
            if (IsStillHeld(sample.X, sample.Y))
            {
                continue;
            }

            _isDragHeld = false;
            taken.Add(sample);
            _brushSamples.Add(sample);
            _brushMoved |= PointMath.Distance(first.X, first.Y, sample.X, sample.Y) >= reach;
        }

        var turned = _brushStraight != shift;
        _brushStraight = shift;
        if (!shift && !turned)
        {
            _brushPreview!.Add(Eased(taken));
        }

        DecideExtension();
        if (shift || turned)
        {
            RebuildBrushPreview();
        }

        if (_brushMoved)
        {
            // While a line is carried on, the draft is the part of it that stays.
            if (_extendBase is null)
            {
                _state.Draft = null;
            }

            ShowBrush();
        }
    }

    // The stroke turns straight, or freehand again, while the pen rests.
    private void SetBrushStraight(bool straight)
    {
        if (_brushStraight != straight)
        {
            _brushStraight = straight;
            RebuildBrushPreview();
            if (_brushMoved)
            {
                ShowBrush();
            }
        }
    }

    // A straight line has no part that stays, so its preview is made anew.
    private void RebuildBrushPreview()
    {
        _brushPreview = new BrushPreview(BrushOptions, _state.Brush.Smoothing, PixelSize, ShapedCloseDistance);
        _brushPreview.Add(ShapedSamples());
    }

    // What the line is made from: the recorded positions, or the straight line from the first to the last, without pressure.
    private IReadOnlyList<BrushSample> ShapedSamples()
    {
        if (!_brushStraight)
        {
            return Eased(_brushSamples);
        }

        var ends = Eased([_brushSamples[0], _brushSamples[^1]]);
        var start = (ends[0].X, ends[0].Y);
        var end = StraightLine.End(start, (ends[1].X, ends[1].Y));
        return [.. StraightLine.Points(start, end, StraightSpacingPixels * PixelSize).Select(point => new BrushSample(point.X, point.Y))];
    }

    private double ShapedCloseDistance => _brushStraight ? -1 : BrushCloseDistance;

    private void ReleaseBrush(double x, double y, bool shift)
    {
        SetBrushStraight(shift);

        // A lifting stylus reports almost no pressure, so the end keeps the pressure of the last move.
        var last = _brushSamples[^1];
        if (x != last.X || y != last.Y)
        {
            _brushSamples.Add(last with { X = x, Y = y });
        }

        if (_extendOptions is not null && TryReleaseExtension(x, y))
        {
            return;
        }

        var shape = BrushShape();
        EndDrag();
        if (shape is not null && _state.CanDraw)
        {
            _state.Edit(HistoryStepType.DrawBrush, document => _state.WithDrawnShape(document, shape));
            _state.BrushTargetId = shape.Id;
        }
    }

    // The path of the recorded stroke, or null if it makes none.
    private PathShape? BrushShape() => !_brushMoved
        ? BrushDot()
        : LineShape(BrushStrokes.Line(ShapedSamples(), BrushOptions, _state.Brush.Smoothing, PixelSize, ShapedCloseDistance));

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
            Appearance = BrushLine,
        };

    private void ShowBrush()
    {
        var preview = _brushPreview!;
        _state.BrushStroke = new BrushStrokeState(
            preview.Frozen,
            preview.End,
            BrushLine,
            MirrorAxes());
    }

    private IReadOnlyList<MirrorAxis> MirrorAxes() => _state.EnteredMirror?.Mirror is { } settings
        ? [.. Enumerable.Range(0, settings.SecondAxis ? 2 : 1).Select(axis => MirrorAxis.Of(settings, axis))]
        : [];
}
