using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

// Stroke cap, join and dashes. Like the colors, they change the selection, or the defaults for the next shapes if nothing is selected.
internal sealed partial class PropertiesViewModel
{
    private StrokeCapType? _strokeCap = StrokeCapType.Flat;
    private StrokeJoinType? _strokeJoin = StrokeJoinType.Sharp;
    private StrokeDashType? _dashType = StrokeDashType.Solid;

    /// <summary>The cap to picture on the button: a <see cref="StrokeCapType"/>, or <c>null</c> if the selected shapes differ.</summary>
    public object? StrokeCapValue => _strokeCap;

    /// <summary>The join to picture on the button: a <see cref="StrokeJoinType"/>, or <c>null</c> if the selected shapes differ.</summary>
    public object? StrokeJoinValue => _strokeJoin;

    /// <summary>The dash style to picture on the button: a <see cref="StrokeDashType"/>, or <c>null</c> if the selected shapes differ.</summary>
    public object? StrokeDashValue => _dashType;

    /// <summary>The dash of a custom style.</summary>
    public NumberFieldViewModel DashLength { get; }

    /// <summary>The gap of a custom style.</summary>
    public NumberFieldViewModel GapLength { get; }

    /// <summary>Whether the Dash and Gap fields are shown: every shape the panel shows has a custom style.</summary>
    public bool ShowDashFields => _dashType == StrokeDashType.Custom;

    public string StrokeDashText => Named(Localizer.T("Dashes"), _dashType switch
    {
        StrokeDashType.Solid => Localizer.T("Solid"),
        StrokeDashType.Dashed => Localizer.T("Dashed"),
        StrokeDashType.Dotted => Localizer.T("Dotted"),
        StrokeDashType.DashDot => Localizer.T("Dash-dot"),
        StrokeDashType.Custom => Localizer.T("Custom"),
        _ => Localizer.T("Mixed"),
    });

    public bool IsSolidDash => _dashType == StrokeDashType.Solid;

    public bool IsDashedDash => _dashType == StrokeDashType.Dashed;

    public bool IsDottedDash => _dashType == StrokeDashType.Dotted;

    public bool IsDashDotDash => _dashType == StrokeDashType.DashDot;

    public bool IsCustomDash => _dashType == StrokeDashType.Custom;

    public string StrokeCapText => Named(Localizer.T("Stroke cap"), _strokeCap switch
    {
        StrokeCapType.Flat => Localizer.T("Flat"),
        StrokeCapType.Round => Localizer.T("Round"),
        StrokeCapType.Square => Localizer.TC("stroke cap", "Square"),
        _ => Localizer.T("Mixed"),
    });

    public string StrokeJoinText => Named(Localizer.T("Stroke join"), _strokeJoin switch
    {
        StrokeJoinType.Sharp => Localizer.T("Sharp"),
        StrokeJoinType.Round => Localizer.T("Round"),
        StrokeJoinType.Bevel => Localizer.T("Beveled"),
        _ => Localizer.T("Mixed"),
    });

    public bool IsFlatCap => _strokeCap == StrokeCapType.Flat;

    public bool IsRoundCap => _strokeCap == StrokeCapType.Round;

    public bool IsSquareCap => _strokeCap == StrokeCapType.Square;

    public bool IsSharpJoin => _strokeJoin == StrokeJoinType.Sharp;

    public bool IsRoundJoin => _strokeJoin == StrokeJoinType.Round;

    public bool IsBevelJoin => _strokeJoin == StrokeJoinType.Bevel;

    private static string Named(string setting, string value) => $"{setting}: {value}";

    [RelayCommand]
    private void SetStrokeCap(StrokeCapType cap) =>
        ChangeStrokeStyle(HistoryStepType.ChangeStrokeCap, appearance => appearance with { StrokeCap = cap });

    [RelayCommand]
    private void SetStrokeJoin(StrokeJoinType join) =>
        ChangeStrokeStyle(HistoryStepType.ChangeStrokeJoin, appearance => appearance with { StrokeJoin = join });

    [RelayCommand]
    private void SetStrokeDash(StrokeDashType type) =>
        ChangeStrokeStyle(HistoryStepType.ChangeStrokeDash, appearance => appearance with
        {
            Dash = type switch
            {
                StrokeDashType.Dashed => StrokeDash.Dashed,
                StrokeDashType.Dotted => StrokeDash.Dotted,
                StrokeDashType.DashDot => StrokeDash.DashDot,
                StrokeDashType.Custom => appearance.Dash.ToCustom(),
                _ => StrokeDash.Solid,
            },
        });

    // One length changes, the other stays what each shape has.
    private void SetDashLength(double? dash, double? gap) =>
        ChangeStrokeStyle(HistoryStepType.ChangeStrokeDash, appearance => appearance.Dash.Type == StrokeDashType.Custom
            ? appearance with { Dash = StrokeDash.Custom(dash ?? appearance.Dash.Dash, gap ?? appearance.Dash.Gap) }
            : appearance);

    private void ChangeStrokeStyle(HistoryStepType type, System.Func<Appearance, Appearance> change)
    {
        if (_state.HasSelection)
        {
            _editor.Apply(type, shape => shape with { Appearance = change(shape.Appearance) });
        }
        else
        {
            _state.DefaultAppearance = change(_state.DefaultAppearance);
        }
    }

    private void ShowStrokeStyle(StrokeCapType? cap, StrokeJoinType? join, StrokeDashType? dashType, double dash, bool mixedDash, double gap, bool mixedGap)
    {
        _dashType = dashType;
        DashLength.SetValue(dash, mixedDash);
        GapLength.SetValue(gap, mixedGap);
        _strokeCap = cap;
        _strokeJoin = join;
        foreach (var name in new[]
        {
            nameof(StrokeCapValue), nameof(StrokeCapText), nameof(IsFlatCap), nameof(IsRoundCap), nameof(IsSquareCap),
            nameof(StrokeJoinValue), nameof(StrokeJoinText), nameof(IsSharpJoin), nameof(IsRoundJoin), nameof(IsBevelJoin),
            nameof(StrokeDashValue), nameof(StrokeDashText), nameof(ShowDashFields), nameof(IsSolidDash), nameof(IsDashedDash), nameof(IsDottedDash),
            nameof(IsDashDotDash), nameof(IsCustomDash),
        })
        {
            OnPropertyChanged(name);
        }
    }
}
