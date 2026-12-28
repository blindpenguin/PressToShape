using System.Linq;
using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class ToolFavoritesTests
{
    private static JsonElement Json(string text) => JsonDocument.Parse(text).RootElement.Clone();

    private static ToolFavorites Stored(string shapes)
    {
        var store = new MemorySettingsStore();
        store.Save(new AppSettings { FavoriteTools = Json(shapes) });
        return new ToolFavorites(store);
    }

    [Fact]
    public void Constructor_EmptyStore_GivesTheDefaultsOfBothSets()
    {
        var favorites = new ToolFavorites(new MemorySettingsStore());

        Assert.Equal([Tool.Select, Tool.Pen, Tool.Brush, Tool.Rectangle], favorites.Get(false));
        Assert.Equal([Tool.Pencil, Tool.SketchEraser, Tool.Fill, Tool.Lasso], favorites.Get(true));
    }

    [Theory]
    [InlineData("\"Pen\"")]
    [InlineData("null")]
    [InlineData("{}")]
    public void Constructor_NotAList_GivesTheDefaults(string stored) => Assert.Equal(4, Stored(stored).Get(false).Count);

    [Fact]
    public void Constructor_EmptyList_StaysEmpty() => Assert.Empty(Stored("[]").Get(false));

    [Fact]
    public void Constructor_BadEntries_AreSkipped()
    {
        var favorites = Stored("""["Zoom", "Laser", 3, "0", "Zoom", "Pencil", "Text"]""");

        Assert.Equal([Tool.Zoom, Tool.Text], favorites.Get(false));
    }

    [Fact]
    public void Constructor_MoreThanSix_AreCut()
    {
        var favorites = Stored("""["Select", "Pen", "Brush", "Node", "Width", "Text", "Zoom"]""");

        Assert.Equal(ToolFavorites.Limit, favorites.Get(false).Count);
        Assert.DoesNotContain(Tool.Zoom, favorites.Get(false));
    }

    [Fact]
    public void TryToggle_PinsAtTheEndAndUnpins_AndIsRemembered()
    {
        var store = new MemorySettingsStore();
        var favorites = new ToolFavorites(store);
        var changes = 0;
        favorites.Changed += (_, _) => changes++;

        Assert.True(favorites.TryToggle(Tool.Text, false));
        Assert.True(favorites.TryToggle(Tool.Pen, false));
        Assert.True(favorites.TryToggle(Tool.Hand, true));

        var again = new ToolFavorites(store);
        Assert.Equal([Tool.Select, Tool.Brush, Tool.Rectangle, Tool.Text], again.Get(false));
        Assert.Equal(Tool.Hand, again.Get(true)[^1]);
        Assert.Equal(3, changes);
    }

    [Fact]
    public void TryToggle_SeventhTool_ChangesNothing()
    {
        var favorites = new ToolFavorites(new MemorySettingsStore());
        favorites.TryToggle(Tool.Text, false);
        favorites.TryToggle(Tool.Zoom, false);
        var changes = 0;
        favorites.Changed += (_, _) => changes++;

        Assert.False(favorites.TryToggle(Tool.Hand, false));

        Assert.Equal(6, favorites.Get(false).Count);
        Assert.DoesNotContain(Tool.Hand, favorites.Get(false));
        Assert.Equal(0, changes);
    }

    [Fact]
    public void TryToggle_ToolOfTheOtherLayerType_IsRefused()
    {
        var favorites = new ToolFavorites(new MemorySettingsStore());

        Assert.False(favorites.TryToggle(Tool.Pencil, false));
        Assert.DoesNotContain(Tool.Pencil, favorites.Get(false));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MenuGroups_HoldEachToolOfTheLayerTypeOnce(bool sketch)
    {
        var grouped = ToolMenuGroups.For(sketch).SelectMany(group => group.Tools).ToList();

        var offered = ToolDefinitions.All.Where(definition => definition.Fits(sketch)).Select(definition => definition.Tool).ToList();
        Assert.Equal(offered.Count, grouped.Count);
        Assert.Empty(offered.Except(grouped));
    }
}
