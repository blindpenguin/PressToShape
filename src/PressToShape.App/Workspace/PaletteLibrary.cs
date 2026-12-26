using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.Settings;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A palette the library offers. The built-in one cannot be renamed, edited or deleted.</summary>
internal sealed record PaletteEntry(string Name, ImmutableArray<Color> Colors, bool IsBuiltIn = false);

/// <summary>
/// The stored palettes and the rules for changing them. It is read from the store when it is made, and changes reach the store only with
/// <see cref="Save"/>. So make one for each use; a copy that is dropped changes nothing. Names are compared without regard to case.
/// </summary>
internal sealed class PaletteLibrary
{
    private readonly IPaletteStore? _store;
    private readonly ILocalizer _localizer;
    private readonly List<StoredPalette> _palettes;
    private string? _defaultName;

    /// <param name="store">The stored palettes, or <c>null</c> where none are kept: only the built-in one is offered then.</param>
    public PaletteLibrary(IPaletteStore? store, ILocalizer localizer)
    {
        _store = store;
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        var data = store?.Load() ?? PaletteData.Empty;
        _palettes = [.. data.Palettes];
        _defaultName = data.DefaultName;
    }

    /// <summary>A new drawing with the default palette in its swatches.</summary>
    public static Document ForNewDrawing(Document document, IPaletteStore? store, ILocalizer localizer) =>
        document with { Palette = new PaletteLibrary(store, localizer).Default.Colors };

    /// <summary>Whether something was changed since the library was read or saved.</summary>
    public bool HasChanges { get; private set; }

    public PaletteEntry BuiltIn => new(_localizer.T("Default"), DefaultPalette.Colors, IsBuiltIn: true);

    /// <summary>All palettes, the built-in one first.</summary>
    public IReadOnlyList<PaletteEntry> All => [BuiltIn, .. _palettes.Select(palette => new PaletteEntry(palette.Name, palette.Colors))];

    /// <summary>The palette of new drawings.</summary>
    public PaletteEntry Default =>
        IndexOf(_defaultName) is var index && index >= 0 ? new(_palettes[index].Name, _palettes[index].Colors) : BuiltIn;

    public PaletteEntry? Find(string name) => All.FirstOrDefault(palette => SameName(palette.Name, name));

    /// <summary>The name as it would be stored: trimmed and not too long. Empty if nothing is left.</summary>
    public static string CleanName(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        return trimmed.Length <= JsonPaletteStore.MaxNameLength ? trimmed : trimmed[..JsonPaletteStore.MaxNameLength].TrimEnd();
    }

    /// <summary><paramref name="wanted"/> if no palette has it, otherwise with the next free number.</summary>
    public string FreeName(string wanted)
    {
        var name = CleanName(wanted);
        var taken = All.Select(palette => palette.Name).ToList();
        if (!taken.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            return name;
        }

        // Leaves room for the number.
        var stem = name.Length > JsonPaletteStore.MaxNameLength - 5 ? name[..(JsonPaletteStore.MaxNameLength - 5)] : name;
        return DrawingNames.Unique(stem, taken);
    }

    /// <summary>Adds a palette. Returns false if the name is empty or taken.</summary>
    public bool Add(string name, IEnumerable<Color> colors)
    {
        var clean = CleanName(name);
        if (clean.Length == 0 || Find(clean) is not null)
        {
            return false;
        }

        _palettes.Add(new StoredPalette(clean, Distinct(colors)));
        HasChanges = true;
        return true;
    }

    /// <summary>Gives a stored palette other colors. Returns false for the built-in one and for an unknown name.</summary>
    public bool SetColors(string name, IEnumerable<Color> colors)
    {
        var index = IndexOf(name);
        if (index < 0)
        {
            return false;
        }

        _palettes[index] = _palettes[index] with { Colors = Distinct(colors) };
        HasChanges = true;
        return true;
    }

    /// <summary>Returns false if the palette cannot be renamed, the new name is empty, or another palette has it.</summary>
    public bool Rename(string name, string newName)
    {
        var index = IndexOf(name);
        var clean = CleanName(newName);
        if (index < 0 || clean.Length == 0 || (!SameName(clean, name) && Find(clean) is not null))
        {
            return false;
        }

        if (SameName(_defaultName, name))
        {
            _defaultName = clean;
        }

        _palettes[index] = _palettes[index] with { Name = clean };
        HasChanges = true;
        return true;
    }

    /// <summary>Deletes a stored palette. If it was the default, the built-in one is the default again.</summary>
    public bool Delete(string name)
    {
        var index = IndexOf(name);
        if (index < 0)
        {
            return false;
        }

        if (SameName(_defaultName, name))
        {
            _defaultName = null;
        }

        _palettes.RemoveAt(index);
        HasChanges = true;
        return true;
    }

    /// <summary>Adds a copy of a palette and returns its name, or <c>null</c> for an unknown name.</summary>
    public string? Duplicate(string name)
    {
        if (Find(name) is not { } source)
        {
            return null;
        }

        var copy = FreeName(source.Name);
        Add(copy, source.Colors);
        return copy;
    }

    public bool SetDefault(string name)
    {
        if (Find(name) is not { } palette)
        {
            return false;
        }

        var wanted = palette.IsBuiltIn ? null : palette.Name;
        if (wanted != _defaultName)
        {
            _defaultName = wanted;
            HasChanges = true;
        }

        return true;
    }

    /// <summary>Writes the changes to the store. Does nothing without changes, so a damaged file stays until the user changes something.</summary>
    /// <exception cref="System.IO.IOException">The palettes cannot be written.</exception>
    public void Save()
    {
        if (!HasChanges || _store is null)
        {
            return;
        }

        _store.Save(new PaletteData(_palettes, _defaultName));
        HasChanges = false;
    }

    private static bool SameName(string? first, string? second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);

    private static ImmutableArray<Color> Distinct(IEnumerable<Color> colors) => [.. colors.Distinct()];

    private int IndexOf(string? name) => _palettes.FindIndex(palette => SameName(palette.Name, name));
}
