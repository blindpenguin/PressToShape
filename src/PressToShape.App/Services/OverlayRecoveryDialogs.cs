using System;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>Shows the recovery dialog for a platform without windows: inside the layout, through a <see cref="RecoveryDialogHost"/>.</summary>
internal sealed class OverlayRecoveryDialogs : IRecoveryDialogs
{
    private readonly RecoveryDialogHost _host;

    public OverlayRecoveryDialogs(RecoveryDialogHost host)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
    }

    public Task ShowAsync(RecoveryViewModel viewModel) => _host.ShowAsync(viewModel);
}
