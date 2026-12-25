using System;
using System.Runtime.InteropServices;
using PressToShape.Core.Geometry;
using PressToShape.Core.Images;
using PressToShape.Core.Shapes;
using SkiaSharp;

namespace PressToShape.App.Services;

/// <summary>Reads the color of a picture as an image shows it.</summary>
internal static class PictureSampler
{
    // The last picture that was asked for, kept decoded: the eyedropper is often used on one picture several times. Only one, because a
    // decoded picture takes much memory. It is used from the UI thread only.
    private static PictureData? _picture;
    private static SKBitmap? _pixels;

    /// <summary>
    /// The color of the image at a point of the document, with crop, flip and rotation applied. <c>null</c> where the picture is fully
    /// transparent, and for a picture that cannot be decoded. A point outside the box takes the nearest pixel of the edge.
    /// </summary>
    public static Color? ColorAt(ImageShape image, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(image);
        if (!(image.Width > 0) || !(image.Height > 0) || image.Picture.IsMissing || Pixels(image.Picture) is not { } pixels)
        {
            return null;
        }

        var (dx, dy) = PointMath.Rotate(x - (image.X + image.Width / 2), y - (image.Y + image.Height / 2), -image.Rotation);
        var across = Math.Clamp(dx / image.Width + 0.5, 0, 1);
        var down = Math.Clamp(dy / image.Height + 0.5, 0, 1);
        if (image.IsFlipped)
        {
            across = 1 - across;
        }

        var column = Math.Clamp((int)((image.Crop.Left + across * image.Crop.Width) * pixels.Width), 0, pixels.Width - 1);
        var row = Math.Clamp((int)((image.Crop.Top + down * image.Crop.Height) * pixels.Height), 0, pixels.Height - 1);
        var color = pixels.GetPixel(column, row);
        return color.Alpha == 0 ? null : new Color(color.Red, color.Green, color.Blue, color.Alpha);
    }

    private static SKBitmap? Pixels(PictureData picture)
    {
        if (!ReferenceEquals(picture, _picture))
        {
            _pixels?.Dispose();
            _pixels = SKBitmap.Decode(ImmutableCollectionsMarshal.AsArray(picture.Bytes));
            _picture = picture;
        }

        return _pixels;
    }
}
