using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>Makes lines of curve segments.</summary>
internal static class CutPaths
{
    /// <summary>An open sub-path of the segments, which follow one another. A straight segment gets no handles.</summary>
    public static DocumentSubPath FromSegments(IReadOnlyList<Cubic> segments)
    {
        var nodes = new List<DocumentNode>(segments.Count + 1);
        for (var i = 0; i <= segments.Count; i++)
        {
            var into = i > 0 && !IsLine(segments[i - 1]) ? segments[i - 1].P2 : ((double X, double Y)?)null;
            var outward = i < segments.Count && !IsLine(segments[i]) ? segments[i].P1 : ((double X, double Y)?)null;
            var (x, y) = i < segments.Count ? segments[i].P0 : segments[i - 1].P3;
            var corner = new DocumentNode(x, y, into?.X, into?.Y, outward?.X, outward?.Y);
            var type = NodeTypes.Derive(corner);
            nodes.Add(type == NodeType.Corner ? corner : new DocumentNode(x, y, into?.X, into?.Y, outward?.X, outward?.Y, type));
        }

        return new DocumentSubPath(nodes);
    }

    private static bool IsLine(Cubic segment) => segment.P1 == segment.P0 && segment.P2 == segment.P3;
}
