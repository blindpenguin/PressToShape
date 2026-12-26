using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Mirroring;

/// <summary>Joins a path with its reflection into seamless outlines.</summary>
public static class AxisJoin
{
    // The points a curve is measured with.
    private const int Samples = 16;

    /// <summary>
    /// The path joined with its reflection, without rotation, with the id, name, flags, appearance and fill rule of the path. If parts of
    /// the path lie on both sides of the axis, only the parts on <paramref name="keep"/> are used; a path on one side only is used whole,
    /// whatever the side. Returns <c>null</c> if the path neither touches nor crosses the axis, or lies all along it.
    /// </summary>
    /// <exception cref="ArgumentException">The result has more sub-paths than a path can hold.</exception>
    public static PathShape? Join(PathShape path, MirrorAxis axis, MirrorSide keep)
    {
        ArgumentNullException.ThrowIfNull(path);

        var chains = ChainsOf(path, axis);
        var crosses = chains.Any(c => c.Side > 0) && chains.Any(c => c.Side < 0);
        if (!crosses && !chains.Any(c => c.StartOnAxis || c.EndOnAxis))
        {
            return null;
        }

        var side = keep == MirrorSide.Positive ? 1 : -1;
        var subPaths = new List<DocumentSubPath>();
        foreach (var chain in chains.Where(c => !crosses || c.Side == side))
        {
            Add(chain, axis, subPaths);
        }

        if (subPaths.Count == 0)
        {
            return null;
        }

        // A place on the reflected side takes its width from where it was reflected from.
        var kept = crosses ? side : chains.Select(chain => chain.Side).FirstOrDefault(chainSide => chainSide != 0);
        var widened = WidthTransfer.Apply(
            path.WithRotationApplied().ToDocumentSubPaths(),
            subPaths,
            reach: 0.5,
            fade: path.Appearance.StrokeWidth,
            fold: point => axis.Distance(point.X, point.Y) * kept < 0 ? axis.Reflect(point.X, point.Y) : point);

        return PathShape.Create(widened, path.FillRule) with
        {
            Id = path.Id,
            Name = path.Name,
            IsVisible = path.IsVisible,
            IsLocked = path.IsLocked,
            Appearance = path.Appearance,
        };
    }

    /// <summary>
    /// How much of the path lies on each side, if it crosses the axis: the area between the path and the axis for closed sub-paths,
    /// the length for open ones. Both are 0 for a path that does not cross.
    /// </summary>
    public static (double Positive, double Negative) Measure(PathShape path, MirrorAxis axis)
    {
        ArgumentNullException.ThrowIfNull(path);

        double positive = 0, negative = 0;
        var closed = path.SubPaths.Any(s => s.IsClosed);
        foreach (var chain in ChainsOf(path, axis))
        {
            // The chain ends on the axis, so closing it with a straight line gives the area it cuts off.
            var points = Points(chain);
            var size = 0.0;
            for (var i = 0; i < points.Count; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % points.Count];
                size += closed ? (a.X * b.Y - b.X * a.Y) / 2 : i + 1 < points.Count ? PointMath.Distance(a.X, a.Y, b.X, b.Y) : 0;
            }

            if (chain.Side > 0)
            {
                positive += Math.Abs(size);
            }
            else
            {
                negative += Math.Abs(size);
            }
        }

