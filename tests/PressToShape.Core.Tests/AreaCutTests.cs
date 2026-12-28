using System.Linq;
using System.Threading;
using PressToShape.Core.Cutting;
using PressToShape.Core.Shapes;
using Xunit;
using static PressToShape.Core.Tests.CutShapes;

namespace PressToShape.Core.Tests;

public class AreaCutTests
{
    private static readonly PathShape Box = Path(Filled, Square(0, 0, 100));

    [Fact]
    public void Cut_EraserAcross_GivesTwoPieces()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Erase([(50, -20), (50, 120)], 5), CancellationToken.None);

        Assert.NotNull(pieces);
        Assert.Equal(2, pieces.Count);
        Assert.All(pieces, piece => Assert.InRange(Area(piece), 4495, 4505));
    }

    [Fact]
    public void Cut_EraserAway_DoesNotReach()
    {
        Assert.Null(AreaCut.Cut(Box, CutTool.Erase([(300, 0), (300, 100)], 5), CancellationToken.None));
    }

    [Fact]
    public void Cut_EraserTap_MakesAHole()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Erase([(50, 50)], 10), CancellationToken.None);

        var piece = Assert.Single(pieces!);
        Assert.Equal(2, piece.Count);
        Assert.InRange(10_000 - Area(piece), 300, 330);
    }

    [Fact]
    public void Cut_EraserOverAll_LeavesNothing()
    {
        Assert.Empty(AreaCut.Cut(Box, CutTool.Erase([(50, 50)], 100), CancellationToken.None)!);
    }

    [Fact]
    public void Cut_OnePartOfACompoundPath_KeepsTheOtherWithIt()
    {
        var path = Path(Filled, Square(0, 0, 100), Square(200, 0, 100));

        var pieces = AreaCut.Cut(path, CutTool.Erase([(250, -20), (250, 120)], 5), CancellationToken.None)!;

        Assert.Equal(2, pieces.Count);
        Assert.Equal(2, pieces[0].Count);
        Assert.Equal(path.ToDocumentSubPaths()[0].Nodes, pieces[0][0].Nodes);
    }

    [Fact]
    public void Cut_CrumbLeft_IsDropped()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Erase([(5.5, -20), (5.5, 120)], 5.495), CancellationToken.None)!;

        Assert.Single(pieces);
    }

    [Fact]
    public void Cut_KnifeAcross_SplitsInTwoWithoutLosingArea()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Slice([(-10, 30), (110, 30)]), CancellationToken.None)!;

        Assert.Equal(2, pieces.Count);
        Assert.InRange(pieces.Sum(Area), 9998, 10_000);
        Assert.InRange(Area(pieces[0]), 6990, 7010);
    }

    [Theory]
    [InlineData(-10, 50)]
    [InlineData(50, 110)]
    [InlineData(20, 80)]
    public void Cut_KnifeNotAcross_DoesNotReach(double from, double to)
    {
        Assert.Null(AreaCut.Cut(Box, CutTool.Slice([(from, 30), (to, 30)]), CancellationToken.None));
    }

    [Fact]
    public void Cut_KnifeThroughOneSideOfARing_OpensIt()
    {
        var ring = PathShape.Create([Square(0, 0, 100), Square(25, 25, 50)], FillRule.EvenOdd) with { Appearance = Filled };

        var pieces = AreaCut.Cut(ring, CutTool.Slice([(50, 50), (150, 50)]), CancellationToken.None)!;

        var piece = Assert.Single(pieces);
        Assert.Single(piece);
    }

    [Fact]
    public void Cut_OpenFilledPath_HasNoOutlineOnTheClosingSide()
    {
        var triangle = Path(Filled, Line(false, (0, 0), (100, 0), (100, 100)));

        var pieces = AreaCut.Cut(triangle, CutTool.Slice([(70, -10), (70, 110)]), CancellationToken.None)!;

        Assert.Equal(2, pieces.Count);
        Assert.All(pieces, piece => Assert.All(piece, line => Assert.False(line.IsClosed)));
    }

    [Fact]
    public void Cut_OpenFilledPathWithoutStroke_StaysClosed()
    {
        var triangle = Path(Filled with { Stroke = null }, Line(false, (0, 0), (100, 0), (100, 100)));

        var pieces = AreaCut.Cut(triangle, CutTool.Slice([(70, -10), (70, 110)]), CancellationToken.None)!;

        Assert.All(pieces, piece => Assert.All(piece, line => Assert.True(line.IsClosed)));
    }

    [Fact]
    public void Cut_KnifeWithGap_LeavesTheGapBetweenTheEdges()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Slice([(-10, 30), (110, 30)], 10), CancellationToken.None)!;

        Assert.Equal([2500, 6500], pieces.Select(Area).Select(area => System.Math.Round(area)).Order());
    }

    [Theory]
    [InlineData(20)]
    [InlineData(60)]
    public void Cut_KnifeWithGapAtAnAngle_LeavesNoSliver(double rise)
    {
        // The strip meets the left and right sides at an angle, and must go all the way through them.
        var cut = CutTool.Slice([(-10, 20 - (rise / 10)), (110, 20 + rise + (rise / 10))], 10);

        var pieces = AreaCut.Cut(Box, cut, CancellationToken.None)!;

        var strip = 100 * 10 * System.Math.Sqrt((120 * 120) + (System.Math.Pow(rise * 1.2, 2))) / 120;
        Assert.Equal(2, pieces.Count);
        Assert.Equal(10000 - strip, pieces.Sum(Area), 0);
    }

    [Fact]
    public void Cut_KnifeWithGapAlongACurve_SplitsInTwo()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Slice([(-10, 30), (30, 60), (70, 60), (110, 30)], 8), CancellationToken.None)!;

        Assert.Equal(2, pieces.Count);
    }

    [Fact]
    public void Cut_KnifeWithGapNotAcross_DoesNotReach()
    {
        Assert.Null(AreaCut.Cut(Box, CutTool.Slice([(-10, 30), (60, 30)], 10), CancellationToken.None));
    }

    [Fact]
    public void Cut_KnifeWithGapWiderThanThePiece_DropsThePiece()
    {
        var pieces = AreaCut.Cut(Box, CutTool.Slice([(-10, 5), (110, 5)], 20), CancellationToken.None)!;

        Assert.Equal(8500, Area(Assert.Single(pieces)), 0);
    }
}
