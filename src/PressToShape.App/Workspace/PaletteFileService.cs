using System;
using System.IO;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.History;
using PressToShape.Core.IO;

namespace PressToShape.App.Workspace;

/// <summary>Imports a palette file into the swatches of the drawing and exports the swatches to a file.</summary>
internal sealed class PaletteFileService
{
    private readonly EditorState _state;
    private readonly IFileStore _files;
    private readonly IFileDialogs _dialogs;
    private readonly IMessageDialogs _messages;
    private readonly ILocalizer _localizer;
    private readonly Func<string> _suggestedName;
    private readonly Action? _finishEditing;

    /// <param name="suggestedName">Gives the name of the drawing without an ending, suggested for an export.</param>
    /// <param name="finishEditing">Ends a text that is still being typed, so it is its own undo step.</param>
    public PaletteFileService(
        EditorState state,
        IFileStore files,
        IFileDialogs dialogs,
        IMessageDialogs messages,
        ILocalizer localizer,
        Func<string> suggestedName,
        Action? finishEditing = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _suggestedName = suggestedName ?? throw new ArgumentNullException(nameof(suggestedName));
        _finishEditing = finishEditing;
    }

    /// <summary>Lets the user pick a palette file and puts its colors into the swatches, as one undo step.</summary>
    public async Task ImportAsync()
    {
        var (picked, path) = await PickAsync(_dialogs.PickPaletteToOpenAsync);
        if (!picked || path is null)
        {
            return;
        }

        PaletteReadResult result;
        try
        {
            result = PaletteFile.Read(await _files.ReadAllBytesAsync(path, PaletteFile.MaxBytes));
        }
        catch (InvalidDataException)
        {
            await ShowImportErrorAsync(path, _localizer.T("The file is too large."));
            return;
        }
        catch (Exception ex) when (DocumentFileService.IsFileFailure(ex))
        {
            await ShowImportErrorAsync(path, _localizer.T("The file could not be read."));
            return;
        }
        finally
        {
            _files.Release(path);
        }

        if (result.Error != PaletteReadError.None)
        {
            await ShowImportErrorAsync(path, ReasonOf(_localizer, result));
            return;
        }

        var replace = false;
        if (!_state.Document.Palette.IsEmpty)
        {
            var choice = await _messages.AskPaletteImportAsync();
            if (choice == PaletteImportChoice.Cancel)
            {
                return;
            }

            replace = choice == PaletteImportChoice.Replace;
        }

        _finishEditing?.Invoke();
        _state.Edit(
            HistoryStepType.ImportPalette,
            document => replace ? document.ReplacePalette(result.Colors) : document.AddSwatches(result.Colors));
    }

    /// <summary>Lets the user choose a file and writes the swatches to it. The drawing does not change.</summary>
    public async Task ExportAsync()
    {
        if (_state.Document.Palette.IsEmpty)
        {
            return;
        }

        _finishEditing?.Invoke();
        var colors = _state.Document.Palette;
        var name = _suggestedName();
        var (picked, target) = await PickAsync(() => _dialogs.PickPaletteToSaveAsync(name));
        if (!picked || target is null)
        {
            return;
        }

        // The ending of the name decides, so that the content always matches it.
        var named = FormatOfName(target.Path);
        var format = named ?? target.Format ?? PaletteFormat.Gpl;
        var path = target.Path;
        if (named is null && !StorageFileRegistry.IsReference(path))
        {
            path += format == PaletteFormat.Hex ? ".hex" : ".gpl";
        }

        try
        {
            var paletteName = Path.GetFileNameWithoutExtension(DocumentFileService.FileName(path));
            await _files.WriteAllBytesAtomicAsync(path, PaletteFile.Write(colors, format, paletteName));
        }
        catch (Exception ex) when (DocumentFileService.IsFileFailure(ex))
        {
            await _messages.ShowErrorAsync(Format(
                _localizer.T("Could not export “{0}”. {1}"),
                DocumentFileService.FileName(path),
                _localizer.T("The file could not be written. Check the folder, the permissions and the free space.")));
        }
        finally
        {
            _files.Release(path);
        }
    }

    /// <summary>The translated reason why a palette file was refused.</summary>
    public static string ReasonOf(ILocalizer localizer, PaletteReadResult result) => result.Error switch
    {
        PaletteReadError.BadLine => string.Format(localizer.Culture, localizer.T("Line {0} is not a color."), result.Line),
        PaletteReadError.NoColors => localizer.T("The file has no colors."),
        PaletteReadError.TooManyColors => string.Format(localizer.Culture, localizer.T("The file has more than {0} colors."), PaletteFile.MaxColors),
        _ => localizer.T("The file is too large."),
    };

    private static PaletteFormat? FormatOfName(string path) =>
        path.EndsWith(".gpl", StringComparison.OrdinalIgnoreCase) ? PaletteFormat.Gpl
        : path.EndsWith(".hex", StringComparison.OrdinalIgnoreCase) ? PaletteFormat.Hex
        : null;

    private Task ShowImportErrorAsync(string path, string reason) =>
        _messages.ShowErrorAsync(Format(_localizer.T("Could not import “{0}”. {1}"), DocumentFileService.FileName(path), reason));

    // A picker is platform code. If it fails, the user gets a message instead of a crash, and the action stops.
    private async Task<(bool Picked, T? Result)> PickAsync<T>(Func<Task<T?>> pick)
        where T : class
    {
        try
        {
            return (true, await pick());
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _messages.ShowErrorAsync(_localizer.T("The file dialog could not be used."));
            return (false, null);
        }
    }

    private string Format(string pattern, params object[] arguments) => string.Format(_localizer.Culture, pattern, arguments);
}
