using Avalonia.Controls;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

/// <summary>
/// The settings of a generator in the Properties tab. The code-behind only forwards the pickers of the color list: their open, change and
/// close. The number fields are handled by the Properties view around this one.
/// </summary>
public partial class GeneratorPanelView : UserControl
{
    public GeneratorPanelView() => InitializeComponent();

    private static ColorFieldViewModel? FieldOf(ColorView view) => (view.DataContext as GeneratorColorViewModel)?.Color;

    private void OnColorFlyoutOpened(object? sender, System.EventArgs e)
    {
        if (sender is Flyout { Content: Panel { Children: [ColorView view, ..] } } && FieldOf(view) is { } field)
        {
            view.Color = CoreColorConverter.ToAvalonia(field.Color);
            field.BeginEdit();
        }
    }

    private void OnColorFlyoutClosed(object? sender, System.EventArgs e)
    {
        if (sender is Flyout { Content: Panel { Children: [ColorView view, HexColorBox box] } })
        {
            box.Commit();
            FieldOf(view)?.EndEdit();
        }

        if (sender is Flyout { Target: { } button })
        {
            CanvasFocus.RestoreAfterFlyout(button);
        }
    }

    private void OnColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (sender is ColorView view)
        {
            FieldOf(view)?.Update(CoreColorConverter.ToCore(e.NewColor));
        }
    }
}
