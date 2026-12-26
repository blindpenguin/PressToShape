using System.Collections.Generic;
using System.Collections.Immutable;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Settings;

/// <summary>A palette the user keeps, under a name that no other stored palette has.</summary>
internal sealed record StoredPalette(string Name, ImmutableArray<Color> Colors);

/// <summary>What the palette file holds. The built-in palette is not part of it.</summary>
/// <param name="Palettes">The palettes of the user, in the order they were added.</param>
/// <param name="DefaultName">The name of the palette of new drawings. <c>null</c> means the built-in one.</param>
/// <param name="IsDamaged">Whether there is a file that could not be read. The data is empty then.</param>
internal sealed record PaletteData(IReadOnlyList<StoredPalette> Palettes, string? DefaultName = null, bool IsDamaged = false)
{
    public static PaletteData Empty { get; } = new([]);
}

/// <summary>Loads and saves the stored palettes.</summary>
internal interface IPaletteStore
{
    /// <summary>Returns the saved palettes, or none if nothing is saved or the file is damaged. It does not throw.</summary>
    PaletteData Load();

    /// <summary>Saves the palettes.</summary>
    /// <exception cref="System.IO.IOException">The file cannot be written.</exception>
    void Save(PaletteData data);
}
