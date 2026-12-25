using System;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the Document Settings dialog inside the layout. It is closed by Apply, Cancel or the Back button (dismiss).</summary>
internal sealed class DocumentSettingsDialogHost : OverlayDialogHost<DocumentSettingsViewModel>
{
    protected override IDisposable Subscribe(DocumentSettingsViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, EventArgs e) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
