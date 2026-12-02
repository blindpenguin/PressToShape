using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class AlignPreferencesTests
{
    private static JsonElement Json(string text) => JsonDocument.Parse(text).RootElement.Clone();

    [Fact]
    public void Constructor_EmptyStore_UsesTheSelection()
    {
        Assert.Equal(AlignTarget.Selection, new AlignPreferences(new MemorySettingsStore()).Target);
    }

    [Fact]
    public void Target_SetToArtboard_IsRestoredByANewInstance()
    {
        var store = new MemorySettingsStore();

        new AlignPreferences(store).Target = AlignTarget.Artboard;

        Assert.Equal(AlignTarget.Artboard, new AlignPreferences(store).Target);
        Assert.Equal("artboard", store.Current.AlignTarget!.Value.GetString());
    }

    [Fact]
    public void Target_SetBackToSelection_IsRestoredByANewInstance()
    {
        var store = new MemorySettingsStore();
        var preferences = new AlignPreferences(store);

        preferences.Target = AlignTarget.Artboard;
        preferences.Target = AlignTarget.Selection;

        Assert.Equal(AlignTarget.Selection, new AlignPreferences(store).Target);
    }

    [Theory]
    [InlineData("\"floor\"")]
    [InlineData("\"ARTBOARD\"")]
    [InlineData("42")]
    [InlineData("true")]
    [InlineData("null")]
    [InlineData("[\"artboard\"]")]
    [InlineData("{}")]
    public void Constructor_DamagedOrUnknownValue_UsesTheSelectionAndLeavesTheFileAlone(string stored)
    {
        var store = new MemorySettingsStore { Current = new AppSettings { AlignTarget = Json(stored) } };

        var preferences = new AlignPreferences(store);

        Assert.Equal(AlignTarget.Selection, preferences.Target);
        Assert.Equal(0, store.SaveCount);
    }

    [Fact]
    public void Target_UndefinedValue_IsIgnored()
    {
        var store = new MemorySettingsStore();
        var preferences = new AlignPreferences(store);

        preferences.Target = (AlignTarget)99;

        Assert.Equal(AlignTarget.Selection, preferences.Target);
        Assert.Equal(0, store.SaveCount);
    }

    [Fact]
    public void Changed_RaisedOnlyOnARealChange()
    {
        var store = new MemorySettingsStore();
        var preferences = new AlignPreferences(store);
        var raised = 0;
        preferences.Changed += (_, _) => raised++;

        preferences.Target = AlignTarget.Selection;
        preferences.Target = AlignTarget.Artboard;
        preferences.Target = AlignTarget.Artboard;

        Assert.Equal(1, raised);
        Assert.Equal(1, store.SaveCount);
    }

    [Fact]
    public void Target_Changed_KeepsTheOtherSettingsEntries()
    {
        var store = new MemorySettingsStore
        {
            Current = new AppSettings { Language = "de", ShowGrid = Json("true"), ExtraData = new() { ["future"] = Json("{\"a\":1}") } },
        };

        new AlignPreferences(store).Target = AlignTarget.Artboard;

        Assert.Equal("de", store.Current.Language);
        Assert.True(store.Current.ShowGrid!.Value.GetBoolean());
        Assert.True(store.Current.ExtraData!.ContainsKey("future"));
    }

    [Fact]
    public void InMemory_Changed_DoesNotTouchAnyStore()
    {
        var preferences = AlignPreferences.InMemory();

        preferences.Target = AlignTarget.Artboard;

        Assert.Equal(AlignTarget.Artboard, preferences.Target);
        Assert.Equal(AlignTarget.Selection, AlignPreferences.InMemory().Target);
    }

    [Fact]
    public void EditorState_WithoutPreferences_HasItsOwnInMemoryTarget()
    {
        var state = new EditorState();

        Assert.Equal(AlignTarget.Selection, state.Align.Target);
    }

    [Fact]
    public void EditorState_WithPreferences_UsesThem()
    {
        var preferences = AlignPreferences.InMemory();
        preferences.Target = AlignTarget.Artboard;

        var state = new EditorState(align: preferences);

        Assert.Same(preferences, state.Align);
    }

    [Theory]
    [InlineData(0, "selection")]
    [InlineData(1, "artboard")]
    [InlineData(2, "first")]
    [InlineData(3, "last")]
    [InlineData(4, "largest")]
    [InlineData(5, "smallest")]
    public void Target_EveryValue_IsStoredAsItsTextAndRestored(int value, string text)
    {
        var store = new MemorySettingsStore();
        var preferences = new AlignPreferences(store);
        var target = (AlignTarget)value;
        preferences.Target = AlignTarget.Artboard;

        preferences.Target = target;

        Assert.Equal(text, store.Current.AlignTarget!.Value.GetString());
        Assert.Equal(target, new AlignPreferences(store).Target);
    }
}
