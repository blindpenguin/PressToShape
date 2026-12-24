using System;
using System.Collections.Generic;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>What a handle of a generator layout changes.</summary>
internal enum GeneratorHandleType
{
    SpacingX,
    SpacingY,
    Ring,
    SpiralRadius,
    ArcStart,
    ArcEnd,
    AreaWidth,
    AreaHeight,
}

/// <summary>A handle and where it is, in document units.</summary>
internal readonly record struct GeneratorHandle(GeneratorHandleType Type, double X, double Y);

/// <summary>
/// Where the layout handles of a generator are and which settings a drag means. Pure functions, document units, like
/// <see cref="RadiusHandles"/>. A drag is always computed from the generator at the press and the press point, so a handle that is pressed
/// beside its center does not jump. Sizes in "screen pixels" are turned into document units with the zoom.
/// </summary>
internal static class GeneratorHandles
{
    /// <summary>How far past the edge of the last copy the spiral knob sits, along the ring.</summary>
    public const double KnobMargin = 14;

    /// <summary>An end radius this close to the start radius snaps to it, which gives a plain circle again.</summary>
    public const double SpiralSnap = 8;

    /// <summary>The space between the copies of a circle and the track inside them that shows the covered range.</summary>
    public const double TrackGap = 6;

    /// <summary>The distance between the two knobs of the track when its ends are at the same place.</summary>
    public const double KnobSpread = 14;

    // Below these sizes on the screen the handles would lie on each other.
    private const double SmallestSpacing = 24;
    private const double SmallestRadius = 24;

    // Where the radius handle likes to be: at the bottom left, away from the rotate handle and the usual start of a circle.
    private const double RadiusHandleDirection = 135;

    private const double FullTurnSnap = 3;
    private const int OutlineSteps = 90;

    /// <summary>The point handles of the generator's layout, in the order in which they win a hit at the same distance.</summary>
    public static IReadOnlyList<GeneratorHandle> Positions(GroupShape generator, double zoomPercent)
    {
        var settings = SettingsOf(generator);
        var scale = zoomPercent / 100;
        var result = new List<GeneratorHandle>(5);
        void Add(GeneratorHandleType type, (double X, double Y) local)
        {
            var (x, y) = ToDocument(settings, local.X, local.Y);
            result.Add(new GeneratorHandle(type, x, y));
        }

        switch (settings.Layout)
        {
            case GeneratorLayoutType.Grid:
                var (firstX, firstY) = FirstOfGrid(settings);
                if (settings.Columns > 1 && settings.SpacingX * scale >= SmallestSpacing)
                {
                    Add(GeneratorHandleType.SpacingX, (firstX + settings.SpacingX / 2, firstY));
                }

                if (settings.Rows > 1 && settings.SpacingY * scale >= SmallestSpacing)
                {
                    Add(GeneratorHandleType.SpacingY, (firstX, firstY + settings.SpacingY / 2));
                }

                break;
            case GeneratorLayoutType.Circle:
                Add(GeneratorHandleType.SpiralRadius, Polar(settings.EndRadius, SpiralKnobAngle(generator, scale)));
                if (RadiusKnob(settings, scale) is { } radiusKnob)
                {
                    Add(GeneratorHandleType.Ring, radiusKnob);
                }

                if (ArcKnobs(generator, scale) is var (startKnob, endKnob))
                {
                    Add(GeneratorHandleType.ArcStart, startKnob);
                    Add(GeneratorHandleType.ArcEnd, endKnob);
                }

                break;
            default:
                Add(GeneratorHandleType.AreaWidth, (settings.AreaWidth / 2, 0));
                Add(GeneratorHandleType.AreaHeight, (0, settings.AreaHeight / 2));
                break;
        }

        return result;
    }

