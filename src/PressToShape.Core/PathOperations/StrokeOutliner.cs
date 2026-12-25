using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.PathOperations;

/// <summary>
/// The area that the stroke of some sub-paths covers, as closed sub-paths that are filled with the non-zero rule. The curves are
/// flattened, a dash pattern cuts the lines into dashes, and convex pieces for the segments, joins and caps are united. Clipper2's own
/// offsetting is not used, because it squares off long miters where the canvas and SVG bevel them.
/// </summary>
public static partial class StrokeOutliner
{
    // Flattening and fitting together stay within 0.1 document units.
    private const double FlattenTolerance = 0.02;
    private const double FitTolerance = 0.06;

    // Arcs are sampled at least this finely, so their points are never taken for corners.
    private const double MaxArcStep = Math.PI / 12;

    // A turn of the outline by more than this keeps a sharp node.
    private const double CornerAngle = Math.PI / 6;

    // Points and pieces this small are left over from the union and would look like corners.
    private const double Noise = 0.01;

    // Join pieces reach this far into their neighbours. With edges that only touch, the union sometimes leaves a wedge out.
    private const double Overlap = 0.002;

    // Points put on long edges, so the fitted curve is checked along the whole edge.
    private const double SampleSpacing = 2;

    /// <summary>
    /// The outline of the stroke of the sub-paths. Empty if the stroke covers no area.
    /// </summary>
    /// <param name="subPaths">The drawn sub-paths in document coordinates.</param>
    /// <param name="appearance">Gives the width, cap, join and dashes.</param>
    /// <param name="cancellationToken">Checked between the sub-paths.</param>
    public static IReadOnlyList<DocumentSubPath> Outline(IReadOnlyList<DocumentSubPath> subPaths, Appearance appearance, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(subPaths);
        ArgumentNullException.ThrowIfNull(appearance);

        var half = appearance.StrokeWidth / 2;
        if (!(half > 0))
        {
            return [];
        }

        var dash = appearance.Dash;
        var cap = dash.CapFor(appearance.StrokeCap);
        var pattern = dash.Pattern(appearance.StrokeCap).Select(length => length * appearance.StrokeWidth).ToArray();
        var pieces = new List<IReadOnlyList<(double X, double Y)>>();
        var builder = new PieceBuilder(half, cap, appearance.StrokeJoin, pieces);
        foreach (var subPath in subPaths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = Line(subPath);
            foreach (var run in pattern.Length == 0 ? [line] : Dashes(line, pattern))
            {
                builder.Add(run);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        return pieces.Count == 0 ? [] : [.. BooleanEngine.Union(pieces).Select(Fitted).OfType<DocumentSubPath>()];
    }

    // A polyline with the direction it has where it has no length (a dot).
    private sealed record Run(List<Vertex> Points, bool IsClosed, (double X, double Y) Direction);

    // IsNode marks the nodes of the path, where the join of the stroke applies; the other points only approximate curves.
    private readonly record struct Vertex(double X, double Y, bool IsNode);

    private static Run Line(DocumentSubPath subPath)
    {
        var segments = PathShape.BuildSegments(subPath.Nodes, subPath.IsClosed);
        var points = new List<Vertex>();
        foreach (var point in Flattening.Flatten(segments, subPath.IsClosed, 0, 0, FlattenTolerance))
        {
            Append(points, new Vertex(point.X, point.Y, point.T is 0 or 1));
        }

        if (subPath.IsClosed && points.Count > 1 && Same(points[0], points[^1]))
        {
            points.RemoveAt(points.Count - 1);
        }

        return new Run(points, subPath.IsClosed && points.Count > 2, (1, 0));
    }

    private static void Append(List<Vertex> points, Vertex point)
    {
        if (points.Count > 0 && Same(points[^1], point))
        {
            points[^1] = points[^1] with { IsNode = points[^1].IsNode || point.IsNode };
            return;
        }

        points.Add(point);
    }

    private static bool Same(Vertex a, Vertex b) => Math.Abs(a.X - b.X) < 1e-9 && Math.Abs(a.Y - b.Y) < 1e-9;

    // The dashes of the line: the pattern starts at its first point. On a closed line a dash that runs over the start stays one dash.
    private static List<Run> Dashes(Run line, double[] pattern)
    {
        var points = line.IsClosed ? [.. line.Points, line.Points[0]] : line.Points;
        var runs = new List<Run>();
        var index = 0;
        var left = pattern[0];
        var current = new List<Vertex> { points[0] };
        var direction = line.Direction;
        for (var i = 1; i < points.Count; i++)
        {
            var from = points[i - 1];
            var to = points[i];
            var length = PointMath.Distance(from.X, from.Y, to.X, to.Y);
            direction = ((to.X - from.X) / length, (to.Y - from.Y) / length);
            var done = 0.0;
            while (length - done > left)
            {
                done += left;
                var cut = new Vertex(from.X + direction.X * done, from.Y + direction.Y * done, false);
                if (index % 2 == 0)
                {
                    Append(current, cut);
                    runs.Add(new Run(current, false, direction));
                }

                index = (index + 1) % pattern.Length;
                left = pattern[index];
                current = [cut];
            }

            left -= length - done;
            if (index % 2 == 0)
            {
                Append(current, to);
            }
        }

        if (index % 2 != 0)
        {
            return runs;
        }

        if (line.IsClosed && runs.Count > 0 && Same(runs[0].Points[0], points[0]))
        {
            foreach (var point in runs[0].Points)
            {
                Append(current, point);
            }

            runs[0] = new Run(current, false, direction);
        }
        else if (line.IsClosed && runs.Count == 0)
        {
            runs.Add(line);
        }
        else
        {
            runs.Add(new Run(current, false, direction));
        }

        return runs;
    }

    // The curves of one outline of the union, or null if it is too small to be seen.
    private static DocumentSubPath? Fitted(IReadOnlyList<(double X, double Y)> polygon)
    {
        // Points that the rounding of the union put next to each other would look like corners.
        var clean = new List<(double X, double Y)>(polygon.Count);
        foreach (var point in polygon)
        {
            if (clean.Count == 0 || PointMath.Distance(clean[^1].X, clean[^1].Y, point.X, point.Y) > Noise)
            {
                clean.Add(point);
            }
        }

        if (clean.Count < 3)
        {
            return null;
        }

        var points = new List<(double X, double Y)>();
        var corners = new List<int>();
        for (var i = 0; i < clean.Count; i++)
        {
            var before = clean[(i - 1 + clean.Count) % clean.Count];
            var at = clean[i];
            var after = clean[(i + 1) % clean.Count];
            var turn = Math.Atan2(
                (at.X - before.X) * (after.Y - at.Y) - (at.Y - before.Y) * (after.X - at.X),
                (at.X - before.X) * (after.X - at.X) + (at.Y - before.Y) * (after.Y - at.Y));
            if (Math.Abs(turn) > CornerAngle)
            {
                corners.Add(points.Count);
            }

            var steps = Math.Max(1, (int)Math.Ceiling(PointMath.Distance(at.X, at.Y, after.X, after.Y) / SampleSpacing));
            for (var k = 0; k < steps; k++)
            {
                var t = (double)k / steps;
                points.Add((at.X + (after.X - at.X) * t, at.Y + (after.Y - at.Y) * t));
            }
        }

        return Straightened(CubicFitter.Fit(points, corners, closed: true, FitTolerance));
    }

    // Removes the handles of segments that are straight, so they are lines when edited.
    internal static DocumentSubPath Straightened(DocumentSubPath path)
    {
        var segments = PathShape.BuildSegments(path.Nodes, path.IsClosed);
        var straight = segments.Select(segment => IsStraight(segment)).ToList();
        var nodes = path.Nodes.Select((node, i) =>
        {
            var keepIn = node.HasIn && !straight[(i - 1 + straight.Count) % straight.Count];
            var keepOut = node.HasOut && !straight[i];
            return new DocumentNode(
                node.X,
                node.Y,
                keepIn ? node.InX : null,
                keepIn ? node.InY : null,
                keepOut ? node.OutX : null,
                keepOut ? node.OutY : null,
                keepIn && keepOut ? node.Type : NodeType.Corner);
        });
        return new DocumentSubPath([.. nodes], path.IsClosed);
    }

    private static bool IsStraight(Cubic curve)
    {
        var dx = curve.P3.X - curve.P0.X;
        var dy = curve.P3.Y - curve.P0.Y;
        var length = PointMath.Length(dx, dy);
        return length > 0 && OnChord(curve.P1) && OnChord(curve.P2);

        bool OnChord((double X, double Y) point) => Math.Abs((point.X - curve.P0.X) * dy - (point.Y - curve.P0.Y) * dx) / length <= Noise;
    }
}
