using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

/// <summary>Keeps the colors of a gradient where they are when its shape gets another box.</summary>
internal static class GradientRebase
{
    /// <summary>The paint for a shape with the new box and no rotation that shows what the paint showed on the old box.</summary>
    public static Paint? Apply(Paint? paint, Bounds oldBox, double rotation, Bounds newBox)
    {
        if (paint is not GradientPaint)
        {
            return paint;
        }

        var centerX = oldBox.X + (oldBox.Width / 2);
        var centerY = oldBox.Y + (oldBox.Height / 2);
        (double X, double Y) Turned(double x, double y)
        {
            var (dx, dy) = PointMath.Rotate(x - centerX, y - centerY, rotation);
            return (centerX + dx, centerY + dy);
        }

        BoxPoint Point(BoxPoint point)
        {
            var (x, y) = GradientGeometry.ToPoint(point, oldBox);
            var (turnedX, turnedY) = Turned(x, y);
            return GradientGeometry.ToFraction(turnedX, turnedY, newBox);
        }

        switch (paint)
        {
            case LinearGradientPaint linear:
                return linear with { Start = Point(linear.Start), End = Point(linear.End) };
            case RadialGradientPaint radial:
                var ellipse = GradientGeometry.Resolve(radial, oldBox);
                var (x, y) = Turned(ellipse.CenterX, ellipse.CenterY);
                var right = Turned(ellipse.CenterX + ellipse.XX, ellipse.CenterY + ellipse.XY);
                var down = Turned(ellipse.CenterX + ellipse.YX, ellipse.CenterY + ellipse.YY);
                var center = GradientGeometry.ToFraction(x, y, newBox);
                var toRight = GradientGeometry.ToFraction(right.X, right.Y, newBox);
                var toDown = GradientGeometry.ToFraction(down.X, down.Y, newBox);
                return radial with
                {
                    Center = center,
                    AxisX = new BoxPoint(toRight.X - center.X, toRight.Y - center.Y),
                    AxisY = new BoxPoint(toDown.X - center.X, toDown.Y - center.Y),
                };
            default:
                return paint;
        }
    }
}
