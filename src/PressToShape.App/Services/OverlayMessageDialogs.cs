using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>
/// The questions and messages for a platform without windows: they are shown inside the layout through a <see cref="MessageDialogHost"/>.
/// The texts and the results are the same as in <see cref="AvaloniaMessageDialogs"/>.
/// </summary>
internal sealed class OverlayMessageDialogs : IMessageDialogs
{
    private readonly MessageDialogHost _host;
    private readonly ILocalizer _localizer;

    public OverlayMessageDialogs(MessageDialogHost host, ILocalizer localizer)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    public async Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)
    {
        var dialog = MessageDialogViewModel.ForUnsavedChanges(_localizer, documentName, escapeCancels: false);
        var result = await _host.ShowAsync(dialog);

        // A dialog that was closed without a choice counts as Cancel: nothing is lost.
        return (UnsavedChoice)(result ?? dialog.CancelResult);
    }

    public async Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)
    {
        var dialog = MessageDialogViewModel.ForChangedFile(_localizer, documentName, escapeCancels: false);
        var result = await _host.ShowAsync(dialog);

        return (OverwriteChoice)(result ?? dialog.CancelResult);
    }

    public async Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)
    {
        var dialog = MessageDialogViewModel.ForPaletteImport(_localizer, escapeCancels: false, title: title);
        var result = await _host.ShowAsync(dialog);

        return (PaletteImportChoice)(result ?? dialog.CancelResult);
    }

    public async Task<string?> AskPaletteNameAsync(string title, string suggested)
    {
        var dialog = MessageDialogViewModel.ForPaletteName(_localizer, title, suggested, escapeCancels: false);
        return await _host.ShowAsync(dialog) == 1 ? dialog.Text : null;
    }

    public async Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)
    {
        var dialog = MessageDialogViewModel.ForPaletteClash(_localizer, name, canReplace, escapeCancels: false);
        var result = await _host.ShowAsync(dialog);

        return (PaletteClashChoice)(result ?? dialog.CancelResult);
    }

    public async Task<PenOnlyChoice> AskPenOnlyAsync()
    {
        var dialog = MessageDialogViewModel.ForPenOnly(_localizer);
        var result = await _host.ShowAsync(dialog);

        return (PenOnlyChoice)(result ?? dialog.CancelResult);
    }

    public async Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)
    {
        var dialog = MessageDialogViewModel.ForReference(_localizer, layerNames, escapeCancels: false);
        var result = await _host.ShowAsync(dialog) ?? dialog.CancelResult;

        return result < 0 ? null : result;
    }

    public async Task ShowErrorAsync(string message)
    {
        await _host.ShowAsync(MessageDialogViewModel.ForError(_localizer, message, escapeCancels: false));
    }
}
