using Avalonia.Controls;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

public partial class ExportView : UserControl
{
    public ExportView()
    {
        InitializeComponent();
    }

    private void OnSizeLostFocus(object? sender, RoutedEventArgs e) => (DataContext as ExportViewModel)?.Normalize();
}
