using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class CrashReportViewModelTests
{
    private sealed class TextClipboard : ISystemClipboard
    {
        public bool Succeeds { get; init; } = true;

        public string? Text { get; private set; }

        public Task<bool> WriteTextAsync(string text)
        {
            Text = Succeeds ? text : null;
            return Task.FromResult(Succeeds);
        }

        public Task WriteMarkerAsync(string id) => throw new NotSupportedException();

        public Task<string?> ReadTextAsync() => Task.FromResult(Text);

        public Task<bool> HasPictureAsync() => throw new NotSupportedException();

        public Task<IReadOnlyList<PictureSource>> ReadPicturesAsync() => throw new NotSupportedException();
    }

    private static readonly string Folder = Path.Combine(Path.GetTempPath(), "crashes");

    private static CrashReportViewModel Create(TextClipboard? clipboard = null, FakeUriLauncher? launcher = null, Func<string, bool>? share = null) =>
        new(FakeLocalizer.Create(), "report", Folder, clipboard ?? new TextClipboard(), launcher ?? new FakeUriLauncher(), share);

    [Theory]
    [InlineData(true, "The report was copied.")]
    [InlineData(false, "The report could not be copied.")]
    public async Task Copy_TellsHowItWent(bool succeeds, string status)
    {
        var clipboard = new TextClipboard { Succeeds = succeeds };
        var viewModel = Create(clipboard);

        await viewModel.CopyCommand.ExecuteAsync(null);

        Assert.Equal(succeeds ? "report" : null, clipboard.Text);
        Assert.Equal(status, viewModel.Status);
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, "The folder could not be opened.")]
    public async Task OpenFolder_OpensTheFolderOfTheReports(bool succeeds, string? status)
    {
        var launcher = new FakeUriLauncher { Succeeds = succeeds };
        var viewModel = Create(launcher: launcher);

        await viewModel.OpenFolderCommand.ExecuteAsync(null);

        Assert.Equal([new Uri(Folder)], launcher.Opened);
        Assert.Equal(status, viewModel.Status);
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, "The report could not be shared.")]
    public void Share_HandsOverTheReport(bool succeeds, string? status)
    {
        var shared = new List<string>();
        var viewModel = Create(share: text =>
        {
            shared.Add(text);
            return succeeds;
        });

        viewModel.ShareCommand.Execute(null);

        Assert.Equal(["report"], shared);
        Assert.Equal(status, viewModel.Status);
    }

    [Fact]
    public void Actions_WithASharer_OfferShareInsteadOfTheFolder()
    {
        var desktop = Create();
        var tablet = Create(share: _ => true);

        Assert.Equal((true, true, false), (desktop.CanCopy, desktop.CanOpenFolder, desktop.CanShare));
        Assert.Equal((true, false, true), (tablet.CanCopy, tablet.CanOpenFolder, tablet.CanShare));
    }

    [Fact]
    public void Close_AsksToClose()
    {
        var viewModel = Create();
        var asked = 0;
        viewModel.CloseRequested += (_, _) => asked++;

        viewModel.CloseCommand.Execute(null);

        Assert.Equal(1, asked);
    }
}
