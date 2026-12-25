using System;
using PressToShape.Core.Geometry;
using Xunit;

namespace PressToShape.Core.Tests.Geometry;

public sealed class PointMathTests
{
    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(90, 1, 0)]
    [InlineData(180, 0, -1)]
    [InlineData(270, -1, 0)]
    [InlineData(-90, -1, 0)]
    [InlineData(450, 1, 0)]
    public void SinCos_QuarterTurn_IsExact(double degrees, double sin, double cos)
    {
        Assert.Equal((sin, cos), PointMath.SinCos(degrees));
    }

    [Theory]
    [InlineData(30)]
    [InlineData(-137.5)]
    [InlineData(1234.25)]
    public void Rotate_AnyAngle_EqualsTheRotationMatrix(double degrees)
    {
        var radians = degrees * Math.PI / 180;

        var (x, y) = PointMath.Rotate(3, 4, degrees);

        Assert.Equal(3 * Math.Cos(radians) - 4 * Math.Sin(radians), x, 12);
        Assert.Equal(3 * Math.Sin(radians) + 4 * Math.Cos(radians), y, 12);
    }

    [Fact]
    public void Rotate_QuarterTurn_TurnsClockwiseOnTheScreen()
    {
        Assert.Equal((0.0, 1.0), PointMath.Rotate(1, 0, 90));
    }

    [Fact]
    public void Distance_TwoPoints_IsTheEuclideanDistance()
    {
        Assert.Equal(5, PointMath.Distance(1, 2, 4, 6));
        Assert.Equal(5, PointMath.Length(-3, 4));
    }
}
