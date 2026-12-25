using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

/// <summary>
/// Turns the recorded positions of a brush stroke into path data. <c>pixelSize</c> is the size of one screen pixel in document
/// units, so smoothing and accuracy look the same at any zoom. No movement makes these methods throw.
/// </summary>
public static partial class BrushStrokes
{
    /// <summary>The smoothing window at 100 % smoothing, in screen pixels.</summary>
    private const double SmoothingWindow = 24;

    /// <summary>The distance between the points that are fitted, in screen pixels.</summary>
    private const double Spacing = 1.5;

    /// <summary>Positions closer than this to the one before do not count, in screen pixels.</summary>
    private const double MinimumStep = 0.25;

    /// <summary>A sharp turn is judged at least over this distance to each side, in screen pixels.</summary>
    private const double CornerReach = 6;

    /// <summary>
    /// The line along the movement, or null when there is no movement. It is closed when it ends within
    /// <paramref name="closeDistance"/> of its start and was more than twice that far away from it in between.
    /// </summary>
    /// <param name="samples">The recorded positions.</param>
    /// <param name="smoothing">From 0 to 100 percent.</param>
    /// <param name="pixelSize">One screen pixel in document units.</param>
    /// <param name="closeDistance">In document units.</param>
    public static DocumentSubPath? Line(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double closeDistance)
    {
        var (points, corners, closed) = Center(samples, smoothing, pixelSize, closeDistance);
        if (points.Count < 2)
        {
            return null;
        }

        var tolerance = (0.5 + Fraction(smoothing) * 3) * pixelSize;
        return CubicFitter.Fit([.. points.Select(point => (point.X, point.Y))], corners, closed, tolerance);
    }

    /// <summary>
    /// The smoothed movement as straight pieces, or null when there is no movement: what <see cref="Line"/> is fitted to, for showing
    /// a stroke that is still being drawn. Curves fitted anew after every move would shift parts that are already drawn.
    /// </summary>
    /// <inheritdoc cref="Line" path="/param"/>
    public static DocumentSubPath? LinePreview(IReadOnlyList<BrushSample> samples, double smoothing, double pixelSize, double closeDistance)
    {
        var (points, _, closed) = Center(samples, smoothing, pixelSize, closeDistance);
        return points.Count < 2
            ? null
            : new DocumentSubPath([.. points.Select(point => new DocumentNode(point.X, point.Y, null, null, null, null, NodeType.Corner))], closed);
    }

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
