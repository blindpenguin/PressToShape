using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The settings of the one selected generator in the Properties tab: layout, variation, colors, the advanced settings and shuffle. Every change of a
/// value is one history step.
/// </summary>
internal sealed partial class GeneratorPanelViewModel : LocalizedViewModel
{
    // Larger than any limit of the settings, so that a count that is too large is limited and not refused.
    private const double MaxTypedCount = 1_000_000_000;

    private readonly EditorState _state;
    private readonly GeneratorEditor _editor;
    private IReadOnlyList<ChoiceItem>? _layouts;
    private IReadOnlyList<ChoiceItem>? _areas;
    private IReadOnlyList<ChoiceItem>? _sourcePicks;
    private IReadOnlyList<ChoiceItem>? _progressions;
    private bool _countLimited;
    private Guid _shownId;

    public GeneratorPanelViewModel(EditorState state, GeneratorEditor editor, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));

        Columns = CountField((s, n) => s with { Columns = n });
        Rows = CountField((s, n) => s with { Rows = n });
        SpacingX = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { SpacingX = v });
        SpacingY = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { SpacingY = v });
        CircleCount = CountField((s, n) => s with { CircleCount = n });
        StartRadius = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { StartRadius = v });
        EndRadius = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { EndRadius = v });
        StartAngle = Field(-GeneratorSettings.MaxAngle, GeneratorSettings.MaxAngle, (s, v) => s with { StartAngle = v });
        SweepAngle = Field(-360, 360, (s, v) => s with { SweepAngle = v });
        ScatterCount = CountField((s, n) => s with { ScatterCount = n });
        AreaWidth = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { AreaWidth = v });
        AreaHeight = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { AreaHeight = v });
        PositionJitter = Field(0, GeneratorSettings.MaxLength, (s, v) => s with { PositionJitter = v });
        FlipShare = Field(0, 100, (s, v) => s with { FlipShare = v });

        const double percent = GeneratorSettings.MaxPercent;
        const double angle = GeneratorSettings.MaxAngle;
        Variations =
        [
            Variation(N("Size"), "%", 0, percent, percent, s => s.Size, (s, v) => s with { Size = v }),
            Variation(N("Width"), "%", 0, percent, percent, s => s.Width, (s, v) => s with { Width = v }),
            Variation(N("Height"), "%", 0, percent, percent, s => s.Height, (s, v) => s with { Height = v }),
            Variation(N("Rotation"), "°", -angle, angle, 360, s => s.Rotation, (s, v) => s with { Rotation = v }),
            Variation(N("Opacity"), "%", 0, 100, 100, s => s.Opacity, (s, v) => s with { Opacity = v }),
            Variation(N("Stroke width"), "%", 0, percent, percent, s => s.StrokeWidth, (s, v) => s with { StrokeWidth = v }),
        ];

        Colors = new GeneratorColorsViewModel(state, editor, localizer);

        _state.PropertyChanged += OnStateChanged;
        Refresh();
    }

    public NumberFieldViewModel Columns { get; }

    public NumberFieldViewModel Rows { get; }

    public NumberFieldViewModel SpacingX { get; }

    public NumberFieldViewModel SpacingY { get; }

    public NumberFieldViewModel CircleCount { get; }

    public NumberFieldViewModel StartRadius { get; }

    public NumberFieldViewModel EndRadius { get; }

    public NumberFieldViewModel StartAngle { get; }

    public NumberFieldViewModel SweepAngle { get; }

    public NumberFieldViewModel ScatterCount { get; }

    public NumberFieldViewModel AreaWidth { get; }

    public NumberFieldViewModel AreaHeight { get; }

    public NumberFieldViewModel PositionJitter { get; }

    public NumberFieldViewModel FlipShare { get; }

    /// <summary>The properties that differ between the copies.</summary>
    public IReadOnlyList<GeneratorVariationViewModel> Variations { get; }

    public GeneratorColorsViewModel Colors { get; }

    [ObservableProperty] public partial bool IsLayoutExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsVariationExpanded { get; set; } = true;

    [ObservableProperty] public partial bool IsColorsExpanded { get; set; } = true;

    /// <summary>The settings that are needed less often start folded away.</summary>
    [ObservableProperty] public partial bool IsAdvancedExpanded { get; set; }

    /// <summary>Whether one generator that can be edited is selected.</summary>
    public bool IsShown => _editor.Selected is not null;

    public bool IsGrid => Settings?.Layout == GeneratorLayoutType.Grid;

    public bool IsCircle => Settings?.Layout == GeneratorLayoutType.Circle;

    public bool IsScatter => Settings?.Layout == GeneratorLayoutType.Scatter;

    /// <summary>Whether position jitter applies: not to the scatter layout, which is random already.</summary>
    public bool ShowJitter => !IsScatter;

    /// <summary>Whether the copies were limited, so the user is told.</summary>
    public bool IsLimited => _countLimited || (_editor.Selected is { } generator && GeneratorCopies.Of(generator).IsLimited);

    public IReadOnlyList<ChoiceItem> Layouts => _layouts ??=
    [
        new(GeneratorLayoutType.Grid, Localizer.TC("layout", "Grid")),
        new(GeneratorLayoutType.Circle, Localizer.T("Circle")),
        new(GeneratorLayoutType.Scatter, Localizer.T("Scatter")),
    ];

    public IReadOnlyList<ChoiceItem> Areas => _areas ??=
    [
        new(ScatterAreaType.Rectangle, Localizer.T("Rectangle")),
        new(ScatterAreaType.Ellipse, Localizer.T("Ellipse")),
    ];

    public IReadOnlyList<ChoiceItem> SourcePicks => _sourcePicks ??=
    [
        new(SourcePickType.InOrder, Localizer.T("In order")),
        new(SourcePickType.Random, Localizer.T("Random")),
    ];

    public IReadOnlyList<ChoiceItem> Progressions => _progressions ??=
    [
        new(ProgressType.CopyNumber, Localizer.T("Copy number")),
        new(ProgressType.Distance, Localizer.T("Distance from center")),
    ];

    public ChoiceItem? Layout
    {
        get => Chosen(Layouts, Settings?.Layout);
        set => Choose<GeneratorLayoutType>(value, (s, v) => s with { Layout = v });
    }

    public ChoiceItem? Area
    {
        get => Chosen(Areas, Settings?.Area);
        set => Choose<ScatterAreaType>(value, (s, v) => s with { Area = v });
    }

    public ChoiceItem? SourcePick
    {
        get => Chosen(SourcePicks, Settings?.SourcePick);
        set => Choose<SourcePickType>(value, (s, v) => s with { SourcePick = v });
    }

    public ChoiceItem? ProgressBy
    {
        get => Chosen(Progressions, Settings?.ProgressBy);
        set => Choose<ProgressType>(value, (s, v) => s with { ProgressBy = v });
    }

    public bool TurnToCenter
    {
        get => Settings?.TurnToCenter == true;
        set
        {
            if (Settings is { } settings && settings.TurnToCenter != value)
            {
                _editor.Change(s => s with { TurnToCenter = value });
            }
        }
    }

    private GeneratorSettings? Settings => _editor.Selected?.Generator;

    /// <summary>Uses a new seed for the random values.</summary>
    [RelayCommand]
    private System.Threading.Tasks.Task Shuffle() => _editor.ShuffleAsync();

    /// <summary>Applies every number field that the user is still typing in.</summary>
    public void CommitPendingEdits()
    {
        var fields = new[] { Columns, Rows, SpacingX, SpacingY, CircleCount, StartRadius, EndRadius, StartAngle, SweepAngle, ScatterCount, AreaWidth, AreaHeight, PositionJitter, FlipShare };
        foreach (var field in fields.Concat(Variations.SelectMany(v => new[] { v.Start, v.End, v.Random })))
        {
            if (field.IsEditing)
            {
                field.IsEditing = false;
                field.Commit();
            }
        }
    }

    protected override void OnLanguageRefreshed()
    {
        _layouts = _areas = _sourcePicks = _progressions = null;
        Refresh();
    }

    private static ChoiceItem? Chosen<T>(IReadOnlyList<ChoiceItem> items, T? value)
        where T : struct, Enum =>
        value is { } chosen ? items.FirstOrDefault(item => item.Value.Equals(chosen)) : null;

    private void Choose<T>(ChoiceItem? item, Func<GeneratorSettings, T, GeneratorSettings> change)
        where T : struct, Enum
    {
        // A list box reports null while its items are replaced.
        if (item?.Value is T value && Settings is { } settings && !change(settings, value).Equals(settings))
        {
            _editor.Change(s => change(s, value));
        }
    }

    private NumberFieldViewModel Field(double minimum, double maximum, Func<GeneratorSettings, double, GeneratorSettings> change) =>
        new(Localizer, minimum, maximum, value =>
        {
            _countLimited = false;
            _editor.Change(s => change(s, value));
        });

    private NumberFieldViewModel CountField(Func<GeneratorSettings, int, GeneratorSettings> change) =>
        new(Localizer, 1, MaxTypedCount, value =>
        {
            var limited = value > GeneratorSettings.MaxCopies;
            _editor.Change(s => change(s, (int)Math.Round(Math.Min(value, GeneratorSettings.MaxCopies))));
            _countLimited = limited;
            OnPropertyChanged(nameof(IsLimited));
        });

    private GeneratorVariationViewModel Variation(
        string name,
        string unit,
        double minimum,
        double maximum,
        double maximumRandom,
        Func<GeneratorSettings, Variation> read,
        Func<GeneratorSettings, Variation, GeneratorSettings> write) =>
        new(
            Localizer,
            name,
            unit,
            read,
            Field(minimum, maximum, (s, v) => write(s, read(s) with { Start = v })),
            Field(minimum, maximum, (s, v) => write(s, read(s) with { End = v })),
            Field(0, maximumRandom, (s, v) => write(s, read(s) with { Random = v })));

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        var generator = _editor.Selected;
        if (generator?.Id != _shownId)
        {
            _shownId = generator?.Id ?? Guid.Empty;
            _countLimited = false;
        }

        var s = generator?.Generator;
        Columns.SetValue(s?.Columns);
        Rows.SetValue(s?.Rows);
        SpacingX.SetValue(s?.SpacingX);
        SpacingY.SetValue(s?.SpacingY);
        CircleCount.SetValue(s?.CircleCount);
        StartRadius.SetValue(s?.StartRadius);
        EndRadius.SetValue(s?.EndRadius);
        StartAngle.SetValue(s?.StartAngle);
        SweepAngle.SetValue(s?.SweepAngle);
        ScatterCount.SetValue(s?.ScatterCount);
        AreaWidth.SetValue(s?.AreaWidth);
        AreaHeight.SetValue(s?.AreaHeight);
        PositionJitter.SetValue(s?.PositionJitter);
        FlipShare.SetValue(s?.FlipShare);
        foreach (var variation in Variations)
        {
            variation.Show(s);
        }

        // The whole panel reads from the settings, so every property is new.
        OnPropertyChanged(string.Empty);
    }
}

/// <summary>One entry of a dropdown of the generator panel.</summary>
internal sealed record ChoiceItem(object Value, string Display);
