using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using PressToShape.App.Views;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class WindowPlacementTests
{
    private static readonly ScreenArea Laptop = new(new PixelRect(0, 0, 1920, 1040), 1, true);
    private static readonly ScreenArea Monitor = new(new PixelRect(1920, 0, 2560, 1400), 1, false);

    [Fact]
    public void Fit_OnAConnectedScreen_StaysWhereItWas()
    {
        var saved = new WindowPlacement(2200, 100, 1600, 1000, false);

        Assert.Equal(saved, saved.Fit([Laptop, Monitor]));
    }

    [Theory]
    [InlineData(2200, 100)]   // the monitor is gone
    [InlineData(-5000, -5000)]
    [InlineData(1700, 100)]   // mostly off the screen
    [InlineData(100, -300)]   // the title bar is above the screen
    public void Fit_NotReachable_IsCenteredOnTheMainScreen(int x, int y)
    {
        var fitted = new WindowPlacement(x, y, 1000, 700, true).Fit([Laptop])!;

        Assert.Equal(new WindowPlacement(460, 154, 1000, 700, true), fitted);
    }

    [Fact]
    public void Fit_LargerThanTheMainScreen_IsShrunkToIt()
    {
        var fitted = new WindowPlacement(1920, 0, 2560, 1368, false).Fit([Laptop with { WorkingArea = new PixelRect(0, 0, 1366, 728) }])!;

        Assert.Equal(new WindowPlacement(0, 0, 1366, 696, false), fitted);
    }

    [Fact]
    public void Fit_ScaledScreen_UsesItsScaling()
    {
        var screen = new ScreenArea(new PixelRect(0, 0, 3840, 2080), 2, true);

        var fitted = new WindowPlacement(9000, 0, 1000, 700, false).Fit([screen])!;

        Assert.Equal((920, 308), (fitted.X, fitted.Y));
    }

    [Fact]
    public void Fit_WithoutAScreen_IsNull() => Assert.Null(new WindowPlacement(0, 0, 1000, 700, false).Fit([]));

    [Fact]
    public void OnScreen_MaximizedOnAnotherScreen_MovesTheNormalPlaceThere()
    {
        var moved = new WindowPlacement(100, 100, 1000, 700, true).OnScreen(Monitor);

        Assert.True(Monitor.WorkingArea.Contains(new PixelPoint(moved.X, moved.Y)));
    }

    [Theory]
    [InlineData("\"text\"")]
    [InlineData("{\"Width\":\"wide\"}")]
    [InlineData("{\"X\":1,\"Y\":1,\"Width\":0,\"Height\":700}")]
    public void Read_DamagedValue_IsNull(string json) => Assert.Null(WindowPlacement.Read(JsonDocument.Parse(json).RootElement));

    [Fact]
    public void Window_OpensWhereItWasClosed() => HeadlessUi.Run(() =>
    {
        var store = new MemorySettingsStore();
        var first = new MainWindow();
        first.RememberPlacement(store);
        first.Show();
        first.Position = new PixelPoint(30, 40);
        first.Width = 950;
        first.Height = 650;
        Dispatcher.UIThread.RunJobs();
        first.Close();

        var second = new MainWindow();
        second.RememberPlacement(store);

        Assert.Equal(new PixelPoint(30, 40), second.Position);
        Assert.Equal((950, 650), (second.Width, second.Height));
        Assert.Equal(WindowStartupLocation.Manual, second.WindowStartupLocation);
        return true;
    });
}
