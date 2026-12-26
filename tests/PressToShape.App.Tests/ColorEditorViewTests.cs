using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views;
using PressToShape.App.Views.Editor;
using PressToShape.Core.Shapes;
using Xunit;
using AvaloniaColor = Avalonia.Media.Color;

namespace PressToShape.App.Tests;

// The swatch tab is part of the stock color view, so it is checked on the real one.
[Collection(HeadlessUi.CollectionName)]
public class ColorEditorViewTests
{
    [Theory]
    [InlineData("FillSquare")]
    [InlineData("FillSwatchButton")]
    public void SwatchTab_ShowsTheDrawingPaletteAndAppliesAClick(string opener) => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create(palettes: FakePaletteStore.WithEmptyDefault()));
        var palette = shell.Inspector.Properties.Palette;
        palette.AddSwatch(Color.FromRgb(1, 2, 3));
        palette.AddSwatch(Color.FromRgb(4, 5, 6));
        var window = new MainWindow { DataContext = shell, Width = 1440, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var button = window.GetVisualDescendants().OfType<Button>().First(control => control.Name == opener);
        button.Flyout!.ShowAt(button);
        Dispatcher.UIThread.RunJobs();
        var editor = ((ColorPickerView)((Flyout)button.Flyout).Content!).FindControl<ColorEditorView>("Editor")!;
        var view = editor.FindControl<ColorView>("Picker")!;
        view.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        var list = view.GetVisualDescendants().OfType<ListBox>().First(control => control.IsEffectivelyVisible && control.ItemCount == 2);
        Assert.False(editor.FindControl<TextBlock>("NoSwatches")!.IsVisible);
        list.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(AvaloniaColor.FromRgb(4, 5, 6), view.Color);
        Assert.Equal(Color.FromRgb(4, 5, 6), shell.Inspector.Properties.Fill.Color);
        button.Flyout.Hide();
        window.Close();
    });

    [Fact]
    public void SwatchTab_EmptyPalette_SaysSo() => HeadlessUi.Run(() =>
    {
        var editor = new ColorEditorView { Swatches = [] };
        var window = new Window { Width = 400, Height = 700, Content = editor };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var view = editor.FindControl<ColorView>("Picker")!;
        Assert.False(editor.FindControl<TextBlock>("NoSwatches")!.IsVisible);

        view.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        Assert.True(editor.FindControl<TextBlock>("NoSwatches")!.IsVisible);
        Assert.Empty(view.PaletteColors!);
        window.Close();
    });

    [Fact]
    public void Swatches_None_HidesTheTab() => HeadlessUi.Run(() =>
    {
        var editor = new ColorEditorView();
        var window = new Window { Width = 400, Height = 700, Content = editor };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.False(editor.FindControl<ColorView>("Picker")!.IsColorPaletteVisible);
        window.Close();
    });
}
