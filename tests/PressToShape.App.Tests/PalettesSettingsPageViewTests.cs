using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.Core.Shapes;
using Xunit;
using AvaloniaColor = Avalonia.Media.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class PalettesSettingsPageViewTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Page_AddsAndChangesColorsThroughTheSharedEditor(bool touch) => HeadlessUi.Run(() =>
    {
        var store = new FakePaletteStore { Data = new PaletteData([new StoredPalette("Mine", [Color.FromRgb(255, 0, 0)])]) };
        var page = new PalettesSettingsPageViewModel(
            new PaletteSettingsServices(store, new FakeFileStore(), new FakeFileDialogs(), new FakeMessageDialogs()), FakeLocalizer.Create());
        var view = new PalettesSettingsPageView { DataContext = page };
        var host = new Border { Child = view };
        if (touch)
        {
            TouchSizes.ApplyTo(host);
        }

        var window = new Window { Width = 420, Height = 1200, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        view.FindControl<ListBox>("PaletteList")!.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Mine", page.Selected!.Name);

        Choose(view, "AddColorButton", "AddEditor", "AddOkButton", AvaloniaColor.FromRgb(0, 0, 255));
        Assert.Equal([Color.FromRgb(255, 0, 0), Color.FromRgb(0, 0, 255)], page.Selected.Colors);
        Assert.Equal(1, view.FindControl<ListBox>("ColorList")!.SelectedIndex);

        Choose(view, "ChangeColorButton", "ChangeEditor", "ChangeOkButton", AvaloniaColor.FromRgb(0, 255, 0));
        Assert.Equal([Color.FromRgb(255, 0, 0), Color.FromRgb(0, 255, 0)], page.Selected.Colors);
        window.Close();
    });

    private static void Choose(PalettesSettingsPageView view, string opener, string editorName, string okName, AvaloniaColor color)
    {
        var button = view.FindControl<Button>(opener)!;
        Assert.True(button.IsEffectivelyEnabled);
        var flyout = (Flyout)button.Flyout!;
        flyout.ShowAt(button);
        Dispatcher.UIThread.RunJobs();
        var content = (StackPanel)flyout.Content!;
        var editor = content.Children.OfType<ColorEditorView>().Single();
        Assert.Equal(editorName, editor.Name);
        Assert.False(editor.FindControl<ColorView>("Picker")!.IsColorPaletteVisible);
        editor.Color = color;
        content.Children.OfType<Button>().Single(control => control.Name == okName).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        Assert.False(flyout.IsOpen);
    }
}
