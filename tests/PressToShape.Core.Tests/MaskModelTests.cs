using System;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskModelTests
{
    private static RectangleShape Box(double x, double y, double width, double height, bool visible = true) =>
        new() { X = x, Y = y, Width = width, Height = height, IsVisible = visible };

    private static GroupShape Masked(MaskSettings settings, params Shape[] children) => new() { Children = [.. children], Mask = settings };

    [Fact]
    public void Bounds_Clipping_IsOverlapOfContentAndMask()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), Box(50, 20, 100, 40));

        Assert.Equal(new Bounds(50, 20, 50, 40), group.Bounds);
    }

    [Theory]
    [InlineData(MaskType.Clipping)]
    [InlineData(MaskType.Opacity)]
    public void Bounds_Inverted_IsContent(MaskType type)
    {
        var group = Masked(new MaskSettings { Type = type, Invert = true }, Box(0, 0, 100, 100), Box(50, 20, 100, 40));

        Assert.Equal(new Bounds(0, 0, 100, 100), group.Bounds);
    }

    [Fact]
    public void Bounds_NoOverlap_IsMask()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 10, 10), Box(50, 20, 30, 40));

        Assert.Equal(new Bounds(50, 20, 30, 40), group.Bounds);
    }

    [Fact]
    public void Bounds_HiddenMask_IsContent()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), Box(50, 20, 10, 10, visible: false));

        Assert.Equal(new Bounds(0, 0, 100, 100), group.Bounds);
    }

    [Fact]
    public void Bounds_HiddenContent_IsLeftOut()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100, visible: false), Box(20, 20, 20, 20), Box(0, 0, 200, 200));

        Assert.Equal(new Bounds(20, 20, 20, 20), group.Bounds);
    }

    [Fact]
    public void Bounds_ChildrenChanged_Follows()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), Box(50, 20, 100, 40));

        var moved = group with { Children = [group.Children[0], Box(10, 10, 20, 20)] };

        Assert.Equal(new Bounds(10, 10, 20, 20), moved.Bounds);
    }

    [Fact]
    public void Leaves_MaskGroup_IsOneLeaf()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 1, 1), Box(0, 0, 1, 1));

        Assert.False(group.IsPlain);
        Assert.Same(group, Assert.Single(group.Leaves()));
    }

    [Fact]
    public void Mask_OnMirror_Throws()
    {
        var mirror = new GroupShape { Children = [Box(0, 0, 1, 1), Box(2, 2, 1, 1)], Mirror = new MirrorSettings() };

        Assert.Throws<ArgumentException>(() => mirror with { Mask = new MaskSettings() });
    }

    [Fact]
    public void Document_MaskGroupWithOneChild_Throws()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 1, 1));
        var document = Document.Create("Layer");
        var layer = document.Layers[0] with { Shapes = [group] };

        Assert.Throws<ArgumentException>(() => document with { Layers = [layer] });
    }

    [Fact]
    public void MaskSettings_UnknownType_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new MaskSettings { Type = (MaskType)9 });
}
