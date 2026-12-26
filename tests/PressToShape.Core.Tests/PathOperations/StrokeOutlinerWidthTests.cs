using System.Linq;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.PathOperations;

public class StrokeOutlinerWidthTests
{
    private static readonly Appearance Stroke = new() { Stroke = Color.FromRgb(0, 0, 0), StrokeWidth = 10 };

    private static DocumentSubPath Line(params WidthPoint[] widths) =>
        new([new DocumentNode(0, 0), new DocumentNode(100, 0)]) { Widths = [.. widths] };

    private static PathShape Area(DocumentSubPath line, Appearance appearance) =>
        PathShape.Create(StrokeOutliner.Outline([line], appearance), FillRule.EvenOdd) with { Appearance = new Appearance { Fill = Color.FromRgb(0, 0, 0) } };

    [Fact]
    public void Outline_Swell_IsWiderInTheMiddle()
    {
        var area = Area(Line(new WidthPoint(0.5, 3)), Stroke);

        Assert.Equal(30, area.Height, 0.2);
        Assert.Equal(100, area.Width, 0.2);
    }

    [Fact]
    public void Outline_TaperedEnds_ArePointed()
    {
        var area = StrokeOutliner.Outline([Line(new WidthPoint(0, 0), new WidthPoint(0.25, 1), new WidthPoint(0.75, 1), new WidthPoint(1, 0))], Stroke);

        var atStart = area.SelectMany(path => path.Nodes).Where(node => node.X < 0.5).ToList();
        Assert.All(atStart, node => Assert.InRange(node.Y, -0.3, 0.3));
    }

    [Theory]
    [InlineData(StrokeCapType.Round, 105)]
    [InlineData(StrokeCapType.Square, 105)]
    [InlineData(StrokeCapType.Flat, 100)]
    public void Outline_Cap_HasTheWidthOfItsEnd(StrokeCapType cap, double length)
    {
        // Ends at half the stroke width reach a quarter of it, 2.5, beyond the line.
        var area = Area(Line(new WidthPoint(0, 0.5), new WidthPoint(1, 0.5)), Stroke with { StrokeCap = cap });

        Assert.Equal(length, area.Width, 0.2);
    }

    [Fact]
    public void Outline_DashedSwell_HasDashesOfTheLocalWidth()
    {
        var pieces = StrokeOutliner.Outline([Line(new WidthPoint(0, 0.5), new WidthPoint(1, 2))], Stroke with { Dash = StrokeDash.Custom(1, 1) });

        var heights = pieces.Select(path => path.Nodes.Max(n => n.Y) - path.Nodes.Min(n => n.Y)).Order().ToList();
        Assert.Equal(5, pieces.Count);
        Assert.True(heights[^1] > 2 * heights[0]);
    }

    [Fact]
    public void Outline_ClosedLineWithJoin_CoversTheCorner()
    {
        var square = new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100), new DocumentNode(0, 100)], true)
        {
            Widths = [new WidthPoint(1, 2)],
        };

        var area = Area(square, Stroke);

        Assert.True(area.Contains(108, -8));
    }
}
