using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

public class StartWithFilesTests
{
    private sealed class FakeAppLauncher : IAppLauncher
    {
        public List<string> Opened { get; } = [];

        public bool Works { get; set; } = true;

        public bool OpenInNewWindow(string path)
        {
            Opened.Add(path);
            return Works;
        }
    }

    private sealed class FakeRecoveryDialogs : IRecoveryDialogs
    {
        public int ShowCount { get; private set; }

        public Task ShowAsync(RecoveryViewModel viewModel)
        {
            ShowCount++;
            viewModel.Entries[0].RestoreCommand.Execute(null);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeNewDocumentDialogs : INewDocumentDialogs
    {
        public int ShowCount { get; private set; }

        public Task ShowAsync(NewDocumentViewModel viewModel)
        {
            ShowCount++;
            return Task.CompletedTask;
        }
    }

    private readonly FakeFileStore _files = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly FakeAppLauncher _launcher = new();
    private readonly FakeRecoveryStore _recovery = new();
    private readonly FakeRecoveryDialogs _recoveryDialogs = new();
    private readonly FakeNewDocumentDialogs _newDocument = new();

    private DesktopShellViewModel Shell(params string[] paths) => Shell(new StartRequest(paths, true));

    private DesktopShellViewModel Shell(StartRequest request) => new(
        new FakeShutdown(),
        FakeLocalizer.Create(),
        TestFileServices.Create(files: _files, messages: _messages, recovery: _recovery, recoveryDialogs: _recoveryDialogs) with
        {
            NewDocumentDialogs = _newDocument,
            AppLauncher = _launcher,
        })
    {
        StartRequest = request,
    };

    private void AddFile(string path, double width) =>
        _files.Files[path] = ProjectFile.Write(Document.Create("Layer").WithArtboardSize(width, 100));

    private void AddOrphan() => _recovery.Orphans.Add(new FakeOrphan(RecoveryFile.Write(
        Document.Create("Layer").WithArtboardSize(300, 100),
        new RecoveryHeader(DateTimeOffset.UnixEpoch, "/a/logo.p2s", "logo.p2s"))));

    [Fact]
    public async Task Start_WithOneFile_OpensItWithoutTheNewDocumentDialog()
    {
        AddFile("/a/one.p2s", 500);
        var shell = Shell("/a/one.p2s");

        await shell.TryStartAsync();

        Assert.Equal(500, shell.State.Document.ArtboardWidth);
        Assert.Equal("one.p2s", shell.DocumentName);
        Assert.False(shell.IsDirty);
        Assert.Equal(0, _newDocument.ShowCount);
        Assert.Empty(_launcher.Opened);
    }

    [Fact]
    public async Task Start_WithSeveralFiles_OpensTheOthersInNewWindows()
    {
        AddFile("/a/one.p2s", 500);
        var shell = Shell("/a/one.p2s", "/a/two.p2s", "/a/three.p2s");

        await shell.TryStartAsync();

        Assert.Equal("one.p2s", shell.DocumentName);
        Assert.Equal(["/a/two.p2s", "/a/three.p2s"], _launcher.Opened);
    }

    [Fact]
    public async Task Start_FileMissing_TellsItAndShowsTheNewDocumentDialog()
    {
        var shell = Shell("/a/gone.p2s");

        await shell.TryStartAsync();

        Assert.Single(_messages.Errors);
        Assert.Equal(1, _newDocument.ShowCount);
    }

    [Fact]
    public async Task Start_CopyRestored_KeepsItAndOpensEveryFileInANewWindow()
    {
        AddOrphan();
        var shell = Shell("/a/one.p2s", "/a/two.p2s");

        await shell.TryStartAsync();

        Assert.Equal(300, shell.State.Document.ArtboardWidth);
        Assert.Equal(["/a/one.p2s", "/a/two.p2s"], _launcher.Opened);
        Assert.Equal(0, _newDocument.ShowCount);
    }

    [Fact]
    public async Task Start_OpenedByTheApp_DoesNotOfferRecovery()
    {
        AddOrphan();
        AddFile("/a/one.p2s", 500);
        var shell = Shell(new StartRequest(["/a/one.p2s"], false));

        await shell.TryStartAsync();

        Assert.Equal(0, _recoveryDialogs.ShowCount);
        Assert.Equal(500, shell.State.Document.ArtboardWidth);
    }

    [Fact]
    public async Task Start_NewWindowCannotBeStarted_TellsItAndGoesOn()
    {
        AddFile("/a/one.p2s", 500);
        _launcher.Works = false;
        var shell = Shell("/a/one.p2s", "/a/two.p2s", "/a/three.p2s");

        await shell.TryStartAsync();

        Assert.Equal(2, _messages.Errors.Count);
        Assert.Contains("two.p2s", _messages.Errors[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "/opt/p2s/PressToShape.Desktop", "/opt/p2s/PressToShape.Desktop")]
    [InlineData("/home/u/PressToShape.AppImage", "/tmp/.mount/PressToShape.Desktop", "/home/u/PressToShape.AppImage")]
    public void OpenInNewWindow_StartsTheProgramWithThePath(string? appImage, string running, string expected)
    {
        ProcessStartInfo? started = null;
        var launcher = new ProcessAppLauncher(info => started = info, _ => appImage, running);

        Assert.True(launcher.OpenInNewWindow("/a/my drawing.p2s"));

        Assert.Equal(expected, started!.FileName);
        Assert.Equal(["--opened-by-app", "/a/my drawing.p2s"], started.ArgumentList);
    }

    [Fact]
    public void OpenInNewWindow_StartFails_ReturnsFalse()
    {
        var launcher = new ProcessAppLauncher(_ => throw new InvalidOperationException(), _ => null, "/opt/app");

        Assert.False(launcher.OpenInNewWindow("/a/one.p2s"));
    }
}
