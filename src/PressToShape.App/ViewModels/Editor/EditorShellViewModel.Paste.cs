using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels.Editor;

// Paste takes what was copied last: the objects of the app, or a picture that was put on the system clipboard afterwards.
internal abstract partial class EditorShellViewModel
{
    private readonly ISystemClipboard? _systemClipboard;

    // What the system clipboard held when it was last looked at. It decides whether Paste is enabled without copied objects.
    private bool _clipboardHasPicture;

    /// <summary>Looks at the system clipboard again. The layout calls it when the app comes to the front.</summary>
    public async Task RefreshClipboardAsync()
    {
        if (_systemClipboard is not null)
        {
            _clipboardHasPicture = await _systemClipboard.HasPictureAsync();
            NotifyPasteCommands();
        }
    }

    [RelayCommand(CanExecute = nameof(CanPaste))]
    private Task PasteAsync() => PasteAsync(inPlace: false);

    [RelayCommand(CanExecute = nameof(CanPaste))]
    private Task PasteInPlaceAsync() => PasteAsync(inPlace: true);

    private bool CanPaste() => Editor.CanPaste || (_clipboardHasPicture && Images.CanImport);

    private async Task PasteAsync(bool inPlace)
    {
        var pictures = _systemClipboard is null ? [] : await _systemClipboard.ReadPicturesAsync();
        _clipboardHasPicture = pictures.Count > 0;
        if (pictures.Count > 0)
        {
            await Images.ImportAsync(pictures);
        }
        else
        {
            Editor.Paste(inPlace);
        }

        NotifyPasteCommands();
    }

    // The objects were copied or cut: they are the newest now, so an older picture must leave the system clipboard.
    private void OnObjectsCopied(object? sender, EventArgs e)
    {
        _clipboardHasPicture = false;
        _ = _systemClipboard?.WriteMarkerAsync(Guid.NewGuid().ToString());
        NotifyPasteCommands();
    }
}
