using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The fill and stroke squares of the tool column. They show and change what the Appearance section of the Properties panel does (the
/// selection, or the next shapes when nothing is selected) through the <see cref="PropertiesViewModel"/>, so there is one source of truth.
/// </summary>
internal sealed partial class SwatchesViewModel : ViewModelBase
{
    public SwatchesViewModel(PropertiesViewModel properties)
    {
        Properties = properties ?? throw new ArgumentNullException(nameof(properties));

        // The squares live as long as the shell, so the subscription is never removed.
        Properties.PropertyChanged += OnPropertiesChanged;
    }

    /// <summary>The fill and stroke fields, the recent colors and the palette that the pickers of the squares use.</summary>
    public PropertiesViewModel Properties { get; }

    /// <summary>Whether there are a fill and a stroke to edit.</summary>
    public bool IsEnabled => Properties.ShowFillAndStroke;

    [RelayCommand(CanExecute = nameof(IsEnabled))]
    private void SwapColors() => Properties.SwapColors();

    [RelayCommand(CanExecute = nameof(IsEnabled))]
    private void ResetColors() => Properties.ResetColors();

    private void OnPropertiesChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(PropertiesViewModel.ShowFillAndStroke))
        {
            return;
        }

        OnPropertyChanged(nameof(IsEnabled));
        SwapColorsCommand.NotifyCanExecuteChanged();
        ResetColorsCommand.NotifyCanExecuteChanged();
    }
}
