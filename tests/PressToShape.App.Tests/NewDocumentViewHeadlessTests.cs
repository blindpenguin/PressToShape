using Avalonia;
using Avalonia.Input;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

// What bindings and view models cannot show about the new document dialog: that the view builds, that a preset click fills the fields,
// that the error shows and that Create follows the validity.
[Collection(HeadlessUi.CollectionName)]
public sealed class NewDocumentViewHeadlessTests
{
    private static NewDocumentViewModel NewViewModel(params string[] recent)
    {
        var list = new RecentFiles(new MemorySettingsStore(), persist: false);
        foreach (var path in recent)
        {
            list.Add(path);
        }

        return new NewDocumentViewModel(FakeLocalizer.Create(), list, () => Task.FromResult(false), _ => Task.FromResult(false));
    }

    private static (NewDocumentView View, Window Window) Show(NewDocumentViewModel viewModel)
    {
        var view = new NewDocumentView { DataContext = viewModel };
        var window = new Window { Width = 800, Height = 520, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static Button ButtonWithText(Visual root, string text) =>
        root.GetVisualDescendants().OfType<Button>().First(b => b.Content as string == text);

    private static System.Collections.Generic.List<ListBoxItem> PresetRows(Visual view) =>
        view.GetVisualDescendants().OfType<ListBoxItem>().Where(i => i.DataContext is NewDocumentPresetViewModel).ToList();

    [Fact]
    public void View_Builds_ShowsOnlyThePaperListAndTheEmptyRecentText() => HeadlessUi.Run(() =>
    {
        var (view, window) = Show(NewViewModel());

        var tabs = view.GetVisualDescendants().OfType<ListBoxItem>().Where(i => i.DataContext is NewDocumentPresetGroupViewModel).ToList();
        Assert.Equal(["Paper", "Screen", "Square", "Device"], tabs.Select(t => ((NewDocumentPresetGroupViewModel)t.DataContext!).Name));
        Assert.True(tabs[0].IsSelected);
        var rowNames = PresetRows(view).Select(r => ((NewDocumentPresetViewModel)r.DataContext!).Name).ToList();
        Assert.Equal(["A0", "A1", "A2"], rowNames.Take(3));
        Assert.DoesNotContain("HD", rowNames);
        var texts = view.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
        Assert.Contains("No recent files yet.", texts);
        Assert.Contains("3179 × 4494", texts);
        Assert.DoesNotContain("1920 × 1080", texts);
        Assert.False(ButtonWithText(view, "Create").IsEffectivelyEnabled);

        window.Close();
    });

    [Fact]
    public void View_SelectingATab_ShowsTheListOfThatCategory() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);

        viewModel.SelectedGroup = viewModel.Groups[1];
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(["HD", "Full HD", "4K"], PresetRows(view).Select(r => ((NewDocumentPresetViewModel)r.DataContext!).Name));

        window.Close();
    });

    [Fact]
    public void View_SelectedPreset_StaysMarkedWhenItsTabIsShownAgain() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);
        viewModel.SelectPresetCommand.Execute(viewModel.Groups[0].Presets[0]);
        Dispatcher.UIThread.RunJobs();
        Assert.True(PresetRows(view)[0].IsSelected);

        viewModel.SelectedGroup = viewModel.Groups[1];
        Dispatcher.UIThread.RunJobs();
        Assert.DoesNotContain(PresetRows(view), r => r.IsSelected);
        Assert.Same(viewModel.Groups[0].Presets[0], viewModel.SelectedPreset);
        Assert.Equal("3179", viewModel.WidthText);

        viewModel.SelectedGroup = viewModel.Groups[0];
        Dispatcher.UIThread.RunJobs();
        Assert.True(PresetRows(view)[0].IsSelected);
        Assert.Same(viewModel.Groups[0].Presets[0], viewModel.SelectedPreset);

        window.Close();
    });

    [Fact]
    public void View_RecentFiles_AreListedWithoutTheEmptyText() => HeadlessUi.Run(() =>
    {
        var (view, window) = Show(NewViewModel("/work/a.p2s"));

        var texts = view.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToList();
        Assert.Contains("a.p2s", texts);
        Assert.DoesNotContain("No recent files yet.", texts);

        window.Close();
    });

    [Fact]
    public void View_SelectingARow_FillsTheFieldsAndEnablesCreate() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);

        PresetRows(view)[0].IsSelected = true;
        Dispatcher.UIThread.RunJobs();

        var boxes = view.GetVisualDescendants().OfType<TextBox>().ToList();
        Assert.Equal("3179", boxes[0].Text);
        Assert.Equal("4494", boxes[1].Text);
        Assert.True(ButtonWithText(view, "Create").IsEffectivelyEnabled);
        Assert.Same(viewModel.Groups[0].Presets[0], viewModel.SelectedPreset);

        window.Close();
    });

    [Fact]
    public void View_DoubleTappingARow_CreatesTheDocument() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);
        var row = PresetRows(view)[2];

        var center = row.TranslatePoint(new Point(row.Bounds.Width / 2, row.Bounds.Height / 2), window)!.Value;

        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(NewDocumentOutcome.Created, viewModel.Outcome);
        Assert.Equal(1587, viewModel.CreatedWidth);
        Assert.Equal(2245, viewModel.CreatedHeight);
        window.Close();
    });

    [Fact]
    public void View_InvalidWidth_ShowsTheErrorAndDisablesCreate() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);

        viewModel.WidthText = "0";
        viewModel.HeightText = "100";
        Dispatcher.UIThread.RunJobs();

        var error = view.GetVisualDescendants().OfType<TextBlock>().First(t => t.Classes.Contains("error") && t.IsEffectivelyVisible);
        Assert.Equal("Enter a size from 1 to 16384 px.", error.Text);
        Assert.False(ButtonWithText(view, "Create").IsEffectivelyEnabled);

        window.Close();
    });

    [Fact]
    public void View_CancelButton_IsTheCancelButtonOfTheWindow() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);

        var cancel = ButtonWithText(view, "Cancel");
        Assert.True(cancel.IsCancel);
        Assert.True(ButtonWithText(view, "Create").IsDefault);
        cancel.Command!.Execute(null);

        Assert.Equal(NewDocumentOutcome.Cancelled, viewModel.Outcome);
        window.Close();
    });

    [Fact]
    public void View_PaperList_ScrollsAndTheTabsStayVisible() => HeadlessUi.Run(() =>
    {
        var viewModel = NewViewModel();
        var (view, window) = Show(viewModel);

        var list = view.GetVisualDescendants().OfType<ListBox>().First(l => l.Classes.Contains("presets"));
        var scroll = list.GetVisualDescendants().OfType<ScrollViewer>().First();
        Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
        scroll.Offset = new Vector(0, scroll.Extent.Height);
        Dispatcher.UIThread.RunJobs();

        var rowNames = PresetRows(view).Select(r => ((NewDocumentPresetViewModel)r.DataContext!).Name).ToList();
        Assert.Contains("Letter", rowNames);
        var tabs = view.GetVisualDescendants().OfType<ListBoxItem>().Where(i => i.DataContext is NewDocumentPresetGroupViewModel).ToList();
        Assert.All(tabs, t => Assert.True(t.IsEffectivelyVisible && t.Bounds.Height > 0));

        window.Close();
    });
}
