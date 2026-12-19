using System.Text.Json;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class AutosavePreferencesTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("false", false)]
    [InlineData("true", true)]
    [InlineData("\"off\"", true)]
    public void Enabled_StoredValue_IsReadTolerantly(string? stored, bool expected)
    {
        var store = new MemorySettingsStore();
        store.Current.Autosave = stored is null ? null : JsonDocument.Parse(stored).RootElement.Clone();

        Assert.Equal(expected, new AutosavePreferences(store).Enabled);
    }

    [Fact]
    public void Enabled_Changed_IsSavedAndAnnouncedOnce()
    {
        var store = new MemorySettingsStore();
        var preferences = new AutosavePreferences(store);
        var changes = 0;
        preferences.Changed += (_, _) => changes++;

        preferences.Enabled = false;
        preferences.Enabled = false;

        Assert.Equal((1, 1), (changes, store.SaveCount));
        Assert.False(new AutosavePreferences(store).Enabled);
    }
}
