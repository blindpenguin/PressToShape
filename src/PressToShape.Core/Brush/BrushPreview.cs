using System;
using System.Collections.Generic;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

/// <summary>A part of the preview of a stroke: a smoothed line, with a width factor at every point when the width changes.</summary>
/// <param name="Points">The points of the line, in document units.</param>
/// <param name="Widths">The share of the brush width at every point, or null when it is the full width everywhere.</param>
public sealed record BrushPreviewPiece(IReadOnlyList<(double X, double Y)> Points, IReadOnlyList<double>? Widths);

/// <summary>
/// The line shown while a brush stroke is drawn. Positions are added as they arrive. The part that no later position can change is
/// frozen into pieces, and only the end near the pen is worked out again, so a call costs the same however long the stroke is.
/// The finished path is not made from this but by <see cref="BrushStrokes.Line"/>.
/// </summary>
public sealed class BrushPreview
{
    // A frozen piece has at least this many segments, so there are few pieces.
    private const int PieceSegments = 64;

    private readonly BrushOptions _options;
    private readonly double _pixel;
    private readonly double _closeDistance;
    private readonly int _half;
    private readonly int _reach;
    private readonly List<BrushPreviewPiece> _frozen = [];

    // The movement at even distances, not yet smoothed.
    private readonly List<BrushSample> _points = [];

    private BrushSample _pen;
    private BrushSample _last;

    // The index of the last frozen point, and the length of the smoothed line up to it.
    private int _joint;
    private double _jointLength;
    private bool _leftStart;

    /// <param name="options">Width, taper and pressure.</param>
    /// <param name="smoothing">From 0 to 100 percent.</param>
    /// <param name="pixelSize">One screen pixel in document units.</param>
    /// <param name="closeDistance">A pen this close to the start closes the line, in document units.</param>
    public BrushPreview(BrushOptions options, double smoothing, double pixelSize, double closeDistance)
    {
        _options = options;
        _pixel = double.IsFinite(pixelSize) && pixelSize > 0 ? pixelSize : 1;
        _closeDistance = closeDistance;
        var fraction = double.IsFinite(smoothing) ? Math.Clamp(smoothing, 0, 100) / 100 : 0;
        _half = (int)Math.Round(fraction * BrushStrokes.SmoothingWindow / 2 / BrushStrokes.Spacing);
        _reach = Math.Max(2, Math.Max(_half, (int)Math.Round(BrushStrokes.CornerReach / BrushStrokes.Spacing)));
    }

    /// <summary>The finished pieces, in order. The list only grows. A piece starts at the last point of the one before.</summary>
    public IReadOnlyList<BrushPreviewPiece> Frozen => _frozen;

    /// <summary>The rest of the line up to the pen. It has no points before there is any movement.</summary>
    public BrushPreviewPiece End { get; private set; } = new([], null);

    /// <summary>How many points the last <see cref="Add"/> worked on.</summary>
    public int WorkOfLastAdd { get; private set; }

    /// <summary>Adds positions, in the order they were recorded.</summary>
    public void Add(IReadOnlyList<BrushSample> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        var before = _points.Count;
        foreach (var sample in samples)
        {
            Record(sample);
        }

        WorkOfLastAdd = _points.Count - before;
        Rebuild();
    }

    // Keeps the pen position and adds the points that are now a full spacing apart.
    private void Record(BrushSample sample)
    {
        if (!double.IsFinite(sample.X) || !double.IsFinite(sample.Y))
        {
            return;
        }

        _pen = sample;
        if (_points.Count == 0)
        {
            _points.Add(sample);
            _last = sample;
            return;
        }

        if (StrokeSmoothing.Distance(_last, sample) < BrushStrokes.MinimumStep * _pixel)
        {
            return;
        }

        _leftStart |= StrokeSmoothing.Distance(_points[0], sample) > 2 * _closeDistance;
        var spacing = BrushStrokes.Spacing * _pixel;
        var from = _last;
        var length = StrokeSmoothing.Distance(from, sample);
        var walked = StrokeSmoothing.Distance(_points[^1], from);
        while (walked + length >= spacing)
        {
            var t = Math.Clamp((spacing - walked) / length, 0, 1);
            from = Mix(from, sample, t);
            _points.Add(from);
            length = StrokeSmoothing.Distance(from, sample);
            walked = 0;
        }

        _last = sample;
    }

