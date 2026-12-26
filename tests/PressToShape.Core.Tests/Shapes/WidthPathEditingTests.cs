using System.Linq;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Shapes;

public class WidthPathEditingTests
{
    // Two straight segments of length 10 and 30.
    private static PathShape Line(params WidthPoint[] widths) => PathShape.Create(
        [new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(40, 0)]) { Widths = [.. widths] }]);

    private static double[] Positions(PathShape path) => [.. path.SubPaths[0].Widths.Select(point => point.Position)];

    [Fact]
    public void Create_KeepsWidths()
    {
        var path = Line(new WidthPoint(0.5, 2));

        Assert.Equal([new WidthPoint(0.5, 2)], path.SubPaths[0].Widths.ToArray());
        Assert.Equal([new WidthPoint(0.5, 2)], path.ToDocumentSubPaths()[0].Widths.ToArray());
        Assert.Equal([0.5], Positions((PathShape)ShapeMirroring.MirrorX(path)));
        Assert.Equal([0.5], Positions((path with { Rotation = 90 }).WithRotationApplied()));
    }

    [Fact]
    public void Reverse_TurnsPositionsRound()
    {
        var path = PathReversal.Reverse(Line(new WidthPoint(0.5, 2), new WidthPoint(2, 3)));

        Assert.Equal([0, 1.5], Positions(path));
        Assert.Equal(3, path.SubPaths[0].Widths[0].Factor);
    }

    [Fact]
    public void InsertNode_KeepsThePlaceOfThePoints()
    {
        var path = PathEditing.InsertNode(Line(new WidthPoint(0.25, 2), new WidthPoint(0.75, 2), new WidthPoint(1.5, 2)), 0, 0.5);

        Assert.Equal([0.5, 1.5, 2.5], Positions(path).Select(p => System.Math.Round(p, 3)));
    }

    [Fact]
    public void RemoveNode_SharesTheJoinedLength()
    {
        var path = PathEditing.RemoveNode(Line(new WidthPoint(1.5, 2)), 1)!;

        // 10 + 15 of 40.
        Assert.Equal(0.625, Positions(path)[0], 3);
        Assert.Equal(0.625, Positions(PathNodeEditing.RemoveNodes(Line(new WidthPoint(1.5, 2)), [1])!)[0], 3);
    }

    [Fact]
    public void RemoveNode_AtAnEnd_DropsThePointsThatAreCutOff()
    {
        var path = PathEditing.RemoveNode(Line(new WidthPoint(0.5, 2), new WidthPoint(1.5, 3)), 0)!;

        Assert.Equal([0.5], Positions(path));
        Assert.Equal(3, path.SubPaths[0].Widths[0].Factor);
    }

    [Fact]
    public void ReplaceSubPath_ContinuedFromTheStart_TurnsPositionsRound()
    {
        var line = Line(new WidthPoint(0.5, 2));
        var nodes = PathEditing.Continue(line, 0).Append(new DocumentNode(-10, 0)).ToList();

        var path = PathEditing.ReplaceSubPath(line, 0, nodes, isClosed: false);

        Assert.Equal([1.5], Positions(path));
    }

    [Fact]
    public void WithClosed_Opening_DropsPointsOfTheClosingSegment()
    {
        var closed = new DocumentSubPath([new DocumentNode(0, 0), new DocumentNode(10, 0), new DocumentNode(10, 10)], isClosed: true)
        {
            Widths = [new WidthPoint(0.5, 2), new WidthPoint(2.5, 3)],
        };

        Assert.Equal([new WidthPoint(0.5, 2)], closed.WithClosed(false).Widths.ToArray());
    }
}
