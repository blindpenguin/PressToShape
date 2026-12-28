using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class NewDocumentDialogHostTests
{
    private static NewDocumentViewModel NewViewModel() =>
        new(FakeLocalizer.Create(), new RecentFiles(new MemorySettingsStore(), persist: false), () => Task.FromResult(false), _ => Task.FromResult(false));

    private static (TabletShellViewModel Shell, NewDocumentDialogHost Host, FakeShutdown Shutdown) CreateShell()
    {
        var localizer = FakeLocalizer.Create();
        var host = new NewDocumentDialogHost();
        var messages = new MessageDialogHost();
        var services = new FileServices(
            new MemorySettingsStore(),
            new FakeFileStore(),
            new FakeFileDialogs(),
            new OverlayMessageDialogs(messages, localizer),
            RemembersRecentFiles: false,
            NewDocumentDialogs: new OverlayNewDocumentDialogs(host));
        var shutdown = new FakeShutdown();
        return (new TabletShellViewModel(shutdown, localizer, services, messages, new FakeDrawingLibrary(), newDocumentHost: host), host, shutdown);
    }

    [Fact]
    public async Task ShowAsync_Dialog_IsCurrentUntilItCloses()
    {
        var host = new NewDocumentDialogHost();
        var viewModel = NewViewModel();

        var shown = host.ShowAsync(viewModel);

        Assert.True(host.IsOpen);
        Assert.Same(viewModel, host.Current);
        viewModel.CancelCommand.Execute(null);
        await shown;
        Assert.False(host.IsOpen);
        Assert.Null(host.Current);
    }

    [Fact]
    public async Task Dismiss_WhileOpen_ClosesWithoutAChoice()
    {
        var host = new NewDocumentDialogHost();
        var viewModel = NewViewModel();
        var shown = host.ShowAsync(viewModel);

        host.Dismiss();
        await shown;

        Assert.False(host.IsOpen);
        Assert.Equal(NewDocumentOutcome.Cancelled, viewModel.Outcome);
    }

    [Fact]
    public void Dismiss_NothingOpen_DoesNothing()
    {
        var host = new NewDocumentDialogHost();

        host.Dismiss();

        Assert.False(host.IsOpen);
    }

    [Fact]
    public async Task ShowAsync_SecondRequest_WaitsForTheFirst()
    {
        var host = new NewDocumentDialogHost();
        var first = NewViewModel();
        var second = NewViewModel();
        var firstShown = host.ShowAsync(first);

        var secondShown = host.ShowAsync(second);

        Assert.Same(first, host.Current);
        Assert.False(secondShown.IsCompleted);
        first.CancelCommand.Execute(null);
        await firstShown;
        await Task.Yield();
        Assert.Same(second, host.Current);
        second.CancelCommand.Execute(null);
        await secondShown;
    }

    [Fact]
    public async Task Back_WhileTheDialogIsOpen_ClosesOnlyTheDialog()
    {
        var (shell, host, shutdown) = CreateShell();
        var viewModel = NewViewModel();
        var shown = host.ShowAsync(viewModel);

        var left = await shell.RequestBackAsync();
        await shown;

        Assert.False(left);
        Assert.Equal(0, shutdown.Calls);
        Assert.False(host.IsOpen);
    }

    [Fact]
    public async Task Leave_WhileTheDialogIsOpen_ClosesOnlyTheDialog()
    {
        var (shell, host, shutdown) = CreateShell();
        var shown = host.ShowAsync(NewViewModel());

        var left = await shell.RequestLeaveAsync();
        await shown;

        Assert.False(left);
        Assert.Equal(0, shutdown.Calls);
    }

    [Fact]
    public async Task StartDialog_ShownThroughTheShell_AppearsInTheHost()
    {
        var (shell, host, _) = CreateShell();

        var started = shell.NewCommand.ExecuteAsync(null);

        Assert.True(host.IsOpen);
        await shell.RequestBackAsync();
        await started;
        Assert.False(host.IsOpen);
    }

    [Fact]
    public void TabletView_Builds_AndItsControlsHaveTouchSize() => HeadlessUi.Run(() =>
    {
        var view = new TabletNewDocumentView { DataContext = NewViewModel() };
        var host = new Border { Child = view };
        host.Classes.Add("touch");
        TouchSizes.ApplyTo(host);
        var window = new Window { Width = 1280, Height = 720, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var controls = view.GetVisualDescendants().OfType<Control>()
            .Where(c => c is Button or TextBox or ComboBox or ListBoxItem && c.TemplatedParent is null && c.IsEffectivelyVisible)
            .ToList();
        Assert.NotEmpty(controls);
        Assert.All(controls, c => Assert.True(c.Bounds.Height >= 47.5, $"{c.GetType().Name} is {c.Bounds.Height:0} high"));

        window.Close();
    });

    [Fact]
    public void TabletShellView_Loaded_ShowsTheGallery_AndNewShowsTheDialogOverIt() => HeadlessUi.Run(() =>
    {
        var (shell, host, _) = CreateShell();
        var window = new Window { Width = 1280, Height = 720, Content = new TabletShellView { DataContext = shell } };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.True(shell.Gallery.IsOpen);
        Assert.False(host.IsOpen);
        Assert.Contains(window.GetVisualDescendants().OfType<GalleryView>(), v => v.IsEffectivelyVisible);

        shell.Gallery.NewCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Contains(window.GetVisualDescendants().OfType<TabletNewDocumentView>(), v => v.IsEffectivelyVisible);
        host.Dismiss();
        Dispatcher.UIThread.RunJobs();
        Assert.False(host.IsOpen);
        window.Close();
    });

    [Fact]
    public async Task Back_WhileSelectingInTheGallery_LeavesTheModeAndStays()
    {
        var (shell, _, shutdown) = CreateShell();
        shell.Gallery.IsOpen = true;
        shell.Gallery.SelectCommand.Execute(null);

        var left = await shell.RequestBackAsync();

        Assert.False(left);
        Assert.False(shell.Gallery.IsSelecting);
        Assert.Equal(0, shutdown.Calls);
    }
}
