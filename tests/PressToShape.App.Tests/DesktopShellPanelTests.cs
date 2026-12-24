using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class DesktopShellPanelTests
{
    private sealed class NoShutdown : IAppShutdown
    {
        public void Shutdown()
        {
        }
    }

    private static (DesktopShellViewModel Shell, DesktopShellView View, Window Window) Show(double width = 1440)
    {
        var shell = new DesktopShellViewModel(new NoShutdown(), FakeLocalizer.Create(), TestFileServices.Create());
        var view = new DesktopShellView { DataContext = shell };
        var window = new Window { Width = width, Height = 800, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    private static T Find<T>(Control view, string name)
        where T : Control => view.FindControl<T>(name)!;

    private static double Left(Control control, Control view) => control.TranslatePoint(default, view)!.Value.X;

    private static double PanelWidth(DesktopShellView view) => Find<Border>(view, "PropertiesPanel").Bounds.Width;

    private static double CanvasWidth(DesktopShellView view) => view.GetVisualDescendants().OfType<CanvasAreaView>().Single().Bounds.Width;

    private static void Press(Window window, Key key, PhysicalKey physical)
    {
        window.KeyPress(key, RawInputModifiers.None, physical, null);
        window.KeyRelease(key, RawInputModifiers.None, physical, null);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Panels_DefaultWindow_PropertiesLeftOfTheCanvasAndInspectorRight() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show();
        var properties = view.GetVisualDescendants().OfType<PropertiesView>().Single();
        var canvas = view.GetVisualDescendants().OfType<CanvasAreaView>().Single();
        var inspector = view.GetVisualDescendants().OfType<InspectorView>().Single();

        Assert.True(Left(Find<Control>(view, "Toolbox"), view) < Left(properties, view));
        Assert.True(Left(properties, view) < Left(canvas, view));
        Assert.True(Left(canvas, view) < Left(inspector, view));
        Assert.Equal(330, PanelWidth(view));
        Assert.Equal(330, inspector.Bounds.Width);

        window.Close();
    });

    [Fact]
    public void Shortcuts_RightAfterTheWindowOpens_WorkWithoutAClick() => HeadlessUi.Run(() =>
    {
        var (shell, _, window) = Show();

        Press(window, Key.F4, PhysicalKey.F4);
        window.KeyPress(Key.M, RawInputModifiers.None, PhysicalKey.M, "m");
        Dispatcher.UIThread.RunJobs();

        Assert.False(shell.Panels.ShowProperties);
        Assert.Equal(Tool.Rectangle, shell.State.ActiveTool);

        window.Close();
    });

    [Fact]
    public void F4_TogglesThePanelAndTheCanvasTakesItsSpace() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        view.Focus();
        var before = CanvasWidth(view);

        Press(window, Key.F4, PhysicalKey.F4);

        Assert.False(shell.Panels.ShowProperties);
        Assert.False(Find<Border>(view, "PropertiesPanel").IsVisible);
        Assert.False(Find<GridSplitter>(view, "PropertiesSplitter").IsVisible);
        Assert.Equal(before + 330 + 6, CanvasWidth(view));

        Press(window, Key.F4, PhysicalKey.F4);

        Assert.Equal(330, PanelWidth(view));
        Assert.Equal(before, CanvasWidth(view));

        window.Close();
    });

    [Fact]
    public void NarrowWindow_ShrinksThePanelsButKeepsTheWantedWidth() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        shell.Panels.PropertiesWidth = 400;

        window.Width = 900;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(280, PanelWidth(view));
        Assert.True(CanvasWidth(view) >= 270, $"canvas {CanvasWidth(view)}");
        Assert.Equal(400, shell.Panels.PropertiesWidth);

        window.Width = 1440;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(400, PanelWidth(view));

        window.Close();
    });

    [Fact]
    public void SplitterKeys_SaveTheNewWidth() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show();
        Find<GridSplitter>(view, "PropertiesSplitter").Focus();

        Press(window, Key.Right, PhysicalKey.ArrowRight);

        Assert.True(shell.Panels.PropertiesWidth > 330);
        Assert.Equal(shell.Panels.PropertiesWidth, PanelWidth(view));

        window.Close();
    });

    [Fact]
    public void SplitterDrag_SavesTheWidthAndStopsBeforeTheCanvasGetsTooNarrow() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Show(1100);
        var splitter = Find<GridSplitter>(view, "PropertiesSplitter");
        var start = splitter.TranslatePoint(new Point(2, 200), window)!.Value;

        window.MouseDown(start, MouseButton.Left);
        window.MouseMove(start + new Point(600, 0));
        window.MouseUp(start + new Point(600, 0), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(CanvasWidth(view) >= 299, $"canvas {CanvasWidth(view)}");
        Assert.Equal(shell.Panels.PropertiesWidth, PanelWidth(view), 0.5);
        Assert.True(shell.Panels.PropertiesWidth > 330);

        window.Close();
    });
}
