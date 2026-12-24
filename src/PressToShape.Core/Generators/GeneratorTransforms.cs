using System;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Generators;

/// <summary>
/// Move, turn, resize and mirror a whole generator: its sources and the frame of its layout change together, so it looks the same apart
/// from the transform. Strokes are not scaled, as in every resize.
/// </summary>
public static class GeneratorTransforms
{
    /// <summary>The generator moved by the distance.</summary>
    public static GroupShape Moved(GroupShape generator, double dx, double dy)
    {
        var settings = Settings(generator);
        return generator with
        {
            Children = Map(generator.Children, shape => shape with { X = shape.X + dx, Y = shape.Y + dy }, mirror => MirrorTransforms.Moved(mirror, dx, dy)),
            Generator = settings with { OriginX = settings.OriginX + dx, OriginY = settings.OriginY + dy },
        };
    }

    /// <summary>The generator turned around the point by the angle in degrees, clockwise on the screen.</summary>
    public static GroupShape Turned(GroupShape generator, double pivotX, double pivotY, double degrees)
    {
        var settings = Settings(generator);
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        (double X, double Y) Turn(double x, double y) =>
            (pivotX + (x - pivotX) * cos - (y - pivotY) * sin, pivotY + (x - pivotX) * sin + (y - pivotY) * cos);

        var (originX, originY) = Turn(settings.OriginX, settings.OriginY);
        return generator with
        {
            Children = Map(generator.Children, shape =>
            {
                var (x, y) = Turn(shape.CenterX, shape.CenterY);
                return shape with { X = x - shape.Width / 2, Y = y - shape.Height / 2, Rotation = shape.Rotation + degrees };
            }, mirror => MirrorTransforms.Turned(mirror, pivotX, pivotY, degrees)),
            Generator = settings with { OriginX = originX, OriginY = originY, Angle = (settings.Angle + degrees) % 360 },
        };
    }

    /// <summary>The generator made larger or smaller around the center of its box. All lengths of the layout scale with it.</summary>
    public static GroupShape Scaled(GroupShape generator, double factor)
    {
        var settings = Settings(generator);
        var pivotX = generator.CenterX;
        var pivotY = generator.CenterY;
        double Length(double value) => Math.Min(value * factor, GeneratorSettings.MaxLength);

        return generator with
        {
            Children = Map(generator.Children, shape => Sized(shape, pivotX, pivotY, factor), mirror => MirrorTransforms.Scaled(mirror, pivotX, pivotY, factor)),
            Generator = settings with
            {
                OriginX = pivotX + (settings.OriginX - pivotX) * factor,
                OriginY = pivotY + (settings.OriginY - pivotY) * factor,
                SpacingX = Length(settings.SpacingX),
                SpacingY = Length(settings.SpacingY),
                StartRadius = Length(settings.StartRadius),
                EndRadius = Length(settings.EndRadius),
                AreaWidth = Length(settings.AreaWidth),
                AreaHeight = Length(settings.AreaHeight),
                PositionJitter = Length(settings.PositionJitter),
            },
        };
    }

    /// <summary>The generator mirrored left to right on the vertical line at <paramref name="axisX"/>.</summary>
    public static GroupShape Mirrored(GroupShape generator, double axisX)
    {
        var settings = Settings(generator);
        return generator with
        {
            Children = Map(generator.Children, shape => ShapeMirroring.MirrorX(shape) with
            {
                X = 2 * axisX - shape.CenterX - shape.Width / 2,
                Rotation = -shape.Rotation,
            }, mirror => MirrorTransforms.Flipped(mirror, axisX)),
            Generator = settings with { OriginX = 2 * axisX - settings.OriginX, Angle = -settings.Angle % 360, Mirrored = !settings.Mirrored },
        };
    }

    internal static Shape Sized(Shape shape, double pivotX, double pivotY, double factor)
    {
        var width = shape.Width * factor;
        var height = shape.Height * factor;
        var sized = shape switch
        {
            RectangleShape rectangle => rectangle with
            {
                Radii = new CornerRadii(
                    rectangle.Radii.TopLeft * factor,
                    rectangle.Radii.TopRight * factor,
                    rectangle.Radii.BottomRight * factor,
                    rectangle.Radii.BottomLeft * factor),
            },
            TextShape text => text with
            {
                FontSize = Math.Clamp(text.FontSize * factor, TextShape.MinFontSize, TextShape.MaxFontSize),
                LetterSpacing = Math.Clamp(text.LetterSpacing * factor, TextShape.MinLetterSpacing, TextShape.MaxLetterSpacing),
            },
            _ => shape,
        };
        return sized with
        {
            X = pivotX + (shape.CenterX - pivotX) * factor - width / 2,
            Y = pivotY + (shape.CenterY - pivotY) * factor - height / 2,
            Width = width,
            Height = height,
        };
    }

    private static GeneratorSettings Settings(GroupShape generator)
    {
        ArgumentNullException.ThrowIfNull(generator);
        return generator.Generator ?? throw new ArgumentException("The group is not a generator.", nameof(generator));
    }

    // Changes every shape that is not a group, also the ones in groups and live shapes. A mirror takes its own transform, so its axes follow.
    private static ImmutableArray<Shape> Map(ImmutableArray<Shape> shapes, Func<Shape, Shape> change, Func<GroupShape, GroupShape> mirrored) =>
    [
        .. shapes.Select(shape => shape switch
        {
            GroupShape { Mirror: not null } mirror => mirrored(mirror),
            GroupShape group => group with { Children = Map(group.Children, change, mirrored) },
            _ => change(shape),
        }),
    ];
}
