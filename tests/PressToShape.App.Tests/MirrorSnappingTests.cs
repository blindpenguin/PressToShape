using PressToShape.App.Workspace;
using PressToShape.Core.Mirroring;
using Xunit;

namespace PressToShape.App.Tests;

public class MirrorSnappingTests
{
    private static readonly MirrorSettings Cross = new() { X = 100, Y = 50, SecondAxis = true };

    [Fact]
    public void Point_NearBothAxes_IsTheCrossing() => Assert.Equal((100, 50), MirrorSnapping.Point(Cross, 103, 47, 5));

    [Fact]
    public void Point_NearOneAxis_IsOnIt() => Assert.Equal((100, 10), MirrorSnapping.Point(Cross, 96, 10, 5));

    [Fact]
    public void Point_FarFromTheAxes_IsNull() => Assert.Null(MirrorSnapping.Point(Cross, 80, 10, 5));

    [Fact]
    public void Offset_SeveralPoints_TakesTheNearestPerAxis() =>
        Assert.Equal((2, 0), MirrorSnapping.Offset(Cross, [(96, 10), (98, 20)], 5));
}
