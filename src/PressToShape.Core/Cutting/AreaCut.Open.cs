using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

// An open path with a fill has no outline on the side that closes its fill, and its pieces get none there either.
internal static partial class AreaCut
{
    // How far a cut edge may be from the closing side and still be it.
    private const double OnSide = 0.15;

    private static List<DocumentSubPath> Opened(List<DocumentSubPath> piece, List<DocumentSubPath> sources)
    {
        var sides = sources.Where(source => !source.IsClosed)
            .Select(source => ((source.Nodes[^1].X, source.Nodes[^1].Y), (source.Nodes[0].X, source.Nodes[0].Y)))
            .Where(side => side.Item1 != side.Item2)
            .ToList();
        return sides.Count == 0 ? piece : [.. piece.SelectMany(ring => Opened(ring, sides))];
    }

    private static IEnumerable<DocumentSubPath> Opened(DocumentSubPath ring, List<((double X, double Y) From, (double X, double Y) To)> sides)
    {
        var segments = PathShape.SegmentsOf(ring);
        var isOnSide = segments.Select(segment => sides.Any(side =>
            Distance(segment.P0, side) <= OnSide && Distance(segment.P3, side) <= OnSide && Distance(Bezier.Point(segment, 0.5), side) <= OnSide))
            .ToList();
        var first = isOnSide.IndexOf(true);
        if (first < 0)
        {
            yield return ring;
            yield break;
        }

        // From the segment after a removed one on, every run of other segments is one open line.
        var run = new List<Cubic>();
        for (var i = 1; i <= segments.Count; i++)
        {
            var at = (first + i) % segments.Count;
            if (!isOnSide[at])
            {
                run.Add(segments[at]);
                continue;
            }

            if (run.Count > 0)
            {
                yield return CutPaths.FromSegments(run);
                run.Clear();
            }
        }
    }

    private static double Distance((double X, double Y) point, ((double X, double Y) From, (double X, double Y) To) side)
    {
        var (dx, dy) = (side.To.X - side.From.X, side.To.Y - side.From.Y);
        var t = System.Math.Clamp((((point.X - side.From.X) * dx) + ((point.Y - side.From.Y) * dy)) / ((dx * dx) + (dy * dy)), 0, 1);
        return PointMath.Distance(point.X, point.Y, side.From.X + (dx * t), side.From.Y + (dy * t));
    }
}
