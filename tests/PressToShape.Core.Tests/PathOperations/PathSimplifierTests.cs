using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.PathOperations;

public class PathSimplifierTests
{
    // A circle of radius 100 as a polygon with many nodes.
    private static PathShape Polygon(int nodes) =>
        PathShape.Create(
            [.. Enumerable.Range(0, nodes).Select(i => new DocumentNode(100 * Math.Cos(2 * Math.PI * i / nodes), 100 * Math.Sin(2 * Math.PI * i / nodes)))],
            isClosed: true);

    private static IEnumerable<(double X, double Y)> Samples(PathShape path) =>
        path.Segments().SelectMany(curve => Enumerable.Range(0, 11).Select(i => Bezier.Point(curve, i / 10.0)))
            .Select(point => path.FromLocal(point.X, point.Y));

    [Theory]
    [InlineData(0)]
    [InlineData(0.5)]
    [InlineData(1)]
    public void Simplify_ManyNodes_RemovesThemAndStaysClose(double strength)
    {
        var path = Polygon(200);

        var simple = PathSimplifier.Simplify(path, strength);

        Assert.True(simple.NodeCount < 40);
        Assert.True(simple.SubPaths[0].IsClosed);
        var allowed = PathSimplifier.Distance(path, strength) + 0.05;
        Assert.All(Samples(simple), p => Assert.InRange(PointMath.Length(p.X, p.Y), 100 - allowed, 100 + allowed));
    }

    [Fact]
    public void Simplify_Corners_StayInPlace()
    {
        // A square with ten nodes on every side.
        var nodes = Enumerable.Range(0, 40).Select(i => (Side: i / 10, At: i % 10 * 10.0)).Select(p => p.Side switch
        {
            0 => new DocumentNode(p.At, 0),
            1 => new DocumentNode(100, p.At),
            2 => new DocumentNode(100 - p.At, 100),
            _ => new DocumentNode(0, 100 - p.At),
        }).ToList();

        var simple = PathSimplifier.Simplify(PathShape.Create(nodes, isClosed: true), 1);

        Assert.Equal(4, simple.NodeCount);
        Assert.All(simple.ToDocumentNodes(), node => Assert.False(node.HasIn || node.HasOut));
        Assert.Equal(100, simple.Width, 0.001);
    }

    [Fact]
    public void Simplify_OpenCompoundPath_KeepsEveryPartAndItsEnds()
    {
        static DocumentSubPath Wave(double y) => new([.. Enumerable.Range(0, 51).Select(i => new DocumentNode(i * 4, y + 20 * Math.Sin(i / 8.0)))]);
        var path = PathShape.Create([Wave(0), Wave(100)]) with { Rotation = 30 };

        var simple = PathSimplifier.Simplify(path, 0.5);

        Assert.Equal(2, simple.SubPaths.Length);
        Assert.True(simple.NodeCount < 30);
        for (var i = 0; i < 2; i++)
        {
            var before = path.SubPaths[i];
            var after = simple.SubPaths[i];
            Assert.False(after.IsClosed);
            var (startX, startY) = path.FromLocal(path.ToDocumentSubPaths()[i].Nodes[0].X, path.ToDocumentSubPaths()[i].Nodes[0].Y);
            var (x, y) = simple.FromLocal(simple.ToDocumentSubPaths()[i].Nodes[0].X, simple.ToDocumentSubPaths()[i].Nodes[0].Y);
            Assert.Equal(startX, x, 0.001);
            Assert.Equal(startY, y, 0.001);
            Assert.True(after.Nodes.Length < before.Nodes.Length);
        }
    }

    [Fact]
    public void Simplify_NothingToRemove_ReturnsTheSamePath()
    {
        var path = PathShape.Create([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100)], isClosed: true);

        Assert.Same(path, PathSimplifier.Simplify(path, 1));
    }
}
