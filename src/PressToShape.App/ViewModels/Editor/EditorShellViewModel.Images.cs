using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Services;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

// Importing pictures and SVG files, and cropping images.
internal abstract partial class EditorShellViewModel
{
    private readonly IFileStore _imageFiles;
    private readonly IFileDialogs _imageDialogs;

    /// <summary>Puts pictures into the drawing. Paste, drop and the platform hooks use it too.</summary>
    public ImageImport Images { get; }

    /// <summary>Imports the files of these paths. Each path is released when it was read.</summary>
    public Task<bool> ImportImagesAsync(IReadOnlyList<string> paths, (double X, double Y)? center = null) =>
        Images.ImportAsync([.. paths.Select(Source)], center);

    [RelayCommand(CanExecute = nameof(CanImportImage))]
    private async Task ImportImageAsync()
    {
        var paths = await _imageDialogs.PickForDrawingAsync();
        if (paths.Count > 0)
        {
            Canvas.CommitTextEditCommand.Execute(null);
            await ImportImagesAsync(paths);
        }
    }

    private bool CanImportImage() => Images.CanImport;

    private async Task LoadReferenceAsync()
    {
        var paths = await _imageDialogs.PickImagesAsync();
        if (paths.Count == 0)
        {
            return;
        }

        // A layer takes one reference, so the first file counts.
        foreach (var path in paths.Skip(1))
        {
            _imageFiles.Release(path);
        }

        if (await Images.ReadReferenceAsync(Source(paths[0])) is { } picture)
        {
            new SketchReferenceEditor(State).Load(picture);
        }
    }

    [RelayCommand(CanExecute = nameof(CanCropImage))]
    private void CropImage() => State.BeginCrop();

    private bool CanCropImage() => State.CanCrop;

    private PictureSource Source(string path) => new(Path.GetFileName(path), async () =>
    {
        try
        {
            return await _imageFiles.ReadAllBytesAsync(path, PictureImporter.MaxFileBytes);
        }
        finally
        {
            _imageFiles.Release(path);
        }
    });
}
