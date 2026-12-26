using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class CrashReportViewTests
{
    private static CrashReportViewModel Create() => new(FakeLocalizer.Create(), "report", Path.GetTempPath(), null, null, null);

    [Fact]
    public void Window_Close_ClosesTheWindow() => HeadlessUi.Run(() =>
    {
        var viewModel = Create();
        var window = new CrashReportWindow { DataContext = viewModel };
        window.Show();
        var closed = 0;
        window.Closed += (_, _) => closed++;

        viewModel.CloseCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, closed);
    });

    [Fact]
    public async Task Overlay_IsOpenUntilTheMessageAsksToClose()
    {
        var host = new CrashReportDialogHost();
        var viewModel = Create();

        var shown = new OverlayCrashDialogs(host).ShowAsync(viewModel);
        Assert.Same(viewModel, host.Current);
        viewModel.CloseCommand.Execute(null);

        await shown;
        Assert.False(host.IsOpen);
    }
}
