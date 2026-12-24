using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class ClipGroupTreeTests
{
    private readonly RectangleShape _base = Box(20);
    private readonly RectangleShape _first = Box(100);
    private readonly RectangleShape _second = Box(10);
    private readonly GroupShape _group;
    private readonly Document _document;

    public ClipGroupTreeTests()
    {
        _group = new GroupShape { Children = [_base, _first, _second], Mask = new MaskSettings { Type = MaskType.Base } };
        var document = Document.Create("Layer");
        _document = document.AddShapes(document.Layers[0].Id, [_group]);
    }

    private static RectangleShape Box(double size) => new() { Width = size, Height = size };

    private static Guid[] Ids(Document document) => document.FindShape(document.Layers[0].Shapes[0].Id)!.Shape is GroupShape group
        ? [.. group.Children.Select(child => child.Id)]
        : [.. document.Layers[0].Shapes.Select(shape => shape.Id)];

    private Document Remove(params Shape[] shapes) => _document.RemoveShapes(shapes.Select(shape => shape.Id).ToHashSet());

    [Fact]
    public void RemoveShapes_Base_LeavesTheContent() =>
        Assert.Equal([_first.Id, _second.Id], Remove(_base).Layers[0].Shapes.Select(shape => shape.Id));

    [Fact]
    public void RemoveShapes_AllContent_LeavesTheBase() =>
        Assert.Equal([_base.Id], Remove(_first, _second).Layers[0].Shapes.Select(shape => shape.Id));

    [Fact]
    public void RemoveShapes_OneContent_KeepsTheGroup() => Assert.Equal([_base.Id, _second.Id], Ids(Remove(_first)));

    [Fact]
    public void Arrange_Content_StaysAboveTheBase() =>
        Assert.Equal([_base.Id, _second.Id, _first.Id], Ids(_document.Arrange(new HashSet<Guid> { _second.Id }, ArrangeType.ToBack)));

    [Fact]
    public void Arrange_Base_DoesNotMove() =>
        Assert.Equal([_base.Id, _first.Id, _second.Id], Ids(_document.Arrange(new HashSet<Guid> { _base.Id }, ArrangeType.ToFront)));

    [Fact]
    public void MoveAbove_TheBase_PutsContentAtTheBottomOfTheContent() =>
        Assert.Equal([_base.Id, _second.Id, _first.Id], Ids(_document.MoveAbove(_second.Id, _base.Id)));

    [Fact]
    public void AddShapes_ClipGroup_AddsOnTop()
    {
        var added = Box(5);

        Assert.Equal(added.Id, Ids(_document.AddShapes(_group.Id, [added]))[^1]);
    }

    [Theory]
    [InlineData(5, 3)]
    [InlineData(15, 2)]
    public void HitTest_InsideTheBase_GivesContentThenBase(double at, int hits)
    {
        var found = _document.HitTest(at, at);

        Assert.Equal(hits, found.Count);
        Assert.Equal(_base.Id, found[^1].Id);
    }

    [Fact]
    public void HitTest_OutsideTheBase_HitsNothing() => Assert.Empty(_document.HitTest(50, 50));
}
