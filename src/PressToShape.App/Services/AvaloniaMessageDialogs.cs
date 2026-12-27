using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels;
using PressToShape.App.Views;

namespace PressToShape.App.Services;

/// <summary>Shows the questions and messages as modal dialogs over the main window.</summary>
internal sealed class AvaloniaMessageDialogs : IMessageDialogs
{
    private readonly Func<Window?> _owner;
    private readonly ILocalizer _localizer;

    public AvaloniaMessageDialogs(Func<Window?> owner, ILocalizer localizer)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    public async Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)
    {
        var viewModel = MessageDialogViewModel.ForUnsavedChanges(_localizer, documentName);
        var result = await ShowAsync(viewModel);

        // Without an owner window nothing can be shown, and no answer counts as Cancel: nothing is lost.
        return (UnsavedChoice)(result ?? viewModel.CancelResult);
    }

    public async Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)
    {
        var viewModel = MessageDialogViewModel.ForChangedFile(_localizer, documentName);
        var result = await ShowAsync(viewModel);

        return (OverwriteChoice)(result ?? viewModel.CancelResult);
    }

    public async Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)
    {
        var viewModel = MessageDialogViewModel.ForPaletteImport(_localizer, title: title);
        var result = await ShowAsync(viewModel);

        return (PaletteImportChoice)(result ?? viewModel.CancelResult);
    }

    public async Task<string?> AskPaletteNameAsync(string title, string suggested)
    {
        var dialog = MessageDialogViewModel.ForPaletteName(_localizer, title, suggested);
        return await ShowAsync(dialog) == 1 ? dialog.Text : null;
    }

    public async Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)
    {
        var dialog = MessageDialogViewModel.ForPaletteClash(_localizer, name, canReplace);
        var result = await ShowAsync(dialog);

        return (PaletteClashChoice)(result ?? dialog.CancelResult);
    }

    public async Task<PenOnlyChoice> AskPenOnlyAsync()
    {
        var dialog = MessageDialogViewModel.ForPenOnly(_localizer);
        var result = await ShowAsync(dialog);

        return (PenOnlyChoice)(result ?? dialog.CancelResult);
    }

    public async Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)
    {
        var dialog = MessageDialogViewModel.ForReference(_localizer, layerNames);
        var result = await ShowAsync(dialog) ?? dialog.CancelResult;

        return result < 0 ? null : result;
    }

    public async Task ShowErrorAsync(string message)
    {
        await ShowAsync(MessageDialogViewModel.ForError(_localizer, message));
    }

    private async Task<int?> ShowAsync(MessageDialogViewModel viewModel)
    {
        if (_owner() is not { } owner)
        {
            return null;
        }

        var window = new MessageDialogWindow { DataContext = viewModel };
        return await window.ShowDialog<int?>(owner);
    }
}
