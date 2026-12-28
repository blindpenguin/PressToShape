using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Views.Tablet;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class GalleryViewTests
{
    private const double MinimumTouchTarget = 48;

    private readonly FakeDrawingLibrary _library = new();
    private int _opened;

    private (GalleryViewModel Gallery, GalleryView View, Window Window) Show(int drawings)
    {
        for (var i = 0; i < drawings; i++)
        {
            var id = _library.Add($"Drawing {i}", ProjectFile.Write(Document.Create("Layer")));
            // Current thumbnails, so nothing is rendered.
            _library.WriteThumbnail(id, [1], _library.Drawings[id].ChangedAt);
        }

        var gallery = new GalleryViewModel(
            FakeLocalizer.Create(), _library, new FakeFileStore(), new FakeFileDialogs(), new FakeMessageDialogs(), new MessageDialogHost(),
            new Services.DocumentExporter(new PressToShape.Core.Tests.FakeTextMeasurer()),
            (_, _) =>
            {
                _opened++;
                return Task.CompletedTask;
            },
            () => Task.CompletedTask);
        var refresh = gallery.RefreshAsync();
        while (!refresh.IsCompleted)
        {
            Dispatcher.UIThread.RunJobs();
        }

        var view = new GalleryView { DataContext = gallery };
        var host = new Border { Child = view };
        host.Classes.Add("touch");
        TouchSizes.ApplyTo(host);
        var window = new Window { Width = 1280, Height = 701, Content = host };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (gallery, view, window);
    }

    private static Button[] Buttons(Visual view, string className) =>
        view.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains(className)).ToArray();

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [Fact]
    public void Tiles_AreShownWithTargetsLargeEnough() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show(3);

        Assert.Equal(3, Buttons(view, "tile").Length);
        Assert.All(Buttons(view, "tool").Concat(Buttons(view, "galleryAction")).Where(b => b.IsEffectivelyVisible),
            b => Assert.True(b.Bounds.Width >= MinimumTouchTarget && b.Bounds.Height >= MinimumTouchTarget));
        Assert.False(view.FindControl<TextBlock>("EmptyText")!.IsVisible);
        window.Close();
    });

    [Fact]
    public void NoDrawings_SaysSoAndOffersNewAndImport() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show(0);

        Assert.True(view.FindControl<TextBlock>("EmptyText")!.IsVisible);
        Assert.Equal(2, Buttons(view, "galleryAction").Count(b => b.IsEffectivelyVisible));
        window.Close();
    });

    [Fact]
    public void ManyDrawings_ScrollUnderNewAndImport() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show(40);
        var scroller = view.FindControl<ScrollViewer>("Scroller")!;
        var newButton = view.FindControl<Button>("NewButton")!;
        var before = newButton.TranslatePoint(default, window);

        scroller.Offset = new Vector(0, 500);
        Dispatcher.UIThread.RunJobs();

        Assert.True(scroller.Extent.Height > scroller.Viewport.Height);
        Assert.Equal(before, newButton.TranslatePoint(default, window));
        window.Close();
    });

    [Fact]
    public void Tile_ClickOpens_AndTheMoreButtonShowsTheMenu() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show(1);

        Click(Buttons(view, "tile")[0]);
        var more = Buttons(view, "tool")[0];
        Click(more);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(1, _opened);
        var menu = (MenuFlyout)((Control)more.Parent!).ContextFlyout!;
        Assert.True(menu.IsOpen);
        menu.Hide();
        window.Close();
    });

    [Fact]
    public void Tile_AfterTheMenuWasAskedFor_TheReleaseDoesNotOpen() => HeadlessUi.Run(() =>
    {
        var (_, view, window) = Show(1);
        var tile = Buttons(view, "tile")[0];

        tile.RaiseEvent(new ContextRequestedEventArgs());
        Dispatcher.UIThread.RunJobs();
        Click(tile);

        Assert.Equal(0, _opened);
        ((Control)tile.Parent!).ContextFlyout!.Hide();
        window.Close();
    });

    [Fact]
    public void SelectMode_ATapTicksAndThereIsNoMenu() => HeadlessUi.Run(() =>
    {
        var (gallery, view, window) = Show(2);
        Assert.True(view.FindControl<Button>("SelectButton")!.IsEffectivelyVisible);
        Assert.False(view.FindControl<Button>("DeleteButton")!.IsEffectivelyVisible);

        gallery.SelectCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        var tile = Buttons(view, "tile")[0];
        Click(tile);
        tile.RaiseEvent(new ContextRequestedEventArgs());
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(0, _opened);
        Assert.Equal(1, gallery.SelectedCount);
        Assert.Contains("selected", tile.Classes);
        Assert.False(((Control)tile.Parent!).ContextFlyout!.IsOpen);
        Assert.All(Buttons(view, "tool"), more => Assert.False(more.IsVisible));
        Assert.True(view.FindControl<Button>("DeleteButton")!.IsEffectivelyVisible);
        Assert.False(view.FindControl<Button>("NewButton")!.IsEffectivelyVisible);
        window.Close();
    });
}
