using System;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the crash message inside the layout. It is closed by Close or the Back button (dismiss).</summary>
internal sealed class CrashReportDialogHost : OverlayDialogHost<CrashReportViewModel>
{
    protected override IDisposable Subscribe(CrashReportViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, EventArgs e) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
