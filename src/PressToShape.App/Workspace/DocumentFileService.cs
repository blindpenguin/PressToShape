using System;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Editor;
using PressToShape.Core.Documents;
using PressToShape.Core.IO;

namespace PressToShape.App.Workspace;

/// <summary>
/// The file actions of the File menu: New, Open, Open Recent, Save, Save As, Export, and the question what to do
/// with unsaved changes. It works through interfaces for files, dialogs and messages, so it is tested without a UI.
/// Parsing and serializing run off the calling (UI) context, and the file store does its reading and writing without blocking it.
/// State changes happen on the calling context.
/// </summary>
internal sealed class DocumentFileService
{
    private const string ProjectExtension = ".p2s";

    private readonly EditorState _state;
    private readonly DocumentSession _session;
    private readonly RecentFiles _recent;
    private readonly IFileStore _files;
    private readonly IFileDialogs _dialogs;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Action _fitToWindow;
    private readonly Action? _finishEditing;
    private readonly INewDocumentDialogs? _newDocumentDialogs;
    private readonly ExportServices? _export;
    private readonly IPaletteStore? _palettes;
    private readonly SvgLoader _svg;
    private bool _newDialogOpen;

    // The name of the SVG file the drawing was made from. It has no file of its own, but a save dialog suggests this name.
    private string? _importedName;

    public DocumentFileService(
        EditorState state,
        DocumentSession session,
        RecentFiles recent,
        IFileStore files,
        IFileDialogs dialogs,
        IMessageDialogs messages,
        ILocalizer localizer,
        Action fitToWindow,
        INewDocumentDialogs? newDocumentDialogs = null,
        Action? finishEditing = null,
        ExportServices? export = null,
        IPaletteStore? palettes = null,
        SvgLoader? svg = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _recent = recent ?? throw new ArgumentNullException(nameof(recent));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _fitToWindow = fitToWindow ?? throw new ArgumentNullException(nameof(fitToWindow));
        _newDocumentDialogs = newDocumentDialogs;
        _finishEditing = finishEditing;
        _export = export;
        _palettes = palettes;
        _svg = svg ?? new SvgLoader(new AvaloniaTextMeasurer(), new PictureImporter(), localizer);
    }

    /// <summary>
    /// Makes sure unsaved changes may be dropped: returns true without a question if there are none. Otherwise it asks.
    /// Save returns true only if the save worked, Don't save returns true, Cancel returns false.
    /// </summary>
    public async Task<bool> ConfirmDiscardAsync()
    {
        // A text that is still being typed is not in the document yet. A shortcut or the window's close button leaves it that way.
        _finishEditing?.Invoke();
        if (!_session.IsDirty)
        {
            return true;
        }

        var name = _session.Path is null ? _localizer.T("Untitled") : _session.DisplayName;
        return await _messages.AskUnsavedChangesAsync(name) switch
        {
            UnsavedChoice.Save => await SaveAsync(),
            UnsavedChoice.DontSave => true,
            _ => false,
        };
    }

    /// <summary>
    /// The New command: asks about unsaved changes, then shows the new document dialog. Without a dialog service it replaces the document by an
    /// empty one of the default size. Does nothing while the dialog is already open.
    /// </summary>
    public async Task NewAsync()
    {
        if (_newDialogOpen || !await ConfirmDiscardAsync())
        {
            return;
        }

        if (_newDocumentDialogs is null)
        {
            ReplaceWithNewDocument(null);
            return;
        }

        await ShowNewDocumentDialogAsync();
    }

    /// <summary>Gives the name of a document without a file, for the suggested file names. Without it the name is "Untitled".</summary>
    public Func<string?>? NameWithoutFile { get; set; }

    /// <summary>
    /// Shows the new document dialog for a size only, without "Open file" and the recent files. Returns the chosen size, or <c>null</c> when
    /// the dialog was closed or is open already. Nothing changes.
    /// </summary>
    public async Task<(double Width, double Height)?> AskNewSizeAsync()
    {
        if (_newDocumentDialogs is null || _newDialogOpen)
        {
            return null;
        }

        _newDialogOpen = true;
        try
        {
            var viewModel = new NewDocumentViewModel(_localizer, _recent, OpenPickedWithoutAskingAsync, OpenPathWithoutAskingAsync) { OffersFiles = false };
            await _newDocumentDialogs.ShowAsync(viewModel);
            return viewModel.Outcome == NewDocumentOutcome.Created ? (viewModel.CreatedWidth, viewModel.CreatedHeight) : null;
        }
        finally
        {
            _newDialogOpen = false;
        }
    }

