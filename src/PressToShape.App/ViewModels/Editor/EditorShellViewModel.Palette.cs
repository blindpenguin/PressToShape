using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// Importing and exporting the swatches.
internal abstract partial class EditorShellViewModel
{
    private readonly PaletteFileService _paletteFiles;

    [RelayCommand]
    private Task ImportPaletteAsync() => _paletteFiles.ImportAsync();

    [RelayCommand(CanExecute = nameof(CanExportPalette))]
    private Task ExportPaletteAsync() => _paletteFiles.ExportAsync();

    private bool CanExportPalette() => !State.Document.Palette.IsEmpty;
}
