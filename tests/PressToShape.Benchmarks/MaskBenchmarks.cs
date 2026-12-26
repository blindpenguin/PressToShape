using System.Diagnostics.CodeAnalysis;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using BenchmarkDotNet.Attributes;
using PressToShape.App.Controls;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.Benchmarks;

/// <summary>
/// One redraw of the canvas with a mask group that fills the window, with the real renderer. The budget of the requirements: 500 nodes at
/// least 30 times a second (33 ms). The content has four paths of 100 nodes, the mask or base is a fifth one.
/// </summary>
[MemoryDiagnoser]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "BenchmarkDotNet releases it in the global cleanup, or the process ends.")]
public class MaskBenchmarks
{
    private const int Width = 1920;
    private const int Height = 1200;
    private const int NodesPerShape = 100;

    private DocumentCanvasControl _control = null!;
    private RenderTargetBitmap _window = null!;

    [Params(MaskType.Clipping, MaskType.Opacity, MaskType.Base)]
    public MaskType Type { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        AppBuilder.Configure<Application>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .SetupWithoutStarting();

        Shape[] shapes = [.. Enumerable.Range(0, 4).Select(index => Star(Width * (index + 1) / 5.0, Height / 2.0, 450)), Star(Width / 2.0, Height / 2.0, 900)];
        // The base of a clip group is its bottom shape, so the large one goes there.
        if (Type == MaskType.Base)
        {
            shapes = [shapes[^1], .. shapes[..^1]];
        }

        var group = new GroupShape { Children = [.. shapes], Mask = new MaskSettings { Type = Type } };
        var document = Document.Create("x");
        document = document.AddShapes(document.Layers[0].Id, [group]);
        _control = new DocumentCanvasControl { Document = document };
        _control.Measure(new Size(Width, Height));
        _control.Arrange(new Rect(0, 0, Width, Height));
        _window = new RenderTargetBitmap(new PixelSize(Width, Height));
        if (Redraw() == 0)
        {
            throw new InvalidOperationException("The mask group is not drawn.");
        }
    }

    [GlobalCleanup]
    public void Cleanup() => _window.Dispose();

    [Benchmark(Description = "Redraw a mask group")]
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

    private static PathShape Star(double x, double y, double radius) => PathShape.Create(
        [.. Enumerable.Range(0, NodesPerShape).Select(node =>
        {
            var angle = node * 2 * Math.PI / NodesPerShape;
            var reach = node % 2 == 0 ? radius : radius * 0.9;
            return new DocumentNode(x + reach * Math.Cos(angle), y + reach * Math.Sin(angle));
        })],
        isClosed: true);
}
