using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskTreeTests
{
    private static RectangleShape Box(double x, double y, double width, double height) => new() { X = x, Y = y, Width = width, Height = height };

    private static GroupShape Masked(params Shape[] children) => new() { Children = [.. children], Mask = new MaskSettings() };

    private static Document With(params Shape[] shapes)
    {
        var document = Document.Create("Layer");
        return document with { Layers = [document.Layers[0] with { Shapes = [.. shapes] }] };
    }

    private static IEnumerable<Guid> Ids(IEnumerable<Shape> shapes) => shapes.Select(shape => shape.Id);

    [Fact]
    public void HitTest_NotEntered_HitsVisibleContentOnly()
    {
        var content = Box(0, 0, 100, 100);
        var document = With(Masked(content, Box(0, 0, 50, 50)));

        Assert.Equal([content.Id], Ids(document.HitTest(25, 25)));
        Assert.Empty(document.HitTest(75, 75));
    }

    [Fact]
    public void HitTest_Entered_HitsClippedContentAndMaskLast()
    {
        var content = Box(0, 0, 100, 100);
        var mask = Box(0, 0, 50, 50);
        var group = Masked(content, mask);
        var document = With(group);

        Assert.Equal([content.Id, mask.Id], Ids(document.HitTest(25, 25, group.Id)));
        Assert.Equal([content.Id], Ids(document.HitTest(75, 75, group.Id)));
    }

    [Fact]
    public void RemoveShapes_Mask_LeavesContentInPlace()
    {
        var below = Box(0, 0, 1, 1);
        var (first, second, mask) = (Box(0, 0, 1, 1), Box(0, 0, 1, 1), Box(0, 0, 1, 1));
        var above = Box(0, 0, 1, 1);
        var document = With(below, Masked(first, second, mask), above);

        var result = document.RemoveShapes(new HashSet<Guid> { mask.Id });

        Assert.Equal([below.Id, first.Id, second.Id, above.Id], Ids(result.Layers[0].Shapes));
    }

    [Fact]
    public void RemoveShapes_AllContent_RemovesGroupWithMask()
    {
        var (first, second) = (Box(0, 0, 1, 1), Box(0, 0, 1, 1));
        var document = With(Masked(first, second, Box(0, 0, 1, 1)));

        var result = document.RemoveShapes(new HashSet<Guid> { first.Id, second.Id });

        Assert.Empty(result.Layers[0].Shapes);
    }

    [Fact]
    public void RemoveShapes_SomeContent_KeepsMaskGroup()
    {
        var first = Box(0, 0, 1, 1);
        var document = With(Masked(first, Box(0, 0, 1, 1), Box(0, 0, 1, 1)));

        var result = document.RemoveShapes(new HashSet<Guid> { first.Id });

        var group = Assert.IsType<GroupShape>(Assert.Single(result.Layers[0].Shapes));
        Assert.Equal(2, group.Children.Length);
    }

    [Fact]
    public void RemoveShapes_MaskOfAnInnerMaskThatIsTheOuterMask_KeepsOuterMask()
    {
        var innerMask = Box(0, 0, 1, 1);
        var inner = Masked(Box(0, 0, 1, 1), Box(0, 0, 1, 1), innerMask);
        var content = Box(0, 0, 1, 1);
        var document = With(Masked(content, inner));

        var result = document.RemoveShapes(new HashSet<Guid> { innerMask.Id });

        var outer = Assert.IsType<GroupShape>(Assert.Single(result.Layers[0].Shapes));
        var kept = Assert.IsType<GroupShape>(outer.Children[^1]);
        Assert.Equal(inner.Id, kept.Id);
        Assert.True(kept.IsPlain);
        Assert.Equal(2, kept.Children.Length);
    }
}
