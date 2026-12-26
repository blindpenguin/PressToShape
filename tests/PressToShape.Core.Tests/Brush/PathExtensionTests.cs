using System.Linq;
using PressToShape.Core.Brush;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Brush;

public class PathExtensionTests
{
    private static DocumentSubPath Line(params (double X, double Y)[] points) =>
        new([.. points.Select(p => new DocumentNode(p.X, p.Y))]);

    // A straight line from (0, 0) to (200, 0), thin at both ends like a tapered stroke of width 10.
    private static DocumentSubPath Tapered() => Line((0, 0), (200, 0)) with
    {
        Widths = [new(0, 0), new(0.2, 1), new(0.8, 1), new(1, 0)],
    };

    private static BrushExtendHit? Find(DocumentSubPath line, double x, double y) => PathExtension.Find(line, x, y, 8, 8, 40);

    [Theory]
    [InlineData(-3, 2, true, 0, -1)]
    [InlineData(204, -2, false, 1, 1)]
    public void Find_AtAnEnd_GivesThatEnd(double x, double y, bool atStart, double position, double heading)
    {
        var hit = Find(Line((0, 0), (200, 0)), x, y)!.Value;

        Assert.Equal((atStart, position, false), (hit.AtStart, hit.Position, hit.IsTail));
        Assert.Equal(heading, hit.Direction.X, 6);
    }

    [Fact]
    public void Find_ShortlyBeforeAnEnd_GivesTheTail()
    {
        var hit = Find(Line((0, 0), (200, 0)), 170, 3)!.Value;

        Assert.True(hit.IsTail);
        Assert.False(hit.AtStart);
        Assert.Equal(170, hit.Point.X, 1);
    }

    [Theory]
    [InlineData(100, 0)]
    [InlineData(170, 20)]
    [InlineData(double.NaN, 0)]
    public void Find_FarFromTheEnds_GivesNothing(double x, double y) => Assert.Null(Find(Line((0, 0), (200, 0)), x, y));

    [Fact]
    public void Trim_TailAtTheStart_TurnsTheLineAndCutsIt()
    {
        var line = Tapered();

        var trimmed = PathExtension.Trim(line, Find(line, 30, 0)!.Value);

        Assert.Equal(200, trimmed.Nodes[0].X);
        Assert.Equal(30, trimmed.Nodes[^1].X, 1);
        Assert.Equal(1, trimmed.Widths[^1].Position);
        Assert.Equal(0.75, trimmed.Widths[^1].Factor, 1);
    }

    [Fact]
    public void Combine_TaperedEnd_LeavesNoThinSpotAndOneNodeAtTheJoin()
    {
        var part = Line((200, 0), (400, 0)) with { Widths = [new(0, 1), new(0.8, 1), new(1, 0)] };

        var result = PathExtension.Combine(Tapered(), part, 10);

        Assert.Equal([0, 200, 400], result.Nodes.Select(node => node.X));
        Assert.Equal(0, result.Widths[0].Factor);
        Assert.Equal(0, result.Widths[^1].Factor);
        Assert.All(result.Widths.Where(p => p.Position is > 0.3 and < 1.7), p => Assert.Equal(1, p.Factor, 6));
    }

    [Fact]
    public void Combine_EvenLines_HaveNoWidthPoints() =>
        Assert.Empty(PathExtension.Combine(Line((0, 0), (100, 0)), Line((100, 0), (100, 100)), 10).Widths);

    [Fact]
    public void Close_BackAtTheStart_GivesAClosedLineWithoutAThinSpot()
    {
        var line = Line((0, 0), (100, 0), (100, 100), (1, 1)) with { Widths = [new(0, 0), new(0.4, 1), new(3, 1)] };

        var closed = PathExtension.Close(line, 10);

        Assert.True(closed.IsClosed);
        Assert.Equal(3, closed.Nodes.Count);
        Assert.Equal(1, closed.Widths[0].Factor, 6);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Join_OtherLine_ScalesItsWidthAndKeepsNoGap(bool atStart)
    {
        var other = atStart ? Line((101, 0), (200, 0)) : Line((200, 0), (101, 0));

        var joined = PathExtension.Join(Line((0, 0), (100, 0)), other, atStart, widthScale: 2, strokeWidth: 10);

        Assert.Equal([0, 100, 200], joined.Nodes.Select(node => node.X));
        Assert.Equal(1, joined.Widths.First(p => p.Position == 1).Factor, 6);
        Assert.Equal(2, joined.Widths[^1].Factor, 6);
    }

    [Fact]
    public void Combine_ManyWidthPoints_StaysWithinTheLimit()
    {
        var widths = Enumerable.Range(0, 900).Select(i => new WidthPoint(i / 900.0, i % 2 == 0 ? 1 : 0.5)).ToArray();
        var line = Line((0, 0), (900, 0)) with { Widths = [.. widths] };
        var part = Line((900, 0), (1800, 0)) with { Widths = [.. widths] };

        var result = PathExtension.Combine(line, part, 10);

        Assert.InRange(result.Widths.Length, 2, WidthPoint.MaxPerSubPath);
    }

    [Fact]
    public void Line_WithAStartFactor_StartsThereDespiteALightTouch()
    {
        var samples = Enumerable.Range(0, 100).Select(i => new BrushSample(i * 3, 0, 0)).ToList();

        var line = BrushStrokes.Line(samples, new BrushOptions(10, true, true, 0.8), 0, 1, -1)!;

        Assert.Equal(0.8, line.Widths[0].Factor, 6);
        Assert.Equal(0, line.Widths[^1].Factor, 6);
    }
}
