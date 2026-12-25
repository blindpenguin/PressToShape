using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Services;

/// <summary>Shows the export dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.</summary>
internal interface IExportDialogs
{
    /// <summary>
    /// Shows the dialog, starts its preview and returns when it is closed. <see cref="ExportViewModel.IsConfirmed"/> says whether to
    /// export; a dialog that cannot be shown or is closed in any other way leaves it false.
    /// </summary>
    Task ShowAsync(ExportViewModel viewModel);
}
