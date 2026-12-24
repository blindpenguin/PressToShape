using System.Diagnostics.CodeAnalysis;

namespace PressToShape.Core.Shapes;

/// <summary>
/// What fills or strokes a shape: a flat color (<see cref="SolidPaint"/>) or a gradient (<see cref="GradientPaint"/>). No paint is
/// <c>null</c>. Paints are immutable and compare by content.
/// </summary>
public abstract record Paint
{
    /// <summary>The one color that stands for the paint: the color, or the color of the first stop of a gradient.</summary>
    public abstract Color FlatColor { get; }

    /// <summary>A flat color as a paint.</summary>
    public static implicit operator Paint(Color color) => new SolidPaint(color);

    /// <summary>A flat color as a paint, or no paint.</summary>
    [return: NotNullIfNotNull(nameof(color))]
    public static implicit operator Paint?(Color? color) => color is { } value ? new SolidPaint(value) : null;
}

/// <summary>A flat color.</summary>
/// <param name="Color">The color.</param>
public sealed record SolidPaint(Color Color) : Paint
{
    /// <inheritdoc />
    public override Color FlatColor => Color;
}
