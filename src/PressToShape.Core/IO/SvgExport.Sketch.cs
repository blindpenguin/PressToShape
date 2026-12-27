using System;
using System.Linq;
using System.Xml;
using PressToShape.Core.Documents;
using PressToShape.Core.Sketching;
using SkiaSharp;

namespace PressToShape.Core.IO;

// Sketch layers, each as one picture of what is drawn inside the artboard. The reference picture is never written.
public static partial class SvgExport
{
    private static void WriteSketch(XmlWriter writer, SketchRaster raster, Document document)
    {
        if (raster.Tiles.IsEmpty)
        {
            return;
        }

        // In pixels of the raster: what has tiles, cut to the artboard.
        var unit = raster.UnitsPerPixel;
        var area = new SKRectI(
            raster.Tiles.Keys.Min(tile => tile.X) * SketchTile.Size,
            raster.Tiles.Keys.Min(tile => tile.Y) * SketchTile.Size,
            (raster.Tiles.Keys.Max(tile => tile.X) + 1) * SketchTile.Size,
            (raster.Tiles.Keys.Max(tile => tile.Y) + 1) * SketchTile.Size);
        var page = new SKRectI(
            (int)Math.Floor(-raster.Left / unit),
            (int)Math.Floor(-raster.Top / unit),
            (int)Math.Ceiling((document.ArtboardWidth - raster.Left) / unit),
            (int)Math.Ceiling((document.ArtboardHeight - raster.Top) / unit));
        if (!area.IntersectsWith(page))
        {
            return;
        }

        area = SKRectI.Intersect(area, page);
        writer.WriteStartElement("image", SvgNamespace);
        writer.WriteAttributeString("x", Number(raster.Left + area.Left * unit));
        writer.WriteAttributeString("y", Number(raster.Top + area.Top * unit));
        writer.WriteAttributeString("width", Number(area.Width * unit));
        writer.WriteAttributeString("height", Number(area.Height * unit));
        writer.WriteAttributeString("preserveAspectRatio", "none");
        writer.WriteAttributeString("xlink", "href", XlinkNamespace, "data:image/png;base64," + Convert.ToBase64String(Png(raster, area)));
        writer.WriteEndElement();
    }

    private static byte[] Png(SketchRaster raster, SKRectI area)
    {
        var tileInfo = new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var bitmap = new SKBitmap(tileInfo.WithSize(area.Width, area.Height));
        bitmap.Erase(SKColors.Transparent);
        using (var canvas = new SKCanvas(bitmap))
        {
            foreach (var (position, tile) in raster.Tiles)
            {
                using var image = SKImage.FromPixelCopy(tileInfo, tile.Pixels);
                canvas.DrawImage(image, position.X * SketchTile.Size - area.Left, position.Y * SketchTile.Size - area.Top);
            }
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
