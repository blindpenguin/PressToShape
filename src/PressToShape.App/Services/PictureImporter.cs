using System.Diagnostics.CodeAnalysis;
using System;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.Core.Images;
using SkiaSharp;

namespace PressToShape.App.Services;

/// <summary>
/// Imports pictures with SkiaSharp. A file that is upright and small enough keeps its bytes, only without its descriptive data, so it loses
/// no quality. Another one is decoded, turned, scaled and encoded again in its own format.
/// </summary>
internal sealed class PictureImporter : IPictureImporter
{
    /// <summary>The largest file that is looked at, in bytes.</summary>
    public const int MaxFileBytes = 100 * 1024 * 1024;

    /// <summary>The largest width or height of a picture that is decoded to be scaled down.</summary>
    public const int MaxSourceSide = 16384;

    private const int Quality = 92;

    public Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        return Task.Run(() => Import(file), cancellation);
    }

    private static PictureImportResult Import(byte[] file)
    {
        if (file.Length > MaxFileBytes)
        {
            return PictureImportResult.Failure(PictureImportError.TooLarge);
        }

        if (PictureMetadata.Read(file) is not { } header)
        {
            return PictureImportResult.Failure(PictureImportError.Unsupported);
        }

        if (header.Width > MaxSourceSide || header.Height > MaxSourceSide)
        {
            return PictureImportResult.Failure(PictureImportError.TooLarge);
        }

        try
        {
            using var data = SKData.CreateCopy(file);
            using var codec = SKCodec.Create(data);
            if (codec is null)
            {
                return PictureImportResult.Failure(PictureImportError.Damaged);
            }

            using var decoded = Decode(codec, out var error);
            if (decoded is null)
            {
                return PictureImportResult.Failure(error);
            }

            var keepsBytes = header.Orientation == 1 && header.Width <= PictureData.MaxSide && header.Height <= PictureData.MaxSide;
            var bytes = keepsBytes ? PictureMetadata.Strip(file) : Encode(decoded, header);
            return bytes is not null && PictureData.TryCreate(bytes) is { } picture
                ? PictureImportResult.Success(picture)
                : PictureImportResult.Failure(PictureImportError.Damaged);
        }
        catch (OutOfMemoryException)
        {
            return PictureImportResult.Failure(PictureImportError.TooLarge);
        }
    }

    // A JPEG can be decoded at a fraction of its size, which saves most of the memory of a large photo.
    private static SKBitmap? Decode(SKCodec codec, out PictureImportError error)
    {
        var full = codec.Info;
        var scale = Math.Min(1f, (float)PictureData.MaxSide / Math.Max(full.Width, full.Height));
        var size = scale < 1 ? codec.GetScaledDimensions(scale) : full.Size;
        if (Math.Max(size.Width, size.Height) < Math.Min(PictureData.MaxSide, Math.Max(full.Width, full.Height)))
        {
            size = full.Size;
        }

        var info = new SKImageInfo(size.Width, size.Height, SKColorType.Rgba8888, SKAlphaType.Premul, full.ColorSpace);
        var bitmap = new SKBitmap();
        if (!bitmap.TryAllocPixels(info))
        {
            bitmap.Dispose();
            error = PictureImportError.TooLarge;
            return null;
        }

        if (codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success)
        {
            bitmap.Dispose();
            error = PictureImportError.Damaged;
            return null;
        }

        error = default;
        return bitmap;
    }

    [SuppressMessage("Usage", "CA2201:Do not raise reserved exception types", Justification = "Skia returns null when it cannot allocate; the importer handles that as out of memory.")]
    private static byte[]? Encode(SKBitmap decoded, PictureHeader header)
    {
        var scale = Math.Min(1.0, (double)PictureData.MaxSide / Math.Max(decoded.Width, decoded.Height));
        var width = Math.Max(1, (int)Math.Round(decoded.Width * scale));
        var height = Math.Max(1, (int)Math.Round(decoded.Height * scale));

        using var scaled = width == decoded.Width && height == decoded.Height
            ? null
            : decoded.Resize(decoded.Info.WithSize(width, height), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear))
                ?? throw new OutOfMemoryException();
        using var upright = Upright(scaled ?? decoded, header.Orientation);

        var format = header.Format switch
        {
            PictureFormat.Jpeg => SKEncodedImageFormat.Jpeg,
            PictureFormat.Webp => SKEncodedImageFormat.Webp,
            _ => SKEncodedImageFormat.Png,
        };
        using var encoded = (upright ?? scaled ?? decoded).Encode(format, Quality);
        return encoded is null ? null : PictureMetadata.Strip(encoded.ToArray());
    }

    // The picture turned as its EXIF orientation says, or null if it is upright already.
    [SuppressMessage("Usage", "CA2201:Do not raise reserved exception types", Justification = "Skia returns null when it cannot allocate; the importer handles that as out of memory.")]
    private static SKBitmap? Upright(SKBitmap source, int orientation)
    {
        float width = source.Width;
        float height = source.Height;

        // Where a point (x, y) of the source goes: across = a x + b y + c, down = d x + e y + f.
        SKMatrix? matrix = orientation switch
        {
            2 => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1),
            3 => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1),
            4 => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1),
            5 => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            6 => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1),
            7 => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1),
            8 => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1),
            _ => null,
        };
        if (matrix is not { } turn)
        {
            return null;
        }

        var onItsSide = orientation >= 5;
        var turned = new SKBitmap();
        if (!turned.TryAllocPixels(source.Info.WithSize(onItsSide ? source.Height : source.Width, onItsSide ? source.Width : source.Height)))
        {
            turned.Dispose();
            throw new OutOfMemoryException();
        }

        using var canvas = new SKCanvas(turned);
        canvas.Clear(SKColors.Transparent);
        canvas.SetMatrix(turn);
        using var image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
        canvas.Flush();
        return turned;
    }
}
