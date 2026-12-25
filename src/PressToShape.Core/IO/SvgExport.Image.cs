using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO;

// Images. Each picture is defined once, and every image shows it through a nested svg whose view box is the crop.
public static partial class SvgExport
{
    private const string XlinkNamespace = "http://www.w3.org/1999/xlink";
    private const string InvertFilterId = "invert-picture";

    // The pictures of the images that are shown, with the ids of their definitions.
    private static Dictionary<PictureData, string> PictureIds(Document document)
    {
        var ids = new Dictionary<PictureData, string>();
        foreach (var picture in document.Layers.Where(layer => layer.IsVisible).SelectMany(layer => layer.Shapes).SelectMany(Shown))
        {
            ids.TryAdd(picture, "picture-" + (ids.Count + 1).ToString(CultureInfo.InvariantCulture));
        }

        return ids;

        static IEnumerable<PictureData> Shown(Shape shape) => shape switch
        {
            { IsVisible: false } => [],
            ImageShape { Picture.IsMissing: false } image => [image.Picture],
            GroupShape group => group.Children.SelectMany(Shown),
            _ => [],
        };
    }

    private static void WritePictures(XmlWriter writer, Writing context)
    {
        if (context.Pictures.Count == 0)
        {
            return;
        }

        writer.WriteStartElement("defs", SvgNamespace);
        foreach (var (picture, id) in context.Pictures)
        {
            var type = picture.Format switch
            {
                PictureFormat.Jpeg => "image/jpeg",
                PictureFormat.Webp => "image/webp",
                _ => "image/png",
            };
            writer.WriteStartElement("image", SvgNamespace);
            writer.WriteAttributeString("id", id);
            writer.WriteAttributeString("width", Number(picture.Width));
            writer.WriteAttributeString("height", Number(picture.Height));
            writer.WriteAttributeString("preserveAspectRatio", "none");
            writer.WriteAttributeString("xlink", "href", XlinkNamespace, $"data:{type};base64,{picture.Base64}");
            writer.WriteEndElement();
        }

        // For an image in an inverted opacity mask, which cannot be inverted by changing its colors.
        writer.WriteStartElement("filter", SvgNamespace);
        writer.WriteAttributeString("id", InvertFilterId);
        writer.WriteAttributeString("color-interpolation-filters", "sRGB");
        writer.WriteStartElement("feColorMatrix", SvgNamespace);
        writer.WriteAttributeString("type", "matrix");
        writer.WriteAttributeString("values", "-1 0 0 0 1 0 -1 0 0 1 0 0 -1 0 1 0 0 0 1 0");
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WriteImage(XmlWriter writer, ImageShape image, Writing context)
    {
        // An image has no stroke, so the pass for the strokes of a clip base has nothing to write.
        if (context.Part == PaintPart.Stroke)
        {
            return;
        }

        var transforms = new List<string>();
        if (image.Rotation != 0)
        {
            transforms.Add($"rotate({Number(image.Rotation)} {Number(image.CenterX)} {Number(image.CenterY)})");
        }

        // As the area of a clip an image is its box, whatever the picture shows there.
        if (context.IsGeometry || context.Paint is MaskPaint.White or MaskPaint.Black)
        {
            writer.WriteStartElement("rect", SvgNamespace);
            WriteBox(writer, image.Bounds);
            if (!context.IsGeometry)
            {
                writer.WriteAttributeString("fill", context.Paint == MaskPaint.White ? "#ffffff" : "#000000");
            }

            WriteTransform(writer, transforms);
            writer.WriteEndElement();
            return;
        }

        if (image.Picture.IsMissing)
        {
            return;
        }

        if (image.IsFlipped)
        {
            transforms.Add($"translate({Number(2 * image.CenterX)} 0) scale(-1 1)");
        }

        writer.WriteStartElement("g", SvgNamespace);
        WriteTransform(writer, transforms);
        if (image.Appearance.Opacity < 1)
        {
            writer.WriteAttributeString("opacity", Number(image.Appearance.Opacity));
        }

        if (context.Paint == MaskPaint.InvertedColors)
        {
            writer.WriteAttributeString("filter", $"url(#{InvertFilterId})");
        }

        var picture = image.Picture;
        var crop = image.Crop;
        writer.WriteStartElement("svg", SvgNamespace);
        WriteBox(writer, image.Bounds);
        writer.WriteAttributeString(
            "viewBox",
            $"{Number(crop.Left * picture.Width)} {Number(crop.Top * picture.Height)} {Number(crop.Width * picture.Width)} {Number(crop.Height * picture.Height)}");
        writer.WriteAttributeString("preserveAspectRatio", "none");
        writer.WriteStartElement("use", SvgNamespace);
        writer.WriteAttributeString("xlink", "href", XlinkNamespace, "#" + context.Pictures[picture]);
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WriteTransform(XmlWriter writer, List<string> transforms)
    {
        if (transforms.Count > 0)
        {
            writer.WriteAttributeString("transform", string.Join(' ', transforms));
        }
    }
}
