using System.Linq;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

public class PaletteLibraryTests
{
    private static readonly Color Red = Color.FromRgb(255, 0, 0);
    private static readonly Color Blue = Color.FromRgb(0, 0, 255);

    private readonly FakePaletteStore _store = new();

    private PaletteLibrary Library() => new(_store, FakeLocalizer.Create());

    [Fact]
    public void Default_NothingStored_IsTheBuiltIn()
    {
        var library = Library();

        Assert.True(library.Default.IsBuiltIn);
        Assert.Equal(DefaultPalette.Colors.ToArray(), library.Default.Colors.ToArray());
        Assert.Single(library.All);
    }

    [Fact]
    public void BuiltIn_RenameEditDelete_AreRefused()
    {
        var library = Library();
        var name = library.BuiltIn.Name;

        Assert.False(library.Rename(name, "Mine"));
        Assert.False(library.SetColors(name, [Red]));
        Assert.False(library.Delete(name));
        Assert.False(library.HasChanges);
    }

    [Fact]
    public void Duplicate_BuiltIn_AddsAnEditableCopyUnderAFreeName()
    {
        var library = Library();

        var copy = library.Duplicate(library.BuiltIn.Name)!;

        Assert.Equal("Default 2", copy);
        Assert.True(library.SetColors(copy, [Red]));
    }

    [Fact]
    public void Add_TakenName_IsRefusedWithoutRegardToCase()
    {
        var library = Library();

        Assert.True(library.Add(" Autumn ", [Red, Red, Blue]));
        Assert.False(library.Add("AUTUMN", [Red]));
        Assert.False(library.Add(library.BuiltIn.Name, [Red]));
        Assert.False(library.Add("  ", [Red]));
        Assert.Equal([Red, Blue], library.Find("autumn")!.Colors.ToArray());
        Assert.Equal("Autumn 2", library.FreeName("Autumn"));
    }

    [Fact]
    public void FreeName_LongName_StaysWithinTheLimit()
    {
        var library = Library();
        var longName = new string('a', 200);
        library.Add(longName, [Red]);

        var free = library.FreeName(longName);

        Assert.True(free.Length <= JsonPaletteStore.MaxNameLength);
        Assert.Null(library.Find(free));
    }

    [Fact]
    public void Rename_DefaultPalette_StaysTheDefault()
    {
        var library = Library();
        library.Add("a", [Red]);
        library.Add("b", [Blue]);
        library.SetDefault("a");

        Assert.False(library.Rename("a", "B"));
        Assert.True(library.Rename("a", "c"));
        Assert.Equal("c", library.Default.Name);
    }

    [Fact]
    public void Delete_DefaultPalette_MakesTheBuiltInTheDefault()
    {
        var library = Library();
        library.Add("a", [Red]);
        library.SetDefault("a");

        library.Delete("A");

        Assert.True(library.Default.IsBuiltIn);
    }

    [Fact]
    public void Save_AfterChanges_WritesThemForTheNextUse()
    {
        var library = Library();
        library.Add("a", [Red]);
        library.SetDefault("a");

        library.Save();

        Assert.False(library.HasChanges);
        Assert.Equal("a", Library().Default.Name);
    }

    [Fact]
    public void Save_WithoutChanges_LeavesADamagedFileAlone()
    {
        _store.Data = PaletteData.Empty with { IsDamaged = true };

        Library().Save();

        Assert.Equal(0, _store.Saves);
    }

    [Fact]
    public void Add_WithoutSave_DoesNotReachTheStore()
    {
        Library().Add("a", [Red]);

        Assert.Single(Library().All);
    }
}
