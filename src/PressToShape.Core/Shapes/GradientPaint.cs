using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Geometry;

namespace PressToShape.Core.Shapes;

/// <summary>A color of a gradient at a position.</summary>
/// <param name="Position">From 0 (the start) to 1 (the end).</param>
/// <param name="Color">The color, whose alpha is the transparency of the stop.</param>
public readonly record struct GradientStop(double Position, Color Color);

/// <summary>A point or a vector in fractions of the box of a shape: (0, 0) is the top left corner and (1, 1) the bottom right one.</summary>
/// <param name="X">Fraction of the width.</param>
/// <param name="Y">Fraction of the height.</param>
public readonly record struct BoxPoint(double X, double Y);

/// <summary>
/// A gradient. Its geometry is relative to the box of the shape before the rotation, so it follows the shape. Beyond its ends the colors
/// of the first and the last stop continue.
/// </summary>
public abstract record GradientPaint : Paint
{
    /// <summary>The smallest number of stops.</summary>
    public const int MinStops = 2;

    /// <summary>The largest number of stops.</summary>
    public const int MaxStops = 256;

    // Far beyond any box, and small enough that the math on it stays finite.
    private const double MaxFraction = 1_000_000;

    private readonly ImmutableArray<GradientStop> _stops;

    /// <summary>The stops, <see cref="MinStops"/> to <see cref="MaxStops"/> of them, ordered by position. Equal positions keep their order.</summary>
    public required ImmutableArray<GradientStop> Stops
    {
        get => _stops;
        init
        {
            if (value.IsDefault || value.Length is < MinStops or > MaxStops)
            {
                throw new ArgumentException($"A gradient has {MinStops} to {MaxStops} stops.", nameof(Stops));
            }

            if (value.Any(stop => !(stop.Position >= 0 && stop.Position <= 1)))
            {
                throw new ArgumentOutOfRangeException(nameof(Stops), "A stop position is from 0 to 1.");
            }

            _stops = [.. value.OrderBy(stop => stop.Position)];
        }
    }

    /// <inheritdoc />
    public override Color FlatColor => _stops[0].Color;

    /// <inheritdoc />
    public virtual bool Equals(GradientPaint? other) =>
        ReferenceEquals(this, other) || (other is not null && EqualityContract == other.EqualityContract && _stops.SequenceEqual(other._stops));

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(EqualityContract, _stops.Length, _stops[0], _stops[^1]);

    private protected static BoxPoint Checked(BoxPoint point, string name) =>
        Math.Abs(point.X) <= MaxFraction && Math.Abs(point.Y) <= MaxFraction
            ? point
            : throw new ArgumentOutOfRangeException(name, point, "The point is not finite or too far away.");
}

/// <summary>A gradient along a line. The bands are square to the line.</summary>
public sealed record LinearGradientPaint : GradientPaint
{
    private readonly BoxPoint _start;
    private readonly BoxPoint _end;

    /// <summary>Where the first stop position is.</summary>
    public required BoxPoint Start
    {
        get => _start;
        init => _start = Checked(value, nameof(Start));
    }

    /// <summary>Where the last stop position is.</summary>
    public required BoxPoint End
    {
        get => _end;
        init => _end = Checked(value, nameof(End));
    }
}

/// <summary>
/// A gradient from a focal point to an ellipse. The ellipse is the unit circle mapped by the center and the two axes.
/// </summary>
public sealed record RadialGradientPaint : GradientPaint
{
    /// <summary>The farthest the focal point is from the center, in radii, so that all renderers draw it the same way.</summary>
    public const double MaxFocal = 0.99;

    private readonly BoxPoint _center;
    private readonly BoxPoint _axisX;
    private readonly BoxPoint _axisY;
    private readonly BoxPoint _focal;

    /// <summary>The center of the ellipse.</summary>
    public required BoxPoint Center
    {
        get => _center;
        init => _center = Checked(value, nameof(Center));
    }

    /// <summary>From the center to the point of the ellipse where the unit circle has (1, 0).</summary>
    public required BoxPoint AxisX
    {
        get => _axisX;
        init => _axisX = Checked(value, nameof(AxisX));
    }

    /// <summary>From the center to the point of the ellipse where the unit circle has (0, 1).</summary>
    public required BoxPoint AxisY
    {
        get => _axisY;
        init => _axisY = Checked(value, nameof(AxisY));
    }

    /// <summary>
    /// The focal point in the unit circle, not in the box: (0, 0) is the center. At most <see cref="MaxFocal"/> away from it, see
    /// <see cref="ClampFocal"/>.
    /// </summary>
    public BoxPoint Focal
    {
        get => _focal;
        init => _focal = PointMath.Length(value.X, value.Y) <= MaxFocal + 1e-9
            ? value
            : throw new ArgumentOutOfRangeException(nameof(Focal), value, "The focal point is outside the ellipse.");
    }

    /// <summary>The nearest point that can be a focal point.</summary>
    public static BoxPoint ClampFocal(BoxPoint point)
    {
        var length = PointMath.Length(point.X, point.Y);
        return length <= MaxFocal ? point : new BoxPoint(point.X / length * MaxFocal, point.Y / length * MaxFocal);
    }
}
