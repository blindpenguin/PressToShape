using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>
/// Cuts the area of a filled path. Its sub-paths are grouped into parts, each an outline with its holes and whatever overlaps it. Only
/// the parts the tool reaches are cut, the others keep their nodes.
/// </summary>
internal static partial class AreaCut
{
    // Pieces with less area than this, in square units, are crumbs and are dropped.
    private const double MinArea = 1;

    // An overlap of less area than this counts as none.
    private const double NoArea = 1e-3;

    /// <summary>
    /// The objects the path becomes: the first one stays the object, the others are new ones. Each is the sub-paths of one of them. Empty
    /// if nothing is left. <c>null</c> if the tool does not reach the path.
    /// </summary>
    /// <param name="path">A path without rotation.</param>
    /// <param name="tool">An eraser or a knife.</param>
    /// <param name="cancellationToken">Checked between the parts.</param>
    public static IReadOnlyList<IReadOnlyList<DocumentSubPath>>? Cut(PathShape path, CutTool tool, CancellationToken cancellationToken)
    {
        var parts = Parts(path.ToDocumentSubPaths(), path.FillRule);
        var eraser = tool.Type == CutType.Erase ? EraserArea(tool) : null;
        var opensAgain = path.Appearance.Stroke is not null;

        var kept = new List<DocumentSubPath>();
        var split = new List<IReadOnlyList<DocumentSubPath>>();
        var isReached = false;
        foreach (var part in parts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var area = new Outline(part, path.FillRule);
            var cutter = eraser ?? Strips(area, tool);
            if (cutter is null || BooleanEngine.OverlapArea(area, cutter) <= NoArea)
            {
                kept.AddRange(part);
                continue;
            }

            isReached = true;
            var rings = BooleanEngine.Compute(PathOperationType.Difference, [area, cutter], cancellationToken);
            var pieces = Pieces(rings);
            if (pieces.Count == 0)
            {
                continue;
            }

            var reach = 1.0;
            var made = pieces
                .Select(piece => WidthTransfer.Apply(part, opensAgain ? Opened(piece, part) : piece, reach, path.Appearance.StrokeWidth))
                .ToList();
            kept.AddRange(made[0]);
            split.AddRange(made.Skip(1));
        }

        if (!isReached)
        {
            return null;
        }

        // Without anything left in the object, the first split off piece takes its place.
        if (kept.Count > 0)
        {
            split.Insert(0, kept);
        }

        return split;
    }

    // The area under the eraser.
    private static Outline EraserArea(CutTool tool)
    {
        var lines = tool.Lines.Select(trail => Polyline(trail)).ToList();
        var pieces = StrokeOutliner.Pieces(lines, Tip(2 * tool.Radius, StrokeCapType.Round));
        return Ring(BooleanEngine.Union(pieces));
    }

    private static Appearance Tip(double width, StrokeCapType cap) => Appearance.Default with
    {
        Stroke = new Color(0, 0, 0, 255),
        StrokeWidth = width,
        StrokeCap = cap,
        StrokeJoin = StrokeJoinType.Round,
        Dash = StrokeDash.Solid,
    };

    private static DocumentSubPath Polyline(IReadOnlyList<(double X, double Y)> points)
    {
        var nodes = points.Select(point => new DocumentNode(point.X, point.Y)).ToList();
        if (nodes.Count == 1)
        {
            nodes.Add(nodes[0]);
        }

        return new DocumentSubPath(nodes);
    }

    private static Outline Ring(IEnumerable<IReadOnlyList<(double X, double Y)>> polygons) =>
        new([.. polygons.Where(polygon => polygon.Count >= 3)
            .Select(polygon => new DocumentSubPath([.. polygon.Select(point => new DocumentNode(point.X, point.Y))], isClosed: true))], FillRule.NonZero);

    // The sub-paths that overlap or lie in one another, in groups. The order of the first member of each group stays.
    private static List<List<DocumentSubPath>> Parts(IReadOnlyList<DocumentSubPath> subPaths, FillRule fillRule)
    {
        if (subPaths.Count == 1)
        {
            return [[subPaths[0]]];
        }

        var boxes = subPaths.Select(Box).ToList();
        var group = Enumerable.Range(0, subPaths.Count).ToArray();
        int Root(int i)
        {
            while (group[i] != i)
            {
                i = group[i] = group[group[i]];
            }

            return i;
        }

        for (var i = 0; i < subPaths.Count; i++)
        {
            for (var j = i + 1; j < subPaths.Count; j++)
            {
                if (Root(i) != Root(j)
                    && Meet(boxes[i], boxes[j])
                    && BooleanEngine.OverlapArea(new Outline([subPaths[i]], fillRule), new Outline([subPaths[j]], fillRule)) > NoArea)
                {
                    group[Root(j)] = Root(i);
                }
            }
        }

        return [.. Enumerable.Range(0, subPaths.Count).GroupBy(Root).Select(members => members.Select(i => subPaths[i]).ToList())];
    }

    private static bool Meet(Bounds a, Bounds b) =>
        a.X <= b.X + b.Width && b.X <= a.X + a.Width && a.Y <= b.Y + b.Height && b.Y <= a.Y + a.Height;

    // A box around the nodes and handles, which holds the whole curve.
    private static Bounds Box(DocumentSubPath subPath)
    {
        double left = double.PositiveInfinity, top = double.PositiveInfinity, right = double.NegativeInfinity, bottom = double.NegativeInfinity;
        foreach (var segment in PathShape.SegmentsOf(subPath))
        {
            foreach (var (x, y) in (ReadOnlySpan<(double, double)>)[segment.P0, segment.P1, segment.P2, segment.P3])
            {
                (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
            }
        }

        return new Bounds(left, top, right - left, bottom - top);
    }

    // The rings of a result as pieces, an outline with its holes each, the largest first. Crumbs are left out.
    private static List<List<DocumentSubPath>> Pieces(IReadOnlyList<DocumentSubPath> rings)
    {
        var outlines = rings.Select(ring => new Outline([ring], FillRule.NonZero)).ToList();
        var areas = outlines.Select(BooleanEngine.Area).ToList();
        var boxes = rings.Select(Box).ToList();
        var order = Enumerable.Range(0, rings.Count).OrderByDescending(i => areas[i]).ToList();

        // Every ring lies in the rings around it. An even number of them makes an outline, an odd number a hole of the innermost one.
        var depth = new int[rings.Count];
        var parent = new int[rings.Count];
        for (var at = 0; at < order.Count; at++)
        {
            var i = order[at];
            parent[i] = -1;
            for (var k = at - 1; k >= 0; k--)
            {
                var j = order[k];
                if (Meet(boxes[j], boxes[i]) && BooleanEngine.OverlapArea(outlines[j], outlines[i]) >= areas[i] / 2)
                {
                    (parent[i], depth[i]) = (j, depth[j] + 1);
                    break;
                }
            }
        }

        var result = new List<List<DocumentSubPath>>();
        foreach (var i in order.Where(i => depth[i] % 2 == 0 && areas[i] >= MinArea))
        {
            var piece = new List<DocumentSubPath> { rings[i] };
            piece.AddRange(order.Where(j => depth[j] % 2 == 1 && parent[j] == i && areas[j] >= MinArea).Select(j => rings[j]));
            result.Add(piece);
        }

        return result;
    }
}
