using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class PropertiesViewModelBrushTests
{
    private static (EditorState State, PropertiesViewModel Properties) Create(Tool tool = Tool.Brush)
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = tool };
        return (state, new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create()));
    }

    [Theory]
    [InlineData((int)Tool.Brush, true)]
    [InlineData((int)Tool.Pen, false)]
    public void ShowBrush_FollowsTheTool(int tool, bool expected) => Assert.Equal(expected, Create((Tool)tool).Properties.ShowBrush);

    [Fact]
    public void Fields_Edited_ChangeTheSettingsAndNotTheDocument()
    {
        var (state, properties) = Create();
        var document = state.Document;

        properties.BrushWidth.Text = "40";
        properties.BrushWidth.Commit();
        properties.BrushSmoothing.Text = "80";
        properties.BrushSmoothing.Commit();
        properties.TaperEnds = false;
        properties.UsePressure = false;

        Assert.Equal((40, 80, false, false), (state.Brush.Width, state.Brush.Smoothing, state.Brush.TaperEnds, state.Brush.UsePressure));
        Assert.Same(document, state.Document);
    }

    [Fact]
    public void StepBrushWidth_ChangesTheBrushWidthOnly()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };

        Assert.True(new CanvasAreaViewModel(state).StepBrushWidth(wider: true));

        Assert.Equal((9, Appearance.Default.StrokeWidth), (state.Brush.Width, state.DefaultAppearance.StrokeWidth));
    }

    [Fact]
    public void StepBrushWidth_OtherTool_DoesNothing()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Pen };

        Assert.False(new CanvasAreaViewModel(state).StepBrushWidth(wider: true));
        Assert.Equal(8, state.Brush.Width);
    }
}
