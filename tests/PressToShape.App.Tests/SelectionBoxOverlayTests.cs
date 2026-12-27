using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// Every tool that drags a box shows it.
public class SelectionBoxOverlayTests
{
    [Theory]
    [InlineData(Tool.Select)]
    [InlineData(Tool.DirectSelect)]
    [InlineData(Tool.Node)]
    [InlineData(Tool.Text)]
    public void Drag_OnEmptySpace_ShowsTheBoxUntilTheRelease(object tool)
    {
        var state = new EditorState { ActiveTool = (Tool)tool };
        var canvas = new CanvasAreaViewModel(state) { ViewportWidth = 1200, ViewportHeight = 800 };

        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(300, 250);

        Assert.NotNull(canvas.Overlay.SelectionBox);
        canvas.PointerReleased(300, 250);
        Assert.Null(canvas.Overlay.SelectionBox);
    }

    [Theory]
    [InlineData(Tool.Select)]
    [InlineData(Tool.DirectSelect)]
    [InlineData(Tool.Node)]
    [InlineData(Tool.Text)]
    public void Drag_WithASelectedShape_ShowsTheBox(object tool)
    {
        var state = new EditorState { ActiveTool = (Tool)tool };
        var path = PathShape.Create([new DocumentNode(500, 500), new DocumentNode(600, 500), new DocumentNode(550, 600)]);
        state.Edit(HistoryStepType.DrawPath, document => document.AddShape(state.ActiveLayerId, path));
        state.SelectOnly(path.Id);
        var canvas = new CanvasAreaViewModel(state) { ViewportWidth = 1200, ViewportHeight = 800 };

        canvas.PointerPressed(100, 100);
        canvas.PointerMoved(300, 250);

        Assert.NotNull(canvas.Overlay.SelectionBox);
    }
}
