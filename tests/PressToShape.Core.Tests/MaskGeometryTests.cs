using System.Collections.Immutable;
using PressToShape.Core.Generators;
using PressToShape.Core.Masking;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class MaskGeometryTests
{
    private static RectangleShape Box(double x, double y, double width, double height, bool visible = true) =>
        new() { X = x, Y = y, Width = width, Height = height, IsVisible = visible };

    private static GroupShape Masked(MaskSettings settings, Shape content, Shape mask) => new() { Children = [content, mask], Mask = settings };

    [Theory]
    [InlineData(MaskType.Clipping, false, true, false)]
    [InlineData(MaskType.Clipping, true, false, true)]
    [InlineData(MaskType.Opacity, false, true, false)]
    [InlineData(MaskType.Opacity, true, true, true)]
    public void Contains_TypeAndInvert_LimitsContent(MaskType type, bool invert, bool insideMask, bool outsideMask)
    {
        var group = Masked(new MaskSettings { Type = type, Invert = invert }, Box(0, 0, 100, 100), Box(0, 0, 50, 50));

        Assert.Equal(insideMask, group.Contains(25, 25));
        Assert.Equal(outsideMask, group.Contains(75, 75));
    }

    [Fact]
    public void Contains_OutsideContent_IsFalse()
    {
        var group = Masked(new MaskSettings { Invert = true }, Box(0, 0, 10, 10), Box(50, 50, 10, 10));

        Assert.False(group.Contains(55, 55));
    }

    [Fact]
    public void Contains_HiddenMask_IsContent()
    {
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), Box(0, 0, 50, 50, visible: false));

        Assert.True(group.Contains(75, 75));
    }

    [Fact]
    public void Covers_GroupMask_IsUnionOfVisibleParts()
    {
        var mask = new GroupShape { Children = [Box(0, 0, 10, 10), Box(20, 0, 10, 10), Box(40, 0, 10, 10, visible: false)] };
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), mask);

        Assert.True(group.Contains(5, 5));
        Assert.True(group.Contains(25, 5));
        Assert.False(group.Contains(15, 5));
        Assert.False(group.Contains(45, 5));
    }

    [Fact]
    public void Covers_NestedMask_IsItsVisibleArea()
    {
        var inner = Masked(new MaskSettings(), Box(0, 0, 100, 100), Box(0, 0, 50, 50));
        var outer = Masked(new MaskSettings(), Box(0, 0, 100, 100), inner);

        Assert.True(outer.Contains(25, 25));
        Assert.False(outer.Contains(75, 75));
    }

    [Fact]
    public void Covers_MirrorMask_UsesReflection()
    {
        var mirror = new GroupShape
        {
            Children = [Box(0, 0, 10, 10)],
            Mirror = new MirrorSettings { X = 20, JoinHalves = false },
        };
        var group = Masked(new MaskSettings(), Box(0, 0, 100, 100), mirror);

        Assert.True(group.Contains(35, 5));
        Assert.False(group.Contains(20, 5));
    }

    [Fact]
    public void Covers_GeneratorMask_UsesCopies()
    {
        var generator = new GroupShape
        {
            Children = ImmutableArray.Create<Shape>(Box(0, 0, 10, 10)),
            Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 30 },
        };
        var group = Masked(new MaskSettings(), Box(-100, -100, 300, 300), generator);

        Assert.True(group.Contains(generator.X + generator.Width - 1, generator.CenterY));
        Assert.False(group.Contains(generator.CenterX, generator.CenterY));
    }
}
