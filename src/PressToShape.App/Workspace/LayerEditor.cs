using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.Localization;
using PressToShape.App.Services;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>
/// Edits of the layers: add, delete, rename, reorder, fade, duplicate, merge, and moving the selected objects to another layer. Each change
/// of the document is one history step. A command that would change nothing records no step, and its <c>Can...</c> property is false.
/// The commands without a layer id work on the active layer.
/// </summary>
internal sealed class LayerEditor
{
    private readonly EditorState _state;
    private readonly ILocalizer _localizer;
    private readonly Func<Guid> _newId;
    private readonly IMessageDialogs? _messages;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="localizer">Translates the default names of new layers.</param>
    /// <param name="idSource">Creates the ids of new layers and of copied shapes. Defaults to new GUIDs, tests pass their own.</param>
    /// <param name="messages">Asks which reference picture a merge keeps. Without it, two references cannot be merged.</param>
    public LayerEditor(EditorState state, ILocalizer localizer, Func<Guid>? idSource = null, IMessageDialogs? messages = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        _newId = idSource ?? Guid.NewGuid;
        _messages = messages;
    }

    /// <summary>Always true: a layer can be added to any document.</summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "One of the Can properties of the editor, read through the instance.")]
    public bool CanAdd => true;

    /// <summary>Whether the active layer can be deleted: a document keeps at least one layer.</summary>
    public bool CanDelete => _state.Document.Layers.Length > 1;

    /// <summary>Always true: the active layer can be duplicated.</summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "One of the Can properties of the editor, read through the instance.")]
    public bool CanDuplicate => true;

    /// <summary>
    /// Whether the active layer can be merged into the one below: there is one, neither of the two is hidden or locked, and both are
    /// sketch layers or both are not.
    /// </summary>
    public bool CanMerge
    {
        get
        {
            var index = ActiveIndex;
            var layers = _state.Document.Layers;
            return index > 0 && _state.Document.MergeableLayerRuns().Any(run => run.Contains(layers[index - 1]) && run.Contains(layers[index]));
        }
    }

    /// <summary>Whether a layer is above the active layer.</summary>
    public bool CanMoveUp => ActiveIndex < _state.Document.Layers.Length - 1;

    /// <summary>Whether a layer is below the active layer.</summary>
    public bool CanMoveDown => ActiveIndex > 0;

    /// <summary>Whether the selection can move to the layer above the one that holds it.</summary>
    public bool CanMoveSelectionUp => CanMoveSelectionBy(1);

    /// <summary>Whether the selection can move to the layer below the one that holds it.</summary>
    public bool CanMoveSelectionDown => CanMoveSelectionBy(-1);

    /// <summary>Whether the selection can move to this layer: something is selected and the layer exists and is neither hidden nor locked.</summary>
    public bool CanMoveSelectionTo(Guid layerId) =>
        _state.HasSelection && _state.Document.Layers.FirstOrDefault(l => l.Id == layerId) is { Sketch: null } layer && IsOpen(layer);

    /// <summary>
    /// Adds an empty layer above the active layer. It becomes the active layer, and the selection and the entered group are cleared.
    /// </summary>
    public void Add()
    {
        var layer = new Layer { Id = _newId(), Name = NextName(_localizer.T("Layer {0}")) };
        var index = ActiveIndex + 1;
        _state.Edit(HistoryStepType.AddLayer, document => document.InsertLayer(index, layer));
        Activate(layer.Id);
    }

    /// <summary>
    /// Adds an empty sketch layer below all layers, to draw over. It becomes the active layer, and the selection and the entered group are
    /// cleared.
    /// </summary>
    public void AddSketch()
    {
        var document = _state.Document;
        var layer = new Layer
        {
            Id = _newId(),
            Name = NextName(_localizer.T("Sketch {0}")),
            Sketch = new SketchContent { Raster = SketchRaster.ForArtboard(document.ArtboardWidth, document.ArtboardHeight) },
        };
        _state.Edit(HistoryStepType.AddLayer, current => current.InsertLayer(0, layer));
        Activate(layer.Id);
    }

    /// <summary>Deletes the active layer with its objects. The layer below it becomes active, or the one above if there is none.</summary>
    public void Delete()
    {
        if (!CanDelete)
        {
            return;
        }

        var id = _state.ActiveLayerId;
        _state.Edit(HistoryStepType.DeleteLayer, document => document.RemoveLayer(id));
    }

