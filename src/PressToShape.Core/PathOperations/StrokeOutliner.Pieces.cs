using System;
using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.PathOperations;

public static partial class StrokeOutliner
{
    // The convex pieces of the stroke of one line, all wound the same way so that the non-zero rule adds them up.
    private sealed class PieceBuilder(StrokeCapType cap, StrokeJoinType join, List<IReadOnlyList<(double X, double Y)>> pieces)
    {
        public void Add(Run run)
        {
            var points = run.Points;
            if (points.Count == 1)
            {
                Cap(points[0], run.Direction);
                Cap(points[0], (-run.Direction.X, -run.Direction.Y));
                return;
            }

            var segments = run.IsClosed ? points.Count : points.Count - 1;
            for (var i = 0; i < segments; i++)
            {
                var from = points[i];
                var to = points[(i + 1) % points.Count];
                var direction = Direction(from, to);
                var (ax, ay) = (-direction.Y * from.Half, direction.X * from.Half);
                var (bx, by) = (-direction.Y * to.Half, direction.X * to.Half);
                Piece((from.X + ax, from.Y + ay), (to.X + bx, to.Y + by), (to.X - bx, to.Y - by), (from.X - ax, from.Y - ay));
                if (i > 0 || run.IsClosed)
                {
                    Join(from, Direction(points[(i - 1 + points.Count) % points.Count], from), direction);
                }
            }

            if (!run.IsClosed)
            {
                Cap(points[0], Direction(points[1], points[0]));
                Cap(points[^1], Direction(points[^2], points[^1]));
            }
        }

        private static (double X, double Y) Direction(Vertex from, Vertex to)
        {
            var length = PointMath.Distance(from.X, from.Y, to.X, to.Y);
            return ((to.X - from.X) / length, (to.Y - from.Y) / length);
        }

        // The end of a line that goes on in the given direction.
        private void Cap(Vertex at, (double X, double Y) direction)
        {
            var half = at.Half;
            if (half <= 0)
            {
                return;
            }

            var (nx, ny) = (-direction.Y * half, direction.X * half);
            var (dx, dy) = (direction.X * half, direction.Y * half);
            var (x, y) = (at.X - direction.X * Overlap, at.Y - direction.Y * Overlap);
            switch (cap)
            {
                case StrokeCapType.Square:
                    Piece((x + nx, y + ny), (at.X + nx + dx, at.Y + ny + dy), (at.X - nx + dx, at.Y - ny + dy), (x - nx, y - ny));
                    break;
                case StrokeCapType.Round:
                    Piece([(x + nx, y + ny), (at.X + nx, at.Y + ny), .. Arc((at.X, at.Y), (nx, ny), -Math.PI, half), (at.X - nx, at.Y - ny), (x - nx, y - ny)]);
                    break;
            }
        }

        // Fills the gap on the outer side of a turn.
        private void Join(Vertex at, (double X, double Y) into, (double X, double Y) outOf)
        {
            var half = at.Half;
            var cross = into.X * outOf.Y - into.Y * outOf.X;
            var dot = into.X * outOf.X + into.Y * outOf.Y;
            if (half <= 0 || (Math.Abs(cross) < 1e-9 && dot > 0))
            {
                return;
            }

            var side = cross > 0 ? -1 : 1;
            var first = (X: -into.Y * half * side, Y: into.X * half * side);
            var second = (X: -outOf.Y * half * side, Y: outOf.X * half * side);

            // The corners at the neighbouring pieces and the one at the node, each moved a hair into the pieces.
            var apex = (X: at.X - (first.X + second.X) / half * Overlap, Y: at.Y - (first.Y + second.Y) / half * Overlap);
            var a = (X: at.X + first.X - into.X * Overlap, Y: at.Y + first.Y - into.Y * Overlap);
            var b = (X: at.X + second.X + outOf.X * Overlap, Y: at.Y + second.Y + outOf.Y * Overlap);
            var type = at.IsNode ? join : StrokeJoinType.Round;
            if (type == StrokeJoinType.Round)
            {
                var sweep = Math.Atan2(first.X * second.Y - first.Y * second.X, first.X * second.X + first.Y * second.Y);
                Piece([apex, a, .. Arc((at.X, at.Y), first, sweep, half), b]);
                return;
            }

            // The miter reaches 1 / cos(turn / 2) half widths from the node.
            if (type == StrokeJoinType.Sharp && 1 + dot > 0 && Math.Sqrt(2 / (1 + dot)) <= Appearance.MiterLimit)
            {
                var tip = (at.X + (first.X + second.X) / (1 + dot), at.Y + (first.Y + second.Y) / (1 + dot));
                Piece(apex, a, tip, b);
                return;
            }

            Piece(apex, a, b);
        }

        // The points between the ends of the arc around the center that starts at the offset and turns by the sweep.
        private static IEnumerable<(double X, double Y)> Arc((double X, double Y) center, (double X, double Y) offset, double sweep, double radius)
        {
            var arcStep = Math.Min(MaxArcStep, 2 * Math.Acos(Math.Max(0, 1 - (FlattenTolerance / radius))));
            var steps = Math.Max(1, (int)Math.Ceiling(Math.Abs(sweep) / arcStep));
            for (var i = 1; i < steps; i++)
            {
                var (x, y) = PointMath.Rotate(offset.X, offset.Y, sweep * i / steps * 180 / Math.PI);
                yield return (center.X + x, center.Y + y);
            }
        }

        private void Piece(params (double X, double Y)[] corners)
        {
            var area = 0.0;
            for (var i = 0; i < corners.Length; i++)
            {
                var next = corners[(i + 1) % corners.Length];
                area += corners[i].X * next.Y - next.X * corners[i].Y;
            }

            if (area < 0)
            {
                Array.Reverse(corners);
            }

            pieces.Add(corners);
        }
    }
}
