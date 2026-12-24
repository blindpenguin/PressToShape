using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Mirroring;

/// <summary>A run of nodes of one sub-path that lies on one side of an axis.</summary>
/// <param name="Nodes">The nodes in drawing order, at least two. A closed chain does not repeat its first node.</param>
/// <param name="Side">1 on the positive side of the axis, -1 on the negative side.</param>
/// <param name="IsClosed">Whether the chain is a whole closed sub-path that never touches the axis.</param>
/// <param name="StartOnAxis">Whether the first node lies on the axis.</param>
/// <param name="EndOnAxis">Whether the last node lies on the axis.</param>
public sealed record AxisChain(IReadOnlyList<DocumentNode> Nodes, int Side, bool IsClosed, bool StartOnAxis, bool EndOnAxis);

/// <summary>
/// Cuts a sub-path where it crosses or touches an axis. The curves are split exactly (de Casteljau), so nothing is flattened or fitted.
/// Pieces that lie along the axis are dropped.
/// </summary>
public static class AxisSplit
{
    /// <summary>How close to the axis a point counts as on it, in document units. A numeric tolerance, not a visible gap.</summary>
    public const double Tolerance = 1e-4;

    private const int Bisections = 60;

    /// <summary>The chains of the sub-path, in drawing order.</summary>
    public static IReadOnlyList<AxisChain> Split(DocumentSubPath subPath, MirrorAxis axis)
    {
        ArgumentNullException.ThrowIfNull(subPath);

        var nodes = subPath.Nodes.Select(node => OnAxisExactly(node, axis)).ToList();
        var pieces = new List<Piece>();
        var segmentCount = subPath.IsClosed ? nodes.Count : nodes.Count - 1;
        for (var i = 0; i < segmentCount; i++)
        {
            Cut(nodes[i], nodes[(i + 1) % nodes.Count], axis, pieces);
        }

        return Chains(pieces, subPath.IsClosed, axis);
    }

    private readonly record struct Piece(DocumentNode From, DocumentNode To, int Side);

    private static bool IsOn(MirrorAxis axis, double x, double y) => Math.Abs(axis.Distance(x, y)) <= Tolerance;

    // A node within the tolerance is moved onto the axis with its handles, so the two halves meet without a gap.
    private static DocumentNode OnAxisExactly(DocumentNode node, MirrorAxis axis)
    {
        if (!IsOn(axis, node.X, node.Y))
        {
            return node;
        }

        var (x, y) = axis.Project(node.X, node.Y);
        var dx = x - node.X;
        var dy = y - node.Y;
        return new DocumentNode(x, y, node.InX + dx, node.InY + dy, node.OutX + dx, node.OutY + dy, node.Type);
    }

    // Splits one segment at its crossings and touching points, and adds the pieces with their sides.
    private static void Cut(DocumentNode from, DocumentNode to, MirrorAxis axis, List<Piece> pieces)
    {
        var isLine = !from.HasOut && !to.HasIn;
        var curve = new Cubic(
            (from.X, from.Y),
            from.HasOut ? (from.OutX!.Value, from.OutY!.Value) : (from.X, from.Y),
            to.HasIn ? (to.InX!.Value, to.InY!.Value) : (to.X, to.Y),
            (to.X, to.Y));
        double[] d =
        [
            axis.Distance(curve.P0.X, curve.P0.Y),
            axis.Distance(curve.P1.X, curve.P1.Y),
            axis.Distance(curve.P2.X, curve.P2.Y),
            axis.Distance(curve.P3.X, curve.P3.Y),
        ];

        if (d.All(value => Math.Abs(value) <= Tolerance))
        {
            pieces.Add(new Piece(from, to, 0));
            return;
        }

        var start = from;
        var done = 0.0;
        var rest = curve;
        foreach (var t in Cuts(d))
        {
            var local = (t - done) / (1 - done);
            var (left, right) = Bezier.Split(rest, local);
            var (x, y) = axis.Project(left.P3.X, left.P3.Y);
            var dx = x - left.P3.X;
            var dy = y - left.P3.Y;
            var end = isLine
                ? new DocumentNode(x, y)
                : new DocumentNode(x, y, left.P2.X + dx, left.P2.Y + dy, right.P1.X + dx, right.P1.Y + dy);
            if (!isLine)
            {
                start = new DocumentNode(start.X, start.Y, start.InX, start.InY, left.P1.X, left.P1.Y, start.Type);
            }

            pieces.Add(new Piece(start, end, SideOf(axis, left)));
            start = end;
            done = t;
            rest = right;
        }

        var last = to;
        if (done > 0 && !isLine)
        {
            start = new DocumentNode(start.X, start.Y, start.InX, start.InY, rest.P1.X, rest.P1.Y, start.Type);
            last = new DocumentNode(to.X, to.Y, rest.P2.X, rest.P2.Y, to.OutX, to.OutY, to.Type);
        }

        pieces.Add(new Piece(start, last, SideOf(axis, rest)));
    }

