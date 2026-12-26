using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// Importing, exporting, loading and saving the swatches.
internal abstract partial class EditorShellViewModel
{
    private readonly PaletteFileService _paletteFiles;

    [RelayCommand]
    private Task ImportPaletteAsync() => _paletteFiles.ImportAsync();

    [RelayCommand(CanExecute = nameof(CanExportPalette))]
    private Task ExportPaletteAsync() => _paletteFiles.ExportAsync();

    private bool CanExportPalette() => !State.Document.Palette.IsEmpty;

    private readonly StoredPaletteActions _storedPalettes;

    [RelayCommand]
    private Task LoadPaletteAsync(string name) => _storedPalettes.LoadAsync(name);

    [RelayCommand(CanExecute = nameof(CanSavePalette))]
    private Task SavePaletteAsync() => _storedPalettes.SaveAsync();

    private bool CanSavePalette() => _storedPalettes.CanStore && !State.Document.Palette.IsEmpty;
}
