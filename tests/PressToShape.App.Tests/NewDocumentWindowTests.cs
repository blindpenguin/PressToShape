using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class NewDocumentWindowTests
{
    private static NewDocumentViewModel NewViewModel() =>
        new(FakeLocalizer.Create(), new RecentFiles(new MemorySettingsStore(), persist: false), () => Task.FromResult(false), _ => Task.FromResult(false));

    [Fact]
    public void Window_ViewModelRequestsClose_ClosesTheWindow() => HeadlessUi.Run(() =>
    {
        var window = new NewDocumentWindow { DataContext = NewViewModel() };
        var viewModel = (NewDocumentViewModel)window.DataContext!;
        window.Show();
        var closed = 0;
        window.Closed += (_, _) => closed++;

        viewModel.CancelCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, closed);
    });

    [Fact]
    public void Window_ThePreviousViewModelRequestsClose_DoesNotCloseTheWindow() => HeadlessUi.Run(() =>
    {
        var first = NewViewModel();
        var window = new NewDocumentWindow { DataContext = first };
        window.DataContext = NewViewModel();
        window.Show();
        var closed = 0;
        window.Closed += (_, _) => closed++;

        first.CancelCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(0, closed);
        window.Close();
    });

    [Fact]
    public void Dialogs_WithoutAnOwner_ShowNothingAndLeaveItCancelled() => HeadlessUi.Run(() =>
    {
        var dialogs = new AvaloniaNewDocumentDialogs(() => null);
        var viewModel = NewViewModel();

        var task = dialogs.ShowAsync(viewModel);
        Dispatcher.UIThread.RunJobs();

        Assert.True(task.IsCompletedSuccessfully);
        Assert.Equal(NewDocumentOutcome.Cancelled, viewModel.Outcome);
    });

    [Fact]
    public void Dialogs_WithAnOwner_ShowTheWindowAndReturnWhenItCloses() => HeadlessUi.Run(() =>
    {
        var owner = new Window();
        owner.Show();
        var dialogs = new AvaloniaNewDocumentDialogs(() => owner);
        var viewModel = NewViewModel();
        viewModel.WidthText = "100";
        viewModel.HeightText = "50";

        var task = dialogs.ShowAsync(viewModel);
        Dispatcher.UIThread.RunJobs();
        Assert.False(task.IsCompleted);
        viewModel.CreateCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.True(task.IsCompletedSuccessfully);
        Assert.Equal(NewDocumentOutcome.Created, viewModel.Outcome);
        owner.Close();
    });
}
