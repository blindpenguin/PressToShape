using System;
using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Threading;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class StartDialogTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private sealed class FakeDialogs : INewDocumentDialogs
    {
        public Func<NewDocumentViewModel, Task> Action { get; set; } = _ => Task.CompletedTask;

        public int ShownCount { get; private set; }

        public Task ShowAsync(NewDocumentViewModel viewModel)
        {
            ShownCount++;
            return Action(viewModel);
        }
    }

    private static (DesktopShellViewModel Shell, FakeDialogs Dialogs, FakeMessageDialogs Messages) CreateShell()
    {
        var dialogs = new FakeDialogs();
        var messages = new FakeMessageDialogs();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), messages, NewDocumentDialogs: dialogs);
        return (new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), services), dialogs, messages);
    }

    [Fact]
    public async Task TryStart_Called_ShowsTheDialogOnlyOnce()
    {
        var (shell, dialogs, _) = CreateShell();

        await shell.TryStartAsync();
        await shell.TryStartAsync();

        Assert.Equal(1, dialogs.ShownCount);
    }

    [Fact]
    public async Task TryStart_DialogClosedWithoutAChoice_KeepsTheBlankDefaultDocument()
    {
        var (shell, dialogs, _) = CreateShell();
        dialogs.Action = viewModel =>
        {
            viewModel.CancelCommand.Execute(null);
            return Task.CompletedTask;
        };

        await shell.TryStartAsync();

        Assert.Equal(1200, shell.State.Document.ArtboardWidth);
        Assert.Equal(800, shell.State.Document.ArtboardHeight);
        Assert.False(shell.IsDirty);
    }

    [Fact]
    public async Task TryStart_SizeChosen_CreatesTheDocumentOfThatSize()
    {
        var (shell, dialogs, _) = CreateShell();
        dialogs.Action = viewModel =>
        {
            viewModel.SelectPresetCommand.Execute(viewModel.Groups[1].Presets[1]);
            viewModel.CreateCommand.Execute(null);
            return Task.CompletedTask;
        };

        await shell.TryStartAsync();

        Assert.Equal(1920, shell.State.Document.ArtboardWidth);
        Assert.Equal(1080, shell.State.Document.ArtboardHeight);
        Assert.False(shell.IsDirty);
    }

    [Fact]
    public async Task TryStart_DialogFails_ReportsAndDoesNotThrow()
    {
        var (shell, dialogs, messages) = CreateShell();
        dialogs.Action = _ => throw new InvalidOperationException("boom");

        await shell.TryStartAsync();

        Assert.Single(messages.Errors);
    }

    [Fact]
    public async Task NewCommand_Executed_ShowsTheDialogEachTime()
    {
        var (shell, dialogs, _) = CreateShell();

        await shell.NewCommand.ExecuteAsync(null);
        await shell.NewCommand.ExecuteAsync(null);

        Assert.Equal(2, dialogs.ShownCount);
    }

    [Fact]
    public void MainWindow_Opened_ShowsTheStartDialogOnce() => HeadlessUi.Run(() =>
    {
        var (shell, dialogs, _) = CreateShell();
        var window = new MainWindow { DataContext = shell };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, dialogs.ShownCount);
        window.Close();
    });
}
