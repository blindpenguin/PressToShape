using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class LiveShapeMakeAddTests
{
    private static readonly Guid LiveId = new("77777777-7777-7777-7777-777777777777");

    private static RectangleShape Rect(double x, double y, double size = 10) => new() { X = x, Y = y, Width = size, Height = size };

    private static Document Build(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document.AddShapes(document.Layers[0].Id, shapes);
    }

    private static PathOperationResult Make(Document document, PathOperationType operation, params Shape[] operands) =>
        LiveShapeOperations.Make(document, [.. operands.Select(shape => shape.Id)], operation, LiveId);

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
    public void Make_TwoRectangles_ReplacesThemWithOneLiveShape()
    {
        var a = Rect(0, 0, 100);
        var b = Rect(50, 50, 100);

        var result = Make(Build(a, b), PathOperationType.Difference, a, b);

        Assert.True(result.Succeeded);
        Assert.Equal([LiveId], result.NewShapeIds);
        var live = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.True(live.IsLive);
        Assert.Equal(LiveId, live.Id);
        Assert.Equal([a.Id, b.Id], live.Children.Select(child => child.Id));
    }

    [Fact]
    public void Make_SetsTheOperations_BottomIsUnionOthersTheChosenOne()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var c = Rect(8, 8);

        var live = (GroupShape)Make(Build(a, b, c), PathOperationType.Exclusion, a, b, c).Document!.Layers[0].Shapes[0];

        Assert.Equal(
            [PathOperationType.Union, PathOperationType.Exclusion, PathOperationType.Exclusion],
            live.Children.Select(child => child.LiveOperation));
    }

    [Theory]
    [InlineData(PathOperationType.Union)]
    [InlineData(PathOperationType.Difference)]
    [InlineData(PathOperationType.Intersection)]
    [InlineData(PathOperationType.Exclusion)]
    public void Make_ResultIsTheSameAsTheDestructiveOperation(PathOperationType operation)
    {
        var a = Rect(0, 0, 100);
        var b = new EllipseShape { X = 50, Y = 20, Width = 100, Height = 60 };
        var c = Rect(30, 30, 40);
        var document = Build(a, b, c);

        var live = (GroupShape)Make(document, operation, a, b, c).Document!.Layers[0].Shapes[0];
        var baked = PathShapeOperations.Boolean(document, [a.Id, b.Id, c.Id], operation, Guid.NewGuid());

        var expected = (PathShape)baked.Document!.Layers[0].Shapes[0];
        Assert.Equal(Area(expected), Area(LiveShapeGeometry.ToPath(live)), 3);
    }

    [Fact]
    public void Make_OperandsGivenInAnyOrder_BottomChildIsTheLowestInTheDocument()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);

        var live = (GroupShape)LiveShapeOperations.Make(Build(a, b), [b.Id, a.Id], PathOperationType.Difference, LiveId).Document!.Layers[0].Shapes[0];

        Assert.Equal([a.Id, b.Id], live.Children.Select(child => child.Id));
        Assert.Equal(PathOperationType.Union, live.Children[0].LiveOperation);
    }

    [Fact]
    public void Make_LiveShapeTakesThePlaceOfTheBottomOperandInTheStack()
    {
        var below = Rect(200, 0);
        var a = Rect(0, 0);
        var between = Rect(300, 0);
        var b = Rect(5, 5);
        var above = Rect(400, 0);

        var result = Make(Build(below, a, between, b, above), PathOperationType.Union, a, b);

        Assert.Equal([below.Id, LiveId, between.Id, above.Id], result.Document!.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Make_StartsWithTheAppearanceOfTheBottomOperandAndKeepsTheChildrensOwn()
    {
        var bottomLook = new Appearance { Fill = Color.FromRgb(10, 20, 30), StrokeWidth = 3 };
        var topLook = new Appearance { Fill = Color.FromRgb(200, 0, 0), StrokeWidth = 7 };
        var bottom = Rect(0, 0) with { Appearance = bottomLook, Name = "Bottom" };
        var top = Rect(5, 5) with { Appearance = topLook };

        var live = (GroupShape)Make(Build(bottom, top), PathOperationType.Difference, bottom, top).Document!.Layers[0].Shapes[0];

        Assert.Equal(bottomLook, live.Appearance);
        Assert.Equal(string.Empty, live.Name);
        Assert.Equal(bottomLook, live.Children[0].Appearance);
        Assert.Equal(topLook, live.Children[1].Appearance);
        Assert.Equal("Bottom", live.Children[0].Name);
    }

    [Fact]
    public void Make_OperandsInDifferentLayers_LiveShapeIsInTheLayerOfTheBottomOperand()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var document = Document.Create("Lower");
        document = document.AddLayer(new Layer { Name = "Upper" });
        document = document.AddShape(document.Layers[0].Id, a).AddShape(document.Layers[1].Id, b);

        var result = Make(document, PathOperationType.Union, a, b);

        Assert.Equal(LiveId, Assert.Single(result.Document!.Layers[0].Shapes).Id);
        Assert.Empty(result.Document.Layers[1].Shapes);
    }

    [Fact]
    public void Make_BottomOperandInAGroup_LiveShapeStaysInThatGroup()
    {
        var bottom = Rect(0, 0);
        var other = Rect(100, 100);
        var top = Rect(5, 5);

        var result = Make(Build(new GroupShape { Children = [bottom, other] }, top), PathOperationType.Union, bottom, top);

        var kept = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.False(kept.IsLive);
        Assert.Equal([LiveId, other.Id], kept.Children.Select(child => child.Id));
    }

    [Fact]
    public void Make_RotatedChild_KeepsItsRotation()
    {
        var a = Rect(0, 0, 20);
        var b = Rect(10, 10, 20) with { Rotation = 30 };

        var live = (GroupShape)Make(Build(a, b), PathOperationType.Union, a, b).Document!.Layers[0].Shapes[0];

        Assert.Equal(30, live.Children[1].Rotation);
    }

    [Fact]
    public void Make_DoesNotChangeTheInputDocument()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var document = Build(a, b);

        Make(document, PathOperationType.Union, a, b);

        Assert.Equal([a.Id, b.Id], document.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Make_FewerThanTwoOrRepeatedIds_IsInvalid()
    {
        var a = Rect(0, 0);
        var document = Build(a, Rect(5, 5));

        Assert.Equal(PathOperationFailure.Invalid, Make(document, PathOperationType.Union, a).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Make(document, [a.Id, a.Id], PathOperationType.Union, LiveId).Failure);
    }

    [Fact]
    public void Make_UnknownId_IsInvalid()
    {
        var a = Rect(0, 0);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Make(Build(a), [a.Id, Guid.NewGuid()], PathOperationType.Union, LiveId).Failure);
    }

    [Fact]
    public void Make_GroupTextOpenPathOrLiveShape_IsInvalid()
    {
        var plain = Rect(5, 5);
        Shape[] refused =
        [
            new GroupShape { Children = [Rect(0, 0)] },
            new TextShape { Width = 20, Height = 10, Text = "A" },
            PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 10)]),
            new GroupShape { IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] },
        ];

        foreach (var shape in refused)
        {
            Assert.Equal(PathOperationFailure.Invalid, Make(Build(shape, plain), PathOperationType.Union, shape, plain).Failure);
        }
    }

    [Fact]
    public void Make_ClosedPathOperand_IsAccepted()
    {
        var triangle = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(20, 0), new DocumentNode(0, 20)], isClosed: true);
        var other = Rect(5, 5);

        Assert.True(Make(Build(triangle, other), PathOperationType.Union, triangle, other).Succeeded);
    }

    [Fact]
    public void Make_LockedHiddenOrOperandOfALockedGroup_IsInvalid()
    {
        var plain = Rect(5, 5);
        var locked = Rect(0, 0) with { IsLocked = true };
        var hidden = Rect(0, 0) with { IsVisible = false };
        var inLockedGroup = Rect(0, 0);

        Assert.Equal(PathOperationFailure.Invalid, Make(Build(locked, plain), PathOperationType.Union, locked, plain).Failure);
        Assert.Equal(PathOperationFailure.Invalid, Make(Build(hidden, plain), PathOperationType.Union, hidden, plain).Failure);
        Assert.Equal(PathOperationFailure.Invalid, Make(Build(new GroupShape { Children = [inLockedGroup], IsLocked = true }, plain), PathOperationType.Union, inLockedGroup, plain).Failure);
    }

    [Fact]
    public void Make_ChildOfALiveShape_IsInvalid()
    {
        var inside = Rect(0, 0);
        var plain = Rect(50, 50);
        var live = new GroupShape { IsLive = true, Children = [inside, Rect(3, 3)] };

        Assert.Equal(PathOperationFailure.Invalid, Make(Build(live, plain), PathOperationType.Union, inside, plain).Failure);
    }

    [Fact]
    public void Make_UndefinedOperation_Throws()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => Make(Build(a, b), (PathOperationType)9, a, b));
    }

    [Fact]
    public void Make_Undo_RestoresTheOperandsAndTheirOrder()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var c = Rect(100, 100);
        var document = Build(a, c, b);
        var history = new PressToShape.Core.History.DocumentHistory(document);

        var result = Make(document, PathOperationType.Union, a, b);
        history.Record(PressToShape.Core.History.HistoryStepType.PasteShapes, result.Document!);

        Assert.Equal([a.Id, c.Id, b.Id], history.Undo()!.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Add_Shapes_AreAppendedAsTopChildrenInStackingOrder()
    {
        var a = Rect(0, 0);
        var b = Rect(5, 5);
        var x = Rect(200, 0);
        var y = Rect(300, 0);
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [a, b] };
        var document = Build(live, y, x);

        var result = LiveShapeOperations.Add(document, LiveId, [x.Id, y.Id], PathOperationType.Difference);

        Assert.True(result.Succeeded);
        Assert.Equal([LiveId], result.NewShapeIds);
        var changed = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.True(changed.IsLive);
        Assert.Equal([a.Id, b.Id, y.Id, x.Id], changed.Children.Select(child => child.Id));
        Assert.Equal(PathOperationType.Difference, changed.Children[2].LiveOperation);
        Assert.Equal(PathOperationType.Difference, changed.Children[3].LiveOperation);
        Assert.Equal(PathOperationType.Union, changed.Children[0].LiveOperation);
    }

    [Fact]
    public void Add_SingleShape_IsEnough()
    {
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] };
        var x = Rect(200, 0);

        Assert.True(LiveShapeOperations.Add(Build(live, x), LiveId, [x.Id], PathOperationType.Union).Succeeded);
    }

    [Fact]
    public void Add_KeepsTheLiveShapeInPlaceAndItsAppearance()
    {
        var below = Rect(500, 0);
        var look = new Appearance { StrokeWidth = 9 };
        var live = new GroupShape { Id = LiveId, IsLive = true, Appearance = look, Children = [Rect(0, 0), Rect(3, 3)] };
        var x = Rect(200, 0);
        var above = Rect(600, 0);

        var result = LiveShapeOperations.Add(Build(below, live, x, above), LiveId, [x.Id], PathOperationType.Union);

        Assert.Equal([below.Id, LiveId, above.Id], result.Document!.Layers[0].Shapes.Select(shape => shape.Id));
        Assert.Equal(look, ((GroupShape)result.Document.Layers[0].Shapes[1]).Appearance);
    }

    [Fact]
    public void Add_ShapeFromAGroup_LeavesTheGroup()
    {
        var inGroup = Rect(200, 0);
        var stays = Rect(300, 0);
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] };

        var result = LiveShapeOperations.Add(Build(live, new GroupShape { Children = [inGroup, stays] }), LiveId, [inGroup.Id], PathOperationType.Union);

        var group = Assert.IsType<GroupShape>(result.Document!.Layers[0].Shapes[1]);
        Assert.Equal([stays.Id], group.Children.Select(child => child.Id));
    }

    [Fact]
    public void Add_LiveShapeInsideAGroup_UpdatesTheGroupBox()
    {
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] };
        var x = Rect(500, 0);
        var outer = new GroupShape { Children = [live] };

        var result = LiveShapeOperations.Add(Build(outer, x), LiveId, [x.Id], PathOperationType.Union);

        var changed = Assert.IsType<GroupShape>(Assert.Single(result.Document!.Layers[0].Shapes));
        Assert.Equal(510, changed.Width);
    }

    [Fact]
    public void Add_RefusedCases_AreInvalid()
    {
        var a = Rect(0, 0);
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [a, Rect(3, 3)] };
        var x = Rect(200, 0);
        var plainGroup = new GroupShape { Id = Guid.NewGuid(), Children = [Rect(400, 0)] };
        var text = new TextShape { Width = 20, Height = 10, Text = "A" };
        var open = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(10, 10)]);
        var otherLive = new GroupShape { IsLive = true, Children = [Rect(700, 0), Rect(703, 3)] };
        var document = Build(live, x, plainGroup, text, open, otherLive);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [plainGroup.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [text.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [open.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [otherLive.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [LiveId], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [a.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, x.Id, [a.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, Guid.NewGuid(), [x.Id], PathOperationType.Union).Failure);
    }

    [Fact]
    public void Add_LockedOrHiddenLiveShapeOrShape_IsInvalid()
    {
        var x = Rect(200, 0);
        var lockedLive = new GroupShape { Id = LiveId, IsLive = true, IsLocked = true, Children = [Rect(0, 0), Rect(3, 3)] };
        var hiddenLive = new GroupShape { Id = Guid.NewGuid(), IsLive = true, IsVisible = false, Children = [Rect(0, 0), Rect(3, 3)] };
        var lockedShape = Rect(300, 0) with { IsLocked = true };
        var live = new GroupShape { Id = Guid.NewGuid(), IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] };
        var document = Build(lockedLive, hiddenLive, live, x, lockedShape);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, LiveId, [x.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, hiddenLive.Id, [x.Id], PathOperationType.Union).Failure);
        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(document, live.Id, [lockedShape.Id], PathOperationType.Union).Failure);
    }

    [Fact]
    public void Add_TooManyChildren_IsInvalid()
    {
        var children = Enumerable.Range(0, GroupShape.MaxLiveChildren).Select(i => (Shape)Rect(i, 0)).ToArray();
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [.. children] };
        var x = Rect(5000, 0);

        Assert.Equal(PathOperationFailure.Invalid, LiveShapeOperations.Add(Build(live, x), LiveId, [x.Id], PathOperationType.Union).Failure);
    }

    [Fact]
    public void Add_DoesNotChangeTheInputDocument()
    {
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [Rect(0, 0), Rect(3, 3)] };
        var x = Rect(200, 0);
        var document = Build(live, x);

        LiveShapeOperations.Add(document, LiveId, [x.Id], PathOperationType.Union);

        Assert.Equal([LiveId, x.Id], document.Layers[0].Shapes.Select(shape => shape.Id));
    }

    [Fact]
    public void Add_AddedShapeChangesTheResult()
    {
        var live = new GroupShape { Id = LiveId, IsLive = true, Children = [Rect(0, 0, 100), Rect(300, 0, 10)] };
        var cutter = Rect(30, 30, 40);
        var document = Build(live, cutter);

        var result = LiveShapeOperations.Add(document, LiveId, [cutter.Id], PathOperationType.Difference);

        var changed = (GroupShape)result.Document!.Layers[0].Shapes[0];
        Assert.Equal(10_000 + 100 - 1_600, Area(LiveShapeGeometry.ToPath(changed)), 3);
    }
}
