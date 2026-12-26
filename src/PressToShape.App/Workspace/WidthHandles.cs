using System;
using System.Collections.Generic;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

internal enum WidthHitType
{
    None,
    Point,
    Handle,
    Line,
}

/// <summary>A width point in document units, with the direction across its line and its two handles.</summary>
internal sealed record WidthPointGeometry(
    WidthPointRef Ref,
    (double X, double Y) Center,
    (double X, double Y) Normal,
    (double X, double Y) First,
    (double X, double Y) Second);

/// <summary>What the Width tool has under the pointer.</summary>
/// <param name="Position">The position on the sub-path, for a hit on the line.</param>
/// <param name="Side">+1 or -1 for the handle along or against the normal.</param>
internal readonly record struct WidthHit(WidthHitType Type, WidthPointRef Ref, double Position, int Side);

/// <summary>
/// Where the width points and their handles are. The paths are the ones on the screen (rotation applied, see
/// <see cref="EditablePath.AsOnScreen"/>). Used for the hit tests and for drawing.
/// </summary>
internal static class WidthHandles
{
    /// <summary>The size of the area that grabs a point or a handle with a mouse or a pen, in screen pixels.</summary>
    public const double GrabSize = 14;

    /// <summary>The same for a finger.</summary>
    public const double TouchGrabSize = 36;

    // How near a handle may be drawn to its point, in screen pixels, so that both can still be grabbed where the line is thin.
    private const double HandleDistance = 14;
    private const double TouchHandleDistance = 32;

    /// <summary>The width points of the paths.</summary>
    public static IReadOnlyList<WidthPointGeometry> Of(IReadOnlyList<PathShape> paths, double zoomPercent, HandleLayout layout)
    {
        var nearest = (layout == HandleLayout.Touch ? TouchHandleDistance : HandleDistance) * 100 / zoomPercent;
        var result = new List<WidthPointGeometry>();
        foreach (var path in paths)
        {
            var lines = path.ToDocumentSubPaths();
            for (var s = 0; s < lines.Count; s++)
            {
                if (lines[s].Widths.IsEmpty)
                {
                    continue;
                }

                var segments = PathShape.SegmentsOf(lines[s]);
                var lengths = new ArcLengths(segments);
                for (var i = 0; i < lines[s].Widths.Length; i++)
                {
                    var point = lines[s].Widths[i];
                    var (center, normal) = At(segments, lengths, point.Position);
                    var away = Math.Max(point.Factor * StrokeWidthOf(path) / 2, nearest);
                    result.Add(new WidthPointGeometry(
                        new WidthPointRef(path.Id, s, i),
                        center,
                        normal,
                        (center.X + (normal.X * away), center.Y + (normal.Y * away)),
                        (center.X - (normal.X * away), center.Y - (normal.Y * away))));
                }
            }
        }

        return result;
    }

    /// <summary>The point or handle nearest to the position, or else the line under it.</summary>
    public static WidthHit Hit(IReadOnlyList<PathShape> paths, double x, double y, double zoomPercent, double grabSize, HandleLayout layout)
    {
        var reach = grabSize / 2 * 100 / zoomPercent;
        var best = new WidthHit(WidthHitType.None, default, 0, 0);
        var bestDistance = reach;
        foreach (var point in Of(paths, zoomPercent, layout))
        {
            Try(point.Center, WidthHitType.Point, point, 0);
            Try(point.First, WidthHitType.Handle, point, 1);
            Try(point.Second, WidthHitType.Handle, point, -1);
        }

        return best.Type != WidthHitType.None ? best : LineAt(paths, x, y, reach);

        void Try((double X, double Y) at, WidthHitType type, WidthPointGeometry point, int side)
        {
            var distance = PointMath.Distance(x, y, at.X, at.Y);
            if (distance <= bestDistance)
            {
                bestDistance = distance;
                best = new WidthHit(type, point.Ref, 0, side);
            }
        }
    }

    /// <summary>The place of a sub-path nearest to the position, and its distance.</summary>
    public static (double Position, double Distance) Nearest(DocumentSubPath line, double x, double y)
    {
        var segments = PathShape.SegmentsOf(line);
        var lengths = new ArcLengths(segments);
        var best = (Position: 0d, Distance: double.PositiveInfinity);
        for (var i = 0; i < segments.Count; i++)
        {
            var t = Bezier.NearestParameter(segments[i], x, y);
            var (nx, ny) = Bezier.Point(segments[i], t);
            var distance = PointMath.Distance(x, y, nx, ny);
            if (distance < best.Distance)
            {
                best = (i + lengths.ShareAt(i, t), distance);
            }
        }

        return best;
    }

    /// <summary>The point at a position of a sub-path and the unit direction across the line there.</summary>
    public static ((double X, double Y) Center, (double X, double Y) Normal) At(DocumentSubPath line, double position)
    {
        var segments = PathShape.SegmentsOf(line);
        return At(segments, new ArcLengths(segments), position);
    }

    /// <summary>The stroke width that width factors count against. A shape that gets its first point with a width of 0 gets 1.</summary>
    public static double StrokeWidthOf(Shape shape) => shape.Appearance.StrokeWidth > 0 ? shape.Appearance.StrokeWidth : 1;

    // The line under the position: within the grab distance of its middle, or within its drawn width.
    private static WidthHit LineAt(IReadOnlyList<PathShape> paths, double x, double y, double reach)
    {
        var best = new WidthHit(WidthHitType.None, default, 0, 0);
        var bestDistance = double.PositiveInfinity;
        foreach (var path in paths)
        {
            var lines = path.ToDocumentSubPaths();
            for (var s = 0; s < lines.Count; s++)
            {
                var (position, distance) = Nearest(lines[s], x, y);
                var segments = PathShape.SegmentsOf(lines[s]);
                var lengths = new ArcLengths(segments);
                var factor = WidthProfile.Of(lines[s].Widths, lengths, lines[s].IsClosed).FactorAt(lengths.LengthAt(position));
                var half = path.Appearance.Stroke is null ? 0 : factor * path.Appearance.StrokeWidth / 2;
                if (distance <= Math.Max(reach, half) && distance < bestDistance)
                {
                    bestDistance = distance;
                    best = new WidthHit(WidthHitType.Line, new WidthPointRef(path.Id, s, -1), position, 0);
                }
            }
        }

        return best;
    }

    private static ((double X, double Y) Center, (double X, double Y) Normal) At(IReadOnlyList<Cubic> segments, ArcLengths lengths, double position)
    {
        var segment = Math.Clamp((int)position, 0, segments.Count - 1);
        var t = lengths.ParameterAt(segment, position - segment);
        var center = Bezier.Point(segments[segment], t);

        // A difference instead of the derivative, which vanishes at an end without a handle.
        var (ax, ay) = Bezier.Point(segments[segment], Math.Max(0, t - 0.001));
        var (bx, by) = Bezier.Point(segments[segment], Math.Min(1, t + 0.001));
        var size = PointMath.Distance(ax, ay, bx, by);
        var normal = size > 0 ? (-(by - ay) / size, (bx - ax) / size) : (0d, -1d);
        return ((center.X, center.Y), normal);
    }
}