    /// <summary>The closed or open line that shows what the layout covers: the ring of a circle or the edge of a scatter area. Empty for a grid.</summary>
    public static IReadOnlyList<(double X, double Y)> Outline(GeneratorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var result = new List<(double, double)>();
        if (settings.Layout == GeneratorLayoutType.Circle)
        {
            for (var i = 0; i <= OutlineSteps; i++)
            {
                var part = (double)i / OutlineSteps;
                var radius = settings.StartRadius + (settings.EndRadius - settings.StartRadius) * part;
                var (x, y) = Polar(radius, settings.StartAngle + settings.SweepAngle * part);
                result.Add(ToDocument(settings, x, y));
            }
        }
        else if (settings.Layout == GeneratorLayoutType.Scatter)
        {
            var (w, h) = (settings.AreaWidth / 2, settings.AreaHeight / 2);
            if (settings.Area == ScatterAreaType.Rectangle)
            {
                foreach (var (x, y) in new[] { (-w, -h), (w, -h), (w, h), (-w, h), (-w, -h) })
                {
                    result.Add(ToDocument(settings, x, y));
                }
            }
            else
            {
                for (var i = 0; i <= OutlineSteps; i++)
                {
                    var (x, y) = Polar(1, 360.0 * i / OutlineSteps);
                    result.Add(ToDocument(settings, x * w, y * h));
                }
            }
        }

        return result;
    }

    /// <summary>
    /// The place on the start radius where the spiral knob makes a plain circle again, or <c>null</c> for a plain circle and other layouts.
    /// </summary>
    public static (double X, double Y)? Home(GroupShape generator, double zoomPercent)
    {
        var settings = SettingsOf(generator);
        if (settings.Layout != GeneratorLayoutType.Circle || settings.StartRadius == settings.EndRadius)
        {
            return null;
        }

        var (x, y) = Polar(settings.StartRadius, SpiralKnobAngle(generator, zoomPercent / 100));
        return ToDocument(settings, x, y);
    }

    /// <summary>
    /// The arc just inside the copies of a circle, from its start to its end. Empty for other layouts and while it would be too small on the
    /// screen.
    /// </summary>
    public static IReadOnlyList<(double X, double Y)> Track(GroupShape generator, double zoomPercent)
    {
        var settings = SettingsOf(generator);
        var scale = zoomPercent / 100;
        if (settings.Layout != GeneratorLayoutType.Circle || TrackRadii(generator, scale) is not var (from, to))
        {
            return [];
        }

        var result = new List<(double, double)>(OutlineSteps + 1);
        for (var i = 0; i <= OutlineSteps; i++)
        {
            var part = (double)i / OutlineSteps;
            var (x, y) = Polar(from + (to - from) * part, settings.StartAngle + settings.SweepAngle * part);
            result.Add(ToDocument(settings, x, y));
        }

        return result;
    }

    /// <summary>
    /// The handle at the document point, or <c>null</c>. A point handle wins over the ring line and over a gap between the copies of a grid.
    /// Ring and gap are only hit where no copy is drawn, so the copies still move the generator.
    /// </summary>
    /// <param name="grabSize">The size of the grab area in screen pixels.</param>
    public static GeneratorHandleType? Hit(GroupShape generator, double x, double y, double zoomPercent, double grabSize = RadiusHandles.GrabSize)
    {
        var settings = SettingsOf(generator);
        var half = grabSize / 2 / (zoomPercent / 100);
        GeneratorHandleType? best = null;
        var bestDistance = double.MaxValue;
        foreach (var handle in Positions(generator, zoomPercent))
        {
            var (dx, dy) = Turn(x - handle.X, y - handle.Y, -settings.Angle);
            var distance = Math.Sqrt(dx * dx + dy * dy);
            if (Math.Abs(dx) <= half && Math.Abs(dy) <= half && distance < bestDistance - 1e-9)
            {
                best = handle.Type;
                bestDistance = distance;
            }
        }

        return best ?? LineOrGapHit(generator, x, y, half);
    }

