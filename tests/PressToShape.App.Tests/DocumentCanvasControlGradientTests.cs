using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DocumentCanvasControlGradientTests
{
    private const int Size = 100;

    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Black = Color.FromRgb(0, 0, 0);

    private static LinearGradientPaint Across => new() { Stops = [new(0, Red), new(1, Black)], Start = new(0, 0), End = new(1, 0) };

    private static RectangleShape Box(Paint? fill, Paint? stroke = null) => new()
    {
        Width = Size,
        Height = Size,
        Appearance = new Appearance { Fill = fill, Stroke = stroke, StrokeWidth = 20 },
    };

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

    // The rows of the window that have anything drawn in them.
    private static int[] DrawnRows(Shape shape) => HeadlessUi.Run(() =>
    {
        var document = Document.Create("L");
        document = document.AddShapes(document.Layers[0].Id, [shape]);
        var control = new DocumentCanvasControl { Document = document, TextMeasurer = new AvaloniaTextMeasurer(), Width = Size, Height = Size };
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

        return Enumerable.Range(0, Size).Where(row => Enumerable.Range(0, Size).Any(column => pixels[(row * Size + column) * 4 + 3] > 32)).ToArray();
    });

    [Fact]
    public void Linear_FadesAcrossTheShape()
    {
        var pixels = Render(Box(Across), 1, 50, 98);

        Assert.InRange(pixels[0].Red, 245, 255);
        Assert.InRange(pixels[1].Red, 118, 138);
        Assert.InRange(pixels[2].Red, 0, 12);
    }

    [Fact]
    public void Linear_RotatedShape_TurnsWithIt()
    {
        var pixels = Render(Box(Across) with { Rotation = 180 }, 1, 98);

        Assert.InRange(pixels[0].Red, 0, 12);
        Assert.InRange(pixels[1].Red, 245, 255);
    }

    [Fact]
    public void Radial_StartsAtTheFocalPoint()
    {
        var radial = new RadialGradientPaint { Stops = [new(0, Red), new(1, Black)], Center = new(0.5, 0.5), AxisX = new(0.5, 0), AxisY = new(0, 0.5), Focal = new(0.6, 0) };

        var pixels = Render(Box(radial), 20, 80);

        Assert.True(pixels[1].Red > pixels[0].Red + 100);
    }

    [Fact]
    public void Stroke_TakesTheGradient()
    {
        var pixels = Render(Box(fill: null, Across), 2, 50, 97);

        Assert.InRange(pixels[0].Red, 240, 255);
        Assert.Equal(0, pixels[1].Alpha);
        Assert.InRange(pixels[2].Red, 0, 15);
    }

    [Fact]
    public void Clip_GroupContent_KeepsTheGradient()
    {
        var group = new GroupShape { Children = [Box(Black), Box(Across)], Mask = new MaskSettings { Type = MaskType.Base } };

        Assert.InRange(Render(group, 50)[0].Red, 118, 138);
    }

    [Fact]
    public void OpacityMask_GradientGivesASoftFade()
    {
        var white = Color.FromRgb(255, 255, 255);
        var fade = Across with { Stops = [new(0, white), new(1, Black)] };
        var group = new GroupShape { Children = [Box(Red), Box(fade)], Mask = new MaskSettings { Type = MaskType.Opacity } };

        var pixels = Render(group, 1, 50, 98);

        Assert.True(pixels[0].Alpha > pixels[1].Alpha && pixels[1].Alpha > pixels[2].Alpha);
    }

    [Fact]
    public void Text_LaterLines_ContinueTheGradient()
    {
        // From transparent at the top to opaque at the bottom: the second line is drawn only if the gradient spans the whole box.
        var down = new LinearGradientPaint { Stops = [new(0, Red with { A = 0 }), new(0.5, Red with { A = 0 }), new(0.5, Red), new(1, Red)], Start = new(0, 0), End = new(0, 1) };
        var text = new TextShape { Width = Size, Height = Size, Text = "MMMM\nMMMM", FontSize = 40, IsArea = true, Appearance = new Appearance { Fill = down } };

        Assert.Contains(DrawnRows(text), row => row > Size / 2);
        Assert.DoesNotContain(DrawnRows(text), row => row < Size / 2 - 2);
    }
}
