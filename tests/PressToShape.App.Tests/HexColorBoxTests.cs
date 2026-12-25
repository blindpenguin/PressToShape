using System;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.Workspace;
using Xunit;
using Color = Avalonia.Media.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class HexColorBoxTests
{
    private static void WithBox(Action<Window, HexColorBox> test) => HeadlessUi.Run(() =>
    {
        var box = new HexColorBox { Color = Color.FromRgb(255, 0, 0) };
        var window = new Window { Content = box, Width = 200, Height = 60 };
        window.Show();
        box.Focus();
        Dispatcher.UIThread.RunJobs();
        try
        {
            test(window, box);
        }
        finally
        {
            window.Close();
        }

        return true;
    });

    [Theory]
    [InlineData("#0080FF", 0, 128, 255, 255)]
    [InlineData("0080ff40", 0, 128, 255, 64)]
    public void TryParse_Color_ReadsTheChannels(string text, byte r, byte g, byte b, byte a)
    {
        Assert.True(HexColor.TryParse(text, out var color));
        Assert.Equal((r, g, b, a), (color.R, color.G, color.B, color.A));
    }

    [Theory]
    [InlineData("")]
    [InlineData("#12345")]
    [InlineData("#GG0000")]
    public void TryParse_NoColor_IsFalse(string text) => Assert.False(HexColor.TryParse(text, out _));

    [Fact]
    public void Enter_TypedColor_SetsItAndReportsIt() => WithBox((window, box) =>
    {
        var chosen = 0;
        box.Chosen += (_, _) => chosen++;

        box.Text = "00ff00";
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);

        Assert.Equal(Color.FromRgb(0, 255, 0), box.Color);
        Assert.Equal("#00FF00", box.Text);
        Assert.Equal(1, chosen);
    });

    [Theory]
    [InlineData(PhysicalKey.Enter, "nonsense")]
    [InlineData(PhysicalKey.Escape, "00ff00")]
    public void Key_InvalidOrCanceledEntry_ShowsTheColorAgain(PhysicalKey key, string typed) => WithBox((window, box) =>
    {
        box.Text = typed;
        window.KeyPressQwerty(key, RawInputModifiers.None);

        Assert.Equal(Color.FromRgb(255, 0, 0), box.Color);
        Assert.Equal("#FF0000", box.Text);
    });
}
