using System;
using System.Collections.Generic;
using PressToShape.Core.Generators;

namespace PressToShape.App.Workspace;

/// <summary>What a handle of a generator layout changes.</summary>
internal enum GeneratorHandleType
{
    GridSpacing,
    GridCount,
    StartRadius,
    EndRadius,
    AreaSize,
}

/// <summary>
/// Where the layout handles of a generator are and which settings a pointer position means. Pure functions, document units, like
/// <see cref="RadiusHandles"/>. The positions are those of the layout without jitter. A drag is always computed from the settings at the
/// press. A drag of a grid handle keeps the first copy where it is, so the handle stays under the pointer while the grid grows.
/// </summary>
internal static class GeneratorHandles
{
    /// <summary>How far the count handle lies right of and below the last copy, in screen pixels.</summary>
    public const double CountMargin = 24;

    /// <summary>The handles of the layout and where they are, in the order in which they win a hit at the same distance.</summary>
    public static IReadOnlyList<(GeneratorHandleType Type, double X, double Y)> Positions(GeneratorSettings settings, double zoomPercent)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var result = new List<(GeneratorHandleType, double, double)>(2);
        foreach (var type in TypesOf(settings.Layout))
        {
            var (localX, localY) = LocalOf(settings, type, zoomPercent);
            var (x, y) = ToDocument(settings, localX, localY);
            result.Add((type, x, y));
        }

        return result;
    }

    /// <summary>The handle whose grab area contains the document point, or <c>null</c>. The closest one wins.</summary>
    /// <param name="grabSize">The size of the grab area in screen pixels.</param>
    public static GeneratorHandleType? Hit(GeneratorSettings settings, double x, double y, double zoomPercent, double grabSize = RadiusHandles.GrabSize)
    {
        var half = grabSize / 2 / (zoomPercent / 100);
        GeneratorHandleType? best = null;
        var bestDistance = double.MaxValue;
        foreach (var (type, hx, hy) in Positions(settings, zoomPercent))
        {
            var (dx, dy) = Turn(x - hx, y - hy, -settings.Angle);
            var distance = Math.Sqrt(dx * dx + dy * dy);
            if (Math.Abs(dx) <= half && Math.Abs(dy) <= half && distance < bestDistance - 1e-9)
            {
                best = type;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>
    /// How far the handle is from the pointer in the frame of the layout. Pass it to <see cref="Drag"/> for the whole drag, so a handle
    /// that is pressed beside its center does not jump.
    /// </summary>
    public static (double X, double Y) GrabOffset(GeneratorSettings settings, GeneratorHandleType type, double x, double y, double zoomPercent)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var (handleX, handleY) = LocalOf(settings, type, zoomPercent);
        var (localX, localY) = ToLocal(settings, x, y);
        return (handleX - localX, handleY - localY);
    }

    /// <summary>The settings for a handle dragged to the pointer.</summary>
    /// <param name="settings">The settings at the press.</param>
    public static GeneratorSettings Drag(GeneratorSettings settings, GeneratorHandleType type, double x, double y, (double X, double Y) grabOffset, double zoomPercent)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var (localX, localY) = ToLocal(settings, x, y);
        var targetX = localX + grabOffset.X;
        var targetY = localY + grabOffset.Y;
        var (firstX, firstY) = FirstOfGrid(settings);
        switch (type)
        {
            case GeneratorHandleType.GridSpacing:
                return Anchored(settings, settings with { SpacingX = Length(targetX - firstX), SpacingY = Length(targetY - firstY) });
            case GeneratorHandleType.GridCount:
                var margin = CountMargin / (zoomPercent / 100);
                return Anchored(settings, settings with
                {
                    Columns = Count(targetX - margin - firstX, settings.SpacingX, settings.Columns),
                    Rows = Count(targetY - margin - firstY, settings.SpacingY, settings.Rows),
                });
            case GeneratorHandleType.StartRadius:
                return settings with { StartRadius = Length(Math.Sqrt(targetX * targetX + targetY * targetY)) };
            case GeneratorHandleType.EndRadius:
                return settings with { EndRadius = Length(Math.Sqrt(targetX * targetX + targetY * targetY)) };
            default:
                return settings with { AreaWidth = Length(2 * Math.Abs(targetX)), AreaHeight = Length(2 * Math.Abs(targetY)) };
        }
    }

    private static GeneratorHandleType[] TypesOf(GeneratorLayoutType layout) => layout switch
    {
        GeneratorLayoutType.Grid => [GeneratorHandleType.GridCount, GeneratorHandleType.GridSpacing],
        GeneratorLayoutType.Circle => [GeneratorHandleType.StartRadius, GeneratorHandleType.EndRadius],
        _ => [GeneratorHandleType.AreaSize],
    };

    private static (double X, double Y) LocalOf(GeneratorSettings s, GeneratorHandleType type, double zoomPercent)
    {
        var (firstX, firstY) = FirstOfGrid(s);
        switch (type)
        {
            case GeneratorHandleType.GridSpacing:
                return (firstX + s.SpacingX, firstY + s.SpacingY);
            case GeneratorHandleType.GridCount:
                var margin = CountMargin / (zoomPercent / 100);
                return (-firstX + margin, -firstY + margin);
            case GeneratorHandleType.StartRadius:
                return Polar(s.StartRadius, s.StartAngle);
            case GeneratorHandleType.EndRadius:
                // Where the last copy is: a full turn leaves the last step free, and a single copy stays at the start.
                var part = s.CircleCount == 1 ? 0 : Math.Abs(s.SweepAngle) >= 360 ? (s.CircleCount - 1.0) / s.CircleCount : 1;
                return Polar(s.EndRadius, s.StartAngle + s.SweepAngle * part);
            default:
                return (s.AreaWidth / 2, s.AreaHeight / 2);
        }
    }

    private static (double X, double Y) FirstOfGrid(GeneratorSettings s) => (-(s.Columns - 1) / 2.0 * s.SpacingX, -(s.Rows - 1) / 2.0 * s.SpacingY);

    // Moves the center of the layout so that the first copy of the grid stays where it was.
    private static GeneratorSettings Anchored(GeneratorSettings before, GeneratorSettings after)
    {
        var (oldX, oldY) = FirstOfGrid(before);
        var (newX, newY) = FirstOfGrid(after);
        var (x, y) = ToDocument(before, oldX - newX, oldY - newY);
        return after with { OriginX = x, OriginY = y };
    }

    private static int Count(double distance, double spacing, int current) =>
        spacing > 0 ? (int)Math.Clamp(Math.Round(distance / spacing) + 1, 1, GeneratorSettings.MaxCopies) : current;

    private static double Length(double value) => Math.Clamp(value, 0, GeneratorSettings.MaxLength);

    private static (double X, double Y) Polar(double radius, double degrees) => Turn(radius, 0, degrees);

    private static (double X, double Y) ToDocument(GeneratorSettings s, double x, double y)
    {
        var (turnedX, turnedY) = Turn(s.Mirrored ? -x : x, y, s.Angle);
        return (s.OriginX + turnedX, s.OriginY + turnedY);
    }

    private static (double X, double Y) ToLocal(GeneratorSettings s, double x, double y)
    {
        var (localX, localY) = Turn(x - s.OriginX, y - s.OriginY, -s.Angle);
        return (s.Mirrored ? -localX : localX, localY);
    }

    private static (double X, double Y) Turn(double x, double y, double degrees)
    {
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        return (x * cos - y * sin, x * sin + y * cos);
    }
}
