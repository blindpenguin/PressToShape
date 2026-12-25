using System;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public sealed class StrokeDashTests
{
    [Fact]
    public void Default_IsSolid_WithoutAPattern()
    {
        Assert.Equal(StrokeDash.Solid, Appearance.Default.Dash);
        Assert.Empty(StrokeDash.Solid.Pattern(StrokeCapType.Flat));
    }

    [Theory]
    [InlineData(StrokeCapType.Flat, new double[] { 4, 2, 1, 2 })]
    [InlineData(StrokeCapType.Round, new double[] { 4, 2, 0, 2 })]
    [InlineData(StrokeCapType.Square, new double[] { 4, 2, 0, 2 })]
    public void DashDot_TheDotFollowsTheCap(StrokeCapType cap, double[] pattern)
    {
        Assert.Equal(pattern, StrokeDash.DashDot.Pattern(cap));
        Assert.Equal(cap, StrokeDash.DashDot.CapFor(cap));
    }

    [Fact]
    public void Dashed_AndDotted_HaveTheirPatterns_AndDotsAreRound()
    {
        Assert.Equal([4d, 2d], StrokeDash.Dashed.Pattern(StrokeCapType.Flat));
        Assert.Equal([0d, 3d], StrokeDash.Dotted.Pattern(StrokeCapType.Flat));
        Assert.Equal(StrokeCapType.Round, StrokeDash.Dotted.CapFor(StrokeCapType.Flat));
        Assert.Equal(StrokeCapType.Flat, StrokeDash.Dashed.CapFor(StrokeCapType.Flat));
    }

    [Fact]
    public void ToCustom_StartsWithTheLengthsOfTheStyleBefore()
    {
        Assert.Equal(StrokeDash.Custom(4, 2), StrokeDash.Solid.ToCustom());
        Assert.Equal(StrokeDash.Custom(4, 2), StrokeDash.DashDot.ToCustom());
        Assert.Equal(StrokeDash.Custom(1, 2), StrokeDash.Dotted.ToCustom());
        Assert.Equal(StrokeDash.Custom(7, 3), StrokeDash.Custom(7, 3).ToCustom());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 101)]
    [InlineData(double.NaN, 1)]
    public void Custom_OutsideTheLimits_Throws(double dash, double gap) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => StrokeDash.Custom(dash, gap));
}
