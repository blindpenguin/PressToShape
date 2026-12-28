using System.Collections.Generic;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasAreaViewModelBrushTests
{
    private static (EditorState State, CanvasAreaViewModel Canvas) Create()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        return (state, new CanvasAreaViewModel(state) { ViewportWidth = 800, ViewportHeight = 600 });
    }

    [Fact]
    public void PointerHover_WideBrush_ShowsARingInsteadOfThePointer()
    {
        var (state, canvas) = Create();
        state.Brush.Width = 20;
        state.ZoomPercent = 200;

        canvas.PointerHover(100, 120);

        Assert.Equal(new ScreenBrushRing(100, 120, 40), canvas.BrushRing);
        Assert.Equal(CanvasCursorType.Hidden, canvas.CursorType);
    }

    [Fact]
    public void PointerHover_ThinLine_ShowsTheCrosshair()
    {
        var (state, canvas) = Create();
        state.Brush.Width = 2;

        canvas.PointerHover(100, 120);

        Assert.Null(canvas.BrushRing);
        Assert.Equal(CanvasCursorType.Crosshair, canvas.CursorType);
    }

    [Fact]
    public void PointerLeft_HidesTheRing()
    {
        var (_, canvas) = Create();
        canvas.PointerHover(100, 120);

        canvas.PointerLeft();

        Assert.Null(canvas.BrushRing);
    }

    [Fact]
    public void TouchDrag_ShowsTheStrokeButNoRing()
    {
        var (_, canvas) = Create();

        canvas.TouchPressed(1, 100, 100);
        canvas.TouchMoved(1, 200, 100);

        Assert.NotNull(canvas.BrushStroke);
        Assert.Null(canvas.BrushRing);
    }

    [Fact]
    public void BrushMoved_WhileDrawing_RaisesOnlyThePositionTheRingAndTheStroke()
    {
        var (_, canvas) = Create();
        canvas.PointerPressed(100, 100);
        canvas.BrushMoved([(150, 100, null)]);
        var raised = new List<string?>();
        canvas.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        canvas.BrushMoved([(160, 100, null), (180, 110, null), (200, 120, null)]);

        Assert.Equal([nameof(canvas.PressPosition), nameof(canvas.BrushRing), nameof(canvas.BrushStroke)], raised);
    }

    [Fact]
    public void BrushEnds_WithALine_MarksBothEndsAndTheOneNearThePointer()
    {
        var (state, canvas) = Create();
        var line = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(300, 100)]);
        state.Edit(HistoryStepType.DrawBrush, document => document.AddShape(state.ActiveLayerId, line));
        var without = canvas.BrushEnds;

        state.SelectOnly(line.Id);
        var far = canvas.BrushEnds!.Value;
        var (x, y) = far.End;
        canvas.PointerHover(x + 5, y);

        Assert.Null(without);
        Assert.Equal(-1, far.Near);
        Assert.Equal(1, canvas.BrushEnds!.Value.Near);
        state.Brush.ExtendStrokes = false;
        Assert.Null(canvas.BrushEnds);
    }
}