    // The parameters strictly inside the segment where it meets the axis, in order. The distance is a cubic with the Bernstein
    // coefficients d, so between two of its extremes it is monotone and a change of sign is found by bisection.
    private static List<double> Cuts(double[] d)
    {
        double At(double t)
        {
            var u = 1 - t;
            return u * u * u * d[0] + 3 * u * u * t * d[1] + 3 * u * t * t * d[2] + t * t * t * d[3];
        }

        var stops = new List<double> { 0 };
        stops.AddRange(Extremes(d));
        stops.Add(1);

        var cuts = new List<double>();
        for (var i = 0; i + 1 < stops.Count; i++)
        {
            double low = stops[i], high = stops[i + 1];
            double first = At(low), second = At(high);
            if (i > 0 && Math.Abs(first) <= Tolerance)
            {
                cuts.Add(low);
            }

            if ((first < -Tolerance && second > Tolerance) || (first > Tolerance && second < -Tolerance))
            {
                for (var step = 0; step < Bisections; step++)
                {
                    var middle = (low + high) / 2;
                    if (At(middle) < 0 == first < 0)
                    {
                        low = middle;
                    }
                    else
                    {
                        high = middle;
                    }
                }

                cuts.Add((low + high) / 2);
            }
        }

        // A cut at an end of the segment is the node that is there already.
        var ends = new[] { d[0], d[3] };
        return cuts.Where(t => t is > 1e-9 and < 1 - 1e-9 && !(t < 1e-4 && Math.Abs(ends[0]) <= Tolerance) && !(t > 1 - 1e-4 && Math.Abs(ends[1]) <= Tolerance))
            .ToList();
    }

    // Where the derivative of the distance is zero, strictly between 0 and 1, in order.
    private static List<double> Extremes(double[] d)
    {
        var a = -d[0] + 3 * d[1] - 3 * d[2] + d[3];
        var b = 2 * (d[0] - 2 * d[1] + d[2]);
        var c = d[1] - d[0];
        var roots = new List<double>();
        if (Math.Abs(a) < 1e-12)
        {
            if (Math.Abs(b) >= 1e-12)
            {
                roots.Add(-c / b);
            }
        }
        else if (b * b - 4 * a * c is var discriminant && discriminant >= 0)
        {
            var root = Math.Sqrt(discriminant);
            roots.Add((-b - root) / (2 * a));
            roots.Add((-b + root) / (2 * a));
        }

        return roots.Where(t => t is > 0 and < 1).Distinct().Order().ToList();
    }

    // The side of the farthest of a few points of a piece that does not cross the axis.
    private static int SideOf(MirrorAxis axis, Cubic piece)
    {
        var farthest = 0.0;
        foreach (var t in new[] { 0.25, 0.5, 0.75 })
        {
            var (x, y) = Bezier.Point(piece, t);
            var distance = axis.Distance(x, y);
            farthest = Math.Abs(distance) > Math.Abs(farthest) ? distance : farthest;
        }

        return Math.Abs(farthest) <= Tolerance ? 0 : Math.Sign(farthest);
    }

    private static List<AxisChain> Chains(List<Piece> pieces, bool isClosed, MirrorAxis axis)
    {
        var chains = new List<AxisChain>();
        if (pieces.Count == 0)
        {
            return chains;
        }

        // A closed sub-path starts at a node on the axis, so no chain runs over the seam of the list.
        var breaks = pieces.FindIndex(piece => IsOn(axis, piece.From.X, piece.From.Y));
        if (isClosed && breaks > 0)
        {
            pieces = [.. pieces.Skip(breaks), .. pieces.Take(breaks)];
        }

        if (isClosed && breaks < 0 && pieces.All(piece => piece.Side != 0))
        {
            var ring = new List<DocumentNode>(pieces.Count);
            for (var i = 0; i < pieces.Count; i++)
            {
                ring.Add(Joint(pieces[(i + pieces.Count - 1) % pieces.Count].To, pieces[i].From));
            }

            chains.Add(new AxisChain(ring, pieces[0].Side, true, false, false));
            return chains;
        }

        var nodes = new List<DocumentNode>();
        var side = 0;
        void Close()
        {
            if (nodes.Count > 1)
            {
                chains.Add(new AxisChain(nodes, side, false, IsOn(axis, nodes[0].X, nodes[0].Y), IsOn(axis, nodes[^1].X, nodes[^1].Y)));
            }

            nodes = [];
        }

        foreach (var piece in pieces)
        {
            if (piece.Side == 0)
            {
                Close();
                continue;
            }

            if (nodes.Count > 0 && (piece.Side != side || IsOn(axis, piece.From.X, piece.From.Y)))
            {
                Close();
            }

            if (nodes.Count == 0)
            {
                nodes.Add(piece.From);
                side = piece.Side;
            }
            else
            {
                nodes[^1] = Joint(nodes[^1], piece.From);
            }

            nodes.Add(piece.To);
        }

        Close();
        return chains;
    }

    // The node where two pieces meet: the in handle of the piece that ends there and the out handle of the one that starts.
    private static DocumentNode Joint(DocumentNode arriving, DocumentNode leaving) =>
        new(leaving.X, leaving.Y, arriving.InX, arriving.InY, leaving.OutX, leaving.OutY, leaving.Type);
}
