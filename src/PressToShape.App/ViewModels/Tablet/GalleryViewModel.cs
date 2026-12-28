using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.Images;
using PressToShape.Core.IO;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The gallery of the tablet layout: the drawings of the library, the last changed first, with New, Import and what can be done with a
/// drawing. Opening and creating are done by the shell.
/// </summary>
internal sealed partial class GalleryViewModel : LocalizedViewModel
{
    /// <summary>The longer side of a thumbnail in pixels.</summary>
    public const int ThumbnailSide = 320;

    private const string ProjectExtension = ".p2s";

    private readonly IDrawingLibrary _library;
    private readonly IFileStore _files;
    private readonly IFileDialogs _dialogs;
    private readonly IMessageDialogs _messages;
    private readonly MessageDialogHost _questions;
    private readonly IDocumentExporter _exporter;
    private readonly IPictureImporter _pictures;
    private readonly Func<Guid, string, Task> _open;
    private readonly Func<Task> _create;
    private readonly List<(Guid Id, UnreadableCopy Copy)> _copies = [];
    private readonly IPaletteStore? _palettes;
    private readonly SvgLoader _svg;
    private int _listing;

    public GalleryViewModel(
        ILocalizer localizer,
        IDrawingLibrary library,
        IFileStore files,
        IFileDialogs dialogs,
        IMessageDialogs messages,
        MessageDialogHost questions,
        IDocumentExporter exporter,
        Func<Guid, string, Task> open,
        Func<Task> create,
        RenameDialogHost? renameHost = null,
        IPictureImporter? pictures = null,
        IPaletteStore? palettes = null,
        SvgLoader? svg = null)
        : base(localizer)
    {
        _library = library ?? throw new ArgumentNullException(nameof(library));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _questions = questions ?? throw new ArgumentNullException(nameof(questions));
        _exporter = exporter ?? throw new ArgumentNullException(nameof(exporter));
        _open = open ?? throw new ArgumentNullException(nameof(open));
        _create = create ?? throw new ArgumentNullException(nameof(create));
        RenameHost = renameHost ?? new RenameDialogHost();
        _pictures = pictures ?? new PictureImporter();
        _palettes = palettes;
        _svg = svg ?? new SvgLoader(new AvaloniaTextMeasurer(), _pictures, localizer);
    }

    /// <summary>Whether the gallery covers the editor.</summary>
    [ObservableProperty]
    public partial bool IsOpen { get; set; }

    public ObservableCollection<GalleryItemViewModel> Items { get; } = [];

    public bool IsEmpty => Items.Count == 0;

    public RenameDialogHost RenameHost { get; }

    /// <summary>Done when the thumbnails of the last listing are made.</summary>
    public Task Thumbnails { get; private set; } = Task.CompletedTask;

    /// <summary>The name for a new drawing: "Untitled", "Untitled 2", and so on.</summary>
    public string NextUntitledName()
    {
        try
        {
            return DrawingNames.Unique(Localizer.T("Untitled"), Names(null));
        }
        catch (Exception ex) when (IsStorageFailure(ex))
        {
            return Localizer.T("Untitled");
        }
    }

    /// <summary>The wanted name for a new drawing, with a number if another drawing has it already.</summary>
    public string UniqueName(string wanted)
    {
        try
        {
            return DrawingNames.Unique(wanted, Names(null));
        }
        catch (Exception ex) when (IsStorageFailure(ex))
        {
            return wanted;
        }
    }

    /// <summary>Shows these recovery copies as drawings that can only be deleted, from the next listing on.</summary>
    public void AddUnreadableCopies(IEnumerable<UnreadableCopy> copies) => _copies.AddRange(copies.Select(copy => (Guid.NewGuid(), copy)));

    /// <summary>Lets go of the recovery copies and keeps them.</summary>
    public void ReleaseCopies()
    {
        foreach (var (_, copy) in _copies)
        {
            copy.Copy.Dispose();
        }

        _copies.Clear();
    }

