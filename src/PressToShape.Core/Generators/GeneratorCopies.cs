using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using PressToShape.Core.Geometry;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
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
        var layout = GeneratorLayout.Place(settings, parts.Select(p => p.Shapes.Sum(Weight)).ToList());
        var copies = layout.Placements
            .Select(placement => Copy(sources[placement.SourceIndex], parts[placement.SourceIndex], placement, settings.ColorTarget))
            .ToImmutableArray();
        var (first, last) = Ends(layout, sources, parts);
        var result = new Result(copies, layout.IsLimited) { First = first, Last = last };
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

    internal static void ComputeLive(Shape shape, CancellationToken cancellationToken)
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
            var (sin, cos) = PointMath.SinCos(source.Rotation + placement.Rotation);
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

    // The copies that show the first and the last value: the copies with the lowest and the highest progress. Several copies can share it
    // with Progress by distance, then the first of the lowest and the last of the highest, so the two differ.
    private static (EndCopy? First, EndCopy? Last) Ends(PlacementResult layout, List<Shape> sources, List<Source> parts)
    {
        var count = layout.Placements.Length;
        if (count == 0)
        {
            return (null, null);
        }

        int low = 0, high = 0;
        for (var i = 1; i < count; i++)
        {
            low = layout.Progress[i] < layout.Progress[low] ? i : low;
            high = layout.Progress[i] >= layout.Progress[high] ? i : high;
        }

        EndCopy End(int index)
        {
            var placement = layout.Placements[index];
            var source = sources[placement.SourceIndex];
            return new EndCopy(
                index, layout.Progress[index], parts[placement.SourceIndex].Stretches, placement.CenterX, placement.CenterY,
                source.Width, source.Height, source.Rotation, placement.Scale, placement.StretchX, placement.StretchY, placement.Rotation, placement.Opacity);
        }

        return (End(low), count > 1 ? End(high) : null);
    }

    // The number of shapes a copy of the source draws.
    private static int CountShapes(Shape source) => source switch
    {
        GroupShape { Mirror: not null } mirror => MirrorGeometry.Of(mirror).Shapes.Sum(Weight),
        GroupShape { Mask: not null } masked => Weight(masked),
        GroupShape { IsPlain: true } group => group.Children.Where(c => c.IsVisible).Sum(CountShapes),
        _ => 1,
    };

    // A mask group is drawn as all the shapes in it.
    private static int Weight(Shape shape) => shape is GroupShape group ? group.Children.Sum(Weight) : 1;

    private static bool CanStretchPart(Shape shape) => shape switch
    {
        TextShape => false,
        GroupShape group => group.Children.All(CanStretchPart),
        _ => shape.Rotation == 0,
    };

    // Text is never stretched, and a group with a turned shape is not: stretching it would skew the shape.
    private static bool CanStretch(Shape source) => source switch
    {
        TextShape => false,
        GroupShape { Mirror: not null } mirror => MirrorGeometry.Of(mirror).Shapes.All(CanStretchPart),
        GroupShape { Mask: not null } masked => CanStretchPart(masked),
        GroupShape { IsPlain: true } group => group.Leaves().All(leaf => leaf is GroupShape ? CanStretchPart(leaf) : leaf.Rotation == 0),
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
            case GroupShape { Mask: not null }:
                target.Add(shape);
                return true;
            case GroupShape { Mirror: not null } mirror:
                var mirrored = MirrorGeometry.Of(mirror);
                target.AddRange(mirrored.Shapes);
                return mirrored.IsReady;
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
        var mirrorsGroup = placement.Flipped && source is GroupShape { IsLive: false };
        var turn = PointMath.SinCos(placement.Rotation);
        var result = ImmutableArray.CreateBuilder<Shape>(parts.Shapes.Count);

        // One shape of the copy. A mask group places each shape in it; its mask keeps its own paint, so it shows the same as in the source.
        // A clip group is colored the other way round: the base takes the color, the content that shades it keeps its paint.
        Shape Placed(Shape part, double opacity, double strokeFactor, ColorTargetType? colors)
        {
            if (part is GroupShape group)
            {
                var masks = group.Mask is not null;
                var isClipGroup = group.Mask?.Type == MaskType.Base;
                var maskChild = masks ? group.MaskChild : null;
                var children = group.Children.Select(child =>
                    !masks ? Placed(child, opacity, strokeFactor, colors)
                    : isClipGroup ? Placed(child, 1, strokeFactor, ReferenceEquals(child, maskChild) ? colors : null)
                    : ReferenceEquals(child, maskChild) ? Placed(child, 1, 1, null)
                    : Placed(child, 1, strokeFactor, colors));
                return group with
                {
                    Children = [.. children],
                    Appearance = group.Appearance with { Opacity = group.Appearance.Opacity * opacity },
                };
            }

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
            var (turnedX, turnedY) = PointMath.Rotate(offsetX, offsetY, turn);
            return shape with
            {
                X = placement.CenterX + turnedX - width / 2,
                Y = placement.CenterY + turnedY - height / 2,
                Width = width,
                Height = height,
                Rotation = (mirrorsGroup ? -part.Rotation : part.Rotation) + placement.Rotation,
                Appearance = Painted(part.Appearance, placement.Color, opacity, strokeFactor, colors),
            };
        }

        foreach (var part in parts.Shapes)
        {
            result.Add(Placed(part, placement.Opacity, placement.StrokeFactor, target));
        }

        return result.ToImmutable();
    }

    private static Appearance Painted(Appearance source, Color? copyColor, double opacity, double strokeFactor, ColorTargetType? target)
    {
        var appearance = source with
        {
            Opacity = source.Opacity * opacity,
            StrokeWidth = source.StrokeWidth * strokeFactor,
        };
        if (target is null || copyColor is not { } color)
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
    public sealed record Result(ImmutableArray<ImmutableArray<Shape>> Copies, bool IsLimited)
    {
        /// <summary>The copy with the first value, or <c>null</c> without a copy.</summary>
        public EndCopy? First { get; init; }

        /// <summary>The copy with the last value, or <c>null</c> with fewer than two copies.</summary>
        public EndCopy? Last { get; init; }
    }

    /// <summary>The first or the last copy, as it is drawn.</summary>
    /// <param name="Index">Its place in <see cref="Result.Copies"/>.</param>
    /// <param name="Progress">Where it stands between the first (0) and the last value (1).</param>
    /// <param name="CanStretch">Whether width and height variation apply to it.</param>
    /// <param name="CenterX">Document x of its center.</param>
    /// <param name="CenterY">Document y of its center.</param>
    /// <param name="SourceWidth">Width of its source.</param>
    /// <param name="SourceHeight">Height of its source.</param>
    /// <param name="SourceRotation">Rotation of its source in degrees.</param>
    /// <param name="Scale">Factor of the size of the source.</param>
    /// <param name="StretchX">Further factor of the width.</param>
    /// <param name="StretchY">Further factor of the height.</param>
    /// <param name="Rotation">Degrees added to the rotation of the source.</param>
    /// <param name="Opacity">Factor of the opacity of the source, 0 to 1.</param>
    public readonly record struct EndCopy(
        int Index,
        double Progress,
        bool CanStretch,
        double CenterX,
        double CenterY,
        double SourceWidth,
        double SourceHeight,
        double SourceRotation,
        double Scale,
        double StretchX,
        double StretchY,
        double Rotation,
        double Opacity);
}
