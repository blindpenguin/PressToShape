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
public class DocumentCanvasControlClipGroupTests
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

    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private static GroupShape Clip(Shape bottom, params Shape[] content) =>
        new() { Children = [bottom, .. content], Mask = new MaskSettings { Type = MaskType.Base } };

    private static RectangleShape Outlined(RectangleShape box, Color stroke) =>
        box with { Appearance = box.Appearance with { Stroke = stroke, StrokeWidth = 10 } };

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
    public void ClipGroup_ContentShowsOnlyInsideTheBase()
    {
        var pixels = Render(Clip(Box(20, 40, White), Box(40, 60, Black)), 30, 50, 80);

        Assert.Equal(255, pixels[0].Red);
        Assert.Equal(0, pixels[1].Red);
        Assert.Equal(255, pixels[1].Alpha);
        Assert.Equal(0, pixels[2].Alpha);
    }

    [Fact]
    public void ClipGroup_OutlineOfTheBaseIsOnTop()
    {
        var pixels = Render(Clip(Outlined(Box(20, 40, White), Red), Box(0, 100, Black)), 22, 40, 63);

        Assert.Equal(255, pixels[0].Red);
        Assert.Equal(0, pixels[1].Red);
        Assert.Equal(255, pixels[2].Red);
    }

    [Fact]
    public void ClipGroup_GroupOpacity_FadesAsOneImage()
    {
        var group = Clip(Box(20, 40, White), Box(20, 40, Red)) with { Appearance = Appearance.Default with { Opacity = 0.5 } };

        var pixel = Render(group, 40)[0];

        Assert.InRange(pixel.Alpha, 126, 129);
    }

    [Fact]
    public void ClipGroup_HiddenBase_DrawsNothing() =>
        Assert.Equal(0, Render(Clip(Box(20, 40, White) with { IsVisible = false }, Box(0, 100, Red)), 40)[0].Alpha);

    [Fact]
    public void ClipGroup_GroupBase_ClipsToEveryPart()
    {
        var pixels = Render(Clip(new GroupShape { Children = [Box(10, 20, White), Box(60, 20, White)] }, Box(0, 100, Red)), 20, 45, 70);

        Assert.Equal(255, pixels[0].Alpha);
        Assert.Equal(0, pixels[1].Alpha);
        Assert.Equal(255, pixels[2].Alpha);
    }
}
