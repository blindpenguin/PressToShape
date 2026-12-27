using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using PressToShape.Core.Images;

namespace PressToShape.Core.IO;

// The ZIP container: the JSON of the drawing and each picture as a file of its own. Entry names are only compared with the expected ones
// and never become paths. The sizes an archive declares are not trusted: what is unpacked is counted.
public static partial class ProjectFile
{
    private const string DrawingEntry = "drawing.json";
    private const string PictureFolder = "pictures/";
    private const int MaxEntries = 40_000;

    // Every entry has the same time, so that the same drawing gives the same bytes.
    private static readonly DateTimeOffset EntryTime = new(1980, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static readonly PictureFormat[] PictureFormats = [PictureFormat.Png, PictureFormat.Jpeg, PictureFormat.Webp];

    private static bool IsContainer(ReadOnlySpan<byte> content) => content.StartsWith("PK"u8);

    private static string EntryOf(string id, PictureFormat format) => PictureFolder + id + format switch
    {
        PictureFormat.Png => ".png",
        PictureFormat.Jpeg => ".jpg",
        _ => ".webp",
    };

    private static byte[] Pack(byte[] drawing, IReadOnlyList<PictureData> pictures, IReadOnlyList<(string Name, byte[] Content)> tiles)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(archive, DrawingEntry, drawing, CompressionLevel.Optimal);
            foreach (var picture in pictures.Where(picture => !picture.IsMissing))
            {
                // A picture file is compressed already.
                Add(archive, EntryOf(picture.Hash, picture.Format), picture.Bytes.AsSpan(), CompressionLevel.NoCompression);
            }

            foreach (var (name, content) in tiles)
            {
                // Deflated already.
                Add(archive, name, content, CompressionLevel.NoCompression);
            }
        }

        return stream.ToArray();

        static void Add(ZipArchive archive, string name, ReadOnlySpan<byte> content, CompressionLevel level)
        {
            var entry = archive.CreateEntry(name, level);
            entry.LastWriteTime = EntryTime;
            using var target = entry.Open();
            target.Write(content);
        }
    }

    private static ProjectFileResult ReadContainer(ReadOnlyMemory<byte> content)
    {
        try
        {
            using var stream = StreamOf(content);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
            if (archive.Entries.Count > MaxEntries)
            {
                return ProjectFileResult.Failure(ProjectFileError.TooLarge, $"The archive has more than {MaxEntries} entries.");
            }

            var remaining = MaxUnpackedBytes;
            if (archive.GetEntry(DrawingEntry) is not { } drawing)
            {
                return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "The archive has no drawing.");
            }

            if (Unpack(drawing, ref remaining) is not { } json)
            {
                return TooLargeUnpacked();
            }

            if (!TryParse(json, out var file, out var failure))
            {
                return failure!;
            }

            if (file!.Version < FirstContainerVersion)
            {
                return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "The version does not fit a container.");
            }

            var pictures = new Dictionary<string, PictureData>(StringComparer.Ordinal);
            foreach (var id in (file.Images ?? []).Select(image => image?.Id))
            {
                if (id is null)
                {
                    return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "A picture misses its id.");
                }

                if (pictures.ContainsKey(id))
                {
                    continue;
                }

                // A lost or damaged picture is no reason to refuse the drawing: its images show a placeholder.
                var picture = PictureData.Missing(id);
                var entry = PictureFormats.Select(format => archive.GetEntry(EntryOf(id, format))).FirstOrDefault(found => found is not null);
                if (entry is not null)
                {
                    try
                    {
                        if (Unpack(entry, ref remaining) is not { } bytes)
                        {
                            return TooLargeUnpacked();
                        }

                        if (PictureData.TryCreate(bytes) is { } read && read.Hash == id)
                        {
                            picture = read;
                        }
                    }
                    catch (InvalidDataException)
                    {
                        // The entry cannot be unpacked.
                    }
                }

                pictures[id] = picture;
            }

            if (ReadTiles(archive, file) is not { } tiles)
            {
                return ProjectFileResult.Failure(ProjectFileError.TooLarge, $"The sketches unpack to more than {MaxSketchBytes} bytes.");
            }

            return TryBuild(file, pictures, tiles);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or NotSupportedException or ArgumentException)
        {
            return ProjectFileResult.Failure(ProjectFileError.NotProjectFile, "The archive cannot be read: " + ex.Message);
        }

        static ProjectFileResult TooLargeUnpacked() =>
            ProjectFileResult.Failure(ProjectFileError.TooLarge, $"The content unpacks to more than {MaxUnpackedBytes} bytes.");
    }

    private static MemoryStream StreamOf(ReadOnlyMemory<byte> content) =>
        MemoryMarshal.TryGetArray(content, out var segment)
            ? new MemoryStream(segment.Array!, segment.Offset, segment.Count, writable: false)
            : new MemoryStream(content.ToArray(), writable: false);

    // Null when the entry holds more than what is left.
    private static byte[]? Unpack(ZipArchiveEntry entry, ref long remaining)
    {
        using var source = entry.Open();
        using var target = new MemoryStream();
        var buffer = new byte[81920];
        int read;
        while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            if (read > remaining)
            {
                return null;
            }

            remaining -= read;
            target.Write(buffer, 0, read);
        }

        return target.ToArray();
    }
}
