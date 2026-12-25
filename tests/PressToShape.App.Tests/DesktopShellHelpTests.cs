using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels;
using PressToShape.App.ViewModels.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

public class DesktopShellHelpTests
{
    private readonly FakeUriLauncher _launcher = new();
    private readonly FakeAboutDialogs _about = new();

    private DesktopShellViewModel CreateShell(bool withHelp = true) =>
        new(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(), withHelp ? new HelpServices(_launcher, _about) : null);

    private static MenuItemViewModel Item(DesktopShellViewModel shell, string header) =>
        shell.MenuBar.Menus.Single(m => m.Header == "_Help").Children.Single(c => c.Header == header);

    [Fact]
    public void HelpItems_WithHelpServices_AreEnabled()
    {
        var shell = CreateShell();

        Assert.All(shell.MenuBar.Menus.Single(m => m.Header == "_Help").Children, item => Assert.True(item.IsEnabled));
        Assert.Equal("F1", Item(shell, "User _Manual").Gesture);
    }

    [Fact]
    public void HelpItems_WithoutHelpServices_AreDisabled() =>
        Assert.All(CreateShell(withHelp: false).MenuBar.Menus.Single(m => m.Header == "_Help").Children, item => Assert.False(item.IsEnabled));

    [Fact]
    public void ManualAndShortcuts_Chosen_OpenTheirPages()
    {
        var shell = CreateShell();

        Item(shell, "User _Manual").Command!.Execute(null);
        Item(shell, "_Keyboard Shortcuts").Command!.Execute(null);

        Assert.Equal([AppLinks.Manual, AppLinks.Shortcuts], _launcher.Opened);
    }

    [Fact]
    public void About_Chosen_ShowsTheDialog()
    {
        var shell = CreateShell();

        Item(shell, "_About PressToShape").Command!.Execute(null);

        Assert.Single(_about.Shown);
    }

    private sealed class FakeAboutDialogs : IAboutDialogs
    {
        public List<AboutViewModel> Shown { get; } = [];

        public Task ShowAsync(AboutViewModel viewModel)
        {
            Shown.Add(viewModel);
            return Task.CompletedTask;
        }
    }
}
