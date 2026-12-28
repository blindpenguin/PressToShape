using System;
using System.Collections.Generic;
using System.Linq;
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
    private string _text = string.Empty;
    private System.Windows.Input.ICommand? _confirm;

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

    /// <summary>Whether the dialog asks for a text.</summary>
    public bool HasText { get; private init; }

    /// <summary>The typed text of a dialog that asks for one.</summary>
    public string Text
    {
        get => _text;
        set
        {
            _text = value ?? string.Empty;
            (_confirm as IRelayCommand)?.NotifyCanExecuteChanged();
        }
    }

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
    public static MessageDialogViewModel ForPaletteImport(ILocalizer localizer, bool escapeCancels = true, string? title = null)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        var add = localizer.T("Add");
        var replace = localizer.T("Replace");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            title ?? localizer.T("Import palette"),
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

    /// <summary>The question for the name of a palette. The result is 1 for OK, which needs a name, and 0 for Cancel.</summary>
    public static MessageDialogViewModel ForPaletteName(ILocalizer localizer, string title, string suggested, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(title);

        var ok = localizer.T("OK");
        var cancel = localizer.T("Cancel");
        MessageDialogViewModel? dialog = null;
        dialog = new MessageDialogViewModel(
            title,
            localizer.T("Name of the palette"),
            choose =>
            {
                var confirm = new RelayCommand(() => choose(1), () => !string.IsNullOrWhiteSpace(dialog!.Text));
                return [
                    new MessageDialogButtonViewModel(ok, 1, IsDefault: true, IsCancel: false, confirm),
                    Button(cancel, 0, isDefault: false, isCancel: escapeCancels, choose),
                ];
            })
        {
            HasText = true,
            CancelResult = 0,
        };
        dialog._confirm = dialog.Buttons[0].Command;
        dialog.Text = suggested;
        return dialog;
    }

    /// <summary>The question about a palette name that is taken. The results are the <see cref="PaletteClashChoice"/> values. No button replaces on Enter.</summary>
    public static MessageDialogViewModel ForPaletteClash(ILocalizer localizer, string name, bool canReplace, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(name);

        var message = string.Format(localizer.Culture, localizer.T("A palette named “{0}” already exists."), name);
        var replace = localizer.T("Replace");
        var keepBoth = localizer.T("Keep both");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Name already used"),
            message,
            choose =>
            {
                List<MessageDialogButtonViewModel> buttons = [
                    Button(keepBoth, (int)PaletteClashChoice.KeepBoth, isDefault: true, isCancel: false, choose),
                    Button(cancel, (int)PaletteClashChoice.Cancel, isDefault: false, isCancel: escapeCancels, choose),
                ];
                if (canReplace)
                {
                    buttons.Insert(0, Button(replace, (int)PaletteClashChoice.Replace, isDefault: false, isCancel: false, choose));
                }

                return buttons;
            })
        {
            CancelResult = (int)PaletteClashChoice.Cancel,
        };
    }

    /// <summary>The question at the first pen touch. The results are the <see cref="PenOnlyChoice"/> values.</summary>
    public static MessageDialogViewModel ForPenOnly(ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        var yes = localizer.T("Yes");
        var no = localizer.T("No");
        return new MessageDialogViewModel(
            localizer.T("Draw with the pen only?"),
            localizer.T("Fingers then move the view and pick things, and only the pen draws. You can change this in the Canvas settings or with the button in the status bar."),
            choose => [
                Button(yes, (int)PenOnlyChoice.Yes, isDefault: true, isCancel: false, choose),
                Button(no, (int)PenOnlyChoice.No, isDefault: false, isCancel: false, choose),
            ])
        {
            CancelResult = (int)PenOnlyChoice.Dismissed,
        };
    }

    /// <summary>The question which reference picture to keep. The result is the index of the layer, or -1 for Cancel.</summary>
    public static MessageDialogViewModel ForReference(ILocalizer localizer, IReadOnlyList<string> layerNames, bool escapeCancels = true)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        ArgumentNullException.ThrowIfNull(layerNames);

        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Merge layers"),
            localizer.T("A merged layer holds one reference picture. Which one should stay?"),
            choose => [
                .. layerNames.Select((name, index) => Button(name, index, isDefault: false, isCancel: false, choose)),
                Button(cancel, -1, isDefault: true, isCancel: escapeCancels, choose),
            ])
        {
            CancelResult = -1,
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

    /// <summary>The question before several drawings of the gallery are removed. The result is 1 for Delete and 0 for Cancel.</summary>
    public static MessageDialogViewModel ForDeleteDrawings(ILocalizer localizer, int count)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        var message = string.Format(localizer.Culture, localizer.T("Delete {0} drawings? This cannot be undone."), count);
        var delete = localizer.T("Delete");
        var cancel = localizer.T("Cancel");
        return new MessageDialogViewModel(
            localizer.T("Delete drawings"),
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
