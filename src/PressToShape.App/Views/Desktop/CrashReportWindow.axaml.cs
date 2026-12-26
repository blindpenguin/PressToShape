using System;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Desktop;

public partial class CrashReportWindow : Window
{
    private CrashReportViewModel? _viewModel;

    public CrashReportWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        Unsubscribe();
        if (DataContext is CrashReportViewModel viewModel)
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
