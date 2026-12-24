using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using PressToShape.App.Controls;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class OverflowToolbarTests
{
    private static (OverflowToolbar Toolbar, Window Window, Button[] Buttons) Show(double width)
    {
        var buttons = Enumerable.Range(0, 3).Select(i => new Button { Width = 100, Content = i }).ToArray();
        var toolbar = new OverflowToolbar { Spacing = 2, ButtonSize = 32, MoreLabel = "More" };
        toolbar.Groups.AddRange(buttons);
        var window = new Window { Width = width, Height = 100, Content = toolbar };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (toolbar, window, buttons);
    }

    private static void Resize(Window window, double width)
    {
        window.Width = width;
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Groups_WideEnough_StayInTheRow() => HeadlessUi.Run(() =>
    {
        var (toolbar, window, buttons) = Show(600);

        Assert.All(buttons, b => Assert.Same(toolbar, b.Parent));
        Assert.False(toolbar.OverflowButton.IsVisible);

        window.Close();
    });

    [Fact]
    public void Groups_NarrowThenWide_MoveIntoTheFlyoutAndBackInOrder() => HeadlessUi.Run(() =>
    {
        var (toolbar, window, buttons) = Show(600);

        Resize(window, 150);

        Assert.Same(toolbar, buttons[0].Parent);
        Assert.NotSame(toolbar, buttons[1].Parent);
        Assert.Contains(OverflowToolbar.OverflowedClass, buttons[2].Classes);
        Assert.Equal(new Control[] { buttons[1], buttons[2] }, ((StackPanel)buttons[1].Parent!).Children);
        Assert.True(toolbar.OverflowButton.IsVisible);
        Assert.Equal("More", AutomationProperties.GetName(toolbar.OverflowButton));

        Resize(window, 600);

        Assert.Equal(new Control[] { buttons[0], buttons[1], buttons[2], toolbar.OverflowButton }, toolbar.Children);
        Assert.DoesNotContain(OverflowToolbar.OverflowedClass, buttons[2].Classes);
        Assert.False(toolbar.OverflowButton.IsVisible);

        window.Close();
    });
}
