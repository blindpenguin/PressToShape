using System;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace PressToShape.App.Services;

/// <summary>Opens addresses through the launcher of the main window.</summary>
internal sealed class AvaloniaUriLauncher : IUriLauncher
{
    private readonly Func<Window?> _owner;

    public AvaloniaUriLauncher(Func<Window?> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task<bool> OpenAsync(Uri uri)
    {
        ArgumentNullException.ThrowIfNull(uri);

        if (_owner() is not { } owner)
        {
            return false;
        }

        try
        {
            return await owner.Launcher.LaunchUriAsync(uri);
        }
        catch (Exception)
        {
            // Each platform fails in its own way. All of them mean the same to the user: the page did not open.
            return false;
        }
    }
}
