using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using SkiaSharp;
using Xunit;

namespace PressToShape.Core.Tests;

public class SvgSketchTests
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private static readonly XNamespace Xlink = "http://www.w3.org/1999/xlink";

    // Opaque tiles at these columns of the first row.
    private static Layer Sketch(params int[] columns)
    {
        var pixels = new byte[SketchTile.ByteCount];
        Array.Fill(pixels, (byte)255);
        var raster = SketchRaster.ForArtboard(800, 600).With(
            columns.Select(column => new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(column, 0), new SketchTile(pixels))));
        var reference = new ImageShape { Width = 40, Height = 30, Picture = PictureData.TryCreate(Images.TestPictures.Png(40, 30))! };
        return new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = raster, Reference = reference } };
    }

    private static XElement Export(Document document, bool includeSketches) =>
        XDocument.Parse(Encoding.UTF8.GetString(SvgExport.ToUtf8(document, new FakeTextMeasurer(), includeSketches: includeSketches))).Root!;

    private static Document Build(Layer sketch) => (Document.Create("Below").AddLayer(sketch)
        .AddLayer(new Layer { Name = "Above", Shapes = [new RectangleShape { Width = 5, Height = 5 }] }))
        with
    { ArtboardWidth = 200, ArtboardHeight = 100 };

    [Fact]
    public void ToUtf8_Default_LeavesSketchLayersOut()
    {
        var svg = Export(Build(Sketch(0)), includeSketches: false);

        Assert.Equal(2, svg.Elements(Svg + "g").Count());
        Assert.Empty(svg.Descendants(Svg + "image"));
    }

    [Fact]
    public void ToUtf8_WithSketches_WritesAPictureInItsPlaceWithoutTheReference()
    {
        var svg = Export(Build(Sketch(0, 1, 5) with { Opacity = 0.5 }), includeSketches: true);

        var layer = svg.Elements(Svg + "g").ElementAt(1);
        Assert.Equal("0.5", layer.Attribute("opacity")!.Value);
        var image = Assert.Single(svg.Descendants(Svg + "image"));
        Assert.Same(layer, image.Parent);
        // Two tiles reach the artboard of 200 x 100, and the picture is cut to it.
        Assert.Equal(("0", "0", "200", "100"), (image.Attribute("x")!.Value, image.Attribute("y")!.Value, image.Attribute("width")!.Value, image.Attribute("height")!.Value));
        var data = image.Attribute(Xlink + "href")!.Value;
        using var bitmap = SKBitmap.Decode(Convert.FromBase64String(data[(data.IndexOf(',') + 1)..]));
        Assert.Equal((200, 100), (bitmap.Width, bitmap.Height));
        Assert.Equal(255, bitmap.GetPixel(199, 99).Alpha);
    }

    [Fact]
    public void ToUtf8_HiddenOrEmptySketch_WritesNoPicture()
    {
        Assert.Empty(Export(Build(Sketch(0) with { IsVisible = false }), includeSketches: true).Descendants(Svg + "image"));
        Assert.Empty(Export(Build(Sketch()), includeSketches: true).Descendants(Svg + "image"));
        Assert.Empty(Export(Build(Sketch(5)), includeSketches: true).Descendants(Svg + "image"));
    }
}
