using System;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>Shows the Document Settings dialog for a platform without windows: inside the layout, through a <see cref="DocumentSettingsDialogHost"/>.</summary>
internal sealed class OverlayDocumentSettingsDialogs : IDocumentSettingsDialogs
{
    private readonly DocumentSettingsDialogHost _host;

    public OverlayDocumentSettingsDialogs(DocumentSettingsDialogHost host) => _host = host ?? throw new ArgumentNullException(nameof(host));

    public Task ShowAsync(DocumentSettingsViewModel viewModel) => _host.ShowAsync(viewModel);
}
