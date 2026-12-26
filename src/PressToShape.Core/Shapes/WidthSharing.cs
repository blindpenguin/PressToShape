using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>
/// The width points of one line by their share of its length (0 to 1), so they can be given to lines of another shape and length.
/// </summary>
public static class WidthSharing
{
    /// <summary>The points of the line, each with its share of the length.</summary>
    public static ImmutableArray<(double Share, double Factor)> Of(DocumentSubPath line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Widths.IsEmpty)
        {
            return [];
        }

        var lengths = new ArcLengths(PathShape.SegmentsOf(line));
        return [.. line.Widths.Select(point => (lengths.Total > 0 ? lengths.LengthAt(point.Position) / lengths.Total : 0, point.Factor))];
    }

    /// <summary>The path with the points on each of its lines. No points remove those of the path.</summary>
    public static PathShape Apply(PathShape path, IReadOnlyList<(double Share, double Factor)> points)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(points);

        return WidthEditing.Replaced(path, path.ToDocumentSubPaths().Select(line => On(line, points)).ToList());
    }

    private static ImmutableArray<WidthPoint> On(DocumentSubPath line, IReadOnlyList<(double Share, double Factor)> points)
    {
        var segments = PathShape.SegmentsOf(line);
        var lengths = new ArcLengths(segments);
        return
        [
            .. points
                .Select(point => (Position: lengths.PositionAt(point.Share * lengths.Total), point.Factor))

                // The end of a closed line is its start.
                .Select(point => new WidthPoint(line.IsClosed && point.Position >= segments.Count ? 0 : point.Position, point.Factor))
                .DistinctBy(point => point.Position)
                .OrderBy(point => point.Position),
        ];
    }
}
