using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

/// <summary>
/// Fits cubic beziers to a polyline: least squares, and a split at the worst point while the error is too large
/// (P. J. Schneider, "An Algorithm for Automatically Fitting Digitized Curves", Graphics Gems, 1990).
/// </summary>
internal static class CubicFitter
{
    private const int Reparameterizations = 4;
    private const int TangentReach = 2;

    /// <summary>
    /// The path through the points, at most about <paramref name="tolerance"/> away from them. Corner points become corner nodes,
    /// every other joint a smooth node. Needs at least two points, and three for a closed path.
    /// </summary>
    /// <param name="points">The points, without repeats.</param>
    /// <param name="corners">Indexes of the points that stay sharp, ascending.</param>
    /// <param name="closed">Whether the last point connects back to the first.</param>
    /// <param name="tolerance">The allowed distance in document units.</param>
    public static DocumentSubPath Fit(IReadOnlyList<(double X, double Y)> points, IReadOnlyList<int> corners, bool closed, double tolerance)
    {
        var count = points.Count;
        closed &= count >= 3;

        // The runs between the points where a fit starts anew. A closed path without two of them is cut in halves.
        var breaks = new SortedSet<int>(corners);
        if (!closed)
        {
            breaks.Add(0);
            breaks.Add(count - 1);
        }
        else if (breaks.Count == 0)
        {
            breaks.Add(0);
            breaks.Add(count / 2);
        }
        else if (breaks.Count == 1)
        {
            breaks.Add((breaks.Min + count / 2) % count);
        }

        var starts = breaks.ToList();
        var sharp = corners.ToHashSet();
        var cubics = new List<Cubic>();
        var cornerAt = new List<bool>();
        var runs = closed ? starts.Count : starts.Count - 1;
        for (var r = 0; r < runs; r++)
        {
            var from = starts[r];
            var to = starts[(r + 1) % starts.Count];
            var run = new List<(double X, double Y)>();
            for (var i = from; ; i = (i + 1) % count)
            {
                run.Add(points[i]);
                if (i == to)
                {
                    break;
                }
            }

            var first = cubics.Count;
            FitRun(run, StartTangent(points, from, run, sharp, closed), EndTangent(points, to, run, sharp, closed), tolerance, cubics);
            cornerAt.Add(sharp.Contains(from));
            cornerAt.AddRange(Enumerable.Repeat(false, cubics.Count - first - 1));
        }

        return Build(cubics, cornerAt, closed, sharp.Contains(starts[^1]));
    }

    private static DocumentSubPath Build(List<Cubic> cubics, List<bool> cornerAt, bool closed, bool endIsCorner)
    {
        var nodes = new List<DocumentNode>(cubics.Count + 1);
        var count = closed ? cubics.Count : cubics.Count + 1;
        for (var i = 0; i < count; i++)
        {
            (double X, double Y)? into = i > 0 ? cubics[i - 1].P2 : closed ? cubics[^1].P2 : null;
            (double X, double Y)? outOf = i < cubics.Count ? cubics[i].P1 : null;
            var anchor = i < cubics.Count ? cubics[i].P0 : cubics[^1].P3;
            var corner = i < cubics.Count ? cornerAt[i] : endIsCorner;
            var type = corner || into is null || outOf is null ? NodeType.Corner : NodeType.Smooth;
            nodes.Add(new DocumentNode(anchor.X, anchor.Y, into?.X, into?.Y, outOf?.X, outOf?.Y, type));
        }

        return new DocumentSubPath(nodes, closed);
    }

    // The direction into the run at its first point: one-sided at a corner or an open end, else across the joint, so it is smooth.
    private static (double X, double Y) StartTangent(IReadOnlyList<(double X, double Y)> points, int index, List<(double X, double Y)> run, HashSet<int> corners, bool closed)
    {
        var ahead = run[Math.Min(TangentReach, run.Count - 1)];
        var behind = !corners.Contains(index) && (closed || index > 0) ? points[(index - 1 + points.Count) % points.Count] : run[0];
        var from = behind == run[0] ? run[0] : behind;
        var to = behind == run[0] ? ahead : run[1];
        return Unit(to.X - from.X, to.Y - from.Y);
    }

    // The direction out of the run at its last point, pointing backwards into it.
    private static (double X, double Y) EndTangent(IReadOnlyList<(double X, double Y)> points, int index, List<(double X, double Y)> run, HashSet<int> corners, bool closed)
    {
        var back = run[Math.Max(run.Count - 1 - TangentReach, 0)];
        var sharp = corners.Contains(index) || (!closed && index == points.Count - 1);
        var from = sharp ? run[^1] : points[(index + 1) % points.Count];
        var to = sharp ? back : run[^2];
        return Unit(to.X - from.X, to.Y - from.Y);
    }

    private static void FitRun(List<(double X, double Y)> points, (double X, double Y) start, (double X, double Y) end, double tolerance, List<Cubic> cubics)
    {
        var first = points[0];
        var last = points[^1];
        if (points.Count == 2)
        {
            var third = PointMath.Distance(first.X, first.Y, last.X, last.Y) / 3;
            cubics.Add(new Cubic(first, Along(first, start, third), Along(last, end, third), last));
            return;
        }

        var parameters = ChordLengths(points);
        var curve = Generate(points, parameters, start, end);
        var (error, worst) = Error(points, curve, parameters);
        for (var i = 0; i < Reparameterizations && error > tolerance && error < tolerance * 4; i++)
        {
            parameters = [.. points.Select((point, k) => Improve(curve, point, parameters[k]))];
            curve = Generate(points, parameters, start, end);
            (error, worst) = Error(points, curve, parameters);
        }

        if (error <= tolerance)
        {
            cubics.Add(curve);
            return;
        }

        var before = points[worst - 1];
        var after = points[worst + 1];
        var center = Unit(before.X - after.X, before.Y - after.Y);
        if (center == (0, 0))
        {
            center = Unit(before.X - points[worst].X, before.Y - points[worst].Y);
        }

        FitRun(points.GetRange(0, worst + 1), start, center, tolerance, cubics);
        FitRun(points.GetRange(worst, points.Count - worst), (-center.X, -center.Y), end, tolerance, cubics);
    }

