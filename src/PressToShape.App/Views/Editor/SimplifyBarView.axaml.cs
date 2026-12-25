using Avalonia.Controls;
using Avalonia.Input;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

public partial class SimplifyBarView : UserControl
{
    public SimplifyBarView()
    {
        InitializeComponent();
    }

    // The canvas handles Escape only while it has the focus, which the slider and the buttons take.
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && DataContext is SimplifyBarViewModel bar && bar.TryCancel())
        {
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }
}
