using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DesktopShellHelpKeyTests
{
    [Fact]
    public void F1_Pressed_OpensTheManual() => HeadlessUi.Run(() =>
    {
        var launcher = new FakeUriLauncher();
        var shell = new DesktopShellViewModel(
            new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), new HelpServices(launcher, new AvaloniaAboutDialogs(() => null)));
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = 1280, Height = 800, Content = view };
        window.Show();
        view.Focus();
        Dispatcher.UIThread.RunJobs();

        window.KeyPress(Key.F1, RawInputModifiers.None, PhysicalKey.F1, null);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal([AppLinks.Manual], launcher.Opened);
        window.Close();
    });
}
