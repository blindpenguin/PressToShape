using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Documents;

public class PathShapeOperationsWidthTests
{
    private static PathShape Line(double y, double factor) => PathShape.Create(
        [new DocumentSubPath([new DocumentNode(0, y), new DocumentNode(100, y + 10)]) { Widths = [new WidthPoint(0.5, factor)] }]);

    [Fact]
    public void CombineAndBreakApart_KeepTheWidthsOfEachLine()
    {
        var (first, second) = (Line(0, 2), Line(50, 3));
        var document = Document.Create("Layer");
        document = document.AddShapes(document.Layers[0].Id, [first, second]);
        var combinedId = Guid.NewGuid();

        var combined = PathShapeOperations.Combine(document, [first.Id, second.Id], combinedId).Document!;
        var apart = PathShapeOperations.BreakApart(combined, combinedId, Guid.NewGuid).Document!;

        var factors = apart.Layers[0].Shapes.Cast<PathShape>().Select(path => path.SubPaths[0].Widths.Single().Factor);
        Assert.Equal([2, 3], factors);
    }
}
