using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PressToShape.App.Controls;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using SkiaSharp;
using Xunit;
using Color = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public class DocumentCanvasControlImageTests
{
    private const int Size = 100;

    private static readonly (byte R, byte G, byte B, byte A) Red = (255, 0, 0, 255);
    private static readonly (byte R, byte G, byte B, byte A) Blue = (0, 0, 255, 255);
    private static readonly (byte R, byte G, byte B, byte A) Nothing = (0, 0, 0, 0);

    // The left half is red, the right half blue.
    private static PictureData Halves()
    {
        using var bitmap = new SKBitmap(100, 100);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Blue);
            using var paint = new SKPaint { Color = SKColors.Red };
            canvas.DrawRect(0, 0, 50, 100, paint);
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return PictureData.TryCreate(data.ToArray())!;
    }

    private static ImageShape Image(PictureData picture) => new() { Picture = picture, Width = Size, Height = Size };

    private static Document With(Shape shape)
    {
        var document = Document.Create("L").WithArtboardSize(Size, Size);
        return document.AddShapes(document.Layers[0].Id, [shape]);
    }

    // Draws the shape on the canvas, once its pictures are decoded, and returns the pixels at the columns of the row.
    private static Task<(byte R, byte G, byte B, byte A)[]> Render(Shape shape, int row, params int[] columns) =>
        Render(shape, crop: null, row, columns);

    private static async Task<(byte R, byte G, byte B, byte A)[]> Render(Shape shape, CropOverlay? crop, int row, params int[] columns)
    {
        var document = With(shape);
        await PictureBitmaps.LoadAllAsync(document);
        return HeadlessUi.Run(() =>
        {
            var control = new DocumentCanvasControl { Document = document, Width = Size, Height = Size, ImagePlaceholderBrush = Brushes.Lime, CropOverlay = crop, DimOpacity = 0.5 };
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
            var result = new (byte, byte, byte, byte)[columns.Length];
            for (var i = 0; i < columns.Length; i++)
            {
                var at = (row * Size + columns[i]) * 4;
                result[i] = (pixels[at + red], pixels[at + 1], pixels[at + 2 - red], pixels[at + 3]);
            }

            return result;
        });
    }

    [Fact]
    public async Task Render_Image_DrawsThePicture()
    {
        Assert.Equal([Red, Blue], await Render(Image(Halves()), 50, 20, 80));
    }

    [Fact]
    public async Task Render_Flipped_MirrorsThePicture()
    {
        Assert.Equal([Blue, Red], await Render(Image(Halves()) with { IsFlipped = true }, 50, 20, 80));
    }

    [Fact]
    public async Task Render_Cropped_StretchesTheShownPartToTheBox()
    {
        Assert.Equal([Blue, Blue], await Render(Image(Halves()) with { Crop = new ImageCrop(0.5, 0, 1, 1) }, 50, 20, 80));
    }

    [Fact]
    public async Task Render_Turned_TurnsThePicture()
    {
        Assert.Equal([Red], await Render(Image(Halves()) with { Rotation = 90 }, 20, 50));
        Assert.Equal([Blue], await Render(Image(Halves()) with { Rotation = 90 }, 80, 50));
    }

    [Fact]
    public async Task Render_ImageAsClippingMask_ShowsTheContentInItsBox()
    {
        var content = new RectangleShape { Width = Size, Height = Size, Appearance = new Appearance { Fill = Color.FromRgb(255, 0, 0) } };
        var mask = Image(Halves()) with { Width = 50 };
        var group = new GroupShape { Children = [content, mask], Mask = new MaskSettings { Type = MaskType.Clipping } };

        Assert.Equal([Red, Nothing], await Render(group, 50, 20, 80));
    }

    [Fact]
    public async Task Render_DamagedPicture_DrawsThePlaceholder()
    {
        var bytes = Halves().Bytes.AsSpan().ToArray();
        bytes.AsSpan(bytes.AsSpan().IndexOf("IDAT"u8) + 4, 16).Fill(0xFF);
        var damaged = PictureData.TryCreate(bytes)!;

        Assert.Equal([((byte)0, (byte)255, (byte)0, (byte)255)], await Render(Image(damaged), 50, 50));
    }

    [Fact]
    public async Task Render_CropMode_DimsWhatIsCutOff()
    {
        var image = Image(Halves());
        var overlay = CropOverlay.Build(image, new ImageCrop(0, 0, 0.5, 1), 100, 0, 0);

        // The image itself is left out of the document meanwhile, so it is drawn by the overlay alone.
        var pixels = await Render(image with { IsVisible = false }, overlay, 50, 20, 80);

        Assert.Equal(Red, pixels[0]);
        Assert.InRange(pixels[1].A, 120, 135);
    }

    [Fact]
    public void Export_Png_HoldsThePicture()
    {
        var picture = Halves();
        var png = HeadlessUi.Run(() =>
        {
            var exporting = new DocumentExporter(new AvaloniaTextMeasurer()).ExportAsync(With(Image(picture)), new ExportOptions(ExportFormat.Png, Size, Size, false, 90));
            while (!exporting.IsCompleted)
            {
                Dispatcher.UIThread.RunJobs();
            }

            return exporting.GetAwaiter().GetResult();
        });

        using var bitmap = SKBitmap.Decode(png);
        Assert.Equal(SKColors.Red, bitmap.GetPixel(20, 50));
        Assert.Equal(SKColors.Blue, bitmap.GetPixel(80, 50));
    }
}
