using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the new document dialog as a modal window over the main window.</summary>
internal sealed class AvaloniaNewDocumentDialogs : INewDocumentDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaNewDocumentDialogs(Func<Window?> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task ShowAsync(NewDocumentViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        // Without an owner window nothing can be shown, which counts as Cancelled: nothing changes.
        if (_owner() is not { } owner)
        {
            return;
        }

        var window = new NewDocumentWindow { DataContext = viewModel };
        await window.ShowDialog(owner);
    }
}
