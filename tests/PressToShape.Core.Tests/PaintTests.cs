using System;
using System.Collections.Immutable;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class PaintTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private static LinearGradientPaint Linear(params GradientStop[] stops) => new()
    {
        Stops = [.. stops],
        Start = new BoxPoint(0, 0),
        End = new BoxPoint(0, 1),
    };

    [Fact]
    public void Equals_SameContent_IsTrue() =>
        Assert.Equal(Linear(new(0, Red), new(1, Blue)), Linear(new(0, Red), new(1, Blue)));

    [Fact]
    public void Equals_OtherStopOrGeometry_IsFalse()
    {
        var paint = Linear(new(0, Red), new(1, Blue));

        Assert.NotEqual(paint, Linear(new(0, Blue), new(1, Blue)));
        Assert.NotEqual(paint, paint with { End = new BoxPoint(1, 0) });
    }

    [Fact]
    public void Stops_Unsorted_AreSorted()
    {
        var paint = Linear(new(1, Blue), new(0, Red));

        Assert.Equal(Red, paint.FlatColor);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(GradientPaint.MaxStops + 1)]
    public void Stops_WrongCount_Throws(int count) =>
        Assert.Throws<ArgumentException>(() => Linear(new GradientStop[count]));

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    public void Stops_BadPosition_Throws(double position) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Linear(new(0, Red), new(position, Blue)));

    [Fact]
    public void Focal_OutsideEllipse_ThrowsAndCanBeClamped()
    {
        var radial = new RadialGradientPaint
        {
            Stops = [new(0, Red), new(1, Blue)],
            Center = new BoxPoint(0.5, 0.5),
            AxisX = new BoxPoint(0.5, 0),
            AxisY = new BoxPoint(0, 0.5),
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => radial with { Focal = new BoxPoint(1, 0) });
        Assert.Equal(new BoxPoint(RadialGradientPaint.MaxFocal, 0), RadialGradientPaint.ClampFocal(new BoxPoint(3, 0)));
    }
}
