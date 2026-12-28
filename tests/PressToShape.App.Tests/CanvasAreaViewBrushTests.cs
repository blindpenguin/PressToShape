using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class CanvasAreaViewBrushTests
{
    [Fact]
    public void Drag_PreviewAndRingReachTheControlAndRender() => HeadlessUi.Run(() =>
    {
        var (state, window, viewport, control) = Show();
        var stroke = control.GetVisualParent()!.GetVisualDescendants().OfType<BrushStrokeControl>().Single();
        state.Brush.Width = 30;

        window.MouseDown(InWindow(viewport, window, 100, 100), MouseButton.Left);
        window.MouseMove(InWindow(viewport, window, 200, 120));
        Dispatcher.UIThread.RunJobs();

        Assert.NotNull(stroke.Stroke);
        Assert.NotNull(stroke.Ring);
        Assert.NotNull(stroke.RingBrush);
        Assert.NotNull(stroke.RingHaloBrush);
        using (var bitmap = new RenderTargetBitmap(new PixelSize(800, 600)))
        {
            bitmap.Render(stroke);
        }

        window.MouseUp(InWindow(viewport, window, 200, 120), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Null(stroke.Stroke);
        Assert.Single(state.Document.Layers[0].Shapes);
        window.Close();
    });

    [Fact]
    public void Drag_KnifeWithAGap_DrawsTheStrip() => HeadlessUi.Run(() =>
    {
        var (state, window, viewport, control) = Show();
        var trail = control.GetVisualParent()!.GetVisualDescendants().OfType<BrushStrokeControl>().Single();
        state.Cut.KnifeGap = 30;
        state.ActiveTool = Tool.Knife;

        window.MouseDown(InWindow(viewport, window, 100, 100), MouseButton.Left);
        window.MouseMove(InWindow(viewport, window, 200, 120));
        Dispatcher.UIThread.RunJobs();

        Assert.True(trail.Trail!.IsStrip);
        using (var bitmap = new RenderTargetBitmap(new PixelSize(800, 600)))
        {
            bitmap.Render(trail);
        }

        window.MouseUp(InWindow(viewport, window, 200, 120), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Null(trail.Trail);
        window.Close();
    });

    [Fact]
    public void Drag_TwoQuickDabs_AreTwoStrokes() => HeadlessUi.Run(() =>
    {
        var (state, window, viewport, _) = Show();

        for (var i = 0; i < 2; i++)
        {
            window.MouseDown(InWindow(viewport, window, 100, 100), MouseButton.Left);
            window.MouseUp(InWindow(viewport, window, 100, 100), MouseButton.Left);
        }

        Assert.Equal(2, state.Document.Layers[0].Shapes.Length);
        window.Close();
    });

    [Fact]
    public void Render_LongStroke_KeepsTheGeometryOfFinishedPieces() => HeadlessUi.Run(() =>
    {
        var (_, window, viewport, control) = Show();
        var stroke = control.GetVisualParent()!.GetVisualDescendants().OfType<BrushStrokeControl>().Single();
        window.MouseDown(InWindow(viewport, window, 20, 100), MouseButton.Left);
        for (var x = 30; x <= 700; x += 10)
        {
            window.MouseMove(InWindow(viewport, window, x, 100 + (x % 40)));
        }

        Dispatcher.UIThread.RunJobs();
        using (var bitmap = new RenderTargetBitmap(new PixelSize(800, 600)))
        {
            bitmap.Render(stroke);
        }

        Assert.True(stroke.CachedPieces > 0);
        Assert.Equal(stroke.Stroke!.Frozen.Count, stroke.CachedPieces);
        window.MouseUp(InWindow(viewport, window, 700, 100), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, stroke.CachedPieces);
        window.Close();
    });

    private static (EditorState State, Window Window, Control Viewport, DocumentCanvasControl Canvas) Show()
    {
        var state = new EditorState(Document.Create("L")) { ActiveTool = Tool.Brush };
        var view = new CanvasAreaView { DataContext = new CanvasAreaViewModel(state) };
        var window = new Window { Content = view, Width = 800, Height = 600 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var viewport = view.FindControl<Control>("Viewport")!; // Named in the view.
        var canvas = view.GetVisualDescendants().OfType<DocumentCanvasControl>().Single();
        return (state, window, viewport, canvas);
    }

    private static Point InWindow(Control control, Window window, double x, double y) => control.TranslatePoint(new Point(x, y), window)!.Value; // Shown, so it has a position.
}
