using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>
/// Cuts an outline along its center: the eraser removes the stretches under its tip, the knife breaks it where it crosses, leaving out its gap there, and the
/// scissors at the point. A closed line broken once opens there.
/// </summary>
internal static class LineCut
{
    // Lines shorter than this, in document units, are crumbs and are dropped.
    private const double MinLength = 1;

    // The line is looked at in steps of this length or less, but at no more places than this per segment.
    private const double Step = 1;
    private const int MaxSteps = 2000;
    private const int Bisections = 30;

    /// <summary>The lines the sub-path becomes, all open. <c>null</c> if the tool does not reach it.</summary>
    public static IReadOnlyList<DocumentSubPath>? Cut(DocumentSubPath subPath, CutTool tool)
    {
        var segments = PathShape.SegmentsOf(subPath);
        var lengths = new ArcLengths(segments);
        var total = lengths.Total;
        if (!(total > 0))
        {
            return null;
        }

        var removed = tool.Type switch
        {
            CutType.Erase => Covered(segments, lengths, tool),
            CutType.Slice => Crossed(segments, lengths, tool),
            _ => [Nearest(segments, lengths, tool.Lines[0][0])],
        };

        // The ends of an open line cannot be broken.
        if (!subPath.IsClosed && tool.Type != CutType.Erase)
        {
            // A stretch the knife's gap widened counts by its middle, where the crossing is.
            removed = removed.Where(cut => (cut.From + cut.To) / 2 is var at && at >= MinLength && at <= total - MinLength).ToList();
        }

        if (removed.Count == 0)
        {
            return null;
        }

        return [.. Kept(Merged(removed), total, subPath.IsClosed)
            .Where(stretch => stretch.To - stretch.From >= MinLength)
            .Select(stretch => Slice(subPath, segments, lengths, stretch.From, stretch.To))];
    }

    /// <summary>The nearest distance from the point to the line of the sub-path.</summary>
    public static double Distance(DocumentSubPath subPath, (double X, double Y) point) =>
        PathShape.SegmentsOf(subPath).Min(segment =>
        {
            var (x, y) = Bezier.Point(segment, Bezier.NearestParameter(segment, point.X, point.Y));
            return PointMath.Distance(x, y, point.X, point.Y);
        });

    private static int Steps(ArcLengths lengths, int segment, double step) =>
        Math.Clamp((int)Math.Ceiling((lengths.LengthAt(segment + 1) - lengths.LengthAt(segment)) / step), 8, MaxSteps);

    private static double LengthOf(ArcLengths lengths, int segment, double t) =>
        lengths.LengthAt(segment + lengths.ShareAt(segment, t));

    // The stretches within the radius of the eraser's trail.
    private static List<(double From, double To)> Covered(IReadOnlyList<Cubic> segments, ArcLengths lengths, CutTool tool)
    {
        var result = new List<(double From, double To)>();
        var step = Math.Clamp(tool.Radius / 4, 0.1, Step);
        for (var i = 0; i < segments.Count; i++)
        {
            var segment = segments[i];
            bool Under(double t)
            {
                var point = Bezier.Point(segment, t);
                return tool.Lines.Any(trail => DistanceToTrail(point, trail) <= tool.Radius);
            }

            double Edge(double outside, double inside)
            {
                for (var k = 0; k < Bisections; k++)
                {
                    var middle = (outside + inside) / 2;
                    (outside, inside) = Under(middle) ? (outside, middle) : (middle, inside);
                }

                return (outside + inside) / 2;
            }

            var steps = Steps(lengths, i, step);
            var was = Under(0);
            var from = was ? 0.0 : double.NaN;
            for (var k = 1; k <= steps; k++)
            {
                var t = (double)k / steps;
                var now = Under(t);
                if (now && !was)
                {
                    from = Edge((double)(k - 1) / steps, t);
                }
                else if (!now && was)
                {
                    result.Add((LengthOf(lengths, i, from), LengthOf(lengths, i, Edge(t, (double)(k - 1) / steps))));
                }

                was = now;
            }

            if (was)
            {
                result.Add((LengthOf(lengths, i, from), LengthOf(lengths, i, 1)));
            }
        }

        return result;
    }

    private static double DistanceToTrail((double X, double Y) point, IReadOnlyList<(double X, double Y)> trail)
    {
        if (trail.Count == 1)
        {
            return PointMath.Distance(point.X, point.Y, trail[0].X, trail[0].Y);
        }

        var best = double.PositiveInfinity;
        for (var i = 1; i < trail.Count; i++)
        {
            var (a, b) = (trail[i - 1], trail[i]);
            var (dx, dy) = (b.X - a.X, b.Y - a.Y);
            var size = (dx * dx) + (dy * dy);
            var t = size == 0 ? 0 : Math.Clamp((((point.X - a.X) * dx) + ((point.Y - a.Y) * dy)) / size, 0, 1);
            best = Math.Min(best, PointMath.Distance(point.X, point.Y, a.X + (dx * t), a.Y + (dy * t)));
        }

        return best;
    }

