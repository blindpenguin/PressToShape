using System;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CanvasInteractionToolSelectionTests
{
    private static readonly RectangleShape Rectangle = new() { Width = 10, Height = 10 };

    private static readonly PathShape Path = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100)]);

    private static readonly GroupShape Generator = new()
    {
        Children = [new RectangleShape { Width = 10, Height = 10 }],
        Generator = new GeneratorSettings { Layout = GeneratorLayoutType.Circle },
    };

    private static EditorState Select(Shape shape)
    {
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [shape]));
        _ = new CanvasInteraction(state);
        state.Select(shape.Id);
        return state;
    }

    private static Shape Named(string name) => name switch
    {
        "rectangle" => Rectangle,
        "path" => Path,
        "generator" => Generator,
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, null),
    };

    [Theory]
    // Drawing tools start something new.
    [InlineData(Tool.Rectangle, "generator", false)]
    [InlineData(Tool.Rectangle, "path", false)]
    [InlineData(Tool.Ellipse, "rectangle", false)]
    [InlineData(Tool.Text, "path", false)]
    // The Pen can only add to a path.
    [InlineData(Tool.Pen, "path", true)]
    [InlineData(Tool.Pen, "rectangle", false)]
    [InlineData(Tool.Pen, "generator", false)]
    // The Node tool also edits shapes that convert to a path.
    [InlineData(Tool.Node, "path", true)]
    [InlineData(Tool.Node, "rectangle", true)]
    [InlineData(Tool.Node, "generator", false)]
    // The other tools draw nothing.
    [InlineData(Tool.DirectSelect, "generator", true)]
    [InlineData(Tool.Eyedropper, "generator", true)]
    [InlineData(Tool.Hand, "generator", true)]
    [InlineData(Tool.Zoom, "rectangle", true)]
    public void ToolChange_Selection_IsKeptOnlyIfTheToolCanWorkOnIt(object value, string shape, bool kept)
    {
        var tool = (Tool)value;
        var state = Select(Named(shape));

        state.ActiveTool = tool;

        Assert.Equal(kept, state.HasSelection);
    }

    [Fact]
    public void ToolChange_FromAPenDrawingToRectangle_FinishesThePathAndSelectsNothing()
    {
        var state = new EditorState(Document.Create("x")) { ActiveTool = Tool.Pen };
        var interaction = new CanvasInteraction(state);
        foreach (var (x, y) in new[] { (0.0, 0.0), (100.0, 0.0) })
        {
            interaction.PointerPressed(x, y);
            interaction.PointerReleased(x, y);
        }

        state.ActiveTool = Tool.Rectangle;

        Assert.IsType<PathShape>(Assert.Single(state.Document.Layers[0].Shapes));
        Assert.False(state.HasSelection);
    }
}
