using Avalonia.Threading;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class RecoveryWindowTests
{
    [Fact]
    public void Window_ClosedWithoutAChoice_StaysOpenUntilRestored() => HeadlessUi.Run(() =>
    {
        var viewModel = new RecoveryViewModel(
            FakeLocalizer.Create(),
            [new RecoveryCandidate(new FakeOrphan([]), new RecoveryContent(null, Document.Create("Layer")))]);
        var window = new RecoveryWindow { DataContext = viewModel };
        window.Show();
        var closed = 0;
        window.Closed += (_, _) => closed++;

        window.Close();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, closed);
        viewModel.Entries[0].RestoreCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, closed);
    });
}
