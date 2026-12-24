using System.Globalization;
using System.Xml;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// Gradients: one definition for each fill or stroke that has one, in document units, in front of the element that uses it.
public static partial class SvgExport
{
    // What the fill or stroke attribute says, and the alpha of a flat color.
    private readonly record struct PaintValue(string Value, byte Alpha);

    private static PaintValue? WriteFillOrStroke(XmlWriter writer, Paint? paint, Shape shape, Writing context)
    {
        if (paint is null)
        {
            return null;
        }

        var box = new Bounds(shape.X, shape.Y, shape.Width, shape.Height);
        var ellipse = paint is RadialGradientPaint radial ? GradientGeometry.Resolve(radial, box) : default;

        // A flat color, and an ellipse without area, which paints its last color as a gradient without length does.
        if (paint is not GradientPaint gradient || (gradient is RadialGradientPaint && ellipse.XX * ellipse.YY - ellipse.YX * ellipse.XY == 0))
        {
            var color = paint is GradientPaint flat ? flat.Stops[^1].Color : paint.FlatColor;
            return new PaintValue(Hex(color), color.A);
        }

        var id = "gradient-" + (++context.Gradients.Value).ToString(CultureInfo.InvariantCulture);
        writer.WriteStartElement("defs", SvgNamespace);
        if (gradient is LinearGradientPaint linear)
        {
            var line = GradientGeometry.Resolve(linear, box);
            writer.WriteStartElement("linearGradient", SvgNamespace);
            writer.WriteAttributeString("id", id);
            writer.WriteAttributeString("gradientUnits", "userSpaceOnUse");
            writer.WriteAttributeString("x1", Number(line.StartX));
            writer.WriteAttributeString("y1", Number(line.StartY));
            writer.WriteAttributeString("x2", Number(line.EndX));
            writer.WriteAttributeString("y2", Number(line.EndY));
        }
        else
        {
            writer.WriteStartElement("radialGradient", SvgNamespace);
            writer.WriteAttributeString("id", id);
            writer.WriteAttributeString("gradientUnits", "userSpaceOnUse");
            writer.WriteAttributeString("cx", "0");
            writer.WriteAttributeString("cy", "0");
            writer.WriteAttributeString("r", "1");
            writer.WriteAttributeString("fx", Number(ellipse.FocalX));
            writer.WriteAttributeString("fy", Number(ellipse.FocalY));
            writer.WriteAttributeString(
                "gradientTransform",
                $"matrix({Number(ellipse.XX)} {Number(ellipse.XY)} {Number(ellipse.YX)} {Number(ellipse.YY)} {Number(ellipse.CenterX)} {Number(ellipse.CenterY)})");
        }

        foreach (var stop in gradient.Stops)
        {
            writer.WriteStartElement("stop", SvgNamespace);
            writer.WriteAttributeString("offset", Number(stop.Position));
            writer.WriteAttributeString("stop-color", Hex(stop.Color));
            WriteAlpha(writer, "stop-opacity", stop.Color.A);
            writer.WriteEndElement();
        }

        writer.WriteEndElement();
        writer.WriteEndElement();
        return new PaintValue($"url(#{id})", 255);
    }
}
