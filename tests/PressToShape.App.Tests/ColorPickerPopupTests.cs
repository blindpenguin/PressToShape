using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views;
using PressToShape.App.Views.Editor;
using Xunit;

namespace PressToShape.App.Tests;

// The squares of the tool column and the Fill and Stroke rows of the Properties panel open a color picker. Styles of the view that opens a
// popup reach into it, so the two are compared as they are really shown.
[Collection(HeadlessUi.CollectionName)]
public class ColorPickerPopupTests
{
    [Theory]
    [InlineData("FillSquare", "FillSwatchButton")]
    [InlineData("StrokeSquare", "StrokeSwatchButton")]
    public void Popup_FromTheToolColumnAndFromProperties_IsTheSame(string square, string row) => HeadlessUi.Run(() =>
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var window = new MainWindow { DataContext = shell, Width = 1440, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var fromSquare = Describe(window, square);
        var fromRow = Describe(window, row);

        Assert.Equal(fromRow, fromSquare);
        window.Close();
    });

    // Every control of the popup with its size, its visibility and, for a border, its corners. The marker of the color area is left out: it
    // appears when the area's bitmap, which is made in the background, is ready.
    private static string[] Describe(Window window, string buttonName)
    {
        var button = window.GetVisualDescendants().OfType<Button>().First(control => control.Name == buttonName);
        button.Flyout!.ShowAt(button);
        Dispatcher.UIThread.RunJobs();

        var picker = (ColorPickerView)((Flyout)button.Flyout).Content!;
        var description = picker.GetVisualDescendants().OfType<Control>()
            .Where(control => control.Name is not ("PART_SelectionEllipsePanel" or "SelectionEllipse"))
            .Select(control => $"{control.GetType().Name} {control.Name} {control.Bounds.Size} {control.IsVisible} {(control as Border)?.CornerRadius}")
            .ToArray();

        button.Flyout.Hide();
        Dispatcher.UIThread.RunJobs();
        return description;
    }
}
