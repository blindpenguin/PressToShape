using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class LiveShapeHitTestTests
{
    private static RectangleShape Square(double x, double y, double size, PathOperationType operation = PathOperationType.Union, bool visible = true) =>
        new() { X = x, Y = y, Width = size, Height = size, LiveOperation = operation, IsVisible = visible };

    private static GroupShape Live(params Shape[] children) => new() { IsLive = true, Children = [.. children] };

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    [Fact]
    public void HitTest_HoleOfALiveShape_LetsTheClickThrough()
    {
        var below = new RectangleShape { X = 0, Y = 0, Width = 100, Height = 100 };
        var live = Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference));

        var hits = Build(below, live).HitTest(50, 50);

        Assert.Equal([below.Id], hits.Select(hit => hit.Id));
    }

    [Fact]
    public void HitTest_ResultOfALiveShape_ReturnsTheChildrenUnderThePoint()
    {
        var bottom = Square(0, 0, 10);
        var top = Square(5, 0, 10);
        var live = Live(bottom, top);

        var hits = Build(live).HitTest(7, 5);

        Assert.Equal([top.Id, bottom.Id], hits.Select(hit => hit.Id));
    }

    [Fact]
    public void HitTest_PointOutsideTheResult_HitsNothing()
    {
        var live = Live(Square(0, 0, 100), Square(80, 0, 100, PathOperationType.Difference));

        Assert.Empty(Build(live).HitTest(150, 50));
    }

    [Fact]
    public void HitTest_EnteredLiveShape_ReturnsACutterThatLiesInAHole()
    {
        var bottom = Square(0, 0, 100);
        var cutter = Square(30, 30, 40, PathOperationType.Difference);
        var live = Live(bottom, cutter);
        var document = Build(live);

        var hits = document.HitTest(50, 50, live.Id);

        Assert.Equal([cutter.Id, bottom.Id], hits.Select(hit => hit.Id));
    }

    [Fact]
    public void HitTest_AnotherGroupEntered_LiveShapeStillFollowsItsResult()
    {
        var live = Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference));
        var other = new GroupShape { Children = [Square(500, 500, 10)] };
        var document = Build(live, other);

        Assert.Empty(document.HitTest(50, 50, other.Id));
    }

    [Fact]
    public void HitTest_LiveShapeInsideAnEnteredNormalGroup_FollowsItsResult()
    {
        var live = Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference));
        var outer = new GroupShape { Children = [live] };
        var document = Build(outer);

        Assert.Empty(document.HitTest(50, 50, outer.Id));
        Assert.NotEmpty(document.HitTest(10, 10, outer.Id));
    }

    [Fact]
    public void HitTest_HiddenLiveShape_IsSkipped()
    {
        var live = Live(Square(0, 0, 10), Square(5, 5, 10)) with { IsVisible = false };

        Assert.Empty(Build(live).HitTest(7, 7));
    }

    [Fact]
    public void HitTest_HiddenChild_IsNotReturned()
    {
        var bottom = Square(0, 0, 10);
        var hidden = Square(5, 5, 10, visible: false);
        var live = Live(bottom, hidden);

        var hits = Build(live).HitTest(7, 7);

        Assert.Equal([bottom.Id], hits.Select(hit => hit.Id));
    }

    [Fact]
    public void HitTest_NormalGroup_IsUnchanged()
    {
        var a = Square(0, 0, 10);
        var b = Square(3, 3, 4, PathOperationType.Difference);
        var group = new GroupShape { Children = [a, b] };

        var hits = Build(group).HitTest(5, 5);

        Assert.Equal([b.Id, a.Id], hits.Select(hit => hit.Id));
    }

    [Fact]
    public void HitTest_WithoutTheEnteredGroupParameter_BehavesLikeNull()
    {
        var live = Live(Square(0, 0, 100), Square(30, 30, 40, PathOperationType.Difference));
        var document = Build(live);

        Assert.Equal(document.HitTest(50, 50).Count, document.HitTest(50, 50, null).Count);
        Assert.Equal(document.HitTest(10, 10).Select(hit => hit.Id), document.HitTest(10, 10, null).Select(hit => hit.Id));
    }
}
