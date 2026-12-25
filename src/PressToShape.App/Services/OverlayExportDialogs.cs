using System;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>Shows the export dialog for a platform without windows: inside the layout, through an <see cref="ExportDialogHost"/>.</summary>
internal sealed class OverlayExportDialogs : IExportDialogs
{
    private readonly ExportDialogHost _host;

    public OverlayExportDialogs(ExportDialogHost host) => _host = host ?? throw new ArgumentNullException(nameof(host));

    public Task ShowAsync(ExportViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        viewModel.Start();
        return _host.ShowAsync(viewModel);
    }
}
