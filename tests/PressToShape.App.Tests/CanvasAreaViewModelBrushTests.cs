using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasAreaViewModelBrushTests
{
    private static (EditorState State, CanvasAreaViewModel Canvas) Create(BrushModeType mode = BrushModeType.Filled)
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        state.Brush.Mode = mode;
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
        var (_, canvas) = Create(BrushModeType.Line);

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

        Assert.NotEmpty(canvas.BrushStroke!.Pieces);
        Assert.Null(canvas.BrushRing);
    }
}
