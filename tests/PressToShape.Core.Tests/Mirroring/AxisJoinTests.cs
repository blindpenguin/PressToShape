using System;
using System.Linq;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Mirroring;

public class AxisJoinTests
{
    private static readonly MirrorAxis Vertical = new(0, 0, 0);

    private static PathShape Path(bool isClosed, params (double X, double Y)[] points) =>
        PathShape.Create(points.Select(p => new DocumentNode(p.X, p.Y)).ToList(), isClosed);

    private static (double, double)[] Points(DocumentSubPath subPath) =>
        subPath.Nodes.Select(n => (Math.Round(n.X, 6), Math.Round(n.Y, 6))).ToArray();

    [Fact]
    public void Join_OpenWithOneEndOnAxis_GivesOneOpenPathWithoutDuplicate()
    {
        var joined = AxisJoin.Join(Path(false, (10, 0), (0, 5)), Vertical, MirrorSide.Positive)!;

        var sub = Assert.Single(joined.ToDocumentSubPaths());
        Assert.False(sub.IsClosed);
        Assert.Equal([(10, 0), (0, 5), (-10, 0)], Points(sub));
    }

    [Fact]
    public void Join_OpenWithBothEndsOnAxis_GivesClosedPath()
    {
        var joined = AxisJoin.Join(Path(false, (0, 0), (10, 5), (0, 10)), Vertical, MirrorSide.Positive)!;

        var sub = Assert.Single(joined.ToDocumentSubPaths());
        Assert.True(sub.IsClosed);
        Assert.Equal([(0, 0), (10, 5), (0, 10), (-10, 5)], Points(sub));
    }

    [Theory]
    [InlineData(MirrorSide.Positive, 20)]
    [InlineData(MirrorSide.Negative, 10)]
    public void Join_CrossingSquare_KeepsOneSide(MirrorSide keep, double halfWidth)
    {
        var square = new RectangleShape { X = -5, Y = 0, Width = 15, Height = 10 };

        var joined = AxisJoin.Join(ShapeConversion.ToPath(square)!, Vertical, keep)!;

        Assert.Single(joined.SubPaths);
        Assert.Equal(halfWidth, joined.Width, 6);
        Assert.Equal(-halfWidth / 2, joined.X, 6);
    }

    [Theory]
    [InlineData(MirrorSide.Positive)]
    [InlineData(MirrorSide.Negative)]
    public void Join_ShapeTouchingFromOneSide_IgnoresKeptSide(MirrorSide keep)
    {
        var square = new RectangleShape { X = 0, Y = 0, Width = 10, Height = 10 };

        var joined = AxisJoin.Join(ShapeConversion.ToPath(square)!, Vertical, keep)!;

        var sub = Assert.Single(joined.ToDocumentSubPaths());
        Assert.Equal(20, joined.Width, 6);
        Assert.DoesNotContain(Points(sub), p => p.Item1 == 0 && p.Item2 is > 0 and < 10);
        Assert.Equal(6, sub.Nodes.Count);
    }

    [Fact]
    public void Join_RingCrossingAxis_KeepsTheHole()
    {
        var ring = PathShape.Create(
            [
                new DocumentSubPath([new(-10, -10), new(10, -10), new(10, 10), new(-10, 10)], true),
                new DocumentSubPath([new(-5, -5), new(-5, 5), new(5, 5), new(5, -5)], true),
            ],
            FillRule.NonZero);

        var joined = AxisJoin.Join(ring, Vertical, MirrorSide.Positive)!;

        Assert.Equal(2, joined.SubPaths.Length);
        Assert.False(joined.Contains(0, 0));
        Assert.True(joined.Contains(7, 0));
        Assert.True(joined.Contains(-7, 0));
    }

    [Fact]
    public void Join_TouchingInOnePoint_GivesTwoLoops()
    {
        var joined = AxisJoin.Join(Path(true, (0, 0), (10, -5), (10, 5)), Vertical, MirrorSide.Positive)!;

        Assert.Equal(2, joined.SubPaths.Length);
        Assert.All(joined.SubPaths, s => Assert.Equal(3, s.Nodes.Length));
    }

    [Fact]
    public void Join_NotTouching_ReturnsNull()
    {
        Assert.Null(AxisJoin.Join(Path(true, (1, 0), (10, -5), (10, 5)), Vertical, MirrorSide.Positive));
    }

    [Fact]
    public void Join_Ellipse_KeepsCurvesExactly()
    {
        var circle = new EllipseShape { X = -10, Y = -10, Width = 20, Height = 20 };

        var joined = AxisJoin.Join(ShapeConversion.ToPath(circle)!, Vertical, MirrorSide.Positive)!;

        var sub = Assert.Single(joined.ToDocumentSubPaths());
        Assert.Equal(4, sub.Nodes.Count);
        Assert.Equal(20, joined.Width, 6);
        Assert.Equal(20, joined.Height, 6);
        Assert.All(sub.Nodes, n => Assert.True(n.HasIn && n.HasOut));
    }

    [Fact]
    public void Join_CurveCrossingAxis_SplitsOnTheAxis()
    {
        var curve = PathShape.Create([new DocumentNode(-10, 0, outX: -10, outY: 20), new DocumentNode(10, 0, 10, 20)]);

        var joined = AxisJoin.Join(curve, Vertical, MirrorSide.Positive)!;

        var sub = Assert.Single(joined.ToDocumentSubPaths());
        Assert.Equal([(-10, 0), (0, 15), (10, 0)], Points(sub));
        Assert.Equal(NodeType.Smooth, sub.Nodes[1].Type);
    }

    [Fact]
    public void Join_AngledAxisAndRotatedShape_IsSymmetric()
    {
        var axis = new MirrorAxis(0, 0, 30);
        var square = new RectangleShape { X = -8, Y = -5, Width = 20, Height = 10, Rotation = 10 };

        var joined = AxisJoin.Join(ShapeConversion.ToPath(square)!, axis, MirrorSide.Positive)!;

        foreach (var node in joined.ToDocumentSubPaths().SelectMany(s => s.Nodes))
        {
            var (x, y) = axis.Reflect(node.X, node.Y);
            Assert.Contains(joined.ToDocumentSubPaths().SelectMany(s => s.Nodes), o => Math.Abs(o.X - x) < 1e-6 && Math.Abs(o.Y - y) < 1e-6);
        }
    }

    [Fact]
    public void Measure_CrossingSquare_ReportsBothSides()
    {
        var square = new RectangleShape { X = -5, Y = 0, Width = 15, Height = 10 };

        var (positive, negative) = AxisJoin.Measure(ShapeConversion.ToPath(square)!, Vertical);

        Assert.Equal(100, positive, 6);
        Assert.Equal(50, negative, 6);
    }
}
