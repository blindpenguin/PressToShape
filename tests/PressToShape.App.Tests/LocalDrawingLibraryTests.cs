using System;
using System.IO;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class LocalDrawingLibraryTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "PressToShape.Tests." + Guid.NewGuid().ToString("N"));
    private readonly SettableTime _time = new();

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private LocalDrawingLibrary Library() => new(_folder, _time);

    private string FileOf(Guid id, string name) => Path.Combine(_folder, id.ToString("N"), name);

    [Fact]
    public void Create_ThenList_GivesTheEntryAndItsBytes()
    {
        var id = Library().Create("Logo", [1, 2]);

        var entry = Assert.Single(Library().List());

        Assert.Equal(new DrawingEntry(id, "Logo", _time.Now, false, true), entry);
        Assert.Equal([1, 2], Library().Read(id));
    }

    [Fact]
    public void Write_Later_ReplacesBytesAndTimeAndOutdatesTheThumbnail()
    {
        var id = Library().Create("Logo", [1]);
        Library().WriteThumbnail(id, [9], _time.Now);
        Assert.True(Assert.Single(Library().List()).IsThumbnailCurrent);

        _time.Now += TimeSpan.FromMinutes(1);
        Library().Write(id, [2]);

        var entry = Assert.Single(Library().List());
        Assert.Equal((_time.Now, false, "Logo"), (entry.ChangedAt, entry.IsThumbnailCurrent, entry.Name));
        Assert.Equal([2], Library().Read(id));
        Assert.Equal([9], Library().ReadThumbnail(id));
    }

    [Fact]
    public void SetName_KeepsTheTime()
    {
        var id = Library().Create("Logo", [1]);
        var created = _time.Now;
        _time.Now += TimeSpan.FromMinutes(1);

        Library().SetName(id, "Sign");

        var entry = Assert.Single(Library().List());
        Assert.Equal(("Sign", created), (entry.Name, entry.ChangedAt));
    }

    [Fact]
    public void Duplicate_ThenDelete_LeavesTheCopy()
    {
        var id = Library().Create("Logo", [1]);
        var copy = Library().Duplicate(id, "Logo 2");

        Library().Delete(id);

        Assert.Equal(copy, Assert.Single(Library().List()).Id);
        Assert.Equal([1], Library().Read(copy));
    }

    [Fact]
    public void WriteThumbnail_AfterDelete_DoesNotBringTheDrawingBack()
    {
        var id = Library().Create("Logo", [1]);
        Library().Delete(id);

        Library().WriteThumbnail(id, [9], _time.Now);

        Assert.Empty(Library().List());
    }

    [Fact]
    public void List_BrokenInfo_GivesAnEntryWithoutName()
    {
        var id = Library().Create("Logo", [1]);
        File.WriteAllText(FileOf(id, "info.json"), "not json");

        var entry = Assert.Single(Library().List());

        Assert.Null(entry.Name);
        Assert.True(entry.IsReadable);
    }

    [Fact]
    public void List_MissingDrawing_IsUnreadable()
    {
        var id = Library().Create("Logo", [1]);
        File.Delete(FileOf(id, "drawing.p2s"));

        Assert.False(Assert.Single(Library().List()).IsReadable);
    }

    [Fact]
    public void List_LeftoversOfACutOffWrite_AreIgnored()
    {
        var id = Library().Create("Logo", [1]);
        File.WriteAllBytes(FileOf(id, "drawing.p2s.abc.tmp"), [7]);
        Directory.CreateDirectory(Path.Combine(_folder, Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(Path.Combine(_folder, "other"));

        Assert.Equal(id, Assert.Single(Library().List()).Id);
        Assert.Equal([1], Library().Read(id));
    }

    private sealed class SettableTime : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
