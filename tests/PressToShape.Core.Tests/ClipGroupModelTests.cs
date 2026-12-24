using System.Linq;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class ClipGroupModelTests
{
    private readonly RectangleShape _base = new() { X = 10, Y = 10, Width = 20, Height = 20 };
    private readonly RectangleShape _content = new() { X = 0, Y = 0, Width = 100, Height = 15 };

    private GroupShape Clip(Shape? bottom = null) => new() { Children = [bottom ?? _base, _content], Mask = new MaskSettings { Type = MaskType.Base } };

    [Fact]
    public void MaskChild_ClipGroup_IsTheBottomChild()
    {
        var group = Clip();

        Assert.Same(_base, group.MaskChild);
        Assert.Equal([_content.Id], group.ContentChildren.Select(child => child.Id));
    }

    [Fact]
    public void Bounds_ClipGroup_AreThoseOfTheBase() => Assert.Equal(_base.Bounds, Clip().Bounds);

    [Theory]
    [InlineData(20, 12, true)]
    [InlineData(20, 25, true)]
    [InlineData(50, 5, false)]
    public void Covers_ClipGroup_FollowsTheBase(double x, double y, bool expected) => Assert.Equal(expected, Clip().Contains(x, y));

    [Fact]
    public void Covers_HiddenBase_IsNothing() => Assert.False(Clip(_base with { IsVisible = false }).Contains(20, 12));
}
