using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace PressToShape.Core.Generators;

/// <summary>
/// Turns the settings of a generator into its copies. A pure function. Positions are first computed in the frame of the layout (around
/// the origin, not turned, not mirrored) and then mirrored, turned and moved to the origin.
/// </summary>
internal static class GeneratorLayout
{
    // One channel of random numbers per property, so a change of one property leaves the others as they were.
    private const int SizeChannel = 0;
    private const int WidthChannel = 1;
    private const int HeightChannel = 2;
    private const int RotationChannel = 3;
    private const int OpacityChannel = 4;
    private const int StrokeChannel = 5;
    private const int JitterXChannel = 6;
    private const int JitterYChannel = 7;
    private const int FlipChannel = 8;
    private const int ScatterFirstChannel = 9;
    private const int ScatterSecondChannel = 10;
    private const int SourceChannel = 11;
    private const int ColorChannel = 12;

    /// <summary>The copies for the settings.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="sourceShapes">For each visible source the number of shapes a copy of it draws. Empty gives no copies.</param>
    public static PlacementResult Place(GeneratorSettings settings, IReadOnlyList<int> sourceShapes)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(sourceShapes);
        if (sourceShapes.Count == 0)
        {
            return new PlacementResult([], false, []);
        }

        var requested = RequestedCopies(settings);
        var sources = Sources(settings, sourceShapes, (int)Math.Min(requested, GeneratorSettings.MaxCopies));
        var count = sources.Length;

        var positions = new (double X, double Y, double CircleAngle)[count];
        for (var i = 0; i < count; i++)
        {
            positions[i] = Position(settings, i, count);
        }

        var farthest = count == 0 ? 0 : positions.Max(p => Distance(p.X, p.Y));
        var (sin, cos) = Math.SinCos(settings.Angle * Math.PI / 180);
        var mirror = settings.Mirrored ? -1 : 1;
        var result = ImmutableArray.CreateBuilder<Placement>(count);
        var progresses = ImmutableArray.CreateBuilder<double>(count);
        for (var i = 0; i < count; i++)
        {
            var (x, y, circleAngle) = positions[i];
            var progress = settings.ProgressBy == ProgressType.Distance
                ? farthest > 0 ? Distance(x, y) / farthest : 0
                : Part(i, count);
            var size = Value(settings, settings.Size, i, SizeChannel, progress, 0, GeneratorSettings.MaxPercent) / 100;
            var rotation = Value(settings, settings.Rotation, i, RotationChannel, progress, -2 * GeneratorSettings.MaxAngle, 2 * GeneratorSettings.MaxAngle);
            if (settings is { Layout: GeneratorLayoutType.Circle, TurnToCenter: true })
            {
                rotation += circleAngle;
            }

            progresses.Add(progress);
            x *= mirror;
            result.Add(new Placement(
                sources[i],
                settings.OriginX + x * cos - y * sin,
                settings.OriginY + x * sin + y * cos,
                size,
                Value(settings, settings.Width, i, WidthChannel, progress, 0, GeneratorSettings.MaxPercent) / 100,
                Value(settings, settings.Height, i, HeightChannel, progress, 0, GeneratorSettings.MaxPercent) / 100,
                rotation * mirror,
                Value(settings, settings.Opacity, i, OpacityChannel, progress, 0, 100) / 100,
                Value(settings, settings.StrokeWidth, i, StrokeChannel, progress, 0, GeneratorSettings.MaxPercent) / 100,
                GeneratorRandom.Value(settings.Seed, i, FlipChannel) * 100 < settings.FlipShare,
                GeneratorColors.For(settings, i, progress, GeneratorRandom.Value(settings.Seed, i, ColorChannel))));
        }

