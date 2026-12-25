using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public sealed class DocumentResizeArtboardTests
{
    private static RectangleShape Box() => new() { X = 10, Y = 20, Width = 30, Height = 40 };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("L");
        foreach (var shape in shapes)
        {
            document = document.AddShape(document.Layers[0].Id, shape);
        }

        return document;
    }

    [Theory]
    [InlineData(0, 0, 10, 20)]
    [InlineData(0.5, 0, 110, 20)]
    [InlineData(1, 0, 210, 20)]
    [InlineData(0, 0.5, 10, 70)]
    [InlineData(0.5, 0.5, 110, 70)]
    [InlineData(1, 0.5, 210, 70)]
    [InlineData(0, 1, 10, 120)]
    [InlineData(0.5, 1, 110, 120)]
    [InlineData(1, 1, 210, 120)]
    public void ResizeArtboard_Grow_KeepsTheDistanceToTheAnchor(double anchorX, double anchorY, double x, double y)
    {
        var resized = With(Box()).ResizeArtboard(1400, 900, anchorX, anchorY);

        var shape = resized.Layers[0].Shapes[0];
        Assert.Equal((1400, 900), (resized.ArtboardWidth, resized.ArtboardHeight));
        Assert.Equal((x, y, 30, 40), (shape.X, shape.Y, shape.Width, shape.Height));
    }

    [Fact]
    public void ResizeArtboard_Shrink_MovesBack_AndKeepsWhatFallsOutside()
    {
        var shape = With(Box()).ResizeArtboard(200, 100, 1, 1).Layers[0].Shapes.Single();

        Assert.Equal((-990d, -680d), (shape.X, shape.Y));
    }

    [Fact]
    public void ResizeArtboard_MovesHiddenAndLockedShapes_OfEveryLayer()
    {
        var document = With(Box() with { IsVisible = false }, Box() with { IsLocked = true });
        document = document with { Layers = document.Layers.Add(new Layer { Name = "Two", IsLocked = true, IsVisible = false, Shapes = [Box()] }) };

        var resized = document.ResizeArtboard(1300, 800, 1, 0);

        Assert.All(resized.Layers.SelectMany(layer => layer.Shapes), shape => Assert.Equal(110, shape.X));
    }

    [Fact]
    public void ResizeArtboard_MovesGroups_WithTheirMirrorAndGenerator()
    {
        var mirror = new GroupShape { Children = [Box()], Mirror = new MirrorSettings { X = 30, Y = 5 } };
        var generator = new GroupShape { Children = [Box()], Generator = new GeneratorSettings { OriginX = 7, OriginY = 8 } };

        var shapes = With(mirror, generator).ResizeArtboard(1300, 900, 1, 1).Layers[0].Shapes.Cast<GroupShape>().ToArray();

        Assert.Equal((130d, 105d), (shapes[0].Mirror!.X, shapes[0].Mirror!.Y));
        Assert.Equal((107d, 108d), (shapes[1].Generator!.OriginX, shapes[1].Generator!.OriginY));
        Assert.All(shapes, group => Assert.Equal((110d, 120d), (group.Children[0].X, group.Children[0].Y)));
    }

    [Fact]
    public void ResizeArtboard_MovesEachGuideAlongItsAxis()
    {
        var document = With()
            .AddGuide(new Guide { Orientation = GuideOrientation.Vertical, Position = 5 })
            .AddGuide(new Guide { Orientation = GuideOrientation.Horizontal, Position = 6 });

        var resized = document.ResizeArtboard(1300, 1000, 1, 0.5);

        Assert.Equal([105d, 106d], resized.Guides.Select(guide => guide.Position));
    }

    [Fact]
    public void ResizeArtboard_SameSize_ReturnsTheSameDocument()
    {
        var document = With(Box());

        Assert.Same(document, document.ResizeArtboard(1200, 800, 0.5, 0.5));
    }

    [Theory]
    [InlineData(-0.1, 0)]
    [InlineData(0, 1.1)]
    public void ResizeArtboard_AnchorOutside_Throws(double anchorX, double anchorY) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => With().ResizeArtboard(100, 100, anchorX, anchorY));
}
