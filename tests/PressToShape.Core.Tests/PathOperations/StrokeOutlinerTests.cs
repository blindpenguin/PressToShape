using System.Collections.Generic;
using System.Linq;
using Xunit;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Tests.PathOperations;

public class StrokeOutlinerTests
{
    private static Appearance Stroke(double width = 10, StrokeCapType cap = StrokeCapType.Flat, StrokeJoinType join = StrokeJoinType.Sharp, StrokeDash dash = default) =>
        Appearance.Default with { StrokeWidth = width, StrokeCap = cap, StrokeJoin = join, Dash = dash };

    private static DocumentSubPath Open(params (double X, double Y)[] points) => new([.. points.Select(p => new DocumentNode(p.X, p.Y))]);

    private static DocumentSubPath Closed(params (double X, double Y)[] points) => new([.. points.Select(p => new DocumentNode(p.X, p.Y))], true);

    // A circle of radius 100 around the origin.
    private static DocumentSubPath Circle()
    {
        const double H = 55.22847498;
        return new DocumentSubPath(
            [
                new(0, -100, -H, -100, H, -100, NodeType.Symmetric),
                new(100, 0, 100, -H, 100, H, NodeType.Symmetric),
                new(0, 100, H, 100, -H, 100, NodeType.Symmetric),
                new(-100, 0, -100, H, -100, -H, NodeType.Symmetric),
            ],
            true);
    }

    private static List<(double X, double Y)> Points(IReadOnlyList<DocumentSubPath> outline) =>
        [.. outline.SelectMany(path => PathShape.Create([path], FillRule.NonZero).Segments()).SelectMany(curve => Enumerable.Range(0, 21).Select(i => Bezier.Point(curve, i / 20.0)))];

    private static (double Left, double Top, double Right, double Bottom) Box(IReadOnlyList<DocumentSubPath> outline)
    {
        var points = Points(outline);
        return (points.Min(p => p.X), points.Min(p => p.Y), points.Max(p => p.X), points.Max(p => p.Y));
    }

    private static void AssertBox((double, double, double, double) expected, IReadOnlyList<DocumentSubPath> outline)
    {
        var (left, top, right, bottom) = Box(outline);
        Assert.Equal(expected.Item1, left, 0.1);
        Assert.Equal(expected.Item2, top, 0.1);
        Assert.Equal(expected.Item3, right, 0.1);
        Assert.Equal(expected.Item4, bottom, 0.1);
    }

    [Theory]
    [InlineData(StrokeCapType.Flat, 0, 100)]
    [InlineData(StrokeCapType.Square, -5, 105)]
    [InlineData(StrokeCapType.Round, -5, 105)]
    public void Outline_Line_EndsAsTheCapSays(StrokeCapType cap, double left, double right)
    {
        var outline = StrokeOutliner.Outline([Open((0, 0), (100, 0))], Stroke(cap: cap));

        Assert.Single(outline);
        AssertBox((left, -5, right, 5), outline);
        if (cap != StrokeCapType.Round)
        {
            Assert.Equal(4, outline[0].Nodes.Count);
            Assert.All(outline[0].Nodes, node => Assert.False(node.HasIn || node.HasOut));
        }
    }

    [Theory]
    [InlineData(StrokeJoinType.Sharp, -5)]
    [InlineData(StrokeJoinType.Bevel, -2.5)]
    [InlineData(StrokeJoinType.Round, -3.54)]
    public void Outline_Corner_LooksAsTheJoinSays(StrokeJoinType join, double cornerAlongDiagonal)
    {
        var outline = StrokeOutliner.Outline([Closed((0, 0), (100, 0), (100, 100), (0, 100))], Stroke(join: join));

        Assert.Equal(2, outline.Count);
        Assert.Equal(cornerAlongDiagonal, Points(outline).Min(p => (p.X + p.Y) / 2), 0.1);
    }

    [Fact]
    public void Outline_VerySharpMiter_IsBeveled()
    {
        var outline = StrokeOutliner.Outline([Open((0, 0), (100, 0), (0, 3))], Stroke());

        Assert.InRange(Box(outline).Right, 99, 101);
    }

    [Fact]
    public void Outline_Circle_StaysHalfTheWidthFromTheLineWithFewNodes()
    {
        var outline = StrokeOutliner.Outline([Circle()], Stroke(12));

        Assert.Equal(2, outline.Count);
        var circle = PathShape.Create([Circle()], FillRule.NonZero).Segments();
        Assert.All(Points(outline), point =>
        {
            var distance = circle.Min(curve =>
            {
                var on = Bezier.Point(curve, Bezier.NearestParameter(curve, point.X, point.Y));
                return PointMath.Distance(on.X, on.Y, point.X, point.Y);
            });
            Assert.Equal(6, distance, 0.1);
        });
        Assert.InRange(outline.Sum(path => path.Nodes.Count), 8, 80);
    }

    [Theory]
    [InlineData(StrokeCapType.Flat, 17)]
    [InlineData(StrokeCapType.Round, 17)]
    public void Outline_Dashed_GivesEveryDash(StrokeCapType cap, int dashes)
    {
        var outline = StrokeOutliner.Outline([Open((0, 0), (1000, 0))], Stroke(cap: cap, dash: StrokeDash.Dashed));

        Assert.Equal(dashes, outline.Count);
    }

    [Fact]
    public void Outline_Dotted_GivesRoundDots()
    {
        var outline = StrokeOutliner.Outline([Open((0, 0), (100, 0))], Stroke(dash: StrokeDash.Dotted));

        Assert.Equal(4, outline.Count);
        AssertBox((-5, -5, 5, 5), [outline.MinBy(path => path.Nodes[0].X)!]);
    }

    [Fact]
    public void Outline_ClosedDashed_JoinsTheDashOverTheStart()
    {
        // 400 long, pattern of 30: the last dash runs into the first one.
        var outline = StrokeOutliner.Outline(
            [Closed((0, 0), (100, 0), (100, 100), (0, 100))],
            Stroke(5, dash: StrokeDash.Custom(4, 2)));

        Assert.Equal(13, outline.Count);
    }

    [Fact]
    public void Outline_NoWidth_IsEmpty() => Assert.Empty(StrokeOutliner.Outline([Open((0, 0), (10, 0))], Stroke(0)));
}
