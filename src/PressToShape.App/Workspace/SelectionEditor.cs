using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Edits that work on the selected shapes and do not need the mouse: select all, deselect, copy, cut, paste, duplicate
/// (and, in the same class, nudging and property edits). Every change of the document is one history step.
/// </summary>
internal sealed partial class SelectionEditor
{
    private readonly EditorState _state;
    private readonly Func<Guid> _newId;
    private Document? _lastNudgeDocument;
    private System.Collections.Immutable.ImmutableArray<Guid> _lastNudgeSelection = System.Collections.Immutable.ImmutableArray<Guid>.Empty;

    /// <param name="state">The editor state to work on.</param>
    /// <param name="idSource">Creates the ids of pasted and duplicated shapes. Defaults to new GUIDs, tests pass their own.</param>
    public SelectionEditor(EditorState state, Func<Guid>? idSource = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _newId = idSource ?? Guid.NewGuid;
    }

    /// <summary>Whether there is a selection to copy.</summary>
    public bool CanCopy => _state.HasSelection;

    /// <summary>Whether there is a selection to cut.</summary>
    public bool CanCut => _state.HasSelection;

    /// <summary>Whether there is a selection to duplicate.</summary>
    public bool CanDuplicate => _state.HasSelection;

    /// <summary>Whether something can be pasted: the clipboard has shapes and the active layer is visible and not locked.</summary>
    public bool CanPaste => !_state.Clipboard.IsEmpty && ActiveLayerAcceptsShapes();

    /// <summary>Selects every shape of every visible, unlocked layer.</summary>
    public void SelectAll() => _state.SetSelection(SelectionQueries.Selectable(_state.Document).Select(s => s.Id));

    /// <summary>Clears the selection.</summary>
    public void Deselect() => _state.ClearSelection();

    /// <summary>Puts the selected shapes on the clipboard. The document stays unchanged.</summary>
    public void Copy()
    {
        if (CanCopy)
        {
            _state.Clipboard.Set(SelectedShapes());
        }
    }

    /// <summary>Copies the selected shapes and removes them from the document, as one step.</summary>
    public void Cut()
    {
        if (!CanCut)
        {
            return;
        }

        var shapes = SelectedShapes();
        _state.Clipboard.Set(shapes);
        var ids = shapes.Select(shape => shape.Id).ToHashSet();
        _state.Edit(HistoryStepType.CutShapes, document => document.RemoveShapes(ids));
    }

    /// <summary>
    /// Adds copies of the clipboard shapes to the top of the active layer, as one step, and selects them. Each paste moves the copies
    /// 10 units further right and down, unless <paramref name="inPlace"/> is true.
    /// </summary>
    public void Paste(bool inPlace)
    {
        if (!CanPaste)
        {
            return;
        }

        if (_state.IsSketchLayerActive)
        {
            _state.RefuseShapes();
            return;
        }

        var offset = inPlace ? 0 : _state.Clipboard.NextPasteOffset();
        var copies = _state.Clipboard.Shapes.Select(shape => Moved(shape, offset)).ToList();
        var layerId = _state.ActiveLayerId;
        _state.Edit(HistoryStepType.PasteShapes, document => document.AddShapes(layerId, copies));
        _state.SetSelection(copies.Select(c => c.Id));
    }

    /// <summary>
    /// Adds shapes that come from outside the drawing, such as pasted SVG, to the top of the active layer, as one step, with the box around
    /// them centered on this point, and selects them.
    /// </summary>
    public void PasteCentered(IReadOnlyList<Shape> shapes, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        if (shapes.Count == 0 || !ActiveLayerAcceptsShapes())
        {
            return;
        }

        if (_state.IsSketchLayerActive)
        {
            _state.RefuseShapes();
            return;
        }

        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var dx = x - (boxes.Min(box => box.X) + boxes.Max(box => box.X + box.Width)) / 2;
        var dy = y - (boxes.Min(box => box.Y) + boxes.Max(box => box.Y + box.Height)) / 2;
        var placed = shapes.Select(shape => shape.MovedCopy(_newId, dx, dy)).ToList();
        var layerId = _state.ActiveLayerId;
        _state.Edit(HistoryStepType.PasteShapes, document => document.AddShapes(layerId, placed));
        _state.SetSelection(placed.Select(shape => shape.Id));
    }

    /// <summary>
    /// Adds copies of the selected shapes and groups, each at the top of its own layer or group, 10 units right and down, as one step, and
    /// selects them.
    /// The clipboard is not touched.
    /// </summary>
    public void Duplicate()
    {
        if (!CanDuplicate)
        {
            return;
        }

        var originals = SelectedShapes();
        var containerOf = originals.ToDictionary(shape => shape.Id, shape =>
        {
            var location = _state.Document.FindShape(shape.Id)!;
            return location.Parent?.Id ?? location.Layer.Id;
        });
        var copies = originals
            .Select(shape => (ContainerId: containerOf[shape.Id], Copy: Moved(shape, ShapeClipboard.PasteStep)))
            .ToList();
        // A copy of a child stays in its live shape as one more operand. The shape must still be one that a document and a file accept.
        foreach (var group in copies.GroupBy(c => c.ContainerId))
        {
            if (_state.Document.FindShape(group.Key)?.Shape is GroupShape { IsLive: true } live
                && !LiveShapeOperations.HasAcceptableChildren(live with { Children = [.. live.Children, .. group.Select(c => c.Copy)] }))
            {
                return;
            }
        }

        // In a mask group the copies go below the mask, also the copy of the mask, which is content then.
        var duplicated = copies.GroupBy(c => c.ContainerId).Aggregate(_state.Document, (d, group) => d.AddShapes(group.Key, group.Select(c => c.Copy)));
        _state.Edit(HistoryStepType.DuplicateShapes, _ => duplicated);
        _state.SetSelection(copies.Select(c => c.Copy.Id));
    }

