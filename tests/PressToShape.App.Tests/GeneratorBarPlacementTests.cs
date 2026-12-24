using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorBarPlacementTests
{
    // A grid of 3 by 3 copies, 240 by 240 units, around (0, 0).
    private static GroupShape Make() => new()
    {
        Children = [new RectangleShape { X = -20, Y = -20, Width = 40, Height = 40 }],
        Generator = new GeneratorSettings(),
    };

    private static (double X, double Y) Place(double originX, double originY, double height = 800) =>
        GeneratorBarPlacement.Of(Make(), 100, originX, originY, 1000, height, 300, 40);

    [Fact]
    public void Of_RoomBelow_IsCenteredBelowTheStepper() => Assert.Equal((350, 482), Place(500, 300));

    [Fact]
    public void Of_NoRoomBelow_GoesAbove() => Assert.Equal((350, 396), Place(500, 600));

    [Fact]
    public void Of_NoRoomBelowOrAbove_StaysInsideAtTheBottom()
    {
        var (x, y) = Place(500, 150, height: 300);

        Assert.Equal(252, y);
        Assert.InRange(x, 8, 692);
    }

    // The stepper below the box is at the bottom edge: the bar moves aside.
    [Fact]
    public void Of_StepperAtTheBottomEdge_DoesNotCoverIt()
    {
        var (x, y) = Place(500, 120, height: 300);

        var stepper = CountSteppers.Of(Make(), 100, 500, 120)[0];
        Assert.False(y < stepper.Y + 30 && y + 40 > stepper.Y - 30 && x < stepper.X + 80 && x + 300 > stepper.X - 80);
    }

    [Fact]
    public void Of_GeneratorAtTheSide_StaysInsideTheCanvas()
    {
        Assert.Equal(8, Place(0, 300).X);
        Assert.Equal(692, Place(1000, 300).X);
    }
}
