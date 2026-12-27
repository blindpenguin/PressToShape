using System;
using System.Collections.Generic;
using System.Globalization;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PressToShape.App.Localization;
using PressToShape.App.Workspace;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// State of the Layers tab: the layers of the document as header rows, and below each layer its shapes and groups as a tree, topmost
/// first. <see cref="Rows"/> is the flat list that the view shows: the rows whose groups and layer are expanded. The list follows the
/// document. When only names, flags or the selection changed, the existing rows are updated, so the list is not rebuilt under the
/// user's click, and which groups are open survives undo and redo as far as the groups still exist.
/// </summary>
internal sealed partial class LayersViewModel : LocalizedViewModel
{
    private readonly EditorState _state;
    private readonly ObjectEditor _objects;
    private readonly LayerEditor _layers;
    private readonly HashSet<Guid> _expanded = [];
    private readonly HashSet<Guid> _knownLayers = [];
    private List<ObjectRowViewModel> _all = [];

    /// <param name="state">The editor state.</param>
    /// <param name="objects">The editor for objects. The shell passes the one it shares with the menus.</param>
    /// <param name="localizer">The translator.</param>
    /// <param name="layers">The editor for layers. The shell passes the one it shares with the menus.</param>
    public LayersViewModel(EditorState state, ObjectEditor objects, ILocalizer localizer, LayerEditor? layers = null)
        : base(localizer)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _objects = objects ?? throw new ArgumentNullException(nameof(objects));
        _layers = layers ?? new LayerEditor(state, localizer);

        _reference = new SketchReferenceEditor(state);
        ReferenceOpacity = new NumberFieldViewModel(localizer, 0, 100, value => _reference.SetFade(value / 100));
        LayerOpacity = new NumberFieldViewModel(localizer, 0, 100, value => _layers.SetOpacity(value / 100));

