using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views;

// Remembers where the window was. Only the view knows the screens, so this is code of the window; the rules are in WindowPlacement.
public partial class MainWindow
{
    // A maximize moves and resizes the window before it reports the state, so a new place counts only once it has stayed.
    private readonly DispatcherTimer _placementTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private ISettingsStore? _settings;
    private WindowPlacement? _normal;
    private bool _maximized;

    /// <summary>Opens the window where it was the last time, and stores where it is when it closes. Call it before the window is shown.</summary>
    internal void RememberPlacement(ISettingsStore settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
        Restore(WindowPlacement.Read(settings.Load().WindowPlacement));

        _placementTimer.Tick += (_, _) => CapturePlacement();
        PositionChanged += (_, _) => RestartPlacementTimer();
        Resized += (_, _) => RestartPlacementTimer();
    }

    private void Restore(WindowPlacement? saved)
    {
        if (saved?.Fit([.. Screens.All.Select(Area)]) is not { } placement)
        {
            return;
        }

        WindowStartupLocation = WindowStartupLocation.Manual;
        Position = new PixelPoint(placement.X, placement.Y);
        Width = placement.Width;
        Height = placement.Height;
        _normal = placement;
        _maximized = placement.Maximized;
    }

    // Maximizes a restored window once it is shown (before that, the size set above wins on X11) and waits until it has its size. A dialog
    // that opens earlier would fix the window at the small size, because a window under a modal dialog cannot be resized.
    private async Task MaximizeRestoredAsync()
    {
        if (!_maximized)
        {
            return;
        }

        var resized = new TaskCompletionSource();
        void OnResized(object? sender, WindowResizedEventArgs e) => resized.TrySetResult();
        Resized += OnResized;
        WindowState = WindowState.Maximized;
        await Task.WhenAny(resized.Task, Task.Delay(TimeSpan.FromSeconds(1)));
        Resized -= OnResized;
    }

    private static ScreenArea Area(Screen screen) => new(screen.WorkingArea, screen.Scaling, screen.IsPrimary);

    private void RestartPlacementTimer()
    {
        _placementTimer.Stop();
        _placementTimer.Start();
    }

    // A minimized window keeps what was captured before.
    private void CapturePlacement()
    {
        _placementTimer.Stop();
        if (WindowState == WindowState.Normal)
        {
            _maximized = false;
            _normal = new WindowPlacement(Position.X, Position.Y, ClientSize.Width, ClientSize.Height, false);
        }
        else if (WindowState == WindowState.Maximized)
        {
            _maximized = true;
        }
    }

    private void SavePlacement()
    {
        if (_settings is null)
        {
            return;
        }

        CapturePlacement();
        if (_normal is null)
        {
            return;
        }

        var placement = _normal with { Maximized = _maximized };
        if (_maximized && Screens.ScreenFromWindow(this) is { } screen)
        {
            placement = placement.OnScreen(Area(screen));
        }

        // Load first, so the other settings are kept.
        var settings = _settings.Load();
        settings.WindowPlacement = placement.ToJson();
        _settings.Save(settings);
    }
}
