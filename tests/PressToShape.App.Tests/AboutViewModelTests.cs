using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

public class AboutViewModelTests
{
    private static (AboutViewModel About, FakeUriLauncher Launcher) Create(string? tag = null)
    {
        var localizer = FakeLocalizer.Create();
        var launcher = new FakeUriLauncher();
        return (new AboutViewModel(localizer, new LinkOpener(launcher, new FakeMessageDialogs(), localizer), tag, null), launcher);
    }

    [Fact]
    public void Version_WithATag_ShowsTheTag() =>
        Assert.Equal("Version: nightly-20261225", Create("nightly-20261225").About.Version);

    [Fact]
    public void Links_EachOpensItsFixedAddress()
    {
        var (about, launcher) = Create();

        about.OpenRepositoryCommand.Execute(null);
        about.OpenManualCommand.Execute(null);
        about.OpenNoticesCommand.Execute(null);

        Assert.Equal([AppLinks.Repository, AppLinks.Manual, AppLinks.ThirdPartyNotices], launcher.Opened);
    }
}
