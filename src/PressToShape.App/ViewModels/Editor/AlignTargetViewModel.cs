using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>The "Align to" choice. The Properties view and the desktop toolbar show it, and both follow the same remembered setting.</summary>
internal sealed class AlignTargetViewModel : LocalizedViewModel
{
    private readonly AlignPreferences _preferences;
    private IReadOnlyList<AlignTargetItem>? _targets;

    public AlignTargetViewModel(AlignPreferences preferences, ILocalizer localizer)
        : base(localizer)
    {
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        // The preference and the view models that show it all live as long as the app, so this is never removed.
        _preferences.Changed += (_, _) => OnPropertyChanged(nameof(Choice));
    }

    /// <summary>The entries of the dropdown, with translated names. Rebuilt when the language changes.</summary>
    public IReadOnlyList<AlignTargetItem> Targets => _targets ??= Build();

    /// <summary>What Align lines the objects up to. Two-way, and the setting is remembered.</summary>
    public AlignTargetItem Choice
    {
        get => Targets.First(item => item.Target == _preferences.Target);
        set
        {
            if (value is not null)
            {
                _preferences.Target = value.Target;
            }
        }
    }

    protected override void OnLanguageRefreshed() => _targets = null;

    private IReadOnlyList<AlignTargetItem> Build() =>
    [
        new(AlignTarget.Selection, Localizer.T("Selection")),
        new(AlignTarget.Artboard, Localizer.T("Artboard")),
        new(AlignTarget.FirstSelected, Localizer.T("First selected")),
        new(AlignTarget.LastSelected, Localizer.T("Last selected")),
        new(AlignTarget.Largest, Localizer.T("Largest object")),
        new(AlignTarget.Smallest, Localizer.T("Smallest object")),
    ];
}
