using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using PressToShape.App.Services;

namespace PressToShape.Screenshots;

/// <summary>
/// The gallery of the tablet pictures: the samples of the manual as drawings, kept in memory. Names and times are fixed, so the pictures
/// do not change from run to run, and nothing of the user is read or written.
/// </summary>
internal sealed class SampleLibrary : IDrawingLibrary
{
    // Newest first, as the gallery shows them.
    private static readonly string[] Samples = ["landscape", "gradient", "overlap", "getting-started", "clip-group", "image"];

    private readonly object _gate = new();
    private readonly Dictionary<Guid, Drawing> _drawings = [];

    public SampleLibrary(string samplesFolder)
    {
        ArgumentNullException.ThrowIfNull(samplesFolder);

        // A local time, because the gallery shows local times.
        var newest = new DateTimeOffset(new DateTime(2026, 5, 20, 16, 30, 0, DateTimeKind.Local));
        for (var index = 0; index < Samples.Length; index++)
        {
            var path = Path.Combine(samplesFolder, Samples[index] + ".p2s");
            if (!File.Exists(path))
            {
                throw new InvalidDataException($"Sample not found: {path}");
            }

            _drawings[IdOf(Samples[index])] = new Drawing(DisplayName(Samples[index]), File.ReadAllBytes(path), newest.AddDays(-index));
        }
    }

    public bool HasReopenMarker { get; set; }

    /// <summary>The id of the drawing made from a sample, for example of "landscape.p2s".</summary>
    public static Guid IdOf(string sample) =>
        new(Array.IndexOf(Samples, Path.GetFileNameWithoutExtension(sample)) + 1, 0, 0, new byte[8]);

    public IReadOnlyList<DrawingEntry> List()
    {
        lock (_gate)
        {
            return [.. _drawings.Select(pair => new DrawingEntry(
                pair.Key, pair.Value.Name, pair.Value.ChangedAt, pair.Value.ThumbnailAt == pair.Value.ChangedAt, IsReadable: true))];
        }
    }

    public byte[] Read(Guid id)
    {
        lock (_gate)
        {
            return _drawings[id].Bytes;
        }
    }

    public Guid Create(string name, byte[] bytes)
    {
        lock (_gate)
        {
            var id = Guid.NewGuid();
            _drawings[id] = new Drawing(name, bytes, DateTimeOffset.Now);
            return id;
        }
    }

    public void Write(Guid id, byte[] bytes)
    {
        lock (_gate)
        {
            _drawings[id] = _drawings[id] with { Bytes = bytes, ChangedAt = DateTimeOffset.Now };
        }
    }

    public void SetName(Guid id, string name)
    {
        lock (_gate)
        {
            _drawings[id] = _drawings[id] with { Name = name };
        }
    }

    public Guid Duplicate(Guid id, string name) => Create(name, Read(id));

    public void Delete(Guid id)
    {
        lock (_gate)
        {
            _drawings.Remove(id);
        }
    }

    public byte[]? ReadThumbnail(Guid id)
    {
        lock (_gate)
        {
            return _drawings[id].Thumbnail;
        }
    }

    public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)
    {
        lock (_gate)
        {
            _drawings[id] = _drawings[id] with { Thumbnail = png, ThumbnailAt = changedAt };
        }
    }

    // "getting-started" becomes "Getting started".
    private static string DisplayName(string sample) =>
        char.ToUpper(sample[0], CultureInfo.InvariantCulture) + sample[1..].Replace('-', ' ');

    private sealed record Drawing(string Name, byte[] Bytes, DateTimeOffset ChangedAt)
    {
        public byte[]? Thumbnail { get; init; }

        public DateTimeOffset ThumbnailAt { get; init; }
    }
}
