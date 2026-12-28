using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using PressToShape.App.Localization;
using PressToShape.Core.IO;

namespace PressToShape.App.Services;

/// <summary>
/// The platform's file pickers, opened over the main window. A picker that is not available gives <c>null</c>, which the callers treat like Cancel.
/// A picked file with a local path gives that path. A file without one (Android) gives a reference from the <see cref="StorageFileRegistry"/>,
/// or <c>null</c> if there is no registry.
/// </summary>
internal sealed class AvaloniaFileDialogs : IFileDialogs
{
    private readonly Func<TopLevel?> _owner;
    private readonly ILocalizer _localizer;
    private readonly StorageFileRegistry? _registry;

    public AvaloniaFileDialogs(Func<TopLevel?> owner, ILocalizer localizer, StorageFileRegistry? registry = null)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _registry = registry;
    }

    public async Task<string?> PickProjectToOpenAsync()
    {
        if (_owner()?.StorageProvider is not { CanOpen: true } storage)
        {
            return null;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = _localizer.T("Open drawing"),
            AllowMultiple = false,
            FileTypeFilter = [new(_localizer.T("Drawings")) { Patterns = ["*.p2s", "*.svg", "*.svgz"] }, AllFilesType()],
        });

        return files.Select(ResultOf).FirstOrDefault(p => p is not null);
    }

    public Task<IReadOnlyList<string>> PickImagesAsync() => PickManyAsync(_localizer.T("Import Image"), PictureFileType());

    public Task<IReadOnlyList<string>> PickForDrawingAsync()
    {
        var pictures = PictureFileType();
        return PickManyAsync(_localizer.T("Import"), new(_localizer.T("Pictures and SVG files"))
        {
            Patterns = [.. pictures.Patterns ?? [], "*.svg", "*.svgz"],
            MimeTypes = [.. pictures.MimeTypes ?? [], "image/svg+xml", "image/svg+xml-compressed", "application/gzip"],
            AppleUniformTypeIdentifiers = pictures.AppleUniformTypeIdentifiers,
        });
    }

    private async Task<IReadOnlyList<string>> PickManyAsync(string title, FilePickerFileType type)
    {
        if (_owner()?.StorageProvider is not { CanOpen: true } storage)
        {
            return [];
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = true,
            FileTypeFilter = [type, AllFilesType()],
        });

        return [.. files.Select(ResultOf).OfType<string>()];
    }

    // No MIME types: Android would filter by them, and a drawing has none, so it could not be picked.
    public async Task<IReadOnlyList<string>> PickImportAsync()
    {
        if (_owner()?.StorageProvider is not { CanOpen: true } storage)
        {
            return [];
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = _localizer.T("Import"),
            AllowMultiple = true,
            FileTypeFilter =
            [
                new(_localizer.T("Drawings and pictures")) { Patterns = ["*.p2s", "*.svg", "*.svgz", "*.png", "*.jpg", "*.jpeg", "*.webp"] },
                AllFilesType(),
            ],
        });

        return [.. files.Select(ResultOf).OfType<string>()];
    }

    // No MIME types, as for the gallery import: Android would hide the palette files.
    public async Task<string?> PickPaletteToOpenAsync()
    {
        if (_owner()?.StorageProvider is not { CanOpen: true } storage)
        {
            return null;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = _localizer.T("Import palette"),
            AllowMultiple = false,
            FileTypeFilter = [new(_localizer.T("Palette files")) { Patterns = ["*.gpl", "*.hex"] }, AllFilesType()],
        });

        return files.Select(ResultOf).FirstOrDefault(p => p is not null);
    }

    public async Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)
    {
        if (_owner()?.StorageProvider is not { CanSave: true } storage)
        {
            return null;
        }

        var result = await storage.SaveFilePickerWithResultAsync(BuildPaletteSaveOptions(
            _localizer.T("Export palette"),
            baseName,
            hasPaths: _registry is null,
            new(_localizer.T("GIMP palette")) { Patterns = ["*.gpl"] },
            new(_localizer.T("HEX color list")) { Patterns = ["*.hex"] }));

        return result.File is { } file && ResultOf(file) is { } path ? new(path, FormatOf(result.SelectedFileType)) : null;
    }

    /// <summary>
    /// The options of the palette save picker. There is no default extension, which would add <c>.gpl</c> although HEX was chosen. Where files have
    /// paths, the suggested name has no ending either, so the chosen type decides. The Android picker has no list of types, so there the name ends in
    /// <c>.gpl</c> and the user changes it to <c>.hex</c>.
    /// </summary>
    internal static FilePickerSaveOptions BuildPaletteSaveOptions(string title, string baseName, bool hasPaths, FilePickerFileType gpl, FilePickerFileType hex) => new()
    {
        Title = title,
        SuggestedFileName = hasPaths ? baseName : baseName + ".gpl",
        ShowOverwritePrompt = true,
        FileTypeChoices = [gpl, hex],
    };

    /// <summary>The palette format of a chosen file type, or <c>null</c> if the platform did not tell the type.</summary>
    internal static PaletteFormat? FormatOf(FilePickerFileType? type) => type?.Patterns switch
    {
        ["*.gpl"] => PaletteFormat.Gpl,
        ["*.hex"] => PaletteFormat.Hex,
        _ => null,
    };

    public Task<string?> PickProjectToSaveAsync(string suggestedFileName) =>
        PickToSaveAsync(_localizer.T("Save drawing"), suggestedFileName, "p2s", ProjectFileType());

    public Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format) =>
        PickToSaveAsync(_localizer.T("Export"), suggestedFileName, format.Extension()[1..], ExportFileType(format));

    private async Task<string?> PickToSaveAsync(string title, string suggestedFileName, string extension, FilePickerFileType fileType)
    {
        if (_owner()?.StorageProvider is not { CanSave: true } storage)
        {
            return null;
        }

        var file = await storage.SaveFilePickerAsync(BuildSaveOptions(title, suggestedFileName, extension, fileType));

        return file is null ? null : ResultOf(file);
    }

    /// <summary>
    /// The options of the save picker. The default extension is left out when the suggested name has it already, because the Android
    /// picker adds it a second time ("plan.p2s.p2s").
    /// </summary>
    internal static FilePickerSaveOptions BuildSaveOptions(string title, string suggestedFileName, string extension, FilePickerFileType fileType) => new()
    {
        Title = title,
        SuggestedFileName = suggestedFileName,
        DefaultExtension = suggestedFileName.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase) ? null : extension,
        ShowOverwritePrompt = true,
        FileTypeChoices = [fileType],
    };

    /// <summary>The local path if there is one, otherwise the registry reference if there is a registry, otherwise <c>null</c>.</summary>
    internal static string? ChooseReference(string? localPath, Func<string>? register) => localPath ?? register?.Invoke();

    private string? ResultOf(IStorageFile file) =>
        ChooseReference(file.TryGetLocalPath(), _registry is null ? null : () => _registry.Register(file));

    private FilePickerFileType ProjectFileType() => new(_localizer.T("PressToShape drawing")) { Patterns = ["*.p2s"] };

    private FilePickerFileType ExportFileType(ExportFormat format)
    {
        var (name, mimeType) = format switch
        {
            ExportFormat.Jpeg => (_localizer.T("JPEG image"), "image/jpeg"),
            ExportFormat.Webp => (_localizer.T("WebP image"), "image/webp"),
            ExportFormat.Svg => (_localizer.T("SVG image"), "image/svg+xml"),
            ExportFormat.Pdf => (_localizer.T("PDF document"), "application/pdf"),
            _ => (_localizer.T("PNG image"), "image/png"),
        };
        return new(name) { Patterns = ["*" + format.Extension()], MimeTypes = [mimeType] };
    }

    private FilePickerFileType PictureFileType() => new(_localizer.T("Pictures"))
    {
        Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp"],
        MimeTypes = ["image/png", "image/jpeg", "image/webp"],
    };

    private FilePickerFileType AllFilesType() => new(_localizer.T("All files")) { Patterns = ["*"] };
}