    /// <summary>Lists the drawings again. Thumbnails that are missing are made afterwards, see <see cref="Thumbnails"/>.</summary>
    public async Task RefreshAsync()
    {
        var listing = ++_listing;
        List<(DrawingEntry Entry, string Name, byte[]? Thumbnail)> found;
        try
        {
            found = await Task.Run(Load);
        }
        catch (Exception ex) when (IsStorageFailure(ex))
        {
            Items.Clear();
            NotifyItemsChanged();
            await ShowFailureAsync();
            return;
        }

        if (listing != _listing)
        {
            return;
        }

        var ticked = TickedIds();
        Items.Clear();
        var stale = new List<(GalleryItemViewModel Item, DrawingEntry Entry)>();
        foreach (var (entry, name, thumbnail) in found)
        {
            var item = new GalleryItemViewModel(Localizer, entry, name, OpenAsync, RenameAsync, DuplicateAsync, SaveCopyAsync, DeleteAsync)
            {
                Thumbnail = thumbnail,
            };
            Show(item, ticked);
            if (entry.IsReadable && !entry.IsThumbnailCurrent)
            {
                stale.Add((item, entry));
            }
        }

        foreach (var (id, copy) in _copies)
        {
            Show(ItemOf(id, copy), ticked);
        }

        NotifyItemsChanged();
        Thumbnails = MakeThumbnailsAsync(stale, listing);
    }

    protected override void OnLanguageRefreshed()
    {
        foreach (var item in Items)
        {
            item.RefreshTexts();
        }

        OnPropertyChanged(nameof(SelectionText));
    }

    [RelayCommand]
    private Task NewAsync() => _create();

    [RelayCommand]
    private async Task ImportAsync()
    {
        IReadOnlyList<string> paths;
        try
        {
            paths = await _dialogs.PickImportAsync();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _messages.ShowErrorAsync(Localizer.T("The file dialog could not be used."));
            return;
        }

        foreach (var path in paths)
        {
            try
            {
                await ImportFileAsync(path);
            }
            finally
            {
                // The picked file is only read once.
                _files.Release(path);
            }
        }
    }

