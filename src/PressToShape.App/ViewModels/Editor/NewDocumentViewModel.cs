using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// The content of the new document dialog: the presets, the custom size with its unit and orientation, the recent files and the Open button.
/// The dialog ends with an <see cref="Outcome"/>. Opening a file is done by the callbacks of the creator, because that needs the file service.
/// </summary>
internal sealed partial class NewDocumentViewModel : LocalizedViewModel
{
    private static readonly SizeUnit[] UnitValues = [SizeUnit.Px, SizeUnit.Mm, SizeUnit.In];

    private readonly RecentFiles _recent;
    private readonly Func<Task<bool>> _openFile;
    private readonly Func<string, Task<bool>> _openRecent;
    private bool _applying;
    private bool _closed;

    /// <param name="localizer">Translates the texts and gives the culture of the numbers.</param>
    /// <param name="recent">The recent files. An entry that cannot be opened is removed from it.</param>
    /// <param name="openFile">Asks for a file and opens it. Returns whether a document was loaded (false: cancelled or failed, the dialog stays).</param>
    /// <param name="openRecent">Opens the file of the path. Returns whether a document was loaded.</param>
    public NewDocumentViewModel(ILocalizer localizer, RecentFiles recent, Func<Task<bool>> openFile, Func<string, Task<bool>> openRecent)
        : base(localizer)
    {
        _recent = recent ?? throw new ArgumentNullException(nameof(recent));
        _openFile = openFile ?? throw new ArgumentNullException(nameof(openFile));
        _openRecent = openRecent ?? throw new ArgumentNullException(nameof(openRecent));

        Groups = DocumentPresets.Groups.Select(g => new NewDocumentPresetGroupViewModel(g, localizer)).ToList();
        SelectedGroup = Groups[0];
        RecentEntries = _recent.Paths.Select(NewDocumentRecentEntry.From).ToList();
    }

    /// <summary>Raised once, when the dialog should close. <see cref="Outcome"/> says why.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>How the dialog ended. <see cref="NewDocumentOutcome.Cancelled"/> until a choice is made.</summary>
    public NewDocumentOutcome Outcome { get; private set; }

    /// <summary>The chosen width in px. Valid when <see cref="Outcome"/> is <see cref="NewDocumentOutcome.Created"/>.</summary>
    public double CreatedWidth { get; private set; }

    /// <summary>The chosen height in px. Valid when <see cref="Outcome"/> is <see cref="NewDocumentOutcome.Created"/>.</summary>
    public double CreatedHeight { get; private set; }

    public IReadOnlyList<NewDocumentPresetGroupViewModel> Groups { get; }

    /// <summary>The category whose presets are shown. It starts on the first one. Changing it does not change the chosen preset or the fields.</summary>
    [ObservableProperty]
    public partial NewDocumentPresetGroupViewModel SelectedGroup { get; set; } = null!;

    /// <summary>The unit names for the unit box. Units are not translated.</summary>
    public IReadOnlyList<string> UnitNames { get; } = ["px", "mm", "in"];

    public IReadOnlyList<NewDocumentRecentEntry> RecentEntries { get; private set; }

    public bool HasRecent => RecentEntries.Count > 0;

    public bool HasNoRecent => RecentEntries.Count == 0;

