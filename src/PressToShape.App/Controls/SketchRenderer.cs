using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using PressToShape.App.Workspace;
using PressToShape.Core.Sketching;
using SkiaSharp;

namespace PressToShape.App.Controls;

/// <summary>Draws the pixels of a sketch layer, on the canvas and in exported pictures.</summary>
internal static class SketchRenderer
{
    private static readonly ConditionalWeakTable<SketchPicture, SKImage> Floating = [];

    public static void Draw(DrawingContext context, ScreenSketch sketch, SketchImages? images = null) => context.Custom(new Operation(sketch, images));

    /// <summary>Draws the tiles that reach the canvas, cut to the artboard. Without <paramref name="images"/> no tile image is kept.</summary>
    public static void Paint(SKCanvas canvas, ScreenSketch sketch, double opacity, SketchImages? images = null)
    {
        using var paint = new SKPaint { Color = SKColors.White.WithAlpha((byte)Math.Round(Math.Clamp(opacity, 0, 1) * 255)) };

        // Without smoothed edges, neighboring tiles meet without a seam.
        paint.IsAntialias = false;
        var sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
        var side = SketchTile.Size * sketch.Scale;

        canvas.Save();
        canvas.ClipRect(SKRect.Create((float)sketch.PageX, (float)sketch.PageY, (float)sketch.PageWidth, (float)sketch.PageHeight));
        foreach (var (position, tile) in sketch.Raster.Tiles)
        {
            var box = new SKRect(
                (float)(sketch.X + position.X * side),
                (float)(sketch.Y + position.Y * side),
                (float)(sketch.X + (position.X + 1) * side),
                (float)(sketch.Y + (position.Y + 1) * side));
            if (canvas.QuickReject(box))
            {
                continue;
            }

            if (images is null)
            {
                using var image = ImageOf(tile);
                canvas.DrawImage(image, box, sampling, paint);
            }
            else
            {
                images.Draw(canvas, tile, box, sampling, paint);
            }
        }

        canvas.Restore();

        // Not cut to the artboard, so that all of it can be seen while it is placed.
        if (sketch.Floating is { } floating)
        {
            var box = BoxOf(floating);
            var turn = SKMatrix.CreateRotationDegrees((float)floating.Rotation, box.MidX, box.MidY);
            canvas.Save();
            canvas.Concat(in turn);
            canvas.DrawImage(Floating.GetValue(floating.Picture, ImageOf), box, sampling, paint);
            canvas.Restore();
        }
    }

    private static SKRect BoxOf(ScreenFloating floating) =>
        SKRect.Create((float)floating.X, (float)floating.Y, (float)floating.Width, (float)floating.Height);

    // All the pixels of the drawing: the artboard and what floats beside it.
    private static Rect BoundsOf(ScreenSketch sketch)
    {
        var page = new Rect(sketch.PageX, sketch.PageY, sketch.PageWidth, sketch.PageHeight);
        if (sketch.Floating is not { } floating)
        {
            return page;
        }

        var box = BoxOf(floating);
        var turned = SKMatrix.CreateRotationDegrees((float)floating.Rotation, box.MidX, box.MidY).MapRect(box);
        return page.Union(new Rect(turned.Left, turned.Top, turned.Width, turned.Height));
    }

    private static SKImage ImageOf(SketchPicture picture) =>
        SKImage.FromPixelCopy(new SKImageInfo(picture.Width, picture.Height, SKColorType.Rgba8888, SKAlphaType.Premul), picture.Pixels);

    internal static SKImage ImageOf(SketchTile tile) =>
        SKImage.FromPixelCopy(new SKImageInfo(SketchTile.Size, SketchTile.Size, SKColorType.Rgba8888, SKAlphaType.Premul), tile.Pixels);

    private sealed class Operation(ScreenSketch sketch, SketchImages? images) : ICustomDrawOperation
    {
        public Rect Bounds { get; } = BoundsOf(sketch);

        public bool HitTest(Point p) => false;

        public bool Equals(ICustomDrawOperation? other) => false;

        public void Dispose()
        {
        }

        public void Render(ImmediateDrawingContext context)
        {
            if (context.TryGetFeature<ISkiaSharpApiLeaseFeature>() is not { } feature)
            {
                return;
            }

            using var lease = feature.Lease();
            Paint(lease.SkCanvas, sketch, lease.CurrentOpacity, images);
        }
    }
}
