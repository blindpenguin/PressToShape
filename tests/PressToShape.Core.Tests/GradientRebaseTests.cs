using PressToShape.Core.Cutting;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using Xunit;
using static PressToShape.Core.Tests.CutShapes;

namespace PressToShape.Core.Tests;

public class GradientRebaseTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Apply_OtherBoxWithoutRotation_KeepsTheColors(bool radial)
    {
        var old = new Bounds(10, 20, 80, 40);
        var fresh = new Bounds(30, 0, 25, 60);
        var paint = GradientGeometry.Default(radial, Red, old);

        var rebased = GradientRebase.Apply(paint, old, 30, fresh)!;

        foreach (var (x, y) in new[] { (20.0, 25.0), (50.0, 40.0), (70.0, 55.0) })
        {
            Assert.Equal(GradientGeometry.ColorAt(paint, old, 30, x, y), GradientGeometry.ColorAt(rebased, fresh, 0, x, y));
        }
    }
}
