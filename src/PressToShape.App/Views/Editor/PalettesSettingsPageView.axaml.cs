using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PressToShape.App.ViewModels.Editor;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Views.Editor;

/// <summary>The Palettes page of the settings. The code-behind only hands colors between the color editors and the view model.</summary>
public partial class PalettesSettingsPageView : UserControl
{
    public PalettesSettingsPageView()
    {
        InitializeComponent();
    }

    private PalettesSettingsPageViewModel? Page => DataContext as PalettesSettingsPageViewModel;

    // A color is taken only with OK, so closing a flyout in any other way changes nothing.
    private void OnAddColorOpened(object? sender, EventArgs e) =>
        AddEditor.Color = CoreColorConverter.ToAvalonia(Page?.SelectedColor ?? CoreColor.FromRgb(255, 255, 255));

    private void OnChangeColorOpened(object? sender, EventArgs e)
    {
        if (Page?.SelectedColor is { } color)
        {
            ChangeEditor.Color = CoreColorConverter.ToAvalonia(color);
        }
    }

    private void OnAddColorClick(object? sender, RoutedEventArgs e)
    {
        AddEditor.Commit();
        AddColorButton.Flyout?.Hide();
        Page?.AddColor(CoreColorConverter.ToCore(AddEditor.Color));
    }

    private void OnChangeColorClick(object? sender, RoutedEventArgs e)
    {
        ChangeEditor.Commit();
        ChangeColorButton.Flyout?.Hide();
        Page?.ChangeColor(CoreColorConverter.ToCore(ChangeEditor.Color));
    }

    private void OnRestoreDefaultsClick(object? sender, RoutedEventArgs e) => Page?.RestoreDefaults();
}
