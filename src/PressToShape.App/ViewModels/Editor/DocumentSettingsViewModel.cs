using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Settings;
using PressToShape.App.Workspace;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The Document Settings dialog: the artboard size in a unit and the anchor that stays put. A side the user has not typed in keeps the exact
/// size of the document, whatever the unit shows.
/// </summary>
internal sealed partial class DocumentSettingsViewModel : LocalizedViewModel
{
    private static readonly SizeUnit[] UnitValues = [SizeUnit.Px, SizeUnit.Mm, SizeUnit.In];
    private static readonly string[] StoredUnits = ["px", "mm", "in"];

    private readonly ISettingsStore _settings;
    private double? _exactWidth;
    private double? _exactHeight;
    private bool _applying;

    /// <param name="localizer">Translates the texts and gives the culture of the numbers.</param>
    /// <param name="settings">Where the last unit is kept.</param>
    /// <param name="width">The artboard width of the document.</param>
    /// <param name="height">The artboard height of the document.</param>
    public DocumentSettingsViewModel(ILocalizer localizer, ISettingsStore settings, double width, double height)
        : base(localizer)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));

        Anchors =
        [
            .. new (string Name, double X, double Y)[]
            {
                (N("Top left"), 0, 0), (N("Top"), 0.5, 0), (N("Top right"), 1, 0),
                (N("Left"), 0, 0.5), (N("Center"), 0.5, 0.5), (N("Right"), 1, 0.5),
                (N("Bottom left"), 0, 1), (N("Bottom"), 0.5, 1), (N("Bottom right"), 1, 1),
            }.Select(a => new DocumentAnchorViewModel(localizer, a.Name, a.X, a.Y)),
        ];
        Anchors[4].IsSelected = true;

        var stored = _settings.Load().DocumentSettingsUnit;
        var index = stored is { ValueKind: JsonValueKind.String } value ? Array.IndexOf(StoredUnits, value.GetString()) : 0;

        _applying = true;
        SelectedUnitIndex = Math.Max(0, index);
        _exactWidth = width;
        _exactHeight = height;
        WidthText = Format(width);
        HeightText = Format(height);
        _applying = false;
    }

    /// <summary>Raised when the dialog should close.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Whether the dialog was closed by Apply.</summary>
    public bool IsConfirmed { get; private set; }

    /// <summary>The wanted width in px. Valid when <see cref="IsConfirmed"/>.</summary>
    public double Width { get; private set; }

    /// <summary>The wanted height in px. Valid when <see cref="IsConfirmed"/>.</summary>
    public double Height { get; private set; }

    /// <summary>The nine anchors, row by row from the top left.</summary>
    public IReadOnlyList<DocumentAnchorViewModel> Anchors { get; }

    public DocumentAnchorViewModel Anchor => Anchors.First(a => a.IsSelected);

    /// <summary>The unit names for the unit box. Units are not translated.</summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Bound from XAML, which needs an instance member.")]
    public IReadOnlyList<string> UnitNames => StoredUnits;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WidthError), nameof(HasWidthError), nameof(IsLandscape), nameof(IsPortrait))]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
    public partial string WidthText { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeightError), nameof(HasHeightError), nameof(IsLandscape), nameof(IsPortrait))]
    [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
    public partial string HeightText { get; set; } = string.Empty;

    /// <summary>The index of the unit in <see cref="UnitNames"/>.</summary>
    [ObservableProperty]
    public partial int SelectedUnitIndex { get; set; }

    public SizeUnit SelectedUnit => UnitValues[Math.Clamp(SelectedUnitIndex, 0, UnitValues.Length - 1)];

    public bool IsLandscape => TryGetWidth(out var w) && TryGetHeight(out var h) && w > h;

    public bool IsPortrait => TryGetWidth(out var w) && TryGetHeight(out var h) && h > w;

    public string? WidthError => _exactWidth is null ? SizeText.Error(WidthText, SelectedUnit, Localizer) : null;

    public string? HeightError => _exactHeight is null ? SizeText.Error(HeightText, SelectedUnit, Localizer) : null;

    public bool HasWidthError => WidthError is not null;

    public bool HasHeightError => HeightError is not null;

    partial void OnWidthTextChanged(string value)
    {
        if (!_applying)
        {
            _exactWidth = null;
        }
    }

    partial void OnHeightTextChanged(string value)
    {
        if (!_applying)
        {
            _exactHeight = null;
        }
    }

    partial void OnSelectedUnitIndexChanged(int oldValue, int newValue)
    {
        if (_applying)
        {
            return;
        }

        var oldUnit = UnitValues[Math.Clamp(oldValue, 0, UnitValues.Length - 1)];
        _applying = true;
        WidthText = _exactWidth is { } width ? Format(width) : SizeText.Convert(WidthText, oldUnit, SelectedUnit, Localizer.Culture);
        HeightText = _exactHeight is { } height ? Format(height) : SizeText.Convert(HeightText, oldUnit, SelectedUnit, Localizer.Culture);
        _applying = false;

        OnPropertyChanged(nameof(WidthError));
        OnPropertyChanged(nameof(HeightError));
        OnPropertyChanged(nameof(HasWidthError));
        OnPropertyChanged(nameof(HasHeightError));
        OnPropertyChanged(nameof(IsLandscape));
        OnPropertyChanged(nameof(IsPortrait));
        ApplyCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Swaps width and height when the current orientation is the other one.</summary>
    [RelayCommand]
    private void SetOrientation(bool landscape)
    {
        if ((landscape && !IsPortrait) || (!landscape && !IsLandscape))
        {
            return;
        }

        (_exactWidth, _exactHeight) = (_exactHeight, _exactWidth);
        _applying = true;
        (WidthText, HeightText) = (HeightText, WidthText);
        _applying = false;
    }

    [RelayCommand(CanExecute = nameof(CanApply))]
    private void Apply()
    {
        if (!TryGetWidth(out var width) || !TryGetHeight(out var height))
        {
            return;
        }

        Width = width;
        Height = height;

        // Load first, so the other settings are kept.
        var settings = _settings.Load();
        settings.DocumentSettingsUnit = JsonSerializer.SerializeToElement(StoredUnits[Array.IndexOf(UnitValues, SelectedUnit)]);
        _settings.Save(settings);

        IsConfirmed = true;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);

    private bool CanApply() => TryGetWidth(out _) && TryGetHeight(out _);

    private bool TryGetWidth(out double px) => TryGet(_exactWidth, WidthText, out px);

    private bool TryGetHeight(out double px) => TryGet(_exactHeight, HeightText, out px);

    // An exact size comes from the document and is taken as it is, even outside the limits of a new one.
    private bool TryGet(double? exact, string text, out double px)
    {
        if (exact is { } value)
        {
            px = value;
            return true;
        }

        return SizeText.TryGetPx(text, SelectedUnit, Localizer.Culture, out px);
    }

    private string Format(double px) => SizeText.Format(px, SelectedUnit, Localizer.Culture);
}
