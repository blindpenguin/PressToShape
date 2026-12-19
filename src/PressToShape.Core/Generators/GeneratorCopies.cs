using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Generators;

/// <summary>
/// The copies of a generator as plain shapes. A generator is immutable, so its copies never change and are remembered for as long as the
/// instance lives. The memo is static state for the same reason as in <see cref="LiveShapeGeometry"/>: hit test and export are static code.
/// </summary>
public static class GeneratorCopies
{
    private static readonly ConditionalWeakTable<GroupShape, Result> Results = new();

    /// <summary>
    /// The shapes of every copy of the generator, in drawing order. They keep the ids of the source shapes and do not include the opacity
    /// of the generator. A live source that is too large and has no result yet gives copies without shapes, and nothing is remembered then.
    /// </summary>
    /// <param name="generator">A generator.</param>
    public static Result Of(GroupShape generator)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var settings = generator.Generator ?? throw new ArgumentException("The group is not a generator.", nameof(generator));
        if (Results.TryGetValue(generator, out var cached))
        {
            return cached;
        }

        var sources = generator.Children.Where(child => child.IsVisible).ToList();
        var parts = sources.Select(Parts).ToList();
        var layout = GeneratorLayout.Place(settings, parts.Select(p => p.Shapes.Count).ToList());
        var copies = layout.Placements
            .Select(placement => Copy(sources[placement.SourceIndex], parts[placement.SourceIndex], placement, settings.ColorTarget))
            .ToImmutableArray();
        var result = new Result(copies, layout.IsLimited);
        return parts.All(p => p.IsReady) ? Results.GetValue(generator, _ => result) : result;
    }

    /// <summary>
    /// Like <see cref="Of"/>, but live sources that are too large to compute on the spot are computed first, which can take a while. For
    /// Expand and the export, which must not leave anything out.
    /// </summary>
    public static Result Complete(GroupShape generator, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(generator);
        foreach (var source in generator.Children)
        {
            ComputeLive(source, cancellationToken);
        }

        return Of(generator);
    }

    private static void ComputeLive(Shape shape, CancellationToken cancellationToken)
    {
        if (shape is GroupShape { IsLive: true } live)
        {
            LiveShapeGeometry.ComputeNow(live, cancellationToken);
        }
        else if (shape is GroupShape group)
        {
            foreach (var child in group.Children)
            {
                ComputeLive(child, cancellationToken);
            }
        }
    }

    /// <summary>Whether the point lies on a copy.</summary>
    public static bool Contains(GroupShape generator, double x, double y) => ShapeAt(generator, x, y) is not null;

    /// <summary>The topmost shape of a copy at the point, or <c>null</c>.</summary>
    public static Shape? ShapeAt(GroupShape generator, double x, double y)
    {
        var copies = Of(generator).Copies;
        for (var i = copies.Length - 1; i >= 0; i--)
        {
            for (var j = copies[i].Length - 1; j >= 0; j--)
            {
                if (copies[i][j].Contains(x, y))
                {
                    return copies[i][j];
                }
            }
        }

        return null;
    }

    /// <summary>The box around all copies, from the boxes of the sources, or <c>null</c> without a copy.</summary>
    public static Bounds? BoundsOf(ImmutableArray<Shape> children, GeneratorSettings settings)
    {
        var sources = children.Where(child => child.IsVisible).ToList();
        var layout = GeneratorLayout.Place(settings, sources.Select(CountShapes).ToList());
        if (layout.Placements.IsEmpty)
        {
            return null;
        }

        var stretches = sources.Select(CanStretch).ToList();
        double left = double.PositiveInfinity, top = double.PositiveInfinity, right = double.NegativeInfinity, bottom = double.NegativeInfinity;
        foreach (var placement in layout.Placements)
        {
            var source = sources[placement.SourceIndex];
            var (sx, sy) = Factors(placement, stretches[placement.SourceIndex]);
            var (sin, cos) = Math.SinCos((source.Rotation + placement.Rotation) * Math.PI / 180);
            var width = source.Width * sx;
            var height = source.Height * sy;
            var extentX = (Math.Abs(width * cos) + Math.Abs(height * sin)) / 2;
            var extentY = (Math.Abs(width * sin) + Math.Abs(height * cos)) / 2;
            left = Math.Min(left, placement.CenterX - extentX);
            top = Math.Min(top, placement.CenterY - extentY);
            right = Math.Max(right, placement.CenterX + extentX);
            bottom = Math.Max(bottom, placement.CenterY + extentY);
        }

        return new Bounds(left, top, right - left, bottom - top);
    }

    // The number of shapes a copy of the source draws.
    private static int CountShapes(Shape source) =>
        source is GroupShape { IsPlain: true } group ? group.Children.Where(c => c.IsVisible).Sum(CountShapes) : 1;

    // Text is never stretched, and a group with a turned shape is not: stretching it would skew the shape.
    private static bool CanStretch(Shape source) => source switch
    {
        TextShape => false,
        GroupShape { IsPlain: true } group => group.Leaves().All(leaf => leaf.Rotation == 0),
        _ => true,
    };

    private static (double X, double Y) Factors(Placement placement, bool stretches) => stretches
        ? (placement.Scale * placement.StretchX, placement.Scale * placement.StretchY)
        : (placement.Scale, placement.Scale);

    private static Source Parts(Shape source)
    {
        var shapes = new List<Shape>();
        var isReady = Collect(source, shapes);
        return new Source(shapes, CanStretch(source), isReady);
    }

    // The visible shapes a source consists of. A live shape stands for its result.
    private static bool Collect(Shape shape, List<Shape> target)
    {
        switch (shape)
        {
            case GroupShape { IsLive: true } live:
                var result = LiveShapeGeometry.Compute(live);
                if (result?.Path is { } path)
                {
                    target.Add(path);
                }

                return result is not null;
            case GroupShape group:
                var isReady = true;
                foreach (var child in group.Children.Where(c => c.IsVisible))
                {
                    isReady &= Collect(child, target);
                }

                return isReady;
            default:
                target.Add(shape);
                return true;
        }
    }

    private static ImmutableArray<Shape> Copy(Shape source, Source parts, Placement placement, ColorTargetType target)
    {
        var (sx, sy) = Factors(placement, parts.Stretches);

        // A single shape is mirrored in its own frame. The shapes of a group also change sides inside the group.
        var mirrorsGroup = placement.Flipped && source is GroupShape { IsPlain: true };
        var (sin, cos) = Math.SinCos(placement.Rotation * Math.PI / 180);
        var result = ImmutableArray.CreateBuilder<Shape>(parts.Shapes.Count);
        foreach (var part in parts.Shapes)
        {
            var offsetX = (part.CenterX - source.CenterX) * sx * (mirrorsGroup ? -1 : 1);
            var offsetY = (part.CenterY - source.CenterY) * sy;
            var shape = placement.Flipped && part is not TextShape ? ShapeMirroring.MirrorX(part) : part;
            var width = part.Width * (part is TextShape ? placement.Scale : sx);
            var height = part.Height * (part is TextShape ? placement.Scale : sy);
            shape = shape switch
            {
                RectangleShape rectangle => rectangle with { Radii = Scaled(rectangle.Radii, Math.Min(sx, sy)) },
                TextShape text => text with
                {
                    FontSize = Math.Clamp(text.FontSize * placement.Scale, TextShape.MinFontSize, TextShape.MaxFontSize),
                    LetterSpacing = Math.Clamp(text.LetterSpacing * placement.Scale, TextShape.MinLetterSpacing, TextShape.MaxLetterSpacing),
                },
                _ => shape,
            };
            result.Add(shape with
            {
                X = placement.CenterX + offsetX * cos - offsetY * sin - width / 2,
                Y = placement.CenterY + offsetX * sin + offsetY * cos - height / 2,
                Width = width,
                Height = height,
                Rotation = (mirrorsGroup ? -part.Rotation : part.Rotation) + placement.Rotation,
                Appearance = Painted(part.Appearance, placement, target),
            });
        }

        return result.ToImmutable();
    }

    private static Appearance Painted(Appearance source, Placement placement, ColorTargetType target)
    {
        var appearance = source with
        {
            Opacity = source.Opacity * placement.Opacity,
            StrokeWidth = source.StrokeWidth * placement.StrokeFactor,
        };
        if (placement.Color is not { } color)
        {
            return appearance;
        }

        return appearance with
        {
            Fill = target != ColorTargetType.Stroke && appearance.Fill is not null ? color : appearance.Fill,
            Stroke = target != ColorTargetType.Fill && appearance.Stroke is not null ? color : appearance.Stroke,
        };
    }

    private static CornerRadii Scaled(CornerRadii radii, double factor) =>
        new(radii.TopLeft * factor, radii.TopRight * factor, radii.BottomRight * factor, radii.BottomLeft * factor);

    private sealed record Source(IReadOnlyList<Shape> Shapes, bool Stretches, bool IsReady);

    /// <summary>The copies of a generator.</summary>
    /// <param name="Copies">The shapes of each copy, in drawing order.</param>
    /// <param name="IsLimited">Whether copies were left out because of a limit.</param>
    public sealed record Result(ImmutableArray<ImmutableArray<Shape>> Copies, bool IsLimited);
}
