using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.App.ViewModels.Editor;

// The Live Shape section of the Properties tab: the mode of a selected child of a live shape, and a hint for a live shape without a result.
// A child has no fill, stroke or opacity of its own while it is inside (the live shape has them), so the Appearance section is hidden for it.
internal sealed partial class PropertiesViewModel
{
    private readonly LiveShapeEditor? _liveShapes;
    private ShapeLocation? _liveChild;
    private bool _liveChildSelected;
    private bool _liveEmpty;

    /// <summary>Whether exactly one shape is selected and it is a child of a live shape: its mode can be shown.</summary>
    public bool ShowLiveMode => Sections != PropertiesSection.None && _liveChild is not null;

    /// <summary>Whether one live shape is selected whose result is empty, so the hint is shown.</summary>
    public bool ShowLiveEmptyHint => Sections != PropertiesSection.None && _liveEmpty;

    /// <summary>Whether the Live Shape section is shown.</summary>
    public bool ShowLiveShape => ShowLiveMode || ShowLiveEmptyHint;

    /// <summary>
    /// Whether the mode can be changed: the child is not the lowest shown child (the others are combined onto it, so its mode has no effect)
    /// and the live shape can be edited.
    /// </summary>
    public bool LiveModeEnabled => ShowLiveMode && _liveChild is { Parent: { } live } child && !IsBottomChild(live, child.Shape) && _liveShapes?.CanSetOperation == true;

    /// <summary>Whether the selected child adds (union).</summary>
    public bool IsLiveModeAdd => _liveChild?.Shape.LiveOperation == PathOperationType.Union;

    /// <summary>Whether the selected child subtracts (difference).</summary>
    public bool IsLiveModeSubtract => _liveChild?.Shape.LiveOperation == PathOperationType.Difference;

    /// <summary>Whether the selected child intersects.</summary>
    public bool IsLiveModeIntersect => _liveChild?.Shape.LiveOperation == PathOperationType.Intersection;

    /// <summary>Whether the selected child excludes (exclusive or).</summary>
    public bool IsLiveModeExclude => _liveChild?.Shape.LiveOperation == PathOperationType.Exclusion;

    /// <summary>Whether a child of a live shape is selected, so the appearance is not shown for it.</summary>
    private bool HasLiveChildSelected => _liveChildSelected;

    /// <summary>Sets the mode of the selected child to Add, as one step.</summary>
    [RelayCommand(CanExecute = nameof(LiveModeEnabled))]
    private Task SetLiveModeAdd() => SetLiveMode(PathOperationType.Union);

    /// <summary>Sets the mode of the selected child to Subtract, as one step.</summary>
    [RelayCommand(CanExecute = nameof(LiveModeEnabled))]
    private Task SetLiveModeSubtract() => SetLiveMode(PathOperationType.Difference);

    /// <summary>Sets the mode of the selected child to Intersect, as one step.</summary>
    [RelayCommand(CanExecute = nameof(LiveModeEnabled))]
    private Task SetLiveModeIntersect() => SetLiveMode(PathOperationType.Intersection);

    /// <summary>Sets the mode of the selected child to Exclude, as one step.</summary>
    [RelayCommand(CanExecute = nameof(LiveModeEnabled))]
    private Task SetLiveModeExclude() => SetLiveMode(PathOperationType.Exclusion);

    private Task SetLiveMode(PathOperationType operation) => _liveShapes?.SetOperationAsync(operation) ?? Task.CompletedTask;

    private static bool IsBottomChild(GroupShape live, Shape child) => live.Children.FirstOrDefault(shape => shape.IsVisible)?.Id == child.Id;

    private void RefreshLiveShapeValues()
    {
        var locations = _state.SelectedShapeIds.Select(id => _state.Document.FindShape(id)).OfType<ShapeLocation>().ToList();
        _liveChildSelected = locations.Any(location => location.Parent is { IsLive: true });
        _liveChild = locations.Count == 1 && locations[0].Parent is { IsLive: true } ? locations[0] : null;
        _liveEmpty = locations is [{ Shape: GroupShape { IsLive: true } live }] && LiveShapeGeometry.Compute(live) is { Path: null, Failure: PathOperationFailure.Empty };

        OnPropertyChanged(nameof(ShowLiveMode));
        OnPropertyChanged(nameof(ShowLiveEmptyHint));
        OnPropertyChanged(nameof(ShowLiveShape));
        OnPropertyChanged(nameof(LiveModeEnabled));
        OnPropertyChanged(nameof(IsLiveModeAdd));
        OnPropertyChanged(nameof(IsLiveModeSubtract));
        OnPropertyChanged(nameof(IsLiveModeIntersect));
        OnPropertyChanged(nameof(IsLiveModeExclude));
        OnPropertyChanged(nameof(ShowAppearance));
        NotifyLiveModeCommands();
    }

    private void NotifyLiveModeCommands()
    {
        SetLiveModeAddCommand.NotifyCanExecuteChanged();
        SetLiveModeSubtractCommand.NotifyCanExecuteChanged();
        SetLiveModeIntersectCommand.NotifyCanExecuteChanged();
        SetLiveModeExcludeCommand.NotifyCanExecuteChanged();
    }
}
