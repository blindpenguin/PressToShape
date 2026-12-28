using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Controls;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using SkiaSharp;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchRenderTests
{
    // Opaque red tiles at these places.
    private static SketchRaster Red(params (int X, int Y)[] places)
    {
        var pixels = new byte[SketchTile.ByteCount];
        for (var i = 0; i < pixels.Length; i += 4)
        {
            (pixels[i], pixels[i + 3]) = (255, 255);
        }

        return SketchRaster.ForArtboard(400, 300).With(
            places.Select(place => new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(place.X, place.Y), new SketchTile(pixels))));
    }

    private static Document Build(Layer sketch) => Document.Create("Below")
        .AddLayer(sketch)
        .AddLayer(new Layer { Name = "Above", Shapes = [new RectangleShape { Width = 5, Height = 5 }] });

    private static Layer Sketch(double opacity = 1, ImageShape? reference = null) =>
        new() { Name = "Sketch", Opacity = opacity, Sketch = new SketchContent { Raster = Red((0, 0)), Reference = reference } };

    private static ImageShape Reference() =>
        new() { Width = 40, Height = 30, Picture = PictureData.TryCreate(Png())! };

    private static byte[] Png()
    {
        using var bitmap = new SKBitmap(40, 30);
        bitmap.Erase(SKColors.Blue);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    [Fact]
    public void Build_SketchLayer_LiesInItsPlaceAndFades()
    {
        var shapes = CanvasScene.Build(Build(Sketch(0.5, Reference())), 200, 10, 20);

        Assert.Equal([ScreenShapeType.Image, ScreenShapeType.Sketch, ScreenShapeType.Rectangle], shapes.Select(shape => shape.Type));
        Assert.All(shapes.Take(2), shape => Assert.Equal(0.5, shape.DocumentLayer!.Opacity));
        var sketch = shapes[1].Sketch!;
        Assert.Equal((10, 20, 2), (sketch.X, sketch.Y, sketch.Scale));
    }

    [Theory]
    [InlineData((int)SketchParts.None, 1)]
    [InlineData((int)SketchParts.Drawing, 2)]
    [InlineData((int)SketchParts.All, 3)]
    public void Build_SketchParts_LeaveOutWhatIsNotAskedFor(int parts, int expected) =>
        Assert.Equal(expected, CanvasScene.Build(Build(Sketch(reference: Reference())), 100, 0, 0, sketches: (SketchParts)parts).Count);

    [Fact]
    public void Build_HiddenSketchLayer_IsLeftOut() =>
        Assert.Single(CanvasScene.Build(Build(Sketch() with { IsVisible = false }), 100, 0, 0));

    [Fact]
    public void Paint_Tiles_MeetWithoutASeamAndAreCutToTheArtboard()
    {
        var sketch = new ScreenSketch(Red((0, 0), (1, 0)), 0, 0, 0.73, 0, 0, 150, 60);
        using var bitmap = new SKBitmap(new SKImageInfo(200, 100, SKColorType.Rgba8888, SKAlphaType.Premul));
        bitmap.Erase(SKColors.Transparent);
        using (var canvas = new SKCanvas(bitmap))
        {
            SketchRenderer.Paint(canvas, sketch, 1);
        }

        Assert.All(Enumerable.Range(0, 150), x => Assert.Equal(255, bitmap.GetPixel(x, 30).Alpha));
        Assert.Equal(0, bitmap.GetPixel(150, 30).Alpha);
        Assert.Equal(0, bitmap.GetPixel(30, 60).Alpha);
    }

    [Fact]
    public void Keep_TilesNoLongerShown_LosesTheirImages()
    {
        var images = new SketchImages();
        var before = Red((0, 0), (1, 0));
        var after = before.With([new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(1, 0), null)]);
        using var bitmap = new SKBitmap(new SKImageInfo(300, 200, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(bitmap);
        images.Keep([before]);
        SketchRenderer.Paint(canvas, new ScreenSketch(before, 0, 0, 1, 0, 0, 300, 200), 1, images);
        Assert.Equal(2, images.Count);

        images.Keep([after]);
        Assert.Equal(1, images.Count);

        images.Keep([]);
        Assert.Equal(0, images.Count);
    }

    [Fact]
    public void Paint_WithOpacity_Fades()
    {
        using var bitmap = new SKBitmap(new SKImageInfo(10, 10, SKColorType.Rgba8888, SKAlphaType.Premul));
        bitmap.Erase(SKColors.Transparent);
        using (var canvas = new SKCanvas(bitmap))
        {
            SketchRenderer.Paint(canvas, new ScreenSketch(Red((0, 0)), 0, 0, 1, 0, 0, 10, 10), 0.5);
        }

        Assert.InRange(bitmap.GetPixel(5, 5).Alpha, (byte)127, (byte)128);
    }
}
