using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class AboutWindowTests
{
    private static AboutWindow Show()
    {
        var localizer = FakeLocalizer.Create();
        var window = new AboutWindow
        {
            DataContext = new AboutViewModel(localizer, new LinkOpener(new FakeUriLauncher(), new FakeMessageDialogs(), localizer), null, null),
        };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    [Fact]
    public void Window_Shown_HasTheIconAndThreeLinks() => HeadlessUi.Run(() =>
    {
        var window = Show();

        Assert.NotNull(window.GetVisualDescendants().OfType<Image>().Single().Source);
        Assert.Equal(3, window.GetVisualDescendants().OfType<HyperlinkButton>().Count());
        window.Close();
    });

    [Fact]
    public void Escape_ClosesTheWindow() => HeadlessUi.Run(() =>
    {
        var window = Show();
        var closed = false;
        window.Closed += (_, _) => closed = true;

        window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        Dispatcher.UIThread.RunJobs();

        Assert.True(closed);
    });
}
