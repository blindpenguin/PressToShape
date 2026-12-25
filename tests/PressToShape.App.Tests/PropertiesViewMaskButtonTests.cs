using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Editor;
using Xunit;

namespace PressToShape.App.Tests;

// The flyout only exists in the view, so its bindings are checked on the real one.
[Collection(HeadlessUi.CollectionName)]
public class PropertiesViewMaskButtonTests
{
    [Fact]
    public void MaskButton_OpensTheMaskCommandsOfTheShell() => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        TestSelection.AddAndSelect(shell.State);
        TestSelection.AddAndSelect(shell.State);
        shell.State.SetSelection(shell.State.Document.Layers[0].Shapes.Select(shape => shape.Id));
        // The desktop layout hides the quick actions; the tablet layout shows them.
        shell.Inspector.Properties.ShowCommandSections = true;
        var view = new PropertiesView { DataContext = shell.Inspector.Properties };
        var window = new Window { Width = 400, Height = 1400, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var button = view.GetVisualDescendants().OfType<Button>().First(control => control.Name == "MaskButton");
        var flyout = Assert.IsType<MenuFlyout>(button.Flyout);
        flyout.ShowAt(button);
        Dispatcher.UIThread.RunJobs();
        var items = flyout.Items.Cast<MenuItem>().ToList();

        var commands = shell.MaskCommands;
        Assert.Equal([commands.MakeClipping, commands.MakeOpacity, commands.MakeClipGroup, commands.Release], items.Select(item => item.Command));
        Assert.Equal([true, true, true, false], items.Select(item => item.IsEffectivelyEnabled));

        flyout.Hide();
        window.Close();
    });
}
