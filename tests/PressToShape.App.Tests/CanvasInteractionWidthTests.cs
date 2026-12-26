using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasInteractionWidthTests
{
    // A line of 200 along y = 100 with a stroke of 10.
    private static PathShape Line(params WidthPoint[] widths)
    {
        var path = PathShape.Create([new DocumentSubPath([new DocumentNode(0, 100), new DocumentNode(200, 100)]) { Widths = [.. widths] }]);
        return path with { Appearance = Appearance.Default with { StrokeWidth = 10 } };
    }

    private static (EditorState State, CanvasInteraction Interaction) Create(Shape shape, bool select = true)
    {
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [shape])) { ActiveTool = Tool.Width };
        if (select)
        {
            state.Select(shape.Id);
        }

        return (state, new CanvasInteraction(state));
    }

    private static void Drag(CanvasInteraction interaction, double x1, double y1, double x2, double y2)
    {
        interaction.PointerPressed(x1, y1);
        interaction.PointerMoved((x1 + x2) / 2, (y1 + y2) / 2);
        interaction.PointerMoved(x2, y2);
        interaction.PointerReleased(x2, y2);
    }

    private static PathShape Current(EditorState state) => Assert.IsType<PathShape>(state.Document.Layers[0].Shapes.Single());

    private static WidthPoint Point(EditorState state) => Current(state).SubPaths[0].Widths.Single();

    [Fact]
    public void DragFromTheLine_AddsAPointWithTheDraggedWidthAsOneStep()
    {
        var (state, interaction) = Create(Line());

        Drag(interaction, 100, 100, 100, 120);

        // 20 to one side is 40 more in total: 5 times the stroke width.
        Assert.Equal(0.5, Point(state).Position, 3);
        Assert.Equal(5, Point(state).Factor, 3);
        Assert.Equal(new WidthPointRef(Current(state).Id, 0, 0), state.SelectedWidthPoint);
        state.Undo();
        Assert.Empty(Current(state).SubPaths[0].Widths);
        Assert.False(state.History.CanUndo);
    }

    // The panel reads the width of the selected point as soon as the selection changes, so the point has to be there by then.
    [Theory]
    [InlineData(100)]
    [InlineData(180)]
    public void DragFromTheLine_WithThePropertiesPanel_ShowsTheNewPoint(double x)
    {
        var (state, interaction) = Create(x == 100 ? Line() : Line(new WidthPoint(0.25, 2)));
        var properties = new PropertiesViewModel(state, new SelectionEditor(state), FakeLocalizer.Create());

        Drag(interaction, x, 100, x, 120);

        var point = state.SelectedWidthPoint!.Value;
        var factor = Current(state).SubPaths[0].Widths[point.Index].Factor;
        Assert.Equal(factor * 100, double.Parse(properties.PointWidth.Text, System.Globalization.CultureInfo.InvariantCulture), 2);
    }

    [Fact]
    public void ClickOnTheLine_AddsNothing()
    {
        var (state, interaction) = Create(Line(), select: false);

        Drag(interaction, 100, 100, 100, 100);

        Assert.True(state.HasSelection);
        Assert.Empty(Current(state).SubPaths[0].Widths);
        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void DragAHandle_ChangesTheWidthByTheMovement()
    {
        var (state, interaction) = Create(Line(new WidthPoint(0.5, 4)));

        // The handle above the point, 20 from the line, dragged 10 towards it.
        Drag(interaction, 100, 80, 100, 90);

        Assert.Equal(2, Point(state).Factor, 3);
    }

    [Fact]
    public void DragAHandleOfAZeroWidth_GrabsItAtTheMinimumDistance()
    {
        var (state, interaction) = Create(Line(new WidthPoint(0.5, 0)));

        Drag(interaction, 100, 114, 100, 124);

        Assert.Equal(2, Point(state).Factor, 3);
    }

    [Fact]
    public void DragThePoint_MovesItAlongTheLine()
    {
        var (state, interaction) = Create(Line(new WidthPoint(0.5, 2)));

        Drag(interaction, 100, 100, 50, 130);

        Assert.Equal(0.25, Point(state).Position, 3);
        Assert.Equal(2, Point(state).Factor);
    }

    [Fact]
    public void Abort_RestoresTheLine()
    {
        var path = Line();
        var (state, interaction) = Create(path);
        var before = state.Document;
        interaction.PointerPressed(100, 100);
        interaction.PointerMoved(100, 130);

        interaction.Abort();

        Assert.Same(before, state.Document);
        Assert.Null(state.SelectedWidthPoint);
        Assert.False(state.History.CanUndo);
    }

    [Fact]
    public void Delete_RemovesTheSelectedPointAndKeepsTheShape()
    {
        var (state, interaction) = Create(Line(new WidthPoint(0.5, 2)));
        Drag(interaction, 100, 100, 100, 100);

        interaction.DeleteSelection();

        Assert.Empty(Current(state).SubPaths[0].Widths);
        Assert.Null(state.SelectedWidthPoint);
    }

    [Fact]
    public void DragOnARectangleWithoutStroke_ConvertsItAndAddsAStrokeInOneStep()
    {
        var rectangle = new RectangleShape { X = 0, Y = 0, Width = 100, Height = 100, Appearance = Appearance.Default with { Stroke = null, StrokeWidth = 0 } };
        var (state, interaction) = Create(rectangle);

        Drag(interaction, 50, 0, 50, -10);

        var path = Current(state);
        Assert.Single(path.SubPaths[0].Widths);
        Assert.NotNull(path.Appearance.Stroke);
        Assert.Equal(1, path.Appearance.StrokeWidth);
        state.Undo();
        Assert.IsType<RectangleShape>(state.Document.Layers[0].Shapes.Single());
    }
}
