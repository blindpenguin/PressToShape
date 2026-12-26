using System.IO;
using PressToShape.App.Settings;

namespace PressToShape.App.Tests;

internal sealed class FakePaletteStore : IPaletteStore
{
    public PaletteData Data { get; set; } = PaletteData.Empty;

    /// <summary>A store whose default palette is empty, so that new drawings have no swatches.</summary>
    public static FakePaletteStore WithEmptyDefault() => new() { Data = new PaletteData([new StoredPalette("Empty", [])], "Empty") };

    public bool FailsToSave { get; set; }

    public int Saves { get; private set; }

    public PaletteData Load() => Data;

    public void Save(PaletteData data)
    {
        if (FailsToSave)
        {
            throw new IOException("No space.");
        }

        Saves++;
        Data = data with { Palettes = [.. data.Palettes] };
    }
}
