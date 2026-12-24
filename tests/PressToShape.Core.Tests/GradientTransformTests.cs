using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public class GradientTransformTests
{
    private static readonly Color Black = Color.FromRgb(0, 0, 0);
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static readonly LinearGradientPaint Linear = new() { Stops = [new(0, Black), new(1, Red)], Start = new(0, 0), End = new(0.5, 1) };

    private static RectangleShape Box(Paint fill) => new() { Width = 10, Height = 10, Appearance = Appearance.Default with { Fill = fill } };

    [Fact]
    public void MirrorX_Linear_MirrorsThePoints()
    {
        var fill = Assert.IsType<LinearGradientPaint>(ShapeMirroring.MirrorX(Box(Linear)).Appearance.Fill);

        Assert.Equal(new BoxPoint(1, 0), fill.Start);
        Assert.Equal(new BoxPoint(0.5, 1), fill.End);
    }

    [Fact]
    public void MirrorX_Text_KeepsTheGradient()
    {
        var text = new TextShape { Width = 10, Height = 10, Appearance = Appearance.Default with { Fill = Linear } };

        Assert.Equal(Linear, ShapeMirroring.MirrorX(text).Appearance.Fill);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Generator_Copies_KeepTheGradientUnlessTheListColorsThem(bool hasColors)
    {
        var generator = new GroupShape
        {
            Children = [Box(Linear)],
            Generator = new GeneratorSettings { Columns = 2, Rows = 1, Colors = hasColors ? [Red] : [] },
        };

        var copy = GeneratorCopies.Complete(generator).Copies[0][0];

        Assert.Equal(hasColors ? (Paint)Red : Linear, copy.Appearance.Fill);
    }
}
