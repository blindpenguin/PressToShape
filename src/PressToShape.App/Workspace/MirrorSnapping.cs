using System;
using System.Collections.Generic;
using PressToShape.Core.Mirroring;

namespace PressToShape.App.Workspace;

/// <summary>Snapping to the axes of a mirror, so halves can be joined: an end only joins if it lies exactly on the axis.</summary>
internal static class MirrorSnapping
{
    /// <summary>The point on the axis (or on the crossing of both) if the point is within the tolerance of it, otherwise <c>null</c>.</summary>
    public static (double X, double Y)? Point(MirrorSettings settings, double x, double y, double tolerance)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var (dx, dy) = Offset(settings, [(x, y)], tolerance, out var snapped);
        return snapped ? (x + dx, y + dy) : null;
    }

    /// <summary>The smallest move that puts one of the points on each axis that one of them is near. The axes are at right angles.</summary>
    public static (double Dx, double Dy) Offset(MirrorSettings settings, IEnumerable<(double X, double Y)> points, double tolerance) =>
        Offset(settings, points, tolerance, out _);

    private static (double Dx, double Dy) Offset(MirrorSettings settings, IEnumerable<(double X, double Y)> points, double tolerance, out bool snapped)
    {
        var count = settings.SecondAxis ? 2 : 1;
        var nearest = new (double Distance, double Dx, double Dy)?[count];
        foreach (var (x, y) in points)
        {
            for (var i = 0; i < count; i++)
            {
                var axis = MirrorAxis.Of(settings, i);
                var distance = Math.Abs(axis.Distance(x, y));
                if (distance <= tolerance && (nearest[i] is not { } best || distance < best.Distance))
                {
                    var (px, py) = axis.Project(x, y);
                    nearest[i] = (distance, px - x, py - y);
                }
            }
        }

        double dx = 0, dy = 0;
        snapped = false;
        foreach (var entry in nearest)
        {
            if (entry is { } move)
            {
                dx += move.Dx;
                dy += move.Dy;
                snapped = true;
            }
        }

        return (dx, dy);
    }
}
