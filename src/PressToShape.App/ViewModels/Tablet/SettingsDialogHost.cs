using System;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>Shows the settings inside the layout. They are closed by OK, by Cancel or by dismiss.</summary>
internal sealed class SettingsDialogHost : OverlayDialogHost<SettingsViewModel>
{
    /// <summary>The Back button: goes from a page to the list, and cancels from the list. Does nothing if nothing is shown.</summary>
    public void Back() => Current?.BackCommand.Execute(null);

    protected override IDisposable Subscribe(SettingsViewModel viewModel, Action close)
    {
        void OnCloseRequested(object? sender, bool ok) => close();
        viewModel.CloseRequested += OnCloseRequested;
        return new EventSubscription(() => viewModel.CloseRequested -= OnCloseRequested);
    }
}