    /// <summary>
    /// Moves the selected shapes by the distance in document units, not limited to the artboard. Repeated nudges of the same
    /// selection become one history step, as long as the document was not changed by anything else in between.
    /// </summary>
    public void Nudge(double dx, double dy)
    {
        if (!_state.HasSelection || (dx == 0 && dy == 0))
        {
            return;
        }

        var selection = _state.SelectedShapeIds;
        var extend = ReferenceEquals(_lastNudgeDocument, _state.Document) && selection.SequenceEqual(_lastNudgeSelection);
        var before = _state.Document;
        Edit(HistoryStepType.NudgeShapes, shape => SelectionTransforms.Move([shape], dx, dy)[0], extend, moves: true);
        if (!ReferenceEquals(before, _state.Document))
        {
            _lastNudgeDocument = _state.Document;
            _lastNudgeSelection = selection;
        }
    }

    /// <summary>
    /// Applies the change to every selected shape as one step. A selected group is not changed itself: the change is applied to the
    /// shapes below it. No step if no shape changed.
    /// </summary>
    public void Apply(HistoryStepType type, Func<Shape, Shape> change)
    {
        ArgumentNullException.ThrowIfNull(change);

        Edit(type, change, extend: false);
    }

    /// <summary>
    /// Replaces the shapes of the selection by the returned list, which must have the same shapes (same ids) in the same order, as one step.
    /// For changes that need all shapes together. The shapes are those below the selected groups. No step if nothing changed.
    /// </summary>
    public void ApplyTransform(HistoryStepType type, Func<IReadOnlyList<Shape>, IReadOnlyList<Shape>> change)
    {
        ArgumentNullException.ThrowIfNull(change);

        ApplyToLeaves(type, change);
    }

    /// <summary>
    /// Like <see cref="ApplyTransform"/>, and the change also gets the frame
    /// of the selection. A selected group makes the frame upright and around all its shapes, as for several shapes.
    /// </summary>
    public void ApplyTransformWithFrame(HistoryStepType type, Func<IReadOnlyList<Shape>, SelectionFrame, IReadOnlyList<Shape>> change, FlipAxis? flip = null)
    {
        ArgumentNullException.ThrowIfNull(change);

        if (SelectionGeometry.FrameOf(SelectedShapes()) is { } frame)
        {
            ApplyToLeaves(type, leaves => change(leaves, frame), flip);
        }
    }

    private void ApplyToLeaves(HistoryStepType type, Func<IReadOnlyList<Shape>, IReadOnlyList<Shape>> change, FlipAxis? flip = null)
    {
        var current = SelectionQueries.SelectedTransformLeaves(_state.Document, _state.SelectedShapeIds);
        if (current.Count == 0)
        {
            return;
        }

        var result = change(current);
        if (result.Count != current.Count || current.Where((shape, i) => shape.Id != result[i].Id).Any())
        {
            throw new InvalidOperationException("The change must return the same shapes in the same order.");
        }

        var replacements = result.ToDictionary(shape => shape.Id);
        var turns = type is HistoryStepType.RotateQuarter or HistoryStepType.ChangeRotation or HistoryStepType.Flip;
        _state.Edit(type, document =>
        {
            var changed = ReplaceShapes(document, current, replacements);
            return turns && !ReferenceEquals(changed, document) ? LiveShapeTurns.Apply(document, changed, current, result, flip) : changed;
        });
    }

    // A change that moves shapes works on the children of a live group, because the box of a group follows its children.
    private void Edit(HistoryStepType type, Func<Shape, Shape> change, bool extend, bool moves = false)
    {
        var current = moves ? SelectionQueries.SelectedTransformLeaves(_state.Document, _state.SelectedShapeIds) : SelectedLeaves();
        if (current.Count == 0)
        {
            return;
        }

        var replacements = current.ToDictionary(shape => shape.Id, change);
        _state.Edit(type, document => ReplaceShapes(document, current, replacements), extend);
    }

    private static Document ReplaceShapes(Document document, IReadOnlyList<Shape> current, Dictionary<Guid, Shape> replacements)
    {
        var changed = current.Where(shape => !Equals(shape, replacements[shape.Id])).ToDictionary(shape => shape.Id, shape => replacements[shape.Id]);
        return document.UpdateShapes(changed);
    }

    private Shape Moved(Shape shape, double offset) => shape.MovedCopy(_newId, offset, offset);

    private IReadOnlyList<Shape> SelectedShapes() => SelectionQueries.SelectedShapes(_state.Document, _state.SelectedShapeIds);

    private IReadOnlyList<Shape> SelectedLeaves() => SelectionQueries.SelectedLeaves(_state.Document, _state.SelectedShapeIds);

    private bool ActiveLayerAcceptsShapes() =>
        _state.Document.Layers.FirstOrDefault(l => l.Id == _state.ActiveLayerId) is { IsVisible: true, IsLocked: false };
}
