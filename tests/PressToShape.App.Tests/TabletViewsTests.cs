using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

// What bindings and view models cannot show about the tablet layout: that its views build with their view models and that their controls have touch sizes.
[Collection(HeadlessUi.CollectionName)]
public class TabletViewsTests
{
    private static readonly string[] UndoRedoDuplicateDeleteItems = ["Undo", "Redo", "Duplicate", "Delete", "More options"];
    private static readonly string[] PropertiesLayersHistoryItems = ["Properties", "Layers", "History"];

    private const double MinimumTouchTarget = 48;

    private static TabletShellViewModel CreateShell(PressToShape.App.Localization.ILocalizer? localizer = null)
    {
        localizer ??= FakeLocalizer.Create();
        var host = new MessageDialogHost();
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new OverlayMessageDialogs(host, localizer));
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, host, new FakeDrawingLibrary());

        // Started, with a drawing open, so the editor is what is shown.
        _ = shell.TryStartAsync();
        shell.StartNewDrawing(null);
        return shell;
    }

    private static (T View, Window Window) Show<T>(T view, bool touch, double width = 1280, double height = 400) where T : Control
    {
        var host = new Border { Child = view };
        if (touch)
        {
            host.Classes.Add("touch");
            TouchSizes.ApplyTo(host);
        }

        var window = new Window { Width = width, Height = height, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static T Named<T>(Visual root, string automationName) where T : Control =>
        root.GetVisualDescendants().OfType<T>().First(c => AutomationProperties.GetName(c) == automationName);

    // The controls of the view itself. Parts inside the template of another control are not counted.
    private static List<Control> InteractiveControls(Visual view) => view.GetVisualDescendants()
        .OfType<Control>()
        .Where(c => c is Button or TextBox or CheckBox or Slider && c.TemplatedParent is null && c.IsEffectivelyVisible)
        .ToList();

    private static string Describe(Control c) => $"{c.GetType().Name} '{AutomationProperties.GetName(c)}' {c.Bounds.Width:0}x{c.Bounds.Height:0}";

    // ---- toolbar ----

    [Fact]
    public void Toolbar_BuildsAndShowsTheTitle_AndHasNoZoom() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: false);

        var texts = view.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
        Assert.Contains("Untitled", texts);
        Assert.Empty(view.GetVisualDescendants().OfType<DropDownButton>());

        window.Close();
    });

    [Fact]
    public void Toolbar_FollowsTheDocument_NameAndUndo() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: false);
        var undo = Named<Button>(view, "Undo");
        Assert.False(undo.IsEnabled);

        shell.State.Edit(
            PressToShape.Core.History.HistoryStepType.DrawRectangle,
            d => d.AddShape(shell.State.ActiveLayerId, new PressToShape.Core.Shapes.RectangleShape { Width = 5, Height = 5 }));
        Dispatcher.UIThread.RunJobs();

        Assert.True(undo.IsEnabled);
        Assert.Contains("Untitled", view.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text));

        window.Close();
    });

    [Fact]
    public void Toolbar_TheButtonsHaveAccessibleNames() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: false);

        foreach (var name in UndoRedoDuplicateDeleteItems)
        {
            Assert.NotNull(Named<Button>(view, name));
        }

        Assert.DoesNotContain(view.GetVisualDescendants().OfType<Button>(), b => AutomationProperties.GetName(b) is "Zoom in" or "Zoom out" or "Fit artboard in window");

        window.Close();
    });

    [Fact]
    public void Toolbar_WithTheTouchSizes_EveryControlIsAtLeast48() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true);

        var controls = InteractiveControls(view);
        Assert.Equal(9, controls.Count); // gallery, undo, redo, duplicate, delete, three panel icons, overflow
        var tooSmall = controls.Where(c => c.Bounds.Width < MinimumTouchTarget || c.Bounds.Height < MinimumTouchTarget).Select(Describe).ToList();
        Assert.True(tooSmall.Count == 0, "Controls under 48 dp: " + string.Join(", ", tooSmall));

        window.Close();
    });

    [Fact]
    public void Toolbar_TheMoreButton_OpensAndClosesThePanel_AndShowsThatItIsOpen() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true);
        var button = Named<ToggleButton>(view, "More options");

        button.Command!.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.True(shell.Actions.IsOpen);
        Assert.True(button.IsChecked);

        button.Command!.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.False(shell.Actions.IsOpen);
        Assert.False(button.IsChecked);

        window.Close();
    });

    // ---- actions panel in the layout ----

    private static Point CenterOf(Visual control, Window window) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    private static void Click(Window window, Point point)
    {
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Shell_APressOutsideTheActionsPanel_ClosesIt_AndDoesNotReachWhatIsBelow() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletShellView { DataContext = shell }, touch: false, height: 800);
        shell.Actions.ToggleCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();

        Click(window, CenterOf(Named<ToggleButton>(view, "Layers"), window));

        Assert.False(shell.Actions.IsOpen);
        Assert.False(shell.Panel.IsOpen);

        window.Close();
    });

    [Fact]
    public void Shell_APressOnAnUnavailableAction_KeepsThePanelOpen() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletShellView { DataContext = shell }, touch: false, height: 800);
        shell.Actions.ToggleCommand.Execute(null);
        shell.Actions.SelectTabCommand.Execute(shell.Actions.Tabs[1]);
        Dispatcher.UIThread.RunJobs();
        var cut = view.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Cut" && b.IsEffectivelyVisible);
        Assert.False(cut.IsEffectivelyEnabled);

        Click(window, CenterOf(cut, window));

        Assert.True(shell.Actions.IsOpen);

        window.Close();
    });

    [Fact]
    public void Shell_Escape_ClosesTheActionsPanel() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletShellView { DataContext = shell }, touch: false, height: 800);
        var button = Named<ToggleButton>(view, "More options");
        Click(window, CenterOf(button, window));
        Assert.True(shell.Actions.IsOpen);

        window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        Dispatcher.UIThread.RunJobs();

        Assert.False(shell.Actions.IsOpen);

        window.Close();
    });

    [Fact]
    public void Toolbar_HasThePanelIconsInOrder_AndTheOpenOneIsChecked() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true);
        var icons = PropertiesLayersHistoryItems.Select(n => Named<ToggleButton>(view, n)).ToList();
        var lefts = icons.Select(i => i.TranslatePoint(new Point(0, 0), window)!.Value.X).ToList();
        Assert.Equal(lefts.OrderBy(x => x), lefts);
        Assert.All(icons, i => Assert.NotEqual(true, i.IsChecked));

        icons[1].Command!.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal([false, true, false], icons.Select(i => i.IsChecked == true));

        icons[2].Command!.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal([false, false, true], icons.Select(i => i.IsChecked == true));

        window.Close();
    });

    [Fact]
    public void Toolbar_DuplicateAndDelete_AreDisabledWithoutASelection_AndActOnIt() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true);
        Assert.False(Named<Button>(view, "Duplicate").IsEffectivelyEnabled);
        Assert.False(Named<Button>(view, "Delete").IsEffectivelyEnabled);

        var shape = new PressToShape.Core.Shapes.RectangleShape { Width = 20, Height = 20 };
        shell.State.Edit(PressToShape.Core.History.HistoryStepType.DrawRectangle, d => d.AddShape(shell.State.ActiveLayerId, shape));
        shell.State.SelectOnly(shape.Id);
        Dispatcher.UIThread.RunJobs();
        Assert.True(Named<Button>(view, "Duplicate").IsEffectivelyEnabled);

        Named<Button>(view, "Duplicate").Command!.Execute(null);
        Assert.Equal(2, shell.State.Document.Layers.SelectMany(l => l.Shapes).Count());
        Named<Button>(view, "Delete").Command!.Execute(null);
        Assert.Single(shell.State.Document.Layers.SelectMany(l => l.Shapes));

        window.Close();
    });

    [Theory]
    [InlineData(1280)]
    [InlineData(900)]
    public void Toolbar_FitsInOneRow_AtTheTabletWidths(int width) => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true, width: width, height: 200);

        var controls = InteractiveControls(view);
        var rights = controls.Select(c => c.TranslatePoint(new Point(c.Bounds.Width, 0), window)!.Value.X).ToList();
        var tops = controls.Select(c => Math.Round(c.TranslatePoint(new Point(0, 0), window)!.Value.Y)).Distinct().ToList();
        Assert.True(rights.Max() <= width, $"A control ends at {rights.Max()}, past {width}.");
        Assert.Single(tops);
        var name = view.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "Untitled");
        Assert.Equal(Avalonia.Media.TextTrimming.CharacterEllipsis, name.TextTrimming);

        window.Close();
    });

    // ---- touch sizes ----

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TouchButton_IsTallerThanItsLabel_AndCentersIt(bool toggle) => HeadlessUi.Run(() =>
    {
        ContentControl button = toggle ? new ToggleButton { Content = "Delete" } : new Button { Content = "Delete" };
        button.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        var (view, window) = Show(button, touch: true);

        var label = view.GetVisualDescendants().OfType<TextBlock>().Single();
        var center = label.TranslatePoint(new Point(0, label.Bounds.Height / 2), view)!.Value.Y;
        Assert.True(view.Bounds.Height > label.Bounds.Height * 2);
        Assert.Equal(view.Bounds.Height / 2, center, 1.0);

        window.Close();
    });

    // ---- floating panel ----

    private static (TabletPanelView View, Window Window) ShowPanel(TabletShellViewModel shell, bool touch) =>
        Show(new TabletPanelView { DataContext = shell.Panel }, touch, width: 360, height: 900);

    [Fact]
    public void Panel_WhileClosed_IsHiddenAndShowsNoContent() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: false);

        Dispatcher.UIThread.RunJobs();

        Assert.False(view.IsVisible);
        Assert.DoesNotContain(view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.PropertiesView>(), p => p.IsEffectivelyVisible);

        window.Close();
    });

    [Fact]
    public void Panel_ClosedAndOpenedAgain_KeepsTheViewAndItsScrollPosition() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        shell.State.ActiveTool = PressToShape.App.Workspace.Tool.Select;
        var (view, window) = Show(new TabletPanelView { DataContext = shell.Panel }, touch: true, width: 360, height: 200);
        shell.Panel.Open(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();
        var properties = Only<PressToShape.App.Views.Editor.PropertiesView>(view);
        var scroll = properties.GetVisualDescendants().OfType<ScrollViewer>().First();
        scroll.Offset = new Vector(0, 40);
        Dispatcher.UIThread.RunJobs();

        shell.Panel.Close();
        Dispatcher.UIThread.RunJobs();
        shell.Panel.Open(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        Assert.Same(properties, Only<PressToShape.App.Views.Editor.PropertiesView>(view));
        Assert.Equal(40, scroll.Offset.Y);

        window.Close();
    });

    [Fact]
    public void Panel_AfterADrawingOpened_HasThePropertiesViewBuiltButNotShown() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: true);

        Dispatcher.UIThread.RunJobs();

        Assert.False(view.IsVisible);
        Assert.False(shell.Panel.IsPreparing);
        Assert.False(shell.Panel.IsPrepareRequested);
        Assert.NotEmpty(view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.PropertiesView>().Single().GetVisualDescendants());

        window.Close();
    });

    [Fact]
    public void Panel_ClosedWithAFocusedField_DropsTheFocus() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: true);
        shell.Panel.Open(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();
        var field = view.GetVisualDescendants().OfType<TextBox>().First(box => box.IsEffectivelyVisible && box.IsEffectivelyEnabled);
        Assert.True(field.Focus());

        shell.Panel.Close();
        Dispatcher.UIThread.RunJobs();

        Assert.Null(window.FocusManager!.GetFocusedElement());

        window.Close();
    });

    [Fact]
    public void Panel_Open_ShowsTheTitleAndTheContentOfTheTab() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: false);

        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Layers);
        Dispatcher.UIThread.RunJobs();

        Assert.True(view.IsVisible);
        Assert.Contains("Layers", view.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text));
        Assert.Single(view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.LayersView>());

        window.Close();
    });

    [Fact]
    public void Panel_SwitchingTheTab_ShowsTheOtherContent() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: false);

        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();
        Assert.Single(view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.PropertiesView>());

        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.History);
        Dispatcher.UIThread.RunJobs();
        Assert.False(Only<PressToShape.App.Views.Editor.PropertiesView>(view).IsEffectivelyVisible);
        Assert.True(Only<PressToShape.App.Views.Editor.HistoryView>(view).IsEffectivelyVisible);

        shell.Panel.Close();
        Dispatcher.UIThread.RunJobs();
        Assert.False(view.IsVisible);

        window.Close();
    });

    [Fact]
    public void Panel_ShowsTheSameInspectorAsTheShell() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: false);
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        var properties = view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.PropertiesView>().Single();

        Assert.Same(shell.Inspector.Properties, properties.DataContext);

        window.Close();
    });

    [Fact]
    public void Panel_HasTheWidthOfTheTheme() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: true);
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(340, view.Bounds.Width);

        window.Close();
    });

    [Fact]
    public void Panel_WithTheTouchSizes_TheContentIsTouchSized() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowPanel(shell, touch: true);
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        var tooSmall = InteractiveControls(view).Where(c => c.Bounds.Height < MinimumTouchTarget).Select(Describe).ToList();

        Assert.True(tooSmall.Count == 0, "Controls under 48 dp high: " + string.Join(", ", tooSmall));

        window.Close();
    });

    // ---- the whole layout ----

    private static (TabletShellView View, Window Window) ShowShell(TabletShellViewModel shell, double width = 1280, double height = 720)
    {
        var view = new TabletShellView { DataContext = shell };
        var window = new Window { Width = width, Height = height, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static T Only<T>(Visual root) where T : Control => root.GetVisualDescendants().OfType<T>().Single();

    [Fact]
    public void Shell_ShowsEveryRegion_WithItsViewModel() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell);

        Assert.Same(shell.Toolbar, Only<TabletToolbarView>(view).DataContext);
        Assert.Same(shell.ToolMenu, Only<ToolLauncherView>(view).DataContext);
        Assert.Same(shell.FavoriteTools, Only<FavoriteToolsView>(view).DataContext);
        Assert.Same(shell.Canvas, Only<PressToShape.App.Views.Editor.CanvasAreaView>(view).DataContext);
        Assert.Same(shell.Panel, Only<TabletPanelView>(view).DataContext);

        window.Close();
    });

    [Fact]
    public void Shell_HasNoRulers_NoMenuBar_AndNoDesktopStatusBar() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell);

        Assert.All(view.GetVisualDescendants().OfType<RulerControl>(), r => Assert.False(r.IsEffectivelyVisible));
        Assert.Empty(view.GetVisualDescendants().OfType<Menu>());
        Assert.Empty(view.GetVisualDescendants().OfType<PressToShape.App.Views.Desktop.StatusBarView>());
        // The only visible number field is the grid spacing of the status bar. The property fields of the panels stay closed.
        Assert.DoesNotContain(view.GetVisualDescendants().OfType<TextBox>(), t => t.IsEffectivelyVisible && t.Tag is not null && t.Name != "GridSpacingBox");

        window.Close();
    });

    [Fact]
    public void Shell_IsTouchSized_WithoutAnyHelp() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell);
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        Assert.Contains("touch", view.Classes);
        Assert.All(Only<FavoriteToolsView>(view).GetVisualDescendants().OfType<ToolToggleButton>(), b => Assert.Equal(52, b.Bounds.Width));
        var toolbarControls = InteractiveControls(Only<TabletToolbarView>(view));
        Assert.All(toolbarControls, c => Assert.True(c.Bounds.Height >= MinimumTouchTarget, Describe(c)));
        var panelControls = InteractiveControls(Only<TabletPanelView>(view));
        Assert.All(panelControls, c => Assert.True(c.Bounds.Height >= MinimumTouchTarget, Describe(c)));
        var barControls = InteractiveControls(Only<TabletStatusBarView>(view));
        Assert.All(barControls, c => Assert.True(c.Bounds.Height >= MinimumTouchTarget, Describe(c)));

        window.Close();
    });

    private static Point Origin(Visual c, Visual window) => c.TranslatePoint(new Point(0, 0), window)!.Value;

    [Fact]
    public void Shell_Layout_ToolbarOnTop_CanvasAcrossTheWholeWidth_StatusBarBelow() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell, 1280, 720);

        var toolbar = Only<TabletToolbarView>(view);
        var canvas = Only<PressToShape.App.Views.Editor.CanvasAreaView>(view);
        var launcher = Only<ToolLauncherView>(view);
        var bar = Only<TabletStatusBarView>(view);

        Assert.Equal(0, Origin(toolbar, window).Y);
        Assert.Equal(toolbar.Bounds.Height, Origin(canvas, window).Y, 0.5);
        Assert.Equal(0, Origin(canvas, window).X, 0.5);
        Assert.Equal(1280, canvas.Bounds.Width, 0.5);
        Assert.Equal(0, Origin(launcher, window).X, 0.5);
        Assert.Equal(launcher.Bounds.Width, Origin(bar, window).X, 0.5);
        Assert.Equal(Origin(bar, window).Y, Origin(canvas, window).Y + canvas.Bounds.Height, 0.5);
        Assert.Equal(720, Origin(bar, window).Y + bar.Bounds.Height, 0.5);

        window.Close();
    });

    [Fact]
    public void Shell_OpeningAndClosingThePanel_DoesNotChangeTheCanvas() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell, 1280, 720);
        var canvas = Only<PressToShape.App.Views.Editor.CanvasAreaView>(view);
        var panel = Only<TabletPanelView>(view);
        var before = (canvas.Bounds, Origin(canvas, window));
        Assert.False(panel.IsVisible);

        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Layers);
        Dispatcher.UIThread.RunJobs();

        Assert.True(panel.IsEffectivelyVisible);
        Assert.Equal(before, (canvas.Bounds, Origin(canvas, window)));
        Assert.InRange(panel.Bounds.Width, 260, 360);
        Assert.Equal(1280, Origin(panel, window).X + panel.Bounds.Width, 0.5);
        Assert.Equal(Origin(canvas, window).Y + canvas.Bounds.Height, Origin(panel, window).Y + panel.Bounds.Height, 0.5);
        Assert.Equal(Origin(canvas, window).Y, Origin(panel, window).Y, 0.5);

        shell.Panel.Close();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(before, (canvas.Bounds, Origin(canvas, window)));

        window.Close();
    });

    private static Point CanvasPoint(Visual canvas, Visual window, double x, double y) => canvas.TranslatePoint(new Point(x, y), window)!.Value;

    // Presses and drags across the middle of the artboard, which is centered in the viewport.
    private static void DragOnCanvas(Window window, Visual canvas)
    {
        var cx = canvas.Bounds.Width / 2;
        var cy = canvas.Bounds.Height / 2;
        window.MouseDown(CanvasPoint(canvas, window, cx - 60, cy - 40), Avalonia.Input.MouseButton.Left);
        window.MouseMove(CanvasPoint(canvas, window, cx, cy));
        window.MouseMove(CanvasPoint(canvas, window, cx + 60, cy + 40));
        window.MouseUp(CanvasPoint(canvas, window, cx + 60, cy + 40), Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void Shell_APressOnTheCanvas_WithADrawingTool_OnlyClosesThePanel_AndTheNextOneDraws() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell, 1280, 720);
        var canvas = Only<PressToShape.App.Views.Editor.CanvasAreaView>(view);
        shell.State.ActiveTool = PressToShape.App.Workspace.Tool.Rectangle;
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Layers);
        Dispatcher.UIThread.RunJobs();

        DragOnCanvas(window, canvas);
        var openAfterFirst = shell.Panel.IsOpen;
        var shapesAfterFirst = shell.State.Document.Layers.SelectMany(l => l.Shapes).Count();
        DragOnCanvas(window, canvas);

        Assert.False(openAfterFirst);
        Assert.Equal(0, shapesAfterFirst);
        Assert.Single(shell.State.Document.Layers.SelectMany(l => l.Shapes));

        window.Close();
    });

    [Fact]
    public void Shell_APressOnTheCanvas_WithTheSelectTool_KeepsThePanelOpen() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell, 1280, 720);
        var canvas = Only<PressToShape.App.Views.Editor.CanvasAreaView>(view);
        shell.State.ActiveTool = PressToShape.App.Workspace.Tool.Select;
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Layers);
        Dispatcher.UIThread.RunJobs();

        DragOnCanvas(window, canvas);

        Assert.True(shell.Panel.IsOpen);

        window.Close();
    });

    [Fact]
    public void Shell_APressOnAToolOrTheToolbar_KeepsThePanelOpen() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell, 1280, 720);
        shell.Panel.Toggle(PressToShape.App.Workspace.InspectorTab.Properties);
        Dispatcher.UIThread.RunJobs();

        var tool = Only<FavoriteToolsView>(view).GetVisualDescendants().OfType<ToolToggleButton>().ElementAt(3);
        window.MouseDown(tool.TranslatePoint(new Point(24, 24), window)!.Value, Avalonia.Input.MouseButton.Left);
        window.MouseUp(tool.TranslatePoint(new Point(24, 24), window)!.Value, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(shell.Panel.IsOpen);
        Assert.Equal(PressToShape.App.Workspace.Tool.Rectangle, shell.State.ActiveTool);

        window.Close();
    });

    [Fact]
    public void Shell_TheDialogOverlay_IsHidden_UntilADialogIsOpen_AndShowsItsTitleAndMessage() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell);
        var scrim = view.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "DialogScrim");
        Assert.False(scrim.IsVisible);

        var dialog = PressToShape.App.ViewModels.MessageDialogViewModel.ForError(FakeLocalizer.Create(), "Could not save “a”. Reason");
        var shown = shell.Dialogs.ShowAsync(dialog);
        Dispatcher.UIThread.RunJobs();

        Assert.True(scrim.IsVisible);
        var texts = scrim.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
        Assert.Contains("Error", texts);
        Assert.Contains("Could not save “a”. Reason", texts);
        Assert.Single(scrim.GetVisualDescendants().OfType<PressToShape.App.Views.MessageDialogView>());

        dialog.Buttons.Single().Command.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.True(shown.IsCompleted);
        Assert.False(scrim.IsVisible);

        window.Close();
    });

    [Fact]
    public void Shell_TheDialogButtons_AreTouchSized() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = ShowShell(shell);
        var dialog = PressToShape.App.ViewModels.MessageDialogViewModel.ForUnsavedChanges(FakeLocalizer.Create(), "plan.p2s");
        _ = shell.Dialogs.ShowAsync(dialog);
        Dispatcher.UIThread.RunJobs();

        var buttons = view.GetVisualDescendants().OfType<PressToShape.App.Views.MessageDialogView>().Single().GetVisualDescendants().OfType<Button>()
            .Where(b => b.TemplatedParent is null).ToList();

        Assert.Equal(3, buttons.Count);
        Assert.All(buttons, b => Assert.True(b.Bounds.Height >= MinimumTouchTarget, Describe(b)));

        shell.Dialogs.Dismiss();
        window.Close();
    });

    // ---- tool column ----

    [Fact]
    public void Toolbar_ThePanelIcon_FollowsThePanelAlsoWhenThePanelClosesByItself() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new TabletToolbarView { DataContext = shell.Toolbar }, touch: true);
        var icon = Named<ToggleButton>(view, "Layers");
        var center = icon.TranslatePoint(new Point(24, 24), window)!.Value;

        window.MouseDown(center, Avalonia.Input.MouseButton.Left);
        window.MouseUp(center, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.True(icon.IsChecked);

        shell.Panel.Close();
        Dispatcher.UIThread.RunJobs();

        Assert.False(icon.IsChecked);
        window.Close();
    });

    [Fact]
    public void Launcher_HasNoSwapOrResetButton_AndAFillAndAStrokeButtonOfAtLeast48() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new ToolLauncherView { DataContext = shell.ToolMenu }, touch: true, 500, 800);

        Assert.Empty(view.GetVisualDescendants().OfType<PressToShape.App.Views.Editor.SwatchesView>());
        var buttons = ColorButtons(view);
        Assert.Equal(["Fill color", "Stroke color"], buttons.Select(button => AutomationProperties.GetName(button)));
        Assert.All(buttons, button => Assert.True(button.Bounds.Width >= MinimumTouchTarget && button.Bounds.Height >= MinimumTouchTarget, Describe(button)));

        window.Close();
    });

    private static System.Collections.Generic.List<Button> ColorButtons(ToolLauncherView view) =>
        view.GetVisualDescendants().OfType<ToolColorsView>().Single().GetVisualDescendants().OfType<Button>().Where(button => button.IsVisible).ToList();

    // The color inside the square that a button shows.
    private static Avalonia.Media.Color? ShownColor(Button button) => button.GetVisualDescendants().OfType<Avalonia.Controls.Border>()
        .Where(border => border.IsVisible && border.Classes.Contains("toolSwatch"))
        .Select(border => (border.Child as Avalonia.Controls.Border)?.Background as Avalonia.Media.ISolidColorBrush)
        .FirstOrDefault()?.Color;

    [Fact]
    public void ColorButtons_ShowTheirColor_AndFollowChanges() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new ToolLauncherView { DataContext = shell.ToolMenu }, touch: true, 500, 800);
        shell.State.DefaultAppearance = PressToShape.Core.Shapes.Appearance.Default with
        {
            Fill = PressToShape.Core.Shapes.Color.FromRgb(255, 0, 0),
            Stroke = PressToShape.Core.Shapes.Color.FromRgb(0, 0, 255),
        };
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(
            [Avalonia.Media.Color.FromRgb(255, 0, 0), Avalonia.Media.Color.FromRgb(0, 0, 255)],
            ColorButtons(view).Select(ShownColor).OfType<Avalonia.Media.Color>());

        shell.State.DefaultAppearance = shell.State.DefaultAppearance with { Fill = null };
        Dispatcher.UIThread.RunJobs();

        Assert.Null(ShownColor(ColorButtons(view)[0]));

        window.Close();
    });

    [Fact]
    public void ColorButton_ATap_OpensItsPickerAndNotThePropertiesPanel() => HeadlessUi.Run(() =>
    {
        var shell = CreateShell();
        var (view, window) = Show(new ToolLauncherView { DataContext = shell.ToolMenu }, touch: true, 500, 800);
        var button = ColorButtons(view)[1];
        var center = button.TranslatePoint(new Point(24, 24), window)!.Value;

        window.MouseDown(center, Avalonia.Input.MouseButton.Left);
        window.MouseUp(center, Avalonia.Input.MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.True(button.Flyout!.IsOpen);
        Assert.False(shell.Panel.IsOpen);

        button.Flyout.Hide();
        window.Close();
    });

}
