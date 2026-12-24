using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class PanelPreferencesTests
{
    private static JsonElement Json(string text) => JsonDocument.Parse(text).RootElement.Clone();

    [Fact]
    public void Constructor_EmptyStore_ShowsThePanelAtTheDefaultWidth()
    {
        var preferences = new PanelPreferences(new MemorySettingsStore());

        Assert.True(preferences.ShowProperties);
        Assert.Equal(330, preferences.PropertiesWidth);
    }

    [Theory]
    [InlineData("\"wide\"", 330)]
    [InlineData("null", 330)]
    [InlineData("1e999", 330)]
    [InlineData("10", 280)]
    [InlineData("9000", 520)]
    [InlineData("400", 400)]
    public void Constructor_StoredWidth_IsCheckedAndClamped(string stored, double expected)
    {
        var store = new MemorySettingsStore();
        store.Save(new AppSettings { PropertiesPanelWidth = Json(stored) });

        Assert.Equal(expected, new PanelPreferences(store).PropertiesWidth);
    }

    [Theory]
    [InlineData("\"no\"")]
    [InlineData("0")]
    public void Constructor_DamagedVisibility_ShowsThePanel(string stored)
    {
        var store = new MemorySettingsStore();
        store.Save(new AppSettings { ShowPropertiesPanel = Json(stored) });

        Assert.True(new PanelPreferences(store).ShowProperties);
    }

    [Fact]
    public void Values_Changed_AreRestoredByANewInstanceAndKeepOtherSettings()
    {
        var store = new MemorySettingsStore();
        store.Save(new AppSettings { Language = "de" });
        var preferences = new PanelPreferences(store);
        var changes = 0;
        preferences.Changed += (_, _) => changes++;

        preferences.ShowProperties = false;
        preferences.PropertiesWidth = 410;

        var restored = new PanelPreferences(store);
        Assert.False(restored.ShowProperties);
        Assert.Equal(410, restored.PropertiesWidth);
        Assert.Equal("de", store.Current.Language);
        Assert.Equal(2, changes);
    }

    [Fact]
    public void PropertiesWidth_NotANumberOrUnchanged_IsIgnored()
    {
        var preferences = new PanelPreferences(new MemorySettingsStore());
        var changes = 0;
        preferences.Changed += (_, _) => changes++;

        preferences.PropertiesWidth = double.NaN;
        preferences.PropertiesWidth = 330;

        Assert.Equal(330, preferences.PropertiesWidth);
        Assert.Equal(0, changes);
    }
}
