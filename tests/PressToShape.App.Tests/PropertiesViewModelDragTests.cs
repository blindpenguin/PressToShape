using System;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class PropertiesViewModelDragTests
{
    private static (EditorState State, PropertiesViewModel Properties, Guid Line) Create(Tool tool = Tool.Select)
    {
        var line = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0)]);
        var document = Document.Create("x");
        var state = new EditorState(document.AddShape(document.Layers[0].Id, line)) { ActiveTool = tool };
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());
        return (state, properties, line.Id);
    }

    private static Appearance Look(EditorState state, Guid id) => state.Document.FindShape(id)!.Shape.Appearance;

    private static void Drag(PropertiesViewModel properties, SliderTargetType target, params double[] values)
    {
        properties.BeginSliderDrag(target);
        foreach (var value in values)
        {
            properties.PreviewSlider(value);
        }

        properties.EndSliderDrag();
    }

    [Fact]
    public void SliderDrag_StrokeWidthWithASelection_IsOneStep()
    {
        var (state, properties, line) = Create();
        state.SelectOnly(line);
        var before = Look(state, line).StrokeWidth;

        Drag(properties, SliderTargetType.StrokeWidth, 5, 9, 12);

        Assert.Equal(12, Look(state, line).StrokeWidth);
        state.Undo();
        Assert.Equal(before, Look(state, line).StrokeWidth);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void SliderDrag_StrokeWidthWithoutASelection_SetsTheDefault()
    {
        var (state, properties, _) = Create();

        Drag(properties, SliderTargetType.StrokeWidth, 7);

        Assert.Equal(7, state.DefaultAppearance.StrokeWidth);
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void SliderDrag_BrushWidthWithASelectedLine_ChangesBothAsOneStep()
    {
        var (state, properties, line) = Create(Tool.Brush);
        state.SelectOnly(line);

        Drag(properties, SliderTargetType.BrushWidth, 20, 30);

        Assert.Equal((30, 30), (state.Brush.Width, Look(state, line).StrokeWidth));
        state.Undo();
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void SliderDrag_BrushSettingsWithoutALine_ChangeOnlyTheBrush()
    {
        var (state, properties, _) = Create(Tool.Brush);

        Drag(properties, SliderTargetType.BrushWidth, 30);
        Drag(properties, SliderTargetType.BrushSmoothing, 70);

        Assert.Equal((30, 70), (state.Brush.Width, state.Brush.Smoothing));
        Assert.False(state.CanUndo);
    }

    [Fact]
    public void BrushColor_WithASelectedLine_ColorsTheLineAndTheNextStroke()
    {
        var (state, properties, line) = Create(Tool.Brush);
        state.SelectOnly(line);
        var red = Color.FromRgb(200, 0, 0);

        properties.BrushColor.BeginEdit();
        properties.BrushColor.Update(red);
        properties.BrushColor.EndEdit();

        Assert.Equal(red, Look(state, line).Stroke);
        Assert.Equal(red, state.DefaultAppearance.Stroke);
        state.Undo();
        Assert.False(state.CanUndo);
    }
}
