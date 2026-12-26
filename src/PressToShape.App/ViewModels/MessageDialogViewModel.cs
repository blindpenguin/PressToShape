using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Services;

namespace PressToShape.App.ViewModels;

/// <summary>
/// The content of a small modal dialog: a title, a message and a row of buttons. It holds no window code.
/// Choosing a button raises <see cref="CloseRequested"/> with that button's result.
/// The texts are translated once when the dialog is created, because the dialog is short-lived.
/// </summary>
internal sealed class MessageDialogViewModel
{
    private MessageDialogViewModel(string title, string message, Func<Action<int>, IReadOnlyList<MessageDialogButtonViewModel>> createButtons)
    {
        Title = title;
        Message = message;
        Buttons = createButtons(Choose);
    }

    /// <summary>Raised when a button was chosen. The value is the button's result.</summary>
    public event EventHandler<int>? CloseRequested;

    public string Title { get; }

    public string Message { get; }

    public IReadOnlyList<MessageDialogButtonViewModel> Buttons { get; }

    /// <summary>The result that counts when the dialog is closed without choosing a button.</summary>
    public int CancelResult { get; private init; }

    /// <summary>The question about unsaved changes. The results are the <see cref="UnsavedChoice"/> values.</summary>
    /// <param name="localizer">The translator.</param>
    /// <param name="documentName">The name of the document.</param>
    /// <param name="escapeCancels">Whether the Escape key chooses Cancel. The dialogs inside the tablet layout turn it off: on Android the Back key arrives
    /// as Escape and also as a back request, and the layout handles the back request itself.</param>
    public static MessageDialogViewModel ForUnsavedChanges(ILocalizer localizer, string documentName, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(documentName);

        var message = string.Format(localizer.Culture, localizer.T("“{0}” has unsaved changes. Save them before continuing?"), documentName);
        var save = localizer.T("Save");
        var dontSave = localizer.T("Don't save");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Unsaved changes"),
            message,
            choose => [
                Button(save, (int)UnsavedChoice.Save, isDefault: true, isCancel: false, choose),
                Button(dontSave, (int)UnsavedChoice.DontSave, isDefault: false, isCancel: false, choose),
                Button(cancel, (int)UnsavedChoice.Cancel, isDefault: false, isCancel: escapeCancels, choose),
            ])
        {
            CancelResult = (int)UnsavedChoice.Cancel,
        };
    }

    /// <summary>The question about a file that changed. The results are the <see cref="OverwriteChoice"/> values. No button is the default,
    /// so that Enter cannot replace a file by accident. <paramref name="escapeCancels"/> is as for <see cref="ForUnsavedChanges"/>.</summary>
    public static MessageDialogViewModel ForChangedFile(ILocalizer localizer, string documentName, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(documentName);

        var message = string.Format(localizer.Culture, localizer.T("“{0}” was changed since this drawing was recovered. Overwrite it?"), documentName);
        var overwrite = localizer.T("Overwrite");
        var saveAs = localizer.T("Save As…");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("File changed"),
            message,
            choose => [
                Button(overwrite, (int)OverwriteChoice.Overwrite, isDefault: false, isCancel: false, choose),
                Button(saveAs, (int)OverwriteChoice.SaveAs, isDefault: false, isCancel: false, choose),
                Button(cancel, (int)OverwriteChoice.Cancel, isDefault: false, isCancel: escapeCancels, choose),
            ])
        {
            CancelResult = (int)OverwriteChoice.Cancel,
        };
    }

    /// <summary>The question how to import a palette. The results are the <see cref="PaletteImportChoice"/> values. Add is the default, because it
    /// keeps the swatches. <paramref name="escapeCancels"/> is as for <see cref="ForUnsavedChanges"/>.</summary>
    public static MessageDialogViewModel ForPaletteImport(ILocalizer localizer, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        var add = localizer.T("Add");
        var replace = localizer.T("Replace");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Import palette"),
            localizer.T("The drawing already has swatches. Add the new colors to them, or replace them?"),
            choose => [
                Button(add, (int)PaletteImportChoice.Add, isDefault: true, isCancel: false, choose),
                Button(replace, (int)PaletteImportChoice.Replace, isDefault: false, isCancel: false, choose),
                Button(cancel, (int)PaletteImportChoice.Cancel, isDefault: false, isCancel: escapeCancels, choose),
            ])
        {
            CancelResult = (int)PaletteImportChoice.Cancel,
        };
    }

    /// <summary>An error message with a single OK button. <paramref name="escapeCancels"/> is as for <see cref="ForUnsavedChanges"/>.</summary>
    public static MessageDialogViewModel ForError(ILocalizer localizer, string message, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(message);

        var ok = localizer.T("OK");
        return new MessageDialogViewModel(
            localizer.T("Error"),
            message,
            choose => [Button(ok, 0, isDefault: true, isCancel: escapeCancels, choose)])
        {
            CancelResult = 0,
        };
    }

    /// <summary>The question before a drawing of the gallery is removed. The result is 1 for Delete and 0 for Cancel.</summary>
    public static MessageDialogViewModel ForDeleteDrawing(ILocalizer localizer, string name)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(name);

        var message = string.Format(localizer.Culture, localizer.T("Delete “{0}”? This cannot be undone."), name);
        var delete = localizer.T("Delete");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Delete drawing"),
            message,
            choose => [
                Button(delete, 1, isDefault: false, isCancel: false, choose),
                Button(cancel, 0, isDefault: true, isCancel: false, choose),
            ])
        {
            CancelResult = 0,
        };
    }

    /// <summary>The question when a drawing that is to be closed cannot be saved. The result is 1 to leave it and 0 to stay.</summary>
    public static MessageDialogViewModel ForLosingChanges(ILocalizer localizer, string name)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(name);

        var message = string.Format(localizer.Culture, localizer.T("“{0}” could not be saved. Close it and lose the changes?"), name);
        var lose = localizer.T("Lose changes");
        var stay = localizer.T("Stay");
        return new MessageDialogViewModel(
            localizer.T("Drawing not saved"),
            message,
            choose => [
                Button(lose, 1, isDefault: false, isCancel: false, choose),
                Button(stay, 0, isDefault: true, isCancel: false, choose),
            ])
        {
            CancelResult = 0,
        };
    }

    private static MessageDialogButtonViewModel Button(string text, int result, bool isDefault, bool isCancel, Action<int> choose) =>
        new(text, result, isDefault, isCancel, new RelayCommand(() => choose(result)));

    private void Choose(int result) => CloseRequested?.Invoke(this, result);
}
