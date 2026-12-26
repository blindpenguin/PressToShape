using System;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.App.Services;

/// <summary>Shows the crash message for a platform without windows: inside the layout, through a <see cref="CrashReportDialogHost"/>.</summary>
internal sealed class OverlayCrashDialogs : ICrashDialogs
{
    private readonly CrashReportDialogHost _host;

    public OverlayCrashDialogs(CrashReportDialogHost host)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
    }

    public Task ShowAsync(CrashReportViewModel viewModel) => _host.ShowAsync(viewModel);
}
