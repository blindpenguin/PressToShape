using System;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class DocumentSettingsShellTests
{
    private sealed class FakeDialogs(Action<DocumentSettingsViewModel> answer) : IDocumentSettingsDialogs
    {
        public Task ShowAsync(DocumentSettingsViewModel viewModel)
        {
            answer(viewModel);
            return Task.CompletedTask;
        }
    }

    private static DesktopShellViewModel Shell(Action<DocumentSettingsViewModel> answer) =>
        new(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { DocumentSettingsDialogs = new FakeDialogs(answer) });

    private static async Task Run(DesktopShellViewModel shell) => await shell.DocumentSettingsCommand.ExecuteAsync(null);

    [Fact]
    public async Task Apply_NewSize_IsOneUndoStep_MovesTheContent_AndFitsTheView()
    {
        var shell = Shell(dialog =>
        {
            dialog.WidthText = "2400";
            dialog.ApplyCommand.Execute(null);
        });
        TestSelection.AddAndSelect(shell.State);
        shell.State.SetViewport(800, 600);
        shell.Canvas.ViewportWidth = 800;
        shell.Canvas.ViewportHeight = 600;
        shell.State.SetZoom(300);
        var steps = shell.State.History.Steps.Count;

        await Run(shell);

        Assert.Equal(2400, shell.State.Document.ArtboardWidth);
        Assert.Equal(600, shell.State.Document.Layers[0].Shapes.Single().X);
        Assert.Equal(steps + 1, shell.State.History.Steps.Count);
        Assert.NotEqual(300, shell.State.ZoomPercent);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnchangedSizeOrCancel_LeavesTheDocument(bool apply)
    {
        var shell = Shell(dialog => (apply ? dialog.ApplyCommand : (System.Windows.Input.ICommand)dialog.CancelCommand).Execute(null));
        var document = shell.State.Document;

        await Run(shell);

        Assert.Same(document, shell.State.Document);
    }

    [Fact]
    public void Command_WithoutDialogs_IsDisabled()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());

        Assert.False(shell.DocumentSettingsCommand.CanExecute(null));
    }

    [Fact]
    public void Command_DuringADrag_IsDisabled()
    {
        var shell = Shell(_ => { });

        shell.State.IsDragInProgress = true;

        Assert.False(shell.DocumentSettingsCommand.CanExecute(null));
    }

    [Fact]
    public async Task Command_FinishesAPenPathFirst_SoItMovesWithTheContent()
    {
        var shell = Shell(dialog =>
        {
            dialog.WidthText = "2400";
            dialog.ApplyCommand.Execute(null);
        });
        shell.State.ActiveTool = Tool.Pen;
        shell.Canvas.ViewportWidth = 1200;
        shell.Canvas.ViewportHeight = 800;
        foreach (var x in new[] { 100d, 300d })
        {
            shell.Canvas.PointerPressed(x, 100);
            shell.Canvas.PointerReleased(x, 100);
        }

        Assert.Empty(shell.State.Document.Layers[0].Shapes);

        await Run(shell);

        var path = Assert.Single(shell.State.Document.Layers[0].Shapes);
        Assert.True(path.X >= 600);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TabletBackOrLeave_ClosesOnlyTheDialog(bool back)
    {
        var localizer = FakeLocalizer.Create();
        var host = new DocumentSettingsDialogHost();
        var shutdown = new FakeShutdown();
        var shell = new TabletShellViewModel(
            shutdown, localizer, TestFileServices.Create() with { DocumentSettingsDialogs = new OverlayDocumentSettingsDialogs(host) },
            new MessageDialogHost(), new FakeDrawingLibrary(), documentSettingsHost: host);
        var command = shell.DocumentSettingsCommand.ExecuteAsync(null);
        Assert.True(host.IsOpen);

        var left = back ? await shell.RequestBackAsync() : await shell.RequestLeaveAsync();
        await command;

        Assert.False(left);
        Assert.False(host.IsOpen);
        Assert.Equal(0, shutdown.Calls);
    }
}
