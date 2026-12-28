using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

// The knife removes a strip, without a gap one too thin to see, along the stretches of its line that cross the area from outside to outside.
internal static partial class AreaCut
{
    private const double StripWidth = 0.01;

    // The strip goes this far past the outline, so that it surely cuts through.
    private const double Overshoot = 0.05;

    // With a gap an end is lengthened in steps of this share of half the gap, to at most this many half gaps.
    private const double EndStep = 0.125;
    private const double MaxEnd = 10;

    // Rounding must not lose a crossing exactly through a corner, and such a corner is met only once, not once per edge.
    private const double Slack = 1e-9;

    // Null if no stretch of the knife crosses the area completely.
    private static Outline? Strips(Outline area, CutTool tool)
    {
        var rings = area.SubPaths.Select(Flattened).ToList();
        var half = tool.Gap / 2;
        var stretches = tool.Lines.SelectMany(line => Crossings(line, rings, area.FillRule))
            .Select(stretch => Extended(stretch, half, rings, area.FillRule))
            .ToList();
        if (stretches.Count == 0)
        {
            return null;
        }

        var pieces = StrokeOutliner.Pieces([.. stretches.Select(Polyline)], Tip(Math.Max(tool.Gap, StripWidth), StrokeCapType.Flat));
        return Ring(BooleanEngine.Union(pieces));
    }

    private static List<(double X, double Y)> Flattened(DocumentSubPath subPath) =>
        [.. Flattening.Flatten(PathShape.SegmentsOf(subPath), subPath.IsClosed, 0, 0, BooleanEngine.Tolerance).Select(point => (point.X, point.Y))];

    // The stretches of the line that lie in the area, entering and leaving it.
    private static IEnumerable<List<(double X, double Y)>> Crossings(
        IReadOnlyList<(double X, double Y)> line, List<List<(double X, double Y)>> rings, FillRule fillRule)
    {
        // The line with a point wherever it crosses an outline.
        var points = new List<(double X, double Y)>();
        var crossings = new HashSet<int>();
        for (var i = 1; i < line.Count; i++)
        {
            var (a, b) = (line[i - 1], line[i]);
            points.Add(a);
            foreach (var at in Apart(rings.SelectMany(ring => Meetings(a, b, ring)).Order()))
            {
                crossings.Add(points.Count);
                points.Add((a.X + ((b.X - a.X) * at), a.Y + ((b.Y - a.Y) * at)));
            }
        }

        if (line.Count > 0)
        {
            points.Add(line[^1]);
        }

        var from = -1;
        var isInside = false;
        var previous = 0;
        foreach (var crossing in crossings.Order().Append(points.Count - 1))
        {
            // Between two crossings the line is inside or outside all the way.
            var inside = IsInside(Middle(points, previous, crossing), rings, fillRule);
            if (inside && !isInside)
            {
                from = crossings.Contains(previous) ? previous : -1;
            }
            else if (!inside && isInside && from >= 0)
            {
                yield return points.GetRange(from, previous - from + 1);
            }

            isInside = inside;
            previous = crossing;
        }
    }

    // Where the segment meets the edges of the ring, as shares of the segment.
    private static IEnumerable<double> Meetings((double X, double Y) a, (double X, double Y) b, List<(double X, double Y)> ring)
    {
        for (var i = 0; i < ring.Count; i++)
        {
            var (c, d) = (ring[i], ring[(i + 1) % ring.Count]);
            var (rx, ry, sx, sy) = (b.X - a.X, b.Y - a.Y, d.X - c.X, d.Y - c.Y);
            var cross = (rx * sy) - (ry * sx);
            if (cross == 0)
            {
                continue;
            }

            var t = (((c.X - a.X) * sy) - ((c.Y - a.Y) * sx)) / cross;
            var u = (((c.X - a.X) * ry) - ((c.Y - a.Y) * rx)) / cross;
            if (t >= -Slack && t < 1 - Slack && u >= -Slack && u <= 1 + Slack)
            {
                yield return Math.Max(t, 0);
            }
        }
    }

    // The ordered shares without those that are the same place.
    private static IEnumerable<double> Apart(IEnumerable<double> ordered)
    {
        var last = double.NegativeInfinity;
        foreach (var at in ordered)
        {
            if (at - last > Slack)
            {
                yield return at;
            }

            last = at;
        }
    }

    private static (double X, double Y) Middle(List<(double X, double Y)> points, int from, int to)
    {
        var at = from + ((to - from) / 2);
        var next = Math.Min(at + 1, to);
        return ((points[at].X + points[next].X) / 2, (points[at].Y + points[next].Y) / 2);
    }

    private static bool IsInside((double X, double Y) point, List<List<(double X, double Y)>> rings, FillRule fillRule)
    {
        var winding = 0;
        var crossed = 0;
        foreach (var ring in rings)
        {
            for (var i = 0; i < ring.Count; i++)
            {
                var (a, b) = (ring[i], ring[(i + 1) % ring.Count]);
                if ((a.Y <= point.Y) != (b.Y <= point.Y) && a.X + ((point.Y - a.Y) / (b.Y - a.Y) * (b.X - a.X)) > point.X)
                {
                    crossed++;
                    winding += b.Y > a.Y ? 1 : -1;
                }
            }
        }

        return fillRule == FillRule.EvenOdd ? crossed % 2 == 1 : winding != 0;
    }

    // The ends go a little past the outline. A wide strip has to go on until both corners of its flat end are outside,
    // or a sliver stays where the knife meets an edge at an angle. It never goes on into the area again.
    private static List<(double X, double Y)> Extended(
        List<(double X, double Y)> stretch, double half, List<List<(double X, double Y)>> rings, FillRule fillRule)
    {
        (double X, double Y) Past((double X, double Y) end, (double X, double Y) before)
        {
            var (dx, dy) = (end.X - before.X, end.Y - before.Y);
            var length = PointMath.Length(dx, dy);
            if (length == 0)
            {
                return end;
            }

            (dx, dy) = (dx / length, dy / length);
            (double X, double Y) At(double distance, double aside) =>
                (end.X + (dx * distance) - (dy * aside), end.Y + (dy * distance) + (dx * aside));

            var reach = Overshoot;
            while (half > 0 && reach < half * MaxEnd
                && (IsInside(At(reach, half), rings, fillRule) || IsInside(At(reach, -half), rings, fillRule))
                && !IsInside(At(reach + (half * EndStep), 0), rings, fillRule))
            {
                reach += half * EndStep;
            }

            return At(reach, 0);
        }

        var clean = stretch.Where((point, i) => i == 0 || point != stretch[i - 1]).ToList();
        if (clean.Count < 2)
        {
            return clean;
        }

        clean[0] = Past(clean[0], clean[1]);
        clean[^1] = Past(clean[^1], clean[^2]);
        return clean;
    }
}
