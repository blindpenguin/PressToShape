using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Views.Desktop;

namespace PressToShape.App.Services;

/// <summary>Shows the crash message as a modal window over the main window.</summary>
internal sealed class AvaloniaCrashDialogs : ICrashDialogs
{
    private readonly Func<Window?> _owner;

    public AvaloniaCrashDialogs(Func<Window?> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task ShowAsync(CrashReportViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        if (_owner() is not { } owner)
        {
            return;
        }

        var window = new CrashReportWindow { DataContext = viewModel };
        await window.ShowDialog(owner);
    }
}
