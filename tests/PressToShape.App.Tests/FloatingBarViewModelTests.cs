using System;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class FloatingBarViewModelTests
{
    private sealed record Fixture(EditorState State, FloatingBarViewModel Bar, TabletPanelViewModel Panel, PathShape Line, Shape Box, Shape Text);

    private static Fixture Create(string tool = nameof(Tool.Select))
    {
        var shell = new TestShell();
        var line = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0)]);
        Shape box = new RectangleShape { X = 10, Y = 10, Width = 20, Height = 20 };
        Shape text = new TextShape { X = 50, Y = 50, Width = 40, Height = 20, Text = "a" };
        var layer = shell.State.Document.Layers[0].Id;
        shell.State.ReplaceDocument(shell.State.Document.AddShape(layer, line).AddShape(layer, box).AddShape(layer, text));
        shell.State.ActiveTool = Enum.Parse<Tool>(tool);
        var panel = new TabletPanelViewModel(shell.Inspector, shell.LocalizerForTests);
        var bar = new FloatingBarViewModel(shell.State, shell.Inspector.Properties, panel, new CanvasAreaViewModel(shell.State));
        return new Fixture(shell.State, bar, panel, line, box, text);
    }

    [Theory]
    [InlineData(nameof(Tool.Select), nameof(BarContentType.None))]
    [InlineData(nameof(Tool.Hand), nameof(BarContentType.None))]
    [InlineData(nameof(Tool.Brush), nameof(BarContentType.Brush))]
    [InlineData(nameof(Tool.Text), nameof(BarContentType.Text))]
    [InlineData(nameof(Tool.Rectangle), nameof(BarContentType.NextShape))]
    [InlineData(nameof(Tool.Pen), nameof(BarContentType.NextShape))]
    public void Content_WithNothingSelected_FollowsTheTool(string tool, string content)
    {
        var f = Create(tool);

        Assert.Equal(content, f.Bar.Content.ToString());
        Assert.Equal(content != nameof(BarContentType.None), f.Bar.IsVisible);
    }

    [Fact]
    public void Content_WithASelection_IsItsSettings()
    {
        var f = Create();

        f.State.SelectOnly(f.Box.Id);
        var box = (f.Bar.Content, f.Bar.ShowFill, f.Bar.ShowStroke, f.Bar.ShowOpacity);
        f.State.SelectOnly(f.Text.Id);
        var text = (f.Bar.Content, f.Bar.ShowFill, f.Bar.ShowStroke, f.Bar.ShowOpacity);

        Assert.Equal((BarContentType.Object, true, true, true), box);
        Assert.Equal((BarContentType.Text, true, false, false), text);
    }

    [Theory]
    [InlineData(nameof(Tool.Node))]
    [InlineData(nameof(Tool.DirectSelect))]
    public void Content_WithPickedNodes_OffersTheNodeButtons(string tool)
    {
        var f = Create(tool);
        f.State.SelectOnly(f.Line.Id);
        var withoutNode = f.Bar.Content;

        f.State.SetNodeSelection([new NodeRef(f.Line.Id, 0)]);
        f.Bar.MakeSmoothCommand.Execute(null);

        Assert.Equal(BarContentType.Object, withoutNode);
        Assert.Equal(BarContentType.Node, f.Bar.Content);
        Assert.Equal(NodeType.Smooth, ((PathShape)f.State.Document.FindShape(f.Line.Id)!.Shape).NodeAt(0).Type);
        Assert.False(f.Bar.StraightenCommand.CanExecute(null));
    }

    [Fact]
    public void IsVisible_WhileBusyOrThePropertiesPanelIsOpen_IsFalse()
    {
        var f = Create(nameof(Tool.Brush));

        f.State.IsDragInProgress = true;
        var dragging = f.Bar.IsVisible;
        f.State.IsDragInProgress = false;
        f.Panel.Open(InspectorTab.Properties);
        var properties = f.Bar.IsVisible;
        f.Panel.Open(InspectorTab.Layers);

        Assert.False(dragging);
        Assert.False(properties);
        Assert.True(f.Bar.IsVisible);
    }

    [Theory]
    [InlineData(nameof(Tool.Brush), nameof(PropertiesSection.Brush))]
    [InlineData(nameof(Tool.Rectangle), nameof(PropertiesSection.Appearance))]
    [InlineData(nameof(Tool.Text), nameof(PropertiesSection.Text))]
    public void More_OpensThePanelAtTheSection(string tool, string section)
    {
        var f = Create(tool);

        f.Bar.MoreCommand.Execute(null);

        Assert.Equal(InspectorTab.Properties, f.Panel.OpenTab);
        Assert.Equal(section, f.Bar.Properties.SectionToReveal.ToString());
    }

    [Fact]
    public void SliderValue_WhileDragging_ShowsTheDraggedValueAndKeepsItAfterwards()
    {
        var f = Create(nameof(Tool.Brush));

        f.Bar.BrushWidth.BeginDrag();
        f.Bar.BrushWidth.Preview(40);
        var during = (f.Bar.BrushWidth.SliderValue, f.Bar.BrushWidth.Display);
        f.Bar.BrushWidth.EndDrag();

        Assert.Equal((40, "40 px"), during);
        Assert.Equal((40, "40 px"), (f.Bar.BrushWidth.SliderValue, f.Bar.BrushWidth.Display));
        Assert.Equal(40, f.State.Brush.Width);
    }
}
