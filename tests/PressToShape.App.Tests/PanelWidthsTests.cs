using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class PanelWidthsTests
{
    [Theory]
    [InlineData(1400, 330, 330, true, 330, 330)]
    [InlineData(960, 330, 330, true, 330, 330)]
    [InlineData(920, 330, 330, true, 310, 310)]
    [InlineData(1000, 520, 300, true, 420, 280)]
    [InlineData(840, 330, 330, true, 280, 280)]
    [InlineData(600, 520, 520, true, 280, 280)]
    [InlineData(600, 330, 330, false, 0, 300)]
    [InlineData(400, 330, 330, false, 0, 280)]
    [InlineData(2000, 10, 9000, true, 280, 520)]
    public void Fit_Widths_KeepTheCanvasWhileThePanelsCanGiveWay(double available, double left, double right, bool showLeft, double expectedLeft, double expectedRight)
    {
        Assert.Equal((expectedLeft, expectedRight), PanelWidths.Fit(available, left, right, showLeft));
    }
}
