using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class ObjectNumberingTests
{
    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer 1");
        return document.UpdateLayer(document.Layers[0].Id, layer => layer with { Shapes = [.. shapes] });
    }

    private static Document Replace(Document document, params Shape[] shapes) =>
        document.UpdateLayer(document.Layers[0].Id, layer => layer with { Shapes = [.. shapes] });

    private static int[] Numbers(Document document) => [.. document.Layers[0].Shapes.Select(shape => shape.Number)];

    [Fact]
    public void Apply_UnnumberedDocument_NumbersPerTypeBottomFirst()
    {
        var group = new GroupShape { Children = [new RectangleShape(), new EllipseShape()] };

        var result = ObjectNumbering.Apply(null, With(new RectangleShape(), new EllipseShape(), group));

        Assert.Equal([1, 1, 1], Numbers(result));
        Assert.Equal([2, 2], ((GroupShape)result.Layers[0].Shapes[2]).Children.Select(child => child.Number));
    }

    [Fact]
    public void Apply_NewShape_GetsHighestPlusOne()
    {
        var first = new RectangleShape { Number = 5 };
        var before = With(first);

        var result = ObjectNumbering.Apply(before, Replace(before, first, new RectangleShape()));

        Assert.Equal([5, 6], Numbers(result));
    }

    [Fact]
    public void Apply_ReorderedAndRebuiltShapes_KeepTheirNumbers()
    {
        var first = new RectangleShape { Number = 1 };
        var second = new RectangleShape { Number = 2 };
        var before = With(first, second);

        var result = ObjectNumbering.Apply(before, Replace(before, second with { Number = 0 }, first));

        Assert.Equal([2, 1], Numbers(result));
    }

    [Fact]
    public void Apply_ChangedType_GetsTheNextNumberOfTheNewType()
    {
        var id = Guid.NewGuid();
        var path = new EllipseShape { Number = 4 };
        var rectangle = new RectangleShape { Id = id, Number = 1 };
        var before = With(path, rectangle);

        var result = ObjectNumbering.Apply(before, Replace(before, path, new EllipseShape { Id = id, Number = 1 }));

        Assert.Equal([4, 5], Numbers(result));
    }

    [Fact]
    public void Apply_NewShapeWithATakenNumber_GetsAnotherOne()
    {
        var first = new RectangleShape { Number = 1 };
        var before = With(first);

        var result = ObjectNumbering.Apply(before, Replace(before, new RectangleShape { Number = 1 }, first));

        Assert.Equal([2, 1], Numbers(result));
    }

    [Fact]
    public void Apply_NothingToNumber_ReturnsTheSameInstance()
    {
        var document = With(new RectangleShape { Number = 1 });

        Assert.Same(document, ObjectNumbering.Apply(null, document));
        Assert.Same(document, ObjectNumbering.Apply(document, document));
    }

    [Fact]
    public void Apply_ManyShapes_NumbersEachOnce()
    {
        var document = With([.. Enumerable.Range(0, 10_000).Select(_ => (Shape)new RectangleShape())]);

        var result = ObjectNumbering.Apply(null, document);

        Assert.Equal(Enumerable.Range(1, 10_000), Numbers(result));
    }
}
