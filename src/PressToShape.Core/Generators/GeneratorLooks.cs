using System;

namespace PressToShape.Core.Generators;

/// <summary>
/// The looks of a generator. A look only sets its own values, so several of them combine. Pure functions on the settings.
/// </summary>
public static class GeneratorLooks
{
    private const double FadedOpacity = 15;
    private const double ShrunkSize = 30;
    private const double TwistAngle = 180;
    private const double JumbleRotation = 30;
    private const double JumbleSize = 20;
    private const double JumbleJitterShare = 0.25;

    /// <summary>The settings with the look on them. Fade out, Shrink and Twist keep the randomness of their property.</summary>
    public static GeneratorSettings Apply(GeneratorSettings settings, GeneratorLookType look)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return look switch
        {
            GeneratorLookType.FadeOut => settings with { Opacity = settings.Opacity with { Start = 100, End = FadedOpacity } },
            GeneratorLookType.Shrink => settings with { Size = settings.Size with { Start = 100, End = ShrunkSize } },
            GeneratorLookType.Twist => settings with { Rotation = settings.Rotation with { Start = 0, End = TwistAngle } },
            GeneratorLookType.Jumble => settings with
            {
                Rotation = settings.Rotation with { Random = JumbleRotation },
                Size = settings.Size with { Random = JumbleSize },
                PositionJitter = settings.Layout == GeneratorLayoutType.Scatter ? settings.PositionJitter : JitterOf(settings),
            },
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, null),
        };
    }

    /// <summary>
    /// Whether the values of the look are unchanged. The position jitter of Jumble only has to be there: it was derived from the spacing
    /// at the time, which may have changed since.
    /// </summary>
    public static bool IsActive(GeneratorSettings settings, GeneratorLookType look)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return look switch
        {
            GeneratorLookType.FadeOut => settings.Opacity is { Start: 100, End: FadedOpacity },
            GeneratorLookType.Shrink => settings.Size is { Start: 100, End: ShrunkSize },
            GeneratorLookType.Twist => settings.Rotation is { Start: 0, End: TwistAngle },
            GeneratorLookType.Jumble => settings.Rotation.Random == JumbleRotation && settings.Size.Random == JumbleSize
                && (settings.Layout == GeneratorLayoutType.Scatter || settings.PositionJitter > 0 || JitterOf(settings) == 0),
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, null),
        };
    }

    /// <summary>The settings with the values of the look back at their defaults.</summary>
    public static GeneratorSettings Remove(GeneratorSettings settings, GeneratorLookType look)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return look switch
        {
            GeneratorLookType.FadeOut => settings with { Opacity = settings.Opacity with { Start = 100, End = 100 } },
            GeneratorLookType.Shrink => settings with { Size = settings.Size with { Start = 100, End = 100 } },
            GeneratorLookType.Twist => settings with { Rotation = settings.Rotation with { Start = 0, End = 0 } },
            GeneratorLookType.Jumble => settings with
            {
                Rotation = settings.Rotation with { Random = 0 },
                Size = settings.Size with { Random = 0 },
                PositionJitter = 0,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, null),
        };
    }

    /// <summary>The settings without any variation, randomness, jitter or flip. Layout and colors stay.</summary>
    public static GeneratorSettings Reset(GeneratorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return settings with
        {
            Size = Variation.Constant(100),
            Width = Variation.Constant(100),
            Height = Variation.Constant(100),
            Rotation = default,
            Opacity = Variation.Constant(100),
            StrokeWidth = Variation.Constant(100),
            PositionJitter = 0,
            FlipShare = 0,
        };
    }

    // A quarter of the distance between two neighboring copies.
    private static double JitterOf(GeneratorSettings settings)
    {
        double distance;
        if (settings.Layout == GeneratorLayoutType.Grid)
        {
            distance = Math.Min(settings.SpacingX, settings.SpacingY);
        }
        else
        {
            var steps = Math.Abs(settings.SweepAngle) >= 360 ? settings.CircleCount : Math.Max(settings.CircleCount - 1, 1);
            var radius = (settings.StartRadius + settings.EndRadius) / 2;
            distance = radius * Math.Abs(settings.SweepAngle) * Math.PI / 180 / steps;
        }

        return Math.Min(distance * JumbleJitterShare, GeneratorSettings.MaxLength);
    }
}
