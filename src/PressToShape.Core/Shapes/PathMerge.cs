using System;
using System.Collections.Generic;
using System.Linq;

namespace PressToShape.Core.Shapes;

/// <summary>A path with picked nodes: the flat index of each (see <see cref="PathShape.Locate"/>) and its rank in the order of picking.</summary>
public sealed record MergePath(PathShape Path, IReadOnlyDictionary<int, int> Picks);

/// <summary>A node that a merge made.</summary>
public readonly record struct MergedNode(Guid ShapeId, int Index);

/// <summary>What a merge changed. <see cref="Removed"/> is the path that was taken up by another one, if any.</summary>
public sealed record MergeResult(IReadOnlyList<PathShape> Changed, Guid? Removed, IReadOnlyList<MergedNode> Merged);

/// <summary>
/// Merges picked nodes. Two ends of open lines close one line or join two. Otherwise each stretch of picked neighbors becomes one node.
/// Of nodes with the same rank, the one that comes earlier along the line, or lies on the earlier path, counts as picked first.
/// </summary>
public static partial class PathMerge
{
    /// <summary>
    /// The merge of the picked nodes, or <c>null</c> when there is nothing to merge or a line would be left with a single node.
    /// </summary>
    /// <param name="paths">The paths with picked nodes, the upper one first. Two of them are joined only if the caller allows it.</param>
    /// <param name="target">Where the merged nodes sit.</param>
    public static MergeResult? Merge(IReadOnlyList<MergePath> paths, MergeTargetType target)
    {
        ArgumentNullException.ThrowIfNull(paths);
        return EndsOf(paths) is { } ends ? MergeEnds(paths, ends.First, ends.Second, target) : Collapse(paths, target);
    }

    private static MergeResult? Collapse(IReadOnlyList<MergePath> paths, MergeTargetType target)
    {
        var changed = new List<PathShape>();
        var merged = new List<MergedNode>();
        foreach (var (path, picks) in paths)
        {
            var subPaths = path.ToDocumentSubPaths().ToList();
            var made = new List<(int SubPath, int Local)>();
            var flat = 0;
            for (var s = 0; s < subPaths.Count; s++)
            {
                var subPath = subPaths[s];
                var count = subPath.Nodes.Count;
                var picked = Enumerable.Range(0, count).Where(i => picks.ContainsKey(flat + i)).ToHashSet();
                var stretches = Stretches(picked, count, subPath.IsClosed);
                var offset = flat;
                flat += count;
                if (stretches.Count == 0)
                {
                    continue;
                }

                if (count - stretches.Sum(stretch => stretch.Count - 1) < 2)
                {
                    return null;
                }

                var nodes = subPath.Nodes.ToList();
                var dropped = new HashSet<int>();
                var stays = new List<int>();
                foreach (var stretch in stretches)
                {
                    // At the end of an open line the last node stays, so the widths up to the end stay with it.
                    var keeper = !subPath.IsClosed && stretch[^1] == count - 1 ? stretch[^1] : stretch[0];
                    nodes[keeper] = Merged(
                        stretch.Select((local, along) => (subPath.Nodes[local], Rank: (picks[offset + local], along))).ToList(),
                        subPath.Nodes[stretch[0]],
                        subPath.Nodes[stretch[^1]],
                        target);
                    dropped.UnionWith(stretch.Where(local => local != keeper));
                    stays.Add(keeper);
                }

                var kept = Enumerable.Range(0, count).Where(i => !dropped.Contains(i)).ToList();
                subPaths[s] = new DocumentSubPath(kept.Select(i => nodes[i]).ToList(), subPath.IsClosed) { Widths = WidthRemap.Removed(subPath, kept) };
                made.AddRange(stays.Select(keeper => (s, kept.IndexOf(keeper))));
            }

            if (made.Count == 0)
            {
                continue;
            }

            var result = path.Rebuilt(subPaths, path.FillRule);
            changed.Add(result);
            merged.AddRange(made.Select(node => new MergedNode(path.Id, result.FirstNodeIndex(node.SubPath) + node.Local)));
        }

        return merged.Count == 0 ? null : new MergeResult(changed, null, merged);
    }

    // The runs of two or more picked neighbors, each in the direction of the line. On a closed line a run may go over its start.
    private static List<List<int>> Stretches(HashSet<int> picked, int count, bool isClosed)
    {
        var stretches = new List<List<int>>();
        if (picked.Count == count)
        {
            stretches.Add(Enumerable.Range(0, count).ToList());
            return stretches;
        }

        // Starting behind a node that is not picked, no run is cut in two.
        var start = isClosed ? Enumerable.Range(0, count).First(i => !picked.Contains(i)) : 0;
        var run = new List<int>();
        for (var step = 0; step <= count; step++)
        {
            var index = (start + step) % count;
            if (step < count && picked.Contains(index))
            {
                run.Add(index);
                continue;
            }

            if (run.Count > 1)
            {
                stretches.Add(run);
            }

            run = [];
        }

        return stretches;
    }

    // The one node for several: at the chosen place, with the arriving handle of one side and the leaving handle of the other, which
    // keep their shape. Smooth if the two lie on one line.
    private static DocumentNode Merged(
        IReadOnlyList<(DocumentNode Node, (int Rank, int Along) Rank)> nodes,
        DocumentNode arriving,
        DocumentNode leaving,
        MergeTargetType target)
    {
        var (x, y) = target switch
        {
            MergeTargetType.First => Place(nodes.MinBy(n => n.Rank).Node),
            MergeTargetType.Last => Place(nodes.MaxBy(n => n.Rank).Node),
            MergeTargetType.Middle => (nodes.Average(n => n.Node.X), nodes.Average(n => n.Node.Y)),
            _ => throw new ArgumentOutOfRangeException(nameof(target), target, "The target is not defined."),
        };
        var node = new DocumentNode(
            x,
            y,
            arriving.InX + (x - arriving.X),
            arriving.InY + (y - arriving.Y),
            leaving.OutX + (x - leaving.X),
            leaving.OutY + (y - leaving.Y));
        return NodeTypes.Derive(node) == NodeType.Corner
            ? node
            : new DocumentNode(node.X, node.Y, node.InX, node.InY, node.OutX, node.OutY, NodeType.Smooth);
    }

    private static (double X, double Y) Place(DocumentNode node) => (node.X, node.Y);
}
