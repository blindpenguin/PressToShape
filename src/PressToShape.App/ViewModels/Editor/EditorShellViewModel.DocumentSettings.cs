using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.Core.History;

namespace PressToShape.App.ViewModels.Editor;

// File > Document Settings: the artboard size of the open document.
internal partial class EditorShellViewModel
{
    [RelayCommand(CanExecute = nameof(CanChangeDocumentSettings))]
    private async Task DocumentSettingsAsync()
    {
        if (_documentSettingsDialogs is null)
        {
            return;
        }

        // A text edit or a pen path that is still open would keep its old place when the content moves.
        Canvas.CommitTextEditCommand.Execute(null);
        Canvas.FinishPen();

        var before = State.Document;
        var dialog = new DocumentSettingsViewModel(_localizer, _settings, before.ArtboardWidth, before.ArtboardHeight);
        await _documentSettingsDialogs.ShowAsync(dialog);
        if (!dialog.IsConfirmed)
        {
            return;
        }

        var anchor = dialog.Anchor;
        State.Edit(HistoryStepType.ChangeArtboardSize, document => document.ResizeArtboard(dialog.Width, dialog.Height, anchor.X, anchor.Y));
        if (!ReferenceEquals(State.Document, before))
        {
            FitToWindow();
        }
    }

    private bool CanChangeDocumentSettings() => _documentSettingsDialogs is not null && !State.IsDragInProgress;
}
