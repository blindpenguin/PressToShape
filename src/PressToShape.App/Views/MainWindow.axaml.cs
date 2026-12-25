using System;
using Avalonia.Controls;
using Avalonia.Threading;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.Views.Editor;

namespace PressToShape.App.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _autosaveTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private bool _closeConfirmed;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
        Opened += OnOpened;
        _autosaveTimer.Tick += OnAutosaveTick;
    }

    protected override void OnClosed(EventArgs e)
    {
        _autosaveTimer.Stop();
        base.OnClosed(e);
    }

    // The view model reports its own failures, so nothing escapes this handler.
    private async void OnAutosaveTick(object? sender, EventArgs e)
    {
        if (DataContext is DesktopShellViewModel shell)
        {
            await shell.AutosaveTickAsync();
        }
    }

    // The new document dialog is shown when the window is there to own it. A failure is reported by the view model, so nothing escapes this handler.
    private async void OnOpened(object? sender, EventArgs e)
    {
        _autosaveTimer.Start();
        await MaximizeRestoredAsync();
        if (DataContext is DesktopShellViewModel shell)
        {
            await shell.TryStartAsync();

            // A desktop does not put the focus back after the start dialog, and without it no shortcut works.
            CanvasFocus.Restore(this);
        }
    }

    // Closing is cancelled first, because asking takes a while. If the user allows it, the window closes again.
    // When the operating system is shutting down there is no time to ask.
    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        SavePlacement();

        // No time to ask at a shutdown, but the unsaved work is put into the recovery copy.
        if (e.CloseReason == WindowCloseReason.OSShutdown)
        {
            (DataContext as DesktopShellViewModel)?.FlushAutosave();
            return;
        }

        if (_closeConfirmed || DataContext is not DesktopShellViewModel shell)
        {
            return;
        }

        e.Cancel = true;
        if (await shell.TryConfirmCloseAsync())
        {
            _closeConfirmed = true;
            Close();
        }
    }
}
