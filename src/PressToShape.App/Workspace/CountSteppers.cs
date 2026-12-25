using System;
using System.Collections.Generic;
using PressToShape.Core.Generators;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Which number of a generator a stepper changes.</summary>
internal enum CountType
{
    Columns,
    Rows,
    CircleCount,
    ScatterCount,
}

/// <summary>A stepper: its number, where its center is in screen pixels, and which of its arrows can act.</summary>
internal readonly record struct CountStepper(CountType Type, int Value, double X, double Y, bool CanDecrease, bool CanIncrease);

/// <summary>The count steppers of a generator. Pure functions.</summary>
internal static class CountSteppers
{
    /// <summary>The distance from the box to the center of a stepper, in screen pixels.</summary>
    public const double Margin = 28;

    // A small box counts as at least this big, so the two steppers of a grid do not lie on each other.
    public const double SmallestHalfBox = 64;

    private const int ShiftStep = 10;
    private const int FasterAfter = 15;
    private const int FasterFactor = 5;

    /// <summary>
    /// The steppers of the generator: one below its box, and for a grid a second one at the right. They follow the box on the screen and stay
    /// upright however the generator is turned.
    /// </summary>
    public static IReadOnlyList<CountStepper> Of(GroupShape generator, double zoomPercent, double originX, double originY)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var settings = generator.Generator ?? throw new ArgumentException("The group is not a generator.", nameof(generator));

        var scale = zoomPercent / 100;
        var (sin, cos) = PointMath.SinCos(generator.Rotation);
        var halfWidth = Math.Max((Math.Abs(generator.Width * cos) + Math.Abs(generator.Height * sin)) / 2 * scale, SmallestHalfBox);
        var halfHeight = Math.Max((Math.Abs(generator.Width * sin) + Math.Abs(generator.Height * cos)) / 2 * scale, SmallestHalfBox);
        var x = CanvasMapping.ToScreen(generator.CenterX, originX, zoomPercent);
        var y = CanvasMapping.ToScreen(generator.CenterY, originY, zoomPercent);

        var limited = GeneratorCopies.Of(generator).IsLimited;
        CountStepper Make(CountType type, double atX, double atY)
        {
            var value = ValueOf(settings, type);
            var fits = type switch
            {
                CountType.Columns => (long)(value + 1) * settings.Rows <= GeneratorSettings.MaxCopies,
                CountType.Rows => (long)(value + 1) * settings.Columns <= GeneratorSettings.MaxCopies,
                _ => value < GeneratorSettings.MaxCopies,
            };
            return new CountStepper(type, value, atX, atY, value > 1, fits && !limited);
        }

        var below = y + halfHeight + Margin;
        return settings.Layout switch
        {
            GeneratorLayoutType.Grid => [Make(CountType.Columns, x, below), Make(CountType.Rows, x + halfWidth + Margin, y)],
            GeneratorLayoutType.Circle => [Make(CountType.CircleCount, x, below)],
            _ => [Make(CountType.ScatterCount, x, below)],
        };
    }

    /// <summary>How much one press or repeat changes the number.</summary>
    /// <param name="shift">Whether Shift is held.</param>
    /// <param name="repeats">How often the held arrow has counted already.</param>
    public static int StepSize(bool shift, int repeats) => (shift ? ShiftStep : 1) * (repeats >= FasterAfter ? FasterFactor : 1);

    public static int ValueOf(GeneratorSettings settings, CountType type)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return type switch
        {
            CountType.Columns => settings.Columns,
            CountType.Rows => settings.Rows,
            CountType.CircleCount => settings.CircleCount,
            _ => settings.ScatterCount,
        };
    }

    /// <summary>The settings with another number, kept in its limits. A grid keeps its first copy in place.</summary>
    public static GeneratorSettings With(GeneratorSettings settings, CountType type, int value)
    {
        ArgumentNullException.ThrowIfNull(settings);

        value = Math.Clamp(value, 1, GeneratorSettings.MaxCopies);
        return type switch
        {
            CountType.Columns => GeneratorHandles.Anchored(settings, settings with { Columns = value }),
            CountType.Rows => GeneratorHandles.Anchored(settings, settings with { Rows = value }),
            CountType.CircleCount => settings with { CircleCount = value },
            _ => settings with { ScatterCount = value },
        };
    }
}
