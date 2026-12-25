using System;

namespace PressToShape.Core.Shapes;

/// <summary>How a shape looks: fill, stroke (flat color or gradient) and opacity. Values are validated on creation and on <c>with</c>.</summary>
public sealed record Appearance
{
    /// <summary>A sharp corner is cut off when it would reach further than this many half stroke widths.</summary>
    public const double MiterLimit = 10;

    private readonly double _strokeWidth = 1;
    private readonly double _opacity = 1;
    private readonly StrokeCapType _strokeCap;
    private readonly StrokeJoinType _strokeJoin;

    /// <summary>The appearance of a new shape: a blue fill, a dark gray stroke of width 1 and full opacity.</summary>
    public static Appearance Default { get; } = new()
    {
        Fill = Color.FromRgb(0x4A, 0x90, 0xD9),
        Stroke = Color.FromRgb(0x1F, 0x29, 0x33),
    };

    /// <summary>What fills the shape, or <c>null</c> for no fill.</summary>
    public Paint? Fill { get; init; }

    /// <summary>What strokes the shape, or <c>null</c> for no stroke.</summary>
    public Paint? Stroke { get; init; }

    /// <summary>Stroke width in document units. Finite and not negative. Zero is allowed.</summary>
    public double StrokeWidth
    {
        get => _strokeWidth;
        init => _strokeWidth = Guard.FiniteNonNegative(value, nameof(StrokeWidth));
    }

    /// <summary>How open ends of the stroke look. Flat by default.</summary>
    public StrokeCapType StrokeCap
    {
        get => _strokeCap;
        init => _strokeCap = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(StrokeCap), value, "The cap is not defined.");
    }

    /// <summary>How corners of the stroke look. Sharp by default.</summary>
    public StrokeJoinType StrokeJoin
    {
        get => _strokeJoin;
        init => _strokeJoin = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(StrokeJoin), value, "The join is not defined.");
    }

    /// <summary>How the stroke is broken into dashes. Solid by default.</summary>
    public StrokeDash Dash { get; init; }

    /// <summary>Opacity from 0 (invisible) to 1 (opaque).</summary>
    public double Opacity
    {
        get => _opacity;
        init => _opacity = Guard.FiniteInRange(value, 0, 1, nameof(Opacity));
    }
}
