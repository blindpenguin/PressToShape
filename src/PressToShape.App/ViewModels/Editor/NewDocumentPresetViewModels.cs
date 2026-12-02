using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One preset of the new document dialog: its translated name, its size in px and whether it is the chosen one.</summary>
internal sealed partial class NewDocumentPresetViewModel : LocalizedViewModel
{
    public NewDocumentPresetViewModel(DocumentPreset preset, ILocalizer localizer)
        : base(localizer)
    {
        Preset = preset;
    }

    public DocumentPreset Preset { get; }

    public string Name => Localizer.T(Preset.Name);

    /// <summary>The size as plain numbers, for example "794 × 1123". It is not translated.</summary>
    public string SizeText => string.Create(Localizer.Culture, $"{Preset.Width:0} × {Preset.Height:0}");

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}

/// <summary>A titled group of presets.</summary>
internal sealed class NewDocumentPresetGroupViewModel : LocalizedViewModel
{
    private readonly string _name;

    public NewDocumentPresetGroupViewModel(PresetGroup group, ILocalizer localizer)
        : base(localizer)
    {
        _name = group.Name;
        Presets = group.Presets.Select(p => new NewDocumentPresetViewModel(p, localizer)).ToList();
    }

    public string Name => Localizer.T(_name);

    public IReadOnlyList<NewDocumentPresetViewModel> Presets { get; }
}

/// <summary>A recent file in the list of the dialog.</summary>
internal sealed record NewDocumentRecentEntry(string Name, string Path, string? Folder)
{
    public static NewDocumentRecentEntry From(string path)
    {
        var separator = path.LastIndexOfAny(['/', '\\']);
        return new NewDocumentRecentEntry(path[(separator + 1)..], path, separator > 0 ? path[..separator] : null);
    }
}
