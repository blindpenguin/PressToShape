using System;
using System.Buffers.Binary;
using System.IO;

namespace PressToShape.Core.Images;

public static partial class PictureMetadata
{
    private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    // A chunk is a length, a type of four letters, the data and a check value.
    private static PictureHeader? WalkPng(ReadOnlySpan<byte> bytes, MemoryStream? output)
    {
        output?.Write(PngSignature);
        int width = 0, height = 0, orientation = 1;
        var hasPixels = false;
        for (var at = PngSignature.Length; at + 12 <= bytes.Length;)
        {
            var length = BinaryPrimitives.ReadUInt32BigEndian(bytes[at..]);
            if (length > (uint)(bytes.Length - at - 12))
            {
                return null;
            }

            var chunk = bytes.Slice(at, (int)length + 12);
            var type = chunk.Slice(4, 4);
            var data = chunk[8..^4];
            if (at == PngSignature.Length)
            {
                if (!type.SequenceEqual("IHDR"u8) || data.Length != 13)
                {
                    return null;
                }

                width = BinaryPrimitives.ReadInt32BigEndian(data);
                height = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
            }

            hasPixels |= type.SequenceEqual("IDAT"u8);
            if (type.SequenceEqual("eXIf"u8))
            {
                orientation = ExifOrientation(data);
            }
            else if (IsNeededPngChunk(type))
            {
                output?.Write(chunk);
            }

            if (type.SequenceEqual("IEND"u8))
            {
                break;
            }

            at += chunk.Length;
        }

        return hasPixels ? Header(PictureFormat.Png, width, height, orientation) : null;
    }

    private static bool IsNeededPngChunk(ReadOnlySpan<byte> type) =>
        type.SequenceEqual("IHDR"u8) || type.SequenceEqual("PLTE"u8) || type.SequenceEqual("IDAT"u8) || type.SequenceEqual("IEND"u8)
        || type.SequenceEqual("tRNS"u8) || type.SequenceEqual("gAMA"u8) || type.SequenceEqual("cHRM"u8) || type.SequenceEqual("sRGB"u8)
        || type.SequenceEqual("iCCP"u8) || type.SequenceEqual("sBIT"u8) || type.SequenceEqual("cICP"u8);
}
