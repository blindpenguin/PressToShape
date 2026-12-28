using System.Linq;
using PressToShape.Core.Cutting;
using PressToShape.Core.Shapes;
using Xunit;
using static PressToShape.Core.Tests.CutShapes;

namespace PressToShape.Core.Tests;

public class LineCutTests
{
    private static readonly DocumentSubPath Straight = Line(false, (0, 0), (100, 0));

    [Fact]
    public void Cut_EraserAcross_RemovesTheCoveredStretch()
    {
        var lines = LineCut.Cut(Straight, CutTool.Erase([(50, -10), (50, 10)], 5))!;

        Assert.Equal([45, 45], lines.Select(Length).Select(length => System.Math.Round(length, 2)));
    }

    [Fact]
    public void Cut_EraserBeside_DoesNotReach()
    {
        Assert.Null(LineCut.Cut(Straight, CutTool.Erase([(50, 10)], 5)));
    }

    [Fact]
    public void Cut_EraserOverAll_LeavesNothing()
    {
        Assert.Empty(LineCut.Cut(Straight, CutTool.Erase([(50, 0)], 100))!);
    }

    [Fact]
    public void Cut_KnifeTwice_GivesThreeLines()
    {
        var zigzag = CutTool.Slice([(30, -10), (30, 10), (60, 10), (60, -10)]);

        var lines = LineCut.Cut(Straight, zigzag)!;

        Assert.Equal([30, 30, 40], lines.Select(Length).Select(length => System.Math.Round(length, 2)).Order());
    }

    [Fact]
    public void Cut_KnifeWithGap_RemovesAStretchAsLongAsTheGap()
    {
        var lines = LineCut.Cut(Straight, CutTool.Slice([(50, -10), (50, 10)], 10))!;

        Assert.Equal([45, 45], lines.Select(Length).Select(length => System.Math.Round(length, 2)));
    }

    [Fact]
    public void Cut_KnifeGapsOverlapping_Merge()
    {
        var zigzag = CutTool.Slice([(45, -10), (45, 10), (55, 10), (55, -10)], 20);

        var lines = LineCut.Cut(Straight, zigzag)!;

        Assert.Equal([35, 35], lines.Select(Length).Select(length => System.Math.Round(length, 2)));
    }

    [Fact]
    public void Cut_KnifeGapNearAnEnd_ShortensTheLine()
    {
        var lines = LineCut.Cut(Straight, CutTool.Slice([(3, -10), (3, 10)], 10))!;

        Assert.Equal(92, Length(Assert.Single(lines)), 2);
    }

    [Fact]
    public void Cut_KnifeGapLongerThanTheLine_LeavesNothing()
    {
        Assert.Empty(LineCut.Cut(Straight, CutTool.Slice([(50, -10), (50, 10)], 200))!);
    }

    [Theory]
    [InlineData(0.2)]
    [InlineData(99.9)]
    public void Cut_BreakAtAnEnd_DoesNothing(double x)
    {
        Assert.Null(LineCut.Cut(Straight, CutTool.Break((x, 0), 3)));
    }

    [Fact]
    public void Cut_BreakClosed_OpensThere()
    {
        var lines = LineCut.Cut(Square(0, 0, 100), CutTool.Break((50, 0), 3))!;

        var line = Assert.Single(lines);
        Assert.False(line.IsClosed);
        Assert.Equal(400, Length(line), 3);
        Assert.Equal((50, 0), (System.Math.Round(line.Nodes[0].X), line.Nodes[0].Y));
        Assert.Equal((50, 0), (System.Math.Round(line.Nodes[^1].X), line.Nodes[^1].Y));
    }

    [Fact]
    public void Cut_ClosedCutTwice_JoinsOverTheStart()
    {
        var lines = LineCut.Cut(Square(0, 0, 100), CutTool.Slice([(50, -10), (50, 110)]))!;

        Assert.Equal([200, 200], lines.Select(Length).Select(length => System.Math.Round(length, 2)));
    }

    [Fact]
    public void Cut_VariableWidth_StaysWhereItWas()
    {
        var line = Straight with { Widths = [new WidthPoint(0, 2), new WidthPoint(1, 0)] };

        var lines = LineCut.Cut(line, CutTool.Break((50, 0), 3))!;

        Assert.Equal(lines[0].Widths[^1].Factor, lines[1].Widths[0].Factor, 3);
        Assert.Equal(2, lines[0].Widths[0].Factor, 3);
        Assert.Equal(0, lines[1].Widths[^1].Factor, 3);
    }
}
