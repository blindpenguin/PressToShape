using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class LiveGroupModelTests
{
    private static RectangleShape Rect(double x, double y, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = y, Width = 10, Height = 10, LiveOperation = operation };

    private static GroupShape Live(params Shape[] children) => new() { IsLive = true, Children = [.. children], Appearance = new Appearance { StrokeWidth = 3 } };

    private static Document DocumentWith(params Shape[] shapes)
    {
        var document = Document.Create("L");
        return document with { Layers = [document.Layers[0] with { Shapes = [.. shapes] }] };
    }

    [Fact]
    public void LiveOperation_Default_IsUnion()
    {
        Assert.Equal(PathOperationType.Union, Rect(0, 0).LiveOperation);
    }

    [Fact]
    public void LiveOperation_UndefinedValue_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RectangleShape { Width = 1, Height = 1, LiveOperation = (PathOperationType)42 });
    }

    [Fact]
    public void IsLive_Default_IsFalse()
    {
        Assert.False(new GroupShape { Children = [Rect(0, 0)] }.IsLive);
    }

    [Fact]
    public void Leaves_LiveGroup_IsOneLeaf()
    {
        var live = Live(Rect(0, 0), Rect(5, 5));

        Assert.Same(live, Assert.Single(ShapeTree.Leaves(live)));
        Assert.Same(live, Assert.Single(live.Leaves()));
    }

    [Fact]
    public void Leaves_NormalGroupAroundLiveGroup_GivesTheLiveGroup()
    {
        var live = Live(Rect(0, 0), Rect(5, 5));
        var plain = Rect(30, 0);

        var leaves = ShapeTree.Leaves(new GroupShape { Children = [live, plain] });

        Assert.Equal<Shape>([live, plain], leaves);
    }

    [Fact]
    public void Box_LiveGroup_IsTheUnionOfTheChildren()
    {
        var live = Live(Rect(0, 0), Rect(30, 20, PathOperationType.Difference));

        Assert.Equal(0, live.X);
        Assert.Equal(0, live.Y);
        Assert.Equal(40, live.Width);
        Assert.Equal(30, live.Height);
    }

    [Fact]
    public void With_Children_KeepsIsLiveAndTheAppearance()
    {
        var live = Live(Rect(0, 0), Rect(5, 5));

        var changed = live with { Children = [.. live.Children, Rect(20, 20)] };

        Assert.True(changed.IsLive);
        Assert.Equal(3, changed.Appearance.StrokeWidth);
    }

    [Fact]
    public void Translate_LiveGroup_KeepsFlagAndOperations()
    {
        var live = Live(Rect(0, 0), Rect(5, 5, PathOperationType.Exclusion));

        var moved = (GroupShape)ShapeTree.Translate(live, 10, 10);

        Assert.True(moved.IsLive);
        Assert.Equal(PathOperationType.Exclusion, moved.Children[1].LiveOperation);
        Assert.Equal(15, moved.Children[1].X);
    }

    [Fact]
    public void Reidentify_LiveGroup_KeepsFlagOperationsAndGivesNewIds()
    {
        var live = Live(Rect(0, 0), Rect(5, 5, PathOperationType.Intersection));
        var next = 100;

        var copy = (GroupShape)ShapeTree.Reidentify(live, () => new Guid(next++, 0, 0, new byte[8]));

        Assert.True(copy.IsLive);
        Assert.Equal(PathOperationType.Intersection, copy.Children[1].LiveOperation);
        Assert.NotEqual(live.Id, copy.Id);
        Assert.NotEqual(live.Children[0].Id, copy.Children[0].Id);
    }

    [Fact]
    public void MovedCopy_LiveGroup_KeepsFlagAndOperations()
    {
        var live = Live(Rect(0, 0), Rect(5, 5, PathOperationType.Difference));

        var copy = (GroupShape)live.MovedCopy(Guid.NewGuid, 3, 4);

        Assert.True(copy.IsLive);
        Assert.Equal(PathOperationType.Difference, copy.Children[1].LiveOperation);
        Assert.Equal(3, copy.Children[0].X);
    }

    [Fact]
    public void Replace_ChildOfLiveGroup_KeepsFlagAndAppearance()
    {
        var first = Rect(0, 0);
        var live = Live(first, Rect(5, 5));
        var document = DocumentWith(live);

        var changed = document.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [first.Id] = first with { X = 2 } });

        var group = Assert.IsType<GroupShape>(Assert.Single(changed.Layers[0].Shapes));
        Assert.True(group.IsLive);
        Assert.Equal(3, group.Appearance.StrokeWidth);
        Assert.Equal(2, group.Children[0].X);
    }

    [Fact]
    public void RemoveShapes_LastChildOfLiveGroup_RemovesTheLiveGroup()
    {
        var only = Rect(0, 0);
        var document = DocumentWith(Live(only), Rect(50, 50));

        var changed = document.RemoveShapes(new System.Collections.Generic.HashSet<Guid> { only.Id });

        Assert.Single(changed.Layers[0].Shapes);
        Assert.DoesNotContain(changed.Layers[0].Shapes, shape => shape is GroupShape);
    }

    [Fact]
    public void RemoveShapes_OneOfTwoChildren_KeepsTheLiveGroup()
    {
        var first = Rect(0, 0);
        var second = Rect(5, 5, PathOperationType.Difference);
        var document = DocumentWith(Live(first, second));

        var changed = document.RemoveShapes(new System.Collections.Generic.HashSet<Guid> { first.Id });

        var group = Assert.IsType<GroupShape>(Assert.Single(changed.Layers[0].Shapes));
        Assert.True(group.IsLive);
        Assert.Same(second, Assert.Single(group.Children));
    }

    [Fact]
    public void Leaves_SelectionOfLiveGroup_DoesNotReachTheChildren()
    {
        var live = Live(Rect(0, 0), Rect(5, 5));

        Assert.DoesNotContain(live.Leaves(), shape => shape is RectangleShape);
    }
}
