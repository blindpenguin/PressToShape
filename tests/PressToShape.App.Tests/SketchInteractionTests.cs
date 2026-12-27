using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Sketching;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchInteractionTests
{
    private readonly EditorState _state = new(Document.Create("Layer 1"));
    private readonly CanvasInteraction _interaction;

    public SketchInteractionTests()
    {
        _interaction = new CanvasInteraction(_state);
        new LayerEditor(_state, FakeLocalizer.Create()).AddSketch();
    }

    private Layer Sketch => _state.Document.Layers[0];

    private SketchRaster Raster => Sketch.Sketch!.Raster;

    private void Stroke(double? pressure = null)
    {
        _interaction.PointerPressed(20, 20, pressure: pressure);
        _interaction.PointerMoved(60, 20, pressure: pressure);
        _interaction.PointerReleased(100, 20);
    }

    private int Alpha()
    {
        var total = 0;
        foreach (var tile in Raster.Tiles.Values)
        {
            var pixels = tile.Pixels;
            for (var i = 3; i < pixels.Length; i += 4)
            {
                total += pixels[i];
            }
        }

        return total;
    }

    [Fact]
    public void Pencil_PressMoveRelease_RecordsOneStep()
    {
        Stroke();

        Assert.NotEmpty(Raster.Tiles);
        Assert.Null(_state.SketchPreview);
        Assert.False(_state.IsDragInProgress);
        Assert.Equal([HistoryStepType.AddLayer, HistoryStepType.DrawSketch], _state.History.Steps);
    }

    [Fact]
    public void Pencil_WhileDrawing_ShowsThePixelsWithoutChangingTheDocument()
    {
        var before = _state.Document;

        _interaction.PointerPressed(20, 20);
        _interaction.PointerMoved(60, 20);

        Assert.Same(before, _state.Document);
        Assert.Equal(Sketch.Id, _state.SketchPreview!.LayerId);
        Assert.NotEmpty(_state.SketchPreview.Raster.Tiles);
    }

    [Fact]
    public void Pencil_WithoutAPen_DrawsAtMediumPressure()
    {
        Stroke();
        var mouse = Alpha();
        _state.Undo();

        Stroke(pressure: 0.5);

        Assert.Equal(mouse, Alpha());
    }

    [Fact]
    public void Eraser_OverALine_RemovesIt_AsOneStep()
    {
        Stroke();
        _state.ActiveTool = Tool.SketchEraser;

        Stroke();

        Assert.Equal(0, Alpha());
        Assert.Equal(HistoryStepType.EraseSketch, _state.History.Steps[^1]);
    }

    [Fact]
    public void Eraser_OnAnEmptySketch_RecordsNothing()
    {
        _state.ActiveTool = Tool.SketchEraser;

        Stroke();

        Assert.Equal([HistoryStepType.AddLayer], _state.History.Steps);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void Pencil_OnAHiddenOrLockedLayer_DoesNothing(bool visible, bool locked)
    {
        _state.UpdateLayer(Sketch.Id, layer => layer with { IsVisible = visible, IsLocked = locked }, HistoryStepType.ChangeLayerOpacity);
        var before = _state.Document;

        Stroke();

        Assert.Same(before, _state.Document);
        Assert.False(_state.IsDragInProgress);
    }

    [Fact]
    public void Abort_DuringAStroke_LeavesNoTrace()
    {
        var before = _state.Document;
        _interaction.PointerPressed(20, 20);
        _interaction.PointerMoved(60, 20);

        _interaction.Abort();

        Assert.Same(before, _state.Document);
        Assert.Null(_state.SketchPreview);
        Assert.False(_state.IsDragInProgress);
    }
}
