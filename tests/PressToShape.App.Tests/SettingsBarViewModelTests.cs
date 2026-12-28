using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class SettingsBarViewModelTests
{
    private sealed record Fixture(EditorState State, SettingsBarViewModel Bar, TabletPanelViewModel Panel, PathShape Line, Shape Box, Shape Text, CanvasAreaViewModel Canvas, SimplifySession Simplify, RingMenuViewModel Ring);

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
        var simplify = new SimplifySession(shell.State);
        var ring = new RingMenuViewModel(FakeLocalizer.Create())
        {
            Content = _ => [RingSlotDefinition.WithCommand("One", MaterialIconKind.Layers, new RelayCommand(() => { }))],
        };
        var canvas = new CanvasAreaViewModel(shell.State, ring: ring, localizer: FakeLocalizer.Create(), simplify: simplify) { ViewportWidth = 2000, ViewportHeight = 1200 };
        var bar = new SettingsBarViewModel(shell.State, shell.Inspector.Properties, panel, canvas);
        return new Fixture(shell.State, bar, panel, line, box, text, canvas, simplify, ring);
    }

    [Theory]
    [InlineData(nameof(Tool.Select), nameof(BarContentType.None))]
    [InlineData(nameof(Tool.Hand), nameof(BarContentType.None))]
    [InlineData(nameof(Tool.Brush), nameof(BarContentType.Brush))]
    [InlineData(nameof(Tool.Text), nameof(BarContentType.Text))]
    [InlineData(nameof(Tool.Rectangle), nameof(BarContentType.NextShape))]
    [InlineData(nameof(Tool.Pen), nameof(BarContentType.NextShape))]
    [InlineData(nameof(Tool.Eraser), nameof(BarContentType.Eraser))]
    [InlineData(nameof(Tool.Knife), nameof(BarContentType.Knife))]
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
        var box = (f.Bar.Content, f.Bar.ShowStrokeWidth, f.Bar.ShowOpacity);
        f.State.SelectOnly(f.Text.Id);
        var text = (f.Bar.Content, f.Bar.ShowStrokeWidth, f.Bar.ShowOpacity);

        Assert.Equal((BarContentType.Object, true, true), box);
        Assert.Equal((BarContentType.Text, false, false), text);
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
    public void IsVisible_WithAPanelOpenOrDuringADrag_Stays()
    {
        var f = Create(nameof(Tool.Brush));

        foreach (var tab in (InspectorTab[])[InspectorTab.Properties, InspectorTab.Layers, InspectorTab.History])
        {
            f.Panel.Open(tab);
            Assert.True(f.Bar.IsVisible);
        }

        f.State.IsDragInProgress = true;
        Assert.True(f.Bar.IsVisible);
    }

    [Fact]
    public void Content_WhileThePointerIsDown_HoldsAndCatchesUpOnRelease()
    {
        var f = Create();
        f.State.SelectOnly(f.Box.Id);

        // A press on the empty canvas clears the selection at once.
        f.Canvas.PointerPressed(5, 5);
        f.State.ClearSelection();
        var during = (f.Bar.Content, f.Bar.IsVisible);
        f.Canvas.PointerReleased(5, 5);

        Assert.Equal((BarContentType.Object, true), during);
        Assert.Equal((BarContentType.None, false), (f.Bar.Content, f.Bar.IsVisible));
    }

    [Fact]
    public void Content_DuringADrag_HoldsAndCatchesUpAfterwards()
    {
        var f = Create();
        f.State.IsDragInProgress = true;

        f.State.SelectOnly(f.Box.Id);
        var during = f.Bar.IsVisible;
        f.State.IsDragInProgress = false;

        Assert.False(during);
        Assert.True(f.Bar.IsVisible);
    }

    [Fact]
    public async Task IsEnabled_WhileSimplifyingOrTheRingIsOpen_IsFalse()
    {
        var f = Create();
        f.State.SelectOnly(f.Line.Id);

        await f.Simplify.StartAsync();
        var simplifying = (f.Bar.IsVisible, f.Bar.IsEnabled);
        Assert.True(f.Canvas.KeyPressed(CanvasKey.Escape, shift: false));
        f.Ring.Open(RingMenuMode.Selection, 100, 100);
        var ring = (f.Bar.IsVisible, f.Bar.IsEnabled);
        f.Ring.Close();

        Assert.Equal((true, false), simplifying);
        Assert.Equal((true, false), ring);
        Assert.True(f.Bar.IsEnabled);
    }

    [Fact]
    public void IsEnabled_WhileCropping_IsFalse()
    {
        var f = Create();
        var image = new ImageShape { Picture = PictureData.TryCreate(ImageImportTests.Png(200, 100))!, Width = 200, Height = 100 };
        f.State.Edit(HistoryStepType.ImportImage, document => document.AddShapes(f.State.ActiveLayerId, [image]));
        f.State.SelectOnly(image.Id);

        f.State.BeginCrop();
        var cropping = (f.Bar.IsVisible, f.Bar.IsEnabled);
        f.State.CancelCrop();

        Assert.Equal((true, false), cropping);
        Assert.True(f.Bar.IsEnabled);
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

    [Theory]
    [InlineData(nameof(Tool.Select), true, true, false, false)]
    [InlineData(nameof(Tool.Hand), true, true, false, false)]
    [InlineData(nameof(Tool.Rectangle), true, true, false, false)]
    [InlineData(nameof(Tool.Pen), true, true, false, false)]
    [InlineData(nameof(Tool.Brush), false, false, true, false)]
    [InlineData(nameof(Tool.Text), true, false, false, false)]
    [InlineData(nameof(Tool.Pencil), false, false, false, true)]
    [InlineData(nameof(Tool.Fill), false, false, false, true)]
    [InlineData(nameof(Tool.SketchEraser), false, false, false, false)]
    public void ColorButtons_WithNothingSelected_FollowTheTool(string tool, bool fill, bool stroke, bool brush, bool sketch)
    {
        var f = Create(tool);

        Assert.Equal((fill, stroke, brush, sketch), Colors(f.Bar));
    }

    [Fact]
    public void ColorButtons_WithASelection_FollowTheContent()
    {
        var f = Create();

        f.State.SelectOnly(f.Box.Id);
        var box = Colors(f.Bar);
        f.State.SelectOnly(f.Text.Id);
        var text = Colors(f.Bar);

        Assert.Equal((true, true, false, false), box);
        Assert.Equal((true, false, false, false), text);
    }

    [Theory]
    [InlineData(nameof(Tool.Lasso))]
    [InlineData(nameof(Tool.Hand))]
    public void ColorButtons_OnASketchLayer_ShowTheSketchColorWithoutADrawingTool(string tool)
    {
        var f = Create();
        new LayerEditor(f.State, FakeLocalizer.Create()).AddSketch();

        f.State.ActiveTool = Enum.Parse<Tool>(tool);

        Assert.Equal((false, false, false, true), Colors(f.Bar));
    }

    [Fact]
    public void ColorButtons_DuringADrag_HoldStill()
    {
        var f = Create();
        f.State.IsDragInProgress = true;

        f.State.ActiveTool = Tool.Brush;
        var during = Colors(f.Bar);
        f.State.IsDragInProgress = false;

        Assert.Equal((true, true, false, false), during);
        Assert.Equal((false, false, true, false), Colors(f.Bar));
    }

    [Theory]
    [InlineData(nameof(Tool.Pencil), true)]
    [InlineData(nameof(Tool.SketchEraser), true)]
    [InlineData(nameof(Tool.Fill), false)]
    public void IsVisible_WithASketchTool_NeedsASettingBesidesMore(string tool, bool visible)
    {
        var f = Create(tool);

        Assert.Equal(visible, f.Bar.IsVisible);
    }

    private static (bool Fill, bool Stroke, bool Brush, bool Sketch) Colors(SettingsBarViewModel bar) =>
        (bar.ShowFillColor, bar.ShowStrokeColor, bar.ShowBrushColor, bar.ShowSketchColor);

    [Fact]
    public void KnifeGap_SliderAndMore_SetTheGapAndOpenTheKnifeSection()
    {
        var f = Create(nameof(Tool.Knife));

        f.Bar.Properties.BeginSliderDrag(SliderTargetType.KnifeGap);
        f.Bar.Properties.PreviewSlider(24);
        f.Bar.Properties.EndSliderDrag();
        f.Bar.MoreCommand.Execute(null);

        Assert.Equal("24", f.Bar.Properties.KnifeGap.Text);
        Assert.True(f.Bar.ShowKnife);
        Assert.True(f.Bar.Properties.ShowKnife);
        Assert.Equal(PropertiesSection.Knife, f.Bar.Properties.SectionToReveal);
    }
}
