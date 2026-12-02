using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class LiveGroupValidationTests
{
    private static RectangleShape Rect(double x = 0) => new() { X = x, Width = 10, Height = 10 };

    private static PathShape Triangle(bool closed) => PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(5, 8)], closed);

    private static GroupShape Live(params Shape[] children) => new() { IsLive = true, Children = [.. children] };

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    [Fact]
    public void AddShapes_LiveGroupWithRectangleEllipseAndClosedPath_IsAccepted()
    {
        var document = Build(Live(Rect(), new EllipseShape { Width = 5, Height = 5 }, Triangle(closed: true)));

        Assert.True(Assert.IsType<GroupShape>(Assert.Single(document.Layers[0].Shapes)).IsLive);
    }

    [Fact]
    public void AddShapes_LiveGroupWithOpenPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), Triangle(closed: false))));
    }

    [Fact]
    public void AddShapes_LiveGroupWithOneOpenSubPathAmongClosedOnes_Throws()
    {
        var mixed = PathShape.Create(
            [
                new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(5, 8)], true),
                new DocumentSubPath([new DocumentNode(20, 0), new DocumentNode(30, 0)], false),
            ]);

        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), mixed)));
    }

    [Fact]
    public void AddShapes_LiveGroupWithGroupChild_Throws()
    {
        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), new GroupShape { Children = [Rect(30)] })));
    }

    [Fact]
    public void AddShapes_LiveGroupWithLiveGroupChild_Throws()
    {
        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), Live(Rect(30)))));
    }

    [Fact]
    public void AddShapes_LiveGroupWithTextChild_Throws()
    {
        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), new TextShape { Width = 20, Height = 10, Text = "A" })));
    }

    [Fact]
    public void AddShapes_LiveGroupInsideNormalGroup_IsAccepted()
    {
        var document = Build(new GroupShape { Children = [Live(Rect(), Rect(5)), Rect(40)] });

        Assert.Single(document.Layers[0].Shapes);
    }

    [Fact]
    public void AddShapes_NormalGroupWithTextAndOpenPath_IsStillAccepted()
    {
        var document = Build(new GroupShape { Children = [new TextShape { Width = 20, Height = 10, Text = "A" }, Triangle(closed: false)] });

        Assert.Single(document.Layers[0].Shapes);
    }

    [Fact]
    public void AddShapes_LiveGroupWithTooManyChildren_Throws()
    {
        var children = Enumerable.Range(0, GroupShape.MaxLiveChildren + 1).Select(i => (Shape)Rect(i)).ToArray();

        Assert.Throws<ArgumentException>(() => Build(Live(children)));
    }

    [Fact]
    public void AddShapes_LiveGroupWithMaxChildren_IsAccepted()
    {
        var children = Enumerable.Range(0, GroupShape.MaxLiveChildren).Select(i => (Shape)Rect(i)).ToArray();

        Assert.Single(Build(Live(children)).Layers[0].Shapes);
    }

    [Fact]
    public void AddShapes_LiveGroupWithTooManyNodes_Throws()
    {
        var nodes = new List<DocumentNode>();
        for (var i = 0; i < GroupShape.MaxLiveNodes + 1; i++)
        {
            nodes.Add(new DocumentNode(i, i % 2));
        }

        var big = PathShape.Create(nodes, isClosed: true);

        Assert.Throws<ArgumentException>(() => Build(Live(Rect(), big)));
    }
}
