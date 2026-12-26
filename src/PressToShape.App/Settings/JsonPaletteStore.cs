using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Settings;

/// <summary>Stores the palettes as JSON in a file. The content is untrusted input: anything out of the rules makes the whole file damaged.</summary>
internal sealed class JsonPaletteStore : IPaletteStore
{
    public const int MaxBytes = 1024 * 1024;

    public const int MaxNameLength = 100;

    private const int Version = 1;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly string _path;

    public JsonPaletteStore(string path)
    {
        _path = string.IsNullOrWhiteSpace(path) ? throw new ArgumentException("A path is required.", nameof(path)) : path;
    }

    /// <summary>The palette file next to the settings file.</summary>
    public static string DefaultPath =>
        Path.Combine(Path.GetDirectoryName(JsonFileSettingsStore.DefaultPath)!, "palettes.json");

    public PaletteData Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return PaletteData.Empty;
            }

            using var stream = File.OpenRead(_path);
            if (stream.Length <= MaxBytes && Read(JsonSerializer.Deserialize<FileDto>(stream, Options)) is { } data)
            {
                return data;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException or ArgumentException)
        {
            Trace.TraceWarning("Could not read palettes from '{0}': {1}", _path, ex.Message);
        }

        return PaletteData.Empty with { IsDamaged = true };
    }

    public void Save(PaletteData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var file = new FileDto(
            Version,
            data.DefaultName,
            [.. data.Palettes.Select(palette => new PaletteDto(palette.Name, [.. palette.Colors.Select(HexColor.Format)]))]);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(file, Options);

        // A larger file would be refused by Load.
        if (bytes.Length > MaxBytes)
        {
            throw new IOException("The palettes are too large to be stored.");
        }

        try
        {
            LocalFileStore.WriteAllBytesAtomic(_path, bytes);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            throw new IOException(ex.Message, ex);
        }
    }

    // Null when the content breaks a rule.
    private static PaletteData? Read(FileDto? file)
    {
        if (file is not { Version: Version, Palettes: { } entries })
        {
            return null;
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var palettes = new List<StoredPalette>();
        foreach (var entry in entries)
        {
            if (entry is not { Name: { } name, Colors: { } texts }
                || string.IsNullOrWhiteSpace(name) || name.Length > MaxNameLength || !names.Add(name))
            {
                return null;
            }

            var colors = ImmutableArray.CreateBuilder<Color>(texts.Count);
            var seen = new HashSet<Color>();
            foreach (var text in texts)
            {
                if (!HexColor.TryParse(text, out var color) || !seen.Add(color))
                {
                    return null;
                }

                colors.Add(color);
            }

            palettes.Add(new StoredPalette(name, colors.ToImmutable()));
        }

        return new PaletteData(palettes, file.Default);
    }

    private sealed record FileDto(int Version, string? Default, List<PaletteDto?>? Palettes);

    private sealed record PaletteDto(string? Name, List<string?>? Colors);
}
