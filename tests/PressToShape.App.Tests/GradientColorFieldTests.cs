using System.Linq;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GradientColorFieldTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);

    private static readonly LinearGradientPaint Linear = new() { Stops = [new(0, Red), new(1, Color.FromRgb(0, 0, 0))], Start = new(0, 0), End = new(1, 0) };

    [Fact]
    public void SetValue_Gradient_ShowsItAndItsFirstColor()
    {
        var field = new ColorFieldViewModel(_ => { }, () => { }, _ => { });
        field.SetEnabled(true);

        field.SetValue(Linear, false);

        Assert.Equal(Linear, field.Paint);
        Assert.Equal(Red, field.Color);
        Assert.True(field.HasColor);
    }

    [Fact]
    public void SetValue_Mixed_ShowsNoPaint()
    {
        var field = new ColorFieldViewModel(_ => { }, () => { }, _ => { });

        field.SetValue(Linear, true);

        Assert.Null(field.Paint);
        Assert.False(field.HasColor);
    }
}
