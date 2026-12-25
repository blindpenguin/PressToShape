using System;
using System.Buffers.Binary;
using System.IO;

namespace PressToShape.Core.Images;

public static partial class PictureMetadata
{
    // The flags of the extended header that announce EXIF and XMP data.
    private const byte WebpMetadataFlags = 0x08 | 0x04;

    // A RIFF file: chunks of a type, a length and the data, padded to an even size.
    private static PictureHeader? WalkWebp(ReadOnlySpan<byte> bytes, MemoryStream? output)
    {
        output?.Write(bytes[..12]);
        int width = 0, height = 0, orientation = 1;
        var hasPixels = false;
        var declared = BinaryPrimitives.ReadUInt32LittleEndian(bytes[4..]);
        if (declared < 4 || declared > (uint)bytes.Length - 8)
        {
            return null;
        }

        var file = bytes[..((int)declared + 8)];
        for (var at = 12; at + 8 <= file.Length;)
        {
            var type = file.Slice(at, 4);
            var length = BinaryPrimitives.ReadUInt32LittleEndian(file[(at + 4)..]);
            if (length > (uint)(file.Length - at - 8))
            {
                return null;
            }

            var data = file.Slice(at + 8, (int)length);
            var padded = Math.Min((int)length + ((int)length & 1), file.Length - at - 8);

            if (type.SequenceEqual("VP8X"u8))
            {
                if (data.Length < 10)
                {
                    return null;
                }

                width = 1 + (data[4] | (data[5] << 8) | (data[6] << 16));
                height = 1 + (data[7] | (data[8] << 8) | (data[9] << 16));
            }
            else if (type.SequenceEqual("VP8 "u8))
            {
                if (data.Length < 10 || !data[3..6].SequenceEqual<byte>([0x9D, 0x01, 0x2A]))
                {
                    return null;
                }

                hasPixels = true;
                if (width == 0)
                {
                    width = BinaryPrimitives.ReadUInt16LittleEndian(data[6..]) & 0x3FFF;
                    height = BinaryPrimitives.ReadUInt16LittleEndian(data[8..]) & 0x3FFF;
                }
            }
            else if (type.SequenceEqual("VP8L"u8))
            {
                if (data.Length < 5 || data[0] != 0x2F)
                {
                    return null;
                }

                hasPixels = true;
                if (width == 0)
                {
                    var bits = BinaryPrimitives.ReadUInt32LittleEndian(data[1..]);
                    width = 1 + (int)(bits & 0x3FFF);
                    height = 1 + (int)((bits >> 14) & 0x3FFF);
                }
            }
            else if (type.SequenceEqual("ANMF"u8))
            {
                hasPixels = true;
            }
            else if (type.SequenceEqual("EXIF"u8))
            {
                orientation = ExifOrientation(data.StartsWith("Exif\0\0"u8) ? data[6..] : data);
            }

            if (output is not null && IsNeededWebpChunk(type))
            {
                output.Write(file.Slice(at, 8));
                if (type.SequenceEqual("VP8X"u8))
                {
                    output.WriteByte((byte)(data[0] & ~WebpMetadataFlags));
                    output.Write(data[1..]);
                }
                else
                {
                    output.Write(data);
                }

                if ((length & 1) == 1)
                {
                    output.WriteByte(0);
                }
            }

            at += 8 + padded;
        }

        if (output is not null)
        {
            var size = new byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(size, (uint)(output.Length - 8));
            output.Position = 4;
            output.Write(size);
            output.Position = output.Length;
        }

        return hasPixels ? Header(PictureFormat.Webp, width, height, orientation) : null;
    }

    private static bool IsNeededWebpChunk(ReadOnlySpan<byte> type) =>
        type.SequenceEqual("VP8X"u8) || type.SequenceEqual("VP8 "u8) || type.SequenceEqual("VP8L"u8) || type.SequenceEqual("ALPH"u8)
        || type.SequenceEqual("ICCP"u8) || type.SequenceEqual("ANIM"u8) || type.SequenceEqual("ANMF"u8);
}
