using System;

namespace PressToShape.Core.Geometry;

/// <summary>Rotation and distance of points, in one place. Angles are in degrees and turn clockwise on the screen (y points down).</summary>
public static class PointMath
{
    /// <summary>The sine and cosine of the angle. Exact at multiples of 90 degrees, so quarter turns leave no rounding noise.</summary>
    public static (double Sin, double Cos) SinCos(double degrees)
    {
        var quarter = degrees / 90;
        if (quarter == Math.Floor(quarter))
        {
            return (((long)quarter % 4 + 4) % 4) switch
            {
                0 => (0, 1),
                1 => (1, 0),
                2 => (0, -1),
                _ => (-1, 0),
            };
        }

        return Math.SinCos(degrees * Math.PI / 180);
    }

    /// <summary>The point turned around the origin by the angle.</summary>
    public static (double X, double Y) Rotate(double x, double y, double degrees) => Rotate(x, y, SinCos(degrees));

    /// <summary>The point turned around the origin, with the result of <see cref="SinCos"/>, for turning many points by one angle.</summary>
    public static (double X, double Y) Rotate(double x, double y, (double Sin, double Cos) turn) =>
        (x * turn.Cos - y * turn.Sin, x * turn.Sin + y * turn.Cos);

    /// <summary>The length of the vector.</summary>
    public static double Length(double x, double y) => Math.Sqrt(x * x + y * y);

    /// <summary>The distance between two points.</summary>
    public static double Distance(double x1, double y1, double x2, double y2) => Length(x2 - x1, y2 - y1);
}
