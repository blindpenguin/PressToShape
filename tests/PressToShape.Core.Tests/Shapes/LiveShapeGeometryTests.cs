using System;
using System.Collections.Generic;
using System.Threading;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class LiveShapeGeometryTests
{
    private const PathOperationType Add = PathOperationType.Union;
    private const PathOperationType Subtract = PathOperationType.Difference;
    private const PathOperationType Intersect = PathOperationType.Intersection;
    private const PathOperationType Exclude = PathOperationType.Exclusion;

    private static RectangleShape Square(double x, double y, double size, PathOperationType operation = Add, bool visible = true) =>
        new() { X = x, Y = y, Width = size, Height = size, LiveOperation = operation, IsVisible = visible };

    private static GroupShape Live(params Shape[] children) =>
        new() { IsLive = true, Children = [.. children], Appearance = new Appearance { StrokeWidth = 4 }, Name = "Gear" };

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

    [Fact]
    public void ToPath_AddAndSubtract_GivesTheCutShape()
    {
        var live = Live(Square(0, 0, 10), Square(8, 0, 10), Square(2, 2, 4, Subtract));

        Assert.Equal(164, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void ToPath_ThreeOtherModes_FollowTheirOperation()
    {
        Assert.Equal(25, Area(LiveShapeGeometry.ToPath(Live(Square(0, 0, 10), Square(5, 5, 10, Intersect)))), 3);
        Assert.Equal(150, Area(LiveShapeGeometry.ToPath(Live(Square(0, 0, 10), Square(5, 5, 10, Exclude)))), 3);
        Assert.Equal(175, Area(LiveShapeGeometry.ToPath(Live(Square(0, 0, 10), Square(5, 5, 10)))), 3);
    }

    [Fact]
    public void ToPath_BottomOperation_IsIgnored()
    {
        var live = Live(Square(0, 0, 10, Subtract), Square(5, 5, 10));

        Assert.Equal(175, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void ToPath_HiddenChild_IsLeftOut()
    {
        var live = Live(Square(0, 0, 10), Square(2, 2, 4, Subtract, visible: false));

        Assert.Equal(100, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void ToPath_HiddenBottomChild_LetsTheNextVisibleChildStartTheResult()
    {
        var live = Live(Square(0, 0, 10, visible: false), Square(20, 0, 10, Subtract), Square(40, 0, 10));

        // The cut child starts the result (its operation is ignored), then the last one is added.
        Assert.Equal(200, Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void ToPath_OneVisibleChild_IsThatChildsOutline()
    {
        var live = Live(Square(0, 0, 10), Square(2, 2, 4, Subtract, visible: false));

        var path = LiveShapeGeometry.ToPath(live);

        Assert.NotNull(path);
        Assert.Equal(0, path.X, 6);
        Assert.Equal(10, path.Width, 6);
    }

    [Fact]
    public void ToPath_Result_HasEvenOddNoRotationAndTheAppearanceOfTheLiveShape()
    {
        var live = Live(Square(0, 0, 10), Square(2, 2, 4, Subtract)) with { IsLocked = true };

        var path = LiveShapeGeometry.ToPath(live);

        Assert.NotNull(path);
        Assert.Equal(FillRule.EvenOdd, path.FillRule);
        Assert.Equal(0, path.Rotation);
        Assert.Equal(4, path.Appearance.StrokeWidth);
        Assert.Equal("Gear", path.Name);
        Assert.Equal(live.Id, path.Id);
        Assert.True(path.IsLocked);
    }

    [Fact]
    public void ToPath_RotatedChild_IsUsedWithTheRotationApplied()
    {
        var rotated = Square(0, 0, 10) with { Rotation = 45, Width = 20 };
        var live = Live(Square(100, 100, 1), rotated);

        var path = LiveShapeGeometry.ToPath(live);

        Assert.NotNull(path);
        Assert.Equal(0, path.Rotation);
        Assert.True(path.Contains(5, 5));
    }

    [Fact]
    public void Compute_EverythingCutAway_IsEmpty()
    {
        var live = Live(Square(2, 2, 4), Square(0, 0, 10, Subtract));

        var result = LiveShapeGeometry.Compute(live);

        Assert.NotNull(result);
        Assert.Equal(PathOperationFailure.Empty, result.Failure);
        Assert.Empty(result.SubPaths);
        Assert.Null(result.Path);
        Assert.Null(LiveShapeGeometry.ToPath(live));
    }

    [Fact]
    public void Compute_NoVisibleChild_IsEmpty()
    {
        var live = Live(Square(0, 0, 10, visible: false));

        Assert.Equal(PathOperationFailure.Empty, LiveShapeGeometry.Compute(live)!.Failure);
    }

    [Fact]
    public void Compute_ChildWithoutFiniteNumbers_IsInvalidAndDoesNotThrow()
    {
        // The box of a path child is checked on creation, so the bad number gets in through a handle that overflows the flattening.
        var bad = PathShape.Create([new DocumentNode(0, 0, outX: 1e308, outY: 1e308), new DocumentNode(10, 0, inX: -1e308, inY: -1e308), new DocumentNode(5, 8)], isClosed: true);
        var live = Live(Square(0, 0, 10), bad);

        var result = LiveShapeGeometry.Compute(live);

        Assert.NotNull(result);
        Assert.Equal(PathOperationFailure.Invalid, result.Failure);
        Assert.Null(LiveShapeGeometry.ToPath(live));
    }

    [Fact]
    public void Compute_SameInstanceTwice_GivesTheSameObject()
    {
        var live = Live(Square(0, 0, 10), Square(5, 5, 10));

        Assert.Same(LiveShapeGeometry.Compute(live), LiveShapeGeometry.Compute(live));
    }

    [Fact]
    public void Compute_EqualButDifferentInstances_GiveEqualResults()
    {
        var first = Live(Square(0, 0, 10), Square(5, 5, 10, Subtract));
        var second = first with { Children = first.Children };

        var a = LiveShapeGeometry.Compute(first)!;
        var b = LiveShapeGeometry.Compute(second)!;

        Assert.Equal(Area(a.Path), Area(b.Path), 6);
        Assert.Equal(a.SubPaths.Count, b.SubPaths.Count);
    }

    [Fact]
    public void Compute_ChangedChild_GivesANewResult()
    {
        var live = Live(Square(0, 0, 10), Square(2, 2, 4, Subtract));
        var moved = live with { Children = [live.Children[0], live.Children[1] with { X = 20 }] };

        Assert.Equal(84, Area(LiveShapeGeometry.ToPath(live)), 3);
        Assert.Equal(100, Area(LiveShapeGeometry.ToPath(moved)), 3);
    }

    [Fact]
    public void Compute_NormalGroup_Throws()
    {
        Assert.Throws<ArgumentException>(() => LiveShapeGeometry.Compute(new GroupShape { Children = [Square(0, 0, 10)] }));
    }

    [Fact]
    public void Contains_PointInAHole_IsFalse()
    {
        var live = Live(Square(0, 0, 10), Square(3, 3, 4, Subtract));

        Assert.False(LiveShapeGeometry.Contains(live, 5, 5));
        Assert.True(LiveShapeGeometry.Contains(live, 1, 1));
        Assert.False(LiveShapeGeometry.Contains(live, 50, 50));
    }

    [Fact]
    public void Contains_PointOnlyOnACutChildOutsideTheResult_IsFalse()
    {
        var live = Live(Square(0, 0, 10), Square(8, 0, 10, Subtract));

        Assert.False(LiveShapeGeometry.Contains(live, 15, 5));
        Assert.True(LiveShapeGeometry.Contains(live, 3, 5));
    }

    [Fact]
    public void IsLarge_AndNodeCount_CountVisibleChildrenOnly()
    {
        var live = Live(Square(0, 0, 10), new EllipseShape { Width = 5, Height = 5 }, Square(0, 0, 3, visible: false));

        Assert.Equal(12, LiveShapeGeometry.NodeCount(live));
        Assert.False(LiveShapeGeometry.IsLarge(live));
    }

    [Fact]
    public void Compute_LargeShapeWithoutResult_IsNullUntilComputedNow()
    {
        var live = Live(Square(0, 0, 10), BigPath());

        Assert.True(LiveShapeGeometry.IsLarge(live));
        Assert.Null(LiveShapeGeometry.Compute(live));
        Assert.Null(LiveShapeGeometry.ToPath(live));
        Assert.False(LiveShapeGeometry.TryGetCached(live, out _));

        var computed = LiveShapeGeometry.ComputeNow(live);

        Assert.Same(computed, LiveShapeGeometry.Compute(live));
        Assert.True(LiveShapeGeometry.TryGetCached(live, out var cached));
        Assert.Same(computed, cached);
    }

    [Fact]
    public void Contains_LargeShapeWithoutResult_UsesTheChildren()
    {
        var live = Live(Square(0, 0, 10), BigPath());

        Assert.True(LiveShapeGeometry.Contains(live, 5, 5));
        Assert.False(LiveShapeGeometry.Contains(live, -500, -500));
    }

    [Fact]
    public void Prime_PutsInAResultAndIsNotOverwritten()
    {
        var live = Live(Square(0, 0, 10), BigPath());
        var other = Live(Square(0, 0, 10), Square(20, 0, 10));
        var first = LiveShapeGeometry.ComputeNow(other);

        LiveShapeGeometry.Prime(live, first);
        LiveShapeGeometry.Prime(live, LiveShapeGeometry.ComputeNow(Live(Square(1, 1, 3), Square(2, 2, 3))));

        Assert.Same(first, LiveShapeGeometry.Compute(live));
    }

    [Fact]
    public void ComputeNow_CancelledToken_ThrowsAndRemembersNothing()
    {
        var live = Live(Square(0, 0, 10), Square(5, 5, 10));
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => LiveShapeGeometry.ComputeNow(live, source.Token));

        Assert.False(LiveShapeGeometry.TryGetCached(live, out _));
    }

    [Fact]
    public void Compute_SameInputTwice_IsDeterministic()
    {
        var first = Live(Square(0, 0, 10), Square(3, 3, 4, Subtract), Square(8, 8, 6, Exclude));
        var second = first with { Children = first.Children };

        var a = LiveShapeGeometry.Compute(first)!.SubPaths;
        var b = LiveShapeGeometry.Compute(second)!.SubPaths;

        Assert.Equal(a.Count, b.Count);
        for (var i = 0; i < a.Count; i++)
        {
            Assert.Equal(a[i].Nodes, b[i].Nodes);
        }
    }

    // A closed path with more nodes than the background limit, small in size, so the box stays near the origin.
    private static PathShape BigPath()
    {
        var nodes = new List<DocumentNode>();
        var count = BooleanEngine.BackgroundNodeLimit + 10;
        for (var i = 0; i < count; i++)
        {
            var angle = 2 * Math.PI * i / count;
            nodes.Add(new DocumentNode(5 + 4 * Math.Cos(angle), 5 + 4 * Math.Sin(angle)));
        }

        return PathShape.Create(nodes, isClosed: true);
    }
}
