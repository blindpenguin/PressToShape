using System;
using System.IO;
using System.Linq;
using PressToShape.App.Settings;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class JsonPaletteStoreTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("p2s-palettes").FullName;

    private string FilePath => Path.Combine(_folder, "palettes.json");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Load_NoFile_ReturnsEmptyAndUndamaged()
    {
        var data = new JsonPaletteStore(FilePath).Load();

        Assert.Empty(data.Palettes);
        Assert.False(data.IsDamaged);
    }

    [Fact]
    public void Save_ThenLoad_ReturnsTheSameData()
    {
        var store = new JsonPaletteStore(FilePath);

        store.Save(new PaletteData([new StoredPalette("Autumn", [Color.FromRgb(1, 2, 3), new Color(4, 5, 6, 7)])], "Autumn"));
        var data = store.Load();

        Assert.Equal("Autumn", data.DefaultName);
        var palette = Assert.Single(data.Palettes);
        Assert.Equal("Autumn", palette.Name);
        Assert.Equal([Color.FromRgb(1, 2, 3), new Color(4, 5, 6, 7)], palette.Colors.ToArray());
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{ "version": 2, "palettes": [] }""")]
    [InlineData("""{ "version": 1 }""")]
    [InlineData("""{ "version": 1, "palettes": [ null ] }""")]
    [InlineData("""{ "version": 1, "palettes": [ { "name": " ", "colors": [] } ] }""")]
    [InlineData("""{ "version": 1, "palettes": [ { "name": "a", "colors": ["red"] } ] }""")]
    [InlineData("""{ "version": 1, "palettes": [ { "name": "a", "colors": ["#000000", "#000000"] } ] }""")]
    [InlineData("""{ "version": 1, "palettes": [ { "name": "a", "colors": [] }, { "name": "A", "colors": [] } ] }""")]
    public void Load_DamagedContent_ReportsDamageAndKeepsTheFile(string content)
    {
        File.WriteAllText(FilePath, content);

        var data = new JsonPaletteStore(FilePath).Load();

        Assert.True(data.IsDamaged);
        Assert.Empty(data.Palettes);
        Assert.Equal(content, File.ReadAllText(FilePath));
    }

    [Fact]
    public void Load_TooLargeFile_ReportsDamage()
    {
        File.WriteAllText(FilePath, new string(' ', JsonPaletteStore.MaxBytes + 1));

        Assert.True(new JsonPaletteStore(FilePath).Load().IsDamaged);
    }

    [Fact]
    public void Save_PathIsAFolder_ThrowsIOException()
    {
        Directory.CreateDirectory(FilePath);

        Assert.ThrowsAny<IOException>(() => new JsonPaletteStore(FilePath).Save(PaletteData.Empty));
    }
}
