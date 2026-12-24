using System;
using System.Collections.Generic;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Which copy of a generator has its handles open.</summary>
internal enum CopyEndType
{
    None,
    First,
    Last,
}

/// <summary>What a handle of the first or last copy changes.</summary>
internal enum CopyHandleType
{
    Size,
    Width,
    Height,
    Rotation,
    Opacity,
}

/// <summary>The marker on the first or last copy, in document units.</summary>
internal readonly record struct CopyMarker(CopyEndType End, double X, double Y);

/// <summary>A handle of a copy, in document units.</summary>
internal readonly record struct CopyHandle(CopyHandleType Type, double X, double Y);

/// <summary>
/// The markers on the first and last copy of a generator, the handles of one of them, and which settings a drag means. Pure functions,
/// document units. A handle shows the copy as it is drawn and changes only the first or the last value of one property, so that this copy
/// gets what was dragged: randomness stays and applies on top.
/// </summary>
internal static class GeneratorCopyHandles
{
    /// <summary>The distance of the rotate handle above the copy, in screen pixels.</summary>
    public const double RotateDistance = 24;

    /// <summary>The distance of the opacity slider below the copy, in screen pixels.</summary>
    public const double SliderDistance = 22;

    /// <summary>The length of the opacity slider, in screen pixels.</summary>
    public const double SliderLength = 60;

    // In screen pixels: smaller generators have no markers, a smaller copy gets its handles this far out, and two markers this close
    // are drawn side by side.
    private const double SmallestGenerator = 48;
    private const double SmallestHalf = 20;
    private const double MarkerSpread = 14;

    // With Progress by distance the first copy may not be at 0. Too close to the other end, its own value cannot be set.
    private const double SmallestShare = 0.01;

    public static IReadOnlyList<CopyMarker> Markers(GroupShape generator, double zoomPercent)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var scale = zoomPercent / 100;
        var copies = GeneratorCopies.Of(generator);
        if (copies.First is not { } first || Math.Max(generator.Width, generator.Height) * scale < SmallestGenerator)
        {
            return [];
        }

        if (copies.Last is not { } last)
        {
            return [new CopyMarker(CopyEndType.First, first.CenterX, first.CenterY)];
        }

