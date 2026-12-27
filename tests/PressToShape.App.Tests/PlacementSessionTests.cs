using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.App.Tests;

public class PlacementSessionTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1").ResizeArtboard(200, 100, 0, 0));
    private readonly CanvasInteraction _interaction;

    // A filled artboard, from which the lasso cuts the square from 10,10 to 50,50.
    public PlacementSessionTests()
    {
        _interaction = new CanvasInteraction(_state);
        new LayerEditor(_state, FakeLocalizer.Create()).AddSketch();
        _state.ActiveTool = Tool.Fill;
        Tap(100, 50);
        _state.ActiveTool = Tool.Lasso;
        _interaction.PointerPressed(10, 10);
        _interaction.PointerMoved(50, 10);
        _interaction.PointerMoved(50, 50);
        _interaction.PointerMoved(10, 50);
        _interaction.PointerReleased(10, 10);
    }

    private SketchRaster Raster => _state.Document.Layers[0].Sketch!.Raster;

    private void Tap(double x, double y)
    {
        _interaction.PointerPressed(x, y);
        _interaction.PointerReleased(x, y);
    }

    private void Drag(double fromX, double fromY, double toX, double toY)
    {
        _interaction.PointerPressed(fromX, fromY);
        _interaction.PointerMoved(toX, toY);
        _interaction.PointerReleased(toX, toY);
    }

    private int Alpha(int x, int y) => Raster.Tiles.TryGetValue(new TilePosition(x / 128, y / 128), out var tile)
        ? tile.Pixels[((y % 128) * 128 + x % 128) * 4 + 3]
        : 0;

    [Fact]
    public void Lasso_LetsThePixelsFloat_WithoutChangingTheDocument()
    {
        var floating = _state.Placement!.Floating;

        Assert.Equal((10, 10, 40, 40), (floating.X, floating.Y, floating.Width, floating.Height));
        Assert.Equal(255, Alpha(30, 30));
    }

    [Fact]
    public void Drag_Inside_MovesIt_AndEnterOfTheBarRecordsOneStep()
    {
        Drag(30, 30, 80, 30);
        Assert.Equal(60, _state.Placement!.Floating.X);

        _state.ConfirmPlacement();

        Assert.Equal(0, Alpha(30, 30));
        Assert.Equal(255, Alpha(80, 30));
        Assert.Equal([HistoryStepType.AddLayer, HistoryStepType.FillSketch, HistoryStepType.MoveSketchSelection], _state.History.Steps);
    }

    [Fact]
    public void Drag_OnACorner_Resizes()
    {
        Drag(50, 50, 90, 90);

        Assert.Equal(80, _state.Placement!.Floating.Width, 3);
    }

    [Theory]
    [InlineData("outside")]
    [InlineData("tool")]
    [InlineData("layer")]
    [InlineData("edit")]
    public void Placement_IsPlaced(string how)
    {
        Drag(30, 30, 80, 30);

        switch (how)
        {
            case "outside":
                Tap(190, 90);
                break;
            case "tool":
                _state.ActiveTool = Tool.Pencil;
                break;
            case "layer":
                _state.ActiveLayerId = _state.Document.Layers[1].Id;
                break;
            default:
                new LayerEditor(_state, FakeLocalizer.Create()).Add();
                break;
        }

        Assert.Null(_state.Placement);
        Assert.Equal(0, Alpha(30, 30));
    }

    [Fact]
    public void Cancel_PutsThePixelsBack()
    {
        var before = _state.Document;
        Drag(30, 30, 80, 30);

        _state.CancelPlacement();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Undo_WhileFloating_OnlyDropsTheSelection()
    {
        var before = _state.Document;
        Drag(30, 30, 80, 30);

        _state.Undo();

        Assert.Null(_state.Placement);
        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void CanUndo_WhileFloating_IsTrueWithoutAnyStep()
    {
        var state = new EditorState(_state.Document);
        var floating = _state.Placement!;

        state.BeginPlacement(floating);

        Assert.True(state.CanUndo);
    }

    [Fact]
    public void Confirm_WithoutAMove_RecordsNothing()
    {
        var before = _state.Document;

        _state.ConfirmPlacement();

        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Delete_RemovesThePixels_AsOneStep()
    {
        _interaction.DeleteSelection();

        Assert.Equal(0, Alpha(30, 30));
        Assert.Equal(HistoryStepType.DeleteSketchSelection, _state.History.Steps[^1]);
    }

    [Fact]
    public void Snapshot_WhileFloating_KeepsThePixels()
    {
        Drag(30, 30, 80, 30);

        var saved = TextEditResult.Snapshot(_state, measurer: null);

        var tiles = saved.Layers.First().Sketch!.Raster.Tiles;
        Assert.Equal(255, tiles[new TilePosition(0, 0)].Pixels[((30 * 128) + 80) * 4 + 3]);
        Assert.NotNull(_state.Placement);
    }
}
