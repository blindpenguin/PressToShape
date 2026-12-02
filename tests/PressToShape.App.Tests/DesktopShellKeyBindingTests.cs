using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

// The window-level shortcut of the desktop shell for Convert Object to Path. The menu item only shows the shortcut text.
[Collection(HeadlessUi.CollectionName)]
public class DesktopShellKeyBindingTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private static (DesktopShellViewModel Shell, DesktopShellView View, Window Window) Show()
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = 1280, Height = 800, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    [Fact]
    public void TheShell_HasAKeyBindingForCtrlShiftO_ThatIsTheConvertCommand() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();

        var binding = view.KeyBindings.Single(b => b.Gesture.Equals(KeyGesture.Parse("Ctrl+Shift+O")));

        Assert.Same(shell.ConvertShapesToPathsCommand, binding.Command);

        window.Close();
    });

    [Fact]
    public void CtrlShiftO_WithARectangleSelected_ConvertsItToAPathAsOneStep() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        var rectangle = new RectangleShape { Width = 100, Height = 50 };
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(shell.State.ActiveLayerId, rectangle));
        shell.State.SetSelection([rectangle.Id]);
        view.Focus();
        Dispatcher.UIThread.RunJobs();
        var steps = shell.State.History.Steps.Count;

        window.KeyPress(Key.O, RawInputModifiers.Control | RawInputModifiers.Shift, PhysicalKey.O, "O");
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<PathShape>(Assert.Single(shell.State.Document.Layers[0].Shapes));
        Assert.Equal(steps + 1, shell.State.History.Steps.Count);
        Assert.Equal(HistoryStepType.ConvertToPath, shell.State.History.Steps[^1]);

        window.Close();
    });

    private static RectangleShape AddSelectedRectangle(DesktopShellViewModel shell)
    {
        var rectangle = new RectangleShape { X = 10, Y = 10, Width = 100, Height = 50 };
        shell.State.Edit(HistoryStepType.DrawRectangle, d => d.AddShape(shell.State.ActiveLayerId, rectangle));
        shell.State.SetSelection([rectangle.Id]);
        return rectangle;
    }

    [Fact]
    public void CtrlCloseBracket_WithAShapeSelected_RotatesItClockwiseAsOneStep() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        var rectangle = AddSelectedRectangle(shell);
        view.Focus();
        Dispatcher.UIThread.RunJobs();
        var steps = shell.State.History.Steps.Count;

        window.KeyPress(Key.OemCloseBrackets, RawInputModifiers.Control, PhysicalKey.BracketRight, "]");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(90, shell.State.Document.FindShape(rectangle.Id)!.Shape.Rotation);
        Assert.Equal(steps + 1, shell.State.History.Steps.Count);
        Assert.Equal(HistoryStepType.RotateQuarter, shell.State.History.Steps[^1]);

        window.Close();
    });

    [Fact]
    public void CtrlOpenBracket_WithAShapeSelected_RotatesItCounterclockwise() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        var rectangle = AddSelectedRectangle(shell);
        view.Focus();
        Dispatcher.UIThread.RunJobs();

        window.KeyPress(Key.OemOpenBrackets, RawInputModifiers.Control, PhysicalKey.BracketLeft, "[");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(270, shell.State.Document.FindShape(rectangle.Id)!.Shape.Rotation);

        window.Close();
    });

    [Fact]
    public void CtrlShiftH_WithAShapeSelected_FlipsItAsOneStep() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        var rectangle = AddSelectedRectangle(shell);
        shell.State.Edit(HistoryStepType.ChangeRotation, d => d.UpdateShape(rectangle.Id, shape => shape with { Rotation = 20 }));
        view.Focus();
        Dispatcher.UIThread.RunJobs();
        var steps = shell.State.History.Steps.Count;

        window.KeyPress(Key.H, RawInputModifiers.Control | RawInputModifiers.Shift, PhysicalKey.H, "H");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(340, shell.State.Document.FindShape(rectangle.Id)!.Shape.Rotation);
        Assert.Equal(steps + 1, shell.State.History.Steps.Count);
        Assert.Equal(HistoryStepType.Flip, shell.State.History.Steps[^1]);

        window.Close();
    });

    [Fact]
    public void RotateShortcut_WithNothingSelected_DoesNothing() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        view.Focus();
        Dispatcher.UIThread.RunJobs();
        var steps = shell.State.History.Steps.Count;

        window.KeyPress(Key.OemCloseBrackets, RawInputModifiers.Control, PhysicalKey.BracketRight, "]");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(steps, shell.State.History.Steps.Count);

        window.Close();
    });

    [Fact]
    public void RotateShortcut_WhileATextBoxHasFocus_IsLeftToTheTextBox() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        var rectangle = AddSelectedRectangle(shell);
        Dispatcher.UIThread.RunJobs();
        var box = view.GetVisualDescendants().OfType<TextBox>().First(text => text.IsEffectivelyVisible && text.Focusable);
        box.Focus();
        Dispatcher.UIThread.RunJobs();
        Assert.Same(box, TopLevel.GetTopLevel(view)!.FocusManager!.GetFocusedElement());
        var steps = shell.State.History.Steps.Count;

        window.KeyPress(Key.OemCloseBrackets, RawInputModifiers.Control, PhysicalKey.BracketRight, "]");
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(steps, shell.State.History.Steps.Count);
        Assert.Equal(0, shell.State.Document.FindShape(rectangle.Id)!.Shape.Rotation);

        window.Close();
    });
}
