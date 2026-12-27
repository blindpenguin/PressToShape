using System;
using PressToShape.Core.Images;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>
/// Pixels that are not on a raster: red, green, blue and alpha row by row, the colors multiplied by the alpha. Immutable.
/// </summary>
public sealed class SketchPicture
{
    private readonly byte[] _pixels;

    /// <summary>Creates a picture with a copy of these pixels.</summary>
    /// <exception cref="ArgumentException">The number of bytes does not fit the size.</exception>
    public SketchPicture(int width, int height, ReadOnlySpan<byte> pixels)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        if (pixels.Length != (long)width * height * 4)
        {
            throw new ArgumentException("A picture has four bytes for each pixel.", nameof(pixels));
        }

        Width = width;
        Height = height;
        _pixels = pixels.ToArray();
    }

    /// <summary>The pixels of a stored picture, or null if it cannot be decoded.</summary>
    public static SketchPicture? TryDecode(PictureData picture)
    {
        ArgumentNullException.ThrowIfNull(picture);

        using var data = SKData.CreateCopy(picture.Bytes.AsSpan());
        using var codec = SKCodec.Create(data);
        if (codec is null)
        {
            return null;
        }

        var info = new SKImageInfo(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var bitmap = new SKBitmap(info);
        return codec.GetPixels(info, bitmap.GetPixels()) == SKCodecResult.Success
            ? new SketchPicture(info.Width, info.Height, bitmap.GetPixelSpan())
            : null;
    }

    public int Width { get; }

    public int Height { get; }

    public ReadOnlySpan<byte> Pixels => _pixels;
}
