using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class WidthPointOverlayTests
{
    // A line along y = 100 with a width of 5 times 10 in its middle, turned by the given angle.
    private static (EditorState State, CanvasAreaViewModel Canvas, PathShape Path) Create(double rotation = 0)
    {
        var path = PathShape.Create([new DocumentSubPath([new DocumentNode(0, 100), new DocumentNode(200, 100)]) { Widths = [new WidthPoint(0.5, 5)] }]);
        path = path with { Appearance = Appearance.Default with { StrokeWidth = 10 }, Rotation = rotation };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [path])) { ActiveTool = Tool.Width };
        state.Select(path.Id);
        return (state, new CanvasAreaViewModel(state), path);
    }

    [Fact]
    public void WidthPoints_ShowTheHandlesAcrossTheTurnedLine()
    {
        var (state, canvas, _) = Create(rotation: 90);
        state.ZoomPercent = 200;

        var point = Assert.Single(canvas.WidthPoints);

        // The turned line is upright, so its handles lie left and right, 25 units away: 50 pixels at 200 %.
        Assert.Equal(point.Center.Y, point.First.Y, 6);
        Assert.Equal(50, System.Math.Abs(point.First.X - point.Center.X), 6);
        Assert.False(point.IsSelected);
    }

    [Fact]
    public void WidthPoints_MarkTheSelectedOneAndNotifyTheView()
    {
        var (state, canvas, path) = Create();
        var notified = 0;
        canvas.PropertyChanged += (_, e) => notified += e.PropertyName == nameof(CanvasAreaViewModel.WidthPoints) ? 1 : 0;

        state.SelectedWidthPoint = new WidthPointRef(path.Id, 0, 0);

        Assert.Equal(1, notified);
        Assert.True(Assert.Single(canvas.WidthPoints).IsSelected);
    }

    [Fact]
    public void WidthPoints_OtherTool_IsEmpty()
    {
        var (state, canvas, _) = Create();

        state.ActiveTool = Tool.Select;

        Assert.Empty(canvas.WidthPoints);
    }

    // The headless tests draw without pixels, so this only checks that drawing does not throw.
    [Fact]
    public void Render_WidthPoints_DoesNotThrow() => HeadlessUi.Run(() =>
    {
        var control = new DocumentCanvasControl
        {
            Document = Document.Create("L"),
            WidthPoints = [new ScreenWidthPoint(new ScreenPoint(50, 50), new ScreenPoint(50, 30), new ScreenPoint(50, 70), IsSelected: true)],
            SelectionBrush = Brushes.Purple,
            SelectionHandleFillBrush = Brushes.White,
            Width = 400,
            Height = 300,
        };
        var window = new Window { Content = control, Width = 400, Height = 300 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        using var bitmap = new RenderTargetBitmap(new PixelSize(400, 300));

        bitmap.Render(control);

        window.Close();
    });
}
