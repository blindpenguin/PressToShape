using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What a handle of the Gradient tool changes.</summary>
internal enum GradientHandleType
{
    Start,
    End,
    Center,
    AxisX,
    AxisY,
    Focal,
    Stop,
}

/// <summary>A handle of a gradient in document units.</summary>
/// <param name="Type">What it changes.</param>
/// <param name="X">Where it is.</param>
/// <param name="Y">Where it is.</param>
/// <param name="Stop">The stop it stands for, -1 for none.</param>
internal readonly record struct GradientHandle(GradientHandleType Type, double X, double Y, int Stop = -1);

/// <summary>
/// Where the gradient handles of a shape are and what a pointer hits. Pure functions, document units. The stops are dots on the line from
/// the start to the end of a linear gradient, and on the first axis of a radial one. The ends of that line stand for the first and the
/// last stop.
/// </summary>
internal static class GradientHandles
{
    /// <summary>The size of the area that grabs a handle with a mouse or a pen, in screen pixels.</summary>
    public const double GrabSize = 14;

    /// <summary>The size of the area that grabs a handle with a finger, in screen pixels.</summary>
    public const double TouchGrabSize = 36;

    /// <summary>The box the gradient of a shape is relative to: that of the result for a live shape.</summary>
    public static Bounds BoxOf(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);

        if (shape is GroupShape { IsLive: true } live && LiveShapeGeometry.ComputeNow(live).Path is { } path)
        {
            return new Bounds(path.X, path.Y, path.Width, path.Height);
        }

        return new Bounds(shape.X, shape.Y, shape.Width, shape.Height);
    }

    public static Paint? PaintOf(Shape shape, PaintSlot slot) => slot == PaintSlot.Fill ? shape.Appearance.Fill : shape.Appearance.Stroke;

    /// <summary>The selected shapes that show handles: those with a gradient in the slot.</summary>
    public static IReadOnlyList<Shape> Shapes(Document document, IEnumerable<Guid> selectedIds, PaintSlot slot) =>
        SelectionQueries.SelectedSelectable(document, selectedIds)
            .SelectMany(shape => shape.Leaves())
            .Where(shape => PaintOf(shape, slot) is GradientPaint)
            .ToList();

    /// <summary>A point of the document in the frame of the box before the rotation of the shape.</summary>
    public static (double X, double Y) ToFrame(Shape shape, Bounds box, double x, double y) =>
        GradientGeometry.Unrotate(x, y, box, shape.Rotation);

    /// <summary>A point of the frame of the box where the rotation of the shape puts it.</summary>
    public static (double X, double Y) ToDocument(Shape shape, Bounds box, double x, double y) =>
        GradientGeometry.Unrotate(x, y, box, -shape.Rotation);

    /// <summary>The handles of the shape: the dots of the stops first, so the handles of the geometry lie on top of them.</summary>
    public static IReadOnlyList<GradientHandle> Positions(Shape shape, GradientPaint paint)
    {
        ArgumentNullException.ThrowIfNull(shape);
        ArgumentNullException.ThrowIfNull(paint);

        var box = BoxOf(shape);
        var handles = new List<GradientHandle>();
        var last = paint.Stops.Length - 1;

        GradientHandle At(GradientHandleType type, double x, double y, int stop = -1)
        {
            var (atX, atY) = ToDocument(shape, box, x, y);
            return new GradientHandle(type, atX, atY, stop);
        }

        var (from, to) = Line(paint, box);
        for (var i = 0; i <= last; i++)
        {
            var position = paint.Stops[i].Position;

            // A stop at an end of the line is under the handle there.
            if (!(i == 0 && position == 0) && !(i == last && position == 1))
            {
                handles.Add(At(GradientHandleType.Stop, from.X + (to.X - from.X) * position, from.Y + (to.Y - from.Y) * position, i));
            }
        }

        if (paint is RadialGradientPaint radial)
        {
            var ellipse = GradientGeometry.Resolve(radial, box);
            var focalX = ellipse.CenterX + ellipse.XX * ellipse.FocalX + ellipse.YX * ellipse.FocalY;
            var focalY = ellipse.CenterY + ellipse.XY * ellipse.FocalX + ellipse.YY * ellipse.FocalY;
            handles.Add(At(GradientHandleType.AxisY, ellipse.CenterX + ellipse.YX, ellipse.CenterY + ellipse.YY));
            handles.Add(At(GradientHandleType.AxisX, to.X, to.Y, paint.Stops[last].Position == 1 ? last : -1));
            handles.Add(At(GradientHandleType.Center, from.X, from.Y, paint.Stops[0].Position == 0 ? 0 : -1));
            handles.Add(At(GradientHandleType.Focal, focalX, focalY));
        }
        else
        {
            handles.Add(At(GradientHandleType.Start, from.X, from.Y, paint.Stops[0].Position == 0 ? 0 : -1));
            handles.Add(At(GradientHandleType.End, to.X, to.Y, paint.Stops[last].Position == 1 ? last : -1));
        }

        return handles;
    }

    /// <summary>
    /// The handle at the point, or <c>null</c>. The handles of the geometry win over the stops. The focal point of a radial gradient takes
    /// the middle of the area only, so a center under it can still be grabbed around it.
    /// </summary>
    public static GradientHandle? Hit(Shape shape, GradientPaint paint, double x, double y, double zoomPercent, double grabSize = GrabSize)
    {
        var half = grabSize / 2 / (zoomPercent / 100);
        var handles = Positions(shape, paint);
        for (var i = handles.Count - 1; i >= 0; i--)
        {
            var handle = handles[i];
            var reach = handle.Type == GradientHandleType.Focal ? half / 2 : half;
            if (PointMath.Distance(handle.X, handle.Y, x, y) <= reach)
            {
                return handle;
            }
        }

        return null;
    }

    /// <summary>Where on the gradient line the point is, from 0 to 1, or <c>null</c> if it is further from the line than the tolerance.</summary>
    public static double? LineHit(Shape shape, GradientPaint paint, double x, double y, double tolerance)
    {
        var box = BoxOf(shape);
        var (from, to) = Line(paint, box);
        var (localX, localY) = ToFrame(shape, box, x, y);
        var (dx, dy) = (to.X - from.X, to.Y - from.Y);
        var lengthSquared = dx * dx + dy * dy;
        if (lengthSquared == 0)
        {
            return null;
        }

        var position = ((localX - from.X) * dx + (localY - from.Y) * dy) / lengthSquared;
        return position is >= 0 and <= 1 && PointMath.Length(localX - from.X - position * dx, localY - from.Y - position * dy) <= tolerance
            ? position
            : null;
    }

    /// <summary>The line the stops are on, in the frame of the box.</summary>
    public static ((double X, double Y) From, (double X, double Y) To) Line(GradientPaint paint, Bounds box)
    {
        if (paint is RadialGradientPaint radial)
        {
            var ellipse = GradientGeometry.Resolve(radial, box);
            return ((ellipse.CenterX, ellipse.CenterY), (ellipse.CenterX + ellipse.XX, ellipse.CenterY + ellipse.XY));
        }

        var line = GradientGeometry.Resolve((LinearGradientPaint)paint, box);
        return ((line.StartX, line.StartY), (line.EndX, line.EndY));
    }
}
