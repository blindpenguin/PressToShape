using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Editor;
using Xunit;

namespace PressToShape.App.Tests;

// The flyout only exists in the view, so its bindings are checked on the real one.
[Collection(HeadlessUi.CollectionName)]
public class PropertiesViewPaletteMenuTests
{
    [Theory]
    [InlineData(false, 32)]
    [InlineData(true, 48)]
    public void PaletteButton_OpensImportAndExport(bool touch, double size) => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        TestSelection.AddAndSelect(shell.State);
        var view = new PropertiesView { DataContext = shell.Inspector.Properties };
        var host = new Border { Child = view };
        if (touch)
        {
            TouchSizes.ApplyTo(host);
        }

        var window = new Window { Width = 400, Height = 1400, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var button = view.GetVisualDescendants().OfType<Button>().First(control => control.Name == "PaletteMenuButton");
        var flyout = Assert.IsType<MenuFlyout>(button.Flyout);
        flyout.ShowAt(button);
        Dispatcher.UIThread.RunJobs();
        var items = flyout.Items.Cast<MenuItem>().ToList();

        var commands = shell.Inspector.Properties.Palette.Commands;
        Assert.Equal([commands.Import, commands.Export], items.Select(item => item.Command));
        Assert.Equal([true, false], items.Select(item => item.IsEffectivelyEnabled));
        Assert.True(button.Bounds.Width >= size && button.Bounds.Height >= size);

        flyout.Hide();
        window.Close();
    });
}
