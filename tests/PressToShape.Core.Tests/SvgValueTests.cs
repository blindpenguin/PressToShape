using Xunit;
using System.Linq;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Tests;

public sealed class SvgValueTests
{
    private static (double, double)[] Points(SvgOutline outline) =>
        outline.Nodes.Select(node => (System.Math.Round(node.Point.X, 3), System.Math.Round(node.Point.Y, 3))).ToArray();

    [Fact]
    public void PathData_LinesRelativeAndAbsolute_GiveTheirPoints()
    {
        var outline = Assert.Single(SvgPathData.Parse("M10 10 l5,0 0 5 H0 v-5 h2V3"));

        Assert.Equal([(10, 10), (15, 10), (15, 15), (0, 15), (0, 10), (2, 10), (2, 3)], Points(outline));
        Assert.False(outline.IsClosed);
    }

    [Fact]
    public void PathData_ClosedWithACurveBackToTheStart_HasNoDoubleNode()
    {
        var outline = Assert.Single(SvgPathData.Parse("M0 0C1 0 2 0 3 0S6 1 6 2C6 3 1 3 0 0Z"));

        Assert.True(outline.IsClosed);
        Assert.Equal([(0, 0), (3, 0), (6, 2)], Points(outline));
        Assert.Equal((1, 3), outline.Nodes[0].In);
        Assert.Equal((4, 0), outline.Nodes[1].Out);
    }

    [Fact]
    public void PathData_Quadratics_BecomeCubics()
    {
        var outline = Assert.Single(SvgPathData.Parse("M0 0Q3 3 6 0T12 0"));

        Assert.Equal((2, 2), outline.Nodes[0].Out);
        Assert.Equal((8, -2), outline.Nodes[1].Out);
    }

    [Fact]
    public void PathData_ArcWithJoinedFlags_EndsAtItsTarget()
    {
        var outline = Assert.Single(SvgPathData.Parse("M0 0a5 5 0 0110 0"));

        Assert.Equal([(0, 0), (5, -5), (10, 0)], Points(outline));
    }

    [Fact]
    public void PathData_SubPathsAndACommandAfterClose_AreSeparateOutlines()
    {
        var outlines = SvgPathData.Parse("M0 0 1 0 1 1z l2 2 M5 5 6 6 M9 9");

        Assert.Equal(3, outlines.Count);
        Assert.Equal([(0, 0), (2, 2)], Points(outlines[1]));
    }

    [Theory]
    [InlineData("L1 1", 0)]
    [InlineData("M0 0 L1 1 L nonsense", 1)]
    [InlineData("M0 0 X 1 1", 0)]
    public void PathData_BadData_KeepsWhatWasGood(string data, int outlines) => Assert.Equal(outlines, SvgPathData.Parse(data).Count);

    [Fact]
    public void Transform_List_AppliesTheLastFirst()
    {
        var matrix = SvgMatrix.Parse("translate(10,20) rotate(90) scale(2)");

        var (x, y) = matrix.Apply((1, 0));

        Assert.Equal(10, x, 9);
        Assert.Equal(22, y, 9);
        Assert.False(matrix.IsSlanted);
        Assert.False(matrix.IsMirrored);
        Assert.Equal(90, matrix.Angle, 9);
    }

    [Fact]
    public void Transform_SkewAndMirror_AreRecognized()
    {
        Assert.True(SvgMatrix.Parse("skewX(20)").IsSlanted);
        Assert.True(SvgMatrix.Parse("scale(-1 1)").IsMirrored);
        Assert.Equal(SvgMatrix.Identity, SvgMatrix.Parse("nonsense(1)"));
    }

    [Theory]
    [InlineData("#f00", 255, 0, 0, 255)]
    [InlineData("#11223344", 17, 34, 51, 68)]
    [InlineData("rgb(100%, 0, 50%)", 255, 0, 128, 255)]
    [InlineData("rgba(1,2,3,0.5)", 1, 2, 3, 128)]
    [InlineData("hsl(120, 100%, 25%)", 0, 128, 0, 255)]
    [InlineData("RebeccaPurple", 102, 51, 153, 255)]
    public void Color_EveryForm_IsRead(string text, byte r, byte g, byte b, byte a) => Assert.Equal(new Color(r, g, b, a), SvgColor.Parse(text));

    [Theory]
    [InlineData("none")]
    [InlineData("#12")]
    [InlineData("rgb(1,2)")]
    public void Color_Unknown_IsNone(string text) => Assert.Null(SvgColor.Parse(text));

    [Theory]
    [InlineData("10", 10)]
    [InlineData("1in", 96)]
    [InlineData("72pt", 96)]
    [InlineData("25.4mm", 96)]
    [InlineData("50%", 100)]
    [InlineData("2em", 32)]
    [InlineData("1e2px", 100)]
    public void Length_Units_AreAt96PerInch(string text, double expected) => Assert.Equal(expected, SvgLength.Parse(text, percentOf: 200)!.Value, 9);
}
