using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DesktopShellRulerKeyTests
{
    [Fact]
    public void CtrlR_Pressed_TogglesTheRulers() => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = 1280, Height = 800, Content = view };
        window.Show();
        view.Focus();
        Dispatcher.UIThread.RunJobs();
        var before = shell.State.Snapping.ShowRulers;

        window.KeyPress(Key.R, RawInputModifiers.Control, PhysicalKey.R, "r");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(!before, shell.State.Snapping.ShowRulers);
        window.Close();
    });
}