    // What the file is decides its content, not its name: a picture or an SVG becomes a new drawing, everything else must be a drawing.
    private async Task ImportFileAsync(string path)
    {
        var fileName = path[(path.LastIndexOfAny(['/', '\\']) + 1)..];
        byte[] bytes;
        ProjectFileResult result;
        try
        {
            bytes = await _files.ReadAllBytesAsync(path, PictureImporter.MaxFileBytes);
            if (await Task.Run(() => SvgLoader.IsSvg(bytes)))
            {
                await AddSvgAsync(fileName, bytes);
                return;
            }

            var picture = await _pictures.ImportAsync(bytes);
            if (picture.Picture is { } data)
            {
                await ImportPictureAsync(fileName, data);
                return;
            }

            if (picture.Error != PictureImportError.Unsupported)
            {
                await ShowOpenErrorAsync(fileName, ImageImport.ReasonOf(Localizer, picture.Error!.Value));
                return;
            }

            if (bytes.LongLength > ProjectFile.MaxBytes)
            {
                throw new InvalidDataException("The file is too large.");
            }

            result = await Task.Run(() => ProjectFile.Read(bytes));
        }
        catch (InvalidDataException)
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The file is too large."));
            return;
        }
        catch (Exception ex) when (IsStorageFailure(ex))
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The file could not be read."));
            return;
        }

        if (result.Document is null)
        {
            await ShowOpenErrorAsync(fileName, ProjectFileReasons.Of(Localizer, result.Error));
            return;
        }

        await AddDrawingFileAsync(fileName, bytes);
    }

    /// <summary>
    /// Adds a drawing that another app asked to open, as Import does. Returns what it is in the library, or <c>null</c> if it was not
    /// added; the user was told why.
    /// </summary>
    public async Task<(Guid Id, string Name)?> AddSharedDrawingAsync(SharedDrawing drawing)
    {
        ArgumentNullException.ThrowIfNull(drawing);

        var fileName = string.IsNullOrWhiteSpace(drawing.Name) ? Localizer.T("Untitled") : drawing.Name;
        if (drawing.IsTooLarge)
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The file is too large."));
            return null;
        }

        if (drawing.Content is not { } bytes)
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The file could not be read."));
            return null;
        }

        if (await Task.Run(() => SvgLoader.IsSvg(bytes)))
        {
            return await AddSvgAsync(fileName, bytes);
        }

        var result = await Task.Run(() => ProjectFile.Read(bytes));
        if (result.Document is null)
        {
            await ShowOpenErrorAsync(fileName, ProjectFileReasons.Of(Localizer, result.Error));
            return null;
        }

        return await AddDrawingFileAsync(fileName, bytes);
    }

    // An SVG becomes a drawing of its own, named after the file.
    private async Task<(Guid Id, string Name)?> AddSvgAsync(string fileName, byte[] bytes)
    {
        var read = await _svg.ReadAsync(bytes);
        if (read.Error is { } error)
        {
            await ShowOpenErrorAsync(fileName, _svg.ReasonOf(error));
            return null;
        }

        var drawing = PaletteLibrary.ForNewDrawing(read.ToDocument(Localizer.T("Layer 1")), _palettes, Localizer);
        var written = await Task.Run(() => ProjectFile.Fits(drawing) ? ProjectFile.Write(drawing) : null);
        if (written is null)
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The drawing would get too large to be saved."));
            return null;
        }

        var added = await AddAsync(Path.GetFileNameWithoutExtension(fileName), written);
        if (added is not null && _svg.MessageOf(read.Notes, fileName) is { } message)
        {
            await _messages.ShowErrorAsync(message);
        }

        return added;
    }

    // The drawing is named after the file, without its extension.
    private Task<(Guid Id, string Name)?> AddDrawingFileAsync(string fileName, byte[] bytes) =>
        AddAsync(fileName.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase) ? fileName[..^ProjectExtension.Length] : fileName, bytes);

    private async Task ImportPictureAsync(string fileName, PictureData picture)
    {
        var drawing = PaletteLibrary.ForNewDrawing(PictureDrawing.Create(Localizer.T("Layer 1"), [picture]), _palettes, Localizer);
        var bytes = await Task.Run(() => ProjectFile.Fits(drawing) ? ProjectFile.Write(drawing) : null);
        if (bytes is null)
        {
            await ShowOpenErrorAsync(fileName, Localizer.T("The drawing would get too large to be saved."));
            return;
        }

        await AddAsync(Path.GetFileNameWithoutExtension(fileName), bytes);
    }

    private async Task<(Guid Id, string Name)?> AddAsync(string wanted, byte[] bytes)
    {
        var name = string.IsNullOrWhiteSpace(wanted) ? Localizer.T("Untitled") : wanted;
        (Guid, string)? added = null;
        await ChangeLibraryAsync(() =>
        {
            var unique = DrawingNames.Unique(name, Names(null));
            added = (_library.Create(unique, bytes), unique);
        });
        return added;
    }

    private GalleryItemViewModel ItemOf(Guid id, UnreadableCopy copy)
    {
        var entry = new DrawingEntry(id, copy.Name, copy.WrittenAt ?? default, IsThumbnailCurrent: true, IsReadable: false);
        return new GalleryItemViewModel(
            Localizer, entry, copy.Name ?? Localizer.T("Untitled"), OpenAsync, RenameAsync, DuplicateAsync, SaveCopyAsync, item => DeleteCopyAsync(copy, item));
    }

    private async Task DeleteCopyAsync(UnreadableCopy copy, GalleryItemViewModel item)
    {
        if (await _questions.ShowAsync(MessageDialogViewModel.ForDeleteDrawing(Localizer, item.Name)) != 1)
        {
            return;
        }

        copy.Copy.Delete();
        copy.Copy.Dispose();
        _copies.RemoveAll(held => held.Copy == copy);
        await RefreshAsync();
    }

    private async Task OpenAsync(GalleryItemViewModel item) => await _open(item.Id, item.Name);

    private async Task RenameAsync(GalleryItemViewModel item)
    {
        var dialog = new RenameViewModel(item.Name);
        await RenameHost.ShowAsync(dialog);
        if (dialog.IsConfirmed)
        {
            await ChangeLibraryAsync(() => _library.SetName(item.Id, DrawingNames.Unique(dialog.Name, Names(item.Id))));
        }
    }

    private Task DuplicateAsync(GalleryItemViewModel item) =>
        ChangeLibraryAsync(() => _library.Duplicate(item.Id, DrawingNames.Unique(item.Name, Names(null))));

    private async Task SaveCopyAsync(GalleryItemViewModel item)
    {
        var suggested = item.Name.Replace('/', '-').Replace('\\', '-') + ProjectExtension;
        string? chosen;
        try
        {
            chosen = await _dialogs.PickProjectToSaveAsync(suggested);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _messages.ShowErrorAsync(Localizer.T("The file dialog could not be used."));
            return;
        }

        if (chosen is null)
        {
            return;
        }

        var path = StorageFileRegistry.IsReference(chosen) || chosen.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase)
            ? chosen
            : chosen + ProjectExtension;
        try
        {
            var bytes = await Task.Run(() => _library.Read(item.Id));
            await _files.WriteAllBytesAtomicAsync(path, bytes);
        }
        catch (Exception ex) when (IsStorageFailure(ex) || ex is InvalidDataException)
        {
            await _messages.ShowErrorAsync(string.Format(
                Localizer.Culture,
                Localizer.T("Could not save “{0}”. {1}"),
                item.Name,
                Localizer.T("The file could not be written. Check the folder, the permissions and the free space.")));
        }
        finally
        {
            _files.Release(path);
        }
    }

    private async Task DeleteAsync(GalleryItemViewModel item)
    {
        if (await _questions.ShowAsync(MessageDialogViewModel.ForDeleteDrawing(Localizer, item.Name)) == 1)
        {
            await ChangeLibraryAsync(() => _library.Delete(item.Id));
        }
    }

    // Runs a change on a pool thread and shows the drawings as they are afterwards, also when it failed.
    private async Task ChangeLibraryAsync(Action change)
    {
        var failed = false;
        try
        {
            await Task.Run(change);
        }
        catch (Exception ex) when (IsStorageFailure(ex) || ex is InvalidDataException)
        {
            failed = true;
        }

        await RefreshAsync();
        if (failed)
        {
            await ShowFailureAsync();
        }
    }

    // A drawing whose name was lost gets the next free one.
    private List<(DrawingEntry, string, byte[]?)> Load()
    {
        var entries = _library.List().OrderByDescending(entry => entry.ChangedAt).ToList();
        var names = entries.Select(entry => entry.Name).OfType<string>().ToList();
        var found = new List<(DrawingEntry, string, byte[]?)>(entries.Count);
        foreach (var entry in entries)
        {
            var name = entry.Name;
            if (name is null)
            {
                name = DrawingNames.Unique(Localizer.T("Untitled"), names);
                names.Add(name);
                _library.SetName(entry.Id, name);
            }

            found.Add((entry, name, _library.ReadThumbnail(entry.Id)));
        }

        return found;
    }

    private IEnumerable<string> Names(Guid? except) =>
        _library.List().Where(entry => entry.Id != except).Select(entry => entry.Name).OfType<string>();

    // One after the other. The exporter is called on the UI context, reading and parsing are not.
    private async Task MakeThumbnailsAsync(IReadOnlyList<(GalleryItemViewModel Item, DrawingEntry Entry)> stale, int listing)
    {
        foreach (var (item, entry) in stale)
        {
            if (listing != _listing)
            {
                return;
            }

            try
            {
                var document = await Task.Run(() => ProjectFile.Read(_library.Read(entry.Id)).Document);
                if (document is null)
                {
                    item.IsReadable = false;
                    continue;
                }

                var png = await _exporter.ExportAsync(document, ThumbnailOptions(document));
                await Task.Run(() => _library.WriteThumbnail(entry.Id, png, entry.ChangedAt));
                item.Thumbnail = png;
            }
            catch (InvalidDataException)
            {
                item.IsReadable = false;
            }
            catch (Exception ex) when (ex is ExportFailedException || IsStorageFailure(ex))
            {
                // The tile keeps what it has. The next listing tries again.
            }
        }
    }

    private static ExportOptions ThumbnailOptions(Document document)
    {
        var scale = ThumbnailSide / Math.Max(document.ArtboardWidth, document.ArtboardHeight);
        return new ExportOptions(
            ExportFormat.Png,
            Math.Max(1, (int)Math.Round(document.ArtboardWidth * scale)),
            Math.Max(1, (int)Math.Round(document.ArtboardHeight * scale)),
            Transparent: false,
            Quality: 100,
            // The gallery shows a drawing as its maker sees it, sketches too.
            IncludeSketches: true);
    }

    private Task ShowOpenErrorAsync(string fileName, string reason) =>
        _messages.ShowErrorAsync(string.Format(Localizer.Culture, Localizer.T("Could not open “{0}”. {1}"), fileName, reason));

    private Task ShowFailureAsync() => _messages.ShowErrorAsync(Localizer.T("The operation could not be done."));

    private static bool IsStorageFailure(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or SecurityException;
}
