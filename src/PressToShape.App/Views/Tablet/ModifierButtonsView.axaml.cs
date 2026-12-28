using Avalonia.Controls;
using PressToShape.App.ViewModels.Tablet;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views.Tablet;

/// <summary>The Shift and Alt buttons of the tablet layout.</summary>
public partial class ModifierButtonsView : UserControl
{
    public ModifierButtonsView()
    {
        InitializeComponent();
        Watch(ShiftButton, ModifierType.Shift);
        Watch(AltButton, ModifierType.Alt);
    }

    private void Watch(Border button, ModifierType type)
    {
        button.PointerPressed += (_, e) =>
        {
            (DataContext as ModifierButtonsViewModel)?.Press(type);
            e.Pointer.Capture(button);
            e.Handled = true;
        };
        button.PointerReleased += (_, e) =>
        {
            (DataContext as ModifierButtonsViewModel)?.Release(type);
            e.Handled = true;
        };

        // After a release this finds nothing held any more and changes nothing.
        button.PointerCaptureLost += (_, _) => (DataContext as ModifierButtonsViewModel)?.Cancel(type);
    }
}
