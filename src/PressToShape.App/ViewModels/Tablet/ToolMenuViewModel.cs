using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using PressToShape.App.Localization;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>One tool in the tool menu. <see cref="IsPinned"/> says whether it is a favorite.</summary>
internal sealed record ToolMenuEntry(ToolItemViewModel Tool, bool IsPinned);

/// <summary>A titled group of the tool menu with the entries that the search left.</summary>
internal sealed record ToolMenuSection(string Title, IReadOnlyList<ToolMenuEntry> Entries);

/// <summary>
/// The tool menu that the button at the left end of the tablet status bar opens: every tool of the active layer type, a search, and the edit
/// mode for the favorites. It selects tools through <see cref="ToolboxViewModel"/>; the favorites are in <see cref="ToolFavorites"/>.
/// </summary>
internal sealed partial class ToolMenuViewModel : LocalizedViewModel
{
    private readonly EditorState _state;
    private readonly ToolboxViewModel _toolbox;
    private readonly ToolFavorites _favorites;

    public ToolMenuViewModel(ToolboxViewModel toolbox, EditorState state, ToolFavorites favorites, ILocalizer localizer, SettingsBarViewModel colors)
        : base(localizer)
    {
        _toolbox = toolbox ?? throw new ArgumentNullException(nameof(toolbox));
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _favorites = favorites ?? throw new ArgumentNullException(nameof(favorites));
        Colors = colors ?? throw new ArgumentNullException(nameof(colors));

        Groups = [];
        Refresh();

        // The menu lives as long as the shell, so the subscriptions are never removed.
        _state.PropertyChanged += OnStateChanged;
        _favorites.Changed += (_, _) => Refresh();
    }

    /// <summary>What the color buttons beside the menu button show. It is the view model of the settings bar, which holds their rules.</summary>
    public SettingsBarViewModel Colors { get; }

    [ObservableProperty] public partial bool IsOpen { get; private set; }

    /// <summary>What is in the search field.</summary>
    [ObservableProperty] public partial string SearchText { get; set; } = string.Empty;

    /// <summary>Whether a tap on a tool pins or unpins it.</summary>
    [ObservableProperty] public partial bool IsEditing { get; private set; }

    /// <summary>Whether one more tool was tapped than the favorites hold.</summary>
    [ObservableProperty] public partial bool IsFull { get; private set; }

    /// <summary>The groups with a tool that fits the search.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoMatch))]
    public partial IReadOnlyList<ToolMenuSection> Groups { get; private set; }

    public bool HasNoMatch => Groups.Count == 0;

    /// <summary>The icon of the active tool, which the menu button shows.</summary>
    public MaterialIconKind ActiveIcon => ToolDefinitions.Get(_state.ActiveTool).Icon;

    /// <summary>Ends the menu. The search, the edit mode and the message do not stay for the next time.</summary>
    public void Close()
    {
        IsOpen = false;
        IsEditing = false;
        IsFull = false;
        SearchText = string.Empty;
    }

    [RelayCommand]
    private void ToggleOpen()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            IsOpen = true;
        }
    }

    [RelayCommand]
    private void ToggleEdit()
    {
        IsEditing = !IsEditing;
        IsFull = false;
    }

    /// <summary>A tap on a tool: selects it and closes the menu, or in edit mode pins or unpins it.</summary>
    [RelayCommand]
    private void Pick(ToolMenuEntry entry)
    {
        var tool = entry.Tool.Definition.Tool;
        if (IsEditing)
        {
            IsFull = !_favorites.TryToggle(tool, _state.IsSketchLayerActive);
            return;
        }

        _toolbox.SelectToolCommand.Execute(tool);
        Close();
    }

    protected override void OnLanguageRefreshed() => Refresh();

    partial void OnSearchTextChanged(string value) => Refresh();

    private void Refresh()
    {
        var sketch = _state.IsSketchLayerActive;
        var pinned = _favorites.Get(sketch);
        var compare = Localizer.Culture.CompareInfo;
        var search = (SearchText ?? string.Empty).Trim();

        Groups = ToolMenuGroups.For(sketch)
            .Select(group => new ToolMenuSection(
                Localizer.T(group.Title),
                group.Tools
                    .Select(tool => _toolbox.Tools.First(item => item.Definition.Tool == tool))
                    .Where(item => compare.IndexOf(item.Name, search, CompareOptions.IgnoreCase) >= 0)
                    .Select(item => new ToolMenuEntry(item, pinned.Contains(item.Definition.Tool)))
                    .ToList()))
            .Where(section => section.Entries.Count > 0)
            .ToList();
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsSketchLayerActive))
        {
            IsFull = false;
            Refresh();
        }
        else if (e.PropertyName == nameof(EditorState.ActiveTool))
        {
            OnPropertyChanged(nameof(ActiveIcon));
        }
    }
}
