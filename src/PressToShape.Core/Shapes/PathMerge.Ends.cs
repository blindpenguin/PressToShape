using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

// Closing a line and joining two lines at their picked ends.
public static partial class PathMerge
{
    // A picked end of an open line: of which path, which sub-path, at its start or at its end, and its rank.
    private readonly record struct LineEnd(int Path, int SubPath, bool AtStart, int Rank);

    // The two picked ends, when exactly two nodes are picked and both are ends of open lines that can become one node. The one on the
    // earlier path and line, and on one line its start, comes first.
    private static (LineEnd First, LineEnd Second)? EndsOf(IReadOnlyList<MergePath> paths)
    {
        if (paths.Sum(path => path.Picks.Count) != 2)
        {
            return null;
        }

        var ends = new List<LineEnd>();
        for (var p = 0; p < paths.Count; p++)
        {
            var path = paths[p].Path;
            foreach (var (index, rank) in paths[p].Picks.OrderBy(pick => pick.Key))
            {
                var (subPath, local) = path.Locate(index);
                var line = path.SubPaths[subPath];
                if (line.IsClosed || (local != 0 && local != line.Nodes.Length - 1))
                {
                    return null;
                }

                ends.Add(new LineEnd(p, subPath, local == 0, rank));
            }
        }

        // The two ends of a line with two nodes are neighbors, and merging them would leave one node.
        var sameLine = ends[0].Path == ends[1].Path && ends[0].SubPath == ends[1].SubPath;
        return sameLine && paths[ends[0].Path].Path.SubPaths[ends[0].SubPath].Nodes.Length < 3 ? null : (ends[0], ends[1]);
    }

    private static MergeResult MergeEnds(IReadOnlyList<MergePath> paths, LineEnd upper, LineEnd lower, MergeTargetType target)
    {
        var path = paths[upper.Path].Path;
        var subPaths = path.ToDocumentSubPaths().ToList();
        var line = subPaths[upper.SubPath];
        var upperIsFirst = upper.Rank <= lower.Rank;

        if (upper.Path == lower.Path && upper.SubPath == lower.SubPath)
        {
            subPaths[upper.SubPath] = Close(line, upperIsFirst, target);
            var closed = path.Rebuilt(subPaths, path.FillRule);
            return new MergeResult([closed], null, [new MergedNode(path.Id, closed.FirstNodeIndex(upper.SubPath))]);
        }

        var source = paths[lower.Path].Path;
        var scale = source.Appearance.StrokeWidth / path.Appearance.StrokeWidth;
        scale = double.IsFinite(scale) && scale > 0 ? scale : 1;
        var others = upper.Path == lower.Path
            ? subPaths
            : source.ToDocumentSubPaths().Select(subPath => Scaled(InFrameOf(path, source, subPath), scale)).ToList();
        var other = others[lower.SubPath];

        // The joined line runs the way the upper one does, so the other one is turned to meet it.
        var atEnd = !upper.AtStart;
        var turned = lower.AtStart == atEnd ? other : PathExtension.Reversed(other);
        var (before, after) = atEnd ? (line, turned) : (turned, line);
        var beforeIsFirst = atEnd == upperIsFirst;
        var (joined, meeting) = Join(before, after, beforeIsFirst, target);

        subPaths[upper.SubPath] = joined;
        var index = upper.SubPath;
        Guid? removed = null;
        if (upper.Path == lower.Path)
        {
            subPaths.RemoveAt(lower.SubPath);
            index -= lower.SubPath < upper.SubPath ? 1 : 0;
        }
        else
        {
            subPaths.AddRange(others.Where((_, i) => i != lower.SubPath));
            removed = source.Id;
        }

        var result = path.Rebuilt(subPaths, path.FillRule);
        return new MergeResult([result], removed, [new MergedNode(path.Id, result.FirstNodeIndex(index) + meeting)]);
    }

