using System.Collections.Generic;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

/// <summary>
/// Exports a document as SVG 1.1. The artboard becomes the viewport, every visible layer one group
/// (marked as an Inkscape layer), every shape a <c>rect</c>, <c>ellipse</c> or <c>path</c> and every group a <c>g</c> around its children.
/// A live shape is one <c>path</c> with its result.
/// Hidden shapes and the shapes below hidden groups are left out. There is no background unless a white one is asked for, and
/// the output holds no scripts and no external references: each picture is in the file once, as data.
/// Sketch layers are left out unless asked for.
/// </summary>
public static partial class SvgExport
{
    private const string SvgNamespace = "http://www.w3.org/2000/svg";
    private const string InkscapeNamespace = "http://www.inkscape.org/namespaces/inkscape";

    /// <summary>
    /// Writes the document as UTF-8 SVG without a byte order mark. The measurer gives the lines of each text, so the line breaks of an area
    /// text are the ones of the editor and not left to the viewer.
    /// </summary>
    public static byte[] ToUtf8(Document document, ITextMeasurer measurer, bool whiteBackground = false, bool includeSketches = false)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(measurer);

        using var stream = new MemoryStream();
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true,
            CheckCharacters = true,
            CloseOutput = false,
        };

        using (var writer = XmlWriter.Create(stream, settings))
        {
            var context = new Writing(measurer, new StrongBox<int>(), new StrongBox<int>()) { Pictures = PictureIds(document) };
            writer.WriteStartDocument();
            writer.WriteStartElement("svg", SvgNamespace);
            writer.WriteAttributeString("xmlns", "inkscape", null, InkscapeNamespace);
            if (context.Pictures.Count > 0)
            {
                writer.WriteAttributeString("xmlns", "xlink", null, XlinkNamespace);
            }

            writer.WriteAttributeString("version", "1.1");
            writer.WriteAttributeString("width", Number(document.ArtboardWidth));
            writer.WriteAttributeString("height", Number(document.ArtboardHeight));
            writer.WriteAttributeString("viewBox", $"0 0 {Number(document.ArtboardWidth)} {Number(document.ArtboardHeight)}");

            if (whiteBackground)
            {
                writer.WriteStartElement("rect", SvgNamespace);
                writer.WriteAttributeString("width", Number(document.ArtboardWidth));
                writer.WriteAttributeString("height", Number(document.ArtboardHeight));
                writer.WriteAttributeString("fill", "#ffffff");
                writer.WriteEndElement();
            }

            WritePictures(writer, context);
            for (var i = 0; i < document.Layers.Length; i++)
            {
                var layer = document.Layers[i];
                if (layer.IsVisible && (layer.Sketch is null || includeSketches))
                {
                    WriteLayer(writer, document, layer, i + 1, context);
                }
            }

            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        return stream.ToArray();
    }

    private static void WriteLayer(XmlWriter writer, Document document, Layer layer, int number, Writing context)
    {
        writer.WriteStartElement("g", SvgNamespace);
        writer.WriteAttributeString("id", "layer-" + number.ToString(CultureInfo.InvariantCulture));
        writer.WriteAttributeString("inkscape", "groupmode", InkscapeNamespace, "layer");
        writer.WriteAttributeString("inkscape", "label", InkscapeNamespace, XmlSafe(layer.Name));
        if (layer.Opacity < 1)
        {
            writer.WriteAttributeString("opacity", Number(layer.Opacity));
        }

        foreach (var shape in layer.Shapes)
        {
            WriteShape(writer, shape, context);
        }

        if (layer.Sketch is { } sketch)
        {
            WriteSketch(writer, sketch.Raster, document);
        }

        writer.WriteEndElement();
    }

    private static void WriteShape(XmlWriter writer, Shape shape, Writing context)
    {
        // A hidden shape is left out with everything below it. Locked shapes are exported like any other.
        if (!shape.IsVisible)
        {
            return;
        }

        // A live shape is its result as one path, with its own appearance. Nothing of its children is written, and nothing at all if the
        // result is empty or cannot be computed. A large one is computed here, so the export waits for it.
        if (shape is GroupShape { IsLive: true } live)
        {
            if (LiveShapeGeometry.ComputeNow(live).Path is not { } result)
            {
                return;
            }

            shape = result;
        }

        if (shape is GroupShape { Generator: not null } generator)
        {
            WriteComputed(writer, generator.Appearance.Opacity, GeneratorCopies.Complete(generator).Copies.SelectMany(copy => copy), context);
            return;
        }

        if (shape is GroupShape { Mirror: not null } mirror)
        {
            WriteComputed(writer, mirror.Appearance.Opacity, MirrorGeometry.Complete(mirror).Shapes, context);
            return;
        }

        if (shape is GroupShape { Mask: not null } masked)
        {
            WriteMasked(writer, masked, context);
            return;
        }

        if (shape is GroupShape plain)
        {
            WriteGroup(writer, plain, context);
            return;
        }

        if (shape is ImageShape image)
        {
            WriteImage(writer, image, context);
            return;
        }

        // The gradients are defined before the element that uses them.
        var painted = context.Painted(shape.Appearance);
        var fill = context.IsGeometry ? null : WriteFillOrStroke(writer, painted.Fill, shape, context);
        var stroke = context.IsGeometry || painted.StrokeWidth <= 0 ? null : WriteFillOrStroke(writer, painted.Stroke, shape, context);

        if (!context.IsGeometry && shape is PathShape varying && WidthStrokeGeometry.Applies(varying))
        {
            WriteVaryingStroke(writer, varying, painted, fill, stroke);
            return;
        }

        switch (shape)
        {
            case RectangleShape rounded when !rounded.EffectiveRadii.IsUniform || IsDashedAndRounded(rounded):
                // SVG has one radius for all corners of a rect, so different radii are written as a path with arcs. So is a dashed
                // rounded rectangle, because SVG would start the dashes of a rect elsewhere than the canvas does.
                writer.WriteStartElement("path", SvgNamespace);
                writer.WriteAttributeString("d", RoundedRectangleData(rounded, fromLeftSide: rounded.Appearance.Dash.Type != StrokeDashType.Solid));
                break;
            case RectangleShape rectangle:
                writer.WriteStartElement("rect", SvgNamespace);
                writer.WriteAttributeString("x", Number(shape.X));
                writer.WriteAttributeString("y", Number(shape.Y));
                writer.WriteAttributeString("width", Number(shape.Width));
                writer.WriteAttributeString("height", Number(shape.Height));
                if (rectangle.EffectiveRadii.TopLeft > 0)
                {
                    var radius = Number(rectangle.EffectiveRadii.TopLeft);
                    writer.WriteAttributeString("rx", radius);
                    writer.WriteAttributeString("ry", radius);
                }

                break;
            case EllipseShape:
                writer.WriteStartElement("ellipse", SvgNamespace);
                writer.WriteAttributeString("cx", Number(shape.X + shape.Width / 2));
                writer.WriteAttributeString("cy", Number(shape.Y + shape.Height / 2));
                writer.WriteAttributeString("rx", Number(shape.Width / 2));
                writer.WriteAttributeString("ry", Number(shape.Height / 2));
                break;
            case PathShape path:
                writer.WriteStartElement("path", SvgNamespace);
                writer.WriteAttributeString("d", PathData(path));
                if (path.FillRule == FillRule.EvenOdd)
                {
                    writer.WriteAttributeString(context.IsGeometry ? "clip-rule" : "fill-rule", "evenodd");
                }

                break;
            case TextShape text:
                WriteTextStart(writer, text);
                break;
            default:
                throw new NotSupportedException($"Shape type {shape.GetType().Name} cannot be exported.");
        }

        if (!context.IsGeometry)
        {
            WriteAppearance(writer, painted, fill, stroke);
        }

        if (shape.Rotation != 0)
        {
            // The box center is the turning point, like in the editor.
            writer.WriteAttributeString("transform", $"rotate({Number(shape.Rotation)} {Number(shape.CenterX)} {Number(shape.CenterY)})");
        }

        if (shape is TextShape textShape)
        {
            WriteTextLines(writer, textShape, context.Measurer);
        }

        writer.WriteEndElement();
    }

    // SVG has no stroke of varying width, so the stroke is written as the filled outline it covers, over the fill, in a group that
    // turns both and gives them one opacity. A gradient of the stroke keeps the box of the shape.
    private static void WriteVaryingStroke(XmlWriter writer, PathShape path, Appearance appearance, PaintValue? fill, PaintValue? stroke)
    {
        writer.WriteStartElement("g", SvgNamespace);
        if (appearance.Opacity < 1)
        {
            writer.WriteAttributeString("opacity", Number(appearance.Opacity));
        }

        if (path.Rotation != 0)
        {
            writer.WriteAttributeString("transform", $"rotate({Number(path.Rotation)} {Number(path.CenterX)} {Number(path.CenterY)})");
        }

        if (fill is { } filled)
        {
            writer.WriteStartElement("path", SvgNamespace);
            writer.WriteAttributeString("d", PathData(path));
            if (path.FillRule == FillRule.EvenOdd)
            {
                writer.WriteAttributeString("fill-rule", "evenodd");
            }

            writer.WriteAttributeString("fill", filled.Value);
            WriteAlpha(writer, "fill-opacity", filled.Alpha);
            writer.WriteEndElement();
        }

        var outline = StrokeOutliner.Outline(path.ToDocumentSubPaths(), appearance);
        if (stroke is { } stroked && outline.Count > 0)
        {
            writer.WriteStartElement("path", SvgNamespace);
            writer.WriteAttributeString("d", string.Join(' ', outline.Select(SubPathData)));
            writer.WriteAttributeString("fill", stroked.Value);
            WriteAlpha(writer, "fill-opacity", stroked.Alpha);
            writer.WriteEndElement();
        }

        writer.WriteEndElement();
    }

    // The miter limit is the canvas's. SVG alone would cut sharp corners off earlier.
    private static void WriteCapAndJoin(XmlWriter writer, Appearance appearance)
    {
        // Dots are round whatever the cap is.
        var cap = appearance.Dash.CapFor(appearance.StrokeCap);
        if (cap != StrokeCapType.Flat)
        {
            writer.WriteAttributeString("stroke-linecap", cap == StrokeCapType.Round ? "round" : "square");
        }

        var pattern = appearance.Dash.Pattern(appearance.StrokeCap);
        if (pattern.Count > 0)
        {
            writer.WriteAttributeString("stroke-dasharray", string.Join(" ", pattern.Select(length => Number(length * appearance.StrokeWidth))));
        }

        if (appearance.StrokeJoin == StrokeJoinType.Sharp)
        {
            writer.WriteAttributeString("stroke-miterlimit", Number(Appearance.MiterLimit));
        }
        else
        {
            writer.WriteAttributeString("stroke-linejoin", appearance.StrokeJoin == StrokeJoinType.Round ? "round" : "bevel");
        }
    }

    private static void WriteAppearance(XmlWriter writer, Appearance appearance, PaintValue? fill, PaintValue? stroke)
    {
        if (fill is { } filled)
        {
            writer.WriteAttributeString("fill", filled.Value);
            WriteAlpha(writer, "fill-opacity", filled.Alpha);
        }
        else
        {
            writer.WriteAttributeString("fill", "none");
        }

        if (stroke is { } stroked)
        {
            writer.WriteAttributeString("stroke", stroked.Value);
            writer.WriteAttributeString("stroke-width", Number(appearance.StrokeWidth));
            WriteCapAndJoin(writer, appearance);
            WriteAlpha(writer, "stroke-opacity", stroked.Alpha);
        }

        if (appearance.Opacity < 1)
        {
            writer.WriteAttributeString("opacity", Number(appearance.Opacity));
        }
    }

    // A generator is a group with its opacity that holds one plain element for each shape of its copies. Its sources are not written.
    // What a generator or a mirror draws, as one plain element per shape, in a group with its opacity.
    private static void WriteComputed(XmlWriter writer, double opacity, IEnumerable<Shape> shapes, Writing context)
    {
        // A clip path holds only geometry, without groups.
        if (!context.IsGeometry)
        {
            writer.WriteStartElement("g", SvgNamespace);
            WriteGroupOpacity(writer, opacity, context);
        }

        foreach (var shape in shapes)
        {
            WriteShape(writer, shape, context);
        }

        if (!context.IsGeometry)
        {
            writer.WriteEndElement();
        }
    }

    // Absolute coordinates in the frame before the rotation, which the transform of the element turns. A segment without handles is a
    // line. An open path gets no Z, so SVG fills it as if closed but draws no stroke on the closing line.
    private static bool IsDashedAndRounded(RectangleShape rectangle) =>
        rectangle.Appearance.Dash.Type != StrokeDashType.Solid && rectangle.EffectiveRadii != default;

    // The outline clockwise from the top left: a line to the start of each arc, then the arc (a quarter circle, sweep flag 1 for clockwise).
    // Dashes need it from the lower end of the left side instead, which is where the canvas starts them.
    private static string RoundedRectangleData(RectangleShape rectangle, bool fromLeftSide)
    {
        var corners = RoundedRectangleGeometry.Corners(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, rectangle.EffectiveRadii);
        var data = new StringBuilder();
        if (fromLeftSide)
        {
            var last = corners[^1].End;
            data.Append("M ").Append(Number(last.X)).Append(' ').Append(Number(last.Y));
        }

        for (var i = 0; i < corners.Count; i++)
        {
            var corner = corners[i];
            data.Append(data.Length == 0 ? "M " : " L ").Append(Number(corner.Start.X)).Append(' ').Append(Number(corner.Start.Y));
            if (corner.Radius > 0)
            {
                var radius = Number(corner.Radius);
                data.Append(" A ").Append(radius).Append(' ').Append(radius).Append(" 0 0 1 ")
                    .Append(Number(corner.End.X)).Append(' ').Append(Number(corner.End.Y));
            }
        }

        return data.Append(" Z").ToString();
    }

    // One "M ..." run for every sub-path, so a compound path is one path element.
    private static string PathData(PathShape path) =>
        string.Join(' ', path.ToDocumentSubPaths().Select(SubPathData));

    private static string SubPathData(DocumentSubPath subPath)
    {
        var nodes = subPath.Nodes;
        var data = new StringBuilder();
        data.Append("M ").Append(Number(nodes[0].X)).Append(' ').Append(Number(nodes[0].Y));

        var segmentCount = subPath.IsClosed ? nodes.Count : nodes.Count - 1;
        for (var i = 0; i < segmentCount; i++)
        {
            var from = nodes[i];
            var to = nodes[(i + 1) % nodes.Count];
            var isLastOfClosed = subPath.IsClosed && i == nodes.Count - 1;
            if (!from.HasOut && !to.HasIn)
            {
                // The closing line of a closed sub-path is drawn by Z.
                if (!isLastOfClosed)
                {
                    data.Append(" L ").Append(Number(to.X)).Append(' ').Append(Number(to.Y));
                }

                continue;
            }

            data.Append(" C ")
                .Append(Number(from.OutX ?? from.X)).Append(' ').Append(Number(from.OutY ?? from.Y)).Append(' ')
                .Append(Number(to.InX ?? to.X)).Append(' ').Append(Number(to.InY ?? to.Y)).Append(' ')
                .Append(Number(to.X)).Append(' ').Append(Number(to.Y));
        }

        if (subPath.IsClosed)
        {
            data.Append(" Z");
        }

        return data.ToString();
    }

    // The children keep their document coordinates, so the group needs no transform.
    private static void WriteGroup(XmlWriter writer, GroupShape group, Writing context)
    {
        if (context.IsGeometry)
        {
            foreach (var child in group.Children)
            {
                WriteShape(writer, child, context);
            }

            return;
        }

        writer.WriteStartElement("g", SvgNamespace);
        if (group.Name.Length > 0)
        {
            writer.WriteAttributeString("inkscape", "label", InkscapeNamespace, XmlSafe(group.Name));
        }

        foreach (var child in group.Children)
        {
            WriteShape(writer, child, context);
        }

        writer.WriteEndElement();
    }

    private static void WriteAlpha(XmlWriter writer, string name, byte alpha)
    {
        if (alpha < 255)
        {
            writer.WriteAttributeString(name, Number(alpha / 255.0));
        }
    }

    private static string Hex(Color color) =>
        string.Create(CultureInfo.InvariantCulture, $"#{color.R:x2}{color.G:x2}{color.B:x2}");

    // A dot as decimal separator and no exponent, whatever the culture. Negative zero is written as 0.
    private static string Number(double value)
    {
        var text = value.ToString("0.###############", CultureInfo.InvariantCulture);
        return text == "-0" ? "0" : text;
    }

    // XML cannot hold control characters or lone surrogates at all, so they are replaced.
    private static string XmlSafe(string text)
    {
        var builder = new StringBuilder(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                builder.Append(c).Append(text[++i]);
            }
            else if (c is '\t' or '\n' or '\r' || (c >= ' ' && c <= '퟿') || (c >= '' && c <= '�'))
            {
                builder.Append(c);
            }
            else
            {
                builder.Append('�');
            }
        }

        return builder.ToString();
    }
}