    private static double[] ChordLengths(List<(double X, double Y)> points)
    {
        var lengths = new double[points.Count];
        for (var i = 1; i < points.Count; i++)
        {
            lengths[i] = lengths[i - 1] + PointMath.Distance(points[i - 1].X, points[i - 1].Y, points[i].X, points[i].Y);
        }

        var total = lengths[^1];
        for (var i = 1; i < lengths.Length; i++)
        {
            lengths[i] = total > 0 ? lengths[i] / total : (double)i / (lengths.Length - 1);
        }

        return lengths;
    }

    // The handle lengths that bring the curve closest to the points, with the end points and tangent directions given.
    private static Cubic Generate(List<(double X, double Y)> points, double[] parameters, (double X, double Y) start, (double X, double Y) end)
    {
        var first = points[0];
        var last = points[^1];
        double c00 = 0, c01 = 0, c11 = 0, x0 = 0, x1 = 0;
        for (var i = 0; i < points.Count; i++)
        {
            var t = parameters[i];
            var u = 1 - t;
            var b1 = 3 * u * u * t;
            var b2 = 3 * u * t * t;
            var a1 = (X: start.X * b1, Y: start.Y * b1);
            var a2 = (X: end.X * b2, Y: end.Y * b2);
            var atStart = u * u * u + b1;
            var atEnd = t * t * t + b2;
            var restX = points[i].X - (first.X * atStart + last.X * atEnd);
            var restY = points[i].Y - (first.Y * atStart + last.Y * atEnd);
            c00 += a1.X * a1.X + a1.Y * a1.Y;
            c01 += a1.X * a2.X + a1.Y * a2.Y;
            c11 += a2.X * a2.X + a2.Y * a2.Y;
            x0 += a1.X * restX + a1.Y * restY;
            x1 += a2.X * restX + a2.Y * restY;
        }

        var determinant = c00 * c11 - c01 * c01;
        var alpha = Math.Abs(determinant) > 1e-12 ? (x0 * c11 - x1 * c01) / determinant : 0;
        var beta = Math.Abs(determinant) > 1e-12 ? (c00 * x1 - c01 * x0) / determinant : 0;

        double length = 0;
        for (var i = 1; i < points.Count; i++)
        {
            length += PointMath.Distance(points[i - 1].X, points[i - 1].Y, points[i].X, points[i].Y);
        }

        // Handles that point backwards or overshoot the stretch make loops: take a third of the chord instead.
        var minimum = 1e-6 * length;
        if (!(alpha > minimum && beta > minimum && alpha <= length && beta <= length))
        {
            alpha = beta = PointMath.Distance(first.X, first.Y, last.X, last.Y) / 3;
        }

        return new Cubic(first, Along(first, start, alpha), Along(last, end, beta), last);
    }

    private static (double Error, int Index) Error(List<(double X, double Y)> points, Cubic curve, double[] parameters)
    {
        double worst = 0;
        var index = points.Count / 2;
        for (var i = 1; i < points.Count - 1; i++)
        {
            var on = Bezier.Point(curve, parameters[i]);
            var distance = PointMath.Distance(on.X, on.Y, points[i].X, points[i].Y);
            if (distance > worst)
            {
                worst = distance;
                index = i;
            }
        }

        return (worst, index);
    }

    // One Newton step towards the parameter of the curve point nearest to the point.
    private static double Improve(Cubic c, (double X, double Y) point, double t)
    {
        var u = 1 - t;
        var on = Bezier.Point(c, t);
        var d1x = 3 * (u * u * (c.P1.X - c.P0.X) + 2 * u * t * (c.P2.X - c.P1.X) + t * t * (c.P3.X - c.P2.X));
        var d1y = 3 * (u * u * (c.P1.Y - c.P0.Y) + 2 * u * t * (c.P2.Y - c.P1.Y) + t * t * (c.P3.Y - c.P2.Y));
        var d2x = 6 * (u * (c.P2.X - 2 * c.P1.X + c.P0.X) + t * (c.P3.X - 2 * c.P2.X + c.P1.X));
        var d2y = 6 * (u * (c.P2.Y - 2 * c.P1.Y + c.P0.Y) + t * (c.P3.Y - 2 * c.P2.Y + c.P1.Y));
        var numerator = (on.X - point.X) * d1x + (on.Y - point.Y) * d1y;
        var denominator = d1x * d1x + d1y * d1y + (on.X - point.X) * d2x + (on.Y - point.Y) * d2y;
        return Math.Abs(denominator) > 1e-12 ? Math.Clamp(t - numerator / denominator, 0, 1) : t;
    }

    private static (double X, double Y) Along((double X, double Y) from, (double X, double Y) direction, double distance) =>
        (from.X + direction.X * distance, from.Y + direction.Y * distance);

    private static (double X, double Y) Unit(double x, double y)
    {
        var length = PointMath.Length(x, y);
        return length > 0 ? (x / length, y / length) : (0, 0);
    }
}
