using System;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>Shows the new document dialog for a platform without windows: inside the layout, through a <see cref="NewDocumentDialogHost"/>.</summary>
internal sealed class OverlayNewDocumentDialogs : INewDocumentDialogs
{
    private readonly NewDocumentDialogHost _host;

    public OverlayNewDocumentDialogs(NewDocumentDialogHost host)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
    }

    public Task ShowAsync(NewDocumentViewModel viewModel) => _host.ShowAsync(viewModel);
}
