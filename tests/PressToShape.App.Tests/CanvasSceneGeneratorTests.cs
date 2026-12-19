using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class CanvasSceneGeneratorTests
{
    private static readonly GroupShape Generator = new()
    {
        Children = [new RectangleShape { Width = 10, Height = 10 }],
        Generator = new GeneratorSettings { Columns = 2, Rows = 2, OriginX = 100, OriginY = 100 },
    };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, [shape]);
    }

    [Fact]
    public void Build_Generator_DrawsTheCopiesOnly()
    {
        var shapes = CanvasScene.Build(With(Generator), 100, 0, 0);

        Assert.Equal(4, shapes.Count);
        Assert.All(shapes, s => Assert.False(s.IsDimmed));
        Assert.All(shapes, s => Assert.Null(s.Layer));
    }

    [Fact]
    public void Build_Entered_DrawsFadedCopiesAndThenTheSources()
    {
        var shapes = CanvasScene.Build(With(Generator), 100, 0, 0, Generator.Id);

        Assert.Equal([true, true, true, true, false], shapes.Select(s => s.IsDimmed));
        Assert.Equal(0, shapes[^1].X);
    }

    [Fact]
    public void Build_Faded_PutsTheCopiesInOneLayer()
    {
        var faded = Generator with { Appearance = Appearance.Default with { Opacity = 0.4 } };

        var shapes = CanvasScene.Build(With(faded), 100, 0, 0);

        Assert.Equal(0.4, shapes[0].Layer!.Opacity);
        Assert.All(shapes, s => Assert.Same(shapes[0].Layer, s.Layer));
        Assert.True(CanvasScene.HasFadedGenerator(With(faded)));
        Assert.False(CanvasScene.HasFadedGenerator(With(Generator)));
    }
}
