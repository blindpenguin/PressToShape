using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PressToShape.Core.IO;

namespace PressToShape.App.Services;

/// <summary>
/// The drawings as folders: <c>&lt;id&gt;/drawing.p2s</c> with the project file, <c>info.json</c> with the name and the times, and
/// <c>thumb.png</c>. Listing reads only the info files.
/// </summary>
internal sealed class LocalDrawingLibrary : IDrawingLibrary
{
    private const string DrawingFile = "drawing.p2s";
    private const string InfoFile = "info.json";
    private const string ThumbnailFile = "thumb.png";
    private const string MarkerFile = "reopening";
    private const string FormatName = "PressToShape.Drawing";
    private const int Version = 1;
    private const long MaxInfoBytes = 64 * 1024;
    private const long MaxThumbnailBytes = 4 * 1024 * 1024;

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly string _folder;
    private readonly TimeProvider _time;
    private readonly object _gate = new();

    public LocalDrawingLibrary(string folder, TimeProvider? time = null)
    {
        _folder = string.IsNullOrWhiteSpace(folder) ? throw new ArgumentException("A folder is required.", nameof(folder)) : folder;
        _time = time ?? TimeProvider.System;
    }

    /// <summary>The folder in the user's local application data: PressToShape/drawings.</summary>
    public static string DefaultFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify), "PressToShape", "drawings");

    public bool HasReopenMarker
    {
        get => File.Exists(Path.Combine(_folder, MarkerFile));
        set
        {
            lock (_gate)
            {
                var path = Path.Combine(_folder, MarkerFile);
                if (value)
                {
                    Directory.CreateDirectory(_folder);
                    File.WriteAllBytes(path, []);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }

    public IReadOnlyList<DrawingEntry> List()
    {
        lock (_gate)
        {
            var entries = new List<DrawingEntry>();
            if (!Directory.Exists(_folder))
            {
                return entries;
            }

            foreach (var folder in Directory.GetDirectories(_folder))
            {
                if (Guid.TryParseExact(Path.GetFileName(folder), "N", out var id) && Entry(id) is { } entry)
                {
                    entries.Add(entry);
                }
            }

            return entries;
        }
    }

    public byte[] Read(Guid id)
    {
        lock (_gate)
        {
            return ReadLimited(PathOf(id, DrawingFile), ProjectFile.MaxBytes);
        }
    }

    public Guid Create(string name, byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(bytes);

        lock (_gate)
        {
            var id = Guid.NewGuid();
            var created = false;
            try
            {
                LocalFileStore.WriteAllBytesAtomic(PathOf(id, DrawingFile), bytes);
                WriteInfo(id, new Info(FormatName, Version, name, _time.GetUtcNow(), null));
                created = true;
                return id;
            }
            finally
            {
                if (!created)
                {
                    TryDeleteFolder(id);
                }
            }
        }
    }

    public void Write(Guid id, byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);

        lock (_gate)
        {
            var info = ReadInfo(id);
            LocalFileStore.WriteAllBytesAtomic(PathOf(id, DrawingFile), bytes);
            WriteInfo(id, new Info(FormatName, Version, info?.Name, _time.GetUtcNow(), info?.ThumbnailAt));
        }
    }

    public void SetName(Guid id, string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        lock (_gate)
        {
            var info = ReadInfo(id);
            var changedAt = info?.ChangedAt ?? File.GetLastWriteTimeUtc(PathOf(id, DrawingFile));
            WriteInfo(id, new Info(FormatName, Version, name, changedAt, info?.ThumbnailAt));
        }
    }

    public Guid Duplicate(Guid id, string name) => Create(name, Read(id));

    public void Delete(Guid id)
    {
        lock (_gate)
        {
            var folder = FolderOf(id);
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }

    public byte[]? ReadThumbnail(Guid id)
    {
        lock (_gate)
        {
            var path = PathOf(id, ThumbnailFile);
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                return ReadLimited(path, MaxThumbnailBytes);
            }
            catch (InvalidDataException)
            {
                return null;
            }
        }
    }

    public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)
    {
        ArgumentNullException.ThrowIfNull(png);

        lock (_gate)
        {
            // A drawing that was deleted meanwhile does not come back.
            if (ReadInfo(id) is not { } info)
            {
                return;
            }

            LocalFileStore.WriteAllBytesAtomic(PathOf(id, ThumbnailFile), png);
            WriteInfo(id, info with { ThumbnailAt = changedAt });
        }
    }

    // Null for a folder with neither a drawing nor an info, which a cut-off create or delete leaves behind.
    private DrawingEntry? Entry(Guid id)
    {
        var drawing = new FileInfo(PathOf(id, DrawingFile));
        var info = ReadInfo(id);
        if (info is null && !drawing.Exists)
        {
            return null;
        }

        var changedAt = info?.ChangedAt ?? new DateTimeOffset(drawing.LastWriteTimeUtc, TimeSpan.Zero);
        return new DrawingEntry(
            id,
            string.IsNullOrWhiteSpace(info?.Name) ? null : info.Name,
            changedAt,
            info?.ThumbnailAt == changedAt && File.Exists(PathOf(id, ThumbnailFile)),
            drawing.Exists && drawing.Length <= ProjectFile.MaxBytes);
    }

    private Info? ReadInfo(Guid id)
    {
        var path = PathOf(id, InfoFile);
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            var info = JsonSerializer.Deserialize<Info>(ReadLimited(path, MaxInfoBytes), Options);
            return info is { Format: FormatName, Version: >= 1 } ? info : null;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidDataException)
        {
            return null;
        }
    }

    private void WriteInfo(Guid id, Info info) =>
        LocalFileStore.WriteAllBytesAtomic(PathOf(id, InfoFile), JsonSerializer.SerializeToUtf8Bytes(info, Options));

    private static byte[] ReadLimited(string path, long maxBytes)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length > maxBytes)
        {
            throw new InvalidDataException($"The file has {stream.Length} bytes, the limit is {maxBytes}.");
        }

        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private void TryDeleteFolder(Guid id)
    {
        try
        {
            Directory.Delete(FolderOf(id), recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A folder without an info stays behind. The error of the create is what the caller needs.
        }
    }

    private string FolderOf(Guid id) => Path.Combine(_folder, id.ToString("N"));

    private string PathOf(Guid id, string file) => Path.Combine(FolderOf(id), file);

    private sealed record Info(string? Format, int Version, string? Name, DateTimeOffset ChangedAt, DateTimeOffset? ThumbnailAt);
}