    /// <summary>Inserts a copy of the active layer above it. The copy becomes the active layer, and the selection is cleared.</summary>
    public void Duplicate()
    {
        var original = _state.Document.Layers[ActiveIndex];
        var copyId = _newId();
        var name = string.Format(_localizer.Culture, _localizer.T("{0} copy"), original.Name);
        _state.Edit(HistoryStepType.DuplicateLayer, document => document.DuplicateLayer(original.Id, copyId, name, _newId));
        Activate(copyId);
    }

    /// <summary>
    /// Merges the active layer into the layer below it, which becomes the active layer. Does nothing if <see cref="CanMerge"/> is false,
    /// or if the question which reference picture to keep is cancelled.
    /// </summary>
    public async Task MergeDownAsync()
    {
        if (!CanMerge)
        {
            return;
        }

        var start = _state.Document;
        var id = _state.ActiveLayerId;
        var lower = start.Layers[ActiveIndex - 1];
        if (await ChooseReferenceAsync([lower, start.Layers[ActiveIndex]]) is not { } reference || !ReferenceEquals(_state.Document, start))
        {
            return;
        }

        _state.Edit(HistoryStepType.MergeLayers, document => document.MergeLayerDown(id, reference == Guid.Empty ? null : reference));
        _state.ActiveLayerId = lower.Id;
    }

    // The layer whose reference stays, Guid.Empty if there is nothing to ask, or null if the user cancels.
    private async Task<Guid?> ChooseReferenceAsync(IEnumerable<Layer> layers)
    {
        var withReference = layers.Where(layer => layer.Sketch?.Reference is not null).ToList();
        if (withReference.Count < 2 || _messages is null)
        {
            return Guid.Empty;
        }

        return await _messages.AskReferenceAsync([.. withReference.Select(layer => layer.Name)]) is { } index ? withReference[index].Id : null;
    }

    /// <summary>Whether two neighboring layers can be merged.</summary>
    public bool CanMergeVisible => _state.Document.MergeableLayerRuns().Count > 0;

    /// <summary>
    /// Merges each run of neighboring layers that are visible, not locked and of one type, as one step. If the active layer is merged away, the layer
    /// that took its objects becomes active. Does nothing if <see cref="CanMergeVisible"/> is false.
    /// </summary>
    public async Task MergeVisibleAsync()
    {
        if (!CanMergeVisible)
        {
            return;
        }

        var start = _state.Document;
        var references = new HashSet<Guid>();
        foreach (var run in start.MergeableLayerRuns())
        {
            if (await ChooseReferenceAsync(run) is not { } reference)
            {
                return;
            }

            references.Add(reference);
        }

        if (!ReferenceEquals(_state.Document, start))
        {
            return;
        }

        var active = _state.ActiveLayerId;
        foreach (var run in start.MergeableLayerRuns())
        {
            if (run.Any(layer => layer.Id == active))
            {
                active = run[0].Id;
            }
        }

        _state.Edit(HistoryStepType.MergeLayers, document => document.MergeVisibleLayers(references));
        _state.ActiveLayerId = active;
    }

    /// <summary>Moves the active layer one place up. Does nothing if it is the top layer.</summary>
    public void MoveUp() => MoveActiveTo(ActiveIndex + 1, CanMoveUp);

    /// <summary>Moves the active layer one place down. Does nothing if it is the bottom layer.</summary>
    public void MoveDown() => MoveActiveTo(ActiveIndex - 1, CanMoveDown);

    /// <summary>Puts a layer directly above another one, as one step. Does nothing for unknown or equal ids.</summary>
    public void MoveAbove(Guid layerId, Guid targetId)
    {
        var layers = _state.Document.Layers;
        if (layerId == targetId || layers.All(l => l.Id != layerId) || layers.All(l => l.Id != targetId))
        {
            return;
        }

        _state.Edit(HistoryStepType.ReorderLayer, document => document.MoveLayerAbove(layerId, targetId));
    }

    /// <summary>
    /// Gives a layer a name, as one step. A layer always has a name, so an empty or blank name, and the name the layer has, change nothing.
    /// </summary>
    public void Rename(Guid layerId, string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var trimmed = name.Trim();
        if (trimmed.Length == 0 || _state.Document.Layers.FirstOrDefault(l => l.Id == layerId) is not { } layer || layer.Name == trimmed)
        {
            return;
        }

        _state.UpdateLayer(layerId, l => l with { Name = trimmed }, HistoryStepType.RenameLayer);
    }

    /// <summary>Gives the active layer this opacity, 0 to 1, as one step.</summary>
    public void SetOpacity(double opacity)
    {
        var id = _state.ActiveLayerId;
        _state.Edit(HistoryStepType.ChangeLayerOpacity, document => document.SetLayerOpacity(id, opacity));
    }