    /// <summary>The settings for a handle pressed at one point and dragged to another.</summary>
    /// <param name="start">The generator at the press.</param>
    /// <param name="turned">
    /// How far the pointer has gone around the layout's center since the press, for the ends of an arc. A drag passes it, because it can be more
    /// than half a turn. Without it, the short way from the press point counts.
    /// </param>
    public static GeneratorSettings Drag(
        GroupShape start, GeneratorHandleType type, double pressX, double pressY, double x, double y, double zoomPercent, double? turned = null)
    {
        var s = SettingsOf(start);
        var scale = zoomPercent / 100;
        var (px, py) = ToLocal(s, pressX, pressY);
        var (cx, cy) = ToLocal(s, x, y);
        var (firstX, firstY) = FirstOfGrid(s);
        var outward = Math.Sqrt(cx * cx + cy * cy) - Math.Sqrt(px * px + py * py);
        var around = turned ?? TurnBetween(s, pressX, pressY, x, y);
        switch (type)
        {
            case GeneratorHandleType.SpacingX:
                return Anchored(s, s with { SpacingX = Spacing(s.SpacingX, px - firstX, cx - px) });
            case GeneratorHandleType.SpacingY:
                return Anchored(s, s with { SpacingY = Spacing(s.SpacingY, py - firstY, cy - py) });
            case GeneratorHandleType.Ring:
                var low = -Math.Min(s.StartRadius, s.EndRadius);
                var both = Math.Clamp(outward, low, GeneratorSettings.MaxLength - Math.Max(s.StartRadius, s.EndRadius));
                return s with { StartRadius = Length(s.StartRadius + both), EndRadius = Length(s.EndRadius + both) };
            case GeneratorHandleType.SpiralRadius:
                var endRadius = Length(s.EndRadius + outward);
                return s with { EndRadius = Math.Abs(endRadius - s.StartRadius) * scale <= SpiralSnap ? s.StartRadius : endRadius };
            case GeneratorHandleType.ArcStart:
                // The end stays where it is.
                var end = s.StartAngle + s.SweepAngle;
                var sweep = Sweep(s.SweepAngle - around, s.SweepAngle);
                return s with
                {
                    StartAngle = Math.Clamp(Normalized(end - sweep), -GeneratorSettings.MaxAngle, GeneratorSettings.MaxAngle),
                    SweepAngle = sweep,
                };
            case GeneratorHandleType.ArcEnd:
                return s with { SweepAngle = Sweep(s.SweepAngle + around, s.SweepAngle) };
            case GeneratorHandleType.AreaWidth:
                return s with { AreaWidth = Length(Math.Abs(s.AreaWidth + 2 * (cx - px))) };
            default:
                return s with { AreaHeight = Length(Math.Abs(s.AreaHeight + 2 * (cy - py))) };
        }
    }

