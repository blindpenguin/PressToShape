using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using PressToShape.Core.Geometry;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.PathOperations;

public class BooleanEngineLiveFoldTests
{
    private const PathOperationType Add = PathOperationType.Union;
    private const PathOperationType Subtract = PathOperationType.Difference;
    private const PathOperationType Intersect = PathOperationType.Intersection;
    private const PathOperationType Exclude = PathOperationType.Exclusion;

    private static Outline Square(double x, double y, double size)
    {
        var path = ShapeConversion.ToPath(new RectangleShape { X = x, Y = y, Width = size, Height = size })!.WithRotationApplied();
        return new Outline(path.ToDocumentSubPaths(), path.FillRule);
    }

    private static double Area(IReadOnlyList<DocumentSubPath> subPaths)
    {
        var total = 0.0;
        foreach (var subPath in subPaths)
        {
            var segments = PathShape.BuildSegments(subPath.Nodes, subPath.IsClosed);
            var points = Flattening.Flatten(segments, subPath.IsClosed, 0, 0, 0.01);
            for (var i = 0; i < points.Count; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % points.Count];
                total += a.X * b.Y - b.X * a.Y;
            }
        }

        return Math.Abs(total / 2);
    }

    private static IReadOnlyList<DocumentSubPath> Run(params (PathOperationType Operation, Outline Outline)[] operands) => BooleanEngine.Compute(operands);

    [Fact]
    public void Compute_AddThenSubtract_JoinsAndCuts()
    {
        // A 0..10 and B 8..18 overlap by 2x10, so the union is 180. The 4x4 square at 2..6 lies inside A and takes 16 away.
        var result = Run((Add, Square(0, 0, 10)), (Add, Square(8, 0, 10)), (Subtract, Square(2, 2, 4)));

        Assert.Equal(164, Area(result), 3);
    }

    [Fact]
    public void Compute_SubtractThenAdd_OrderMatters()
    {
        // Cutting first and adding the same square afterwards fills the hole again.
        var cutThenAdd = Run((Add, Square(0, 0, 10)), (Subtract, Square(2, 2, 4)), (Add, Square(2, 2, 4)));
        var addThenCut = Run((Add, Square(0, 0, 10)), (Add, Square(2, 2, 4)), (Subtract, Square(2, 2, 4)));

        Assert.Equal(100, Area(cutThenAdd), 3);
        Assert.Equal(84, Area(addThenCut), 3);
    }

    [Fact]
    public void Compute_Intersect_KeepsOnlyTheOverlapWithTheResultSoFar()
    {
        var result = Run((Add, Square(0, 0, 10)), (Add, Square(20, 0, 10)), (Intersect, Square(5, 0, 20)));

        // The union is two squares 0..10 and 20..30, the intersect square covers 5..25: 5x10 plus 5x10.
        Assert.Equal(100, Area(result), 3);
    }

    [Fact]
    public void Compute_Exclude_RemovesTheOverlap()
    {
        var result = Run((Add, Square(0, 0, 10)), (Exclude, Square(5, 5, 10)));

        Assert.Equal(100 + 100 - 2 * 25, Area(result), 3);
    }

    [Fact]
    public void Compute_OperationOfTheFirstOperand_IsIgnored()
    {
        var first = Run((Subtract, Square(0, 0, 10)), (Add, Square(5, 5, 10)));
        var second = Run((Intersect, Square(0, 0, 10)), (Add, Square(5, 5, 10)));
        var reference = Run((Add, Square(0, 0, 10)), (Add, Square(5, 5, 10)));

        Assert.Equal(Area(reference), Area(first), 3);
        Assert.Equal(Area(reference), Area(second), 3);
    }

    [Theory]
    [InlineData(PathOperationType.Union)]
    [InlineData(PathOperationType.Difference)]
    [InlineData(PathOperationType.Intersection)]
    [InlineData(PathOperationType.Exclusion)]
    public void Compute_SameOperationForAll_EqualsTheOldOverload(PathOperationType type)
    {
        Outline[] outlines = [Square(0, 0, 10), Square(5, 5, 10), Square(8, 0, 10)];

        var fromOld = BooleanEngine.Compute(type, outlines);
        var fromNew = BooleanEngine.Compute([.. outlines.Select(outline => (type, outline))]);

        Assert.Equal(Area(fromOld), Area(fromNew), 6);
        Assert.Equal(fromOld.Count, fromNew.Count);
        Assert.Equal(fromOld.Sum(subPath => subPath.Nodes.Count), fromNew.Sum(subPath => subPath.Nodes.Count));
    }

    [Fact]
    public void Compute_SubtractEverything_GivesAnEmptyResult()
    {
        var result = Run((Add, Square(2, 2, 4)), (Subtract, Square(0, 0, 10)));

        Assert.Empty(result);
    }

    [Fact]
    public void Compute_AddAfterAnEmptyResult_StartsAgainWithTheOperand()
    {
        var result = Run((Add, Square(2, 2, 4)), (Subtract, Square(0, 0, 10)), (Add, Square(20, 0, 5)));

        Assert.Equal(25, Area(result), 3);
    }

    [Fact]
    public void Compute_IntersectAfterAnEmptyResult_StaysEmpty()
    {
        var result = Run((Add, Square(2, 2, 4)), (Subtract, Square(0, 0, 10)), (Intersect, Square(0, 0, 10)));

        Assert.Empty(result);
    }

    [Fact]
    public void Compute_SameInputTwice_GivesTheSameResult()
    {
        (PathOperationType, Outline)[] operands = [(Add, Square(0, 0, 10)), (Subtract, Square(3, 3, 4)), (Exclude, Square(8, 8, 6))];

        var first = BooleanEngine.Compute(operands);
        var second = BooleanEngine.Compute(operands);

        Assert.Equal(first.Count, second.Count);
        for (var i = 0; i < first.Count; i++)
        {
            Assert.Equal(first[i].IsClosed, second[i].IsClosed);
            Assert.Equal(first[i].Nodes, second[i].Nodes);
        }
    }

    [Fact]
    public void Compute_CancelledToken_Throws()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();

        Assert.Throws<OperationCanceledException>(() => BooleanEngine.Compute([(Add, Square(0, 0, 10)), (Add, Square(5, 5, 10))], source.Token));
    }

    [Fact]
    public void Compute_FewerThanTwoOperands_Throws()
    {
        Assert.Throws<ArgumentException>(() => BooleanEngine.Compute([(Add, Square(0, 0, 10))]));
    }
}
