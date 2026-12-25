using System;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Mirroring;

/// <summary>A mirror axis: a line through a point. At angle 0 it is vertical, and a positive angle turns it clockwise on the screen.</summary>
public readonly record struct MirrorAxis
{
    private readonly double _normalX;
    private readonly double _normalY;

    /// <summary>Creates an axis through the point, at the angle in degrees.</summary>
    public MirrorAxis(double x, double y, double angle)
    {
        X = x;
        Y = y;
        Angle = angle;
        var (sin, cos) = PointMath.SinCos(angle);
        _normalX = Snapped(cos);
        _normalY = Snapped(sin);
    }

    /// <summary>The x of a point on the axis.</summary>
    public double X { get; }

    /// <summary>The y of a point on the axis.</summary>
    public double Y { get; }

    /// <summary>The angle in degrees.</summary>
    public double Angle { get; }

    /// <summary>The first axis (index 0) or the second one (index 1) of the settings.</summary>
    public static MirrorAxis Of(MirrorSettings settings, int index)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new MirrorAxis(settings.X, settings.Y, settings.Angle + 90 * index);
    }

    /// <summary>The distance of the point from the axis, positive on the side the normal points to.</summary>
    public double Distance(double x, double y) => (x - X) * _normalX + (y - Y) * _normalY;

    /// <summary>The reflection of the point.</summary>
    public (double X, double Y) Reflect(double x, double y)
    {
        var twice = 2 * Distance(x, y);
        return (x - twice * _normalX, y - twice * _normalY);
    }

    /// <summary>The point of the axis nearest to the point.</summary>
    public (double X, double Y) Project(double x, double y)
    {
        var distance = Distance(x, y);
        return (x - distance * _normalX, y - distance * _normalY);
    }

    // At right angles the sine and cosine are exact, so a vertical or horizontal axis reflects without rounding noise.
    private static double Snapped(double value) => Math.Abs(value) < 1e-15 ? 0 : Math.Abs(Math.Abs(value) - 1) < 1e-15 ? Math.Sign(value) : value;
}
