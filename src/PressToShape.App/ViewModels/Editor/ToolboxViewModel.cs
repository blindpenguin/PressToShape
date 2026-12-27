using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>State of the tool column: tool list, active tool, shortcut lookup, and the color squares below the tools.</summary>
internal sealed partial class ToolboxViewModel : ViewModelBase
{
    private readonly EditorState _state;

    /// <param name="swatches">The fill and stroke squares. Without them the squares cannot be used.</param>
    public ToolboxViewModel(EditorState state, ILocalizer localizer, SwatchesViewModel? swatches = null)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        _state = state ?? throw new ArgumentNullException(nameof(state));
        Swatches = swatches;

        var items = new List<ToolItemViewModel>();
        foreach (var definition in ToolDefinitions.All)
        {
            items.Add(new ToolItemViewModel(localizer, definition, SelectToolCommand, _state.ActiveTool == definition.Tool));
        }

        Tools = items;
        VisibleTools = Offered();
        _state.PropertyChanged += OnStateChanged;
    }

    /// <summary>All tools in display order.</summary>
    public IReadOnlyList<ToolItemViewModel> Tools { get; }

    /// <summary>The tools of the column: those that work on the active layer.</summary>
    [ObservableProperty] public partial IReadOnlyList<ToolItemViewModel> VisibleTools { get; private set; }

    public SwatchesViewModel? Swatches { get; }

    public Tool ActiveTool => _state.ActiveTool;

    /// <summary>Selects a tool. The tool column and toolbar toggles reflect it through <see cref="EditorState.ActiveTool"/>.</summary>
    [RelayCommand]
    private void SelectTool(Tool tool) => _state.ActiveTool = tool;

    /// <summary>Selects the tool for a shortcut key. Returns false if the key has no tool.</summary>
    public bool TrySelectByKey(char key)
    {
        var definition = ToolDefinitions.FindByShortcut(key, _state.IsSketchLayerActive);
        if (definition is null)
        {
            return false;
        }

        _state.ActiveTool = definition.Tool;
        return true;
    }

    private List<ToolItemViewModel> Offered() => Tools.Where(tool => tool.Definition.Fits(_state.IsSketchLayerActive)).ToList();

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsSketchLayerActive))
        {
            VisibleTools = Offered();
        }

        if (e.PropertyName != nameof(EditorState.ActiveTool))
        {
            return;
        }

        foreach (var tool in Tools)
        {
            tool.IsActive = tool.Definition.Tool == _state.ActiveTool;
        }

        OnPropertyChanged(nameof(ActiveTool));
    }
}
