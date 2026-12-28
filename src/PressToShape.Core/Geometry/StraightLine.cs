using System;
using System.Collections.Generic;

namespace PressToShape.Core.Geometry;

/// <summary>The straight line that a stroke becomes while Shift is on.</summary>
public static class StraightLine
{
    private const double Step = 45;

    // How near a level, upright or diagonal direction the line has to be to be turned to it.
    private const double SnapDegrees = 3;

    /// <summary>
    /// Where the line from the start ends: at the pen, or, within 3 degrees of a multiple of 45 degrees, turned to it with its
    /// length kept.
    /// </summary>
    public static (double X, double Y) End((double X, double Y) start, (double X, double Y) pen)
    {
        var (dx, dy) = (pen.X - start.X, pen.Y - start.Y);
        var degrees = Math.Atan2(dy, dx) * 180 / Math.PI;
        var snapped = Math.Round(degrees / Step) * Step;
        if (Math.Abs(degrees - snapped) > SnapDegrees)
        {
            return pen;
        }

        var (sin, cos) = PointMath.SinCos(snapped);
        var length = PointMath.Distance(start.X, start.Y, pen.X, pen.Y);
        return (start.X + (length * cos), start.Y + (length * sin));
    }

    /// <summary>
    /// Points evenly spaced from the start to the end, both included, no further apart than <paramref name="spacing"/>, so that a
    /// tapered end has points to shape.
    /// </summary>
    public static IReadOnlyList<(double X, double Y)> Points((double X, double Y) start, (double X, double Y) end, double spacing)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spacing);

        var count = Math.Max(1, (int)Math.Ceiling(PointMath.Distance(start.X, start.Y, end.X, end.Y) / spacing));
        var points = new (double X, double Y)[count + 1];
        for (var i = 0; i <= count; i++)
        {
            var share = (double)i / count;
            points[i] = (start.X + ((end.X - start.X) * share), start.Y + ((end.Y - start.Y) * share));
        }

        return points;
    }
}
