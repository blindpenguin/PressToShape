using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Masking;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings of the one selected mask group in the Properties tab. Every change is one history step.</summary>
internal sealed partial class MaskPanelViewModel : LocalizedViewModel
{
    private readonly EditorState _state;
    private readonly MaskEditor _editor;

    public MaskPanelViewModel(EditorState state, MaskEditor editor, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
        _state.PropertyChanged += OnStateChanged;
    }

    [ObservableProperty] public partial bool IsExpanded { get; set; } = true;

    /// <summary>Whether one mask group that can be edited is selected. A clip group has no settings.</summary>
    public bool IsShown => _editor.Selected is { Mask.Type: not MaskType.Base };

    /// <summary>Whether a mask group or clip group is selected: it has no paint of its own.</summary>
    public bool IsMaskGroupSelected => _editor.Selected is not null;

    public bool IsClipping
    {
        get => Settings?.Type == MaskType.Clipping;
        set => SetType(value, MaskType.Clipping);
    }

    public bool IsOpacity
    {
        get => Settings?.Type == MaskType.Opacity;
        set => SetType(value, MaskType.Opacity);
    }

    public bool Invert
    {
        get => Settings?.Invert == true;
        set
        {
            if (Settings is { } settings && settings.Invert != value)
            {
                _editor.Change(s => s with { Invert = value });
            }
        }
    }

    public bool IsLinked
    {
        get => Settings?.IsLinked == true;
        set
        {
            if (Settings is { } settings && settings.IsLinked != value)
            {
                _editor.Change(s => s with { IsLinked = value });
            }
        }
    }

    private MaskSettings? Settings => _editor.Selected?.Mask;

    protected override void OnLanguageRefreshed() => OnPropertyChanged(string.Empty);

    // A radio button that is switched off says nothing: the one that is switched on sets the type.
    private void SetType(bool isChecked, MaskType type)
    {
        if (isChecked && Settings is { } settings && settings.Type != type)
        {
            _editor.Change(s => s with { Type = type });
        }
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        // The whole panel reads from the settings, so every property is new.
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds))
        {
            OnPropertyChanged(string.Empty);
        }
    }
}
