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
/// Only one group flyout is open at a time.
/// </summary>
internal sealed partial class TabletToolColumnViewModel : ViewModelBase
{
    private readonly EditorState _state;

    public TabletToolColumnViewModel(ToolboxViewModel toolbox, EditorState state, ILocalizer localizer, SideBarViewModel colors)
    {
        ArgumentNullException.ThrowIfNull(toolbox);
        Colors = colors ?? throw new ArgumentNullException(nameof(colors));
        _state = state ?? throw new ArgumentNullException(nameof(state));
        Groups = ToolGroups.All.Select(definition => new ToolGroupViewModel(definition, toolbox, state, localizer)).ToList();

        VisibleGroups = Offered();
        _state.PropertyChanged += OnStateChanged;

        // The column lives as long as the shell, so the subscriptions are never removed.
        foreach (var group in Groups)
        {
            group.PropertyChanged += OnGroupChanged;
        }
    }

    /// <summary>Every group of tools.</summary>
    public IReadOnlyList<ToolGroupViewModel> Groups { get; }

    /// <summary>The icons from top to bottom: the groups with tools for the active layer.</summary>
    [ObservableProperty] public partial IReadOnlyList<ToolGroupViewModel> VisibleGroups { get; private set; }

    /// <summary>What the color buttons below the icons show. It is the view model of the side column, which holds their rules.</summary>
    public SideBarViewModel Colors { get; }

    /// <summary>Whether a group flyout is open.</summary>
    public bool HasOpenFlyout => Groups.Any(group => group.IsFlyoutOpen);

    /// <summary>Closes every open group flyout.</summary>
    public void CloseFlyouts()
    {
        foreach (var group in Groups)
        {
            group.IsFlyoutOpen = false;
        }
    }

    private List<ToolGroupViewModel> Offered() =>
        Groups.Where(group => group.Members.Any(member => member.Definition.Fits(_state.IsSketchLayerActive))).ToList();

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsSketchLayerActive))
        {
            CloseFlyouts();
            VisibleGroups = Offered();
        }
    }

    private void OnGroupChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ToolGroupViewModel.IsFlyoutOpen) || sender is not ToolGroupViewModel opened)
        {
            return;
        }

        if (opened.IsFlyoutOpen)
        {
            foreach (var other in Groups.Where(group => !ReferenceEquals(group, opened)))
            {
                other.IsFlyoutOpen = false;
            }
        }

        OnPropertyChanged(nameof(HasOpenFlyout));
    }
}
