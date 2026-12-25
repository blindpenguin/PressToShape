using System;
using System.Collections.Generic;

namespace PressToShape.Core.Shapes;

/// <summary>
/// How a stroke is broken into dashes. All lengths are multiples of the stroke width, so a pattern grows with the line. Immutable and
/// compared by value; the default is a solid line.
/// </summary>
public readonly record struct StrokeDash
{
    /// <summary>The shortest dash or gap of a custom pattern.</summary>
    public const double MinLength = 0.1;

    /// <summary>The longest dash or gap of a custom pattern.</summary>
    public const double MaxLength = 100;

    private StrokeDash(StrokeDashType type, double dash = 0, double gap = 0)
    {
        Type = type;
        Dash = dash;
        Gap = gap;
    }

    public static StrokeDash Solid => default;

    public static StrokeDash Dashed => new(StrokeDashType.Dashed);

    public static StrokeDash Dotted => new(StrokeDashType.Dotted);

    public static StrokeDash DashDot => new(StrokeDashType.DashDot);

    public StrokeDashType Type { get; }

    /// <summary>The dash of a custom pattern, 0 for the other types.</summary>
    public double Dash { get; }

    /// <summary>The gap of a custom pattern, 0 for the other types.</summary>
    public double Gap { get; }

    /// <summary>A pattern of one dash and one gap.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A length is outside <see cref="MinLength"/> to <see cref="MaxLength"/>.</exception>
    public static StrokeDash Custom(double dash, double gap) => new(
        StrokeDashType.Custom,
        Guard.FiniteInRange(dash, MinLength, MaxLength, nameof(dash)),
        Guard.FiniteInRange(gap, MinLength, MaxLength, nameof(gap)));

    /// <summary>This style as a custom one with about the same look: where a user starts to change the lengths.</summary>
    public StrokeDash ToCustom() => Type switch
    {
        StrokeDashType.Custom => this,
        StrokeDashType.Dotted => Custom(1, 2),
        _ => Custom(4, 2),
    };

    /// <summary>The cap to draw with when the stroke's own cap is <paramref name="cap"/>: dots are always round.</summary>
    public StrokeCapType CapFor(StrokeCapType cap) => Type == StrokeDashType.Dotted ? StrokeCapType.Round : cap;

    /// <summary>
    /// The lengths of the dashes and gaps in turn, in stroke widths; empty for a solid line. A dot of length 0 is as large as its cap, so
    /// with a flat cap a dot needs a length of its own.
    /// </summary>
    public IReadOnlyList<double> Pattern(StrokeCapType cap) => Type switch
    {
        StrokeDashType.Dashed => [4, 2],
        StrokeDashType.Dotted => [0, 3],
        StrokeDashType.DashDot => [4, 2, cap == StrokeCapType.Flat ? 1 : 0, 2],
        StrokeDashType.Custom => [Dash, Gap],
        _ => [],
    };
}
