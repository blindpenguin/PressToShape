using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class ModifierButtonsViewsTests
{
    private static (TabletShellViewModel Shell, TabletShellView View, Window Window) Open()
    {
        var localizer = FakeLocalizer.Create();
        var host = new MessageDialogHost();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new OverlayMessageDialogs(host, localizer));
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, host, new FakeDrawingLibrary());
        _ = shell.TryStartAsync();
        shell.StartNewDrawing(null);
        var view = new TabletShellView { DataContext = shell };
        var window = new Window { Width = 1280, Height = 720, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (shell, view, window);
    }

    private static Rect Area(Visual control, Window window) => new(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);

    private static Border Key(Visual view, string name) =>
        view.GetVisualDescendants().OfType<ModifierButtonsView>().Single().GetVisualDescendants().OfType<Border>().Single(border => border.Name == name);

    [Fact]
    public void Buttons_WithoutPenOnly_AreHidden() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Open();

        Assert.False(view.GetVisualDescendants().OfType<ModifierButtonsView>().Single().IsVisible);
        window.Close();
    });

    [Fact]
    public void ShiftButton_PressedAndReleased_HoldsThenLocks() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.Pen.PenOnly = true;
        Dispatcher.UIThread.RunJobs();
        var button = Key(view, "ShiftButton");
        var center = Area(button, window).Center;

        window.MouseDown(center, MouseButton.Left);
        Assert.True(shell.State.Modifiers.IsShift);
        Assert.Contains("on", button.Classes);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(shell.State.Modifiers.IsShift);
        Assert.False(shell.State.Modifiers.IsAlt);
        window.Close();
    });

    [Fact]
    public void Buttons_AtTheBottomLeft_CoverNoOtherControl() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.Pen.PenOnly = true;
        Dispatcher.UIThread.RunJobs();
        var buttons = Area(view.GetVisualDescendants().OfType<ModifierButtonsView>().Single(), window);

        Assert.True(buttons.X < 40);
        Assert.False(buttons.Intersects(Area(view.GetVisualDescendants().OfType<FavoriteToolsView>().Single(), window)));
        Assert.False(buttons.Intersects(Area(view.GetVisualDescendants().OfType<ToolLauncherView>().Single(), window)));
        Assert.False(buttons.Intersects(Area(view.GetVisualDescendants().OfType<TabletStatusBarView>().Single(), window)));
        window.Close();
    });
}
