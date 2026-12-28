using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Cutting;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CutInteractionTests
{
    private readonly EditorState _state;
    private readonly CanvasInteraction _interaction;

    public CutInteractionTests()
    {
        var document = Document.Create("Layer 1");
        _state = new EditorState(document.AddShapes(document.Layers[0].Id, [Box(0), Box(200)]));
        _interaction = new CanvasInteraction(_state);
    }

    private static RectangleShape Box(double y) =>
        new() { X = 0, Y = y, Width = 100, Height = 100, Appearance = Appearance.Default };

    private Shape[] Shapes => [.. _state.Document.Layers[0].Shapes];

    private void Drag(Tool tool, (double X, double Y) from, (double X, double Y) to)
    {
        _state.ActiveTool = tool;
        _interaction.PointerPressed(from.X, from.Y);
        _interaction.PointerMoved(to.X, to.Y);
        _interaction.PointerReleased(to.X, to.Y);
    }

    [Theory]
    [InlineData(nameof(Tool.Eraser))]
    [InlineData(nameof(Tool.Knife))]
    public void Drag_AcrossBothShapes_CutsThemAsOneStep(string tool)
    {
        Drag(System.Enum.Parse<Tool>(tool), (50, -50), (50, 350));

        Assert.Equal(4, Shapes.Length);
        Assert.Empty(_state.SelectedShapeIds);
        _state.Undo();
        Assert.Equal(2, Shapes.Length);
    }

    [Fact]
    public void Drag_WithASelection_SelectsThePieces()
    {
        _state.Select(Shapes[1].Id);

        Drag(Tool.Knife, (50, -50), (50, 350));

        Assert.Equal(3, Shapes.Length);
        Assert.Equal(2, _state.SelectedShapeIds.Length);
    }

    [Fact]
    public void Drag_BeforeTheRelease_ShowsTheTrailAndChangesNothing()
    {
        var before = _state.Document;
        _state.ActiveTool = Tool.Eraser;

        _interaction.PointerPressed(50, -50);
        _interaction.PointerMoved(50, 50);

        Assert.Equal(2, _state.CutTrail!.Points.Count);
        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Abort_DuringADrag_LeavesNoTrace()
    {
        var before = _state.Document;
        _state.ActiveTool = Tool.Knife;
        _interaction.PointerPressed(50, -50);
        _interaction.PointerMoved(50, 350);

        _interaction.Abort();

        Assert.Null(_state.CutTrail);
        Assert.Same(before, _state.Document);
    }

    [Fact]
    public void Scissors_ClickOnAnOutline_OpensIt()
    {
        Drag(Tool.Scissors, (50, 0), (50, 0));

        Assert.False(Assert.IsType<PathShape>(Shapes[0]).SubPaths[0].IsClosed);
    }

    [Fact]
    public void Drag_OverText_ReportsItOnce()
    {
        _state.Edit(HistoryStepType.CreateText, document => document.AddShapes(
            document.Layers[0].Id, [new TextShape { X = 0, Y = 400, Width = 100, Height = 20, Text = "Hi" }]));
        var reports = new List<IReadOnlyList<CutSkippedType>>();
        _state.CutSkipped += (_, types) => reports.Add(types);

        Drag(Tool.Eraser, (50, 390), (50, 430));

        Assert.Equal(CutSkippedType.Text, Assert.Single(Assert.Single(reports)));
    }

    [Fact]
    public async Task Cut_LargeDrawingChangedMeanwhile_IsDropped()
    {
        var work = new TaskCompletionSource<CutResult>();
        _state.CutBackgroundNodeLimit = 0;
        _state.CutInBackground = _ => work.Task;

        Drag(Tool.Eraser, (50, -50), (50, 350));
        _state.Edit(HistoryStepType.DeleteShape, document => document.RemoveShapes(new HashSet<System.Guid> { Shapes[0].Id }));
        var changed = _state.Document;
        work.SetResult(new CutResult(Document.Create("other"), [], []));
        await _interaction.LastCut;

        Assert.Same(changed, _state.Document);
    }

    [Fact]
    public void ViewModel_EraserPointer_IsARingOfTheEraserSizeAndTheKeysChangeIt()
    {
        var canvas = new CanvasAreaViewModel(_state);
        _state.ActiveTool = Tool.Eraser;
        canvas.PointerHover(10, 10);

        Assert.Equal(CutPreferences.DefaultWidth, canvas.BrushRing!.Value.Diameter);
        Assert.True(canvas.StepBrushWidth(wider: true));
        Assert.True(canvas.BrushRing!.Value.Diameter > CutPreferences.DefaultWidth);
    }

    [Fact]
    public void EraserEnd_OnAVectorLayer_ErasesAndKeepsTheTool()
    {
        _state.ActiveTool = Tool.Select;

        _interaction.PointerPressed(50, -50, isEraser: true);
        _interaction.PointerMoved(50, 150);
        _interaction.PointerReleased(50, 150);

        Assert.Equal(3, Shapes.Length);
        Assert.Equal(Tool.Select, _state.ActiveTool);
    }

    [Fact]
    public void EraserEnd_OnASketchLayer_ErasesPixels()
    {
        new LayerEditor(_state, FakeLocalizer.Create()).AddSketch();
        _state.ActiveTool = Tool.Pencil;
        _interaction.PointerPressed(50, 50);
        _interaction.PointerReleased(50, 50);
        var painted = _state.Document.Layers[0].Sketch!.Raster;

        _interaction.PointerPressed(50, 50, isEraser: true);
        _interaction.PointerReleased(50, 50);

        Assert.NotSame(painted, _state.Document.Layers[0].Sketch!.Raster);
        Assert.Equal(HistoryStepType.EraseSketch, _state.History.Steps[^1]);
        Assert.Equal(Tool.Pencil, _state.ActiveTool);
    }

    [Fact]
    public void ViewModel_EraserEndHovering_ShowsTheEraserRing()
    {
        var canvas = new CanvasAreaViewModel(_state);
        _state.ActiveTool = Tool.Select;

        canvas.PointerHover(10, 10, InputPointerType.Pen, isEraser: true);

        Assert.Equal(CutPreferences.DefaultWidth, canvas.BrushRing!.Value.Diameter);
        canvas.PointerHover(10, 10, InputPointerType.Pen);
        Assert.Null(canvas.BrushRing);
    }

    [Fact]
    public void KnifeGap_DragShowsAStripAndTheReleaseCutsIt()
    {
        _state.Cut.KnifeGap = 10;
        _state.ActiveTool = Tool.Knife;

        _interaction.PointerPressed(50, -50);
        _interaction.PointerMoved(50, 350);
        var trail = _state.CutTrail!;
        _interaction.PointerReleased(50, 350);

        Assert.True(trail.IsStrip);
        Assert.Equal(10, trail.Width);
        Assert.Equal(4, Shapes.Length);
        Assert.All(Shapes, shape => Assert.Equal(45, shape.Width, 1));
    }

    [Fact]
    public void KnifeGap_WithShift_ShowsAndCutsAStraightStrip()
    {
        _state.Cut.KnifeGap = 10;
        _state.ActiveTool = Tool.Knife;

        _interaction.PointerPressed(50, -50, shift: true);
        _interaction.PointerMoved(53, 350, shift: true);
        var trail = _state.CutTrail!;
        _interaction.PointerReleased(53, 350, shift: true);

        Assert.Equal(2, trail.Points.Count);
        Assert.True(trail.IsStrip);
        Assert.All(Shapes, shape => Assert.Equal(45, shape.Width, 1));
    }

    [Fact]
    public void KnifeGap_Keys_GoFromNoneAndBack()
    {
        _state.ActiveTool = Tool.Knife;
        var canvas = new CanvasAreaViewModel(_state);

        canvas.StepBrushWidth(wider: true);
        Assert.Equal(1, _state.Cut.KnifeGap);
        canvas.StepBrushWidth(wider: false);

        Assert.Equal(0, _state.Cut.KnifeGap);
    }
}
