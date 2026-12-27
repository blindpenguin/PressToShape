using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using SkiaSharp;
using Xunit;

namespace PressToShape.Core.Tests;

public class SketchRasterTests
{
    private static SketchTile Tile(byte value)
    {
        var pixels = new byte[SketchTile.ByteCount];
        pixels[3] = value;
        return new SketchTile(pixels);
    }

    private static KeyValuePair<TilePosition, SketchTile?> At(int x, int y, SketchTile? tile) => new(new TilePosition(x, y), tile);

    private static Layer SketchLayer(SketchRaster raster) =>
        new() { Name = "Sketch", Sketch = new SketchContent { Raster = raster } };

    [Fact]
    public void With_OneTile_SharesTheUnchangedTiles()
    {
        var before = SketchRaster.ForArtboard(800, 600).With([At(0, 0, Tile(1)), At(1, 0, Tile(2))]);

        var after = before.With([At(1, 0, Tile(3))]);

        Assert.Same(before.Tiles[new TilePosition(0, 0)], after.Tiles[new TilePosition(0, 0)]);
        Assert.Equal(2, before.Tiles[new TilePosition(1, 0)].Pixels[3]);
        Assert.Equal(3, after.Tiles[new TilePosition(1, 0)].Pixels[3]);
    }

    [Fact]
    public void With_NullOrBlankTile_RemovesIt()
    {
        var raster = SketchRaster.ForArtboard(800, 600).With([At(0, 0, Tile(1)), At(1, 0, Tile(2))]);

        var cleared = raster.With([At(0, 0, null), At(1, 0, Tile(0))]);

        Assert.Empty(cleared.Tiles);
    }

    [Fact]
    public void Tile_CopiesItsPixels()
    {
        var pixels = new byte[SketchTile.ByteCount];
        var tile = new SketchTile(pixels);

        pixels[0] = 9;

        Assert.Equal(0, tile.Pixels[0]);
        Assert.True(tile.IsBlank);
        Assert.Throws<ArgumentException>(() => new SketchTile(new byte[4]));
    }

    [Theory]
    [InlineData(800, 600, 1)]
    [InlineData(4096, 100, 1)]
    [InlineData(100, 8192, 2)]
    public void ForArtboard_LongerSide_IsAtMostMaxSidePixels(double width, double height, double expected) =>
        Assert.Equal(expected, SketchRaster.ForArtboard(width, height).UnitsPerPixel);

    [Fact]
    public void Document_SketchLayerWithShapes_IsRejected()
    {
        var document = Document.Create("Layer").AddLayer(SketchLayer(SketchRaster.ForArtboard(800, 600)));

        Assert.Throws<ArgumentException>(() => document.AddShape(document.Layers[1].Id, new RectangleShape { Width = 1, Height = 1 }));
    }

    [Fact]
    public void ResizeArtboard_MovesPixelsAndReference_WithoutLoss()
    {
        var raster = SketchRaster.ForArtboard(800, 600).With([At(0, 0, Tile(1))]);
        var reference = new ImageShape { Width = 10, Height = 10, X = 5, Y = 6, Picture = PictureData.TryCreate(Images.TestPictures.Png(40, 30))! };
        var document = Document.Create("Layer").AddLayer(new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = raster, Reference = reference } });

        var resized = document.ResizeArtboard(document.ArtboardWidth - 100, document.ArtboardHeight + 50, 1, 1);

        var sketch = resized.Layers[1].Sketch!;
        Assert.Equal((-100, 50), (sketch.Raster.Left, sketch.Raster.Top));
        Assert.Equal(raster.UnitsPerPixel, sketch.Raster.UnitsPerPixel);
        Assert.Same(raster.Tiles.Values.Single(), sketch.Raster.Tiles.Values.Single());
        Assert.Equal((-95, 56), (sketch.Reference!.X, sketch.Reference.Y));
    }

    [Fact]
    public void SkiaSharp_NativeLibrary_Loads()
    {
        using var bitmap = new SKBitmap(new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul));

        Assert.Equal(SketchTile.ByteCount, bitmap.ByteCount);
    }
}
