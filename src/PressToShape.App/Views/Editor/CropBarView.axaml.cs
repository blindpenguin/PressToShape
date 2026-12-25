using Avalonia.Controls;
using Avalonia.Input;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

public partial class CropBarView : UserControl
{
    public CropBarView()
    {
        InitializeComponent();
    }

    // The canvas handles Escape only while it has the focus, which the buttons take.
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && DataContext is CropBarViewModel bar && bar.TryCancel())
        {
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }
}
