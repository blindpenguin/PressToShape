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
using Material.Icons;
using Material.Icons.Avalonia;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Editor;
using PressToShape.App.Views.Tablet;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class SettingsBarViewTests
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

    private static SettingsBarView Bar(TabletShellView view) => view.GetVisualDescendants().OfType<SettingsBarView>().Single();

    [Fact]
    public void Bar_AppearingAndGoing_TakesHeightFromTheCanvasAndKeepsTheArtboardInPlace() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var viewport = view.GetVisualDescendants().OfType<CanvasAreaView>().Single().FindControl<Control>("Viewport")!;
        shell.State.ActiveTool = Tool.Select;
        Dispatcher.UIThread.RunJobs();
        (double Height, double Artboard) Measure() => (viewport.Bounds.Height, viewport.TranslatePoint(new Point(0, shell.Canvas.OriginY), window)!.Value.Y);
        var without = Measure();

        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();
        var with = Measure();
        shell.State.ActiveTool = Tool.Select;
        Dispatcher.UIThread.RunJobs();
        var again = Measure();

        Assert.True(with.Height < without.Height);
        Assert.Equal(without.Height, again.Height, 3);
        Assert.Equal(without.Artboard, with.Artboard, 3);
        Assert.Equal(without.Artboard, again.Artboard, 3);
        window.Close();
    });

    [Fact]
    public void Bar_IsUnderTheAppBarRightOfTheColumns_WithItsSettingsFromTheLeft() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();

        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();

        var bar = Bar(view);
        var appBar = view.GetVisualDescendants().OfType<TabletToolbarView>().Single();
        var numbers = bar.GetVisualDescendants().OfType<BarNumberView>().Where(number => number.IsEffectivelyVisible)
            .Select(number => number.TranslatePoint(new Point(0, 0), window)!.Value).ToList();
        Assert.Equal(appBar.Bounds.Height, bar.TranslatePoint(new Point(0, 0), window)!.Value.Y, 0.5);
        var column = view.GetVisualDescendants().OfType<TabletToolColumnView>().Single();
        Assert.Equal(appBar.Bounds.Height, column.TranslatePoint(new Point(0, 0), window)!.Value.Y, 0.5);
        var variants = view.GetVisualDescendants().OfType<ToolVariantsView>().Single();
        var left = column.Bounds.Width + variants.Bounds.Width;
        Assert.Equal(appBar.Bounds.Height, variants.TranslatePoint(new Point(0, 0), window)!.Value.Y, 0.5);
        Assert.Equal(left, bar.TranslatePoint(new Point(0, 0), window)!.Value.X, 0.5);
        Assert.Equal(window.Bounds.Width - left, bar.Bounds.Width, 0.5);
        Assert.Equal(numbers[0].Y, numbers[1].Y, 0.5);
        Assert.True(numbers[0].X < left + 20);
        window.Close();
    });

    [Fact]
    public void Bar_WithTheBrush_IsShown() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var withSelect = Bar(view).IsEffectivelyVisible;

        shell.State.ActiveTool = Tool.Brush;
        Dispatcher.UIThread.RunJobs();

        Assert.False(withSelect);
        Assert.True(Bar(view).IsEffectivelyVisible);
        var icons = Bar(view).GetVisualDescendants().OfType<BarNumberView>().Where(number => number.IsEffectivelyVisible)
            .Select(number => number.GetVisualDescendants().OfType<MaterialIcon>().First().Kind);
        Assert.Equal([MaterialIconKind.FormatLineWeight, MaterialIconKind.SineWave], icons);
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
        ((StackPanel)((ScrollViewer)((Border)Bar(view).Content!).Child!).Content!).Children.Add(inBar);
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

        shell.SettingsBar.MoreCommand.Execute(null);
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

    [Fact]
    public void Press_OnAMergeChoice_MergesAndClosesThePopup() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var line = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(200, 100), new DocumentNode(300, 100)]);
        shell.State.ReplaceDocument(shell.State.Document.AddShape(shell.State.Document.Layers[0].Id, line));
        shell.State.ActiveTool = Tool.Node;
        shell.State.SelectOnly(line.Id);
        shell.State.SetNodeSelection([new NodeRef(line.Id, 0), new NodeRef(line.Id, 1)]);
        Dispatcher.UIThread.RunJobs();
        var merge = Bar(view).GetVisualDescendants().OfType<Button>().Single(button => AutomationProperties.GetName(button) == "Merge");
        Press(window, merge.TranslatePoint(new Point(merge.Bounds.Width / 2, merge.Bounds.Height / 2), window)!.Value);
        var atFirst = ((Control)((Flyout)merge.Flyout!).Content!).GetVisualDescendants().OfType<Button>().First();

        Press(window, atFirst.TranslatePoint(new Point(atFirst.Bounds.Width / 2, atFirst.Bounds.Height / 2), window)!.Value);

        Assert.Equal(2, ((PathShape)shell.State.Document.FindShape(line.Id)!.Shape).NodeCount);
        Assert.False(merge.Flyout!.IsOpen);
        window.Close();
    });

    [Theory]
    [InlineData("Corner", false)]
    [InlineData("Straight segment", true)]
    public void Hold_OnAnIconButton_ShowsItsNameAndDoesNotRunIt(string name, bool greyedOut) => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var line = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(200, 100)]);
        shell.State.ReplaceDocument(shell.State.Document.AddShape(shell.State.Document.Layers[0].Id, line));
        shell.State.ActiveTool = Tool.Node;
        shell.State.SelectOnly(line.Id);
        shell.State.SetNodeSelection([new NodeRef(line.Id, 0)]);
        Dispatcher.UIThread.RunJobs();
        var bar = Bar(view);
        var now = 0L;
        bar.Names.Clock = () => now;
        var button = bar.GetVisualDescendants().OfType<Button>().Single(b => AutomationProperties.GetName(b) == name);
        var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
        var before = shell.State.Document;

        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        window.MouseDown(center, MouseButton.Left);
        now = 600;
        bar.Names.Tick();
        Dispatcher.UIThread.RunJobs();
        var whileHeld = ToolTip.GetIsOpen(button);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(greyedOut, !button.IsEffectivelyEnabled);
        Assert.True(whileHeld);
        Assert.False(ToolTip.GetIsOpen(button));
        Assert.Same(before, shell.State.Document);
        window.Close();
    });

    [Fact]
    public void Press_OnTheNodeTypeButtons_ChangesTheTypeEachTime() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        var line = PathShape.Create([new DocumentNode(100, 100), new DocumentNode(200, 150), new DocumentNode(300, 100)]);
        shell.State.ReplaceDocument(shell.State.Document.AddShape(shell.State.Document.Layers[0].Id, line));
        shell.State.ActiveTool = Tool.Node;
        shell.State.SelectOnly(line.Id);
        shell.State.SetNodeSelection([new NodeRef(line.Id, 1)]);
        Dispatcher.UIThread.RunJobs();
        var seen = new List<(NodeType, bool)>();

        foreach (var name in (string[])["Smooth", "Corner", "Symmetric", "Corner", "Smooth"])
        {
            var button = Bar(view).GetVisualDescendants().OfType<Button>().Single(b => AutomationProperties.GetName(b) == name);
            Press(window, button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value);
            seen.Add((((PathShape)shell.State.Document.FindShape(line.Id)!.Shape).NodeAt(1).Type, button.Classes.Contains("selected")));
        }

        Assert.Equal([(NodeType.Smooth, true), (NodeType.Corner, true), (NodeType.Symmetric, true), (NodeType.Corner, true), (NodeType.Smooth, true)], seen);
        window.Close();
    });

    [Fact]
    public void SketchColorButton_OpensThePickerForTheSketchColor() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        new LayerEditor(shell.State, FakeLocalizer.Create()).AddSketch();
        Dispatcher.UIThread.RunJobs();
        var button = view.GetVisualDescendants().OfType<ToolColorsView>().Single().GetVisualDescendants().OfType<Button>().Single(b => b.Name == "SketchButton");

        button.Flyout!.ShowAt(button);
        Dispatcher.UIThread.RunJobs();

        var picker = (ColorPickerView)((Flyout)button.Flyout!).Content!;
        Assert.Same(shell.Inspector.Properties, picker.DataContext);
        Assert.False(picker.FindControl<Button>("NoneButton")!.IsVisible);
        window.Close();
    });

    [Fact]
    public void Column_HasNoColorSetting() => HeadlessUi.Run(() =>
    {
        var (shell, view, window) = Open();
        shell.State.ActiveTool = Tool.Rectangle;
        Dispatcher.UIThread.RunJobs();

        var names = Bar(view).GetVisualDescendants().OfType<Button>().Where(button => button.IsEffectivelyVisible)
            .Select(button => AutomationProperties.GetName(button)).ToList();

        Assert.DoesNotContain("Fill color", names);
        Assert.DoesNotContain("Stroke color", names);
        Assert.Contains("More", names);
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
