using System;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class WidthProfileTests
{
    [Fact]
    public void FactorAt_NoPoints_IsPlain()
    {
        var profile = new WidthProfile([], 100, isClosed: false);

        Assert.Equal(1, profile.FactorAt(40));
    }

    [Fact]
    public void FactorAt_OnePointInTheMiddle_LeavesOpenEndsPlain()
    {
        var profile = new WidthProfile([(50, 3)], 100, isClosed: false);

        Assert.Equal(1, profile.FactorAt(0));
        Assert.Equal(3, profile.FactorAt(50));
        Assert.Equal(1, profile.FactorAt(100));
        Assert.InRange(profile.FactorAt(25), 1, 3);
    }

    [Fact]
    public void FactorAt_PointsAtTheEnds_ReachZeroWithoutGoingBelow()
    {
        var profile = new WidthProfile([(0, 0), (10, 1), (90, 1), (100, 0)], 100, isClosed: false);

        for (var length = 0.0; length <= 100; length += 0.5)
        {
            Assert.InRange(profile.FactorAt(length), 0, 1);
        }

        Assert.Equal(0, profile.FactorAt(0));
    }

    [Fact]
    public void FactorAt_SinglePointOnClosedLine_FadesToPlainHalfALapAway()
    {
        var profile = new WidthProfile([(10, 2)], 100, isClosed: true);

        Assert.Equal(1, profile.FactorAt(60), 6);
        Assert.Equal(profile.FactorAt(0), profile.FactorAt(100), 6);
        Assert.Equal(profile.FactorAt(5), profile.FactorAt(15), 6);
    }

    [Fact]
    public void FactorAt_ClosedLine_FlowsAcrossTheStart()
    {
        var profile = new WidthProfile([(10, 3), (50, 1), (90, 3)], 100, isClosed: true);

        Assert.Equal(3, profile.FactorAt(0), 6);
    }

    [Fact]
    public void ArcLengths_PositionAndLength_AreInverse()
    {
        var lengths = new ArcLengths([Line(0, 10), Line(10, 40)]);

        Assert.Equal(40, lengths.Total, 6);
        Assert.Equal(25, lengths.LengthAt(1.5), 6);
        Assert.Equal(1.5, lengths.PositionAt(25), 6);
        Assert.Equal(0.5, lengths.ShareAt(1, lengths.ParameterAt(1, 0.5)), 6);
    }

    [Theory]
    [InlineData(2.0)]
    [InlineData(-0.1)]
    public void Widths_OffTheLine_AreRejected(double position)
    {
        var line = new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0)]);

        Assert.ThrowsAny<ArgumentException>(() => line with { Widths = [new WidthPoint(position, 1)] });
    }

    [Fact]
    public void Widths_OutOfOrder_AreRejected()
    {
        var line = new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0)]);

        Assert.Throws<ArgumentException>(() => line with { Widths = [new WidthPoint(0.5, 1), new WidthPoint(0.2, 1)] });
    }

    private static Cubic Line(double from, double to) => new((from, 0), (from, 0), (to, 0), (to, 0));
}