        _state.PropertyChanged += OnStateChanged;
        Sync();
        ShowOpacity();
        ShowSelection(revealSelected: true);
    }

    /// <summary>The rows to show, topmost first: a layer, then what is in it, and so on. Rows below a closed group or layer are not in it.</summary>
    public ObservableCollection<ObjectRowViewModel> Rows { get; } = [];

    /// <summary>The opacity of the active layer in percent.</summary>
    public NumberFieldViewModel LayerOpacity { get; }

    /// <summary>Where the slider of <see cref="LayerOpacity"/> stands, 0 to 100.</summary>
    [ObservableProperty] public partial double LayerOpacitySliderValue { get; private set; } = 100;

    private bool _fading;

    private readonly SketchReferenceEditor _reference;
    private bool _fadingReference;

    /// <summary>Whether the commands of the reference picture are shown.</summary>
    public bool ShowReference => _state.IsSketchLayerActive;

    public bool HasReference => _reference.Reference is not null;

    /// <summary>The opacity of the reference picture in percent.</summary>
    public NumberFieldViewModel ReferenceOpacity { get; }

    [ObservableProperty] public partial double ReferenceOpacitySliderValue { get; private set; } = 100;

    public void BeginReferenceDrag() => _fadingReference = true;

    public void PreviewReferenceOpacity(double percent)
    {
        if (_fadingReference && double.IsFinite(percent))
        {
            _reference.PreviewFade(Math.Clamp(percent, 0, 100) / 100);
        }
    }

    public void EndReferenceDrag()
    {
        if (_fadingReference)
        {
            _fadingReference = false;
            _reference.CommitFade();
        }
    }

    /// <summary>Loads a picture under the sketch, in place of the one that is there.</summary>
    [RelayCommand(CanExecute = nameof(CanLoadReference))]
    private void LoadReference() => _state.RequestReference();

    private bool CanLoadReference() => _reference.CanEdit;

    [RelayCommand(CanExecute = nameof(CanChangeReference))]
    private void AdjustReference() => _reference.Adjust();

    [RelayCommand(CanExecute = nameof(CanChangeReference))]
    private void RemoveReference() => _reference.Remove();

    private bool CanChangeReference() => _reference.CanEdit && HasReference;

    /// <summary>The opacity slider started to move. The changes until <see cref="EndOpacityDrag"/> are one step.</summary>
    public void BeginOpacityDrag() => _fading = true;

    /// <summary>Shows the slider's opacity on the canvas. Ignored unless a drag began.</summary>
    public void PreviewOpacity(double percent)
    {
        if (_fading && double.IsFinite(percent))
        {
            _layers.PreviewOpacity(Math.Clamp(percent, 0, 100) / 100);
        }
    }

    /// <summary>The slider was let go. Records what was shown.</summary>
    public void EndOpacityDrag()
    {
        if (_fading)
        {
            _fading = false;
            _layers.CommitOpacity();
        }
    }

    private void ShowOpacity()
    {
        var percent = _layers.ActiveOpacity * 100;
        LayerOpacity.SetValue(percent);
        LayerOpacitySliderValue = percent;

        var fade = (_reference.Reference?.Appearance.Opacity ?? 1) * 100;
        ReferenceOpacity.SetValue(fade);
        ReferenceOpacitySliderValue = fade;
        OnPropertyChanged(nameof(ShowReference));
        OnPropertyChanged(nameof(HasReference));
    }

    /// <summary>
    /// A row was clicked. A layer row makes its layer the active one. A shape or group row selects the object on the canvas: the group
    /// around it is entered, so the object can be selected, and the selection becomes this row, or with <paramref name="extend"/> grows
    /// by it when it has the same parent as the rest. A row that cannot be selected (locked or hidden) is only marked as the current row.
    /// </summary>
    public void Select(ObjectRowViewModel row, bool extend)
    {
        ArgumentNullException.ThrowIfNull(row);

        if (row.IsLayer)
        {
            _state.ActiveLayerId = row.Id;
            MarkCurrent(row);
            return;
        }

        if (SelectionQueries.IsSelectable(_state.Document, row.Id))
        {
            SelectObject(row, extend);
        }

        // After the selection changed, because a change of the selection clears the mark.
        MarkCurrent(row);
    }

    private void SelectObject(ObjectRowViewModel row, bool extend)
    {
        // The group around the row is entered, so the row can be selected. A row on the top level of a layer needs no group.
        var parent = row.ParentId;
        Guid? group = _state.Document.FindShape(parent)?.Shape is GroupShape ? parent : null;
        if (_state.EnteredGroupId != group)
        {
            if (group is { } entering)
            {
                _state.EnterGroup(entering);
            }
            else
            {
                _state.LeaveAllGroups();
            }
        }

        if (extend && _state.SelectedShapeIds.Length > 0 && SelectedParentIs(parent))
        {
            _state.ToggleSelected(row.Id);
        }
        else
        {
            _state.SelectOnly(row.Id);
        }
    }

    private void MarkCurrent(ObjectRowViewModel row)
    {
        foreach (var other in _all)
        {
            other.IsCurrent = ReferenceEquals(other, row);
        }
    }

    /// <summary>Shows or hides the rows below a layer or group.</summary>
    public void SetExpanded(ObjectRowViewModel row, bool expanded)
    {
        ArgumentNullException.ThrowIfNull(row);

        if (!row.HasChildren || row.IsExpanded == expanded)
        {
            return;
        }

        if (expanded)
        {
            _expanded.Add(row.Id);
        }
        else
        {
            _expanded.Remove(row.Id);
        }

        row.IsExpanded = expanded;
        RefreshRows();
    }

    /// <summary>Hides or shows the object of the row, as one step.</summary>
    public void SetHidden(ObjectRowViewModel row, bool hidden)
    {
        if (row.IsLayer)
        {
            _state.UpdateLayer(row.Id, layer => layer with { IsVisible = !hidden }, hidden ? HistoryStepType.HideLayer : HistoryStepType.ShowLayer);
        }
        else
        {
            _objects.SetHidden([row.Id], hidden);
        }
    }

    /// <summary>Locks or unlocks the object of the row, as one step.</summary>
    public void SetLocked(ObjectRowViewModel row, bool locked)
    {
        if (row.IsLayer)
        {
            _state.UpdateLayer(row.Id, layer => layer with { IsLocked = locked }, locked ? HistoryStepType.LockLayer : HistoryStepType.UnlockLayer);
        }
        else
        {
            _objects.SetLocked([row.Id], locked);
        }
    }

    /// <summary>Adds an empty layer above the active layer.</summary>
    [RelayCommand]
    private void AddLayer() => _layers.Add();

    /// <summary>Copies the active layer with everything in it.</summary>
    [RelayCommand]
    private void DuplicateLayer() => _layers.Duplicate();

    /// <summary>Deletes the active layer with everything in it. Not possible for the last layer.</summary>
    [RelayCommand(CanExecute = nameof(CanDeleteLayer))]
    private void DeleteLayer() => _layers.Delete();

    private bool CanDeleteLayer() => _layers.CanDelete;

    /// <summary>Moves the active layer one place up.</summary>
    [RelayCommand(CanExecute = nameof(CanMoveLayerUp))]
    private void MoveLayerUp() => _layers.MoveUp();

    private bool CanMoveLayerUp() => _layers.CanMoveUp;

    /// <summary>Moves the active layer one place down.</summary>
    [RelayCommand(CanExecute = nameof(CanMoveLayerDown))]
    private void MoveLayerDown() => _layers.MoveDown();

    private bool CanMoveLayerDown() => _layers.CanMoveDown;

    /// <summary>Merges the active layer into the layer below it.</summary>
    [RelayCommand(CanExecute = nameof(CanMergeLayerDown))]
    private Task MergeLayerDownAsync() => _layers.MergeDownAsync();

    private bool CanMergeLayerDown() => _layers.CanMerge;

    /// <summary>Adds an empty sketch layer below all layers.</summary>
    [RelayCommand]
    private void AddSketchLayer() => _layers.AddSketch();

    /// <summary>Merges the neighboring visible layers.</summary>
    [RelayCommand(CanExecute = nameof(CanMergeVisibleLayers))]
    private Task MergeVisibleLayersAsync() => _layers.MergeVisibleAsync();

    private bool CanMergeVisibleLayers() => _layers.CanMergeVisible;

    /// <summary>
    /// Gives the object or layer of the row a name, as one step. An empty name removes the name of an object. A layer keeps its old name
    /// instead, because a layer always has a name.
    /// </summary>
    public void Rename(ObjectRowViewModel row, string name)
    {
        if (row.IsLayer)
        {
            _layers.Rename(row.Id, name);
        }
        else
        {
            _objects.Rename(row.Id, name);
        }
    }

    /// <summary>
    /// Whether the dragged row can be dropped on the target row. A layer can be dropped on another layer. An object can be dropped on an
    /// object with the same parent, and on a layer that is neither hidden nor locked, when the object can be selected.
    /// </summary>
    public bool CanReorder(ObjectRowViewModel dragged, ObjectRowViewModel target)
    {
        if (dragged.IsLayer)
        {
            return target.IsLayer && dragged.Id != target.Id;
        }

        if (target.IsLayer)
        {
            // A mask keeps its place, also when it is part of the selection that would move with the dragged row.
            var moving = _state.SelectedShapeIds.Contains(dragged.Id) ? _state.SelectedShapeIds : [dragged.Id];
            if (moving.Any(_state.Document.IsMaskObject))
            {
                return false;
            }

            return IsOpenLayer(target.Id) && (_state.SelectedShapeIds.Contains(dragged.Id) || SelectionQueries.IsSelectable(_state.Document, dragged.Id));
        }

        return _objects.CanMoveAbove(dragged.Id, target.Id);
    }

    /// <summary>
    /// Drops the dragged row on the target, as one step. A layer goes directly above the target layer. An object goes directly above the
    /// target object, or to the top of the target layer: the whole selection moves if the object is part of it, otherwise only the object.
    /// Does nothing if that is not possible.
    /// </summary>
    public void Reorder(ObjectRowViewModel dragged, ObjectRowViewModel target)
    {
        if (!CanReorder(dragged, target))
        {
            return;
        }

        if (dragged.IsLayer)
        {
            _layers.MoveAbove(dragged.Id, target.Id);
        }
        else if (target.IsLayer)
        {
            if (!_state.SelectedShapeIds.Contains(dragged.Id))
            {
                Select(dragged, extend: false);
            }

            _layers.MoveSelectionToLayer(target.Id);
        }
        else
        {
            _objects.MoveAbove(dragged.Id, target.Id);
        }
    }

    private bool IsOpenLayer(Guid layerId) =>
        _state.Document.Layers.FirstOrDefault(layer => layer.Id == layerId) is { IsVisible: true, IsLocked: false };

    protected override void OnLanguageRefreshed()
    {
        Sync();
        ShowOpacity();
    }

    private bool SelectedParentIs(Guid parent) =>
        _all.Where(r => _state.SelectedShapeIds.Contains(r.Id)).All(r => r.ParentId == parent);

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorState.Document):
                Sync();
                ShowSelection(revealSelected: false);
                ShowOpacity();
                NotifyLayerCommands();
                break;
            case nameof(EditorState.ActiveLayerId):
                ShowActiveLayer();
                ShowOpacity();
                NotifyLayerCommands();
                break;
            case nameof(EditorState.SelectedShapeIds):
                // The mark of the last clicked row is for rows that cannot be selected. Once the selection changes it has done its job.
                foreach (var row in _all)
                {
                    row.IsCurrent = false;
                }

                ShowSelection(revealSelected: true);
                break;
        }
    }

    // What the layer commands can do depends on the document and on the active layer.
    private void NotifyLayerCommands()
    {
        DeleteLayerCommand.NotifyCanExecuteChanged();
        MoveLayerUpCommand.NotifyCanExecuteChanged();
        MoveLayerDownCommand.NotifyCanExecuteChanged();
        MergeLayerDownCommand.NotifyCanExecuteChanged();
        MergeVisibleLayersCommand.NotifyCanExecuteChanged();
        LoadReferenceCommand.NotifyCanExecuteChanged();
        AdjustReferenceCommand.NotifyCanExecuteChanged();
        RemoveReferenceCommand.NotifyCanExecuteChanged();
    }

    private void ShowActiveLayer()
    {
        foreach (var row in _all)
        {
            row.IsActiveLayer = row.IsLayer && row.Id == _state.ActiveLayerId;
        }
    }

    // Marks the selected rows and, when the selection changed, opens the groups around them so they can be seen.
    private void ShowSelection(bool revealSelected)
    {
        var selected = _state.SelectedShapeIds.ToHashSet();
        var changedStructure = false;
        foreach (var row in _all)
        {
            row.IsSelected = selected.Contains(row.Id);
            if (revealSelected && row.IsSelected)
            {
                changedStructure |= Reveal(row);
            }
        }

        if (changedStructure)
        {
            RefreshRows();
        }
    }

    // Opens every group and layer above the row. Returns whether anything was opened.
    private bool Reveal(ObjectRowViewModel row)
    {
        var opened = false;
        var parentId = row.ParentId;
        while (_all.FirstOrDefault(r => r.Id == parentId && r.HasChildren) is { } parent)
        {
            if (_expanded.Add(parent.Id))
            {
                parent.IsExpanded = true;
                opened = true;
            }

            if (parent.IsLayer)
            {
                break;
            }

            parentId = parent.ParentId;
        }

        return opened;
    }

    private void Sync()
    {
        var wanted = Describe(_state.Document);
        var sameStructure = _all.Count == wanted.Count
            && _all.Zip(wanted).All(pair => pair.First.Id == pair.Second.Id && pair.First.Type == pair.Second.Type && pair.First.Depth == pair.Second.Depth && pair.First.ParentId == pair.Second.ParentId);

        if (!sameStructure)
        {
            // A row keeps its place in the tree and its type for life, so a shape that moved into a group, or became a path (a rectangle
            // that was edited node by node), gets a new row.
            var existing = _all.ToDictionary(r => r.Id);
            _all = wanted
                .Select(w => existing.TryGetValue(w.Id, out var row) && row.Type == w.Type && row.Depth == w.Depth && row.ParentId == w.ParentId
                    ? row
                    : new ObjectRowViewModel(this, w.Id, w.Type, w.Depth, w.ParentId))
                .ToList();

            // A layer is open the first time it is seen. After that the user decides. The set also keeps the groups that are gone, so a group
            // that comes back by undo or redo is as open or closed as it was.
            foreach (var layer in _all.Where(r => r.IsLayer && _knownLayers.Add(r.Id)))
            {
                _expanded.Add(layer.Id);
            }
        }

        for (var i = 0; i < _all.Count; i++)
        {
            var w = wanted[i];
            _all[i].Update(w.Name, w.StoredName, w.IsVisible, w.IsLocked, w.EffectivelyHidden, w.EffectivelyLocked, w.IsMask, w.IsBase);
            _all[i].IsSketch = w.IsSketch;
            _all[i].IsExpanded = _all[i].HasChildren && _expanded.Contains(_all[i].Id);
        }

        ShowActiveLayer();
        if (!sameStructure)
        {
            RefreshRows();
        }
    }

    // Replaces the content of Rows when the rows to show are not the ones that are shown.
    private void RefreshRows()
    {
        var open = _all.ToDictionary(r => r.Id, r => r.IsExpanded);
        var byId = _all.ToDictionary(r => r.Id);
        var visible = _all.Where(row => AllAncestorsOpen(row, open, byId)).ToList();
        if (Rows.SequenceEqual(visible))
        {
            return;
        }

        Rows.Clear();
        foreach (var row in visible)
        {
            Rows.Add(row);
        }
    }

    private static bool AllAncestorsOpen(ObjectRowViewModel row, Dictionary<Guid, bool> open, Dictionary<Guid, ObjectRowViewModel> byId)
    {
        var current = row;
        while (!current.IsLayer)
        {
            if (!byId.TryGetValue(current.ParentId, out var parent) || !open[parent.Id])
            {
                return false;
            }

            current = parent;
        }

        return true;
    }

    private sealed record Described(
        Guid Id,
        ObjectRowType Type,
        int Depth,
        Guid ParentId,
        string Name,
        string StoredName,
        bool IsVisible,
        bool IsLocked,
        bool EffectivelyHidden,
        bool EffectivelyLocked,
        bool IsMask = false,
        bool IsBase = false)
    {
        public bool IsSketch { get; init; }
    }

    // The rows of the document, topmost first: a layer and then everything in it, a group before what is in it.
    private List<Described> Describe(Document document)
    {
        var rows = new List<Described>();
        foreach (var layer in document.Layers.Reverse())
        {
            rows.Add(new Described(layer.Id, ObjectRowType.Layer, 0, layer.Id, layer.Name, layer.Name, layer.IsVisible, layer.IsLocked, !layer.IsVisible, layer.IsLocked)
            {
                IsSketch = layer.Sketch is not null,
            });
            AddShapes(rows, layer.Shapes, layer.Id, 1, !layer.IsVisible, layer.IsLocked);
        }

        return rows;
    }

    private void AddShapes(List<Described> rows, IEnumerable<Shape> shapes, Guid parentId, int depth, bool hiddenAbove, bool lockedAbove, Guid? maskId = null, Guid? baseId = null)
    {
        foreach (var shape in shapes.Reverse())
        {
            var hidden = hiddenAbove || !shape.IsVisible;
            var locked = lockedAbove || shape.IsLocked;
            var type = RowTypeOf(ObjectTypes.Of(shape));
            rows.Add(new Described(shape.Id, type, depth, parentId, shape.Name.Length > 0 ? shape.Name : NumberedName(type, shape.Number), shape.Name, shape.IsVisible, shape.IsLocked, hidden, locked, shape.Id == maskId, shape.Id == baseId));
            if (shape is GroupShape group)
            {
                var isClipGroup = group.Mask?.Type == MaskType.Base;
                Guid? limiting = group.Mask is null ? null : group.MaskChild.Id;
                AddShapes(rows, group.Children, group.Id, depth + 1, hidden, locked, isClipGroup ? null : limiting, isClipGroup ? limiting : null);
            }
        }
    }

    private static ObjectRowType RowTypeOf(ObjectType type) => type switch
    {
        ObjectType.Ellipse => ObjectRowType.Ellipse,
        ObjectType.Image => ObjectRowType.Image,
        ObjectType.Path => ObjectRowType.Path,
        ObjectType.Text => ObjectRowType.Text,
        ObjectType.Group => ObjectRowType.Group,
        ObjectType.LiveShape => ObjectRowType.LiveShape,
        ObjectType.Generator => ObjectRowType.Generator,
        ObjectType.Mirror => ObjectRowType.Mirror,
        ObjectType.ClippingMask => ObjectRowType.ClippingMask,
        ObjectType.OpacityMask => ObjectRowType.OpacityMask,
        ObjectType.ClipGroup => ObjectRowType.ClipGroup,
        _ => ObjectRowType.Rectangle,
    };

    // An object that is still being drawn has no number yet.
    private string NumberedName(ObjectRowType type, int number) =>
        number == 0 ? DefaultName(type) : string.Create(CultureInfo.InvariantCulture, $"{DefaultName(type)} {number}");

    // The name of an object that has none. "Group" also is the command to group, which has another German text, so it has a context.
    private string DefaultName(ObjectRowType type) => type switch
    {
        ObjectRowType.Ellipse => Localizer.T(N("Ellipse")),
        ObjectRowType.Image => Localizer.T(N("Image")),
        ObjectRowType.Path => Localizer.T(N("Path")),
        ObjectRowType.Text => Localizer.T(N("Text")),
        ObjectRowType.Group => Localizer.TC("object name", "Group"),
        ObjectRowType.LiveShape => Localizer.T(N("Live shape")),
        ObjectRowType.Generator => Localizer.T(N("Generator")),
        ObjectRowType.Mirror => Localizer.T(N("Mirror")),
        ObjectRowType.ClippingMask => Localizer.T(N("Clipping Mask")),
        ObjectRowType.OpacityMask => Localizer.T(N("Opacity Mask")),
        ObjectRowType.ClipGroup => Localizer.T(N("Clip Group")),
        _ => Localizer.T(N("Rectangle")),
    };
}
