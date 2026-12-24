using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class ToolbarViewTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    [Fact]
    public void Toolbar_MinimumWindowWidth_ReachesEveryControlThroughTheFlyout() => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new ToolbarView { DataContext = shell.Toolbar };
        var window = new Window { Width = 900, Height = 200, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var toolbar = view.GetVisualDescendants().OfType<OverflowToolbar>().Single();

        Assert.True(toolbar.OverflowButton.IsVisible);
        toolbar.OverflowButton.Flyout!.ShowAt(toolbar.OverflowButton);
        Dispatcher.UIThread.RunJobs();

        var moved = toolbar.Groups.Where(g => g.Classes.Contains(OverflowToolbar.OverflowedClass)).ToList();
        var buttons = moved.SelectMany(g => g.GetLogicalDescendants().Concat(g.GetVisualDescendants().OfType<ILogical>())).OfType<Button>().Distinct().ToList();
        var ungroup = buttons.Single(b => AutomationProperties.GetName(b) == "Ungroup");
        Assert.Same(shell.Toolbar.GroupActions[1].Command, ungroup.Command);
        Assert.True(ungroup.Bounds.Width > 0);

        window.Width = 1600;
        Dispatcher.UIThread.RunJobs();

        Assert.False(toolbar.OverflowButton.IsVisible);
        var box = view.GetVisualDescendants().OfType<ComboBox>().Single();
        Assert.Equal(shell.Toolbar.AlignTo.Choice, box.SelectedItem);

        window.Close();
    });
}
