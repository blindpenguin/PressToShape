using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.Core.Tests;

public class SketchLayerOperationTests
{
    private static ImageShape Reference(string name) =>
        new() { Name = name, Width = 40, Height = 30, Picture = PictureData.TryCreate(Images.TestPictures.Png(40, 30))! };

    // A sketch layer with one half transparent pixel block in the tile at this column.
    private static Layer Sketch(string name, int column, ImageShape? reference = null)
    {
        var pixels = new byte[SketchTile.ByteCount];
        pixels[3] = 255;
        var raster = SketchRaster.ForArtboard(800, 600)
            .With([new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(column, 0), new SketchTile(pixels))]);
        return new Layer { Name = name, Sketch = new SketchContent { Raster = raster, Reference = reference } };
    }

    private static Layer Shapes(string name) => new() { Name = name, Shapes = [new RectangleShape { Width = 1, Height = 1 }] };

    private static Document Build(params Layer[] layers)
    {
        var document = Document.Create("first");
        var first = document.Layers[0].Id;
        foreach (var layer in layers)
        {
            document = document.AddLayer(layer);
        }

        return document.RemoveLayer(first);
    }

    [Fact]
    public void Duplicate_SketchLayer_CopiesPixelsAndReference()
    {
        var document = Build(Sketch("s", 0, Reference("r")));

        var copy = document.DuplicateLayer(document.Layers[0].Id, Guid.NewGuid(), "copy", Guid.NewGuid).Layers[1];

        Assert.Same(document.Layers[0].Sketch, copy.Sketch);
    }

    [Fact]
    public void MergeDown_SketchIntoShapes_IsRefused()
    {
        var document = Build(Shapes("v"), Sketch("s", 0));

        Assert.Throws<InvalidOperationException>(() => document.MergeLayerDown(document.Layers[1].Id));
    }

    [Fact]
    public void MergeDown_TwoSketches_JoinsThePixelsAndKeepsTheOnlyReference()
    {
        var document = Build(Sketch("low", 0), Sketch("up", 1, Reference("r")) with { Opacity = 0.5 });

        var merged = Assert.Single(document.MergeLayerDown(document.Layers[1].Id).Layers);

        Assert.Equal("low", merged.Name);
        Assert.Equal(1, merged.Opacity);
        Assert.Equal("r", merged.Sketch!.Reference!.Name);
        Assert.Equal(255, merged.Sketch.Raster.Tiles[new TilePosition(0, 0)].Pixels[3]);
        Assert.Equal(128, merged.Sketch.Raster.Tiles[new TilePosition(1, 0)].Pixels[3]);
    }

    [Fact]
    public void MergeDown_TwoReferences_NeedsAChoice()
    {
        var document = Build(Sketch("low", 0, Reference("a")), Sketch("up", 1, Reference("b")));
        var upper = document.Layers[1].Id;

        Assert.Throws<InvalidOperationException>(() => document.MergeLayerDown(upper));
        Assert.Equal("b", document.MergeLayerDown(upper, upper).Layers[0].Sketch!.Reference!.Name);
        Assert.Equal("a", document.MergeLayerDown(upper, document.Layers[0].Id).Layers[0].Sketch!.Reference!.Name);
    }

    [Fact]
    public void MergeVisible_RunsEndWhereTheTypeChanges()
    {
        var document = Build(Sketch("s1", 0), Sketch("s2", 1), Shapes("v1"), Shapes("v2"), Sketch("s3", 0), Shapes("v3"));

        var runs = document.MergeableLayerRuns();
        var merged = document.MergeVisibleLayers();

        Assert.Equal([["s1", "s2"], ["v1", "v2"]], runs.Select(run => run.Select(layer => layer.Name).ToArray()));
        Assert.Equal(["s1", "v1", "s3", "v3"], merged.Layers.Select(layer => layer.Name));
        Assert.Equal(2, merged.Layers[0].Sketch!.Raster.Tiles.Count);
        Assert.Equal(2, merged.Layers[1].Shapes.Length);
    }

    [Fact]
    public void MergeVisible_TwoRunsWithReferences_TakesTheChosenOfEach()
    {
        var document = Build(
            Sketch("a", 0, Reference("a")), Sketch("b", 1, Reference("b")), Shapes("v"), Sketch("c", 0, Reference("c")), Sketch("d", 1, Reference("d")));
        var chosen = new HashSet<Guid> { document.Layers[1].Id, document.Layers[3].Id };

        var merged = document.MergeVisibleLayers(chosen);

        Assert.Equal(["b", "c"], merged.Layers.Where(layer => layer.Sketch is not null).Select(layer => layer.Sketch!.Reference!.Name));
    }
}