        return new PlacementResult(result.MoveToImmutable(), count < requested, progresses.MoveToImmutable());
    }

    private static long RequestedCopies(GeneratorSettings settings) => settings.Layout switch
    {
        GeneratorLayoutType.Grid => (long)settings.Columns * settings.Rows,
        GeneratorLayoutType.Circle => settings.CircleCount,
        _ => settings.ScatterCount,
    };

    // The source of each copy, as many copies as stay within the limit of drawn shapes.
    private static ImmutableArray<int> Sources(GeneratorSettings settings, IReadOnlyList<int> sourceShapes, int count)
    {
        var result = ImmutableArray.CreateBuilder<int>(count);
        var shapes = 0L;
        for (var i = 0; i < count; i++)
        {
            var source = settings.SourcePick == SourcePickType.Random
                ? (int)(GeneratorRandom.Value(settings.Seed, i, SourceChannel) * sourceShapes.Count)
                : i % sourceShapes.Count;
            shapes += sourceShapes[source];
            if (shapes > GeneratorSettings.MaxShapes)
            {
                break;
            }

            result.Add(source);
        }

        return result.ToImmutable();
    }

    private static (double X, double Y, double CircleAngle) Position(GeneratorSettings settings, int i, int count)
    {
        var (x, y, angle) = settings.Layout switch
        {
            GeneratorLayoutType.Grid => Grid(settings, i),
            GeneratorLayoutType.Circle => Circle(settings, i, count),
            _ => Scatter(settings, i),
        };
        if (settings.Layout != GeneratorLayoutType.Scatter && settings.PositionJitter > 0)
        {
            x += GeneratorRandom.Signed(settings.Seed, i, JitterXChannel) * settings.PositionJitter;
            y += GeneratorRandom.Signed(settings.Seed, i, JitterYChannel) * settings.PositionJitter;
        }

        return (x, y, angle);
    }

    private static (double X, double Y, double CircleAngle) Grid(GeneratorSettings settings, int i) =>
        ((i % settings.Columns - (settings.Columns - 1) / 2.0) * settings.SpacingX,
         (i / settings.Columns - (settings.Rows - 1) / 2.0) * settings.SpacingY,
         0);

    private static (double X, double Y, double CircleAngle) Circle(GeneratorSettings settings, int i, int count)
    {
        // A full turn leaves the last step free, so the last copy does not lie on the first one.
        var part = Math.Abs(settings.SweepAngle) >= 360 ? (double)i / count : Part(i, count);
        var angle = settings.StartAngle + settings.SweepAngle * part;
        var radius = settings.StartRadius + (settings.EndRadius - settings.StartRadius) * Part(i, count);
        var (sin, cos) = Math.SinCos(angle * Math.PI / 180);
        return (radius * cos, radius * sin, angle);
    }

    private static (double X, double Y, double CircleAngle) Scatter(GeneratorSettings settings, int i)
    {
        var first = GeneratorRandom.Value(settings.Seed, i, ScatterFirstChannel);
        var second = GeneratorRandom.Value(settings.Seed, i, ScatterSecondChannel);
        if (settings.Area == ScatterAreaType.Rectangle)
        {
            return ((first - 0.5) * settings.AreaWidth, (second - 0.5) * settings.AreaHeight, 0);
        }

        // The square root spreads the points evenly over the area and not towards the middle.
        var radius = Math.Sqrt(first);
        var (sin, cos) = Math.SinCos(second * 2 * Math.PI);
        return (radius * cos * settings.AreaWidth / 2, radius * sin * settings.AreaHeight / 2, 0);
    }

    private static double Value(GeneratorSettings settings, Variation variation, int copy, int channel, double progress, double min, double max) =>
        Math.Clamp(
            variation.Start + (variation.End - variation.Start) * progress + GeneratorRandom.Signed(settings.Seed, copy, channel) * variation.Random,
            min,
            max);

    private static double Part(int i, int count) => count > 1 ? (double)i / (count - 1) : 0;

    private static double Distance(double x, double y) => Math.Sqrt(x * x + y * y);
}
