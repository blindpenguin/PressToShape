using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PressToShape.App.Controls;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Views.Editor;

/// <summary>The gradient controls of the Properties tab. The code-behind only forwards the number fields and the stop's color picker.</summary>
public partial class GradientView : UserControl
{
    public GradientView()
    {
        InitializeComponent();
        StopHexBox.Chosen += (_, _) => Gradient?.StopColor.Choose(CoreColorConverter.ToCore(StopHexBox.Color));
        NumberFieldBehavior.Attach(this);
    }

    private GradientViewModel? Gradient => DataContext as GradientViewModel;

    private void OnStopFlyoutOpened(object? sender, EventArgs e)
    {
        if (Gradient is { } gradient)
        {
            StopColorView.Color = CoreColorConverter.ToAvalonia(gradient.StopColor.Color);
            gradient.StopColor.BeginEdit();
        }
    }

    private void OnStopFlyoutClosed(object? sender, EventArgs e)
    {
        StopHexBox.Commit();
        Gradient?.StopColor.EndEdit();
        CanvasFocus.RestoreAfterFlyout(StopColorButton);
    }

    // The flyout closes first, which ends the picker edit, then the canvas waits for the click.
    private void OnStopPickClick(object? sender, RoutedEventArgs e)
    {
        StopColorButton.Flyout?.Hide();
        Gradient?.StartStopPick();
    }

    private void OnStopColorChanged(object? sender, ColorChangedEventArgs e) => Gradient?.StopColor.Update(CoreColorConverter.ToCore(e.NewColor));
}
