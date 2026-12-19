using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests.Generators;

public class GeneratorCopiesTests
{
    private static readonly RectangleShape Square = new() { X = 0, Y = 0, Width = 10, Height = 10, Radii = CornerRadii.Uniform(2) };

    private static GroupShape Generator(GeneratorSettings settings, params Shape[] sources) =>
        new() { Children = [.. sources], Generator = settings };

    private static GeneratorSettings One => new() { Columns = 1, Rows = 1, OriginX = 100, OriginY = 100 };

    [Fact]
    public void Of_Rectangle_PlacesAndScalesIt()
    {
        var copy = (RectangleShape)GeneratorCopies.Of(Generator(One with { Size = Variation.Constant(200) }, Square)).Copies[0][0];

        Assert.Equal((90, 90, 20, 20), (copy.X, copy.Y, copy.Width, copy.Height));
        Assert.Equal(4, copy.Radii.TopLeft);
    }

    [Fact]
    public void Of_Text_IgnoresStretch()
    {
        var text = new TextShape { Width = 20, Height = 10, FontSize = 10, Text = "a" };

        var copy = (TextShape)GeneratorCopies.Of(Generator(One with { Size = Variation.Constant(200), Width = Variation.Constant(300) }, text)).Copies[0][0];

        Assert.Equal((40, 20, 20), (copy.Width, copy.Height, copy.FontSize));
    }

    [Fact]
    public void Of_Group_PlacesShapesAboutItsCenter()
    {
        var group = new GroupShape { Children = [Square, Square with { Id = System.Guid.NewGuid(), X = 30 }] };

        var copy = GeneratorCopies.Of(Generator(One with { Width = Variation.Constant(200) }, group)).Copies[0];

        Assert.Equal([60, 120], copy.Select(s => s.X));
        Assert.All(copy, s => Assert.Equal(20, s.Width));
    }

    [Fact]
    public void Of_GroupWithTurnedShape_IsNotStretched()
    {
        var group = new GroupShape { Children = [Square with { Rotation = 30 }] };

        var copy = GeneratorCopies.Of(Generator(One with { Width = Variation.Constant(200) }, group)).Copies[0];

        Assert.Equal(10, copy[0].Width);
    }

    [Fact]
    public void Of_LiveShape_CopiesItsResult()
    {
        var live = new GroupShape { IsLive = true, Children = [Square] };

        var copy = GeneratorCopies.Of(Generator(One, live)).Copies[0];

        Assert.IsType<PathShape>(Assert.Single(copy));
    }

    [Fact]
    public void Of_ColorsAndStroke_ReplaceOnlyWhatIsThere()
    {
        var red = Color.FromRgb(255, 0, 0);
        var source = Square with { Appearance = new Appearance { Fill = Color.FromRgb(0, 0, 0), StrokeWidth = 2, Opacity = 0.5 } };

        var copy = GeneratorCopies.Of(Generator(
            One with { Colors = [red], ColorTarget = ColorTargetType.Both, StrokeWidth = Variation.Constant(300), Opacity = Variation.Constant(50) },
            source)).Copies[0][0];

        Assert.Equal(new Appearance { Fill = red, StrokeWidth = 6, Opacity = 0.25 }, copy.Appearance);
    }

    [Fact]
    public void Box_FollowsTheCopies_InEitherInitializerOrder()
    {
        var settings = new GeneratorSettings { Columns = 3, Rows = 1, SpacingX = 20, OriginX = 100, OriginY = 100 };

        var first = new GroupShape { Children = [Square], Generator = settings };
        var second = new GroupShape { Generator = settings, Children = [Square] };

        Assert.Equal((75, 95, 50, 10), (first.X, first.Y, first.Width, first.Height));
        Assert.Equal(first.Bounds, second.Bounds);
    }

    [Fact]
    public void Box_WithoutVisibleSource_IsThatOfTheSources()
    {
        var generator = Generator(One, Square with { IsVisible = false });

        Assert.Equal(Square.Bounds, generator.Bounds);
        Assert.Empty(GeneratorCopies.Of(generator).Copies);
    }

    [Fact]
    public void Init_LiveAndGenerator_Throws() =>
        Assert.Throws<System.ArgumentException>(() => new GroupShape { IsLive = true, Generator = One, Children = [Square] });
}