    /// <summary>Shows a document that has no file, as saved and with a fresh history.</summary>
    public void Show(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var previous = _session.Path;
        _importedName = null;
        _state.ReplaceDocument(document);
        _session.Reset(null, _state.Document);
        ReleaseUnlessCurrent(previous);
        _fitToWindow();
    }

    /// <summary>
    /// Shows the new document dialog without asking about unsaved changes (the caller did, or there is nothing to lose, as at start-up).
    /// A chosen size replaces the document, an opened file is already loaded, a closed dialog changes nothing. Does nothing without a dialog
    /// service or while the dialog is open.
    /// </summary>
    public async Task ShowNewDocumentDialogAsync()
    {
        if (_newDocumentDialogs is null || _newDialogOpen)
        {
            return;
        }

        _newDialogOpen = true;
        try
        {
            var viewModel = new NewDocumentViewModel(_localizer, _recent, OpenPickedWithoutAskingAsync, OpenPathWithoutAskingAsync);
            await _newDocumentDialogs.ShowAsync(viewModel);
            if (viewModel.Outcome == NewDocumentOutcome.Created)
            {
                ReplaceWithNewDocument((viewModel.CreatedWidth, viewModel.CreatedHeight));
            }
        }
        finally
        {
            _newDialogOpen = false;
        }
    }

    /// <summary>Shows an empty document with a single layer, of the default size when no size is given.</summary>
    public void ReplaceWithNewDocument((double Width, double Height)? size)
    {
        var document = PaletteLibrary.ForNewDrawing(Document.Create(_localizer.T("Layer 1")), _palettes, _localizer);
        if (size is { } chosen)
        {
            document = document.WithArtboardSize(chosen.Width, chosen.Height);
        }

        Show(document);
    }

    // The new document dialog asks for a file after the question about unsaved changes was answered, so these do not ask again.
    private async Task<bool> OpenPickedWithoutAskingAsync()
    {
        var chosen = await PickAsync(_dialogs.PickProjectToOpenAsync);
        return chosen is not null && await OpenFileAsync(chosen);
    }

    private Task<bool> OpenPathWithoutAskingAsync(string path) =>
        string.IsNullOrWhiteSpace(path) ? Task.FromResult(false) : OpenFileAsync(path);

    /// <summary>Opens a file the app was started with. Nothing is asked, as there is nothing to lose yet. A failure is told.</summary>
    public Task<bool> OpenStartFileAsync(string path) => OpenPathWithoutAskingAsync(path);

    /// <summary>Asks for a project file and opens it, after the unsaved-changes question.</summary>
    public async Task OpenAsync()
    {
        if (!await ConfirmDiscardAsync())
        {
            return;
        }

        var chosen = await PickAsync(_dialogs.PickProjectToOpenAsync);
        if (chosen is not null)
        {
            await OpenFileAsync(chosen);
        }
    }

