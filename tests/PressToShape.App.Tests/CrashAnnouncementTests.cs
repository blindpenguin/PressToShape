using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

public class CrashAnnouncementTests
{
    private sealed class Dialogs(List<string> log) : ICrashDialogs, IRecoveryDialogs, INewDocumentDialogs
    {
        public bool CrashFails { get; init; }

        public Action<RecoveryViewModel> Recovery { get; init; } = viewModel => viewModel.Entries[0].RestoreCommand.Execute(null);

        public Task ShowAsync(CrashReportViewModel viewModel)
        {
            log.Add("crash");
            return CrashFails ? Task.FromException(new InvalidOperationException()) : Task.CompletedTask;
        }

        public Task ShowAsync(RecoveryViewModel viewModel)
        {
            log.Add("recovery");
            Recovery(viewModel);
            return Task.CompletedTask;
        }

        public Task ShowAsync(NewDocumentViewModel viewModel)
        {
            log.Add("new");
            return Task.CompletedTask;
        }
    }

    private readonly List<string> _log = [];
    private readonly FakeCrashReportStore _reports = new() { Unannounced = "report" };
    private readonly FakeRecoveryStore _copies = new();
    private readonly FakeMessageDialogs _messages = new();

    private DesktopShellViewModel Desktop(Dialogs dialogs) => new(
        new FakeShutdown(),
        FakeLocalizer.Create(),
        TestFileServices.Create(messages: _messages, recovery: _copies, recoveryDialogs: dialogs) with
        {
            NewDocumentDialogs = dialogs,
            Crashes = new CrashServices(_reports, dialogs),
        });

    private void AddCopy() => _copies.Orphans.Add(new FakeOrphan(RecoveryFile.Write(
        Document.Create("Layer"), new RecoveryHeader(DateTimeOffset.UnixEpoch, null, "logo.p2s"))));

    [Fact]
    public async Task Start_AfterACrash_TellsOfItBeforeTheNewDocumentDialog()
    {
        await Desktop(new Dialogs(_log)).TryStartAsync();

        Assert.Equal(["crash", "new"], _log);
    }

    [Fact]
    public async Task Start_WithoutACrash_ShowsNoMessage()
    {
        _reports.Unannounced = null;

        await Desktop(new Dialogs(_log)).TryStartAsync();

        Assert.Equal(["new"], _log);
    }

    [Fact]
    public async Task Start_CopyRestored_TellsOfTheCrashAfterTheRecovery()
    {
        AddCopy();

        await Desktop(new Dialogs(_log)).TryStartAsync();

        Assert.Equal(["recovery", "crash"], _log);
    }

    [Fact]
    public async Task Start_LeftDuringRecovery_KeepsTheReportForTheNextStart()
    {
        AddCopy();

        await Desktop(new Dialogs(_log) { Recovery = viewModel => viewModel.Abandon() }).TryStartAsync();

        Assert.Equal(["recovery"], _log);
        Assert.Equal("report", _reports.Unannounced);
    }

    [Fact]
    public async Task Start_MessageFails_GoesOn()
    {
        await Desktop(new Dialogs(_log) { CrashFails = true }).TryStartAsync();

        Assert.Equal(["crash", "new"], _log);
        Assert.Single(_messages.Errors);
    }

    [Fact]
    public async Task TabletStart_AfterACrash_TellsOfItOverTheGallery()
    {
        var services = TestFileServices.Create(messages: _messages) with
        {
            DocumentExporter = new FakeThumbnails(),
            Crashes = new CrashServices(_reports, new Dialogs(_log)),
        };
        var shell = new TabletShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), services, new MessageDialogHost(), new FakeDrawingLibrary());

        await shell.TryStartAsync();

        Assert.Equal(["crash"], _log);
        Assert.True(shell.Gallery.IsOpen);
    }
}