    // The places where the knife crosses the line.
    private static List<(double From, double To)> Crossed(IReadOnlyList<Cubic> segments, ArcLengths lengths, CutTool tool)
    {
        var result = new List<(double From, double To)>();
        for (var i = 0; i < segments.Count; i++)
        {
            var steps = Steps(lengths, i, Step);
            var a = segments[i].P0;
            for (var k = 1; k <= steps; k++)
            {
                var b = Bezier.Point(segments[i], (double)k / steps);
                foreach (var line in tool.Lines)
                {
                    for (var j = 1; j < line.Count; j++)
                    {
                        var (c, d) = (line[j - 1], line[j]);
                        var (rx, ry, sx, sy) = (b.X - a.X, b.Y - a.Y, d.X - c.X, d.Y - c.Y);
                        var cross = (rx * sy) - (ry * sx);
                        if (cross == 0)
                        {
                            continue;
                        }

                        var t = (((c.X - a.X) * sy) - ((c.Y - a.Y) * sx)) / cross;
                        var u = (((c.X - a.X) * ry) - ((c.Y - a.Y) * rx)) / cross;
                        if (t >= 0 && t < 1 && u >= 0 && u < 1)
                        {
                            var at = LengthOf(lengths, i, (k - 1 + t) / steps);
                            result.Add((at - (tool.Gap / 2), at + (tool.Gap / 2)));
                        }
                    }
                }

                a = b;
            }
        }

        return result;
    }

    private static (double From, double To) Nearest(IReadOnlyList<Cubic> segments, ArcLengths lengths, (double X, double Y) point)
    {
        var found = segments.Select((segment, i) =>
        {
            var t = Bezier.NearestParameter(segment, point.X, point.Y);
            var (x, y) = Bezier.Point(segment, t);
            return (Index: i, T: t, Distance: PointMath.Distance(x, y, point.X, point.Y));
        }).MinBy(candidate => candidate.Distance);
        var at = LengthOf(lengths, found.Index, found.T);
        return (at, at);
    }

    private static List<(double From, double To)> Merged(List<(double From, double To)> stretches)
    {
        var result = new List<(double From, double To)>();
        foreach (var stretch in stretches.OrderBy(stretch => stretch.From))
        {
            if (result.Count > 0 && stretch.From <= result[^1].To + 1e-6)
            {
                result[^1] = (result[^1].From, Math.Max(result[^1].To, stretch.To));
            }
            else
            {
                result.Add(stretch);
            }
        }

        return result;
    }

    // What lies between the removed stretches. On a closed line the last one runs over the start to the first.
    private static IEnumerable<(double From, double To)> Kept(List<(double From, double To)> removed, double total, bool isClosed)
    {
        for (var i = 1; i < removed.Count; i++)
        {
            yield return (removed[i - 1].To, removed[i].From);
        }

        if (isClosed)
        {
            yield return (removed[^1].To, removed[0].From + total);
        }
        else
        {
            yield return (0, removed[0].From);
            yield return (removed[^1].To, total);
        }
    }

    private static DocumentSubPath Slice(DocumentSubPath source, IReadOnlyList<Cubic> segments, ArcLengths lengths, double from, double to)
    {
        var count = segments.Count;
        var total = lengths.Total;
        var taken = new List<Cubic>();
        for (var i = 0; i < 2 * count; i++)
        {
            var index = i % count;
            var lap = i < count ? 0 : total;
            var start = lengths.LengthAt(index) + lap;
            var end = lengths.LengthAt(index + 1) + lap;
            var a = Math.Max(from, start);
            var b = Math.Min(to, end);
            if (b - a <= 1e-6)
            {
                continue;
            }

            double Parameter(double length) => length <= start + 1e-6 ? 0
                : length >= end - 1e-6 ? 1
                : lengths.ParameterAt(index, (length - start) / (end - start));

            var (low, high) = (Parameter(a), Parameter(b));
            var piece = segments[index];
            if (high < 1)
            {
                piece = Bezier.Split(piece, high).Left;
            }

            if (low > 0)
            {
                piece = Bezier.Split(piece, low / high).Right;
            }

            taken.Add(piece);
        }

        var result = CutPaths.FromSegments(taken);
        return source.Widths.IsEmpty
            ? result
            : result with { Widths = WidthRemap.Slice(source.Widths, lengths, source.IsClosed, from, to, new ArcLengths(taken)) };
    }
}
