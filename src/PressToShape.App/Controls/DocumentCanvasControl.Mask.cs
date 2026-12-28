using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

// Mask groups. Content and mask are drawn into bitmaps of their own, the mask becomes an alpha channel and cuts the content.
internal sealed partial class DocumentCanvasControl
{
    // Whether a mask group that cannot be composed, or a picture that cannot be decoded, is an error. On the canvas it is left out.
    private bool _failsOnError;

    private const int MaxMaskSide = 8192;

    private double? _maskScaling;

    /// <summary>
    /// Draws the shapes of a scene, and nothing of the editor, into a context whose pixels are the screen pixels of the scene. Unlike the
    /// canvas it throws if something cannot be drawn.
    /// </summary>
    public static void PaintPicture(DrawingContext context, IReadOnlyList<ScreenShape> shapes, Rect area, double maskScaling = 1) =>
        new DocumentCanvasControl { _failsOnError = true, _maskScaling = maskScaling, _sketchImages = null }.DrawShapes(context, shapes, area, dim: 1);

    // The part of a mask group that is inside the visible rectangle is composed at the resolution of the screen. A failure leaves the group
    // out, so that the rest of the drawing stays usable.
    private void DrawMasked(DrawingContext context, ScreenMask masked, Rect visible, double dim)
    {
        var area = new Rect(masked.X, masked.Y, masked.Width, masked.Height).Intersect(visible);
        if (!(area.Width > 0) || !(area.Height > 0))
        {
            return;
        }

        // Whole device pixels, so that the bitmap is not resampled when it is drawn.
        // A picture that is not on a screen has its own resolution, lowered where the bitmap would get too large.
        var scaling = _maskScaling is { } wanted
            ? Math.Min(wanted, (MaxMaskSide - 1) / Math.Max(area.Width, area.Height))
            : TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        var left = Math.Floor(area.X * scaling);
        var top = Math.Floor(area.Y * scaling);
        var size = new PixelSize((int)Math.Ceiling(area.Right * scaling - left), (int)Math.Ceiling(area.Bottom * scaling - top));
        var target = new Rect(left / scaling, top / scaling, size.Width / scaling, size.Height / scaling);

        try
        {
            using var content = Offscreen(masked.Content, size, scaling, target, dim);
            if (masked.Mask is { } shapes)
            {
                using var paint = Offscreen(shapes, size, scaling, target, dim);
                using var alpha = AlphaOf(paint, masked);
                using var cut = content.CreateDrawingContext(clear: false);
                using (cut.PushRenderOptions(new RenderOptions { BitmapBlendingMode = BitmapBlendingMode.DestinationIn }))
                {
                    cut.DrawImage(alpha, new Rect(alpha.PixelSize.ToSize(1)), new Rect(target.Size));
                }
            }

            // The source rectangle of an image is in pixels, the destination in layout units. They differ unless the scaling is 1.
            context.DrawImage(content, new Rect(content.PixelSize.ToSize(1)), target);
        }
        catch (Exception ex) when (!_failsOnError)
        {
            // The graphics backends report a failed bitmap with exceptions of several types.
            Trace.TraceWarning("Could not draw a mask group of {0} x {1} pixels: {2}", size.Width, size.Height, ex.Message);
        }
    }

    private RenderTargetBitmap Offscreen(IReadOnlyList<ScreenShape> shapes, PixelSize size, double scaling, Rect target, double dim)
    {
        var bitmap = new RenderTargetBitmap(size, new Vector(96 * scaling, 96 * scaling));
        using var context = bitmap.CreateDrawingContext();
        using (context.PushRenderOptions(new RenderOptions { RequiresFullOpacityHandling = true }))
        using (context.PushTransform(Matrix.CreateTranslation(-target.X, -target.Y)))
        {
            DrawShapes(context, shapes, target, dim);
        }

        return bitmap;
    }

    private static WriteableBitmap AlphaOf(RenderTargetBitmap paint, ScreenMask masked)
    {
        var size = paint.PixelSize;
        var stride = size.Width * 4;
        var pixels = new byte[stride * size.Height];
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            paint.CopyPixels(new PixelRect(size), pinned.AddrOfPinnedObject(), pixels.Length, stride);
        }
        finally
        {
            pinned.Free();
        }

        var isRgba = paint.Format == PixelFormat.Rgba8888;
        MaskPixels.ToAlpha(pixels, masked.Type, masked.Invert, isRgba);

        var bitmap = new WriteableBitmap(size, paint.Dpi, isRgba ? PixelFormat.Rgba8888 : PixelFormat.Bgra8888, AlphaFormat.Premul);
        using var frame = bitmap.Lock();
        for (var row = 0; row < size.Height; row++)
        {
            Marshal.Copy(pixels, row * stride, frame.Address + row * frame.RowBytes, stride);
        }

        return bitmap;
    }
}
