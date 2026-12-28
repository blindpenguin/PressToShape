using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The content of the settings window: a copy of the user settings that the user edits, and the rules for applying it.
/// Nothing reaches <see cref="SnapPreferences"/> or the language before <see cref="Apply"/> (the window has OK and Cancel).
/// The categories, the navigation and the commands are in the other part of this class.
/// </summary>
internal sealed partial class SettingsViewModel : LocalizedViewModel
{
    private readonly SnapPreferences _snapping;
    private readonly CultureInfo _systemUiCulture;
    private readonly bool _defaultShowRulers;
    private readonly AutosavePreferences _autosave;
    private readonly PenPreferences _pen;
    private readonly IFileAssociation? _association;
    private readonly IFileAssociation? _svgAssociation;

    /// <param name="snapping">The settings that the window edits and applies to.</param>
    /// <param name="localizer">Translates the texts, gives the languages and the culture for the spacing text.</param>
    /// <param name="systemUiCulture">The culture of the system, for the default language of Restore defaults.</param>
    /// <param name="defaultShowRulers">Whether the rulers are shown on a new installation of this layout.</param>
    /// <param name="autosave">The autosave switch.</param>
    /// <param name="association">Opens drawings on a double-click, or <c>null</c> where that cannot be set up.</param>
    /// <param name="svgAssociation">Offers the app for SVG files, or <c>null</c> where that cannot be set up.</param>
    /// <param name="palettes">What the Palettes page needs, or <c>null</c> for a window without that page.</param>
    public SettingsViewModel(SnapPreferences snapping, ILocalizer localizer, CultureInfo systemUiCulture, bool defaultShowRulers, AutosavePreferences autosave, PaletteSettingsServices? palettes = null, PenPreferences? pen = null, IFileAssociation? association = null, IFileAssociation? svgAssociation = null)
        : base(localizer)
    {
        _snapping = snapping ?? throw new ArgumentNullException(nameof(snapping));
        _systemUiCulture = systemUiCulture ?? throw new ArgumentNullException(nameof(systemUiCulture));
        _defaultShowRulers = defaultShowRulers;
        _autosave = autosave ?? throw new ArgumentNullException(nameof(autosave));

        Languages = localizer.Languages;
        SelectedLanguage = FindLanguage(localizer.LanguageCode);
        ShowRulers = snapping.ShowRulers;
        ShowGrid = snapping.ShowGrid;
        GridSpacingText = FormatSpacing(snapping.GridSpacing);
        SnapToGrid = snapping.SnapToGrid;
        SnapToObjects = snapping.SnapToObjects;
        SmartGuides = snapping.SmartGuides;
        ShowGuides = snapping.ShowGuides;
        Autosave = autosave.Enabled;
        _association = association;
        OpenDrawingFiles = association?.IsRegistered == true;
        _svgAssociation = svgAssociation;
        OpenSvgFiles = svgAssociation?.IsRegistered == true;
        _pen = pen ?? PenPreferences.InMemory();
        PenOnly = _pen.PenOnly;
        Palettes = palettes is null ? null : new PalettesSettingsPageViewModel(palettes, localizer);
        InitializeNavigation();
    }

    /// <summary>The Palettes page, with its own copy of the stored palettes. <c>null</c> where there is none.</summary>
    public PalettesSettingsPageViewModel? Palettes { get; }

    /// <summary>Stores the changes of the Palettes page. Called after OK, and not for Cancel.</summary>
    public Task SavePalettesAsync() => Palettes?.SaveAsync() ?? Task.CompletedTask;

    /// <summary>Whether the autosave switch is offered. A layout without recovery copies turns it off.</summary>
    public bool OffersAutosave { get; init; } = true;

    /// <summary>Whether the switch for opening drawings on a double-click is offered.</summary>
    public bool OffersFileAssociation => _association is not null;

    /// <summary>Whether drawings open with the app on a double-click. The shell registers it after OK.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool OpenDrawingFiles { get; set; }

    /// <summary>Whether the switch for offering the app for SVG files is there.</summary>
    public bool OffersSvgAssociation => _svgAssociation is not null;

    /// <summary>Whether the system offers the app for SVG files. The shell registers it after OK.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool OpenSvgFiles { get; set; }

    /// <summary>The languages the user can choose from, each with its name in its own language.</summary>
    public IReadOnlyList<LanguageInfo> Languages { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial LanguageInfo SelectedLanguage { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool ShowRulers { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool ShowGrid { get; set; }

    /// <summary>The grid spacing as the user typed it, in the culture of the language.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges), nameof(GridSpacingError), nameof(HasGridSpacingError), nameof(CanApply))]
    public partial string GridSpacingText { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool SnapToGrid { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool SnapToObjects { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool SmartGuides { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool ShowGuides { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool PenOnly { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanges))]
    public partial bool Autosave { get; set; }

    /// <summary>The message for an invalid grid spacing, or <c>null</c> when the text is valid.</summary>
    public string? GridSpacingError => TryGetSpacing(out _)
        ? null
        : string.Format(Localizer.Culture, Localizer.T("Enter a number from {0} to {1}."), SnapPreferences.MinSpacing, SnapPreferences.MaxSpacing);

    /// <summary>Whether <see cref="GridSpacingError"/> has a message. The page shows the message only then.</summary>
    public bool HasGridSpacingError => GridSpacingError is not null;

    /// <summary>Whether the values can be applied: no field has an error.</summary>
    public bool CanApply => GridSpacingError is null;

    /// <summary>Whether any value differs from the one that is in use.</summary>
    public bool HasChanges =>
        SelectedLanguage.Code != Localizer.LanguageCode
        || ShowRulers != _snapping.ShowRulers
        || ShowGrid != _snapping.ShowGrid
        || SnapToGrid != _snapping.SnapToGrid
        || SnapToObjects != _snapping.SnapToObjects
        || SmartGuides != _snapping.SmartGuides
        || ShowGuides != _snapping.ShowGuides
        || Autosave != _autosave.Enabled
        || PenOnly != _pen.PenOnly
        || OpenDrawingFiles != (_association?.IsRegistered == true)
        || OpenSvgFiles != (_svgAssociation?.IsRegistered == true)
        || Palettes?.HasChanges == true
        || (TryGetSpacing(out var spacing) && spacing != _snapping.GridSpacing);

    /// <summary>
    /// Writes the values that differ from the ones in use. An invalid spacing is skipped. The language is switched last,
    /// so the other values are already stored when the texts refresh.
    /// </summary>
    public void Apply()
    {
        _pen.PenOnly = PenOnly;
        _snapping.ShowRulers = ShowRulers;
        _snapping.ShowGrid = ShowGrid;
        if (TryGetSpacing(out var spacing))
        {
            _snapping.GridSpacing = spacing;
        }

        _snapping.SnapToGrid = SnapToGrid;
        _snapping.SnapToObjects = SnapToObjects;
        _snapping.SmartGuides = SmartGuides;
        _snapping.ShowGuides = ShowGuides;
        _autosave.Enabled = Autosave;

        if (SelectedLanguage.Code != Localizer.LanguageCode)
        {
            Localizer.SetLanguage(SelectedLanguage.Code);
        }
    }

    partial void InitializeNavigation();

    private bool TryGetSpacing(out double spacing) =>
        NumberParsing.TryParse(GridSpacingText, Localizer.Culture, out spacing) && SnapPreferences.IsValidSpacing(spacing);

    private string FormatSpacing(double spacing) => spacing.ToString("0.###", Localizer.Culture);

    private LanguageInfo FindLanguage(string code) =>
        Languages.FirstOrDefault(l => l.Code == code) ?? Languages[0];
}
