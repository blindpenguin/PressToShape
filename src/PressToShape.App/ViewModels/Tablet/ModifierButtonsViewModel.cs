using System;
using System.ComponentModel;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The Shift and Alt buttons of the tablet layout. They show while fingers leave the drawing alone and a drawing is open. Nothing stays on
/// while they are hidden.
/// </summary>
internal sealed class ModifierButtonsViewModel : ViewModelBase
{
    private readonly EditorState _state;
    private readonly GalleryViewModel _gallery;

    public ModifierButtonsViewModel(EditorState state, GalleryViewModel gallery)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _gallery = gallery ?? throw new ArgumentNullException(nameof(gallery));

        // All three live as long as the shell, so the subscriptions are never removed.
        _state.Pen.Changed += (_, _) => UpdateVisibility();
        _gallery.PropertyChanged += OnGalleryChanged;
        _state.Modifiers.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(IsShiftOn));
            OnPropertyChanged(nameof(IsAltOn));
        };
    }

    public bool IsVisible => _state.Pen.PenOnly && !_gallery.IsOpen;

    public bool IsShiftOn => _state.Modifiers.IsShift;

    public bool IsAltOn => _state.Modifiers.IsAlt;

    public void Press(ModifierType type)
    {
        if (IsVisible)
        {
            _state.Modifiers.Press(type);
        }
    }

    public void Release(ModifierType type) => _state.Modifiers.Release(type);

    /// <summary>The finger was taken away without going up.</summary>
    public void Cancel(ModifierType type) => _state.Modifiers.Cancel(type);

    /// <summary>Turns both off, for when the app goes away.</summary>
    public void Clear() => _state.Modifiers.Clear();

    private void OnGalleryChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(GalleryViewModel.IsOpen))
        {
            UpdateVisibility();
        }
    }

    private void UpdateVisibility()
    {
        if (!IsVisible)
        {
            Clear();
        }

        OnPropertyChanged(nameof(IsVisible));
    }
}
