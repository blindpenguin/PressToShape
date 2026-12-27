using System.Collections.Generic;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.Core.Tests;

public class DocumentHistoryBudgetTests
{
    private static SketchTile Tile(byte value)
    {
        var pixels = new byte[SketchTile.ByteCount];
        pixels[3] = value;
        return new SketchTile(pixels);
    }

    private static Document Sketch() => Document.Create("Layer")
        .AddLayer(new Layer { Name = "Sketch", Sketch = new SketchContent { Raster = SketchRaster.ForArtboard(800, 600) } });

    // A document in which the tile at this position is new.
    private static Document Draw(Document document, int column, byte value)
    {
        var layer = document.Layers[1];
        var raster = layer.Sketch!.Raster.With([new KeyValuePair<TilePosition, SketchTile?>(new TilePosition(column, 0), Tile(value))]);
        return document.UpdateLayer(layer.Id, l => l with { Sketch = l.Sketch! with { Raster = raster } });
    }

    private static DocumentHistory Drawn(int strokes, long budgetInTiles, bool samePlace = true)
    {
        var history = new DocumentHistory(Sketch(), sketchBudget: budgetInTiles * SketchTile.ByteCount);
        for (var i = 0; i < strokes; i++)
        {
            history.Record(HistoryStepType.AddLayer, Draw(history.Current, samePlace ? 0 : i, (byte)(i + 1)));
        }

        return history;
    }

    [Fact]
    public void Record_OverTheBudget_DropsTheOldestSteps()
    {
        // Every stroke on the same tile keeps one more tile, the latest five strokes fit.
        var history = Drawn(10, budgetInTiles: 5);

        Assert.Equal(4, history.Steps.Count);
        Assert.Equal(4, history.CurrentIndex);
    }

    [Fact]
    public void Record_SharedTiles_CountOnce() => Assert.Equal(5, Drawn(5, budgetInTiles: 5, samePlace: false).Steps.Count);

    [Fact]
    public void Record_OneStepOverTheBudgetAlone_IsKept()
    {
        var history = Drawn(3, budgetInTiles: 0);

        Assert.Single(history.Steps);
        Assert.NotNull(history.Undo());
    }

    [Fact]
    public void Record_WithoutSketches_KeepsAllSteps()
    {
        var history = new DocumentHistory(Document.Create("Layer"), sketchBudget: 0);

        history.Record(HistoryStepType.AddLayer, history.Current.AddLayer(new Layer { Name = "a" }));
        history.Record(HistoryStepType.AddLayer, history.Current.AddLayer(new Layer { Name = "b" }));

        Assert.Equal(2, history.Steps.Count);
    }
}
