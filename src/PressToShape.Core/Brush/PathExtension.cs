using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Brush;

/// <summary>Where a stroke takes up an open line.</summary>
/// <param name="AtStart">Whether it is the start of the line that is carried on, not its end.</param>
/// <param name="Position">Where the line is cut: the segment index plus the share of its length, counted from the start of the line.</param>
/// <param name="IsTail">Whether the cut lies before the end, so the part behind it is replaced.</param>
/// <param name="Point">The point of the cut.</param>
/// <param name="Direction">The unit direction of the line there, towards the end that is carried on.</param>
public readonly record struct BrushExtendHit(bool AtStart, double Position, bool IsTail, (double X, double Y) Point, (double X, double Y) Direction);

/// <summary>
/// Carries on an open line with a brush stroke: finds the end a stroke starts at, cuts the line there and puts the pieces together.
/// The lines are sub-paths as they stand on the screen, so a rotated path has its rotation applied first.
/// </summary>
public static partial class PathExtension
{
    /// <summary>Whether the path is one open line, which a stroke can carry on.</summary>
    public static bool IsSimpleOpen(PathShape path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return path.SubPaths is [{ IsClosed: false }];
    }

    /// <summary>
    /// The end of the line within <paramref name="endReach"/> of the point, or else the place within <paramref name="grab"/> of the
    /// line that is at most <paramref name="backReach"/> of its length before an end. Null when there is neither.
    /// </summary>
    public static BrushExtendHit? Find(DocumentSubPath line, double x, double y, double endReach, double grab, double backReach)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.IsClosed || !double.IsFinite(x) || !double.IsFinite(y))
        {
            return null;
        }

        var segments = PathShape.SegmentsOf(line);
        var lengths = new ArcLengths(segments);
        var (first, last) = (line.Nodes[0], line.Nodes[^1]);
        var toStart = PointMath.Distance(first.X, first.Y, x, y);
        var toEnd = PointMath.Distance(last.X, last.Y, x, y);
        if (Math.Min(toStart, toEnd) <= endReach)
        {
            var atStart = toStart < toEnd;
            var end = atStart ? first : last;
            return new BrushExtendHit(atStart, atStart ? 0 : segments.Count, IsTail: false, (end.X, end.Y), Heading(segments, atStart ? 0 : segments.Count, atStart));
        }

        var best = (Distance: double.PositiveInfinity, Segment: 0, T: 0.0);
        for (var i = 0; i < segments.Count; i++)
        {
            var t = Bezier.NearestParameter(segments[i], x, y);
            var point = Bezier.Point(segments[i], t);
            var distance = PointMath.Distance(point.X, point.Y, x, y);
            if (distance < best.Distance)
            {
                best = (distance, i, t);
            }
        }

        if (best.Distance > grab)
        {
            return null;
        }

        var position = best.Segment + lengths.ShareAt(best.Segment, best.T);
        var along = lengths.LengthAt(position);
        var fromStart = along <= lengths.Total - along;
        var back = fromStart ? along : lengths.Total - along;

        // Something of the line has to stay.
        var kept = lengths.Total - back;
        return back <= backReach && kept > grab
            ? new BrushExtendHit(fromStart, position, IsTail: true, Bezier.Point(segments[best.Segment], best.T), Heading(segments, position, fromStart))
            : null;
    }

    /// <summary>The line turned so that the end being carried on is its last node, and cut at the hit.</summary>
    public static DocumentSubPath Trim(DocumentSubPath line, BrushExtendHit hit)
    {
        ArgumentNullException.ThrowIfNull(line);
        var turned = hit.AtStart ? Reversed(line) : line;
        var count = turned.Nodes.Count - 1;
        var position = hit.AtStart ? count - hit.Position : hit.Position;
        if (position >= count)
        {
            return turned;
        }

        var segments = PathShape.SegmentsOf(turned);
        var lengths = new ArcLengths(segments);
        var segment = (int)Math.Max(0, position);
        var share = position - segment;
        var nodes = turned.Nodes.Take(segment + 1).ToList();
        if (share > 0)
        {
            var (from, to) = (turned.Nodes[segment], turned.Nodes[segment + 1]);
            var curved = from.HasOut || to.HasIn;
            var left = Bezier.Split(segments[segment], lengths.ParameterAt(segment, share)).Left;
            if (curved)
            {
                nodes[segment] = new DocumentNode(from.X, from.Y, from.InX, from.InY, left.P1.X, left.P1.Y, NodeType.Corner);
            }

            nodes.Add(new DocumentNode(left.P3.X, left.P3.Y, curved ? left.P2.X : null, curved ? left.P2.Y : null));
        }

        if (nodes.Count < 2)
        {
            return turned;
        }

        var widths = turned.Widths
            .Where(point => point.Position < position)
            .Select(point => point.Position > segment ? new WidthPoint(segment + ((point.Position - segment) / share), point.Factor) : point)
            .ToList();
        if (!turned.Widths.IsEmpty)
        {
            widths.Add(new WidthPoint(nodes.Count - 1, FactorAt(turned, lengths, position)));
        }

        return new DocumentSubPath(nodes) { Widths = [.. Ordered(widths)] };
    }

    // The width factor at a position: straight between the width points, and as the outer ones beyond them.
    internal static double FactorAt(DocumentSubPath line, ArcLengths lengths, double position)
    {
        var widths = line.Widths;
        if (widths.IsEmpty)
        {
            return 1;
        }

        var at = lengths.LengthAt(position);
        if (at <= lengths.LengthAt(widths[0].Position))
        {
            return widths[0].Factor;
        }

        for (var i = 1; i < widths.Length; i++)
        {
            var end = lengths.LengthAt(widths[i].Position);
            if (at <= end)
            {
                var start = lengths.LengthAt(widths[i - 1].Position);
                var t = end > start ? (at - start) / (end - start) : 1;
                return widths[i - 1].Factor + ((widths[i].Factor - widths[i - 1].Factor) * t);
            }
        }

        return widths[^1].Factor;
    }

    // Two width points cannot share a place; the later one, which was added for the place, stays.
    private static List<WidthPoint> Ordered(IEnumerable<WidthPoint> points)
    {
        var result = new List<WidthPoint>();
        foreach (var point in points.OrderBy(point => point.Position))
        {
            if (result.Count > 0 && point.Position <= result[^1].Position)
            {
                result[^1] = point;
            }
            else
            {
                result.Add(point);
            }
        }

        return result;
    }

    // The direction of the line at the position, towards its start or its end.
    private static (double X, double Y) Heading(IReadOnlyList<Cubic> segments, double position, bool towardsStart)
    {
        var segment = Math.Clamp((int)position, 0, segments.Count - 1);
        var t = Math.Clamp(position - segment, 0, 1);
        var a = Bezier.Point(segments[segment], Math.Max(0, t - 0.02));
        var b = Bezier.Point(segments[segment], Math.Min(1, t + 0.02));
        var (x, y) = towardsStart ? (a.X - b.X, a.Y - b.Y) : (b.X - a.X, b.Y - a.Y);
        var length = PointMath.Length(x, y);
        return length > 0 ? (x / length, y / length) : (0, 0);
    }

    internal static DocumentSubPath Reversed(DocumentSubPath line) => new(
        [.. line.Nodes.Reverse().Select(node => new DocumentNode(node.X, node.Y, node.OutX, node.OutY, node.InX, node.InY, node.Type))])
    {
        Widths = WidthRemap.Reversed(line.Widths, line.Nodes.Count - 1, isClosed: false),
    };
}
