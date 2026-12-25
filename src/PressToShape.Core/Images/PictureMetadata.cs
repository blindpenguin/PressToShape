using System;
using System.Buffers.Binary;
using System.IO;

namespace PressToShape.Core.Images;

/// <summary>
/// Reads the header of PNG, JPEG and WebP files and removes what describes the picture without being part of it, such as the location and
/// the camera. Nothing is decoded or compressed again. The content is untrusted: no length in it is believed before it is checked.
/// </summary>
/// <remarks>
/// Removing works with a list of what stays: the parts a decoder needs for the pixels and the color profile. Everything else is left out,
/// and so is anything after the end of the picture, where phones put further pictures and videos.
/// </remarks>
public static partial class PictureMetadata
{
    /// <summary>The header, or <c>null</c> if the content is not a whole enough PNG, JPEG or WebP file.</summary>
    public static PictureHeader? Read(ReadOnlySpan<byte> bytes) => Walk(bytes, null);

    /// <summary>The same picture file without descriptive data, or <c>null</c> if <see cref="Read"/> would give <c>null</c>.</summary>
    public static byte[]? Strip(ReadOnlySpan<byte> bytes)
    {
        using var output = new MemoryStream(bytes.Length);
        return Walk(bytes, output) is null ? null : output.ToArray();
    }

    // Reading and removing walk the same structure. With an output the parts that stay are written to it.
    private static PictureHeader? Walk(ReadOnlySpan<byte> bytes, MemoryStream? output)
    {
        if (bytes.StartsWith(PngSignature))
        {
            return WalkPng(bytes, output);
        }

        if (bytes is [0xFF, 0xD8, 0xFF, ..])
        {
            return WalkJpeg(bytes, output);
        }

        return bytes.Length >= 12 && bytes.StartsWith("RIFF"u8) && bytes[8..12].SequenceEqual("WEBP"u8) ? WalkWebp(bytes, output) : null;
    }

    private static PictureHeader? Header(PictureFormat format, int width, int height, int orientation) =>
        width > 0 && height > 0 ? new PictureHeader(format, width, height, orientation) : null;

    // The orientation tag of the first directory of an EXIF block (a TIFF file). 1 when there is none or the block is damaged.
    private static int ExifOrientation(ReadOnlySpan<byte> tiff)
    {
        if (tiff.Length < 8)
        {
            return 1;
        }

        var little = tiff[0] == (byte)'I';
        var directory = U32(tiff[4..], little);
        if (directory > (uint)tiff.Length - 2)
        {
            return 1;
        }

        var at = (int)directory;
        var count = U16(tiff[at..], little);
        for (var entry = at + 2; count > 0 && entry + 12 <= tiff.Length; count--, entry += 12)
        {
            if (U16(tiff[entry..], little) == 0x0112)
            {
                var value = U16(tiff[(entry + 8)..], little);
                return value is >= 1 and <= 8 ? value : 1;
            }
        }

        return 1;

        static ushort U16(ReadOnlySpan<byte> from, bool little) =>
            little ? BinaryPrimitives.ReadUInt16LittleEndian(from) : BinaryPrimitives.ReadUInt16BigEndian(from);

        static uint U32(ReadOnlySpan<byte> from, bool little) =>
            little ? BinaryPrimitives.ReadUInt32LittleEndian(from) : BinaryPrimitives.ReadUInt32BigEndian(from);
    }
}