        return positive > 0 && negative > 0 ? (positive, negative) : (0, 0);
    }

    private static List<AxisChain> ChainsOf(PathShape path, MirrorAxis axis) =>
        path.WithRotationApplied().ToDocumentSubPaths().SelectMany(subPath => AxisSplit.Split(subPath, axis)).ToList();

    private static List<(double X, double Y)> Points(AxisChain chain)
    {
        var points = new List<(double X, double Y)>();
        foreach (var segment in PathShape.BuildSegments(chain.Nodes, chain.IsClosed))
        {
            for (var i = 0; i < Samples; i++)
            {
                points.Add(Bezier.Point(segment, (double)i / Samples));
            }
        }

        points.Add((chain.Nodes[^1].X, chain.Nodes[^1].Y));
        return points;
    }

    private static void Add(AxisChain chain, MirrorAxis axis, List<DocumentSubPath> target)
    {
        var nodes = chain.Nodes;

        // The reflection runs backwards, so it continues the chain and keeps the direction of the outline for the fill rule.
        var mirrored = nodes.Reverse().Select(node => Reflected(node, axis)).ToList();

        if (chain.StartOnAxis && chain.EndOnAxis)
        {
            var first = nodes[0];
            var last = nodes[^1];
            if (Math.Abs(first.X - last.X) <= AxisSplit.Tolerance && Math.Abs(first.Y - last.Y) <= AxisSplit.Tolerance)
            {
                // The chain leaves the axis and comes back to the same point: it is a loop of its own, and so is its reflection.
                target.Add(Loop(nodes));
                target.Add(Loop(mirrored));
                return;
            }

            var loop = new List<DocumentNode>(nodes.Count * 2 - 2) { Seam(mirrored[^1], first) };
            loop.AddRange(nodes.Skip(1).Take(nodes.Count - 2));
            loop.Add(Seam(last, mirrored[0]));
            loop.AddRange(mirrored.Skip(1).Take(mirrored.Count - 2));
            target.Add(new DocumentSubPath(loop, isClosed: true));
        }
        else if (chain.EndOnAxis)
        {
            target.Add(new DocumentSubPath([.. nodes.Take(nodes.Count - 1), Seam(nodes[^1], mirrored[0]), .. mirrored.Skip(1)]));
        }
        else if (chain.StartOnAxis)
        {
            target.Add(new DocumentSubPath([.. mirrored.Take(mirrored.Count - 1), Seam(mirrored[^1], nodes[0]), .. nodes.Skip(1)]));
        }
        else
        {
            target.Add(new DocumentSubPath(nodes, chain.IsClosed));
            target.Add(new DocumentSubPath(mirrored, chain.IsClosed));
        }
    }

    // A chain whose last node is its first one, as a closed sub-path.
    private static DocumentSubPath Loop(IReadOnlyList<DocumentNode> nodes)
    {
        if (nodes.Count < 3)
        {
            return new DocumentSubPath(nodes, isClosed: true);
        }

        var first = nodes[0];
        var start = new DocumentNode(first.X, first.Y, nodes[^1].InX, nodes[^1].InY, first.OutX, first.OutY);
        return new DocumentSubPath([start, .. nodes.Skip(1).Take(nodes.Count - 2)], isClosed: true);
    }

    private static DocumentNode Reflected(DocumentNode node, MirrorAxis axis)
    {
        var anchor = axis.Reflect(node.X, node.Y);
        (double X, double Y)? arriving = node.HasOut ? axis.Reflect(node.OutX!.Value, node.OutY!.Value) : null;
        (double X, double Y)? leaving = node.HasIn ? axis.Reflect(node.InX!.Value, node.InY!.Value) : null;
        return new DocumentNode(anchor.X, anchor.Y, arriving?.X, arriving?.Y, leaving?.X, leaving?.Y, node.Type);
    }

    // The node on the axis where one half ends and the other starts. It is smooth if the two handles lie on one line.
    private static DocumentNode Seam(DocumentNode arriving, DocumentNode leaving)
    {
        var type = NodeType.Corner;
        if (arriving.HasIn && leaving.HasOut)
        {
            double ax = arriving.InX!.Value - leaving.X, ay = arriving.InY!.Value - leaving.Y;
            double bx = leaving.OutX!.Value - leaving.X, by = leaving.OutY!.Value - leaving.Y;
            var lengths = PointMath.Length(ax, ay) * PointMath.Length(bx, by);
            if (lengths > 0 && ax * bx + ay * by < 0 && Math.Abs(ax * by - ay * bx) <= 1e-6 * lengths)
            {
                type = NodeType.Smooth;
            }
        }

        return new DocumentNode(leaving.X, leaving.Y, arriving.InX, arriving.InY, leaving.OutX, leaving.OutY, type);
    }
}
