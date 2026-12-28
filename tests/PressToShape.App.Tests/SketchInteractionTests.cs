using System;
using System.Linq;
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

    // The rows of the raster that have any paint.
    private int PaintedRows() => Raster.Tiles.SelectMany(tile => Enumerable.Range(0, tile.Value.Pixels.Length / 4)
            .Where(i => tile.Value.Pixels[(i * 4) + 3] > 0)
            .Select(i => (tile.Key.Y * (int)Math.Sqrt(tile.Value.Pixels.Length / 4)) + (i / (int)Math.Sqrt(tile.Value.Pixels.Length / 4))))
        .Distinct()
        .Count();

    private void Bend(bool shift)
    {
        _interaction.PointerPressed(20, 20, shift);
        _interaction.PointerMoved(60, 200, shift);
        _interaction.PointerMoved(300, 24, shift);
    }

    [Fact]
    public void Pencil_WithShift_IsOneLevelLine()
    {
        _state.ActiveTool = Tool.Pencil;
        Bend(shift: false);
        _interaction.PointerReleased(300, 24);
        var freehand = PaintedRows();
        _state.Undo();

        Bend(shift: true);
        _interaction.PointerReleased(300, 24, shift: true);

        Assert.True(PaintedRows() * 4 < freehand);
    }

    [Fact]
    public void SketchEraser_WithShift_ErasesOnlyAlongTheStraightLine()
    {
        _state.ActiveTool = Tool.Pencil;
        _interaction.PointerPressed(20, 200);
        _interaction.PointerMoved(300, 200);
        _interaction.PointerReleased(300, 200);
        var drawn = Alpha();
        _state.ActiveTool = Tool.SketchEraser;

        Bend(shift: true);
        _interaction.PointerReleased(300, 24, shift: true);

        // The freehand path would have crossed the pencil line at the bottom of its bend.
        Assert.Equal(drawn, Alpha());
    }

    [Fact]
    public void Stroke_ShiftReleasedBeforeThePenLifts_BringsTheFreehandStrokeBack()
    {
        _state.ActiveTool = Tool.Pencil;
        Bend(shift: false);
        _interaction.PointerReleased(300, 24);
        var freehand = Alpha();
        _state.Undo();

        _interaction.PointerPressed(20, 20);
        _interaction.PointerMoved(60, 200);
        _interaction.ModifiersChanged(60, 200, shift: true, alt: false, suspendSnap: false, pressure: null);
        _interaction.ModifiersChanged(60, 200, shift: false, alt: false, suspendSnap: false, pressure: null);
        _interaction.PointerMoved(300, 24);
        _interaction.PointerReleased(300, 24);

        Assert.Equal(freehand, Alpha());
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