    /// <summary>The chosen preset, or <c>null</c> for a custom size.</summary>
    public NewDocumentPresetViewModel? SelectedPreset { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WidthError), nameof(HasWidthError), nameof(IsLandscape), nameof(IsPortrait))]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    public partial string WidthText { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeightError), nameof(HasHeightError), nameof(IsLandscape), nameof(IsPortrait))]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    public partial string HeightText { get; set; } = string.Empty;

    /// <summary>The index of the unit in <see cref="UnitNames"/>.</summary>
    [ObservableProperty]
    public partial int SelectedUnitIndex { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    public partial bool IsBusy { get; private set; }

    public SizeUnit SelectedUnit => UnitValues[Math.Clamp(SelectedUnitIndex, 0, UnitValues.Length - 1)];

    /// <summary>Whether the width is greater than the height. Neither orientation is marked for equal or invalid values.</summary>
    public bool IsLandscape => TryGetPx(WidthText, SelectedUnit, out var w) && TryGetPx(HeightText, SelectedUnit, out var h) && w > h;

    public bool IsPortrait => TryGetPx(WidthText, SelectedUnit, out var w) && TryGetPx(HeightText, SelectedUnit, out var h) && h > w;

    public string? WidthError => ErrorFor(WidthText);

    public string? HeightError => ErrorFor(HeightText);

    public bool HasWidthError => WidthError is not null;

    public bool HasHeightError => HeightError is not null;

    /// <summary>Whether both values are valid sizes.</summary>
    public bool CanCreate => !IsBusy && TryGetPx(WidthText, SelectedUnit, out _) && TryGetPx(HeightText, SelectedUnit, out _);

    partial void OnWidthTextChanged(string value) => ClearPresetUnlessApplying();

    partial void OnHeightTextChanged(string value) => ClearPresetUnlessApplying();

    partial void OnSelectedUnitIndexChanged(int oldValue, int newValue)
    {
        var oldUnit = UnitValues[Math.Clamp(oldValue, 0, UnitValues.Length - 1)];
        var newUnit = SelectedUnit;
        var preset = SelectedPreset;
        _applying = true;
        try
        {
            if (preset is not null)
            {
                WidthText = Format(preset.Preset.Width, newUnit);
                HeightText = Format(preset.Preset.Height, newUnit);
            }
            else
            {
                WidthText = Convert(WidthText, oldUnit, newUnit);
                HeightText = Convert(HeightText, oldUnit, newUnit);
            }
        }
        finally
        {
            _applying = false;
        }

        OnPropertyChanged(nameof(WidthError));
        OnPropertyChanged(nameof(HeightError));
        OnPropertyChanged(nameof(HasWidthError));
        OnPropertyChanged(nameof(HasHeightError));
        OnPropertyChanged(nameof(IsLandscape));
        OnPropertyChanged(nameof(IsPortrait));
        CreateCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Takes the size of a preset into the fields, in the current unit.</summary>
    [RelayCommand]
    private void SelectPreset(NewDocumentPresetViewModel? preset)
    {
        if (preset is null || ReferenceEquals(preset, SelectedPreset))
        {
            return;
        }

        _applying = true;
        try
        {
            WidthText = Format(preset.Preset.Width, SelectedUnit);
            HeightText = Format(preset.Preset.Height, SelectedUnit);
        }
        finally
        {
            _applying = false;
        }

        SetSelectedPreset(preset);
    }

    /// <summary>Takes the size of a preset and creates the document at once (a double click on a row).</summary>
    [RelayCommand]
    private void CreateFromPreset(NewDocumentPresetViewModel? preset)
    {
        SelectPreset(preset);
        if (preset is not null)
        {
            Create();
        }
    }

    /// <summary>Swaps width and height when the current orientation is the other one. Equal or invalid values stay as they are.</summary>
    [RelayCommand]
    private void SetOrientation(bool landscape)
    {
        if ((landscape && !IsPortrait) || (!landscape && !IsLandscape))
        {
            return;
        }

        (WidthText, HeightText) = (HeightText, WidthText);
    }

    /// <summary>Ends the dialog with the size of the fields. Does nothing while a value is invalid.</summary>
    [RelayCommand(CanExecute = nameof(CanCreate))]
    private void Create()
    {
        // Execute does not check CanExecute, so a caller that skips it cannot create a document of an invalid size.
        if (!CanCreate || !TryGetPx(WidthText, SelectedUnit, out var width) || !TryGetPx(HeightText, SelectedUnit, out var height))
        {
            return;
        }

        CreatedWidth = width;
        CreatedHeight = height;
        Close(NewDocumentOutcome.Created);
    }

    /// <summary>Ends the dialog without a choice.</summary>
    [RelayCommand]
    private void Cancel() => Close(NewDocumentOutcome.Cancelled);

    /// <summary>Asks for a file and opens it. The dialog closes only when a document was loaded.</summary>
    [RelayCommand]
    private async Task OpenFileAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            if (await _openFile())
            {
                Close(NewDocumentOutcome.Opened);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Opens a recent file. When it cannot be opened the entry is removed and the dialog stays.</summary>
    [RelayCommand]
    private async Task OpenRecentAsync(string? path)
    {
        if (IsBusy || string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        IsBusy = true;
        try
        {
            if (await _openRecent(path))
            {
                Close(NewDocumentOutcome.Opened);
                return;
            }

            _recent.Remove(path);
            RecentEntries = _recent.Paths.Select(NewDocumentRecentEntry.From).ToList();
            OnPropertyChanged(nameof(RecentEntries));
            OnPropertyChanged(nameof(HasRecent));
            OnPropertyChanged(nameof(HasNoRecent));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Close(NewDocumentOutcome outcome)
    {
        if (_closed)
        {
            return;
        }

        _closed = true;
        Outcome = outcome;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ClearPresetUnlessApplying()
    {
        if (!_applying)
        {
            SetSelectedPreset(null);
        }
    }

    private void SetSelectedPreset(NewDocumentPresetViewModel? preset)
    {
        if (SelectedPreset is { } previous)
        {
            previous.IsSelected = false;
        }

        SelectedPreset = preset;
        if (preset is not null)
        {
            preset.IsSelected = true;
        }

        OnPropertyChanged(nameof(SelectedPreset));
    }

    private string? ErrorFor(string text) =>
        string.IsNullOrWhiteSpace(text) || TryGetPx(text, SelectedUnit, out _)
            ? null
            : string.Format(
                Localizer.Culture,
                Localizer.T("Enter a size from {0} to {1} px."),
                DocumentSize.MinPx.ToString("0", Localizer.Culture),
                DocumentSize.MaxPx.ToString("0", Localizer.Culture));

    private bool TryGetPx(string text, SizeUnit unit, out double px)
    {
        px = 0;
        if (!NumberParsing.TryParse(text, Localizer.Culture, out var value))
        {
            return false;
        }

        px = DocumentSize.ToPx(value, unit);
        return DocumentSize.IsValidPx(px);
    }

    private string Format(double px, SizeUnit unit) => DocumentSize.FromPx(px, unit).ToString("0.##", Localizer.Culture);

    // A value that is not a number is left as the user typed it.
    private string Convert(string text, SizeUnit from, SizeUnit to) =>
        NumberParsing.TryParse(text, Localizer.Culture, out var value) ? Format(DocumentSize.ToPx(value, from), to) : text;
}
