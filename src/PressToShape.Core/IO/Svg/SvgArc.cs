using System;
using System.Collections.Generic;

namespace PressToShape.Core.IO.Svg;

/// <summary>An elliptical arc of path data as cubic curves, after the conversion in the SVG specification.</summary>
internal static class SvgArc
{
    /// <summary>The curves from <paramref name="from"/> to <paramref name="to"/>, or none if the arc is a straight line.</summary>
    public static List<((double X, double Y) First, (double X, double Y) Second, (double X, double Y) End)> ToCubics(
        (double X, double Y) from, double radiusX, double radiusY, double degrees, bool large, bool sweep, (double X, double Y) to)
    {
        var curves = new List<((double, double), (double, double), (double, double))>();
        var rx = Math.Abs(radiusX);
        var ry = Math.Abs(radiusY);
        if (rx < 1e-9 || ry < 1e-9)
        {
            return curves;
        }

        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        var halfX = (from.X - to.X) / 2;
        var halfY = (from.Y - to.Y) / 2;
        var x = cos * halfX + sin * halfY;
        var y = -sin * halfX + cos * halfY;

        // Radii that are too small to reach are made larger.
        var tooSmall = x * x / (rx * rx) + y * y / (ry * ry);
        if (tooSmall > 1)
        {
            rx *= Math.Sqrt(tooSmall);
            ry *= Math.Sqrt(tooSmall);
        }

        var below = rx * rx * y * y + ry * ry * x * x;
        var factor = Math.Sqrt(Math.Max(0, (rx * rx * ry * ry - below) / below)) * (large == sweep ? -1 : 1);
        var centerX = factor * rx * y / ry;
        var centerY = -factor * ry * x / rx;
        var start = Math.Atan2((y - centerY) / ry, (x - centerX) / rx);
        var turn = Math.Atan2((-y - centerY) / ry, (-x - centerX) / rx) - start;
        if (sweep && turn < 0)
        {
            turn += 2 * Math.PI;
        }
        else if (!sweep && turn > 0)
        {
            turn -= 2 * Math.PI;
        }

        var middleX = cos * centerX - sin * centerY + (from.X + to.X) / 2;
        var middleY = sin * centerX + cos * centerY + (from.Y + to.Y) / 2;
        var parts = Math.Max(1, (int)Math.Ceiling(Math.Abs(turn) / (Math.PI / 2) - 1e-9));
        var step = turn / parts;
        var reach = 4.0 / 3 * Math.Tan(step / 4);
        (double X, double Y) Place(double u, double v) => (middleX + cos * rx * u - sin * ry * v, middleY + sin * rx * u + cos * ry * v);
        for (var i = 0; i < parts; i++)
        {
            var (s0, c0) = Math.SinCos(start + i * step);
            var (s1, c1) = Math.SinCos(start + (i + 1) * step);
            curves.Add((Place(c0 - reach * s0, s0 + reach * c0), Place(c1 + reach * s1, s1 - reach * c1), i == parts - 1 ? to : Place(c1, s1)));
        }

        return curves;
    }
}
