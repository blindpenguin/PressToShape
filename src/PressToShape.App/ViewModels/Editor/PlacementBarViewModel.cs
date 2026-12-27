using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The bar over the canvas while a piece of a sketch floats: Confirm, Cancel and Delete.</summary>
internal sealed partial class PlacementBarViewModel : LocalizedViewModel
{
    private readonly EditorState _state;

    public PlacementBarViewModel(EditorState state, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));

        // Lives as long as the state.
        _state.PropertyChanged += OnStateChanged;
    }

    public bool IsVisible => _state.Placement is not null;

    [RelayCommand]
    private void Confirm() => _state.PlaceAndContinue();

    [RelayCommand]
    private void Cancel() => _state.CancelPlacement();

    [RelayCommand]
    private void Delete() => _state.DeletePlacement();

    /// <summary>Drops the floating picture. False if there was none.</summary>
    public bool TryCancel()
    {
        if (!IsVisible)
        {
            return false;
        }

        _state.CancelPlacement();
        return true;
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.Placement))
        {
            OnPropertyChanged(nameof(IsVisible));
        }
    }
}
