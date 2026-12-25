using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the export dialog as a modal window over the main window.</summary>
internal sealed class AvaloniaExportDialogs : IExportDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaExportDialogs(Func<Window?> owner) => _owner = owner ?? throw new ArgumentNullException(nameof(owner));

    public async Task ShowAsync(ExportViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (_owner() is { } owner)
        {
            viewModel.Start();
            await new ExportWindow { DataContext = viewModel }.ShowDialog(owner);
        }
    }
}
