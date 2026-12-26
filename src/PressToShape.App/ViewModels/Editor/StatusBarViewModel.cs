using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>Status bar of both layouts: selection summary and the busy text on the left, zoom controls on the right.</summary>
internal sealed partial class StatusBarViewModel : LocalizedViewModel
{
    private readonly EditorState _state;
    private readonly ZoomViewModel _zoom;

    private readonly PathEditor? _pathEditing;
    private readonly ImageImport? _images;

    /// <param name="state">The editor state.</param>
    /// <param name="localizer">Translates the texts.</param>
    /// <param name="fitToWindow">Fits the artboard to the window.</param>
    /// <param name="pathEditing">The path operations, to show a text while one runs in the background. Optional.</param>
    /// <param name="images">The image import, to show the same text while pictures are read. Optional.</param>
    public StatusBarViewModel(EditorState state, ILocalizer localizer, Action fitToWindow, PathEditor? pathEditing = null, ImageImport? images = null)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _zoom = new ZoomViewModel(state, localizer, fitToWindow);
        _state.PropertyChanged += OnStateChanged;
        GridSpacingField = new NumberFieldViewModel(localizer, SnapPreferences.MinSpacing, SnapPreferences.MaxSpacing, spacing => _state.Snapping.GridSpacing = spacing);
        GridSpacingField.SetValue(_state.Snapping.GridSpacing);
        _state.Snapping.Changed += OnSnappingChanged;
        _state.Pen.Changed += (_, _) => OnPropertyChanged(nameof(PenOnly));
        _pathEditing = pathEditing;
        _images = images;
        if (images is not null)
        {
            images.BusyChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(BusyText));
            };
        }

        _state.LiveResults.BusyChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(IsBusy));
            OnPropertyChanged(nameof(BusyText));
        };
        if (_pathEditing is not null)
        {
            _pathEditing.BusyChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(BusyText));
            };
        }
    }

    /// <summary>Whether pictures, a path operation or the result of a live shape are being worked on in the background.</summary>
    public bool IsBusy => _pathEditing?.IsBusy == true || _images?.IsBusy == true || _state.LiveResults.IsBusy;

    /// <summary>The translated text shown while <see cref="IsBusy"/>.</summary>
    public string BusyText => Localizer.T("Working…");

    /// <summary>Whether only the pen draws.</summary>
    public bool PenOnly
    {
        get => _state.Pen.PenOnly;
        set => _state.Pen.PenOnly = value;
    }

    /// <summary>Whether the grid is shown. Setting it changes the user setting, so the menu and the other status bar follow.</summary>
    public bool ShowGrid
    {
        get => _state.Snapping.ShowGrid;
        set => _state.Snapping.ShowGrid = value;
    }

    /// <summary>Whether points snap to the grid lines.</summary>
    public bool SnapToGrid
    {
        get => _state.Snapping.SnapToGrid;
        set => _state.Snapping.SnapToGrid = value;
    }

    /// <summary>Whether points snap to the edges, centers and nodes of other objects.</summary>
    public bool SnapToObjects
    {
        get => _state.Snapping.SnapToObjects;
        set => _state.Snapping.SnapToObjects = value;
    }

    /// <summary>Whether the smart guides (distance labels, equal spacing, equal size, path points) are on.</summary>
    public bool SmartGuides
    {
        get => _state.Snapping.SmartGuides;
        set => _state.Snapping.SmartGuides = value;
    }

    /// <summary>Whether the ruler guides are shown and snapped to.</summary>
    public bool ShowGuides
    {
        get => _state.Snapping.ShowGuides;
        set => _state.Snapping.ShowGuides = value;
    }

    /// <summary>The grid spacing box. A value outside <see cref="SnapPreferences.MinSpacing"/> to <see cref="SnapPreferences.MaxSpacing"/> or text that is no number is refused and the old value comes back.</summary>
    public NumberFieldViewModel GridSpacingField { get; }

    /// <summary>The translated selection text: "Nothing selected", "1 selected" or "N selected".</summary>
    public string SelectionSummary => SelectionSummaryText.Format(Localizer, _state.SelectedCount);

    /// <summary>Path length of the selection, for example "Path length: 2,480.6 px". Empty until selections exist.</summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Bound from XAML, which needs an instance member.")]
    public string PathLengthText => string.Empty;

    public bool ShowPathLength => _state.HasSelection && PathLengthText.Length > 0;

    public double ZoomPercent => _zoom.ZoomPercent;

    /// <summary>The zoom as shown in the status bar, for example "100%" or "133.33%".</summary>
    public string ZoomText => _zoom.ZoomText;

    /// <summary>The zoom values offered in the drop-down. Each entry carries its own command.</summary>
    public IReadOnlyList<ZoomPresetViewModel> ZoomPresets => _zoom.ZoomPresets;

    public IRelayCommand ZoomInCommand => _zoom.ZoomInCommand;

    public IRelayCommand ZoomOutCommand => _zoom.ZoomOutCommand;

    public IRelayCommand FitToWindowCommand => _zoom.FitToWindowCommand;

    public IRelayCommand<double> SetZoomCommand => _zoom.SetZoomCommand;

    /// <summary>Formats a zoom value with the decimal separator of the given culture, for example "80.75%" or "80,75%".</summary>
    public static string FormatZoom(double percent, CultureInfo culture) => ZoomViewModel.FormatZoom(percent, culture);

    /// <summary>The pan button next to the zoom controls activates the Hand tool.</summary>
    [RelayCommand]
    private void ActivateHandTool() => _state.ActiveTool = Tool.Hand;

    private void OnSnappingChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(ShowGrid));
        OnPropertyChanged(nameof(SnapToGrid));
        OnPropertyChanged(nameof(SnapToObjects));
        OnPropertyChanged(nameof(SmartGuides));
        OnPropertyChanged(nameof(ShowGuides));
        GridSpacingField.SetValue(_state.Snapping.GridSpacing);
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorState.ZoomPercent):
                OnPropertyChanged(nameof(ZoomPercent));
                OnPropertyChanged(nameof(ZoomText));
                break;
            case nameof(EditorState.SelectedCount):
                OnPropertyChanged(nameof(SelectionSummary));
                break;
            case nameof(EditorState.HasSelection):
                OnPropertyChanged(nameof(SelectionSummary));
                OnPropertyChanged(nameof(ShowPathLength));
                break;
        }
    }
}
