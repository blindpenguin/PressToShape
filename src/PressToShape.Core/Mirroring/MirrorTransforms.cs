using System;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Mirroring;

/// <summary>Move, turn, resize and flip a whole mirror: its sources and its axes change together, so it looks the same apart from the transform.</summary>
public static class MirrorTransforms
{
    /// <summary>The mirror moved by the distance.</summary>
    public static GroupShape Moved(GroupShape mirror, double dx, double dy)
    {
        var settings = Settings(mirror);
        return mirror with
        {
            Children = Map(mirror.Children, shape => shape with { X = shape.X + dx, Y = shape.Y + dy }, group => Moved(group, dx, dy)),
            Mirror = settings with { X = settings.X + dx, Y = settings.Y + dy },
        };
    }

    /// <summary>The mirror turned around the point by the angle in degrees, clockwise on the screen.</summary>
    public static GroupShape Turned(GroupShape mirror, double pivotX, double pivotY, double degrees)
    {
        var settings = Settings(mirror);
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        (double X, double Y) Turn(double x, double y) =>
            (pivotX + (x - pivotX) * cos - (y - pivotY) * sin, pivotY + (x - pivotX) * sin + (y - pivotY) * cos);

        var (axisX, axisY) = Turn(settings.X, settings.Y);
        return mirror with
        {
            Children = Map(
                mirror.Children,
                shape =>
                {
                    var (x, y) = Turn(shape.CenterX, shape.CenterY);
                    return shape with { X = x - shape.Width / 2, Y = y - shape.Height / 2, Rotation = shape.Rotation + degrees };
                },
                group => Turned(group, pivotX, pivotY, degrees)),
            Mirror = settings with { X = axisX, Y = axisY, Angle = settings.Angle + degrees },
        };
    }

    /// <summary>The mirror made larger or smaller around the center of its box.</summary>
    public static GroupShape Scaled(GroupShape mirror, double factor)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        return Scaled(mirror, mirror.CenterX, mirror.CenterY, factor);
    }

    /// <summary>The mirror made larger or smaller around the point. Strokes are not scaled, as in every resize.</summary>
    public static GroupShape Scaled(GroupShape mirror, double pivotX, double pivotY, double factor)
    {
        var settings = Settings(mirror);
        return mirror with
        {
            Children = Map(
                mirror.Children,
                shape => GeneratorTransforms.Sized(shape, pivotX, pivotY, factor),
                group => Scaled(group, pivotX, pivotY, factor)),
            Mirror = settings with { X = pivotX + (settings.X - pivotX) * factor, Y = pivotY + (settings.Y - pivotY) * factor },
        };
    }

    /// <summary>The mirror flipped left to right on the vertical line at <paramref name="lineX"/>.</summary>
    public static GroupShape Flipped(GroupShape mirror, double lineX)
    {
        var settings = Settings(mirror);
        var line = new MirrorAxis(lineX, 0, 0);
        return mirror with
        {
            Children = Map(mirror.Children, shape => ShapeReflection.Reflect(shape, line), group => Flipped(group, lineX)),
            // The normal of the first axis turns round, so its kept side is the other one. That of the second axis does not.
            Mirror = settings with
            {
                X = 2 * lineX - settings.X,
                Angle = -settings.Angle,
                Keep1 = settings.Keep1 == MirrorSide.Positive ? MirrorSide.Negative : MirrorSide.Positive,
            },
        };
    }

    // Changes every shape that is not a group, also the ones in groups and live shapes. A mirror below takes its own transform.
    private static ImmutableArray<Shape> Map(ImmutableArray<Shape> shapes, Func<Shape, Shape> change, Func<GroupShape, GroupShape> mirrored) =>
    [
        .. shapes.Select(shape => shape switch
        {
            GroupShape { Mirror: not null } mirror => mirrored(mirror),
            GroupShape group => group with { Children = Map(group.Children, change, mirrored) },
            _ => change(shape),
        }),
    ];

    private static MirrorSettings Settings(GroupShape mirror)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        return mirror.Mirror ?? throw new ArgumentException("The group is not a mirror.", nameof(mirror));
    }
}
