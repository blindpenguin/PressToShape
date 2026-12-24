using System;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>A linear gradient in document units, in the frame of the shape before its rotation.</summary>
public readonly record struct LinearGradientLine(double StartX, double StartY, double EndX, double EndY);

/// <summary>
/// A radial gradient in document units, in the frame of the shape before its rotation: the unit circle is mapped to the ellipse by
/// x = CenterX + u * XX + v * YX and y = CenterY + u * XY + v * YY. The focal point is in the unit circle.
/// </summary>
public readonly record struct RadialGradientEllipse(double CenterX, double CenterY, double XX, double XY, double YX, double YY, double FocalX, double FocalY);

/// <summary>Where a gradient is on a shape, what color it has at a point, and what a new one looks like.</summary>
public static class GradientGeometry
{
    // A straight line has a box without height or width, and its gradient still needs a size to live in.
    private const double MinSide = 1;

    /// <summary>The line of a linear gradient on a shape with this box.</summary>
    public static LinearGradientLine Resolve(LinearGradientPaint paint, Bounds box)
    {
        ArgumentNullException.ThrowIfNull(paint);

        var (startX, startY) = ToPoint(paint.Start, box);
        var (endX, endY) = ToPoint(paint.End, box);
        return new LinearGradientLine(startX, startY, endX, endY);
    }

    /// <summary>The ellipse of a radial gradient on a shape with this box.</summary>
    public static RadialGradientEllipse Resolve(RadialGradientPaint paint, Bounds box)
    {
        ArgumentNullException.ThrowIfNull(paint);

        var (x, y) = ToPoint(paint.Center, box);
        var width = Math.Max(box.Width, MinSide);
        var height = Math.Max(box.Height, MinSide);
        return new RadialGradientEllipse(
            x, y, paint.AxisX.X * width, paint.AxisX.Y * height, paint.AxisY.X * width, paint.AxisY.Y * height, paint.Focal.X, paint.Focal.Y);
    }

    /// <summary>The document position of a point given in fractions of the box.</summary>
    public static (double X, double Y) ToPoint(BoxPoint point, Bounds box) =>
        (box.X + point.X * Math.Max(box.Width, MinSide), box.Y + point.Y * Math.Max(box.Height, MinSide));

    /// <summary>The fractions of the box for a document position in the frame before the rotation.</summary>
    public static BoxPoint ToFraction(double x, double y, Bounds box) =>
        new((x - box.X) / Math.Max(box.Width, MinSide), (y - box.Y) / Math.Max(box.Height, MinSide));

    /// <summary>A document position in the frame of a shape before its rotation about the center of its box.</summary>
    public static (double X, double Y) Unrotate(double x, double y, Bounds box, double rotationDegrees)
    {
        var centerX = box.X + box.Width / 2;
        var centerY = box.Y + box.Height / 2;
        var (sin, cos) = Math.SinCos(-rotationDegrees * Math.PI / 180);
        var dx = x - centerX;
        var dy = y - centerY;
        return (centerX + dx * cos - dy * sin, centerY + dx * sin + dy * cos);
    }

    /// <summary>The color that the paint has at a document position on a shape with this box and rotation.</summary>
    public static Color ColorAt(Paint paint, Bounds box, double rotationDegrees, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(paint);

        if (paint is not GradientPaint gradient)
        {
            return paint.FlatColor;
        }

        var (localX, localY) = Unrotate(x, y, box, rotationDegrees);
        var at = gradient switch
        {
            LinearGradientPaint linear => Along(Resolve(linear, box), localX, localY),
            RadialGradientPaint radial => Outward(Resolve(radial, box), localX, localY),
            _ => throw new NotSupportedException($"Paint type {paint.GetType().Name} is not known."),
        };
        return ColorOfStops(gradient, at);
    }

    /// <summary>The color of the gradient at a position. Before the first stop and after the last one their colors continue.</summary>
    public static Color ColorOfStops(GradientPaint paint, double position)
    {
        ArgumentNullException.ThrowIfNull(paint);

        var stops = paint.Stops;
        if (position <= stops[0].Position)
        {
            return stops[0].Color;
        }

        for (var i = 1; i < stops.Length; i++)
        {
            var (before, after) = (stops[i - 1], stops[i]);
            if (position < after.Position)
            {
                var share = (position - before.Position) / (after.Position - before.Position);
                byte Mix(byte from, byte to) => (byte)Math.Round(from + (to - from) * share);
                return new Color(
                    Mix(before.Color.R, after.Color.R), Mix(before.Color.G, after.Color.G), Mix(before.Color.B, after.Color.B), Mix(before.Color.A, after.Color.A));
            }
        }

        return stops[^1].Color;
    }

    /// <summary>
    /// The gradient a flat color becomes: the color fading to transparent. A linear one goes from top to bottom, or along the line if the
    /// box has no height or width. A radial one is centered and reaches the edges of the box.
    /// </summary>
    public static GradientPaint Default(bool isRadial, Color color, Bounds box)
    {
        GradientStop[] stops = [new(0, color), new(1, color with { A = 0 })];
        if (isRadial)
        {
            return new RadialGradientPaint
            {
                Stops = [.. stops],
                Center = new BoxPoint(0.5, 0.5),
                AxisX = new BoxPoint(0.5, 0),
                AxisY = new BoxPoint(0, 0.5),
            };
        }

        var isFlatLine = box.Height < MinSide && box.Width >= MinSide;
        return new LinearGradientPaint
        {
            Stops = [.. stops],
            Start = isFlatLine ? new BoxPoint(0, 0.5) : new BoxPoint(0.5, 0),
            End = isFlatLine ? new BoxPoint(1, 0.5) : new BoxPoint(0.5, 1),
        };
    }

    // The position of the point between start and end. A line without length paints the last color, as SVG does.
    private static double Along(LinearGradientLine line, double x, double y)
    {
        var dx = line.EndX - line.StartX;
        var dy = line.EndY - line.StartY;
        var length = dx * dx + dy * dy;
        return length > 0 ? ((x - line.StartX) * dx + (y - line.StartY) * dy) / length : 1;
    }

    // In the unit circle: how far the point is on the way from the focal point to the circle.
    private static double Outward(RadialGradientEllipse ellipse, double x, double y)
    {
        var determinant = ellipse.XX * ellipse.YY - ellipse.YX * ellipse.XY;
        if (Math.Abs(determinant) < 1e-12)
        {
            return 1;
        }

        var dx = x - ellipse.CenterX;
        var dy = y - ellipse.CenterY;
        var u = (dx * ellipse.YY - dy * ellipse.YX) / determinant - ellipse.FocalX;
        var v = (dy * ellipse.XX - dx * ellipse.XY) / determinant - ellipse.FocalY;
        var a = u * u + v * v;
        if (a == 0)
        {
            return 0;
        }

        // The ray from the focal point through the point meets the circle at focal + s * (u, v). The focal point is inside, so s > 0.
        var b = 2 * (u * ellipse.FocalX + v * ellipse.FocalY);
        var c = ellipse.FocalX * ellipse.FocalX + ellipse.FocalY * ellipse.FocalY - 1;
        var s = (-b + Math.Sqrt(b * b - 4 * a * c)) / (2 * a);
        return 1 / s;
    }
}
