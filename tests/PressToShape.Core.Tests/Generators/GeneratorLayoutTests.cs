using System;
using System.Linq;
using PressToShape.Core.Generators;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorLayoutTests
{
    private static readonly int[] OneSource = [1];

    [Fact]
    public void Place_Grid_IsCenteredAndRowByRow()
    {
        var result = GeneratorLayout.Place(new GeneratorSettings { Columns = 3, Rows = 2, SpacingX = 10, SpacingY = 20, OriginX = 100, OriginY = 50 }, OneSource);

        Assert.Equal(6, result.Placements.Length);
        Assert.Equal((90, 40), (result.Placements[0].CenterX, result.Placements[0].CenterY));
        Assert.Equal((110, 60), (result.Placements[5].CenterX, result.Placements[5].CenterY));
        Assert.False(result.IsLimited);
    }

    [Fact]
    public void Place_FullCircle_DoesNotRepeatTheFirstPlace()
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = 4, StartRadius = 10, EndRadius = 10, TurnToCenter = true };

        var copies = GeneratorLayout.Place(settings, OneSource).Placements;

        Assert.Equal(0, copies[1].CenterX, 9);
        Assert.Equal(10, copies[1].CenterY, 9);
        Assert.Equal(90, copies[1].Rotation, 9);
        Assert.Equal(-10, copies[3].CenterY, 9);
    }

    [Fact]
    public void Place_ArcWithTwoRadii_EndsAtTheEndAngleAndRadius()
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Circle, CircleCount = 3, SweepAngle = 180, StartRadius = 10, EndRadius = 30 };

        var last = GeneratorLayout.Place(settings, OneSource).Placements[^1];

        Assert.Equal(-30, last.CenterX, 9);
        Assert.Equal(0, last.CenterY, 9);
    }

    [Theory]
    [InlineData(ScatterAreaType.Rectangle)]
    [InlineData(ScatterAreaType.Ellipse)]
    public void Place_Scatter_StaysInTheArea(ScatterAreaType area)
    {
        var settings = new GeneratorSettings { Layout = GeneratorLayoutType.Scatter, Area = area, ScatterCount = 500, AreaWidth = 100, AreaHeight = 40 };

        var copies = GeneratorLayout.Place(settings, OneSource).Placements;

        Assert.All(copies, c =>
        {
            var x = c.CenterX / 50;
            var y = c.CenterY / 20;
            Assert.True(area == ScatterAreaType.Ellipse ? x * x + y * y <= 1 : Math.Abs(x) <= 1 && Math.Abs(y) <= 1);
        });
    }

    [Fact]
    public void Place_AngleAndMirrored_TurnTheLayout()
    {
        var settings = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 10, Angle = 90, Mirrored = true };

        var first = GeneratorLayout.Place(settings, OneSource).Placements[0];

        Assert.Equal(0, first.CenterX, 9);
        Assert.Equal(5, first.CenterY, 9);
    }

    [Fact]
    public void Place_TooManyCopies_IsLimited()
    {
        var result = GeneratorLayout.Place(new GeneratorSettings { Columns = 100, Rows = 100 }, OneSource);

        Assert.Equal(GeneratorSettings.MaxCopies, result.Placements.Length);
        Assert.True(result.IsLimited);
    }

    [Fact]
    public void Place_TooManyShapes_IsLimited()
    {
        var result = GeneratorLayout.Place(new GeneratorSettings { Columns = 100, Rows = 1 }, [500]);

        Assert.Equal(20, result.Placements.Length);
        Assert.True(result.IsLimited);
    }

    [Fact]
    public void Place_NoSource_GivesNoCopies() => Assert.Empty(GeneratorLayout.Place(new GeneratorSettings(), Array.Empty<int>()).Placements);

    [Fact]
    public void Place_SourcesInOrder_Cycle()
    {
        var copies = GeneratorLayout.Place(new GeneratorSettings(), [1, 1, 1]).Placements;

        Assert.Equal([0, 1, 2, 0, 1, 2, 0, 1, 2], copies.Select(c => c.SourceIndex));
    }
}
