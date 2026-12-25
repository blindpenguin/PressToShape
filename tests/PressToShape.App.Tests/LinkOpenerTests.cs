using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public class LinkOpenerTests
{
    [Fact]
    public async Task OpenAsync_Succeeds_ShowsNoMessage()
    {
        var launcher = new FakeUriLauncher();
        var messages = new FakeMessageDialogs();

        await new LinkOpener(launcher, messages, FakeLocalizer.Create()).OpenAsync(AppLinks.Manual);

        Assert.Equal([AppLinks.Manual], launcher.Opened);
        Assert.Empty(messages.Errors);
    }

    [Fact]
    public async Task OpenAsync_Fails_ShowsTheAddress()
    {
        var messages = new FakeMessageDialogs();

        await new LinkOpener(new FakeUriLauncher { Succeeds = false }, messages, FakeLocalizer.Create()).OpenAsync(AppLinks.Shortcuts);

        Assert.Contains(AppLinks.Shortcuts.AbsoluteUri, Assert.Single(messages.Errors));
    }
}

/// <summary>Records the addresses instead of opening a browser.</summary>
internal sealed class FakeUriLauncher : IUriLauncher
{
    public bool Succeeds { get; init; } = true;

    public List<Uri> Opened { get; } = [];

    public Task<bool> OpenAsync(Uri uri)
    {
        Opened.Add(uri);
        return Task.FromResult(Succeeds);
    }
}
