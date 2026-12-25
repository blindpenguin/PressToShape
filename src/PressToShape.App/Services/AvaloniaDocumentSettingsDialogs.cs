using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the Document Settings dialog as a modal window over the main window.</summary>
internal sealed class AvaloniaDocumentSettingsDialogs : IDocumentSettingsDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaDocumentSettingsDialogs(Func<Window?> owner) => _owner = owner ?? throw new ArgumentNullException(nameof(owner));

    public async Task ShowAsync(DocumentSettingsViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (_owner() is { } owner)
        {
            await new DocumentSettingsWindow { DataContext = viewModel }.ShowDialog(owner);
        }
    }
}
