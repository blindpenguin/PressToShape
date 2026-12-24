using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using PressToShape.Core.Generators;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Mirroring;

/// <summary>
/// What a mirror (see <see cref="GroupShape.Mirror"/>) draws: its visible sources with their reflections, joined or copied. Never stored in
/// the document. A mirror is immutable, so its result is remembered for as long as the instance lives, as for
/// <see cref="LiveShapeGeometry"/>: static Core code (hit test, box, export) must reach it.
/// </summary>
public static class MirrorGeometry
{
    private static readonly ConditionalWeakTable<GroupShape, Result> Results = new();

    /// <summary>
    /// The result of the mirror. A live source that is too large to compute on the spot is missing, and then nothing is remembered.
    /// </summary>
    /// <exception cref="ArgumentException">The group is not a mirror.</exception>
    public static Result Of(GroupShape mirror)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        var settings = mirror.Mirror ?? throw new ArgumentException("The group is not a mirror.", nameof(mirror));
        if (Results.TryGetValue(mirror, out var cached))
        {
            return cached;
        }

        var result = Compute(mirror.Children, settings);
        return result.IsReady ? Results.GetValue(mirror, _ => result) : result;
    }

    /// <summary>Like <see cref="Of"/>, but large live sources are computed first. For Expand and the export.</summary>
    public static Result Complete(GroupShape mirror, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mirror);
        foreach (var source in mirror.Children)
        {
            GeneratorCopies.ComputeLive(source, cancellationToken);
        }

        return Of(mirror);
    }

    /// <summary>The topmost shape of the result at the point, or <c>null</c>.</summary>
    public static Shape? ShapeAt(GroupShape mirror, double x, double y)
    {
        var shapes = Of(mirror).Shapes;
        for (var i = shapes.Length - 1; i >= 0; i--)
        {
            if (shapes[i].Contains(x, y))
            {
                return shapes[i];
            }
        }

        return null;
    }

    /// <summary>The box around the result, or <c>null</c> if it is empty.</summary>
    public static Bounds? BoundsOf(ImmutableArray<Shape> sources, MirrorSettings settings)
    {
        var shapes = Compute(sources, settings).Shapes;
        if (shapes.IsEmpty)
        {
            return null;
        }

        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var left = boxes.Min(box => box.X);
        var top = boxes.Min(box => box.Y);
        return new Bounds(left, top, boxes.Max(box => box.X + box.Width) - left, boxes.Max(box => box.Y + box.Height) - top);
    }

    /// <summary>Whether a source has parts on both sides of the axis, so joining would cut it.</summary>
    public static bool IsCrossed(ImmutableArray<Shape> sources, MirrorAxis axis) =>
        Paths(sources).Any(path => AxisJoin.Measure(path, axis).Positive > 0);

    /// <summary>
    /// The side of the axis with more of the sources that cross it (area, or length for open paths). If none crosses it, the side with
    /// more of the sources. Positive if neither side has more.
    /// </summary>
    public static MirrorSide LargerSide(ImmutableArray<Shape> sources, MirrorAxis axis)
    {
        var paths = Paths(sources);
        double positive = 0, negative = 0;
        foreach (var path in paths)
        {
            var size = AxisJoin.Measure(path, axis);
            positive += size.Positive;
            negative += size.Negative;
        }

        if (positive == 0 && negative == 0)
        {
            foreach (var path in paths)
            {
                var box = path.RotatedBounds;
                var distance = axis.Distance(path.CenterX, path.CenterY);
                var size = Math.Max(box.Width, 1) * Math.Max(box.Height, 1);
                positive += distance > 0 ? size : 0;
                negative += distance < 0 ? size : 0;
            }
        }

        // A difference from rounding does not choose a side.
        return negative > positive * (1 + 1e-9) ? MirrorSide.Negative : MirrorSide.Positive;
    }

    private static List<PathShape> Paths(ImmutableArray<Shape> sources)
    {
        var leaves = new List<Shape>();
        Collect(sources, leaves);
        return leaves.Select(AsPath).OfType<PathShape>().ToList();
    }

    private static Result Compute(ImmutableArray<Shape> sources, MirrorSettings settings)
    {
        var leaves = new List<Shape>();
        var isReady = Collect(sources, leaves);
        var result = ImmutableArray.CreateBuilder<Shape>();
        foreach (var leaf in leaves)
        {
            List<Shape> shapes = [leaf];
            for (var index = 0; index < (settings.SecondAxis ? 2 : 1); index++)
            {
                var axis = MirrorAxis.Of(settings, index);
                var keep = index == 0 ? settings.Keep1 : settings.Keep2;
                shapes = shapes.SelectMany(shape => Mirrored(shape, axis, keep, settings.JoinHalves)).ToList();
            }

            result.AddRange(shapes);
        }

        return new Result(result.ToImmutable(), isReady);
    }

    // The shape joined with its reflection, or the shape and its reflection.
    private static Shape[] Mirrored(Shape shape, MirrorAxis axis, MirrorSide keep, bool join)
    {
        try
        {
            if (join && shape is not GroupShape && AsPath(shape) is { } path && AxisJoin.Join(path, axis, keep) is { } joined)
            {
                return [joined];
            }
        }
        catch (ArgumentException)
        {
            // Too many sub-paths or a number that left the finite range: the shape is copied instead.
        }

        try
        {
            return [shape, ShapeReflection.Reflect(shape, axis)];
        }
        catch (ArgumentException)
        {
            return [shape];
        }
    }

    // A text is never cut or joined.
    private static PathShape? AsPath(Shape shape) => shape as PathShape ?? ShapeConversion.ToPath(shape);

    // The visible shapes the sources consist of. A live shape stands for its result. False if a live result is not there yet.
    private static bool Collect(ImmutableArray<Shape> shapes, List<Shape> target)
    {
        var isReady = true;
        foreach (var shape in shapes.Where(s => s.IsVisible))
        {
            switch (shape)
            {
                case GroupShape { IsLive: true } live:
                    var result = LiveShapeGeometry.Compute(live);
                    if (result?.Path is { } path)
                    {
                        target.Add(path);
                    }

                    isReady &= result is not null;
                    break;
                case GroupShape { Mask: not null }:
                    // A mask group is reflected as a whole.
                    target.Add(shape);
                    break;
                case GroupShape group:
                    isReady &= Collect(group.Children, target);
                    break;
                default:
                    target.Add(shape);
                    break;
            }
        }

        return isReady;
    }

    /// <summary>The result of a mirror.</summary>
    /// <param name="Shapes">The shapes in drawing order. They keep the ids of the sources and do not include the opacity of the mirror.</param>
    /// <param name="IsReady">Whether every live source had its result.</param>
    public sealed record Result(ImmutableArray<Shape> Shapes, bool IsReady);
}
