using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>Moves the width points of a sub-path to their new positions when its segments change.</summary>
internal static class WidthRemap
{
    /// <summary>The points that still lie on a sub-path with this many segments, for example after opening a closed one.</summary>
    public static ImmutableArray<WidthPoint> Fit(ImmutableArray<WidthPoint> widths, int segmentCount, bool isClosed) =>
        [.. widths.Where(point => point.Position < segmentCount || (!isClosed && point.Position == segmentCount))];

    /// <summary>The points of a sub-path that now runs the other way. A closed sub-path keeps its first node.</summary>
    public static ImmutableArray<WidthPoint> Reversed(ImmutableArray<WidthPoint> widths, int segmentCount, bool isClosed) =>
        [.. widths
            .Select(point => new WidthPoint(isClosed && point.Position == 0 ? 0 : segmentCount - point.Position, point.Factor))
            .OrderBy(point => point.Position)];

    /// <summary>The points after a node was added on a segment, at the given share of the segment's length.</summary>
    public static ImmutableArray<WidthPoint> Inserted(ImmutableArray<WidthPoint> widths, int segment, double share) =>
        Distinct(widths.Select(point =>
        {
            var position = point.Position;
            if (position >= segment + 1)
            {
                position += 1;
            }
            else if (position > segment)
            {
                var along = position - segment;
                position = along <= share
                    ? segment + (share > 0 ? along / share : 0)
                    : segment + 1 + ((along - share) / (1 - share));
            }

            return new WidthPoint(position, point.Factor);
        }));

    /// <summary>
    /// The points after nodes were removed. A segment that joins several old ones gives each point the share of the joined lengths that
    /// lies before it. Points on the cut off ends of an open sub-path are dropped.
    /// </summary>
    /// <param name="before">The sub-path before the removal.</param>
    /// <param name="kept">The indices of the nodes that stay, in order, at least two.</param>
    public static ImmutableArray<WidthPoint> Removed(DocumentSubPath before, IReadOnlyList<int> kept)
    {
        if (before.Widths.IsEmpty || kept.Count < 2)
        {
            return [];
        }

        var lengths = new ArcLengths(PathShape.BuildSegments(before.Nodes, before.IsClosed));
        var count = lengths.SegmentCount;
        var result = new List<WidthPoint>();
        var joined = before.IsClosed ? kept.Count : kept.Count - 1;
        for (var i = 0; i < joined; i++)
        {
            var from = kept[i];
            var to = kept[(i + 1) % kept.Count];

            // The segment from the last kept node of a closed sub-path runs over its start.
            var wraps = to <= from;
            var start = lengths.LengthAt(from);
            var total = wraps ? lengths.Total - start + lengths.LengthAt(to) : lengths.LengthAt(to) - start;
            foreach (var point in before.Widths)
            {
                var position = point.Position;
                var inside = wraps ? position >= from || position < to : position >= from && position < to;

                // The end of an open sub-path belongs to the segment that ends there.
                inside |= !before.IsClosed && i == joined - 1 && position == to;
                if (!inside)
                {
                    continue;
                }

                var along = lengths.LengthAt(position) - start;
                if (along < 0)
                {
                    along += lengths.Total;
                }

                var share = total > 0 ? Math.Clamp(along / total, 0, 1) : 0;
                result.Add(new WidthPoint(i + share, point.Factor));
            }
        }

        return Fit(Distinct(result.OrderBy(point => point.Position)), joined, before.IsClosed);
    }

    /// <summary>The points of the open line cut out between two lengths, with the width the line had at both ends.</summary>
    /// <param name="widths">The points of the source.</param>
    /// <param name="before">The lengths of the source.</param>
    /// <param name="isClosed">Whether the source is closed.</param>
    /// <param name="from">Where the line starts, as a length along the source.</param>
    /// <param name="to">Where it ends. Past the length of a closed source it runs over the start.</param>
    /// <param name="after">The lengths of the new line.</param>
    public static ImmutableArray<WidthPoint> Slice(
        ImmutableArray<WidthPoint> widths, ArcLengths before, bool isClosed, double from, double to, ArcLengths after)
    {
        var total = before.Total;
        var profile = WidthProfile.Of(widths, before, isClosed);
        var inside = widths
            .SelectMany(point => new[] { 0, total }.Select(lap => (At: before.LengthAt(point.Position) + lap, point.Factor)))
            .Where(point => point.At > from && point.At < to && (isClosed || point.At < total))
            .OrderBy(point => point.At);
        var ends = new[] { (At: from, Factor: profile.FactorAt(from)) };
        var points = ends.Concat(inside).Append((At: to, Factor: profile.FactorAt(to > total ? to - total : to))).ToList();
        if (points.All(point => Math.Abs(point.Factor - 1) <= WidthReduction.Tolerance))
        {
            return [];
        }

        return Distinct(points.Select(point => new WidthPoint(after.PositionAt(Math.Clamp(point.At - from, 0, after.Total)), point.Factor)));
    }

    // Two points cannot share a place; the first one stays.
    private static ImmutableArray<WidthPoint> Distinct(IEnumerable<WidthPoint> ordered)
    {
        var result = ImmutableArray.CreateBuilder<WidthPoint>();
        foreach (var point in ordered)
        {
            if (result.Count == 0 || point.Position > result[^1].Position)
            {
                result.Add(point);
            }
        }

        return result.ToImmutable();
    }
}
