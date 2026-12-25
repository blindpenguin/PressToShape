using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the About dialog as a modal window over the main window.</summary>
internal sealed class AvaloniaAboutDialogs : IAboutDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaAboutDialogs(Func<Window?> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task ShowAsync(AboutViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (_owner() is not { } owner)
        {
            return;
        }

        var window = new AboutWindow { DataContext = viewModel };
        await window.ShowDialog(owner);
    }
}
