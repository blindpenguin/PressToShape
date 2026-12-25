using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using Xunit;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DocumentExporterTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly (byte R, byte G, byte B, byte A) RedPixel = (255, 0, 0, 255);
    private static readonly (byte R, byte G, byte B, byte A) White = (255, 255, 255, 255);
    private static readonly (byte R, byte G, byte B, byte A) Nothing = (0, 0, 0, 0);

    [Theory]
    [InlineData((int)ExportFormat.Png)]
    [InlineData((int)ExportFormat.Webp)]
    public void Picture_Background_IsWhiteOrTransparent(int type)
    {
        var format = (ExportFormat)type;
        var document = With(Square(0, 0, 10));

        Assert.Equal(White, Pixel(document, 20, 20, false, 15, 15, format));
        Assert.Equal(Nothing, Pixel(document, 20, 20, true, 15, 15, format));
    }

    [Fact]
    public void Picture_Jpeg_IsWhiteEvenIfTransparencyIsAsked()
    {
        var pixel = Pixel(With(Square(0, 0, 4)), 40, 40, true, 30, 30, ExportFormat.Jpeg);

        Assert.Equal(White, pixel);
    }

    [Theory]
    [InlineData((int)ExportFormat.Jpeg)]
    [InlineData((int)ExportFormat.Webp)]
    public void Picture_LowerQuality_GivesASmallerFile(int type)
    {
        var format = (ExportFormat)type;
        var document = With(new EllipseShape { Id = Guid.NewGuid(), Width = 20, Height = 20, Appearance = new Appearance { Fill = Red } });

        var low = Export(document, new ExportOptions(format, 400, 400, false, 10));
        var high = Export(document, new ExportOptions(format, 400, 400, false, 95));

        Assert.True(low.Length < high.Length, $"{low.Length} < {high.Length}");
    }

    [Fact]
    public void Picture_Size_ScalesTheDrawing()
    {
        var document = With(Square(0, 0, 10));

        Assert.Equal(RedPixel, Pixel(document, 80, 80, false, 38, 38));
        Assert.Equal(White, Pixel(document, 80, 80, false, 42, 42));
    }

    [Fact]
    public void Picture_ShapeReachingOutside_IsCutAtTheArtboard() =>
        Assert.Equal(RedPixel, Pixel(With(Square(15, 15, 30)), 20, 20, false, 19, 19));

    [Fact]
    public void Picture_HiddenShape_IsLeftOut() =>
        Assert.Equal(White, Pixel(With(Square(0, 0, 10) with { IsVisible = false }), 20, 20, false, 5, 5));

    [Fact]
    public void Picture_ClipGroup_ShowsContentInsideTheMaskOnly()
    {
        // The last child is the mask.
        var document = With(Clipped());

        Assert.Equal(RedPixel, Pixel(document, 20, 20, true, 5, 5));
        Assert.Equal(Nothing, Pixel(document, 20, 20, true, 15, 15));
    }

    // Mask groups are composed in a bitmap of their own, at a high-DPI screen's or a PDF's resolution.
    [Fact]
    public void Picture_MaskGroupAtAHigherResolution_LooksTheSame()
    {
        var document = With(Clipped());

        var (inside, outside) = HeadlessUi.Run(() =>
        {
            using var bitmap = new RenderTargetBitmap(new PixelSize(20, 20));
            using (var context = bitmap.CreateDrawingContext())
            {
                DocumentCanvasControl.PaintPicture(context, CanvasScene.Build(document, 100, 0, 0), new Rect(0, 0, 20, 20), maskScaling: 3);
            }

            return (Read(bitmap, 8, 8), Read(bitmap, 15, 15));
        });

        Assert.Equal(RedPixel, inside);
        Assert.Equal(Nothing, outside);
    }

    [Fact]
    public void Picture_Generator_DrawsItsCopies()
    {
        var generator = new GroupShape
        {
            Children = [Square(0, 0, 4)],
            Generator = new GeneratorSettings { Columns = 2, Rows = 1, SpacingX = 10, OriginX = 9, OriginY = 4 },
        };

        var document = With(generator);

        Assert.Equal(RedPixel, Pixel(document, 20, 20, false, 4, 4));
        Assert.Equal(RedPixel, Pixel(document, 20, 20, false, 14, 4));
        Assert.Equal(White, Pixel(document, 20, 20, false, 9, 4));
    }

    [Fact]
    public void Pdf_HasOnePageOfTheArtboardSize()
    {
        var pdf = Export(With(Clipped()), new ExportOptions(ExportFormat.Pdf, 0, 0, false, 90));

        var text = Encoding.Latin1.GetString(pdf);
        Assert.StartsWith("%PDF", text, StringComparison.Ordinal);
        Assert.Contains("/MediaBox [0 0 15 15]", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_MaskGroup_IsStoredAt300Dpi()
    {
        var pdf = Export(With(Clipped()), new ExportOptions(ExportFormat.Pdf, 0, 0, false, 90));

        // The composed area is 16 units of 1/96 inch wide, which are 50 pixels at 300 dpi.
        Assert.Contains("/Width 50 ", Encoding.Latin1.GetString(pdf).ReplaceLineEndings(" "), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData((int)ExportFormat.Png)]
    [InlineData((int)ExportFormat.Jpeg)]
    [InlineData((int)ExportFormat.Webp)]
    [InlineData((int)ExportFormat.Svg)]
    [InlineData((int)ExportFormat.Pdf)]
    public void Preview_GivesAPictureAndTheSizeOfTheFile(int type)
    {
        var format = (ExportFormat)type;
        var options = new ExportOptions(format, 2000, 2000, false, 90);
        var document = With(Square(0, 0, 10));

        var preview = Run(exporter => exporter.PreviewAsync(document, options));

        Assert.Equal(Export(document, options).Length, preview.FileSize);
        Assert.Equal(new PixelSize(1024, 1024), preview.Picture!.PixelSize);
    }

    // Stroke to Path must look like the drawn stroke: the same corners, ends and places of the dashes.
    [Theory]
    [InlineData("rectangle")]
    [InlineData("rounded")]
    [InlineData("ellipse")]
    public void Picture_StrokeTurnedIntoAPath_LooksLikeTheStroke(string type)
    {
        var appearance = new Appearance { Stroke = Red, StrokeWidth = 6, Dash = StrokeDash.Custom(3, 2) };
        Shape shape = type switch
        {
            "ellipse" => new EllipseShape { Id = Guid.NewGuid(), X = 20, Y = 20, Width = 160, Height = 100, Appearance = appearance },
            _ => new RectangleShape
            {
                Id = Guid.NewGuid(),
                X = 20,
                Y = 20,
                Width = 160,
                Height = 100,
                Radii = type == "rounded" ? new CornerRadii(30, 30, 30, 30) : default,
                Appearance = appearance,
            },
        };
        var document = Document.Create("Layer 1").WithArtboardSize(200, 140);
        document = document.AddShape(document.Layers[0].Id, shape);
        var outlined = PathShapeOperations.StrokeToPath(document, [shape.Id], Guid.NewGuid).Document!;

        var (different, painted) = Compare(document, outlined, 200, 140);

        // Only the soft pixels along the edges may differ.
        Assert.True(different < painted / 20, $"{different} of {painted} pixels differ");
    }

    // The number of pixels that are clearly different, and of those the first picture paints.
    private static (int Different, int Painted) Compare(Document first, Document second, int width, int height)
    {
        var options = new ExportOptions(ExportFormat.Png, width, height, true, 100);
        var (a, b) = (Export(first, options), Export(second, options));
        return HeadlessUi.Run(() =>
        {
            using var one = new Bitmap(new MemoryStream(a));
            using var two = new Bitmap(new MemoryStream(b));
            var (different, painted) = (0, 0);
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var (before, after) = (Read(one, x, y).A, Read(two, x, y).A);
                    painted += before > 127 ? 1 : 0;
                    different += Math.Abs(before - after) > 127 ? 1 : 0;
                }
            }

            return (different, painted);
        });
    }

    private static GroupShape Clipped() =>
        new() { Children = [Square(0, 0, 20), Square(0, 0, 10)], Mask = new MaskSettings { Type = MaskType.Clipping } };

    // A line of width 4 from x = 0 to the right, so the lengths of a pattern are four times their number in pixels.
    [Theory]
    [InlineData((int)StrokeDashType.Dashed, (int)StrokeCapType.Flat, new[] { 8, 28 }, new[] { 20 })]
    [InlineData((int)StrokeDashType.Dotted, (int)StrokeCapType.Flat, new[] { 0, 12, 24 }, new[] { 6, 18 })]
    [InlineData((int)StrokeDashType.DashDot, (int)StrokeCapType.Flat, new[] { 8, 26, 44 }, new[] { 20, 32 })]
    [InlineData((int)StrokeDashType.DashDot, (int)StrokeCapType.Round, new[] { 8, 23 }, new[] { 20, 28 })]
    public void Picture_Dashes_HaveGaps_AndDotsAreDrawn(int type, int cap, int[] drawn, int[] empty)
    {
        var dash = (StrokeDashType)type switch
        {
            StrokeDashType.Dashed => StrokeDash.Dashed,
            StrokeDashType.Dotted => StrokeDash.Dotted,
            _ => StrokeDash.DashDot,
        };
        var line = new RectangleShape
        {
            Id = Guid.NewGuid(),
            Y = 10,
            Width = 60,
            Height = 0,
            Appearance = new Appearance { Stroke = Red, StrokeWidth = 4, StrokeCap = (StrokeCapType)cap, Dash = dash },
        };
        var document = Document.Create("Layer 1").WithArtboardSize(60, 20);
        document = document.AddShape(document.Layers[0].Id, line);

        Assert.All(drawn, x => Assert.Equal((x, RedPixel), (x, Pixel(document, 60, 20, true, x, 10))));
        Assert.All(empty, x => Assert.Equal((x, Nothing), (x, Pixel(document, 60, 20, true, x, 10))));
    }

    private static RectangleShape Square(double x, double y, double size) => new()
    {
        Id = Guid.NewGuid(),
        X = x,
        Y = y,
        Width = size,
        Height = size,
        Appearance = new Appearance { Fill = Red },
    };

    private static Document With(Shape shape)
    {
        var document = Document.Create("Layer 1").WithArtboardSize(20, 20);
        return document.AddShape(document.Layers[0].Id, shape);
    }

    private static T Run<T>(Func<DocumentExporter, Task<T>> work) => HeadlessUi.Run(() =>
    {
        var task = work(new DocumentExporter(new AvaloniaTextMeasurer()));
        while (!task.IsCompleted)
        {
            Dispatcher.UIThread.RunJobs();
        }

        return task.GetAwaiter().GetResult();
    });

    private static byte[] Export(Document document, ExportOptions options) => Run(exporter => exporter.ExportAsync(document, options));

    private static (byte R, byte G, byte B, byte A) Pixel(
        Document document, int width, int height, bool transparent, int x, int y, ExportFormat format = ExportFormat.Png)
    {
        var bytes = Export(document, new ExportOptions(format, width, height, transparent, 100));
        return HeadlessUi.Run(() =>
        {
            using var stream = new MemoryStream(bytes);
            using var bitmap = new Bitmap(stream);
            Assert.Equal(new PixelSize(width, height), bitmap.PixelSize);
            return Read(bitmap, x, y);
        });
    }

    private static (byte R, byte G, byte B, byte A) Read(Bitmap bitmap, int x, int y)
    {
        var pixel = new byte[4];
        var pinned = GCHandle.Alloc(pixel, GCHandleType.Pinned);
        try
        {
            bitmap.CopyPixels(new PixelRect(x, y, 1, 1), pinned.AddrOfPinnedObject(), 4, 4);
        }
        finally
        {
            pinned.Free();
        }

        return bitmap.Format == PixelFormat.Rgba8888 ? (pixel[0], pixel[1], pixel[2], pixel[3]) : (pixel[2], pixel[1], pixel[0], pixel[3]);
    }
}
