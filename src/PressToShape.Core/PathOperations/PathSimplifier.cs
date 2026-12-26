using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.PathOperations;

/// <summary>
/// Draws a path with fewer nodes: each sub-path is sampled and fitted anew. Sharp corners and the ends of open sub-paths stay.
/// </summary>
public static class PathSimplifier
{
    // The line may move this share of the larger side at strength 0, and this many times as far at strength 1.
    private const double GentlestShare = 0.0005;
    private const double StrongestFactor = 40;

    // A node where the direction turns by more than this stays a corner.
    private const double CornerAngle = Math.PI / 6;

    // The fit is checked at the samples only, so some room is left for what lies between them.
    private const double FitShare = 0.8;

    private const int MinSamplesPerSegment = 8;
    private const int MaxSamplesPerSegment = 200;

    /// <summary>How far the line may move at this strength, in document units.</summary>
    public static double Distance(PathShape path, double strength)
    {
        ArgumentNullException.ThrowIfNull(path);
        return Math.Max(path.Width, path.Height) * GentlestShare * Math.Pow(StrongestFactor, Math.Clamp(strength, 0, 1));
    }

    /// <summary>The path with fewer nodes, or the same instance if none can be removed.</summary>
    /// <param name="path">The path.</param>
    /// <param name="strength">From 0, the gentlest, to 1.</param>
    /// <param name="cancellationToken">Checked between the sub-paths.</param>
    public static PathShape Simplify(PathShape path, double strength, CancellationToken cancellationToken = default)
    {
        var distance = Distance(path, strength);
        if (!(distance > 0))
        {
            return path;
        }

        var changed = false;
        var subPaths = path.ToDocumentSubPaths().Select(subPath =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Refit(subPath, distance) is not { } fitted || fitted.Nodes.Count >= subPath.Nodes.Count)
            {
                return subPath;
            }

            changed = true;

            // Every place of the result is near the line it was made from, so there is no new stretch.
            return WidthTransfer.Apply([subPath], [fitted], double.PositiveInfinity, fade: 0)[0];
        }).ToList();
        return changed ? path.Rebuilt(subPaths, path.FillRule) : path;
    }

    private static DocumentSubPath? Refit(DocumentSubPath subPath, double distance)
    {
        var segments = PathShape.BuildSegments(subPath.Nodes, subPath.IsClosed);
        var points = new List<(double X, double Y)>();
        var corners = new List<int>();
        for (var i = 0; i < segments.Count; i++)
        {
            var segment = segments[i];
            if (points.Count == 0 || PointMath.Distance(points[^1].X, points[^1].Y, segment.P0.X, segment.P0.Y) > 1e-9)
            {
                points.Add(segment.P0);
            }

            if ((i > 0 || subPath.IsClosed) && Turns(segments[(i - 1 + segments.Count) % segments.Count], segment)
                && (corners.Count == 0 || corners[^1] != points.Count - 1))
            {
                corners.Add(points.Count - 1);
            }

            var length = PointMath.Distance(segment.P0.X, segment.P0.Y, segment.P1.X, segment.P1.Y)
                + PointMath.Distance(segment.P1.X, segment.P1.Y, segment.P2.X, segment.P2.Y)
                + PointMath.Distance(segment.P2.X, segment.P2.Y, segment.P3.X, segment.P3.Y);
            var steps = (int)Math.Clamp(Math.Ceiling(length / distance), MinSamplesPerSegment, MaxSamplesPerSegment);
            for (var k = 1; k <= steps; k++)
            {
                var point = Bezier.Point(segment, (double)k / steps);
                if (PointMath.Distance(points[^1].X, points[^1].Y, point.X, point.Y) > 1e-9)
                {
                    points.Add(point);
                }
            }
        }

        // A closed sub-path comes back to its start, which is not repeated.
        if (subPath.IsClosed && points.Count > 1 && PointMath.Distance(points[0].X, points[0].Y, points[^1].X, points[^1].Y) <= 1e-9)
        {
            points.RemoveAt(points.Count - 1);
        }

        return points.Count < (subPath.IsClosed ? 3 : 2)
            ? null
            : StrokeOutliner.Straightened(CubicFitter.Fit(points, corners, subPath.IsClosed, distance * FitShare));
    }

    private static bool Turns(Cubic before, Cubic after)
    {
        var (inX, inY) = Direction(before.P3, before.P2, before.P1, before.P0);
        var (outX, outY) = Direction(after.P0, after.P1, after.P2, after.P3);

        // The incoming direction was taken from the end backwards, so it is turned round.
        return Math.Abs(Math.Atan2(-inX * outY + inY * outX, -inX * outX - inY * outY)) > CornerAngle;
    }

    // From a point of a curve towards the first other one.
    private static (double X, double Y) Direction((double X, double Y) from, params ReadOnlySpan<(double X, double Y)> towards)
    {
        foreach (var point in towards)
        {
            if (point != from)
            {
                return (point.X - from.X, point.Y - from.Y);
            }
        }

        return (0, 0);
    }
}
