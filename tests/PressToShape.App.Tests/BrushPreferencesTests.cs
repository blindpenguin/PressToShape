using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class BrushPreferencesTests
{
    [Fact]
    public void Constructor_NoSettings_GivesTheDefaults()
    {
        var brush = new BrushPreferences(new Store());

        Assert.Equal(BrushModeType.Line, brush.Mode);
        Assert.Equal((8, 50, true, true), (brush.Width, brush.Smoothing, brush.TaperEnds, brush.UsePressure));
    }

    [Fact]
    public void Set_Values_AreReadAgain()
    {
        var store = new Store();
        _ = new BrushPreferences(store) { Mode = BrushModeType.Filled, Width = 33, Smoothing = 70, TaperEnds = false, UsePressure = false };

        var brush = new BrushPreferences(store);

        Assert.Equal(BrushModeType.Filled, brush.Mode);
        Assert.Equal((33, 70, false, false), (brush.Width, brush.Smoothing, brush.TaperEnds, brush.UsePressure));
    }

    [Fact]
    public void Set_OutOfRange_IsBroughtIntoTheRange()
    {
        var brush = BrushPreferences.InMemory();

        brush.Width = 1000;
        brush.Smoothing = -5;

        Assert.Equal((200, 0), (brush.Width, brush.Smoothing));
    }

    [Fact]
    public void Constructor_DamagedValues_GivesTheDefaults()
    {
        var store = new Store();
        var settings = store.Load();
        settings.BrushMode = JsonSerializer.SerializeToElement(3);
        settings.BrushWidth = JsonSerializer.SerializeToElement(-1);
        settings.BrushSmoothing = JsonSerializer.SerializeToElement("much");
        settings.BrushTaper = JsonSerializer.SerializeToElement("no");

        var brush = new BrushPreferences(store);

        Assert.Equal((BrushModeType.Line, 8, 50, true), (brush.Mode, brush.Width, brush.Smoothing, brush.TaperEnds));
    }

    [Theory]
    [InlineData(1, false, 1)]
    [InlineData(9, true, 10)]
    [InlineData(10, true, 12)]
    [InlineData(10, false, 9)]
    [InlineData(12, false, 10)]
    [InlineData(30, true, 35)]
    [InlineData(80, false, 75)]
    [InlineData(80, true, 90)]
    [InlineData(195, true, 200)]
    public void Step_GrowsWithTheWidth(double width, bool wider, double expected) =>
        Assert.Equal(expected, BrushPreferences.Step(width, wider, BrushPreferences.MaxWidth));

    private sealed class Store : ISettingsStore
    {
        private readonly AppSettings _settings = new();

        public AppSettings Load() => _settings;

        public void Save(AppSettings settings)
        {
        }
    }
}
