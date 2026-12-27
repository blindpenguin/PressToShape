using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Skia.Helpers;
using PressToShape.App.Controls;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Generators;
using PressToShape.Core.IO;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;
using SkiaSharp;

namespace PressToShape.App.Services;

/// <summary>
/// Exports the artboard. Pictures and PDF are drawn with the drawing code of the canvas, so that they look like the editor shows them;
/// SVG is written from the document.
/// </summary>
internal sealed class DocumentExporter : IDocumentExporter
{
    /// <summary>The largest width or height of the preview picture in pixels.</summary>
    public const int PreviewSide = 1024;

    // PDF measures in points of 1/72 inch, the document in units of 1/96 inch.
    private const double PointsPerUnit = 72.0 / 96;
    private const double PdfMaskDpi = 300;

    private readonly ITextMeasurer _measurer;

    public DocumentExporter(ITextMeasurer measurer) => _measurer = measurer ?? throw new ArgumentNullException(nameof(measurer));

    public async Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(options);

        try
        {
            if (options.Format == ExportFormat.Svg)
            {
                return await Task.Run(() => SvgExport.ToUtf8(document, _measurer, !options.Transparent, options.IncludeSketches), cancellation);
            }

            // The canvas may show old or partial results of large live shapes. An export must not, so they are computed first.
            await Task.Run(() => ComputeAll(document), cancellation);
            await PictureBitmaps.LoadAllAsync(document);
            cancellation.ThrowIfCancellationRequested();
            return options.Format == ExportFormat.Pdf
                ? await DrawPdfAsync(document, options.Transparent, SketchesOf(options))
                : await EncodeAsync(document, options, cancellation);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The graphics backends report a failed bitmap with exceptions of several types.
            throw new ExportFailedException(ex);
        }
    }

    public async Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default)
    {
        var file = await ExportAsync(document, options, cancellation);

        // A picture format shows its own file, so the loss of the quality setting is visible. SVG and PDF show the drawing.
        var picture = file;
        if (!options.Format.HasSize())
        {
            var scale = PreviewSide / Math.Max(document.ArtboardWidth, document.ArtboardHeight);
            var drawn = new ExportOptions(
                ExportFormat.Png,
                Math.Max(1, (int)Math.Round(document.ArtboardWidth * scale)),
                Math.Max(1, (int)Math.Round(document.ArtboardHeight * scale)),
                options.Transparent,
                100,
                options.IncludeSketches);
            picture = await ExportAsync(document, drawn, cancellation);
        }

        try
        {
            return new ExportPreview(await Task.Run(() => Decode(picture), cancellation), file.LongLength);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ExportFailedException(ex);
        }
    }

    private static Bitmap Decode(byte[] picture)
    {
        using var stream = new MemoryStream(picture);
        var bitmap = new Bitmap(stream);
        var largest = Math.Max(bitmap.PixelSize.Width, bitmap.PixelSize.Height);
        if (largest <= PreviewSide)
        {
            return bitmap;
        }

        using (bitmap)
        {
            var scale = (double)PreviewSide / largest;
            return bitmap.CreateScaledBitmap(new PixelSize(
                Math.Max(1, (int)(bitmap.PixelSize.Width * scale)),
                Math.Max(1, (int)(bitmap.PixelSize.Height * scale))));
        }
    }

    private static void ComputeAll(Document document)
    {
        foreach (var shape in document.Layers.Where(layer => layer.IsVisible).SelectMany(layer => layer.Shapes))
        {
            Compute(shape);
        }
    }

    // Children first, so that a shape that is made of live shapes finds their results.
    private static void Compute(Shape shape)
    {
        if (shape is not GroupShape { IsVisible: true } group)
        {
            return;
        }

        foreach (var child in group.Children)
        {
            Compute(child);
        }

        if (group.IsLive)
        {
            LiveShapeGeometry.ComputeNow(group);
        }
        else if (group.Generator is not null)
        {
            GeneratorCopies.Complete(group);
        }
        else if (group.Mirror is not null)
        {
            MirrorGeometry.Complete(group);
        }
    }

    // Drawing needs the UI thread, encoding does not.
    private async Task<byte[]> EncodeAsync(Document document, ExportOptions options, CancellationToken cancellation)
    {
        var pixels = Draw(document, options);
        try
        {
            return await Task.Run(
                () =>
                {
                    var format = options.Format switch
                    {
                        ExportFormat.Jpeg => SKEncodedImageFormat.Jpeg,
                        ExportFormat.Webp => SKEncodedImageFormat.Webp,
                        _ => SKEncodedImageFormat.Png,
                    };
                    using var data = pixels.Encode(format, Math.Clamp(options.Quality, 1, 100))
                        ?? throw new InvalidOperationException("The picture could not be encoded.");
                    return data.ToArray();
                },
                cancellation);
        }
        finally
        {
            pixels.Dispose();
        }
    }

    private static SketchParts SketchesOf(ExportOptions options) => options.IncludeSketches ? SketchParts.Drawing : SketchParts.None;

    private SKBitmap Draw(Document document, ExportOptions options)
    {
        var width = options.Width;
        var height = options.Height;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        var zoomPercent = width / document.ArtboardWidth * 100;
        var shapes = CanvasScene.Build(document, zoomPercent, 0, 0, measurer: _measurer, sketches: SketchesOf(options));
        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
        using (var context = bitmap.CreateDrawingContext())
        {
            var area = new Rect(0, 0, width, height);
            if (!options.Transparent || !options.Format.HasTransparency())
            {
                context.FillRectangle(Brushes.White, area);
            }

            DocumentCanvasControl.PaintPicture(context, shapes, area);
        }

        var color = bitmap.Format == PixelFormat.Rgba8888 ? SKColorType.Rgba8888 : SKColorType.Bgra8888;
        var pixels = new SKBitmap();
        if (!pixels.TryAllocPixels(new SKImageInfo(width, height, color, SKAlphaType.Premul)))
        {
            pixels.Dispose();
            throw new InvalidOperationException("There is not enough memory for the picture.");
        }

        bitmap.CopyPixels(new PixelRect(0, 0, width, height), pixels.GetPixels(), pixels.ByteCount, pixels.RowBytes);
        return pixels;
    }

    private async Task<byte[]> DrawPdfAsync(Document document, bool transparent, SketchParts sketches)
    {
        var width = document.ArtboardWidth;
        var height = document.ArtboardHeight;
        var picture = new PictureControl(CanvasScene.Build(document, 100, 0, 0, measurer: _measurer, sketches: sketches), new Size(width, height), PointsPerUnit, PdfMaskDpi / 96, transparent)
        {
            Width = width,
            Height = height,
        };
        picture.Measure(new Size(width, height));
        picture.Arrange(new Rect(0, 0, width, height));

        using var stream = new MemoryStream();
        using (var pdf = SKDocument.CreatePdf(stream))
        {
            var canvas = pdf.BeginPage((float)(width * PointsPerUnit), (float)(height * PointsPerUnit));
            await DrawingContextHelper.RenderAsync(canvas, picture, new Rect(0, 0, width, height), new Vector(96, 96));
            pdf.EndPage();
            pdf.Close();
        }

        return stream.ToArray();
    }
}
