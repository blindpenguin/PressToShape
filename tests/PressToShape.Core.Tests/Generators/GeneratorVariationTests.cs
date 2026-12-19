using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorVariationTests
{
    private static readonly GeneratorSettings Row = new() { Columns = 3, Rows = 1, SpacingX = 10 };

    [Fact]
    public void Place_StartAndEnd_SpreadOverTheCopies()
    {
        var settings = Row with { Size = new Variation(100, 50), Rotation = new Variation(0, 90), Opacity = new Variation(100, 0) };

        var copies = GeneratorLayout.Place(settings, [1]).Placements;

        Assert.Equal([1, 0.75, 0.5], copies.Select(c => c.Scale));
        Assert.Equal([0, 45, 90], copies.Select(c => c.Rotation));
        Assert.Equal([1, 0.5, 0], copies.Select(c => c.Opacity));
    }

    [Fact]
    public void Place_ProgressByDistance_IsSameForSameDistance()
    {
        var settings = Row with { ProgressBy = ProgressType.Distance, Size = new Variation(100, 50) };

        var copies = GeneratorLayout.Place(settings, [1]).Placements;

        Assert.Equal([0.5, 1, 0.5], copies.Select(c => c.Scale));
    }

    [Fact]
    public void Place_ChangeOneRandomAmount_LeavesTheOthers()
    {
        var before = GeneratorLayout.Place(Row with { Rotation = new Variation(0, 0, 90), FlipShare = 50 }, [1]).Placements;
        var after = GeneratorLayout.Place(Row with { Rotation = new Variation(0, 0, 90), FlipShare = 50, Size = new Variation(100, 100, 40), PositionJitter = 5 }, [1]).Placements;

        Assert.Equal(before.Select(c => (c.Rotation, c.Flipped)), after.Select(c => (c.Rotation, c.Flipped)));
        Assert.NotEqual(before.Select(c => c.Scale), after.Select(c => c.Scale));
    }

    [Fact]
    public void Place_Colors_FollowTheMode()
    {
        var black = Color.FromRgb(0, 0, 0);
        var white = Color.FromRgb(200, 200, 200);
        var settings = Row with { Colors = [black, white], ColorMode = ColorModeType.Gradient };

        var gradient = GeneratorLayout.Place(settings, [1]).Placements;
        var inOrder = GeneratorLayout.Place(settings with { ColorMode = ColorModeType.InOrder }, [1]).Placements;
        var random = GeneratorLayout.Place(settings with { ColorMode = ColorModeType.Random }, [1]).Placements;

        Assert.Equal([black, Color.FromRgb(100, 100, 100), white], gradient.Select(c => c.Color!.Value));
        Assert.Equal([black, white, black], inOrder.Select(c => c.Color!.Value));
        Assert.All(random, c => Assert.Contains(c.Color!.Value, settings.Colors));
        Assert.All(GeneratorLayout.Place(Row, [1]).Placements, c => Assert.Null(c.Color));
    }
}
