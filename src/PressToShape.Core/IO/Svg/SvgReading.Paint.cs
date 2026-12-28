using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

// Fill, stroke and gradients.
internal sealed partial class SvgReading
{
    /// <summary>The appearance of an element, for the shape that stands for it.</summary>
    /// <param name="local">The box of the element in its own units, for gradients given in box fractions.</param>
    private Appearance Appearance(SvgScope scope, Bounds local, Shape shape)
    {
        var style = scope.Style;
        var fill = Paint(style, "fill", "black", Alpha(style["fill-opacity"]), scope, local, shape);
        var stroke = Paint(style, "stroke", "none", Alpha(style["stroke-opacity"]), scope, local, shape);
        var factor = Math.Sqrt(Math.Abs(scope.Matrix.Determinant));
        var width = Math.Max(0, SvgLength.Parse(style["stroke-width"] ?? "1", Diagonal(scope)) ?? 1);
        if (stroke is not null && width > 0 && Math.Abs(scope.Matrix.ScaleX - scope.Matrix.ScaleY) > 0.01 * factor)
        {
            Note(SvgNoteType.UnevenScale);
        }

        var cap = style["stroke-linecap"] switch { "round" => StrokeCapType.Round, "square" => StrokeCapType.Square, _ => StrokeCapType.Flat };
        return Core.Shapes.Appearance.Default with
        {
            Fill = fill,
            Stroke = width > 0 ? stroke : null,
            StrokeWidth = width * factor,
            StrokeCap = cap,
            StrokeJoin = style["stroke-linejoin"] switch { "round" => StrokeJoinType.Round, "bevel" => StrokeJoinType.Bevel, _ => StrokeJoinType.Sharp },
            Dash = stroke is null ? StrokeDash.Solid : Dash(style["stroke-dasharray"], width, cap, scope),
            Opacity = Alpha(style["opacity"]),
        };
    }

    // The lengths of SVG are in user units, ours in stroke widths.
    private StrokeDash Dash(string? value, double width, StrokeCapType cap, SvgScope scope)
    {
        if (value is null or "none" || width <= 0)
        {
            return StrokeDash.Solid;
        }

        var lengths = value.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries)
            .Select(part => SvgLength.Parse(part, Diagonal(scope)))
            .ToList();
        if (lengths.Count == 0 || lengths.Any(length => length is null or < 0) || lengths.Sum() <= 0)
        {
            return StrokeDash.Solid;
        }

        var pattern = lengths.Select(length => length!.Value / width).ToList();
        if (pattern.Count % 2 == 1)
        {
            pattern.AddRange(pattern.ToList());
        }

        foreach (var preset in new[] { StrokeDash.Dashed, StrokeDash.Dotted, StrokeDash.DashDot })
        {
            var own = preset.Pattern(preset.CapFor(cap));
            if (own.Count == pattern.Count && own.Zip(pattern).All(pair => Math.Abs(pair.First - pair.Second) < 0.01))
            {
                return preset;
            }
        }

        // One dash and gap is all there is room for.
        if (pattern.Count > 2 && pattern.Skip(2).Select((length, i) => Math.Abs(length - pattern[i % 2])).Any(difference => difference > 0.01))
        {
            Note(SvgNoteType.DashPattern);
        }