    private void Rebuild()
    {
        if (_points.Count == 0)
        {
            return;
        }

        // Enough points before the joint that smoothing and corners come out as for the whole stroke.
        var start = Math.Max(0, _joint - (3 * _reach) - _half);
        var window = _points.GetRange(start, _points.Count - start);
        var reachesPen = StrokeSmoothing.Distance(window[^1], _pen) > 0;
        if (reachesPen)
        {
            window.Add(_pen);
        }

        if (window.Count < 2)
        {
            End = new([], null);
            return;
        }

        WorkOfLastAdd += window.Count;
        var smoothed = StrokeSmoothing.Smooth(window, StrokeSmoothing.Corners(window, _reach, closed: false), _half, closed: false);

        var first = _joint - start;
        var lengths = new double[smoothed.Count - first];
        lengths[0] = _jointLength;
        for (var i = 1; i < lengths.Length; i++)
        {
            lengths[i] = lengths[i - 1] + StrokeSmoothing.Distance(smoothed[first + i - 1], smoothed[first + i]);
        }

        var origin = first;
        first = Freeze(smoothed, lengths, start);
        var closes = !_options.TaperEnds && _leftStart && StrokeSmoothing.Distance(_points[0], _pen) <= _closeDistance;
        End = Piece(smoothed, lengths, first, smoothed.Count - 1, origin, closes ? _points[0] : null);
    }

    // Freezes what cannot change any more and returns where the end begins in the smoothed window.
    private int Freeze(List<BrushSample> smoothed, double[] lengths, int start)
    {
        var first = _joint - start;
        var total = lengths[^1];
        var taper = TaperLength;

        // A later position can still move a point through smoothing and corners, or narrow it through the taper at the end.
        var last = Math.Min(smoothed.Count - 1, _points.Count - 1 - start - (2 * _reach) - _half);
        if (_options.TaperEnds)
        {
            if (total < 2 * taper)
            {
                return first;
            }

            while (last > first && total - lengths[last - first] < taper)
            {
                last--;
            }
        }

        if (last - first < PieceSegments)
        {
            return first;
        }

        _frozen.Add(Piece(smoothed, lengths, first, last, first, closeTo: null));
        _jointLength = lengths[last - first];
        _joint = start + last;
        return last;
    }

    private double TaperLength => BrushStrokes.TaperWidths * _options.Width;

    // The points from first to last. lengths[0] belongs to the point at origin.
    private BrushPreviewPiece Piece(List<BrushSample> smoothed, double[] lengths, int first, int last, int origin, BrushSample? closeTo)
    {
        var total = lengths[^1];
        var taper = Math.Min(TaperLength, total / 2);
        var points = new List<(double X, double Y)>(last - first + 2);
        var widths = new List<double>(last - first + 2);
        var even = true;
        void Add(BrushSample sample, double length)
        {
            var factor = BrushStrokes.PressureFactor(sample, _options);
            if (_options.TaperEnds && taper > 0)
            {
                factor *= Math.Clamp(Math.Min(length, total - length) / taper, 0, 1);
            }

            even &= Math.Abs(factor - 1) <= WidthReduction.Tolerance;
            points.Add((sample.X, sample.Y));
            widths.Add(factor);
        }

        for (var i = first; i <= last; i++)
        {
            Add(smoothed[i], lengths[i - origin]);
        }

        if (closeTo is { } start)
        {
            Add(start, total);
        }

        return new BrushPreviewPiece(points, even ? null : widths);
    }

    private static BrushSample Mix(BrushSample a, BrushSample b, double t)
    {
        double? pressure = a.Pressure is { } from && b.Pressure is { } to ? from + ((to - from) * t) : a.Pressure ?? b.Pressure;
        return new BrushSample(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t), pressure);
    }
}
