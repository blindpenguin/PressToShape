using System;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the new document dialog inside the layout. It is closed by Create, Open, Cancel or the Back button (dismiss).</summary>
internal sealed class NewDocumentDialogHost : OverlayDialogHost<NewDocumentViewModel>
{
    protected override IDisposable Subscribe(NewDocumentViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, EventArgs e) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
