using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class GeneratorLabelTests
{
    // Without a viewport the artboard origin is at 0, so screen and document positions are the same.
    private static CanvasAreaViewModel Create()
    {
        var generator = new GroupShape { Children = [new RectangleShape { X = -5, Y = -5, Width = 10, Height = 10 }], Generator = new GeneratorSettings() };
        var document = Document.Create("x");
        var state = new EditorState(document.AddShapes(document.Layers[0].Id, [generator]));
        state.SetSelection([generator.Id]);
        return new CanvasAreaViewModel(state);
    }

    private static (double X, double Y) Screen(CanvasAreaViewModel canvas, double x, double y) =>
        (CanvasMapping.ToScreen(x, canvas.OriginX, canvas.ZoomPercent), CanvasMapping.ToScreen(y, canvas.OriginY, canvas.ZoomPercent));

    [Fact]
    public void Hover_OverAHandle_NamesItAndShowsItsDirection()
    {
        var canvas = Create();
        var (x, y) = Screen(canvas, -50, -100);

        canvas.PointerHover(x, y);

        Assert.Equal("Horizontal spacing", canvas.Overlay.GeneratorLabel?.Text);
        Assert.Equal(CanvasCursorType.ResizeWestEast, canvas.CursorType);

        canvas.PointerLeft();
        Assert.Null(canvas.Overlay.GeneratorLabel);
        Assert.Equal(CanvasCursorType.Arrow, canvas.CursorType);
    }

    [Fact]
    public void Release_AfterADrag_TellsTheCanvasThatTheValueIsGone()
    {
        var canvas = Create();
        var (x, y) = Screen(canvas, -50, -100);
        var (toX, toY) = Screen(canvas, -40, -60); // lets go beside the pill, which only moves sideways
        string? drawn = null;
        canvas.PropertyChanged += (_, e) => drawn = e.PropertyName == nameof(canvas.Overlay) ? canvas.Overlay.GeneratorLabel?.Text : drawn;

        canvas.PointerHover(x, y);
        canvas.PointerPressed(x, y);
        canvas.PointerMoved(toX, toY);
        Assert.Equal("120 px", drawn);
        canvas.PointerReleased(toX, toY);

        Assert.NotEqual("120 px", drawn);
    }

    [Fact]
    public void Drag_OfASpacing_ShowsTheValueAndTheGap()
    {
        var canvas = Create();
        var (x, y) = Screen(canvas, -50, -100);
        var (toX, toY) = Screen(canvas, -40, -100);

        canvas.PointerPressed(x, y);
        canvas.PointerMoved(toX, toY);

        Assert.Equal("120 px", canvas.Overlay.GeneratorLabel?.Text);
        Assert.NotNull(canvas.Overlay.GeneratorMeasure);
    }
}
