using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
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

        properties.UseFilledModeCommand.Execute(null);
        properties.BrushWidth.Text = "40";
        properties.BrushWidth.Commit();
        properties.BrushSmoothing.Text = "80";
        properties.BrushSmoothing.Commit();
        properties.TaperEnds = false;
        properties.UsePressure = false;

        Assert.True(properties.IsFilledMode);
        Assert.Equal((40, 80, false, false), (state.Brush.Width, state.Brush.Smoothing, state.Brush.TaperEnds, state.Brush.UsePressure));
        Assert.Same(document, state.Document);
    }

    [Fact]
    public void LineWidth_Edited_SetsTheStrokeWidthOfTheNextLine()
    {
        var (state, properties) = Create();

        properties.LineWidth.Text = "6";
        properties.LineWidth.Commit();

        Assert.True(properties.IsLineMode);
        Assert.Equal(6, state.DefaultAppearance.StrokeWidth);
    }

    [Theory]
    [InlineData((int)BrushModeType.Filled, 10, 1)]
    [InlineData((int)BrushModeType.Line, 8, 2)]
    public void StepBrushWidth_ChangesTheWidthOfTheMode(int mode, double filled, double line)
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Brush };
        state.Brush.Mode = (BrushModeType)mode;
        var canvas = new CanvasAreaViewModel(state);

        Assert.True(canvas.StepBrushWidth(wider: true));
        if (state.Brush.Mode == BrushModeType.Filled)
        {
            canvas.StepBrushWidth(wider: true);
        }

        Assert.Equal((filled, line), (state.Brush.Width, state.DefaultAppearance.StrokeWidth));
    }

    [Fact]
    public void StepBrushWidth_OtherTool_DoesNothing()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Pen };

        Assert.False(new CanvasAreaViewModel(state).StepBrushWidth(wider: true));
        Assert.Equal(8, state.Brush.Width);
    }
}