    /// <summary>Shows this opacity on the active layer without recording a step, while a slider moves. End it with <see cref="CommitOpacity"/>.</summary>
    public void PreviewOpacity(double opacity) => _state.Preview(_state.Document.SetLayerOpacity(_state.ActiveLayerId, opacity));

    /// <summary>Records what <see cref="PreviewOpacity"/> showed as one step, if it differs.</summary>
    public void CommitOpacity() => _state.Commit(HistoryStepType.ChangeLayerOpacity);

    /// <summary>The opacity of the active layer, 0 to 1.</summary>
    public double ActiveOpacity => _state.Document.Layers[ActiveIndex].Opacity;

    /// <summary>
    /// Moves the selected objects to the top of a layer, as one step. They stay selected. Does nothing if <see cref="CanMoveSelectionTo"/> is
    /// false or the objects are on top of the layer already.
    /// </summary>
    public void MoveSelectionToLayer(Guid layerId)
    {
        if (!CanMoveSelectionTo(layerId))
        {
            if (_state.HasSelection && _state.Document.Layers.Any(layer => layer.Id == layerId && layer.Sketch is not null))
            {
                _state.RefuseShapes();
            }

            return;
        }

        var ids = _state.SelectedShapeIds.ToHashSet();
        _state.Edit(HistoryStepType.MoveToLayer, document =>
        {
            var moved = document.MoveShapesToLayer(ids, layerId);
            return SameOrder(document, moved) ? document : moved;
        });

        // The objects are top-level now, and the group that was entered may not hold them any more.
        _state.LeaveAllGroups();
    }

    /// <summary>Moves the selection to the layer above the one that holds it.</summary>
    public void MoveSelectionUp() => MoveSelectionBy(1);

    /// <summary>Moves the selection to the layer below the one that holds it.</summary>
    public void MoveSelectionDown() => MoveSelectionBy(-1);

    private int ActiveIndex
    {
        get
        {
            var layers = _state.Document.Layers;
            for (var i = 0; i < layers.Length; i++)
            {
                if (layers[i].Id == _state.ActiveLayerId)
                {
                    return i;
                }
            }

            return layers.Length - 1;
        }
    }

    private static bool IsOpen(Layer layer) => layer.IsVisible && !layer.IsLocked;

    private void Activate(Guid layerId)
    {
        _state.ActiveLayerId = layerId;
        _state.ClearSelection();
        _state.LeaveAllGroups();
    }

    private void MoveActiveTo(int index, bool allowed)
    {
        if (!allowed)
        {
            return;
        }

        var id = _state.ActiveLayerId;
        _state.Edit(HistoryStepType.ReorderLayer, document => document.MoveLayerToIndex(id, index));
    }

    // The layer that holds the whole selection, or null if nothing is selected or the selection is in several layers.
    private int? SelectionLayerIndex()
    {
        if (!_state.HasSelection)
        {
            return null;
        }

        var layerIds = _state.SelectedShapeIds.Select(id => _state.Document.FindShape(id)?.Layer.Id).Distinct().ToList();
        if (layerIds.Count != 1 || layerIds[0] is not { } layerId)
        {
            return null;
        }

        var layers = _state.Document.Layers;
        return layers.IndexOf(layers.First(l => l.Id == layerId));
    }

    private bool CanMoveSelectionBy(int step)
    {
        if (SelectionLayerIndex() is not { } index)
        {
            return false;
        }

        var target = index + step;
        var layers = _state.Document.Layers;
        return target >= 0 && target < layers.Length && layers[target].Sketch is null && IsOpen(layers[target]);
    }

    private void MoveSelectionBy(int step)
    {
        if (CanMoveSelectionBy(step) && SelectionLayerIndex() is { } index)
        {
            MoveSelectionToLayer(_state.Document.Layers[index + step].Id);
        }
    }

    // True if no layer has other shapes, or the same shapes in another order, at its top level.
    private static bool SameOrder(Document before, Document after) =>
        before.Layers.Length == after.Layers.Length
        && before.Layers.Zip(after.Layers).All(pair => pair.First.Shapes.Select(s => s.Id).SequenceEqual(pair.Second.Shapes.Select(s => s.Id)));

    // The format with the lowest number that no layer has as its name.
    private string NextName(string format)
    {
        var used = _state.Document.Layers.Select(l => l.Name).ToHashSet();
        for (var number = 1; ; number++)
        {
            var name = string.Format(_localizer.Culture, format, number);
            if (!used.Contains(name))
            {
                return name;
            }
        }
    }
}
