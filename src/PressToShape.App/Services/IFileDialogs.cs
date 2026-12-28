using System.Collections.Generic;
using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>The file pickers. Each returns a local file path, or <c>null</c> if the user cancelled.</summary>
internal interface IFileDialogs
{
    /// <summary>Lets the user pick a project file (.p2s) to open.</summary>
    Task<string?> PickProjectToOpenAsync();

    /// <summary>Lets the user choose where to save a project file. The suggested name includes the .p2s ending.</summary>
    Task<string?> PickProjectToSaveAsync(string suggestedFileName);

    /// <summary>Lets the user choose where to export the SVG. The suggested name includes the .svg ending.</summary>
    Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format);

    /// <summary>Lets the user pick pictures to import. Empty if the user cancelled.</summary>
    Task<IReadOnlyList<string>> PickImagesAsync();

    /// <summary>Lets the user pick pictures and SVG files to import into the drawing. Empty if the user cancelled.</summary>
    Task<IReadOnlyList<string>> PickForDrawingAsync();

    /// <summary>Lets the user pick drawings and pictures to import into the gallery. Empty if the user cancelled.</summary>
    Task<IReadOnlyList<string>> PickImportAsync();

    /// <summary>Lets the user pick a palette file to import.</summary>
    Task<string?> PickPaletteToOpenAsync();

    /// <summary>Lets the user choose where to export the palette. The suggested name is <paramref name="baseName"/>, without a folder or ending.</summary>
    Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName);
}
