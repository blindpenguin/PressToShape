using System;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Mirroring;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The settings of the one selected mirror in the Properties tab. Every change is one history step.</summary>
internal sealed partial class MirrorPanelViewModel : LocalizedViewModel
{
    private const double MaxPosition = 1_000_000;
    private const double MaxAngle = 360_000;

    private readonly EditorState _state;
    private readonly MirrorEditor _editor;

    public MirrorPanelViewModel(EditorState state, MirrorEditor editor, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));

        X = Field(MaxPosition, (s, v) => s with { X = v });
        Y = Field(MaxPosition, (s, v) => s with { Y = v });
        Angle = Field(MaxAngle, (s, v) => s with { Angle = v });

        _state.PropertyChanged += OnStateChanged;
        Refresh();
    }

    public NumberFieldViewModel X { get; }

    public NumberFieldViewModel Y { get; }

    /// <summary>The angle of the first axis in degrees: 0 is vertical.</summary>
    public NumberFieldViewModel Angle { get; }

    [ObservableProperty] public partial bool IsExpanded { get; set; } = true;

    /// <summary>Whether one mirror that can be edited is selected.</summary>
    public bool IsShown => _editor.Selected is not null;

    public bool HasSecondAxis => Settings?.SecondAxis == true;

    public bool JoinHalves
    {
        get => Settings?.JoinHalves == true;
        set
        {
            if (Settings is { } settings && settings.JoinHalves != value)
            {
                _editor.Change(s => s with { JoinHalves = value });
            }
        }
    }

    public bool SecondAxis
    {
        get => HasSecondAxis;
        set
        {
            if (Settings is { } settings && settings.SecondAxis != value)
            {
                _editor.Change(s => s with { SecondAxis = value });
            }
        }
    }

    private MirrorSettings? Settings => _editor.Selected?.Mirror;

    [RelayCommand]
    private void SwapFirst() => _editor.SwapSide(0);

    [RelayCommand]
    private void SwapSecond() => _editor.SwapSide(1);

    /// <summary>Applies every number field that the user is still typing in.</summary>
    public void CommitPendingEdits()
    {
        foreach (var field in new[] { X, Y, Angle })
        {
            if (field.IsEditing)
            {
                field.IsEditing = false;
                field.Commit();
            }
        }
    }

    protected override void OnLanguageRefreshed() => Refresh();

    private NumberFieldViewModel Field(double limit, Func<MirrorSettings, double, MirrorSettings> change) =>
        new(Localizer, -limit, limit, value => _editor.Change(s => change(s, value)));

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        var settings = Settings;
        X.SetValue(settings?.X);
        Y.SetValue(settings?.Y);
        Angle.SetValue(settings?.Angle);

        // The whole panel reads from the settings, so every property is new.
        OnPropertyChanged(string.Empty);
    }
}
