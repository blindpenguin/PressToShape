using System;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Desktop;

namespace PressToShape.App.Views;

public partial class MainWindow : Window
{
    private bool _closeConfirmed;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
        Opened += OnOpened;
    }

    // The new document dialog is shown when the window is there to own it. A failure is reported by the view model, so nothing escapes this handler.
    private async void OnOpened(object? sender, EventArgs e)
    {
        if (DataContext is DesktopShellViewModel shell)
        {
            await shell.TryStartAsync();
        }
    }

    // Closing is cancelled first, because asking takes a while. If the user allows it, the window closes again.
    // When the operating system is shutting down there is no time to ask.
    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_closeConfirmed || e.CloseReason == WindowCloseReason.OSShutdown || DataContext is not DesktopShellViewModel shell)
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
