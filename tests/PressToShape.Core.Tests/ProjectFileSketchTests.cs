using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.Core.Tests;

public class ProjectFileSketchTests
{
    private static SketchTile Tile(byte value)
    {
        var pixels = new byte[SketchTile.ByteCount];
        for (var i = 3; i < pixels.Length; i += 4)
        {
            pixels[i] = (byte)(value + i % 7);
        }

        return new SketchTile(pixels);
    }

    private static Document Sketched(ImageShape? reference = null)
    {
        var raster = SketchRaster.Create(-20, 30, 2).With(
        [
            new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(0, 0), Tile(100)),
            new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(-1, 2), Tile(200)),
        ]);
        return Document.Create("Layer")
            .AddLayer(new Layer { Name = "Sketch", Opacity = 0.5, Sketch = new SketchContent { Raster = raster, Reference = reference } });
    }

    // The container with one entry replaced, or removed for null.
    private static byte[] Changed(byte[] file, string prefix, byte[]? content)
    {
        using var source = new ZipArchive(new MemoryStream(file), ZipArchiveMode.Read);
        var target = new MemoryStream();
        using (var archive = new ZipArchive(target, ZipArchiveMode.Create, leaveOpen: true))
        {
            var first = source.Entries.First(entry => entry.FullName.StartsWith(prefix, System.StringComparison.Ordinal));
            foreach (var entry in source.Entries)
            {
                if (entry == first && content is null)
                {
                    continue;
                }

                using var to = archive.CreateEntry(entry.FullName).Open();
                if (entry == first)
                {
                    to.Write(content);
                }
                else
                {
                    using var from = entry.Open();
                    from.CopyTo(to);
                }
            }
        }

        return target.ToArray();
    }

    [Fact]
    public void Write_ThenRead_GivesTheSameSketch()
    {
        var document = Sketched();
        var original = document.Layers[1].Sketch!.Raster;

        var result = ProjectFile.Read(ProjectFile.Write(document));

        Assert.True(result.Succeeded, result.Detail);
        Assert.False(result.SketchDataMissing);
        var layer = result.Document!.Layers[1];
        Assert.Equal(0.5, layer.Opacity);
        var raster = layer.Sketch!.Raster;
        Assert.Equal((-20, 30, 2), (raster.Left, raster.Top, raster.UnitsPerPixel));
        Assert.Equal(original.Tiles.Count, raster.Tiles.Count);
        Assert.All(original.Tiles, pair => Assert.Equal(pair.Value.Pixels.ToArray(), raster.Tiles[pair.Key].Pixels.ToArray()));
    }

    [Fact]
    public void Write_ReadDocumentAgain_GivesTheSameBytes()
    {
        var first = ProjectFile.Write(Sketched());

        Assert.Equal(first, ProjectFile.Write(ProjectFile.Read(first).Document!));
    }

    [Fact]
    public void Write_Reference_IsKeptWithItsPicture()
    {
        var reference = new ImageShape
        {
            X = 5,
            Width = 40,
            Height = 30,
            Picture = PictureData.TryCreate(Images.TestPictures.Png(40, 30))!,
            Appearance = Appearance.Default with { Opacity = 0.3 },
        };

        var read = ProjectFile.Read(ProjectFile.Write(Sketched(reference))).Document!.Layers[1].Sketch!.Reference!;

        Assert.Equal((5, 0.3), (read.X, read.Appearance.Opacity));
        Assert.False(read.Picture.IsMissing);
        Assert.Equal(reference.Picture.Hash, read.Picture.Hash);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Read_LostOrDamagedTile_OpensWithoutItAndSaysSo(bool damaged)
    {
        var file = Changed(ProjectFile.Write(Sketched()), "sketch/", damaged ? [1, 2, 3] : null);

        var result = ProjectFile.Read(file);

        Assert.True(result.Succeeded, result.Detail);
        Assert.True(result.SketchDataMissing);
        Assert.Single(result.Document!.Layers[1].Sketch!.Raster.Tiles);
    }

    [Fact]
    public void Read_TileThatUnpacksToMore_IsDamaged()
    {
        var bomb = new MemoryStream();
        using (var deflate = new DeflateStream(bomb, CompressionLevel.Optimal, leaveOpen: true))
        {
            deflate.Write(new byte[10 * SketchTile.ByteCount]);
        }

        var result = ProjectFile.Read(Changed(ProjectFile.Write(Sketched()), "sketch/", bomb.ToArray()));

        Assert.True(result.SketchDataMissing);
    }

    [Fact]
    public void Read_ScaleBelowOneUnit_IsRefused()
    {
        var document = Document.Create("Layer")
            .AddLayer(new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = SketchRaster.Create(0, 0, 0.001) } });

        Assert.Equal(ProjectFileError.InvalidValue, ProjectFile.Read(ProjectFile.Write(document)).Error);
    }

    [Fact]
    public void Fits_SmallSketch_IsTrue() => Assert.True(ProjectFile.Fits(Sketched()));

    [Fact]
    public void TryWrite_MoreTilesThanAFileMayHold_ReturnsNull()
    {
        // The same tile in every place, so that the test needs little memory.
        var tile = Tile(1);
        var tiles = Enumerable.Range(0, (int)(ProjectFile.MaxSketchBytes / SketchTile.ByteCount) + 1)
            .Select(i => new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(i, 0), tile));
        var document = Document.Create("Layer")
            .AddLayer(new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = SketchRaster.ForArtboard(100, 100).With(tiles) } });

        Assert.Null(ProjectFile.TryWrite(document));
        Assert.False(ProjectFile.Fits(document));
    }
}
