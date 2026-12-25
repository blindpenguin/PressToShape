using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Shows the Document Settings dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.</summary>
internal interface IDocumentSettingsDialogs
{
    /// <summary>
    /// Shows the dialog and returns when it is closed. <see cref="DocumentSettingsViewModel.IsConfirmed"/> says whether to apply; a dialog
    /// that cannot be shown or is closed in any other way leaves it false.
    /// </summary>
    Task ShowAsync(DocumentSettingsViewModel viewModel);
}
