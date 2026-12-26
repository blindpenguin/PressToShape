using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class FloatingBarViewTests
{
    private static (TabletShellViewModel Shell, TabletShellView View, Window Window) Open()
    {
        var host = new MessageDialogHost();
        var localizer = FakeLocalizer.Create();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new OverlayMessageDialogs(host, localizer));
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, host, new FakeDrawingLibrary());
        var view = new TabletShellView { DataContext = shell };
        var window = new Window { Width = 1280, Height = 800, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // The gallery covers the editor at the start, and a press would land on it.
        shell.Gallery.IsOpen = false;
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    private static FloatingBarView Bar(TabletShellView view) => view.GetVisualDescendants().OfType<FloatingBarView>().Single();

    [Fact]
    public void Bar_WithTheBrush_IsShown() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var withSelect = Bar(view).IsEffectivelyVisible;

        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();

        Assert.False(withSelect);
        Assert.True(Bar(view).IsEffectivelyVisible);
        window.Close();
    });

    [Fact]
    public void Focus_InTheBar_KeepsTheTextEditing() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Text;
        Dispatcher.UIThread.RunJobs();
        shell.Canvas.PointerPressed(300, 300);
        shell.Canvas.PointerReleased(300, 300);
        Dispatcher.UIThread.RunJobs();
        Assert.NotNull(shell.State.TextEdit);
        var inBar = new Button();
        ((StackPanel)((Border)Bar(view).Content!).Child!).Children.Add(inBar);
        Dispatcher.UIThread.RunJobs();

        inBar.Focus();
        Dispatcher.UIThread.RunJobs();
        var afterBar = shell.State.TextEdit;
        var elsewhere = view.GetVisualDescendants().OfType<Button>().First(button => button.Focusable && button.IsEffectivelyVisible && button.IsEffectivelyEnabled && button != inBar);
        elsewhere.Focus();
        Dispatcher.UIThread.RunJobs();

        Assert.NotNull(afterBar);
        Assert.Null(shell.State.TextEdit);
        window.Close();
    });

    [Fact]
    public void More_OpensThePanelAndUsesUpTheSection() => HeadlessUi.Run(() =>
    {
        var (shell, _, window) = Open();
        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();

        shell.FloatingBar.MoreCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Assert.True(shell.Panel.IsOpen);
        Assert.Null(shell.Inspector.Properties.SectionToReveal);
        window.Close();
    });

    [Fact]
    public void Press_OnABarButton_KeepsTheTextEditingAndFormatsTheText() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Text;
        Dispatcher.UIThread.RunJobs();
        shell.Canvas.PointerPressed(300, 300);
        shell.Canvas.PointerReleased(300, 300);
        Dispatcher.UIThread.RunJobs();
        var focused = window.FocusManager!.GetFocusedElement();
        var bold = Bar(view).GetVisualDescendants().OfType<ToggleButton>().First(button => button.IsEffectivelyVisible);
        var center = bold.TranslatePoint(new Point(bold.Bounds.Width / 2, bold.Bounds.Height / 2), window)!.Value;

        // Hit testing needs a rendered frame.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.NotNull(shell.State.TextEdit);
        Assert.Same(focused, window.FocusManager!.GetFocusedElement());
        Assert.True(shell.Inspector.Properties.IsBold);
        window.Close();
    });

    [Fact]
    public void Press_OutsideAnOpenBarPopup_KeepsTheTextEditing() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Text;
        Dispatcher.UIThread.RunJobs();
        shell.Canvas.PointerPressed(300, 300);
        shell.Canvas.PointerReleased(300, 300);
        Dispatcher.UIThread.RunJobs();
        var focused = window.FocusManager!.GetFocusedElement();
        var size = Bar(view).GetVisualDescendants().OfType<BarNumberView>().First(number => number.IsEffectivelyVisible);
        Press(window, size.TranslatePoint(new Point(size.Bounds.Width / 2, size.Bounds.Height / 2), window)!.Value);
        var withPopup = shell.State.TextEdit;
        var slider = size.FindControl<Slider>("ValueSlider")!;
        Press(window, slider.TranslatePoint(new Point(slider.Bounds.Width / 2, slider.Bounds.Height / 2), window)!.Value);

        // As on the tablet: the slider has the focus, and closing the popup leaves it to the view behind the editor.
        slider.Focus();
        Dispatcher.UIThread.RunJobs();
        view.Focus();
        Dispatcher.UIThread.RunJobs();

        Assert.NotNull(withPopup);
        Assert.NotNull(shell.State.TextEdit);
        Assert.Same(focused, window.FocusManager!.GetFocusedElement());
        window.Close();
    });

    private static void Press(Window window, Point point)
    {
        // Hit testing needs a rendered frame.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }
}
