using System;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the export dialog inside the layout. It is closed by Export, Cancel or the Back button (dismiss).</summary>
internal sealed class ExportDialogHost : OverlayDialogHost<ExportViewModel>
{
    protected override IDisposable Subscribe(ExportViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, EventArgs e) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
