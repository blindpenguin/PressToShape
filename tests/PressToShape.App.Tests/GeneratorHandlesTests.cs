using System.Linq;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorHandlesTests
{
    private static (double X, double Y) At(GeneratorSettings settings, GeneratorHandleType type)
    {
        var handle = GeneratorHandles.Positions(settings, 100).Single(h => h.Type == type);
        return (handle.X, handle.Y);
    }

    private static GeneratorSettings DragTo(GeneratorSettings settings, GeneratorHandleType type, double x, double y)
    {
        var (hx, hy) = At(settings, type);
        var offset = GeneratorHandles.GrabOffset(settings, type, hx, hy, 100);
        return GeneratorHandles.Drag(settings, type, x, y, offset, 100);
    }

    private static void Near((double X, double Y) expected, (double X, double Y) actual)
    {
        Assert.Equal(expected.X, actual.X, 6);
        Assert.Equal(expected.Y, actual.Y, 6);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(30, false)]
    [InlineData(90, true)]
    public void GridSpacing_Drag_KeepsTheHandleUnderThePointer(double angle, bool mirrored)
    {
        var settings = new GeneratorSettings { Angle = angle, Mirrored = mirrored, OriginX = 50, OriginY = 20 };
        var (x, y) = At(settings, GeneratorHandleType.GridSpacing);

        var dragged = DragTo(settings, GeneratorHandleType.GridSpacing, x + 5, y + 7);

        Near((x + 5, y + 7), At(dragged, GeneratorHandleType.GridSpacing));
    }

    [Fact]
    public void GridSpacing_Drag_KeepsTheFirstCopy()
    {
        var settings = new GeneratorSettings();

        var dragged = DragTo(settings, GeneratorHandleType.GridSpacing, 50, 0);

        Assert.Equal(150, dragged.SpacingX, 6);
        Assert.Equal(-100, dragged.OriginX - dragged.SpacingX, 6);
    }

    [Fact]
    public void GridCount_Drag_AddsColumnsAndKeepsTheFirstCopy()
    {
        var settings = new GeneratorSettings();
        var (x, y) = At(settings, GeneratorHandleType.GridCount);

        var dragged = DragTo(settings, GeneratorHandleType.GridCount, x + 210, y - 500);

        Assert.Equal(5, dragged.Columns);
        Assert.Equal(1, dragged.Rows);
        Assert.Equal(-100, dragged.OriginX - 2 * dragged.SpacingX, 6);
        Assert.Equal(-100, dragged.OriginY, 6);
    }

    [Fact]
    public void Radius_Drag_ChangesOnlyThatRadius()
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, Angle = 90 };

        var dragged = DragTo(settings, GeneratorHandleType.StartRadius, 0, 250);

        Assert.Equal(250, dragged.StartRadius, 6);
        Assert.Equal(200, dragged.EndRadius);
    }

    [Fact]
    public void Area_Drag_SetsWidthAndHeightAroundTheCenter()
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Scatter, Mirrored = true };

        var dragged = DragTo(settings, GeneratorHandleType.AreaSize, -100, 50);

        Assert.Equal(200, dragged.AreaWidth, 6);
        Assert.Equal(100, dragged.AreaHeight, 6);
    }

    [Fact]
    public void Hit_OnlyNearAHandle()
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Scatter };

        Assert.Equal(GeneratorHandleType.AreaSize, GeneratorHandles.Hit(settings, 203, 197, 100));
        Assert.Null(GeneratorHandles.Hit(settings, 220, 200, 100));
    }
}
