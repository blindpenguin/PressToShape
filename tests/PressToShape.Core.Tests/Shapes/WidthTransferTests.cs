using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Mirroring;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class WidthTransferTests
{
    private static double FactorNear(PathShape path, double x, double y)
    {
        var line = path.ToDocumentSubPaths().Single();
        var segments = path.Segments();
        var lengths = new ArcLengths(segments);
        var profile = WidthProfile.Of(line.Widths, lengths, line.IsClosed);
        var best = Enumerable.Range(0, 2000)
            .Select(i => i * lengths.Total / 2000)
            .MinBy(length =>
            {
                var position = lengths.PositionAt(length);
                var segment = Math.Min((int)position, segments.Count - 1);
                var point = Bezier.Point(segments[segment], lengths.ParameterAt(segment, position - segment));
                return PointMath.Distance(x, y, point.X, point.Y);
            });
        return profile.FactorAt(best);
    }

    [Fact]
    public void Union_KeepsTheWidthOnSurvivingParts()
    {
        // The left square has a swell in the middle of its left side.
        var left = PathShape.Create(
            [new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(100, 0), new DocumentNode(100, 100), new DocumentNode(0, 100)], true)
            {
                Widths = [new WidthPoint(3, 1), new WidthPoint(3.5, 3)],
            }]);
        var right = new RectangleShape { X = 50, Y = 25, Width = 100, Height = 50 };
        var document = Document.Create("Layer");
        document = document.AddShapes(document.Layers[0].Id, [left, right]);

        var result = PathShapeOperations.Boolean(document, [left.Id, right.Id], PathOperationType.Union, Guid.NewGuid());

        var path = (PathShape)result.Document!.Layers[0].Shapes.Single();
        Assert.Equal(3, FactorNear(path, 0, 50), 0.2);
        Assert.Equal(1, FactorNear(path, 150, 50), 0.2);
    }

    [Fact]
    public void Apply_NoWidths_ReturnsTheResults()
    {
        var line = new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(100, 0)]);
        DocumentSubPath[] results = [line];

        Assert.Same(results, WidthTransfer.Apply([line], results, 1, 1));
    }

    [Fact]
    public void Simplify_KeepsTheSwellAtItsPlace()
    {
        var nodes = Enumerable.Range(0, 11).Select(i => new DocumentNode(i * 10, 0)).ToList();
        var path = PathShape.Create([new DocumentSubPath(nodes) { Widths = [new WidthPoint(2, 1), new WidthPoint(3, 3), new WidthPoint(4, 1)] }]);

        var simplified = PathSimplifier.Simplify(path, 1);

        Assert.True(simplified.NodeCount < path.NodeCount);
        Assert.Equal(3, FactorNear(simplified, 30, 0), 0.2);
        Assert.Equal(1, FactorNear(simplified, 80, 0), 0.2);
    }

    [Fact]
    public void MirrorJoin_GivesBothHalvesTheWidth()
    {
        var half = PathShape.Create(
            [new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(100, 0)]) { Widths = [new WidthPoint(0.5, 3)] }]);

        var joined = AxisJoin.Join(half, new MirrorAxis(0, 0, 0), MirrorSide.Positive)!;

        Assert.Equal(3, FactorNear(joined, 50, 0), 0.2);
        Assert.Equal(3, FactorNear(joined, -50, 0), 0.2);
    }
}
