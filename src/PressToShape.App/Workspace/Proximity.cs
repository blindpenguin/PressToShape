using System;

namespace PressToShape.App.Workspace;

/// <summary>Whether a point is close to a rectangle.</summary>
internal static class Proximity
{
    /// <summary>Whether the point is inside the rectangle or at most <paramref name="distance"/> away from its edge.</summary>
    public static bool IsWithin(double x, double y, double left, double top, double width, double height, double distance)
    {
        var dx = Math.Max(0, Math.Max(left - x, x - (left + width)));
        var dy = Math.Max(0, Math.Max(top - y, y - (top + height)));
        return (dx * dx) + (dy * dy) <= distance * distance;
    }
}
