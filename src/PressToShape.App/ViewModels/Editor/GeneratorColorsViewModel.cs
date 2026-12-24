using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Generators;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The color list of the selected generator, with what it replaces and how a copy gets its color.</summary>
internal sealed partial class GeneratorColorsViewModel : LocalizedViewModel
{
    private readonly EditorState _state;
    private readonly GeneratorEditor _editor;

    private IReadOnlyList<ChoiceItem>? _targets;
    private IReadOnlyList<ChoiceItem>? _modes;

    public GeneratorColorsViewModel(EditorState state, GeneratorEditor editor, ILocalizer localizer)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _editor = editor ?? throw new ArgumentNullException(nameof(editor));
        _state.PropertyChanged += OnStateChanged;
        Refresh();
    }

    /// <summary>The colors in order. An entry stays the same object while the list has as many colors, so an open picker stays open.</summary>
    public ObservableCollection<GeneratorColorViewModel> Items { get; } = [];

    public bool IsEmpty => Items.Count == 0;

    public IReadOnlyList<ChoiceItem> Targets => _targets ??=
    [
        new(ColorTargetType.Fill, Localizer.T("Fill")),
        new(ColorTargetType.Stroke, Localizer.T("Stroke")),
        new(ColorTargetType.Both, Localizer.T("Fill and stroke")),
    ];

    public IReadOnlyList<ChoiceItem> Modes => _modes ??=
    [
        new(ColorModeType.Random, Localizer.T("Random")),
        new(ColorModeType.InOrder, Localizer.T("In order")),
        new(ColorModeType.Gradient, Localizer.T("Gradient")),
    ];

    public ChoiceItem? Target
    {
        get => Targets.FirstOrDefault(item => Settings is { } s && item.Value.Equals(s.ColorTarget));
        set
        {
            if (value?.Value is ColorTargetType target && Settings is { } s && s.ColorTarget != target)
            {
                _editor.Change(settings => settings with { ColorTarget = target });
            }
        }
    }

    public ChoiceItem? Mode
    {
        get => Modes.FirstOrDefault(item => Settings is { } s && item.Value.Equals(s.ColorMode));
        set
        {
            if (value?.Value is ColorModeType mode && Settings is { } s && s.ColorMode != mode)
            {
                _editor.Change(settings => settings with { ColorMode = mode });
            }
        }
    }

    private GeneratorSettings? Settings => _editor.Selected?.Generator;

    /// <summary>Adds a color at the end: the fill for new shapes, or black without one.</summary>
    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        var color = _state.DefaultAppearance.Fill?.FlatColor ?? Color.FromRgb(0, 0, 0);
        _editor.Change(s => s with { Colors = s.Colors.Add(color) });
    }

    /// <summary>Appends the swatches of the document palette, as far as the list has room.</summary>
    [RelayCommand(CanExecute = nameof(CanCopyPalette))]
    private void CopyPalette() =>
        _editor.Change(s => s with { Colors = s.Colors.AddRange(_state.Document.Palette.Take(GeneratorSettings.MaxColors - s.Colors.Length)) });

    private bool CanAdd() => Settings is { } s && s.Colors.Length < GeneratorSettings.MaxColors;

    private bool CanCopyPalette() => CanAdd() && !_state.Document.Palette.IsEmpty;

    private void Remove(int index) => Edit(index, colors => colors.RemoveAt(index));

    private void Move(int index, int step)
    {
        var to = index + step;
        if (Settings is { } s && to >= 0 && to < s.Colors.Length)
        {
            Edit(index, colors => colors.RemoveAt(index).Insert(to, colors[index]));
        }
    }

    private void Edit(int index, Func<ImmutableArray<Color>, ImmutableArray<Color>> change)
    {
        if (Settings is { } s && index < s.Colors.Length)
        {
            _editor.Change(settings => settings with { Colors = change(settings.Colors) });
        }
    }

    private GeneratorColorViewModel CreateItem(int index) =>
        new(
            new ColorFieldViewModel(
                color => _editor.Preview(s => s with { Colors = s.Colors.SetItem(index, color!.Value) }),
                _editor.Commit,
                color =>
                {
                    if (color is { } chosen)
                    {
                        Edit(index, colors => colors.SetItem(index, chosen));
                    }
                }),
            new RelayCommand(() => Remove(index)),
            new RelayCommand(() => Move(index, -1)),
            new RelayCommand(() => Move(index, 1)));

    protected override void OnLanguageRefreshed()
    {
        _targets = _modes = null;
        OnPropertyChanged(string.Empty);
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorState.Document) or nameof(EditorState.SelectedShapeIds))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        var colors = Settings?.Colors ?? ImmutableArray<Color>.Empty;
        while (Items.Count > colors.Length)
        {
            Items.RemoveAt(Items.Count - 1);
        }

        while (Items.Count < colors.Length)
        {
            Items.Add(CreateItem(Items.Count));
        }

        for (var i = 0; i < colors.Length; i++)
        {
            Items[i].Color.SetEnabled(true);
            Items[i].Color.SetValue(colors[i], mixed: false);
        }

        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(Target));
        OnPropertyChanged(nameof(Mode));
        AddCommand.NotifyCanExecuteChanged();
        CopyPaletteCommand.NotifyCanExecuteChanged();
    }
}

/// <summary>One color of the list of a generator.</summary>
internal sealed record GeneratorColorViewModel(ColorFieldViewModel Color, IRelayCommand Remove, IRelayCommand MoveUp, IRelayCommand MoveDown);
