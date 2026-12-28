using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PressToShape.App.Services;

namespace PressToShape.App.Tests;

/// <summary>Drawings in memory. Every change gets a later time than the one before.</summary>
internal sealed class FakeDrawingLibrary : IDrawingLibrary
{
    private DateTimeOffset _clock = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public Dictionary<Guid, Stored> Drawings { get; } = [];

    public int WriteCount { get; private set; }

    public Exception? Failure { get; set; }

    /// <summary>Drawings whose delete fails.</summary>
    public HashSet<Guid> Undeletable { get; } = [];

    public bool HasReopenMarker { get; set; }

    public Guid Add(string? name, byte[] bytes, bool readable = true)
    {
        var id = Guid.NewGuid();
        Drawings[id] = new Stored { Name = name, Bytes = bytes, ChangedAt = Tick(), IsReadable = readable };
        return id;
    }

    public IReadOnlyList<DrawingEntry> List()
    {
        Check();
        return Drawings.Select(d => new DrawingEntry(d.Key, d.Value.Name, d.Value.ChangedAt, d.Value.ThumbnailAt == d.Value.ChangedAt, d.Value.IsReadable)).ToList();
    }

    public byte[] Read(Guid id)
    {
        Check();
        return Drawings.TryGetValue(id, out var stored) ? stored.Bytes : throw new FileNotFoundException();
    }

    public Guid Create(string name, byte[] bytes)
    {
        Check();
        WriteCount++;
        return Add(name, bytes);
    }

    public void Write(Guid id, byte[] bytes)
    {
        Check();
        WriteCount++;
        Drawings[id].Bytes = bytes;
        Drawings[id].ChangedAt = Tick();
    }

    public void SetName(Guid id, string name)
    {
        Check();
        Drawings[id].Name = name;
    }

    public Guid Duplicate(Guid id, string name) => Create(name, Read(id));

    public void Delete(Guid id)
    {
        Check();
        if (Undeletable.Contains(id))
        {
            throw new IOException("Cannot delete");
        }

        Drawings.Remove(id);
    }

    public byte[]? ReadThumbnail(Guid id) => Drawings.GetValueOrDefault(id)?.Thumbnail;

    public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)
    {
        Check();
        if (Drawings.TryGetValue(id, out var stored))
        {
            (stored.Thumbnail, stored.ThumbnailAt) = (png, changedAt);
        }
    }

    private DateTimeOffset Tick() => _clock = _clock.AddMinutes(1);

    private void Check()
    {
        if (Failure is not null)
        {
            throw Failure;
        }
    }

    internal sealed class Stored
    {
        public string? Name { get; set; }

        public byte[] Bytes { get; set; } = [];

        public DateTimeOffset ChangedAt { get; set; }

        public DateTimeOffset? ThumbnailAt { get; set; }

        public byte[]? Thumbnail { get; set; }

        public bool IsReadable { get; set; } = true;
    }
}
