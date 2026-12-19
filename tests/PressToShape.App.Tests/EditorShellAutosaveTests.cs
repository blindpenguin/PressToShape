using System;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class EditorShellAutosaveTests
{
    private sealed class FakeRecoveryDialogs : IRecoveryDialogs
    {
        public Action<RecoveryViewModel> Answer { get; set; } = viewModel => viewModel.Entries[0].RestoreCommand.Execute(null);

        public int ShowCount { get; private set; }

        public Task ShowAsync(RecoveryViewModel viewModel)
        {
            ShowCount++;
            Answer(viewModel);
            return Task.CompletedTask;
        }
    }

    private sealed class CountingShutdown : IAppShutdown
    {
        public int Count { get; private set; }

        public void Shutdown() => Count++;
    }

    private readonly FakeRecoveryStore _store = new();
    private readonly FakeRecoveryDialogs _dialogs = new();
    private readonly FakeMessageDialogs _messages = new();
    private readonly CountingShutdown _shutdown = new();
    private readonly RecoveryDialogHost _host = new();

    private TabletShellViewModel Shell(IRecoveryDialogs? dialogs = null) => new(
        _shutdown,
        FakeLocalizer.Create(),
        TestFileServices.Create(messages: _messages, recovery: _store, recoveryDialogs: dialogs ?? _dialogs),
        new MessageDialogHost(),
        recoveryHost: _host);

    private static FakeOrphan Orphan(double width) => new(RecoveryFile.Write(
        Document.Create("Layer").WithArtboardSize(width, 100),
        new RecoveryHeader(DateTimeOffset.UnixEpoch, "/a/logo.p2s", "logo.p2s")));

    private static void Change(EditorShellViewModel shell) =>
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.WithArtboardSize(700, 100));

    [Fact]
    public async Task Start_CopyRestored_ShowsItAndTakesItOver()
    {
        var orphan = Orphan(300);
        _store.Orphans.Add(orphan);
        var shell = Shell();

        await shell.TryStartAsync();

        Assert.Equal(300, shell.State.Document.ArtboardWidth);
        Assert.True(shell.IsDirty);
        Assert.Equal("logo.p2s", shell.DocumentName);
        Assert.NotNull(_store.Slot.Copy);
        Assert.True(orphan.Deleted);
    }

    [Fact]
    public async Task Start_OwnCopyCannotBeWritten_KeepsTheOldOneUntilDiscarded()
    {
        var orphan = Orphan(300);
        _store.Orphans.Add(orphan);
        _store.Slot.Failure = new System.IO.IOException("full");
        _messages.Answer = UnsavedChoice.DontSave;
        var shell = Shell();

        await shell.TryStartAsync();
        Assert.False(orphan.Deleted);
        Assert.False(orphan.Disposed);
        await shell.ConfirmCloseAsync();

        Assert.True(orphan.Deleted);
    }

    [Fact]
    public async Task Start_UnreadableCopyClosed_KeepsIt()
    {
        var orphan = new FakeOrphan([1, 2, 3]);
        _store.Orphans.Add(orphan);
        _dialogs.Answer = viewModel => viewModel.CloseCommand.Execute(null);
        var shell = Shell();

        await shell.TryStartAsync();

        Assert.Equal(1, _dialogs.ShowCount);
        Assert.False(orphan.Deleted);
        Assert.True(orphan.Disposed);
    }

    [Fact]
    public async Task Back_WhileRecoveryIsOffered_LeavesAndKeepsTheCopy()
    {
        var orphan = Orphan(300);
        _store.Orphans.Add(orphan);
        var shell = Shell(new OverlayRecoveryDialogs(_host));
        var start = shell.TryStartAsync();
        while (!_host.IsOpen)
        {
            await Task.Delay(1);
        }

        Assert.True(await shell.RequestBackAsync());
        await start;

        Assert.Equal(1, _shutdown.Count);
        Assert.False(orphan.Deleted);
        Assert.True(orphan.Disposed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ConfirmClose_UnsavedWork_RemovesTheCopyOnlyWhenDiscarded(bool discard)
    {
        var shell = Shell();
        Change(shell);
        shell.FlushAutosave();
        _messages.Answer = discard ? UnsavedChoice.DontSave : UnsavedChoice.Cancel;

        await shell.ConfirmCloseAsync();

        Assert.Equal(discard, _store.Slot.Copy is null);
    }

    [Fact]
    public void ReleaseAutosave_KeepsTheCopy()
    {
        var shell = Shell();
        Change(shell);
        shell.FlushAutosave();

        shell.ReleaseAutosave();

        Assert.NotNull(_store.Slot.Copy);
        Assert.True(_store.Slot.Disposed);
    }

    // A window can be closed, and New be chosen by its shortcut, while the text box still has the focus.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TextStillBeingTyped_CloseOrNew_AsksAboutIt(bool close)
    {
        var shell = Shell();
        shell.State.TextEdit = new TextEditSession(new TextShape { Text = string.Empty, FontSize = 10 }, isNew: true);
        shell.State.TextEdit.SetContent("Hi");
        _messages.Answer = UnsavedChoice.Cancel;

        if (close)
        {
            Assert.False(await shell.ConfirmCloseAsync());
        }
        else
        {
            await shell.NewCommand.ExecuteAsync(null);
        }

        Assert.Single(_messages.Questions);
        Assert.Single(shell.State.Document.Layers[0].Shapes);
    }
}
