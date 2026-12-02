using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Shows the new document dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.</summary>
internal interface INewDocumentDialogs
{
    /// <summary>
    /// Shows the dialog and returns when it is closed. The result is in <see cref="NewDocumentViewModel.Outcome"/>. A dialog that cannot be shown
    /// or is closed in any other way counts as <see cref="NewDocumentOutcome.Cancelled"/>.
    /// </summary>
    Task ShowAsync(NewDocumentViewModel viewModel);
}
