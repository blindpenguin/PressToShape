using System.Text.Json;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class CutPreferencesTests
{
    private readonly MemorySettingsStore _store = new();

    [Fact]
    public void New_WithoutSettings_HasTheDefaults()
    {
        var preferences = new CutPreferences(_store);

        Assert.Equal(CutPreferences.DefaultWidth, preferences.EraserWidth);
    }

    [Fact]
    public void Change_IsKeptForTheNextStart()
    {
        var preferences = new CutPreferences(_store) { EraserWidth = 55 };

        var next = new CutPreferences(_store);

        Assert.Equal(55, next.EraserWidth);
    }

    [Theory]
    [InlineData(0, CutPreferences.MinWidth)]
    [InlineData(5000, CutPreferences.MaxWidth)]
    [InlineData(double.NaN, CutPreferences.DefaultWidth)]
    public void EraserWidth_OutOfRange_IsBroughtIn(double set, double expected)
    {
        var preferences = new CutPreferences(_store) { EraserWidth = set };

        Assert.Equal(expected, preferences.EraserWidth);
    }

    [Fact]
    public void New_WithBrokenSettings_HasTheDefaults()
    {
        var settings = _store.Load();
        settings.EraserWidth = JsonSerializer.SerializeToElement("wide");
        _store.Save(settings);

        var preferences = new CutPreferences(_store);

        Assert.Equal(CutPreferences.DefaultWidth, preferences.EraserWidth);
    }
}
