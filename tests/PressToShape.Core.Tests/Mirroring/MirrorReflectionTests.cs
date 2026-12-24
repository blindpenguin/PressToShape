using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Mirroring;

public class MirrorReflectionTests
{
    [Theory]
    [InlineData(0, -3, 2)]
    [InlineData(90, 3, -2)]
    [InlineData(45, -2, -3)]
    [InlineData(135, 2, 3)]
    public void Reflect_PointAtAngle_IsMirrored(double angle, double x, double y)
    {
        var reflected = new MirrorAxis(0, 0, angle).Reflect(3, 2);

        Assert.Equal(x, reflected.X, 9);
        Assert.Equal(y, reflected.Y, 9);
    }

    [Fact]
    public void Project_Point_LandsOnAxis()
    {
        var axis = new MirrorAxis(10, 5, 30);

        var (x, y) = axis.Project(40, 7);

        Assert.Equal(0, axis.Distance(x, y), 9);
    }

    [Fact]
    public void Reflect_RotatedRectangle_SwapsRadiiAndTurnsBack()
    {
        var rectangle = new RectangleShape { X = 10, Y = 0, Width = 20, Height = 10, Rotation = 30, Radii = new CornerRadii(1, 2, 3, 4) };

        var reflected = (RectangleShape)ShapeReflection.Reflect(rectangle, new MirrorAxis(0, 0, 0));

        Assert.Equal((-30, 0, 330), (reflected.X, reflected.Y, reflected.Rotation));
        Assert.Equal(new CornerRadii(2, 1, 4, 3), reflected.Radii);
    }

    [Theory]
    [InlineData(0, 10, 350)]
    [InlineData(90, 0, 0)]
    [InlineData(90, 10, 350)]
    public void Reflect_Text_StaysUpright(double angle, double rotation, double expected)
    {
        var text = new TextShape { Width = 20, Height = 10, FontSize = 10, Text = "a", Rotation = rotation };

        var reflected = ShapeReflection.Reflect(text, new MirrorAxis(0, 0, angle));

        Assert.Equal(expected, reflected.Rotation, 9);
    }
}
