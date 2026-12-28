using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class SketchToolColumnTests
{
    private static readonly Tool[] SketchTools = [Tool.Pencil, Tool.SketchEraser, Tool.Fill, Tool.Lasso, Tool.Hand, Tool.Zoom];

    private readonly EditorState _state = new(Document.Create("Layer 1"));
    private readonly LayerEditor _layers;
    private readonly ToolboxViewModel _toolbox;

    public SketchToolColumnTests()
    {
        _layers = new LayerEditor(_state, FakeLocalizer.Create());
        _toolbox = new ToolboxViewModel(_state, FakeLocalizer.Create());
    }

    private void Activate(int index) => _state.ActiveLayerId = _state.Document.Layers[index].Id;

    [Fact]
    public void VisibleTools_FollowTheActiveLayer()
    {
        var shapeTools = _toolbox.VisibleTools.Select(item => item.Definition.Tool).ToList();

        _layers.AddSketch();

        Assert.Equal(SketchTools, _toolbox.VisibleTools.Select(item => item.Definition.Tool));
        Activate(1);
        Assert.Equal(shapeTools, _toolbox.VisibleTools.Select(item => item.Definition.Tool));
        Assert.DoesNotContain(Tool.Pencil, shapeTools);
    }

    [Fact]
    public void ActiveTool_IsRestoredPerLayerType()
    {
        _state.ActiveTool = Tool.Pen;
        _layers.AddSketch();
        Assert.Equal(Tool.Pencil, _state.ActiveTool);
        _state.ActiveTool = Tool.Fill;

        Activate(1);
        Assert.Equal(Tool.Pen, _state.ActiveTool);
        Activate(0);

        Assert.Equal(Tool.Fill, _state.ActiveTool);
    }

    [Fact]
    public void ActiveTool_UndoOfAddSketch_ReturnsTheShapeTool()
    {
        _state.ActiveTool = Tool.Rectangle;
        _layers.AddSketch();

        _state.Undo();

        Assert.Equal(Tool.Rectangle, _state.ActiveTool);
        Assert.False(_state.IsSketchLayerActive);
    }

    [Theory]
    [InlineData('b', "Pencil", "Brush")]
    [InlineData('g', "Fill", "Gradient")]
    [InlineData('l', "Lasso", "Ellipse")]
    public void TrySelectByKey_SharedKey_SelectsTheToolOfTheLayer(char key, string onSketch, string onShapes)
    {
        Assert.True(_toolbox.TrySelectByKey(key));
        Assert.Equal(onShapes, _state.ActiveTool.ToString());

        _layers.AddSketch();

        Assert.True(_toolbox.TrySelectByKey(key));
        Assert.Equal(onSketch, _state.ActiveTool.ToString());
    }

    [Fact]
    public void TrySelectByKey_ToolOfTheOtherLayerType_DoesNothing()
    {
        Assert.False(_toolbox.TrySelectByKey('E'));

        _layers.AddSketch();

        Assert.False(_toolbox.TrySelectByKey('V'));
        Assert.Equal(Tool.Pencil, _state.ActiveTool);
    }

    [Fact]
    public void Selection_WhileASketchLayerIsActive_StaysEmpty()
    {
        _state.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(_state.ActiveLayerId, new RectangleShape { Width = 10, Height = 10 }));
        var editor = new SelectionEditor(_state);
        editor.SelectAll();
        Assert.True(_state.HasSelection);

        _layers.AddSketch();
        Assert.False(_state.HasSelection);
        editor.SelectAll();

        Assert.False(_state.HasSelection);
    }

    [Fact]
    public void TabletColumn_ShowsTheGroupsOfTheActiveLayer()
    {
        var shell = new TestShell(FakeLocalizer.Create());
        var panel = new TabletPanelViewModel(shell.Inspector, shell.LocalizerForTests);
        var colors = new SettingsBarViewModel(shell.State, shell.Inspector.Properties, panel, new CanvasAreaViewModel(shell.State, localizer: FakeLocalizer.Create()));
        var column = new TabletToolColumnViewModel(shell.Toolbox, shell.State, shell.LocalizerForTests, colors);
        var shapeGroups = column.VisibleGroups.Count;

        new LayerEditor(shell.State, shell.LocalizerForTests).AddSketch();

        Assert.Equal(5, column.VisibleGroups.Count);
        Assert.Equal(ToolGroups.All.Count - 4, shapeGroups);
    }
}