    /// <summary>Opens a file from the recent list, after the unsaved-changes question.</summary>
    public async Task OpenRecentAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !await ConfirmDiscardAsync())
        {
            return;
        }

        await OpenFileAsync(path);
    }

    /// <summary>Shows a recovered drawing: unsaved, with a fresh history, belonging to the given file if there is one.</summary>
    public void Restore(Document document, string? path, string? fileHash)
    {
        ArgumentNullException.ThrowIfNull(document);

        var previous = _session.Path;
        _importedName = null;
        _state.ReplaceDocument(document);
        _session.Restore(path, fileHash);
        ReleaseUnlessCurrent(previous);
        _fitToWindow();
    }

    /// <summary>Saves to the document's file, or asks for one if it has none. Returns whether the document was saved.</summary>
    public async Task<bool> SaveAsync()
    {
        if (_session.Path is not { } path)
        {
            return await SaveAsAsync();
        }

        if (_session.ChecksFileBeforeSave && await HasFileChangedAsync(path))
        {
            return await _messages.AskOverwriteChangedAsync(_session.DisplayName) switch
            {
                OverwriteChoice.Overwrite => await WriteProjectAsync(path),
                OverwriteChoice.SaveAs => await SaveAsAsync(),
                _ => false,
            };
        }

        return await WriteProjectAsync(path);
    }

    // A missing file can be written without harm. One that cannot be read may hold other content, so it counts as changed.
    private async Task<bool> HasFileChangedAsync(string path)
    {
        try
        {
            var bytes = await _files.ReadAllBytesAsync(path, ProjectFile.MaxBytes);
            return Hash(bytes) != _session.FileHash;
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return false;
        }
        catch (Exception ex) when (ex is InvalidDataException || IsFileFailure(ex))
        {
            return true;
        }
    }

    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    /// <summary>Asks for a file and saves to it. Returns whether the document was saved (false if cancelled or failed).</summary>
    public async Task<bool> SaveAsAsync()
    {
        var suggested = SuggestedName(ProjectExtension);
        var chosen = await PickAsync(() => _dialogs.PickProjectToSaveAsync(suggested));
        return chosen is not null && await WriteProjectAsync(WithExtension(chosen, ProjectExtension));
    }

    /// <summary>Asks for a file and writes the document to it. The document does not become connected to that file.</summary>
    public async Task SaveCopyAsync()
    {
        // A text that is still being typed belongs into the copy.
        _finishEditing?.Invoke();
        var document = _state.Document;
        var suggested = SuggestedName(ProjectExtension);
        var chosen = await PickAsync(() => _dialogs.PickProjectToSaveAsync(suggested));
        if (chosen is null)
        {
            return;
        }

        var path = WithExtension(chosen, ProjectExtension);
        try
        {
            if (ProjectFile.TryWrite(document) is { } bytes)
            {
                await _files.WriteAllBytesAtomicAsync(path, bytes);
            }
            else
            {
                await ShowTooLargeAsync(path);
            }
        }
        catch (Exception ex) when (IsFileFailure(ex))
        {
            await _messages.ShowErrorAsync(Format(_localizer.T("Could not save “{0}”. {1}"), FileName(path), WriteReason()));
        }
        finally
        {
            ReleaseUnlessCurrent(path);
        }
    }

    /// <summary>
    /// Asks what to export, then for a file, and writes the artboard to it. The document's file and unsaved state do not change.
    /// </summary>
    public async Task ExportAsync()
    {
        if (_export is not { } export)
        {
            return;
        }

        // A text that is still being typed belongs into the export.
        _finishEditing?.Invoke();
        var document = _state.Document;
        var dialog = new ExportViewModel(_localizer, export.Settings, export.Exporter, document);
        await export.Dialogs.ShowAsync(dialog);
        dialog.Stop();
        if (!dialog.IsConfirmed)
        {
            return;
        }

        var options = dialog.Options;
        var extension = options.Format.Extension();
        var suggested = SuggestedName(extension);
        var chosen = await PickAsync(() => _dialogs.PickExportAsync(suggested, options.Format));
        if (chosen is null)
        {
            return;
        }

        var path = WithExtension(chosen, extension);
        try
        {
            var bytes = await export.Exporter.ExportAsync(document, options);
            await _files.WriteAllBytesAtomicAsync(path, bytes);
        }
        catch (ExportFailedException)
        {
            var reason = options.Format.HasSize()
                ? _localizer.T("The picture could not be made. Try a smaller size.")
                : _localizer.T("The file could not be made.");
            await _messages.ShowErrorAsync(Format(_localizer.T("Could not export “{0}”. {1}"), FileName(path), reason));
        }
        catch (Exception ex) when (IsFileFailure(ex))
        {
            await _messages.ShowErrorAsync(Format(_localizer.T("Could not export “{0}”. {1}"), FileName(path), WriteReason()));
        }
        finally
        {
            // An export file never becomes the document's file, and the next export asks again.
            ReleaseUnlessCurrent(path);
        }
    }

    // Opening replaces the document's file, so the previous file is released. If opening fails, the picked file is released instead.
    private async Task<bool> OpenFileAsync(string path)
    {
        var previous = _session.Path;
        var opened = await TryOpenFileAsync(path);
        if (opened)
        {
            ReleaseUnlessCurrent(previous);
        }

        // The picked file is not current after a failure, nor after an SVG, which is read into a drawing without a file.
        ReleaseUnlessCurrent(path);
        return opened;
    }

    // Nothing changes unless the whole file was read and is valid.
    private async Task<bool> TryOpenFileAsync(string path)
    {
        ProjectFileResult? result = null;
        string hash = string.Empty;
        byte[] bytes;
        try
        {
            bytes = await _files.ReadAllBytesAsync(path, ProjectFile.MaxBytes);
            if (!await Task.Run(() => SvgLoader.IsSvg(bytes)))
            {
                (result, hash) = await Task.Run(() => (ProjectFile.Read(bytes), Hash(bytes)));
            }
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            _recent.Remove(path);
            await ShowOpenErrorAsync(path, _localizer.T("The file was not found."));
            return false;
        }
        catch (InvalidDataException)
        {
            await ShowOpenErrorAsync(path, _localizer.T("The file is too large."));
            return false;
        }
        catch (Exception ex) when (IsFileFailure(ex))
        {
            await ShowOpenErrorAsync(path, _localizer.T("The file could not be read."));
            return false;
        }

        if (result is null)
        {
            return await OpenSvgAsync(path, bytes);
        }

        if (result.Document is not { } document)
        {
            await ShowOpenErrorAsync(path, ProjectFileReasons.Of(_localizer, result.Error));
            return false;
        }

        _importedName = null;
        _state.ReplaceDocument(document);
        _session.Reset(path, _state.Document, hash);
        _recent.Add(path);
        _fitToWindow();
        if (result.SketchDataMissing)
        {
            await _messages.ShowErrorAsync(_localizer.T("Parts of a sketch could not be read and are empty."));
        }

        return true;
    }

    // An SVG becomes a new drawing that counts as saved until it is changed, and that Save writes to a new file.
    private async Task<bool> OpenSvgAsync(string path, byte[] bytes)
    {
        var read = await _svg.ReadAsync(bytes);
        if (read.Error is { } error)
        {
            await ShowOpenErrorAsync(path, _svg.ReasonOf(error));
            return false;
        }

        var name = FileName(path);
        _state.ReplaceDocument(PaletteLibrary.ForNewDrawing(read.ToDocument(_localizer.T("Layer 1")), _palettes, _localizer));
        _session.Reset(null, _state.Document);
        _fitToWindow();
        _importedName = Path.GetFileNameWithoutExtension(name);
        if (_svg.MessageOf(read.Notes, name) is { } message)
        {
            await _messages.ShowErrorAsync(message);
        }

        return true;
    }

    private Task ShowTooLargeAsync(string path) =>
        _messages.ShowErrorAsync(Format(_localizer.T("Could not save “{0}”. {1}"), FileName(path), _localizer.T("The drawing is too large.")));

    private Task ShowOpenErrorAsync(string path, string reason) =>
        _messages.ShowErrorAsync(Format(_localizer.T("Could not open “{0}”. {1}"), FileName(path), reason));

    private async Task<bool> WriteProjectAsync(string path)
    {
        // The instance that is written is the one that counts as saved: later edits keep the document dirty.
        var document = _state.Document;
        var previous = _session.Path;
        string hash;
        try
        {
            if (await Task.Run(() => ProjectFile.TryWrite(document)) is not { } bytes)
            {
                await ShowTooLargeAsync(path);
                ReleaseUnlessCurrent(path);
                return false;
            }

            hash = Hash(bytes);
            await _files.WriteAllBytesAtomicAsync(path, bytes);
        }
        catch (Exception ex) when (IsFileFailure(ex))
        {
            await _messages.ShowErrorAsync(Format(_localizer.T("Could not save “{0}”. {1}"), FileName(path), WriteReason()));
            ReleaseUnlessCurrent(path);
            return false;
        }

        _session.MarkSaved(path, document, hash);
        _recent.Add(path);
        ReleaseUnlessCurrent(previous);
        return true;
    }

    // A file that is not the document's file any more is not used again, so the store can free what it holds for it.
    private void ReleaseUnlessCurrent(string? path)
    {
        if (path is not null && !string.Equals(path, _session.Path, StringComparison.Ordinal))
        {
            _files.Release(path);
        }
    }

    // A picker is platform code. If it fails, the user gets a message instead of a crash, and the action stops.
    private async Task<string?> PickAsync(Func<Task<string?>> pick)
    {
        try
        {
            return await pick();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _messages.ShowErrorAsync(_localizer.T("The file dialog could not be used."));
            return null;
        }
    }

    /// <summary>The name a new file of this drawing gets in a save dialog, with the given ending.</summary>
    internal string SuggestedName(string extension)
    {
        var name = _session.Path is { } path
            ? Path.GetFileNameWithoutExtension(FileName(path))
            : _importedName ?? NameWithoutFile?.Invoke()?.Replace('/', '-').Replace('\\', '-') ?? _localizer.T("Untitled");
        return name + extension;
    }

    private string WriteReason() => _localizer.T("The file could not be written. Check the folder, the permissions and the free space.");

    private string Format(string pattern, params object[] arguments) => string.Format(_localizer.Culture, pattern, arguments);

    // A reference to a file from the system picker keeps the name the user chose. Changing it would also break the lookup of the file.
    private static string WithExtension(string path, string extension) =>
        StorageFileRegistry.IsReference(path) || path.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ? path : path + extension;

    // Both separators, so a path from another platform still gives a readable name in messages.
    internal static string FileName(string path) => path[(path.LastIndexOfAny(['/', '\\']) + 1)..];

    internal static bool IsFileFailure(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or SecurityException;
}
