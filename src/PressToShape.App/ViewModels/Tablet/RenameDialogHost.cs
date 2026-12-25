using System;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the rename dialog inside the layout. It is closed by its buttons or the Back button (dismiss).</summary>
internal sealed class RenameDialogHost : OverlayDialogHost<RenameViewModel>
{
    protected override IDisposable Subscribe(RenameViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, EventArgs e) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
