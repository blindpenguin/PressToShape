using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorSourceEditingTests
{
    // The source lies in the middle of the circle, where no copy covers it.
    private static readonly RectangleShape Source = new() { X = -5, Y = -5, Width = 10, Height = 10 };

    private static (EditorState State, GroupShape Generator) Create()
    {
        var generator = new GroupShape { Children = [Source], Generator = new GeneratorSettings { Layout = GeneratorLayoutType.Circle } };
        var document = Document.Create("x");
        return (new EditorState(document.AddShapes(document.Layers[0].Id, [generator])), generator);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NodeTool_ClickOnACopy_EntersTheGeneratorSoTheSourceIsDrawn(bool nodeTool)
    {
        var (state, generator) = Create();
        state.ActiveTool = nodeTool ? Tool.Node : Tool.DirectSelect;
        var canvas = new CanvasInteraction(state);

        canvas.PointerPressed(200, 0);
        canvas.PointerReleased(200, 0);

        Assert.Equal(Source.Id, state.SelectedShapeId);
        Assert.Equal(generator.Id, state.EnteredGroupId);
        var scene = CanvasScene.Build(state.Document, 100, 0, 0, state.EnteredGroupId);
        Assert.Single(scene, shape => !shape.IsDimmed);
    }

    [Fact]
    public void LeaveGroup_FromASource_SelectsTheGenerator()
    {
        var (state, generator) = Create();
        state.SetSelection([Source.Id]);

        state.LeaveGroup();

        Assert.Null(state.EnteredGroupId);
        Assert.Equal(generator.Id, state.SelectedShapeId);
    }
}
