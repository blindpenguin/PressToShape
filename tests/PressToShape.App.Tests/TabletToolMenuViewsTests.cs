using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class TabletToolMenuViewsTests
{
    private static (TabletShellViewModel Shell, TabletShellView View, Window Window) Open(double width = 1280, double height = 720)
    {
        var localizer = FakeLocalizer.Create();
        var host = new MessageDialogHost();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new OverlayMessageDialogs(host, localizer));
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, host, new FakeDrawingLibrary());
        _ = shell.TryStartAsync();
        shell.StartNewDrawing(null);
        var view = new TabletShellView { DataContext = shell };
        var window = new Window { Width = width, Height = height, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    private static T Only<T>(Visual root) where T : Control => root.GetVisualDescendants().OfType<T>().Single();

    private static ToolToggleButton[] Favorites(Visual view) => Only<FavoriteToolsView>(view).GetVisualDescendants().OfType<ToolToggleButton>().ToArray();

    private static Point Center(Visual control, Window window) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    private static void Click(Window window, Point point)
    {
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void ToolsButton_OpensTheMenuAboveTheStatusBar_AndASecondTapClosesIt() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var button = Only<ToolLauncherView>(view).GetVisualDescendants().OfType<ToolToggleButton>().Single(b => AutomationProperties.GetName(b) == "Tools");

        Click(window, Center(button, window));
        var menu = Only<ToolMenuView>(view);
        var bar = Only<TabletStatusBarView>(view);

        Assert.True(menu.IsVisible);
        Assert.True(menu.TranslatePoint(new Point(0, menu.Bounds.Height), window)!.Value.Y <= bar.TranslatePoint(default, window)!.Value.Y);
        Assert.False(menu.GetVisualDescendants().OfType<TextBox>().Single().IsFocused);
        var entries = menu.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("menuTool")).ToList();
        Assert.Equal(16, entries.Count);
        Assert.All(entries, entry => Assert.True(entry.Bounds.Width >= 48 && entry.Bounds.Height >= 48));

        Click(window, Center(button, window));

        Assert.False(shell.ToolMenu.IsOpen);
        window.Close();
    });

    [Fact]
    public void Menu_APressOnTheCanvas_OnlyClosesIt() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Rectangle;
        shell.ToolMenu.ToggleOpenCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        var layers = shell.State.Document.Layers[0].Shapes.Length;

        window.MouseDown(new Point(900, 300), MouseButton.Left);
        window.MouseMove(new Point(1000, 400), RawInputModifiers.LeftMouseButton);
        window.MouseUp(new Point(1000, 400), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.False(shell.ToolMenu.IsOpen);
        Assert.Equal(layers, shell.State.Document.Layers[0].Shapes.Length);
        window.Close();
    });

    [Fact]
    public void Menu_Escape_ClosesIt() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        view.Focus();
        shell.ToolMenu.ToggleOpenCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();

        Assert.False(shell.ToolMenu.IsOpen);
        window.Close();
    });

    [Fact]
    public void Favorites_ATapSelectsTheTool() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();

        Click(window, Center(Favorites(view)[2], window));

        Assert.Equal(Tool.Brush, shell.State.ActiveTool);
        Assert.True(Favorites(view)[2].IsChecked);
        window.Close();
    });

    [Fact]
    public void Favorites_StandInTheMiddleBetweenTheTopAndTheStatusBar() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Open();
        var buttons = Favorites(view);
        var toolbar = Only<TabletToolbarView>(view);
        var status = Only<TabletStatusBarView>(view);

        var middle = (Center(buttons[0], window).Y + Center(buttons[^1], window).Y) / 2;

        var top = toolbar.TranslatePoint(new Point(0, toolbar.Bounds.Height), window)!.Value.Y;
        var bottom = status.TranslatePoint(default, window)!.Value.Y;
        Assert.Equal((top + bottom) / 2, middle, 1.0);
        window.Close();
    });

    [Fact]
    public void Favorites_StayPut_WhileTheSettingsBarComesAndGoes() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var bar = Only<SettingsBarView>(view);
        var without = Favorites(view)[0].TranslatePoint(default, window)!.Value;
        Assert.False(bar.IsEffectivelyVisible);

        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();

        Assert.True(bar.IsEffectivelyVisible);
        var with = Favorites(view)[0].TranslatePoint(default, window)!.Value;
        Assert.Equal(without.Y, with.Y, 0.5);
        Assert.True(with.Y >= bar.TranslatePoint(new Point(0, bar.Bounds.Height), window)!.Value.Y);
        window.Close();
    });

    [Fact]
    public void Favorites_FadeNearAStroke_AndReturnAfterIt() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Rectangle;
        Dispatcher.UIThread.RunJobs();
        var first = Favorites(view)[0];
        var beside = Center(first, window) + new Vector(60, 0);

        window.MouseDown(new Point(700, 400), MouseButton.Left);
        window.MouseMove(beside, RawInputModifiers.LeftMouseButton);
        Dispatcher.UIThread.RunJobs();

        Assert.Contains("faded", first.Classes);
        Assert.DoesNotContain("faded", Favorites(view)[3].Classes);

        window.MouseUp(beside, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.DoesNotContain("faded", first.Classes);
        window.Close();
    });

    [Fact]
    public void Portrait_CoversEverything_AndLandscapeBringsItBack() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Brush;
        var layer = view.FindControl<Border>("PortraitLayer")!;
        Assert.False(layer.IsVisible);

        window.Width = 600;
        window.Height = 960;
        Dispatcher.UIThread.RunJobs();

        Assert.True(layer.IsVisible);
        Assert.Equal("Turn your tablet", Assert.IsType<TextBlock>(layer.Child).Text);
        Assert.Equal(view.Bounds.Size, layer.Bounds.Size);
        Click(window, new Point(30, 930));
        Assert.False(shell.ToolMenu.IsOpen);

        window.Width = 1280;
        window.Height = 720;
        Dispatcher.UIThread.RunJobs();

        Assert.False(layer.IsVisible);
        Assert.Equal(Tool.Brush, shell.State.ActiveTool);
        window.Close();
    });
}
