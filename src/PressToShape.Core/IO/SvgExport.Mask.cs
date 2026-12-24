using System;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml;
using PressToShape.Core.Geometry;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// A mask group: a clipPath for a plain clip, a mask for an opacity mask, an inverted mask and a mask that holds a mask.
public static partial class SvgExport
{
    private static void WriteMasked(XmlWriter writer, GroupShape group, Writing context)
    {
        var settings = group.Mask!;
        var mask = group.Children[^1];
        var content = group.Children.RemoveAt(group.Children.Length - 1);

        writer.WriteStartElement("g", SvgNamespace);
        if (group.Name.Length > 0)
        {
            writer.WriteAttributeString("inkscape", "label", InkscapeNamespace, XmlSafe(group.Name));
        }

        WriteGroupOpacity(writer, group.Appearance.Opacity, context);
        if (!mask.IsVisible)
        {
            WriteAll(writer, content, context);
            writer.WriteEndElement();
            return;
        }

        var id = "mask-" + (++context.Masks.Value).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var isClipPath = settings is { Type: MaskType.Clipping, Invert: false } && !HoldsMaskGroup(mask);
        writer.WriteStartElement("defs", SvgNamespace);
        if (isClipPath)
        {
            writer.WriteStartElement("clipPath", SvgNamespace);
            writer.WriteAttributeString("id", id);
            writer.WriteAttributeString("clipPathUnits", "userSpaceOnUse");
            WriteShape(writer, mask, context with { Paint = MaskPaint.AsDrawn, IsGeometry = true });
        }
        else
        {
            WriteMaskElement(writer, id, settings, mask, content, context);
        }

        writer.WriteEndElement();
        writer.WriteEndElement();

        writer.WriteStartElement("g", SvgNamespace);
        writer.WriteAttributeString(isClipPath ? "clip-path" : "mask", $"url(#{id})");
        WriteAll(writer, content, context);
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    // Leaves the mask element open, its caller closes it.
    private static void WriteMaskElement(XmlWriter writer, string id, MaskSettings settings, Shape mask, ImmutableArray<Shape> content, Writing context)
    {
        var area = MaskGeometry.DrawnArea(content);
        writer.WriteStartElement("mask", SvgNamespace);
        writer.WriteAttributeString("id", id);
        writer.WriteAttributeString("maskUnits", "userSpaceOnUse");
        WriteBox(writer, area);

        var isClipping = settings.Type == MaskType.Clipping;
        if (settings.Invert)
        {
            writer.WriteStartElement("rect", SvgNamespace);
            WriteBox(writer, area);
            writer.WriteAttributeString("fill", "#ffffff");
            writer.WriteEndElement();
        }

        // An inverted opacity mask is drawn in inverted colors over white, which gives 1 - luminance x alpha without a filter.
        var paint = (isClipping, settings.Invert) switch
        {
            (true, false) => MaskPaint.White,
            (true, true) => MaskPaint.Black,
            (false, true) => MaskPaint.InvertedColors,
            _ => MaskPaint.AsDrawn,
        };
        WriteShape(writer, mask, context with { Paint = paint, IsGeometry = false });
    }

    private static void WriteBox(XmlWriter writer, Bounds box)
    {
        writer.WriteAttributeString("x", Number(box.X));
        writer.WriteAttributeString("y", Number(box.Y));
        writer.WriteAttributeString("width", Number(box.Width));
        writer.WriteAttributeString("height", Number(box.Height));
    }

    private static void WriteAll(XmlWriter writer, ImmutableArray<Shape> shapes, Writing context)
    {
        foreach (var shape in shapes)
        {
            WriteShape(writer, shape, context);
        }
    }

    // Inside a clip the opacity of what forms the area does not count.
    private static void WriteGroupOpacity(XmlWriter writer, double opacity, Writing context)
    {
        if (opacity < 1 && context.Paint is not (MaskPaint.White or MaskPaint.Black))
        {
            writer.WriteAttributeString("opacity", Number(opacity));
        }
    }

    private static bool HoldsMaskGroup(Shape shape) =>
        shape is GroupShape group && (group.Mask is not null || group.Children.Any(HoldsMaskGroup));

    // How the leaves of a mask are painted: as they are, all white or black for a clip, or with their colors inverted.
    private enum MaskPaint
    {
        AsDrawn,
        White,
        Black,
        InvertedColors,
    }

    // What the writing of one shape needs. Masks counts the definitions, so their ids are unique in the file.
    private sealed record Writing(ITextMeasurer Measurer, StrongBox<int> Masks, MaskPaint Paint = MaskPaint.AsDrawn, bool IsGeometry = false)
    {
        public Appearance Painted(Appearance appearance) => Paint switch
        {
            MaskPaint.White => Flat(appearance, Color.FromRgb(255, 255, 255)),
            MaskPaint.Black => Flat(appearance, Color.FromRgb(0, 0, 0)),
            MaskPaint.InvertedColors => appearance with { Fill = Inverted(appearance.Fill), Stroke = Inverted(appearance.Stroke) },
            _ => appearance,
        };

        private static Appearance Flat(Appearance appearance, Color color) => appearance with { Fill = color, Stroke = null, Opacity = 1 };

        private static Color? Inverted(Color? color) =>
            color is { } c ? new Color((byte)(255 - c.R), (byte)(255 - c.G), (byte)(255 - c.B), c.A) : null;
    }
}
