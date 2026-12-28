using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Tablet;

/// <summary>The favorite tools that float over the left side of the tablet canvas: the set of the active layer type.</summary>
internal sealed partial class FavoriteToolsViewModel : ViewModelBase
{
    private readonly EditorState _state;
    private readonly ToolboxViewModel _toolbox;
    private readonly ToolFavorites _favorites;

    public FavoriteToolsViewModel(ToolboxViewModel toolbox, EditorState state, ToolFavorites favorites)
    {
        _toolbox = toolbox ?? throw new ArgumentNullException(nameof(toolbox));
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _favorites = favorites ?? throw new ArgumentNullException(nameof(favorites));

        Items = [];
        Refresh();

        // Lives as long as the shell, so the subscriptions are never removed.
        _state.PropertyChanged += OnStateChanged;
        _favorites.Changed += (_, _) => Refresh();
    }

    /// <summary>The buttons from top to bottom. Each item selects its tool and says whether it is the active one.</summary>
    [ObservableProperty] public partial IReadOnlyList<ToolItemViewModel> Items { get; private set; }

    private void Refresh() =>
        Items = _favorites.Get(_state.IsSketchLayerActive)
            .Select(tool => _toolbox.Tools.First(item => item.Definition.Tool == tool))
            .ToList();

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsSketchLayerActive))
        {
            Refresh();
        }
    }
}
