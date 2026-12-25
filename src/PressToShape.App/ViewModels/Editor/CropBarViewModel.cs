using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The bar over the canvas in crop mode: Confirm and Cancel.</summary>
internal sealed partial class CropBarViewModel : LocalizedViewModel
{
    private readonly EditorState _state;

    public CropBarViewModel(EditorState state, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));

        // Lives as long as the state.
        _state.PropertyChanged += OnStateChanged;
    }

    public bool IsVisible => _state.Crop is not null;

    [RelayCommand]
    private void Confirm() => _state.ConfirmCrop();

    [RelayCommand]
    private void Cancel() => _state.CancelCrop();

    /// <summary>Ends crop mode without a change. False if it was not on.</summary>
    public bool TryCancel()
    {
        if (!IsVisible)
        {
            return false;
        }

        _state.CancelCrop();
        return true;
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.Crop))
        {
            OnPropertyChanged(nameof(IsVisible));
        }
    }
}