        return StrokeDash.Custom(
            Math.Clamp(pattern[0], StrokeDash.MinLength, StrokeDash.MaxLength),
            Math.Clamp(pattern[1], StrokeDash.MinLength, StrokeDash.MaxLength));
    }

    private Paint? Paint(SvgStyle style, string property, string initial, double opacity, SvgScope scope, Bounds local, Shape shape)
    {
        var value = style[property] ?? initial;
        if (value.StartsWith("url(", StringComparison.Ordinal))
        {
            var fallback = value.IndexOf(')', StringComparison.Ordinal) is var end && end > 0 ? value[(end + 1)..].Trim() : string.Empty;
            var target = ByUrl(value);
            if (target?.Name.LocalName is "linearGradient" or "radialGradient")
            {
                return Gradient(target, opacity, scope, local, shape);
            }

            if (target?.Name.LocalName == "pattern")
            {
                Note(SvgNoteType.Pattern);
            }
            else
            {
                Note(SvgNoteType.DamagedElement);
            }

            value = fallback.Length > 0 ? fallback : "none";
        }

        var color = value.Equals("currentColor", StringComparison.OrdinalIgnoreCase)
            ? SvgColor.Parse(style["color"]) ?? new Color(0, 0, 0, 255)
            : SvgColor.Parse(value);
        return color is { } found ? new SolidPaint(Faded(found, opacity)) : null;
    }

    private static Color Faded(Color color, double opacity) => color with { A = (byte)Math.Round(color.A * opacity) };

    // A gradient takes what it does not say itself from the one it refers to.
    private List<XElement> Chain(XElement gradient)
    {
        var chain = new List<XElement>();
        for (XElement? at = gradient; at is not null && !chain.Contains(at) && chain.Count < 16; at = Referenced(Href(at)))
        {
            chain.Add(at);
        }

        return chain;
    }

    private Paint? Gradient(XElement gradient, double opacity, SvgScope scope, Bounds local, Shape shape)
    {
        var chain = Chain(gradient);
        string? Get(string name) => chain.Select(element => Value(element, name)).FirstOrDefault(value => value is not null);

        var stops = new List<GradientStop>();
        var last = 0.0;
        foreach (var stop in chain.Select(element => element.Elements().Where(child => child.Name.LocalName == "stop").ToList())
            .FirstOrDefault(found => found.Count > 0) ?? [])
        {
            var style = scope.Style.Child(_sheet.Declared(stop));
            var offset = SvgLength.Parse(Value(stop, "offset"), percentOf: 1) ?? 0;
            last = Math.Clamp(Math.Max(offset, last), 0, 1);
            var color = style["stop-color"] is { } named
                ? named.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ? SvgColor.Parse(style["color"]) : SvgColor.Parse(named)
                : null;
            stops.Add(new GradientStop(last, Faded(color ?? new Color(0, 0, 0, 255), Alpha(style["stop-opacity"]) * opacity)));
        }

        if (stops.Count < 2)
        {
            return stops.Count == 1 ? new SolidPaint(stops[0].Color) : null;
        }

        if (stops.Count > GradientPaint.MaxStops)
        {
            Note(SvgNoteType.ObjectOverLimit);
            stops.RemoveRange(GradientPaint.MaxStops - 1, stops.Count - GradientPaint.MaxStops);
        }

        if (Get("spreadMethod") is "reflect" or "repeat")
        {
            Note(SvgNoteType.GradientSpread);
        }

        // From the units of the gradient into the frame of the shape before its turn.
        var fractions = Get("gradientUnits") != "userSpaceOnUse";
        var matrix = scope.Matrix;
        if (fractions)
        {
            matrix = matrix.Times(SvgMatrix.Translate(local.X, local.Y)).Times(SvgMatrix.Scale(Math.Max(local.Width, 1e-6), Math.Max(local.Height, 1e-6)));
        }

        matrix = matrix.Times(SvgMatrix.Parse(Get("gradientTransform")));
        if (shape.Rotation != 0)
        {
            matrix = SvgMatrix.Translate(shape.CenterX, shape.CenterY)
                .Times(SvgMatrix.Rotate(-shape.Rotation))
                .Times(SvgMatrix.Translate(-shape.CenterX, -shape.CenterY))
                .Times(matrix);
        }

        var viewWidth = fractions ? 1 : scope.ViewWidth;
        var viewHeight = fractions ? 1 : scope.ViewHeight;
        double At(string name, string initial, double percentOf) =>
            SvgLength.Parse(Get(name) ?? initial, percentOf) ?? SvgLength.Parse(initial, percentOf) ?? 0;

        return gradient.Name.LocalName == "linearGradient"
            ? Linear(
                [.. stops], matrix, shape.Bounds,
                (At("x1", "0%", viewWidth), At("y1", "0%", viewHeight)),
                (At("x2", "100%", viewWidth), At("y2", "0%", viewHeight)))
            : Radial(
                [.. stops], matrix, shape.Bounds,
                (At("cx", "50%", viewWidth), At("cy", "50%", viewHeight)),
                At("r", "50%", fractions ? 1 : Diagonal(scope)),
                (Get("fx") is null ? null : At("fx", "50%", viewWidth), Get("fy") is null ? null : At("fy", "50%", viewHeight)));
    }

    // Our bands are square to the line in the document. The transform may slant them, so the line is taken across the bands.
    private static Paint Linear(
        ImmutableArray<GradientStop> stops, SvgMatrix matrix, Bounds box, (double X, double Y) from, (double X, double Y) to)
    {
        var start = matrix.Apply(from);
        var end = matrix.Apply(to);
        var along = matrix.Apply((from.X - (to.Y - from.Y), from.Y + (to.X - from.X)));
        var (bandX, bandY) = (along.X - start.X, along.Y - start.Y);
        var length = Math.Sqrt(bandX * bandX + bandY * bandY);
        if (length < 1e-9)
        {
            return new SolidPaint(stops[^1].Color);
        }

        var (normalX, normalY) = (-bandY / length, bandX / length);
        var reach = (end.X - start.X) * normalX + (end.Y - start.Y) * normalY;
        return new LinearGradientPaint
        {
            Stops = stops,
            Start = GradientGeometry.ToFraction(start.X, start.Y, box),
            End = GradientGeometry.ToFraction(start.X + normalX * reach, start.Y + normalY * reach, box),
        };
    }

    private static Paint Radial(
        ImmutableArray<GradientStop> stops, SvgMatrix matrix, Bounds box, (double X, double Y) center, double radius, (double? X, double? Y) focal)
    {
        if (radius <= 0)
        {
            return new SolidPaint(stops[^1].Color);
        }

        var middle = matrix.Apply(center);
        var right = matrix.Apply((center.X + radius, center.Y));
        var down = matrix.Apply((center.X, center.Y + radius));
        var width = Math.Max(box.Width, 1);
        var height = Math.Max(box.Height, 1);

        // The focal point is given within the circle, before the circle becomes the ellipse.
        var (focalX, focalY) = (((focal.X ?? center.X) - center.X) / radius, ((focal.Y ?? center.Y) - center.Y) / radius);
        var reach = Math.Sqrt(focalX * focalX + focalY * focalY);
        if (reach > RadialGradientPaint.MaxFocal)
        {
            (focalX, focalY) = (focalX * RadialGradientPaint.MaxFocal / reach, focalY * RadialGradientPaint.MaxFocal / reach);
        }

        return new RadialGradientPaint
        {
            Stops = stops,
            Center = GradientGeometry.ToFraction(middle.X, middle.Y, box),
            AxisX = new BoxPoint((right.X - middle.X) / width, (right.Y - middle.Y) / height),
            AxisY = new BoxPoint((down.X - middle.X) / width, (down.Y - middle.Y) / height),
            Focal = new BoxPoint(focalX, focalY),
        };
    }
}
