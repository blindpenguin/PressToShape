using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DocumentCanvasControlMaskTests
{
    private const int Size = 100;

    private static RectangleShape Box(double x, double width, Color fill) => new()
    {
        X = x,
        Y = 0,
        Width = width,
        Height = Size,
        Appearance = new Appearance { Fill = fill, Stroke = null },
    };

    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color White = Color.FromRgb(255, 255, 255);
    private static readonly Color Black = Color.FromRgb(0, 0, 0);

    private static GroupShape Masked(Shape content, Shape mask, MaskType type = MaskType.Clipping, bool invert = false) =>
        new() { Children = [content, mask], Mask = new MaskSettings { Type = type, Invert = invert } };

    // Draws the shape and returns the alpha and the red of the pixels in the middle row.
    private static (byte Alpha, byte Red)[] Render(Shape shape, params int[] columns) => HeadlessUi.Run(() =>
    {
        var document = Document.Create("L");
        document = document.AddShapes(document.Layers[0].Id, [shape]);
        var control = new DocumentCanvasControl { Document = document, Width = Size, Height = Size };
        var window = new Window { Content = control, Width = Size, Height = Size };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        using var bitmap = new RenderTargetBitmap(new PixelSize(Size, Size));
        bitmap.Render(control);
        window.Close();

        var pixels = new byte[Size * Size * 4];
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            bitmap.CopyPixels(new PixelRect(bitmap.PixelSize), pinned.AddrOfPinnedObject(), pixels.Length, Size * 4);
        }
        finally
        {
            pinned.Free();
        }

        var red = bitmap.Format == Avalonia.Platform.PixelFormat.Rgba8888 ? 0 : 2;
        return System.Array.ConvertAll(columns, column =>
        {
            var at = (Size / 2 * Size + column) * 4;
            return (pixels[at + 3], pixels[at + red]);
        });
    });

    [Fact]
    public void Render_Clipping_ShowsContentInsideMaskOnly()
    {
        var pixels = Render(Masked(Box(0, 80, Red), Box(40, 60, Black)), 20, 60, 90);

        Assert.Equal([((byte)0, (byte)0), (255, 255), (0, 0)], pixels);
    }

    [Fact]
    public void Render_InvertedClipping_ShowsContentOutsideMask()
    {
        var pixels = Render(Masked(Box(0, 80, Red), Box(40, 60, Black), invert: true), 20, 60);

        Assert.Equal([((byte)255, (byte)255), (0, 0)], pixels);
    }

    [Fact]
    public void Render_OpacityMask_UsesLuminance()
    {
        var mask = new GroupShape { Children = [Box(0, 30, White), Box(30, 30, Color.FromRgb(128, 128, 128)), Box(60, 30, Black)] };

        var pixels = Render(Masked(Box(0, Size, Red), mask, MaskType.Opacity), 15, 45, 75, 95);

        Assert.Equal([(byte)255, 128, 0, 0], System.Array.ConvertAll(pixels, pixel => pixel.Alpha));
    }

    [Fact]
    public void Render_NestedMasks_AppliesBoth()
    {
        var inner = Masked(Box(0, Size, Red), Box(20, 60, Black));

        var pixels = Render(Masked(inner, Box(50, 50, Black)), 30, 60, 90);

        Assert.Equal([(byte)0, 255, 0], System.Array.ConvertAll(pixels, pixel => pixel.Alpha));
    }

    [Fact]
    public void Render_StrokeAtContentEdge_IsNotCutOff()
    {
        var content = Box(20, 40, Red) with { Appearance = new Appearance { Fill = null, Stroke = Red, StrokeWidth = 10 } };

        var pixels = Render(Masked(content, Box(0, Size, Black)), 17, 62, 40);

        Assert.Equal([(byte)255, 255, 0], System.Array.ConvertAll(pixels, pixel => pixel.Alpha));
    }

    [Fact]
    public void Render_HiddenMask_ShowsAllContent()
    {
        var pixels = Render(Masked(Box(0, 80, Red), Box(40, 60, Black) with { IsVisible = false }), 20, 60);

        Assert.Equal([(byte)255, 255], System.Array.ConvertAll(pixels, pixel => pixel.Alpha));
    }
}
