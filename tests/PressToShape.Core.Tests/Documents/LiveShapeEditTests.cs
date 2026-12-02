using System;
using System.Linq;
using System.Threading;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class LiveShapeEditTests
{
    private static readonly Guid LiveId = new("77777777-7777-7777-7777-777777777777");

    private static RectangleShape Rect(double x, double y, double size = 10, PathOperationType operation = PathOperationType.Union) =>
        new() { X = x, Y = y, Width = size, Height = size, LiveOperation = operation };

    private static GroupShape Live(params Shape[] children) =>
        new() { Id = LiveId, IsLive = true, Children = [.. children], Appearance = new Appearance { StrokeWidth = 5 }, Name = "Gear" };

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static double Area(PathShape? path)
    {
        if (path is null)
        {
            return 0;
        }

        var total = 0.0;
        foreach (var subPath in path.ToDocumentSubPaths())
        {
            var segments = PathShape.BuildSegments(subPath.Nodes, subPath.IsClosed);
            var points = Flattening.Flatten(segments, subPath.IsClosed, 0, 0, 0.01);
            for (var i = 0; i < points.Count; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % points.Count];
                total += a.X * b.Y - b.X * a.Y;
            }
        }

        return Math.Abs(total / 2);
    }

    // ---- Remove ----

    [Fact]
    public void Remove_MiddleChild_GoesAboveTheLiveShapeWithUnionAndItsOwnLook()
    {
        var a = Rect(0, 0, 100);
        var look = new Appearance { StrokeWidth = 8 };
        var b = Rect(30, 30, 40, PathOperationType.Difference) with { Appearance = look, Name = "Cutter" };
        var c = Rect(200, 0, 10, PathOperationType.Exclusion);
        var below = Rect(500, 0);
        var above = Rect(600, 0);

        var result = LiveShapeOperations.Remove(Build(below, Live(a, b, c), above), b.Id);

        Assert.True(result.Succeeded);
        Assert.Equal([b.Id], result.NewShapeIds);
        var shapes = result.Document!.Layers[0].Shapes;
        Assert.Equal([below.Id, LiveId, b.Id, above.Id], shapes.Select(shape => shape.Id));
        var live = Assert.IsType<GroupShape>(shapes[1]);
        Assert.True(live.IsLive);
        Assert.Equal([a.Id, c.Id], live.Children.Select(child => child.Id));
        Assert.Equal(PathOperationType.Exclusion, live.Children[1].LiveOperation);
        Assert.Equal(PathOperationType.Union, shapes[2].LiveOperation);
        Assert.Equal(look, shapes[2].Appearance);
        Assert.Equal(30, shapes[2].X);
        Assert.Equal(5, live.Appearance.StrokeWidth);
    }

    [Fact]
    public void Remove_BottomChild_TheNextOneBecomesTheStart()
    {
        var a = Rect(0, 0, 100);
        var b = Rect(200, 0, 50, PathOperationType.Difference);
        var c = Rect(300, 0, 10);

        var result = LiveShapeOperations.Remove(Build(Live(a, b, c)), a.Id);

        var live = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[0]);
        Assert.Equal([b.Id, c.Id], live.Children.Select(child => child.Id));
        // The cut child starts the result now, its operation has no effect, and the area is its own plus the added one.
        Assert.Equal(2_500 + 100, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void Remove_LastChild_RemovesTheLiveShape()
    {
        var only = Rect(0, 0);
        var other = Rect(100, 0);

        var result = LiveShapeOperations.Remove(Build(Live(only), other), only.Id);

        Assert.Equal([only.Id, other.Id], result.Document!.Layers[0].Shapes.Select(shape => shape.Id));
        Assert.DoesNotContain(result.Document.Layers[0].Shapes, shape => shape is GroupShape);
    }

    [Fact]
    public void Remove_LiveShapeInsideAGroup_ChildGoesIntoThatGroup()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5, 10, PathOperationType.Difference);
        var sibling = Rect(100, 0);
        var group = new GroupShape { Children = [Live(a, b), sibling] };

        var result = LiveShapeOperations.Remove(Build(group), b.Id);

        var kept = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.Equal([LiveId, b.Id, sibling.Id], kept.Children.Select(child => child.Id));
    }

    [Fact]
    public void Remove_RefusedCases_AreInvalid()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var plain = Rect(100, 0);
        var lockedChild = Rect(0, 0) with { IsLocked = true };
        var document = Build(Live(a, b), plain);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(document, plain.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(document, LiveId).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(document, Guid.NewGuid()).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(Build(Live(lockedChild, b)), lockedChild.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(Build(Live(a, b) with { IsLocked = true }), a.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Remove(Build(Live(a, b) with { IsVisible = false }), a.Id).Failure);
    }

    [Fact]
    public void Remove_HiddenChild_IsAllowed()
    {
        var a = Rect(0, 0);
        var hidden = Rect(5, 5) with { IsVisible = false };

        Assert.True(LiveShapeOperations.Remove(Build(Live(a, hidden)), hidden.Id).Succeeded);
    }

    // ---- Expand ----

    [Fact]
    public void Expand_ReplacesTheLiveShapeWithItsResultPathInPlace()
    {
        var below = Rect(500, 0);
        var above = Rect(600, 0);
        var live = Live(Rect(0, 0, 100), Rect(30, 30, 40, PathOperationType.Difference));

        var result = LiveShapeOperations.Expand(Build(below, live, above), LiveId);

        Assert.True(result.Succeeded);
        var shapes = result.Document!.Layers[0].Shapes;
        Assert.Equal([below.Id, LiveId, above.Id], shapes.Select(shape => shape.Id));
        var path = Assert.IsType<PathShape>(shapes[1]);
        Assert.Equal(10_000 - 1_600, Area(path), 3);
        Assert.Equal(FillRule.EvenOdd, path.FillRule);
        Assert.Equal(5, path.Appearance.StrokeWidth);
        Assert.Equal("Gear", path.Name);
        Assert.Equal([LiveId], result.NewShapeIds);
    }

    [Fact]
    public void Expand_EqualsTheDestructiveBooleanForTheSameShapes()
    {
        var a = Rect(0, 0, 100);
        var b = new EllipseShape { X = 50, Y = 20, Width = 100, Height = 60 };
        var document = Build(a, b);
        var made = LiveShapeOperations.Make(document, [a.Id, b.Id], PathOperationType.Intersection, LiveId).Document!;

        var expanded = (PathShape)LiveShapeOperations.Expand(made, LiveId).Document!.Layers[0].Shapes[0];
        var baked = (PathShape)PathShapeOperations.Boolean(document, [a.Id, b.Id], PathOperationType.Intersection, Guid.NewGuid()).Document!.Layers[0].Shapes[0];

        Assert.Equal(Area(baked), Area(expanded), 3);
    }

    [Fact]
    public void Expand_EmptyResult_FailsWithEmptyAndLeavesTheDocument()
    {
        var document = Build(Live(Rect(30, 30, 40), Rect(0, 0, 100, PathOperationType.Difference)));

        var result = LiveShapeOperations.Expand(document, LiveId);

        Assert.Equal(PathOperationFailure.Empty, result.Failure);
        Assert.Null(result.Document);
    }

    [Fact]
    public void Expand_NotLiveLockedOrHidden_IsInvalid()
    {
        var plain = Rect(0, 0);
        var group = new GroupShape { Children = [Rect(300, 0)] };

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Expand(Build(plain), plain.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Expand(Build(group), group.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Expand(Build(Live(Rect(0, 0), Rect(5, 5)) with { IsLocked = true }), LiveId).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Expand(Build(Live(Rect(0, 0), Rect(5, 5)) with { IsVisible = false }), LiveId).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Expand(Build(plain), Guid.NewGuid()).Failure);
    }

    [Fact]
    public void Expand_CancelledToken_Throws()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => LiveShapeOperations.Expand(Build(Live(Rect(0, 0), Rect(5, 5))), LiveId, source.Token));
    }

    [Fact]
    public void Expand_LiveShapeInsideAGroup_StaysInTheGroup()
    {
        var sibling = Rect(500, 0);
        var group = new GroupShape { Children = [Live(Rect(0, 0), Rect(5, 5)), sibling] };

        var result = LiveShapeOperations.Expand(Build(group), LiveId);

        var kept = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.IsType<PathShape>(kept.Children[0]);
        Assert.Equal(sibling.Id, kept.Children[1].Id);
    }

    // ---- Release ----

    [Fact]
    public void Release_GivesTheChildrenBackInOrderAtTheSamePlace()
    {
        var a = Rect(0, 0, 100);
        var b = Rect(30, 30, 40, PathOperationType.Difference);
        var below = Rect(500, 0);
        var above = Rect(600, 0);

        var result = LiveShapeOperations.Release(Build(below, Live(a, b), above), LiveId);

        Assert.True(result.Succeeded);
        Assert.Equal([a.Id, b.Id], result.NewShapeIds);
        Assert.Equal([below.Id, a.Id, b.Id, above.Id], result.Document!.Layers[0].Shapes.Select(shape => shape.Id));
        Assert.All(result.Document.Layers[0].Shapes, shape => Assert.Equal(PathOperationType.Union, shape.LiveOperation));
    }

    [Fact]
    public void Release_AfterMake_GivesBackTheSameShapes()
    {
        var look = new Appearance { StrokeWidth = 11 };
        var a = Rect(0, 0, 100) with { Appearance = look, Name = "A", Rotation = 20 };
        var b = new EllipseShape { X = 50, Y = 20, Width = 100, Height = 60, Name = "B" };
        var c = Rect(10, 10, 10);
        var document = Build(a, b, c);

        var made = LiveShapeOperations.Make(document, [a.Id, b.Id, c.Id], PathOperationType.Exclusion, LiveId).Document!;
        var released = LiveShapeOperations.Release(made, LiveId).Document!;

        Assert.Equal<Shape>(document.Layers[0].Shapes.AsEnumerable(), released.Layers[0].Shapes.AsEnumerable());
    }

    [Fact]
    public void Release_LiveShapeInsideAGroup_ChildrenGoIntoThatGroup()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var sibling = Rect(500, 0);
        var group = new GroupShape { Children = [Live(a, b), sibling] };

        var result = LiveShapeOperations.Release(Build(group), LiveId);

        var kept = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.Equal([a.Id, b.Id, sibling.Id], kept.Children.Select(child => child.Id));
    }

    [Fact]
    public void Release_NotLiveLockedOrHidden_IsInvalid()
    {
        var plain = Rect(0, 0);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Release(Build(plain), plain.Id).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Release(Build(Live(Rect(0, 0), Rect(5, 5)) with { IsLocked = true }), LiveId).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Release(Build(Live(Rect(0, 0), Rect(5, 5)) with { IsVisible = false }), LiveId).Failure);
    }

    // ---- SetOperation ----

    [Fact]
    public void SetOperation_Child_ChangesItsOperationAndTheResult()
    {
        var a = Rect(0, 0, 100);
        var b = Rect(30, 30, 40);
        var document = Build(Live(a, b));

        var result = LiveShapeOperations.SetOperation(document, b.Id, PathOperationType.Difference);

        Assert.True(result.Succeeded);
        var live = (GroupShape)result.Document!.Layers[0].Shapes[0];
        Assert.Equal(PathOperationType.Difference, live.Children[1].LiveOperation);
        Assert.Equal(10_000 - 1_600, Area(LiveShapeGeometry.ToPath(live)), 3);
        Assert.Equal(10_000, Area(LiveShapeGeometry.ToPath((GroupShape)document.Layers[0].Shapes[0])), 3);
    }

    [Fact]
    public void SetOperation_BottomChild_IsStoredButHasNoEffect()
    {
        var a = Rect(0, 0, 100);
        var b = Rect(200, 0, 10);
        var result = LiveShapeOperations.SetOperation(Build(Live(a, b)), a.Id, PathOperationType.Difference);

        var live = (GroupShape)result.Document!.Layers[0].Shapes[0];
        Assert.Equal(PathOperationType.Difference, live.Children[0].LiveOperation);
        Assert.Equal(10_100, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void SetOperation_SameOperation_GivesTheSameDocument()
    {
        var a = Rect(0, 0);
        var document = Build(Live(a, Rect(5, 5)));

        var result = LiveShapeOperations.SetOperation(document, a.Id, PathOperationType.Union);

        Assert.True(result.Succeeded);
        Assert.Same(document, result.Document);
    }

    [Fact]
    public void SetOperation_RefusedCases_AreInvalid()
    {
        var plain = Rect(100, 0);
        var a = Rect(0, 0);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.SetOperation(Build(Live(a, Rect(5, 5)), plain), plain.Id, PathOperationType.Difference).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.SetOperation(Build(Live(a, Rect(5, 5)) with { IsLocked = true }), a.Id, PathOperationType.Difference).Failure);
        Assert.Throws<ArgumentOutOfRangeException>(() => LiveShapeOperations.SetOperation(Build(Live(a, Rect(5, 5))), a.Id, (PathOperationType)7));
    }

    [Fact]
    public void HasAcceptableChildren_NormalLiveShape_IsTrue()
    {
        Assert.True(LiveShapeOperations.HasAcceptableChildren(Live(Rect(0, 0), Rect(5, 5))));
    }

    [Fact]
    public void HasAcceptableChildren_TooManyChildrenOrAGroupChild_IsFalse()
    {
        var many = Live([.. Enumerable.Range(0, GroupShape.MaxLiveChildren + 1).Select(i => (Shape)Rect(i, 0))]);
        var withGroup = Live(Rect(0, 0), new GroupShape { Children = [Rect(1, 1)] });

        Assert.False(LiveShapeOperations.HasAcceptableChildren(many));
        Assert.False(LiveShapeOperations.HasAcceptableChildren(withGroup));
    }

    [Fact]
    public void HasAcceptableChildren_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => LiveShapeOperations.HasAcceptableChildren(null!));
    }
}
