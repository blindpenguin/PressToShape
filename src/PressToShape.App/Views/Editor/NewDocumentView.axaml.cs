using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

public partial class NewDocumentView : UserControl
{
    public NewDocumentView()
    {
        InitializeComponent();
    }

    // The list only reports what the user chose. The view model decides what that means.
    private void OnPresetSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is NewDocumentViewModel viewModel && e.AddedItems.Count > 0 && e.AddedItems[0] is NewDocumentPresetViewModel preset)
        {
            viewModel.SelectPresetCommand.Execute(preset);
        }
    }

    private void OnPresetDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is NewDocumentViewModel viewModel
            && (e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext is NewDocumentPresetViewModel preset)
        {
            viewModel.CreateFromPresetCommand.Execute(preset);
        }
    }
}
