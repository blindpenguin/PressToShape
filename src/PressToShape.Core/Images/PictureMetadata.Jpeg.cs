using System;
using System.Buffers.Binary;
using System.IO;

namespace PressToShape.Core.Images;

public static partial class PictureMetadata
{
    private const byte StartOfScan = 0xDA;
    private const byte EndOfImage = 0xD9;

    // A segment is FF, a marker and, for most markers, a length that counts itself. After a start of scan follows the compressed data,
    // which ends at the next marker.
    private static PictureHeader? WalkJpeg(ReadOnlySpan<byte> bytes, MemoryStream? output)
    {
        output?.Write(bytes[..2]);
        int width = 0, height = 0, orientation = 1;
        var hasPixels = false;
        var at = 2;
        while (at + 2 <= bytes.Length)
        {
            if (bytes[at] != 0xFF)
            {
                return null;
            }

            var marker = bytes[at + 1];
            if (marker == 0xFF)
            {
                at++;
                continue;
            }

            if (marker == EndOfImage)
            {
                break;
            }

            // Markers without a length.
            if (marker is 0x01 or (>= 0xD0 and <= 0xD7))
            {
                output?.Write(bytes.Slice(at, 2));
                at += 2;
                continue;
            }

            if (at + 4 > bytes.Length)
            {
                return null;
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(bytes[(at + 2)..]);
            if (length < 2 || length > bytes.Length - at - 2)
            {
                return null;
            }

            var segment = bytes.Slice(at, length + 2);
            var data = segment[4..];
            at += segment.Length;

            // The start of a frame, which holds the size. C4, C8 and CC in that range are other things.
            if (marker is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC))
            {
                if (data.Length < 5)
                {
                    return null;
                }

                height = BinaryPrimitives.ReadUInt16BigEndian(data[1..]);
                width = BinaryPrimitives.ReadUInt16BigEndian(data[3..]);
            }

            if (marker == 0xE1 && data.StartsWith("Exif\0\0"u8))
            {
                orientation = ExifOrientation(data[6..]);
            }

            if (IsNeededJpegSegment(marker, data))
            {
                output?.Write(segment);
            }

            if (marker == StartOfScan)
            {
                hasPixels = true;
                var end = EndOfScanData(bytes, at);
                output?.Write(bytes[at..end]);
                at = end;
            }
        }

        if (!hasPixels)
        {
            return null;
        }

        output?.Write([0xFF, EndOfImage]);
        return Header(PictureFormat.Jpeg, width, height, orientation);
    }

    // Application segments and comments are left out, except the JFIF header, the color profile and the Adobe color transform.
    private static bool IsNeededJpegSegment(byte marker, ReadOnlySpan<byte> data) => marker switch
    {
        0xE0 => data.StartsWith("JFIF\0"u8),
        0xE2 => data.StartsWith("ICC_PROFILE\0"u8),
        0xEE => data.StartsWith("Adobe"u8),
        (>= 0xE0 and <= 0xEF) or 0xFE => false,
        _ => true,
    };

    // In compressed data FF 00 is a byte of the data and FF D0 to D7 are restart marks. Any other marker ends it.
    private static int EndOfScanData(ReadOnlySpan<byte> bytes, int at)
    {
        while (at + 1 < bytes.Length)
        {
            var next = bytes[at..].IndexOf((byte)0xFF);
            if (next < 0 || at + next + 1 >= bytes.Length)
            {
                break;
            }

            at += next;
            if (bytes[at + 1] is not (0x00 or 0xFF or (>= 0xD0 and <= 0xD7)))
            {
                return at;
            }

            at += bytes[at + 1] == 0xFF ? 1 : 2;
        }

        return bytes.Length;
    }
}
