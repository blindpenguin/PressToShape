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

    [Fact]
    public void KnifeGap_IsNoneAtFirstAndKeptForTheNextStart()
    {
        var preferences = new CutPreferences(_store);
        Assert.Equal(0, preferences.KnifeGap);

        preferences.KnifeGap = 25;

        Assert.Equal(25, new CutPreferences(_store).KnifeGap);
    }

    [Theory]
    [InlineData(-5, 0)]
    [InlineData(5000, CutPreferences.MaxGap)]
    [InlineData(double.NaN, 0)]
    public void KnifeGap_OutOfRange_IsBroughtIn(double set, double expected)
    {
        var preferences = new CutPreferences(_store) { KnifeGap = set };

        Assert.Equal(expected, preferences.KnifeGap);
    }

    [Theory]
    [InlineData("\"wide\"")]
    [InlineData("-3")]
    public void New_WithABrokenGap_CutsWithoutOne(string json)
    {
        var settings = _store.Load();
        settings.KnifeGap = JsonSerializer.Deserialize<JsonElement>(json);
        _store.Save(settings);

        Assert.Equal(0, new CutPreferences(_store).KnifeGap);
    }
}
