using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

// Stroke cap and join. Like the colors, they change the selection, or the defaults for the next shapes if nothing is selected.
internal sealed partial class PropertiesViewModel
{
    private StrokeCapType? _strokeCap = StrokeCapType.Flat;
    private StrokeJoinType? _strokeJoin = StrokeJoinType.Sharp;

    /// <summary>The cap to picture on the button: a <see cref="StrokeCapType"/>, or <c>null</c> if the selected shapes differ.</summary>
    public object? StrokeCapValue => _strokeCap;

    /// <summary>The join to picture on the button: a <see cref="StrokeJoinType"/>, or <c>null</c> if the selected shapes differ.</summary>
    public object? StrokeJoinValue => _strokeJoin;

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

    private void ShowStrokeStyle(StrokeCapType? cap, StrokeJoinType? join)
    {
        _strokeCap = cap;
        _strokeJoin = join;
        foreach (var name in new[]
        {
            nameof(StrokeCapValue), nameof(StrokeCapText), nameof(IsFlatCap), nameof(IsRoundCap), nameof(IsSquareCap),
            nameof(StrokeJoinValue), nameof(StrokeJoinText), nameof(IsSharpJoin), nameof(IsRoundJoin), nameof(IsBevelJoin),
        })
        {
            OnPropertyChanged(name);
        }
    }
}
