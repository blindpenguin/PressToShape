using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

// What the view model cannot show about the actions panel: that its texts fit, its targets are large enough and it scrolls only when it must.
[Collection(HeadlessUi.CollectionName)]
public class ActionsPanelViewTests
{
    private const double MinimumTouchTarget = 48;

    // What the panel gets on the 1280 × 800 dp tablet: Android's status bar and taskbar leave 701 dp (measured on the device),
    // less the toolbar (56) and the margins above and below the panel (12).
    private const double AvailableHeight = 701 - 56 - 12;

    private static ActionsPanelViewModel CreatePanel(string language)
    {
        var localizer = new Localizer(new EmbeddedCatalogSource(), language);
        var services = new FileServices(new MemorySettingsStore(), new FakeFileStore(), new FakeFileDialogs(), new FakeMessageDialogs());
        var shell = new TabletShellViewModel(new FakeShutdown(), localizer, services, new MessageDialogHost(), new FakeDrawingLibrary());
        shell.Actions.ToggleCommand.Execute(null);
        return shell.Actions;
    }

    private static (ActionsPanelView View, Window Window) Show(ActionsPanelViewModel panel, double height = AvailableHeight)
    {
        var view = new ActionsPanelView { DataContext = panel, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top };
        var host = new Border { Child = view };
        host.Classes.Add("touch");
        TouchSizes.ApplyTo(host);
        var window = new Window { Width = 1280, Height = height, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static List<Button> Buttons(Visual view) => view.GetVisualDescendants().OfType<Control>()
        .Where(c => c is Button or ToggleButton && c.IsEffectivelyVisible && c.TemplatedParent is null)
        .OfType<Button>()
        .ToList();

    [Theory]
    [InlineData("en")]
    [InlineData("de")]
    public void EveryTab_FitsTheTabletWithoutScrolling_WithLargeTargetsAndWholeTexts(string language) => HeadlessUi.Run(() =>
    {
        var panel = CreatePanel(language);
        var (view, window) = Show(panel);
        var scroller = view.FindControl<ScrollViewer>("Scroller")!;

        foreach (var tab in panel.Tabs)
        {
            panel.SelectTabCommand.Execute(tab);
            Dispatcher.UIThread.RunJobs();

            Assert.True(scroller.Extent.Height <= scroller.Viewport.Height + 0.5, $"{tab.Title} scrolls: {scroller.Extent.Height} > {scroller.Viewport.Height}");
            var buttons = Buttons(view);
            Assert.Equal(panel.Tabs.Count + tab.Actions.Count(), buttons.Count);
            Assert.All(buttons, b => Assert.True(b.Bounds.Width >= MinimumTouchTarget && b.Bounds.Height >= MinimumTouchTarget, $"{tab.Title}: {b.Bounds.Size}"));
            var cut = view.GetVisualDescendants().OfType<TextBlock>()
                .Where(t => t.IsEffectivelyVisible && (t.TextLayout.Width > t.Bounds.Width + 0.5 || t.TextLayout.Height > t.Bounds.Height + 0.5))
                .Select(t => t.Text)
                .ToList();
            Assert.True(cut.Count == 0, $"{tab.Title}: cut off: {string.Join(", ", cut)}");
        }

        window.Close();
    });

    [Fact]
    public void ALowWindow_ScrollsTheContent_KeepsTheTabs_AndStartsAtTheTopAgain() => HeadlessUi.Run(() =>
    {
        var panel = CreatePanel("en");
        var (view, window) = Show(panel, height: 300);
        var scroller = view.FindControl<ScrollViewer>("Scroller")!;
        panel.SelectTabCommand.Execute(panel.Tabs[4]);
        Dispatcher.UIThread.RunJobs();
        var tab = Buttons(view)[0];
        var top = tab.TranslatePoint(default, window)!.Value.Y;

        scroller.Offset = new Vector(0, 100);
        Dispatcher.UIThread.RunJobs();
        Assert.True(scroller.Offset.Y > 0);
        Assert.Equal(top, tab.TranslatePoint(default, window)!.Value.Y);

        panel.Close();
        panel.ToggleCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, scroller.Offset.Y);

        window.Close();
    });
}
