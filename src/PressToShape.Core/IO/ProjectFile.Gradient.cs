using System;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// A fill or stroke: a color string, or a gradient entry instead of it.
public static partial class ProjectFile
{
    private const string LinearGradient = "linear";
    private const string RadialGradient = "radial";

    private static (string? Color, GradientDto? Gradient) ToDto(Paint? paint) => paint switch
    {
        LinearGradientPaint linear => (null, new GradientDto
        {
            Type = LinearGradient,
            Stops = ToDtos(linear),
            Start = ToArray(linear.Start),
            End = ToArray(linear.End),
        }),
        RadialGradientPaint radial => (null, new GradientDto
        {
            Type = RadialGradient,
            Stops = ToDtos(radial),
            Center = ToArray(radial.Center),
            AxisX = ToArray(radial.AxisX),
            AxisY = ToArray(radial.AxisY),
            Focal = ToArray(radial.Focal),
        }),
        _ => (ToText(paint?.FlatColor), null),
    };

    private static System.Collections.Generic.List<GradientStopDto?> ToDtos(GradientPaint paint) =>
        [.. paint.Stops.Select(stop => new GradientStopDto { Position = stop.Position, Color = ToText(stop.Color) })];

    private static double[] ToArray(BoxPoint point) => [point.X, point.Y];

    private static bool TryReadPaint(string? text, GradientDto? gradient, out Paint? paint)
    {
        paint = null;
        if (gradient is null)
        {
            var isColor = TryParseColor(text, out var color);
            paint = color;
            return isColor;
        }

        return text is null && TryReadGradient(gradient, out paint);
    }

    private static bool TryReadGradient(GradientDto dto, out Paint? paint)
    {
        paint = null;
        if (dto.Stops is not { Count: >= GradientPaint.MinStops and <= GradientPaint.MaxStops } entries)
        {
            return false;
        }

        var stops = ImmutableArray.CreateBuilder<GradientStop>(entries.Count);
        foreach (var entry in entries)
        {
            if (entry?.Position is not { } position || !TryParseColor(entry.Color, out var parsed) || parsed is not { } color)
            {
                return false;
            }

            stops.Add(new GradientStop(position, color));
        }

        try
        {
            if (dto.Type == LinearGradient && ToPoint(dto.Start) is { } start && ToPoint(dto.End) is { } end)
            {
                paint = new LinearGradientPaint { Stops = stops.MoveToImmutable(), Start = start, End = end };
            }
            else if (dto.Type == RadialGradient && ToPoint(dto.Center) is { } center && ToPoint(dto.AxisX) is { } axisX
                && ToPoint(dto.AxisY) is { } axisY && ToPoint(dto.Focal) is { } focal)
            {
                paint = new RadialGradientPaint { Stops = stops.MoveToImmutable(), Center = center, AxisX = axisX, AxisY = axisY, Focal = focal };
            }
        }
        catch (ArgumentException)
        {
            // A position or a point out of range.
        }

        return paint is not null;
    }

    private static BoxPoint? ToPoint(double[]? values) => values is [var x, var y] ? new BoxPoint(x, y) : null;
}
