using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

public static partial class BrushStrokes
{
    /// <summary>The width of the tip of a tapered end, in document units.</summary>
    private const double TipWidth = 0.25;

    /// <summary>Each tapered end is this many brush widths long, but at most half the stroke.</summary>
    private const double TaperWidths = 4;

    /// <summary>The share of the width that is left at no pressure.</summary>
    private const double LightTouch = 0.1;

    /// <summary>How far the fitted outline may be from the swept brush, in screen pixels.</summary>
    private const double OutlineTolerance = 0.5;

    // The handle length of a quarter circle, as a share of the radius.
    private const double QuarterCircle = 0.5522847498;

    /// <summary>
    /// The outline of everything the brush covered, as closed sub-paths that are filled with the non-zero rule, so loops stay
    /// open and crossings are filled. A movement that goes nowhere gives a round dot. Empty when there is no position.
    /// </summary>
    /// <param name="samples">The recorded positions.</param>
    /// <param name="options">Width, taper and pressure.</param>
    /// <param name="smoothing">From 0 to 100 percent.</param>
    /// <param name="pixelSize">One screen pixel in document units.</param>
    public static IReadOnlyList<DocumentSubPath> Filled(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize)
    {
        var pixel = double.IsFinite(pixelSize) && pixelSize > 0 ? pixelSize : 1;
        var swept = Swept(samples, options, smoothing, pixel);
        if (swept.Count == 0)
        {
            return [];
        }

        if (swept is [var only])
        {
            return [Dot(only.X, only.Y, only.Radius)];
        }

        var union = BooleanEngine.Union(Hulls(swept, pixel));
        var contours = new List<DocumentSubPath>(union.Count);
        foreach (var contour in union)
        {
            var points = StrokeSmoothing.Resample([.. contour.Select(point => new BrushSample(point.X, point.Y))], Spacing * pixel, closed: true);
            if (points.Count < 3)
            {
                continue;
            }

            var corners = StrokeSmoothing.Corners(points, 2, closed: true);
            contours.Add(CubicFitter.Fit([.. points.Select(point => (point.X, point.Y))], corners, closed: true, OutlineTolerance * pixel));
        }

        return contours;
    }

    /// <summary>
    /// The convex pieces that together cover the stroke, all wound the same way, without the merging and fitting of
    /// <see cref="Filled"/>. Drawn with the non-zero rule they show the stroke while it is being made.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<(double X, double Y)>> Pieces(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixelSize)
    {
        var pixel = double.IsFinite(pixelSize) && pixelSize > 0 ? pixelSize : 1;
        var swept = Swept(samples, options, smoothing, pixel);
        return swept is [var only]
            ? [Circle(only.X, only.Y, only.Radius, pixel)]
            : [.. Hulls(swept, pixel)];
    }

    // The smoothed movement with the radius of the brush at every point. One point stands for a dot.
    private static List<(double X, double Y, double Radius)> Swept(IReadOnlyList<BrushSample> samples, BrushOptions options, double smoothing, double pixel)
    {
        // A negative closing distance keeps the movement open.
        var (points, _, _) = Center(samples, smoothing, pixel, -1);
        var half = double.IsFinite(options.Width) && options.Width > 0 ? options.Width / 2 : 0.5;
        var length = StrokeSmoothing.Length(points);
        var taper = Math.Min(TaperWidths * options.Width, length / 2);
        var tip = Math.Min(TipWidth / 2, half);

        var result = new List<(double X, double Y, double Radius)>(points.Count);
        double travelled = 0;
        for (var i = 0; i < points.Count; i++)
        {
            var point = points[i];
            if (i > 0)
            {
                travelled += StrokeSmoothing.Distance(points[i - 1], point);
            }

            var radius = half;
            if (options.UsePressure && point.Pressure is { } pressure && double.IsFinite(pressure))
            {
                radius *= LightTouch + (1 - LightTouch) * Math.Clamp(pressure, 0, 1);
            }

            if (options.TaperEnds && points.Count > 1 && taper > 0)
            {
                var fromEnd = Math.Clamp(Math.Min(travelled, length - travelled) / taper, 0, 1);
                radius = tip + Math.Max(0, radius - tip) * fromEnd;
            }

            result.Add((point.X, point.Y, radius));
        }

        return result;
    }

    // The hull of the two circles at the ends of each step. Wide brushes take longer steps, which keeps the merging quick.
    private static IEnumerable<IReadOnlyList<(double X, double Y)>> Hulls(List<(double X, double Y, double Radius)> swept, double pixel)
    {
        var from = 0;
        var fromCircle = swept.Count > 1 ? Circle(swept[0].X, swept[0].Y, swept[0].Radius, pixel) : [];
        for (var i = 1; i < swept.Count; i++)
        {
            var (x, y, radius) = swept[i];
            var reach = Math.Clamp(radius / 4, 2 * pixel, 12 * pixel);
            var turned = i + 1 < swept.Count && IsTurn(swept[from], swept[i], swept[i + 1]);
            if (i < swept.Count - 1 && !turned && PointMath.Distance(swept[from].X, swept[from].Y, x, y) < reach)
            {
                continue;
            }

            var circle = Circle(x, y, radius, pixel);
            yield return Hull([.. fromCircle, .. circle]);
            (from, fromCircle) = (i, circle);
        }
    }

    // Whether the movement turns enough at the middle point that a straight step must not cut across it.
    private static bool IsTurn((double X, double Y, double Radius) a, (double X, double Y, double Radius) b, (double X, double Y, double Radius) c)
    {
        var (ax, ay, bx, by) = (b.X - a.X, b.Y - a.Y, c.X - b.X, c.Y - b.Y);
        return Math.Abs(Math.Atan2(ax * by - ay * bx, ax * bx + ay * by)) > Math.PI / 8;
    }

    private static List<(double X, double Y)> Circle(double x, double y, double radius, double pixel)
    {
        var sag = Math.Clamp(1 - 0.1 * pixel / radius, -1, 1);
        var count = (int)Math.Clamp(Math.Ceiling(Math.PI / Math.Max(Math.Acos(sag), 1e-3)), 8, 64);
        var points = new List<(double X, double Y)>(count);
        for (var i = 0; i < count; i++)
        {
            var (sin, cos) = Math.SinCos(2 * Math.PI * i / count);
            points.Add((x + radius * cos, y + radius * sin));
        }

        return points;
    }

    // Andrew's monotone chain.
    private static List<(double X, double Y)> Hull(List<(double X, double Y)> points)
    {
        points.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));
        var hull = new List<(double X, double Y)>(points.Count);
        foreach (var lower in new[] { true, false })
        {
            var start = hull.Count;
            for (var i = 0; i < points.Count; i++)
            {
                var point = points[lower ? i : points.Count - 1 - i];
                while (hull.Count >= start + 2 && Cross(hull[^2], hull[^1], point) <= 0)
                {
                    hull.RemoveAt(hull.Count - 1);
                }

                hull.Add(point);
            }

            // The last point of one side is the first of the other.
            hull.RemoveAt(hull.Count - 1);
        }

        return hull;
    }

    private static double Cross((double X, double Y) o, (double X, double Y) a, (double X, double Y) b) =>
        (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);

    private static DocumentSubPath Dot(double x, double y, double radius)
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
}
