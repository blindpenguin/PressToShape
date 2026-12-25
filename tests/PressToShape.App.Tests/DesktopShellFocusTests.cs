using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// Keys that must keep working after the focus went into a panel.
[Collection(HeadlessUi.CollectionName)]
public class DesktopShellFocusTests
{
    private static (DesktopShellViewModel Shell, DesktopShellView View, Window Window) Show()
    {
        var shell = new DesktopShellViewModel(new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = 1440, Height = 900, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    private static void AddSelectedRectangle(DesktopShellViewModel shell)
    {
        var rectangle = new RectangleShape { X = 10, Y = 10, Width = 100, Height = 50 };
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(shell.State.ActiveLayerId, rectangle));
        shell.State.SetSelection([rectangle.Id]);
        Dispatcher.UIThread.RunJobs();
    }

    private static T Named<T>(Control root, string name) where T : Control =>
        root.GetVisualDescendants().OfType<T>().First(control => AutomationProperties.GetName(control) == name);

    private static void Press(Window window, Key key, string? symbol = null)
    {
        window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, symbol);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Delete_AfterTheFocusLeftTheCanvas_DeletesTheSelection() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        AddSelectedRectangle(shell);
        Named<Button>(view, "Add layer").Focus();

        Press(window, Key.Delete);

        Assert.Empty(shell.State.Document.Layers[0].Shapes);
        window.Close();
    });

    [Fact]
    public void Escape_AfterTheFocusLeftTheCanvas_Deselects() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        AddSelectedRectangle(shell);
        Named<Button>(view, "Fill color").Focus();

        Press(window, Key.Escape);

        Assert.Empty(shell.State.SelectedShapeIds);
        window.Close();
    });

    [Fact]
    public void Enter_InANumberField_GivesTheKeysBackToTheCanvas() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        AddSelectedRectangle(shell);
        var field = Named<TextBox>(view, "X position");
        field.Focus();
        Dispatcher.UIThread.RunJobs();
        field.Text = "40";

        Press(window, Key.Enter);
        Press(window, Key.M, "m");

        Assert.Equal(40, shell.State.Document.Layers[0].Shapes[0].X);
        Assert.Equal(Tool.Rectangle, shell.State.ActiveTool);
        window.Close();
    });

    [Fact]
    public void ClosingAColorPicker_GivesTheFocusBackToTheCanvas() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        AddSelectedRectangle(shell);
        var swatch = Named<Button>(view, "Fill color");
        swatch.Focus();
        swatch.Flyout!.ShowAt(swatch);
        Dispatcher.UIThread.RunJobs();

        swatch.Flyout.Hide();
        Dispatcher.UIThread.RunJobs();

        Assert.Same(view.GetVisualDescendants().OfType<CanvasAreaView>().Single().FindControl<Control>("Viewport"), window.FocusManager!.GetFocusedElement());
        window.Close();
    });
}