    // The line closed, its two ends one node at the start.
    private static DocumentSubPath Close(DocumentSubPath line, bool startIsFirst, MergeTargetType target)
    {
        var (start, end) = (line.Nodes[0], line.Nodes[^1]);
        var count = line.Nodes.Count - 1;
        var node = Merged([(start, (startIsFirst ? 0 : 1, 0)), (end, (startIsFirst ? 1 : 0, 0))], end, start, target);
        var nodes = line.Nodes.Take(count).ToList();
        nodes[0] = node;

        var widths = line.Widths.Where(point => point.Position > 0 && point.Position < count).ToList();
        if (!line.Widths.IsEmpty)
        {
            var lengths = new ArcLengths(PathShape.SegmentsOf(line));
            var factor = Chosen(PathExtension.FactorAt(line, lengths, 0), PathExtension.FactorAt(line, lengths, count), startIsFirst, target);
            widths.Insert(0, new WidthPoint(0, factor));
        }

        return new DocumentSubPath(nodes, isClosed: true) { Widths = [.. widths] };
    }

    // The first line followed by the second one, with one node where the end of the first and the start of the second were.
    private static (DocumentSubPath Line, int Meeting) Join(DocumentSubPath before, DocumentSubPath after, bool beforeIsFirst, MergeTargetType target)
    {
        var (end, start) = (before.Nodes[^1], after.Nodes[0]);
        var offset = before.Nodes.Count - 1;
        var nodes = before.Nodes.Take(offset).ToList();
        nodes.Add(Merged([(end, (beforeIsFirst ? 0 : 1, 0)), (start, (beforeIsFirst ? 1 : 0, 0))], end, start, target));
        nodes.AddRange(after.Nodes.Skip(1));
        var joined = new DocumentSubPath(nodes);
        if (before.Widths.IsEmpty && after.Widths.IsEmpty)
        {
            return (joined, offset);
        }

        var factor = Chosen(
            PathExtension.FactorAt(before, new ArcLengths(PathShape.SegmentsOf(before)), offset),
            PathExtension.FactorAt(after, new ArcLengths(PathShape.SegmentsOf(after)), 0),
            beforeIsFirst,
            target);

        // A side without width points has its plain width up to the meeting.
        var widths = new List<WidthPoint>(before.Widths.IsEmpty ? [new WidthPoint(0, 1)] : before.Widths.Where(point => point.Position < offset));
        widths.Add(new WidthPoint(offset, factor));
        widths.AddRange(after.Widths.IsEmpty
            ? [new WidthPoint(nodes.Count - 1, 1)]
            : after.Widths.Where(point => point.Position > 0).Select(point => new WidthPoint(point.Position + offset, point.Factor)));
        return (PathExtension.Limited(joined, widths), offset);
    }

    private static double Chosen(double a, double b, bool aIsFirst, MergeTargetType target) => target switch
    {
        MergeTargetType.First => aIsFirst ? a : b,
        MergeTargetType.Last => aIsFirst ? b : a,
        _ => (a + b) / 2,
    };

    // A line of one path, in the frame of another one, so that it stays where it is on the screen.
    private static DocumentSubPath InFrameOf(PathShape frame, PathShape source, DocumentSubPath line)
    {
        (double X, double Y) Move(double x, double y)
        {
            var (screenX, screenY) = source.FromLocal(x, y);
            return frame.ToLocal(screenX, screenY);
        }

        var nodes = line.Nodes.Select(node =>
        {
            var anchor = Move(node.X, node.Y);
            var arriving = node.HasIn ? Move(node.InX!.Value, node.InY!.Value) : ((double X, double Y)?)null;
            var leaving = node.HasOut ? Move(node.OutX!.Value, node.OutY!.Value) : ((double X, double Y)?)null;
            return new DocumentNode(anchor.X, anchor.Y, arriving?.X, arriving?.Y, leaving?.X, leaving?.Y, node.Type);
        }).ToList();
        return new DocumentSubPath(nodes, line.IsClosed) { Widths = line.Widths };
    }

    // The widths of a line as they are under another stroke width, so it looks as thick as before.
    private static DocumentSubPath Scaled(DocumentSubPath line, double scale)
    {
        if (Math.Abs(scale - 1) <= WidthReduction.Tolerance)
        {
            return line;
        }

        var segments = line.IsClosed ? line.Nodes.Count : line.Nodes.Count - 1;
        IEnumerable<WidthPoint> widths = line.Widths.IsEmpty
            ? line.IsClosed ? [new WidthPoint(0, 1)] : [new WidthPoint(0, 1), new WidthPoint(segments, 1)]
            : line.Widths;
        return new DocumentSubPath(line.Nodes, line.IsClosed)
        {
            Widths = [.. widths.Select(point => new WidthPoint(point.Position, Math.Min(point.Factor * scale, WidthPoint.MaxFactor)))],
        };
    }
}