    /// <summary>How far one point lies around the layout's center from another, in degrees, the short way.</summary>
    public static double TurnBetween(GeneratorSettings settings, double fromX, double fromY, double toX, double toY)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var (ax, ay) = ToLocal(settings, fromX, fromY);
        var (bx, by) = ToLocal(settings, toX, toY);
        return Normalized(AngleOf(bx, by) - AngleOf(ax, ay));
    }

    /// <summary>The number a handle shows while it is dragged.</summary>
    public static double ValueOf(GeneratorSettings settings, GeneratorHandleType type)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return type switch
        {
            GeneratorHandleType.SpacingX => settings.SpacingX,
            GeneratorHandleType.SpacingY => settings.SpacingY,
            GeneratorHandleType.Ring => settings.StartRadius,
            GeneratorHandleType.SpiralRadius => settings.EndRadius,
            GeneratorHandleType.ArcStart => settings.StartAngle,
            GeneratorHandleType.ArcEnd => settings.SweepAngle,
            GeneratorHandleType.AreaWidth => settings.AreaWidth,
            _ => settings.AreaHeight,
        };
    }

    /// <summary>The direction a handle is dragged in, in degrees. For the handles of a circle it follows from where the point is.</summary>
    public static double DirectionOf(GeneratorSettings settings, GeneratorHandleType type, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return type switch
        {
            GeneratorHandleType.SpacingX or GeneratorHandleType.AreaWidth => settings.Angle,
            GeneratorHandleType.SpacingY or GeneratorHandleType.AreaHeight => settings.Angle + 90,
            GeneratorHandleType.Ring or GeneratorHandleType.SpiralRadius => AngleOf(x - settings.OriginX, y - settings.OriginY),
            GeneratorHandleType.ArcStart or GeneratorHandleType.ArcEnd => AngleOf(x - settings.OriginX, y - settings.OriginY) + 90,
            _ => 0,
        };
    }

    /// <summary>The line between two copy centers that shows a spacing of a grid, or <c>null</c> for other handles.</summary>
    public static ((double X, double Y) From, (double X, double Y) To)? Measure(GeneratorSettings settings, GeneratorHandleType type)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (type is not (GeneratorHandleType.SpacingX or GeneratorHandleType.SpacingY))
        {
            return null;
        }

        var (x, y) = FirstOfGrid(settings);
        var (toX, toY) = type == GeneratorHandleType.SpacingX ? (x + settings.SpacingX, y) : (x, y + settings.SpacingY);
        return (ToDocument(settings, x, y), ToDocument(settings, toX, toY));
    }

    private static GeneratorHandleType? LineOrGapHit(GroupShape generator, double x, double y, double half)
    {
        var settings = SettingsOf(generator);
        if (settings.Layout == GeneratorLayoutType.Circle)
        {
            var outline = Outline(settings);
            for (var i = 1; i < outline.Count; i++)
            {
                if (DistanceToSegment((x, y), outline[i - 1], outline[i]) <= half)
                {
                    return GeneratorCopies.ShapeAt(generator, x, y) is null ? GeneratorHandleType.Ring : null;
                }
            }
        }
        else if (settings.Layout == GeneratorLayoutType.Grid && GeneratorCopies.ShapeAt(generator, x, y) is null)
        {
            var (localX, localY) = ToLocal(settings, x, y);
            var (firstX, firstY) = FirstOfGrid(settings);
            var insideX = localX > firstX && localX < -firstX;
            var insideY = localY > firstY && localY < -firstY;

            // Between two columns at the height of the grid, or between two rows at its width. Where both gaps cross, the columns win.
            if (insideX && localY >= firstY - half && localY <= -firstY + half && IsBetween(localX - firstX, settings.SpacingX, half))
            {
                return GeneratorHandleType.SpacingX;
            }

            if (insideY && localX >= firstX - half && localX <= -firstX + half && IsBetween(localY - firstY, settings.SpacingY, half))
            {
                return GeneratorHandleType.SpacingY;
            }
        }

        return null;
    }

    // Not right at a column or row, where a copy is or would be.
    private static bool IsBetween(double fromFirst, double spacing, double half)
    {
        if (spacing <= 0)
        {
            return false;
        }

        var inStep = fromFirst % spacing;
        return inStep > half && inStep < spacing - half;
    }

    private static double DistanceToSegment((double X, double Y) p, (double X, double Y) a, (double X, double Y) b)
    {
        var (dx, dy) = (b.X - a.X, b.Y - a.Y);
        var length = dx * dx + dy * dy;
        var t = length > 0 ? Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / length, 0, 1) : 0;
        var (ex, ey) = (p.X - a.X - t * dx, p.Y - a.Y - t * dy);
        return Math.Sqrt(ex * ex + ey * ey);
    }

    private static double LastHalfSize(GroupShape generator)
    {
        var copies = GeneratorCopies.Of(generator);
        return HalfSize(copies.Last ?? copies.First);
    }

    private static double HalfSize(GeneratorCopies.EndCopy? copy) => copy is { } end ? Math.Max(end.SourceWidth, end.SourceHeight) * end.Scale / 2 : 0;

    // Just after the last copy, but not past halfway to the next one, or halfway across the open part of an arc.
    private static double SpiralKnobAngle(GroupShape generator, double scale)
    {
        var s = SettingsOf(generator);
        var along = (LastHalfSize(generator) + KnobMargin / scale) / Math.Max(s.EndRadius, 1) * 180 / Math.PI;
        var room = Math.Abs(s.SweepAngle) >= 360 ? 180.0 / Math.Max(s.CircleCount, 2) : (360 - Math.Abs(s.SweepAngle)) / 2;
        return LastAngle(s) + (s.SweepAngle < 0 ? -1 : 1) * Math.Min(along, room);
    }

    // On the ring halfway between two copies, in the gap nearest to the bottom left as it is seen. The gap that closes a full circle is left to
    // the spiral knob. Null while the ring is too small on the screen.
    private static (double X, double Y)? RadiusKnob(GeneratorSettings s, double scale)
    {
        var full = Math.Abs(s.SweepAngle) >= 360;
        var angles = new List<double>();
        if (s.SweepAngle != 0 && s.CircleCount > 1)
        {
            var step = s.SweepAngle / (full ? s.CircleCount : s.CircleCount - 1);
            for (var i = 0; i < s.CircleCount - 1; i++)
            {
                angles.Add(s.StartAngle + step * (i + 0.5));
            }
        }
        else
        {
            angles.Add(s.StartAngle + (s.SweepAngle != 0 && !full ? s.SweepAngle / 2 : 180));
        }

        var best = angles[0];
        var bestDistance = double.MaxValue;
        foreach (var angle in angles)
        {
            var (x, y) = Polar(1, angle);
            var (atX, atY) = ToDocument(s, x, y);
            var distance = Math.Abs(Normalized(AngleOf(atX - s.OriginX, atY - s.OriginY) - RadiusHandleDirection));
            if (distance < bestDistance - 1e-9)
            {
                (best, bestDistance) = (angle, distance);
            }
        }

        var part = s.SweepAngle == 0 ? 0 : Math.Clamp((best - s.StartAngle) / s.SweepAngle, 0, 1);
        var radius = s.StartRadius + (s.EndRadius - s.StartRadius) * part;
        return radius * scale >= SmallestRadius ? Polar(radius, best) : null;
    }

    // The radius of the track at its start and at its end, or null when there is not enough room inside the copies.
    private static (double From, double To)? TrackRadii(GroupShape generator, double scale)
    {
        var settings = SettingsOf(generator);
        var copies = GeneratorCopies.Of(generator);
        var from = settings.StartRadius - HalfSize(copies.First) - TrackGap / scale;
        var to = settings.EndRadius - HalfSize(copies.Last ?? copies.First) - TrackGap / scale;
        return Math.Min(from, to) * scale >= SmallestRadius ? (from, to) : null;
    }

    // The angle of the last copy. A full turn leaves the last step free, and a single copy stays at the start.
    private static double LastAngle(GeneratorSettings s)
    {
        var part = s.CircleCount == 1 ? 0 : Math.Abs(s.SweepAngle) >= 360 ? (s.CircleCount - 1.0) / s.CircleCount : 1;
        return s.StartAngle + s.SweepAngle * part;
    }

    // The knobs lie exactly on the ends of the track. Where those meet, they move apart along it, so that each can be grabbed: into the arc
    // of a full circle, and away from each other when the arc is empty.
    private static ((double X, double Y) Start, (double X, double Y) End)? ArcKnobs(GroupShape generator, double scale)
    {
        if (TrackRadii(generator, scale) is not var (from, to))
        {
            return null;
        }

        var s = SettingsOf(generator);
        var start = Polar(from, s.StartAngle);
        var end = Polar(to, s.StartAngle + s.SweepAngle);
        if (Math.Sqrt((end.X - start.X) * (end.X - start.X) + (end.Y - start.Y) * (end.Y - start.Y)) * scale >= KnobSpread)
        {
            return (start, end);
        }

        var aside = KnobSpread / 2 / scale / Math.Max(from, to) * 180 / Math.PI;
        aside *= (s.SweepAngle < 0 ? -1 : 1) * (Math.Abs(s.SweepAngle) > 180 ? 1 : -1);
        return (Polar(from, s.StartAngle + aside), Polar(to, s.StartAngle + s.SweepAngle - aside));
    }

    // A sweep in the direction of the old one. The two ends stop where they meet, at a full turn and at nothing, instead of passing each other.
    private static double Sweep(double angle, double old)
    {
        var sign = old < 0 ? -1 : 1;
        var sweep = Math.Clamp(angle * sign, 0, 360);
        return sign * (sweep > 360 - FullTurnSnap ? 360 : sweep);
    }

    private static double Normalized(double degrees)
    {
        var result = degrees % 360;
        return result > 180 ? result - 360 : result <= -180 ? result + 360 : result;
    }

    private static double AngleOf(double x, double y) => Math.Atan2(y, x) * 180 / Math.PI;

    // The pointer keeps its share of the spacing: between the columns k and k + 1 it moves k + 1/2 times as far as the spacing grows.
    private static double Spacing(double spacing, double pressFromFirst, double moved)
    {
        var gap = spacing > 0 ? Math.Max(Math.Floor(pressFromFirst / spacing), 0) : 0;
        return Length(spacing + moved / (gap + 0.5));
    }

    private static double Length(double value) => Math.Clamp(value, 0, GeneratorSettings.MaxLength);

    private static GeneratorSettings SettingsOf(GroupShape generator)
    {
        ArgumentNullException.ThrowIfNull(generator);
        return generator.Generator ?? throw new ArgumentException("The group is not a generator.", nameof(generator));
    }

    private static (double X, double Y) FirstOfGrid(GeneratorSettings s) => (-(s.Columns - 1) / 2.0 * s.SpacingX, -(s.Rows - 1) / 2.0 * s.SpacingY);

    // Moves the center of the layout so that the first copy of the grid stays where it was.
    internal static GeneratorSettings Anchored(GeneratorSettings before, GeneratorSettings after)
    {
        var (oldX, oldY) = FirstOfGrid(before);
        var (newX, newY) = FirstOfGrid(after);
        var (x, y) = ToDocument(before, oldX - newX, oldY - newY);
        return after with { OriginX = x, OriginY = y };
    }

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