        var (dx, dy) = (last.CenterX - first.CenterX, last.CenterY - first.CenterY);
        var aside = Math.Sqrt(dx * dx + dy * dy) * scale < MarkerSpread ? MarkerSpread / 2 / scale : 0;
        return
        [
            new CopyMarker(CopyEndType.First, first.CenterX - aside, first.CenterY),
            new CopyMarker(CopyEndType.Last, last.CenterX + aside, last.CenterY),
        ];
    }

    /// <summary>The marker at the document point, or <see cref="CopyEndType.None"/>.</summary>
    public static CopyEndType MarkerAt(GroupShape generator, double x, double y, double zoomPercent, double grabSize = RadiusHandles.GrabSize)
    {
        var half = grabSize / 2 / (zoomPercent / 100);
        var best = CopyEndType.None;
        var bestDistance = double.MaxValue;
        foreach (var marker in Markers(generator, zoomPercent))
        {
            var distance = Distance(x - marker.X, y - marker.Y);
            if (distance <= half && distance < bestDistance)
            {
                (best, bestDistance) = (marker.End, distance);
            }
        }

        return best;
    }

    /// <summary>The copy of that end as it is drawn, or <c>null</c>.</summary>
    public static GeneratorCopies.EndCopy? CopyOf(GroupShape generator, CopyEndType end)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var copies = GeneratorCopies.Of(generator);
        return end switch
        {
            CopyEndType.First => copies.First,
            CopyEndType.Last => copies.Last,
            _ => null,
        };
    }

    /// <summary>The corners of the copy as it is drawn, for its outline. Empty without such a copy.</summary>
    public static IReadOnlyList<(double X, double Y)> Outline(GroupShape generator, CopyEndType end)
    {
        if (CopyOf(generator, end) is not { } copy)
        {
            return [];
        }

        var (w, h) = HalfSize(copy);
        return [At(copy, -w, -h), At(copy, w, -h), At(copy, w, h), At(copy, -w, h)];
    }

    /// <summary>The handles of one copy. Without width and height for a copy that is never stretched.</summary>
    public static IReadOnlyList<CopyHandle> Handles(GroupShape generator, CopyEndType end, double zoomPercent)
    {
        if (CopyOf(generator, end) is not { } copy)
        {
            return [];
        }

        var scale = zoomPercent / 100;
        var (w, h) = HalfSize(copy);
        (w, h) = (Math.Max(w, SmallestHalf / scale), Math.Max(h, SmallestHalf / scale));
        var result = new List<CopyHandle>(10);
        void Add(CopyHandleType type, double x, double y)
        {
            var (atX, atY) = At(copy, x, y);
            result.Add(new CopyHandle(type, atX, atY));
        }

        Add(CopyHandleType.Size, -w, -h);
        Add(CopyHandleType.Size, w, -h);
        Add(CopyHandleType.Size, w, h);
        Add(CopyHandleType.Size, -w, h);
        if (copy.CanStretch)
        {
            Add(CopyHandleType.Width, -w, 0);
            Add(CopyHandleType.Width, w, 0);
            Add(CopyHandleType.Height, 0, -h);
            Add(CopyHandleType.Height, 0, h);
        }

        Add(CopyHandleType.Rotation, 0, -h - RotateDistance / scale);
        var (from, to) = Slider(copy, scale);
        result.Add(new CopyHandle(CopyHandleType.Opacity, from.X + (to.X - from.X) * copy.Opacity, from.Y));
        return result;
    }

    /// <summary>The line of the opacity slider of a copy, upright under it however it is turned.</summary>
    public static ((double X, double Y) From, (double X, double Y) To)? OpacitySlider(GroupShape generator, CopyEndType end, double zoomPercent) =>
        CopyOf(generator, end) is { } copy ? Slider(copy, zoomPercent / 100) : null;

    public static CopyHandle? Hit(GroupShape generator, CopyEndType end, double x, double y, double zoomPercent, double grabSize = RadiusHandles.GrabSize)
    {
        var half = grabSize / 2 / (zoomPercent / 100);
        CopyHandle? best = null;
        var bestDistance = double.MaxValue;
        foreach (var handle in Handles(generator, end, zoomPercent))
        {
            var distance = Distance(x - handle.X, y - handle.Y);
            if (distance <= half && distance < bestDistance - 1e-9)
            {
                (best, bestDistance) = (handle, distance);
            }
        }

        return best;
    }

    /// <summary>The settings for a handle of a copy pressed at one point and dragged to another.</summary>
    /// <param name="start">The generator at the press.</param>
    /// <param name="turned">For the rotation: how far the pointer has gone around the copy since the press, which can be more than half a turn.</param>
    public static GeneratorSettings Drag(
        GroupShape start, CopyEndType end, CopyHandleType type, double pressX, double pressY, double x, double y, double zoomPercent, double? turned = null)
    {
        ArgumentNullException.ThrowIfNull(start);
        var s = start.Generator ?? throw new ArgumentException("The group is not a generator.", nameof(start));
        if (CopyOf(start, end) is not { } copy)
        {
            return s;
        }

        var scale = zoomPercent / 100;
        var p = copy.Progress;
        var (px, py) = Turn(pressX - copy.CenterX, pressY - copy.CenterY, -(copy.SourceRotation + copy.Rotation));
        var (cx, cy) = Turn(x - copy.CenterX, y - copy.CenterY, -(copy.SourceRotation + copy.Rotation));
        var (stretchX, stretchY) = copy.CanStretch ? (copy.StretchX, copy.StretchY) : (1.0, 1.0);
        switch (type)
        {
            case CopyHandleType.Size:
                var halfAtFull = Distance(copy.SourceWidth * stretchX, copy.SourceHeight * stretchY) / 2;
                var grown = halfAtFull > 0 ? (Distance(cx, cy) - Distance(px, py)) / halfAtFull * 100 : 0;
                return s with { Size = Solve(s.Size, end, p, grown, 0, GeneratorSettings.MaxPercent) };
            case CopyHandleType.Width:
                return s with { Width = Solve(s.Width, end, p, Percent(Math.Abs(cx) - Math.Abs(px), copy.SourceWidth * copy.Scale), 0, GeneratorSettings.MaxPercent) };
            case CopyHandleType.Height:
                return s with { Height = Solve(s.Height, end, p, Percent(Math.Abs(cy) - Math.Abs(py), copy.SourceHeight * copy.Scale), 0, GeneratorSettings.MaxPercent) };
            case CopyHandleType.Rotation:
                var around = turned ?? TurnAround(start, end, pressX, pressY, x, y);
                return s with { Rotation = Solve(s.Rotation, end, p, s.Mirrored ? -around : around, -GeneratorSettings.MaxAngle, GeneratorSettings.MaxAngle) };
            default:
                return s with { Opacity = Solve(s.Opacity, end, p, (x - pressX) * scale / SliderLength * 100, 0, 100) };
        }
    }

    /// <summary>How far one point lies around the copy from another, in degrees, the short way.</summary>
    public static double TurnAround(GroupShape generator, CopyEndType end, double fromX, double fromY, double toX, double toY)
    {
        if (CopyOf(generator, end) is not { } copy)
        {
            return 0;
        }

        var turn = (Math.Atan2(toY - copy.CenterY, toX - copy.CenterX) - Math.Atan2(fromY - copy.CenterY, fromX - copy.CenterX)) * 180 / Math.PI;
        return turn > 180 ? turn - 360 : turn <= -180 ? turn + 360 : turn;
    }

    // The drawn value is the base value of the copy plus its randomness, so the base moves by as much as the drawn value shall.
    private static Variation Solve(Variation variation, CopyEndType end, double progress, double change, double min, double max)
    {
        var share = end == CopyEndType.First ? 1 - progress : progress;
        if (change == 0 || share < SmallestShare)
        {
            return variation;
        }

        var wanted = variation.Start + (variation.End - variation.Start) * progress + change;
        return end == CopyEndType.First
            ? variation with { Start = Math.Clamp((wanted - variation.End * progress) / share, min, max) }
            : variation with { End = Math.Clamp((wanted - variation.Start * (1 - progress)) / share, min, max) };
    }

    // A side of the copy that grows by this much on one side grows by twice that in total.
    private static double Percent(double grown, double sizeAtFull) => sizeAtFull > 0 ? 2 * grown / sizeAtFull * 100 : 0;

    private static (double Width, double Height) HalfSize(GeneratorCopies.EndCopy copy) =>
        (copy.SourceWidth * copy.Scale * (copy.CanStretch ? copy.StretchX : 1) / 2,
         copy.SourceHeight * copy.Scale * (copy.CanStretch ? copy.StretchY : 1) / 2);

    private static ((double X, double Y) From, (double X, double Y) To) Slider(GeneratorCopies.EndCopy copy, double scale)
    {
        var (w, h) = HalfSize(copy);
        (w, h) = (Math.Max(w, SmallestHalf / scale), Math.Max(h, SmallestHalf / scale));
        var (sin, cos) = Math.SinCos((copy.SourceRotation + copy.Rotation) * Math.PI / 180);
        var y = copy.CenterY + Math.Abs(w * sin) + Math.Abs(h * cos) + SliderDistance / scale;
        return ((copy.CenterX - SliderLength / 2 / scale, y), (copy.CenterX + SliderLength / 2 / scale, y));
    }

    // A point in the frame of the copy, in document units.
    private static (double X, double Y) At(GeneratorCopies.EndCopy copy, double x, double y)
    {
        var (turnedX, turnedY) = Turn(x, y, copy.SourceRotation + copy.Rotation);
        return (copy.CenterX + turnedX, copy.CenterY + turnedY);
    }

    private static (double X, double Y) Turn(double x, double y, double degrees)
    {
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        return (x * cos - y * sin, x * sin + y * cos);
    }

    private static double Distance(double x, double y) => Math.Sqrt(x * x + y * y);
}
