using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using BenchmarkDotNet.Attributes;
using PressToShape.App.Controls;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.Benchmarks;

/// <summary>
/// 500 gradient shapes, with the real renderer. The budget of the requirements: dragging a handle at least 30 times a second (33 ms). One
/// drag move changes the gradient, builds the handles of all shapes and redraws.
/// </summary>
[MemoryDiagnoser]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "BenchmarkDotNet releases it in the global cleanup, or the process ends.")]
public class GradientBenchmarks
{
    private const int Width = 1920;
    private const int Height = 1200;
    private const int Columns = 25;
    private const int Count = 500;

    private DocumentCanvasControl _control = null!;
    private RenderTargetBitmap _window = null!;
    private EditorState _state = null!;
    private CanvasInteraction _interaction = null!;
    private bool _other;

    [Params(false, true)]
    public bool Radial { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .SetupWithoutStarting();

        var shapes = Enumerable.Range(0, Count).Select(index =>
        {
            var box = new RectangleShape { X = index % Columns * 76, Y = index / Columns * 58, Width = 70, Height = 52 };
            var paint = GradientGeometry.Default(Radial, Color.FromRgb(200, 40, 40), box.Bounds);
            return (Shape)(box with { Appearance = box.Appearance with { Fill = paint } });
        }).ToArray();
        var document = Document.Create("x");
        _state = new EditorState(document.AddShapes(document.Layers[0].Id, shapes)) { ActiveTool = Tool.Gradient };
        _state.SetSelection(shapes.Select(shape => shape.Id));
        _interaction = new CanvasInteraction(_state);

        _control = new DocumentCanvasControl { Document = _state.Document, SelectionBrush = Brushes.Blue };
        _control.Measure(new Size(Width, Height));
        _control.Arrange(new Rect(0, 0, Width, Height));
        _window = new RenderTargetBitmap(new PixelSize(Width, Height));

        // A new line across everything, away from all handles.
        _interaction.PointerPressed(5, 1190, suspendSnap: true);
    }

    [GlobalCleanup]
    public void Cleanup() => _window.Dispose();

    [Benchmark(Description = "Redraw 500 gradient shapes")]
    public byte Redraw()
    {
        _window.Render(_control);

        // Reads the middle pixel, so that the drawing is finished when the time is taken.
        var pixel = new byte[4];
        var pinned = GCHandle.Alloc(pixel, GCHandleType.Pinned);
        try
        {
            _window.CopyPixels(new PixelRect(Width / 2, Height / 2, 1, 1), pinned.AddrOfPinnedObject(), pixel.Length, 4);
        }
        finally
        {
            pinned.Free();
        }

        return pixel[3];
    }

    [Benchmark(Description = "Drag a gradient over 500 shapes")]
    public byte Drag()
    {
        _other = !_other;
        _interaction.PointerMoved(_other ? 900 : 1500, 600, suspendSnap: true);
        _control.Document = _state.Document;
        _control.Overlay = SelectionOverlay.Build(_state.Document, _state.SelectedShapeIds, Tool.Gradient, 100, 0, 0);
        return Redraw();
    }
}
