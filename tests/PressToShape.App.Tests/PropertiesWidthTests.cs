using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class PropertiesWidthTests
{
    private static readonly string[] PointWidthDeleteWidthItems = ["Point width", "Delete width point", "Even width", "Taper both ends", "Taper start", "Taper end", "Swell in middle", "Nib angle", "Nib"];

    private static (EditorState State, PropertiesViewModel Properties) Create(Tool tool, params Shape[] shapes)
    {
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes)) { ActiveTool = tool };
        state.SetSelection(shapes.Select(shape => shape.Id));
        return (state, new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create()));
    }

    private static PathShape Line(params WidthPoint[] widths) =>
        PathShape.Create([new DocumentSubPath([new DocumentNode(0, 100), new DocumentNode(200, 100)]) { Widths = [.. widths] }]);

    private static PathShape Path(EditorState state, Shape shape) => Assert.IsType<PathShape>(state.Document.FindShape(shape.Id)!.Shape);

    [Theory]
    [InlineData((int)Tool.Width, true)]
    [InlineData((int)Tool.Select, true)]
    [InlineData((int)Tool.DirectSelect, true)]
    [InlineData((int)Tool.Node, false)]
    public void ShowWidth_WithALine_FollowsTheTool(int tool, bool expected) =>
        Assert.Equal(expected, Create((Tool)tool, Line()).Properties.ShowWidth);

    [Fact]
    public void ShowWidth_NothingSelected_IsFalse() => Assert.False(Create(Tool.Width).Properties.ShowWidth);

    [Fact]
    public void Preset_SeveralShapes_ChangesThemInOneStep()
    {
        var line = Line();
        var rectangle = new RectangleShape { Width = 100, Height = 100, Appearance = Appearance.Default with { Stroke = null } };
        var (state, properties) = Create(Tool.Select, line, rectangle);

        properties.ApplyWidthPresetCommand.Execute(WidthPresetType.TaperBoth);

        Assert.NotEmpty(Path(state, line).SubPaths[0].Widths);
        Assert.NotEmpty(Path(state, rectangle).SubPaths[0].Widths);
        Assert.NotNull(Path(state, rectangle).Appearance.Stroke);
        Assert.Equal(HistoryStepType.ApplyWidthPreset, state.History.Steps[^1]);
        state.Undo();
        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void Preset_EvenOnARectangle_DoesNothing()
    {
        var rectangle = new RectangleShape { Width = 100, Height = 100 };
        var (state, properties) = Create(Tool.Select, rectangle);

        properties.ApplyWidthPresetCommand.Execute(WidthPresetType.Even);

        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void PointWidth_Typed_SetsTheFactorAsOneStep()
    {
        var line = Line(new WidthPoint(0.5, 2));
        var (state, properties) = Create(Tool.Width, line);
        Assert.False(properties.ShowWidthPoint);
        state.SelectedWidthPoint = new WidthPointRef(line.Id, 0, 0);
        Assert.Equal("200", properties.PointWidth.Text);

        properties.PointWidth.Text = "50";
        properties.PointWidth.Commit();

        Assert.Equal(0.5, Path(state, line).SubPaths[0].Widths[0].Factor);
        Assert.Equal(HistoryStepType.ChangeWidth, state.History.Steps[^1]);

        properties.DeleteWidthPointCommand.Execute(null);

        Assert.Empty(Path(state, line).SubPaths[0].Widths);
        Assert.False(properties.ShowWidthPoint);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void View_ShowsThePresetsAndThePointField(bool touch) => HeadlessUi.Run(() =>
    {
        var line = Line(new WidthPoint(0.5, 2));
        var (state, properties) = Create(Tool.Width, line);
        state.SelectedWidthPoint = new WidthPointRef(line.Id, 0, 0);
        var view = new PropertiesView { DataContext = properties };
        var host = new Border { Child = view };
        if (touch)
        {
            host.Classes.Add("touch");
            TouchSizes.ApplyTo(host);
        }

        var window = new Window { Width = 420, Height = 1400, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        foreach (var name in PointWidthDeleteWidthItems)
        {
            var control = view.GetVisualDescendants().OfType<Control>().FirstOrDefault(c => AutomationProperties.GetName(c) == name);
            Assert.True(control?.IsEffectivelyVisible, name);
        }

        window.Close();
    });
}
