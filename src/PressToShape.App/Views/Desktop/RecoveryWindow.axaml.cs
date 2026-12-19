using System;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Desktop;

public partial class RecoveryWindow : Window
{
    private RecoveryViewModel? _viewModel;

    public RecoveryWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        Unsubscribe();
        if (DataContext is RecoveryViewModel viewModel)
        {
            _viewModel = viewModel;
            viewModel.CloseRequested += OnCloseRequested;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        Unsubscribe();
        base.OnClosed(e);
    }

    // The user has to choose while something can be restored. A shutdown is never held up.
    private void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_viewModel is { IsDone: false } && e.CloseReason is not (WindowCloseReason.OSShutdown or WindowCloseReason.ApplicationShutdown))
        {
            e.Cancel = true;
        }
    }

    private void OnCloseRequested(object? sender, EventArgs e) => Close();

    private void Unsubscribe()
    {
        if (_viewModel is not null)
        {
            _viewModel.CloseRequested -= OnCloseRequested;
            _viewModel = null;
        }
    }
}
