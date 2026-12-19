using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorTreeTests
{
    private static readonly RectangleShape Square = new() { Width = 10, Height = 10 };

    private static readonly GroupShape Generator = new()
    {
        Children = [Square],
        Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 100, OriginX = 500, OriginY = 500 },
    };

    private static Document DocumentWith(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    [Fact]
    public void HitTest_OnACopy_HitsTheSource()
    {
        var document = DocumentWith(Generator);

        Assert.Equal(Square.Id, Assert.Single(document.HitTest(550, 500)).Id);
        Assert.Empty(document.HitTest(500, 500));
        Assert.Empty(document.HitTest(5, 5));
    }

    [Fact]
    public void HitTest_Entered_HitsTheSourcesWhereTheyAre()
    {
        var document = DocumentWith(Generator);

        Assert.Equal(Square.Id, Assert.Single(document.HitTest(5, 5, Generator.Id)).Id);
    }

    [Fact]
    public void Leaves_IsTheGeneratorItself() => Assert.Same(Generator, Assert.Single(Generator.Leaves()));

    [Fact]
    public void MovedCopy_MovesTheLayoutToo()
    {
        var copy = (GroupShape)Generator.MovedCopy(Guid.NewGuid, 10, 20);

        Assert.Equal((510, 520), (copy.Generator!.OriginX, copy.Generator.OriginY));
        Assert.Equal(Generator.X + 10, copy.X);
        Assert.Equal(10, copy.Children.Single().X);
    }

    [Fact]
    public void Validate_GeneratorInAGenerator_Throws()
    {
        var outer = new GroupShape { Children = [new GroupShape { Children = [Generator] }], Generator = new GeneratorSettings() };

        Assert.Throws<ArgumentException>(() => DocumentWith(outer));
    }
}
