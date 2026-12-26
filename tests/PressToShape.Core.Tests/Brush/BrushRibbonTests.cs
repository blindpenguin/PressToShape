using System.Collections.Generic;
using PressToShape.Core.Brush;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public class BrushRibbonTests
{
    // The winding number is not zero inside the polygon.
    private static bool Contains(IReadOnlyList<(double X, double Y)> polygon, double x, double y)
    {
        var winding = 0;
        for (var i = 0; i < polygon.Count; i++)
        {
            var (a, b) = (polygon[i], polygon[(i + 1) % polygon.Count]);
            var side = ((b.X - a.X) * (y - a.Y)) - ((x - a.X) * (b.Y - a.Y));
            if (a.Y <= y && b.Y > y && side > 0)
            {
                winding++;
            }
            else if (a.Y > y && b.Y <= y && side < 0)
            {
                winding--;
            }
        }

        return winding != 0;
    }

    [Fact]
    public void Outline_StraightLine_CoversTheWidthAndRoundEnds()
    {
        var ribbon = BrushRibbon.Outline([(0, 0), (50, 0), (100, 0)], null, 10);

        Assert.True(Contains(ribbon, 50, 4.9));
        Assert.True(Contains(ribbon, 50, -4.9));
        Assert.False(Contains(ribbon, 50, 5.1));
        Assert.True(Contains(ribbon, 104, 0.1));
        Assert.True(Contains(ribbon, -4, 0.1));
        Assert.False(Contains(ribbon, 106, 0.1));
        Assert.False(Contains(ribbon, -6, 0.1));
    }

    [Fact]
    public void Outline_Factors_NarrowTheLine()
    {
        var ribbon = BrushRibbon.Outline([(0, 0), (50, 0), (100, 0)], [1, 0.2, 1], 10);

        Assert.False(Contains(ribbon, 50, 2));
        Assert.True(Contains(ribbon, 50, 0.5));
    }

    [Fact]
    public void Outline_RightAngle_CoversBothArms()
    {
        var ribbon = BrushRibbon.Outline([(0, 0), (50, 0), (50, 50)], null, 10);

        Assert.True(Contains(ribbon, 25, 4));
        Assert.True(Contains(ribbon, 54, 25));
        Assert.True(Contains(ribbon, 52, -2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    public void Outline_OddInput_IsFinite(double width)
    {
        (double X, double Y)[][] lines = [[], [(3, 3)], [(0, 0), (0, 0)], [(0, 0), (10, 0), (0, 0)]];

        Assert.All(lines, line => Assert.All(BrushRibbon.Outline(line, null, width), p => Assert.True(double.IsFinite(p.X) && double.IsFinite(p.Y))));
    }
}
