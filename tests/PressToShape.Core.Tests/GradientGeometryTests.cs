using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class GradientGeometryTests
{
    private static readonly Color Black = Color.FromRgb(0, 0, 0);
    private static readonly Color White = Color.FromRgb(255, 255, 255);
    private static readonly Bounds Box = new(10, 20, 100, 50);

    private static LinearGradientPaint Linear => new() { Stops = [new(0, Black), new(1, White)], Start = new(0, 0.5), End = new(1, 0.5) };

    private static RadialGradientPaint Radial(BoxPoint focal) => new()
    {
        Stops = [new(0, Black), new(1, White)],
        Center = new(0.5, 0.5),
        AxisX = new(0.5, 0),
        AxisY = new(0, 0.5),
        Focal = focal,
    };

    [Theory]
    [InlineData(0, 0)]
    [InlineData(60, 128)]
    [InlineData(200, 255)]
    public void ColorAt_Linear_InterpolatesAndPads(double x, byte red) => Assert.Equal(red, GradientGeometry.ColorAt(Linear, Box, 0, x, 30).R);

    [Fact]
    public void ColorAt_RotatedShape_TurnsTheGradient() =>
        Assert.Equal(64, GradientGeometry.ColorAt(Linear, Box, 90, 60, 20).R);

    [Fact]
    public void ColorAt_Radial_GrowsFromTheCenter()
    {
        var radial = Radial(new(0, 0));

        Assert.Equal(0, GradientGeometry.ColorAt(radial, Box, 0, 60, 45).R);
        Assert.Equal(128, GradientGeometry.ColorAt(radial, Box, 0, 85, 45).R);
        Assert.Equal(128, GradientGeometry.ColorAt(radial, Box, 0, 60, 57.5).R);
    }

    [Fact]
    public void ColorAt_RadialFocal_StartsAtTheFocalPoint() =>
        Assert.Equal(0, GradientGeometry.ColorAt(Radial(new(0.5, 0)), Box, 0, 85, 45).R);

    [Fact]
    public void Default_Box_FadesFromTopToBottom()
    {
        var paint = Assert.IsType<LinearGradientPaint>(GradientGeometry.Default(isRadial: false, Black, Box));

        Assert.Equal(new BoxPoint(0.5, 1), paint.End);
        Assert.Equal(0, paint.Stops[1].Color.A);
    }

    [Fact]
    public void Default_FlatLine_RunsAlongTheLine()
    {
        var box = new Bounds(0, 5, 100, 0);
        var paint = GradientGeometry.Default(isRadial: false, Black, box);

        Assert.Equal(255, GradientGeometry.ColorAt(paint, box, 0, 0, 5).A);
        Assert.Equal(0, GradientGeometry.ColorAt(paint, box, 0, 100, 5).A);
    }

    [Fact]
    public void ToFraction_IsTheReverseOfToPoint()
    {
        var (x, y) = GradientGeometry.ToPoint(new BoxPoint(0.25, 2), Box);

        Assert.Equal(new BoxPoint(0.25, 2), GradientGeometry.ToFraction(x, y, Box));
    }
}
