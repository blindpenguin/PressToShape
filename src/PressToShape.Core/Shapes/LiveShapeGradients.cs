using System;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>
/// Keeps the gradient of a live shape turned with it. A live shape has no rotation: its gradient is relative to the box of its result, so
/// a rotation or a flip of its children has to be written into the gradient itself.
/// </summary>
public static class LiveShapeGradients
{
    /// <summary>
    /// Gives <paramref name="after"/> the gradients of <paramref name="before"/>, moved by the same rigid change as the children.
    /// The results of both are computed at once, however large they are.
    /// </summary>
    /// <param name="before">The live group before the change.</param>
    /// <param name="after">The live group with the changed children.</param>
    /// <param name="map">Where a point of the document goes.</param>
    public static GroupShape Turned(GroupShape before, GroupShape after, Func<double, double, (double X, double Y)> map)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        ArgumentNullException.ThrowIfNull(map);

        if (before.Appearance.Fill is not GradientPaint && before.Appearance.Stroke is not GradientPaint)
        {
            return after;
        }

        if (LiveShapeGeometry.ComputeNow(before).Path is not { } oldPath || LiveShapeGeometry.ComputeNow(after).Path is not { } newPath)
        {
            return after;
        }

        var oldBox = new Bounds(oldPath.X, oldPath.Y, oldPath.Width, oldPath.Height);
        var newBox = new Bounds(newPath.X, newPath.Y, newPath.Width, newPath.Height);

        BoxPoint Point(BoxPoint point)
        {
            var (x, y) = GradientGeometry.ToPoint(point, oldBox);
            var (toX, toY) = map(x, y);
            return GradientGeometry.ToFraction(toX, toY, newBox);
        }

        // An axis is a direction from the center, so it is moved as the point at its end.
        BoxPoint Axis(BoxPoint center, BoxPoint axis)
        {
            var from = Point(center);
            var to = Point(new BoxPoint(center.X + axis.X, center.Y + axis.Y));
            return new BoxPoint(to.X - from.X, to.Y - from.Y);
        }

        Paint? Moved(Paint? paint) => paint switch
        {
            LinearGradientPaint linear => linear with { Start = Point(linear.Start), End = Point(linear.End) },
            RadialGradientPaint radial => radial with
            {
                Center = Point(radial.Center),
                AxisX = Axis(radial.Center, radial.AxisX),
                AxisY = Axis(radial.Center, radial.AxisY),
            },
            _ => paint,
        };

        return after with { Appearance = after.Appearance with { Fill = Moved(before.Appearance.Fill), Stroke = Moved(before.Appearance.Stroke) } };
    }
}
