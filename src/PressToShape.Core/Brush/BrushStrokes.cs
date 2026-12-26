using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

/// <summary>
/// Turns the recorded positions of a brush stroke into path data. <c>pixelSize</c> is the size of one screen pixel in document
/// units, so smoothing and accuracy look the same at any zoom. No movement makes these methods throw.
/// </summary>
public static partial class BrushStrokes
{
    /// <summary>The smoothing window at 100 % smoothing, in screen pixels.</summary>
    internal const double SmoothingWindow = 24;

    /// <summary>The distance between the points that are fitted, in screen pixels.</summary>
    internal const double Spacing = 1.5;

    /// <summary>Positions closer than this to the one before do not count, in screen pixels.</summary>
    internal const double MinimumStep = 0.25;

    /// <summary>A sharp turn is judged at least over this distance to each side, in screen pixels.</summary>
    internal const double CornerReach = 6;

    /// <summary>The share of the width that is left at no pressure.</summary>
    private const double LightTouch = 0.1;

    /// <summary>Each tapered end is this many brush widths long, but at most half the stroke.</summary>
    internal const double TaperWidths = 4;

    // The handle length of a quarter circle, as a share of the radius.
    private const double QuarterCircle = 0.5522847498;

    /// <summary>
    /// The line along the movement, or null when there is no movement. It is closed when it ends within
    /// <paramref name="closeDistance"/> of its start and was more than twice that far away from it in between, unless its ends are
    /// tapered. Pressure and taper become width points.
    /// </summary>
    /// <param name="samples">The recorded positions.</param>
    /// <param name="options">Width, taper and pressure.</param>
    /// <param name="smoothing">From 0 to 100 percent.</param>
    /// <param name="pixelSize">One screen pixel in document units.</param>
    /// <param name="closeDistance">In document units.</param>
    public static DocumentSubPath? Line(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize, double closeDistance)
    {
        var (points, corners, closed) = Center(samples, smoothing, pixelSize, options.TaperEnds ? -1 : closeDistance);
        if (points.Count < 2)
        {
            return null;
        }

        var tolerance = (0.5 + Fraction(smoothing) * 3) * pixelSize;
        var line = CubicFitter.Fit([.. points.Select(point => (point.X, point.Y))], corners, closed, tolerance);
        var (factors, length) = Factors(points, options, closed);
        if (IsEven(factors))
        {
            return line;
        }

        // The fitted line is a little shorter or longer than the movement, so the widths keep their share of the length.
        var lengths = new ArcLengths(PathShape.SegmentsOf(line));
        var widths = WidthReduction.Reduce([.. factors.Select(sample => (sample.Length / length * lengths.Total, sample.Factor))], lengths, closed);
        return line with { Widths = [.. widths] };
    }

    /// <summary>
    /// The smoothed movement as straight pieces, or null when there is no movement: what <see cref="Line"/> is fitted to, for showing
    /// a stroke that is still being drawn. Curves fitted anew after every move would shift parts that are already drawn.
    /// </summary>
    /// <inheritdoc cref="Line" path="/param"/>
    public static DocumentSubPath? LinePreview(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize, double closeDistance)
    {
        var (points, _, closed) = Center(samples, smoothing, pixelSize, options.TaperEnds ? -1 : closeDistance);
        if (points.Count < 2)
        {
            return null;
        }

        var line = new DocumentSubPath([.. points.Select(point => new DocumentNode(point.X, point.Y, null, null, null, null, NodeType.Corner))], closed);
        var (factors, _) = Factors(points, options, closed);
        if (IsEven(factors))
        {
            return line;
        }

        // Segment i starts at point i, so the points need no lengths. A very long stroke takes every few of them.
        var step = (points.Count / WidthPoint.MaxPerSubPath) + 1;
        return line with
        {
            Widths = [.. Enumerable.Range(0, points.Count).Where(i => i % step == 0 || i == points.Count - 1).Select(i => new WidthPoint(i, factors[i].Factor))],
        };
    }

