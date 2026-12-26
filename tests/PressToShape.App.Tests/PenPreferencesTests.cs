using System.Text.Json;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class PenPreferencesTests
{
    [Fact]
    public void New_WithoutAStoredValue_IsOffAndUndecided()
    {
        var pen = new PenPreferences(new MemorySettingsStore());

        Assert.False(pen.PenOnly);
        Assert.False(pen.IsDecided);
    }

    [Fact]
    public void New_WithADamagedValue_IsUndecided()
    {
        var store = new MemorySettingsStore();
        store.Save(new AppSettings { PenOnly = JsonSerializer.SerializeToElement("yes") });

        Assert.False(new PenPreferences(store).IsDecided);
    }

    [Fact]
    public void Decide_No_IsStoredThoughNothingVisiblyChanges()
    {
        var store = new MemorySettingsStore();

        new PenPreferences(store).Decide(false);

        var reloaded = new PenPreferences(store);
        Assert.True(reloaded.IsDecided);
        Assert.False(reloaded.PenOnly);
    }

    [Fact]
    public void PenOnly_SetToTheValueThatShows_DecidesNothing()
    {
        var pen = new PenPreferences(new MemorySettingsStore());
        var changes = 0;
        pen.Changed += (_, _) => changes++;

        pen.PenOnly = false;
        var decidedAfterSame = pen.IsDecided;
        pen.PenOnly = true;

        Assert.False(decidedAfterSame);
        Assert.True(pen.IsDecided);
        Assert.Equal(1, changes);
    }
}
