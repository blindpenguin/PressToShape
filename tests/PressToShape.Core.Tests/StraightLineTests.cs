using System;
using PressToShape.Core.Geometry;
using Xunit;

namespace PressToShape.Core.Tests;

public class StraightLineTests
{
    private static (double X, double Y) At(double degrees, double length = 100) =>
        (length * Math.Cos(degrees * Math.PI / 180), length * Math.Sin(degrees * Math.PI / 180));

    [Theory]
    [InlineData(2.9, 0)]
    [InlineData(-2.9, 0)]
    [InlineData(43, 45)]
    [InlineData(91, 90)]
    [InlineData(134, 135)]
    [InlineData(-179, 180)]
    [InlineData(-133, -135)]
    [InlineData(-92, -90)]
    [InlineData(-44, -45)]
    public void End_NearAStep_TurnsToItAndKeepsTheLength(double degrees, double expected)
    {
        var end = StraightLine.End((0, 0), At(degrees));

        Assert.Equal(At(expected).X, end.X, 6);
        Assert.Equal(At(expected).Y, end.Y, 6);
    }

    [Theory]
    [InlineData(3.1)]
    [InlineData(20)]
    [InlineData(-48.5)]
    public void End_AwayFromEveryStep_IsThePointer(double degrees)
    {
        var pointer = At(degrees);

        Assert.Equal(pointer, StraightLine.End((0, 0), pointer));
    }

    [Fact]
    public void Points_AreEvenlySpacedAndIncludeBothEnds()
    {
        var points = StraightLine.Points((10, 0), (20, 0), 3);

        Assert.Equal([(10, 0), (12.5, 0), (15, 0), (17.5, 0), (20, 0)], points);
    }

    [Fact]
    public void Points_WithoutLength_AreTheStartAndTheEnd() => Assert.Equal(2, StraightLine.Points((5, 5), (5, 5), 2).Count);
}
