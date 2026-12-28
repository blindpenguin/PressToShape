using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>
/// The tool column of the tablet layout: one icon per tool group (see <see cref="ToolGroups"/>), and the color buttons below.
/// It also holds what the variants column beside it shows.
/// </summary>
internal sealed partial class TabletToolColumnViewModel : ViewModelBase
{
    private readonly EditorState _state;

    public TabletToolColumnViewModel(ToolboxViewModel toolbox, EditorState state, ILocalizer localizer, SettingsBarViewModel colors)
    {
        ArgumentNullException.ThrowIfNull(toolbox);
        Colors = colors ?? throw new ArgumentNullException(nameof(colors));
        _state = state ?? throw new ArgumentNullException(nameof(state));
        Groups = ToolGroups.All.Select(definition => new ToolGroupViewModel(definition, toolbox, state, localizer)).ToList();

        VisibleGroups = Offered();
        Variants = [];
        RefreshVariants();

        // The column lives as long as the shell, so the subscription is never removed.
        _state.PropertyChanged += OnStateChanged;
    }

    /// <summary>Every group of tools.</summary>
    public IReadOnlyList<ToolGroupViewModel> Groups { get; }

    /// <summary>The icons from top to bottom: the groups with tools for the active layer.</summary>
    [ObservableProperty] public partial IReadOnlyList<ToolGroupViewModel> VisibleGroups { get; private set; }

    /// <summary>The tools of the group of the active tool; empty for a tool without variants.</summary>
    [ObservableProperty] public partial IReadOnlyList<ToolItemViewModel> Variants { get; private set; }

    /// <summary>Whether the variants column has something to choose from.</summary>
    [ObservableProperty] public partial bool HasVariants { get; private set; }

    /// <summary>What the color buttons below the icons show. It is the view model of the settings bar, which holds their rules.</summary>
    public SettingsBarViewModel Colors { get; }

    private List<ToolGroupViewModel> Offered() =>
        Groups.Where(group => group.Members.Any(member => member.Definition.Fits(_state.IsSketchLayerActive))).ToList();

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsSketchLayerActive))
        {
            VisibleGroups = Offered();
        }
        else if (e.PropertyName == nameof(EditorState.ActiveTool))
        {
            RefreshVariants();
        }
    }

    private void RefreshVariants()
    {
        var group = Groups.FirstOrDefault(candidate => candidate.IsGroup && candidate.Members.Any(member => member.Definition.Tool == _state.ActiveTool));
        Variants = group?.Members ?? [];
        HasVariants = group is not null;
    }
}
