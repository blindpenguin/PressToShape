using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Material.Icons;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The floating bar next to the selected generator: layout, looks, colors and shuffle. Every click is one history step. It is hidden while
/// something is dragged, while a copy is edited and when switched off.
/// </summary>
internal sealed partial class GeneratorBarViewModel : ObservableObject
{
    private readonly EditorState _state;
    private readonly GeneratorEditor _editor;
    private readonly GeneratorBarPreferences _preferences;
    private readonly CanvasAreaViewModel _canvas;
    private readonly ILocalizer? _localizer;
    private readonly List<(GeneratorBarChoiceViewModel Item, Func<GeneratorSettings, bool> IsActive)> _choices = [];
    private readonly GeneratorBarActionViewModel _usePalette;
    private readonly GeneratorBarActionViewModel _clear;

    // The size of the view, known once it was laid out.
    private double _width;
    private double _height;

    public GeneratorBarViewModel(EditorState state, GeneratorEditor editor, GeneratorBarPreferences preferences, CanvasAreaViewModel canvas, ILocalizer? localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        _localizer = localizer;

        _usePalette = new GeneratorBarActionViewModel(N("Use palette"), MaterialIconKind.Palette, true, UsePalette);
        _clear = new GeneratorBarActionViewModel(N("Clear colors"), MaterialIconKind.InvertColorsOff, false, () => Change(s => s with { Colors = [] }));
        Items =
        [
            Layout("Grid", MaterialIconKind.ViewGridOutline, GeneratorLayoutType.Grid),
            Layout(N("Circle"), MaterialIconKind.DotsCircle, GeneratorLayoutType.Circle),
            Layout(N("Scatter"), MaterialIconKind.ScatterPlot, GeneratorLayoutType.Scatter),
            Look(N("Fade out"), MaterialIconKind.GradientHorizontal, GeneratorLookType.FadeOut, startsGroup: true),
            Look(N("Shrink"), MaterialIconKind.ArrowCollapse, GeneratorLookType.Shrink),
            Look(N("Twist"), MaterialIconKind.RotateRight, GeneratorLookType.Twist),
            Look(N("Jumble"), MaterialIconKind.Vibrate, GeneratorLookType.Jumble),
            new GeneratorBarActionViewModel(N("Reset looks"), MaterialIconKind.Restore, false, () => Change(GeneratorLooks.Reset)),
            _usePalette,
            _clear,
            new GeneratorBarActionViewModel(N("Shuffle"), MaterialIconKind.ShuffleVariant, true, () => _ = _editor.ShuffleAsync()),
        ];

        // Lives as long as the canvas, which lives as long as the application.
        _preferences.Changed += (_, _) => Refresh();
        if (localizer is not null)
        {
            localizer.LanguageChanged += (_, _) => Refresh();
        }
    }

    public IReadOnlyList<GeneratorBarItemViewModel> Items { get; }

    [ObservableProperty] public partial bool IsVisible { get; private set; }

    [ObservableProperty] public partial double X { get; private set; }

    [ObservableProperty] public partial double Y { get; private set; }

    /// <summary>The view reports its size, which the place depends on.</summary>
    public void SetSize(double width, double height)
    {
        if ((width, height) != (_width, _height))
        {
            (_width, _height) = (width, height);
            Refresh();
        }
    }

    /// <summary>Puts the bar where the generator is now with its buttons up to date, or hides it.</summary>
    public void Refresh()
    {
        // A held count arrow is no drag: the bar stays, so it does not blink on every click of an arrow.
        if (!_preferences.ShowBar || _state.ActiveTool != Tool.Select || _state.TextEdit is not null || _state.EditedCopy != CopyEndType.None
            || (_state.IsDragInProgress && !_canvas.Steppers.IsHolding) || _editor.Selected is not { Generator: { } settings } generator)
        {
            IsVisible = false;
            return;
        }

        foreach (var item in Items)
        {
            // "Grid" alone is also the grid of the canvas.
            item.Name = item.NameId == "Grid" ? _localizer?.TC("layout", "Grid") ?? item.NameId : _localizer?.T(item.NameId) ?? item.NameId;
        }

        foreach (var (item, isActive) in _choices)
        {
            item.Show(isActive(settings));
        }

        _usePalette.IsEnabled = !_state.Document.Palette.IsEmpty;
        _clear.IsEnabled = !settings.Colors.IsEmpty;
        (X, Y) = GeneratorBarPlacement.Of(
            generator, _state.ZoomPercent, _canvas.OriginX, _canvas.OriginY, _canvas.ViewportWidth, _canvas.ViewportHeight, _width, _height);
        IsVisible = true;
    }

    private GeneratorBarChoiceViewModel Layout(string name, MaterialIconKind icon, GeneratorLayoutType layout) =>
        Choice(name, icon, false, s => s.Layout == layout, () => Change(s => s with { Layout = layout }));

    private GeneratorBarChoiceViewModel Look(string name, MaterialIconKind icon, GeneratorLookType look, bool startsGroup = false) =>
        Choice(name, icon, startsGroup, s => GeneratorLooks.IsActive(s, look),
            () => Change(s => GeneratorLooks.IsActive(s, look) ? GeneratorLooks.Remove(s, look) : GeneratorLooks.Apply(s, look)));

    private GeneratorBarChoiceViewModel Choice(string name, MaterialIconKind icon, bool startsGroup, Func<GeneratorSettings, bool> isActive, Action run)
    {
        var item = new GeneratorBarChoiceViewModel(name, icon, startsGroup, run);
        _choices.Add((item, isActive));
        return item;
    }

    private void UsePalette()
    {
        if (!_state.Document.Palette.IsEmpty)
        {
            Change(s => s with { Colors = _state.Document.Palette.Take(GeneratorSettings.MaxColors).ToImmutableArray() });
        }
    }

    // A click that changes nothing records no step.
    private void Change(Func<GeneratorSettings, GeneratorSettings> change)
    {
        if (_editor.Selected is { Generator: { } settings } && !change(settings).Equals(settings))
        {
            _editor.Change(change);
        }
        else
        {
            Refresh();
        }
    }
}
