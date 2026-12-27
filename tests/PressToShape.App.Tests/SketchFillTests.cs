using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchFillTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1").ResizeArtboard(200, 100, 0, 0));
    private readonly CanvasInteraction _interaction;

    public SketchFillTests()
    {
        _interaction = new CanvasInteraction(_state);
        new LayerEditor(_state, FakeLocalizer.Create()).AddSketch();
        _state.ActiveTool = Tool.Fill;
    }

    private Layer Sketch => _state.Document.Layers[0];

    private void Tap(double x, double y)
    {
        _interaction.PointerPressed(x, y);
        _interaction.PointerReleased(x, y);
    }

    [Fact]
    public void Tap_FillsTheAreaAndRecordsOneStep()
    {
        Tap(50, 50);

        var tile = Sketch.Sketch!.Raster.Tiles.Values.First();
        Assert.Equal(255, tile.Pixels[3]);
        Assert.Equal([HistoryStepType.AddLayer, HistoryStepType.FillSketch], _state.History.Steps);
        Assert.False(_state.IsDragInProgress);
    }

    [Fact]
    public void Undo_AfterAFill_EmptiesTheSketchAgain()
    {
        Tap(50, 50);

        _state.Undo();

        Assert.Empty(Sketch.Sketch!.Raster.Tiles);
    }

    [Fact]
    public void Tap_OutsideTheArtboard_DoesNothing()
    {
        Tap(500, 50);

        Assert.Equal([HistoryStepType.AddLayer], _state.History.Steps);
    }

    [Fact]
    public void Tap_OnALockedLayer_DoesNothing()
    {
        _state.UpdateLayer(Sketch.Id, layer => layer with { IsLocked = true }, HistoryStepType.ChangeLayerOpacity);
        var before = _state.Document;

        Tap(50, 50);

        Assert.Same(before, _state.Document);
        Assert.False(_state.IsDragInProgress);
    }

    [Fact]
    public void Abort_BeforeTheRelease_DoesNotFill()
    {
        var before = _state.Document;
        _interaction.PointerPressed(50, 50);

        _interaction.Abort();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Tap_OnAnArtboardTooLargeToFill_ReportsItAndChangesNothing()
    {
        _state.Edit(HistoryStepType.ChangeArtboardSize, document => document.ResizeArtboard(20000, 20000, 0.5, 0.5));
        var before = _state.Document;
        var reported = 0;
        _state.FillFailed += (_, _) => reported++;

        Tap(50, 50);

        Assert.Same(before, _state.Document);
        Assert.Equal(1, reported);
    }
}