    /// <summary>A round dot, for a click.</summary>
    public static DocumentSubPath Dot(double x, double y, double radius)
    {
        var handle = radius * QuarterCircle;
        return new DocumentSubPath(
            [
                new DocumentNode(x + radius, y, x + radius, y - handle, x + radius, y + handle, NodeType.Symmetric),
                new DocumentNode(x, y + radius, x + handle, y + radius, x - handle, y + radius, NodeType.Symmetric),
                new DocumentNode(x - radius, y, x - radius, y + handle, x - radius, y - handle, NodeType.Symmetric),
                new DocumentNode(x, y - radius, x - handle, y - radius, x + handle, y - radius, NodeType.Symmetric),
            ],
            isClosed: true);
    }

    // The width factor at every point, with its length along the movement, and the whole length.
    private static (List<(double Length, double Factor)> Samples, double Length) Factors(List<BrushSample> points, BrushOptions options, bool closed)
    {
        var open = StrokeSmoothing.Length(points);
        var total = closed ? open + StrokeSmoothing.Distance(points[^1], points[0]) : open;
        var taper = Math.Min(TaperWidths * options.Width, total / 2);
        var result = new List<(double Length, double Factor)>(points.Count);
        double travelled = 0;
        for (var i = 0; i < points.Count; i++)
        {
            if (i > 0)
            {
                travelled += StrokeSmoothing.Distance(points[i - 1], points[i]);
            }

            result.Add((travelled, Factor(points[i], options, travelled, total, taper)));
        }

        return (result, total);
    }

    // The width factor of a point that lies this far along a stroke of this length.
    internal static double Factor(BrushSample sample, BrushOptions options, double length, double total, double taper)
    {
        var factor = PressureFactor(sample, options);
        if (options.StartFactor is { } start)
        {
            var share = Math.Clamp(length / (TaperWidths * options.Width), 0, 1);
            factor = start + ((factor - start) * share);
        }

        if (options.TaperEnds && taper > 0)
        {
            factor *= Math.Clamp((options.StartFactor is null ? Math.Min(length, total - length) : total - length) / taper, 0, 1);
        }

        return factor;
    }

    private static double PressureFactor(BrushSample sample, BrushOptions options) =>
        options.UsePressure && sample.Pressure is { } pressure && double.IsFinite(pressure)
            ? LightTouch + ((1 - LightTouch) * Math.Clamp(pressure, 0, 1))
            : 1;

    private static bool IsEven(List<(double Length, double Factor)> factors) =>
        factors.All(sample => Math.Abs(sample.Factor - 1) <= WidthReduction.Tolerance);

    // The smoothed movement with its corners, and whether it closes on itself.
    private static (List<BrushSample> Points, List<int> Corners, bool Closed) Center(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double closeDistance)
    {
        ArgumentNullException.ThrowIfNull(samples);
        var pixel = double.IsFinite(pixelSize) && pixelSize > 0 ? pixelSize : 1;
        var distinct = StrokeSmoothing.Distinct(samples, MinimumStep * pixel);
        if (distinct.Count < 2)
        {
            return (distinct, [], false);
        }

        var closed = distinct.Count > 2
            && StrokeSmoothing.Distance(distinct[0], distinct[^1]) <= closeDistance
            && distinct.Any(sample => StrokeSmoothing.Distance(distinct[0], sample) > 2 * closeDistance);
        if (closed && StrokeSmoothing.Distance(distinct[0], distinct[^1]) < Spacing * pixel)
        {
            distinct.RemoveAt(distinct.Count - 1);
        }

        var points = StrokeSmoothing.Resample(distinct, Spacing * pixel, closed);

        // A very long stroke is resampled more coarsely, so the reaches are counted with the spacing it really has.
        var step = StrokeSmoothing.Length(points) / Math.Max(1, points.Count - 1);
        var half = step > 0 ? (int)Math.Round(Fraction(smoothing) * SmoothingWindow / 2 * pixel / step) : 0;
        var reach = step > 0 ? Math.Max(2, Math.Max(half, (int)Math.Round(CornerReach * pixel / step))) : 2;
        var corners = StrokeSmoothing.Corners(points, reach, closed);
        return (StrokeSmoothing.Smooth(points, corners, half, closed), corners, closed);
    }

    private static double Fraction(double smoothing) => double.IsFinite(smoothing) ? Math.Clamp(smoothing, 0, 100) / 100 : 0;
}
