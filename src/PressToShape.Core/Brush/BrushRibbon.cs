using System;
using System.Collections.Generic;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Brush;

/// <summary>
/// The area of a preview line with a changing width as one polygon: along one side, round the end, back along the other side and
/// round the start. It is far less to draw than the outline of a finished path, and is filled with the non-zero rule.
/// </summary>
public static class BrushRibbon
{
    // The straight pieces of each round end.
    private const int CapSteps = 8;

    /// <param name="points">The line.</param>
    /// <param name="factors">The share of the width at every point, or null for the full width.</param>
    /// <param name="width">The full width.</param>
    /// <returns>The corners of the polygon, or nothing without a point.</returns>
    public static IReadOnlyList<(double X, double Y)> Outline(IReadOnlyList<(double X, double Y)> points, IReadOnlyList<double>? factors, double width)
    {
        ArgumentNullException.ThrowIfNull(points);
        var count = points.Count;
        if (count == 0)
        {
            return [];
        }

        var half = double.IsFinite(width) ? Math.Max(0, width / 2) : 0;
        double Radius(int i) => factors is null ? half : half * Math.Max(0, factors[i]);

        var normals = Normals(points);
        var left = new List<(double X, double Y)>(count);
        var right = new List<(double X, double Y)>(count);
        for (var i = 0; i < count; i++)
        {
            var (x, y) = points[i];
            var radius = Radius(i);
            var before = normals[Math.Max(0, i - 1)];
            var after = normals[Math.Min(normals.Length - 1, i)];
            left.Add((x + (before.X * radius), y + (before.Y * radius)));
            right.Add((x - (before.X * radius), y - (before.Y * radius)));

            // Where the line turns, both directions get their own corner, so a sharp turn keeps its width.
            if (before != after)
            {
                left.Add((x + (after.X * radius), y + (after.Y * radius)));
                right.Add((x - (after.X * radius), y - (after.Y * radius)));
            }
        }

        var outline = new List<(double X, double Y)>(left.Count + right.Count + (2 * CapSteps));
        outline.AddRange(left);
        AddCap(outline, points[count - 1], Radius(count - 1), normals[^1]);
        right.Reverse();
        outline.AddRange(right);
        AddCap(outline, points[0], Radius(0), (-normals[0].X, -normals[0].Y));
        return outline;
    }

    // The unit normal of every segment. A segment without length takes the one before.
    private static (double X, double Y)[] Normals(IReadOnlyList<(double X, double Y)> points)
    {
        var normals = new (double X, double Y)[Math.Max(1, points.Count - 1)];
        var last = (X: 0.0, Y: 1.0);
        for (var i = 0; i < normals.Length; i++)
        {
            if (i + 1 < points.Count)
            {
                var (x, y) = (points[i + 1].X - points[i].X, points[i + 1].Y - points[i].Y);
                var length = PointMath.Length(x, y);
                if (length > 0 && double.IsFinite(length))
                {
                    last = (-y / length, x / length);
                }
            }

            normals[i] = last;
        }

        return normals;
    }

    // Half a circle from the side of the normal, forward around the end, to the other side.
    private static void AddCap(List<(double X, double Y)> outline, (double X, double Y) center, double radius, (double X, double Y) normal)
    {
        for (var step = 1; step < CapSteps; step++)
        {
            var (sin, cos) = Math.SinCos(Math.PI * step / CapSteps);
            outline.Add((center.X + (radius * ((normal.X * cos) + (normal.Y * sin))), center.Y + (radius * ((normal.Y * cos) - (normal.X * sin)))));
        }
    }
}
