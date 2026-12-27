using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// The tablet draws nodes as squares of 18: the stylus grabs a node anywhere on its square.
public class NodeSquareHitTests
{
    [Theory]
    [InlineData(true, Tool.Node, 8.5, true)]
    [InlineData(true, Tool.DirectSelect, 8.5, true)]
    [InlineData(true, Tool.Node, 11, false)]
    [InlineData(false, Tool.Node, 8.5, false)]
    public void Press_NearTheCornerOfANodeSquare_PicksTheNode(bool tablet, object tool, double offset, bool picks)
    {
        var state = new EditorState { ActiveTool = (Tool)tool };
        var path = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(300, 100), new DocumentNode(200, 250)]);
        state.Edit(HistoryStepType.DrawPath, document => document.AddShape(state.ActiveLayerId, path));
        state.SelectOnly(path.Id);
        var canvas = new CanvasAreaViewModel(state, handleLayout: tablet ? HandleLayout.Touch : HandleLayout.Desktop) { ViewportWidth = 1200, ViewportHeight = 800 };

        canvas.PointerPressed(300 + offset, 100 - offset, inputType: InputPointerType.Pen);
        canvas.PointerReleased(300 + offset, 100 - offset);

        Assert.Equal(picks, state.SelectedNodes.Contains(new NodeRef(path.Id, 1)));
    }
}
