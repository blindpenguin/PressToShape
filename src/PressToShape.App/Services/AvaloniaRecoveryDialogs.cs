using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the recovery dialog as a modal window over the main window.</summary>
internal sealed class AvaloniaRecoveryDialogs : IRecoveryDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaRecoveryDialogs(Func<Window?> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task ShowAsync(RecoveryViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        // Without an owner window nothing can be shown, which leaves every copy for the next start.
        if (_owner() is not { } owner)
        {
            return;
        }

        var window = new RecoveryWindow { DataContext = viewModel };
        await window.ShowDialog(owner);
    }
}
