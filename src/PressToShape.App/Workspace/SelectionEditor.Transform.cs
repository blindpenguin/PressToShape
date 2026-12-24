using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Rotate by 90 degrees, flip, align and distribute: commands that work on the selection without the mouse.
internal sealed partial class SelectionEditor
{
    /// <summary>Whether there is a selection to rotate or flip.</summary>
    public bool CanTransform => _state.HasSelection;

    /// <summary>
    /// Whether Align can run: with the artboard as target one object is needed, with every other target two. A group counts as one object.
    /// </summary>
    public bool CanAlign => HasUnits(_state.Align.Target == AlignTarget.Artboard ? 1 : 2);

    /// <summary>Whether Distribute can run: at least three objects are needed, whatever the target. A group counts as one object.</summary>
    public bool CanDistribute => HasUnits(3);

    /// <summary>Turns the selection by 90 degrees around the center of its frame, as one step.</summary>
    public void RotateQuarter(bool clockwise) =>
        ApplyTransformWithFrame(HistoryStepType.RotateQuarter, (shapes, frame) => SelectionTransforms.RotateQuarter(shapes, frame, clockwise));

    /// <summary>Mirrors the selection on the line through the center of its frame, as one step.</summary>
    public void Flip(FlipAxis axis) =>
        ApplyTransformWithFrame(HistoryStepType.Flip, (shapes, frame) => SelectionTransforms.Flip(shapes, frame, axis), axis);

    /// <summary>
    /// Lines the selected objects up to the target of <see cref="AlignPreferences"/> (the box around them, or the artboard), as one step.
    /// No step if every object is in place or <see cref="CanAlign"/> is false.
    /// </summary>
    public void AlignSelection(AlignType type)
    {
        if (!CanAlign)
        {
            return;
        }

        MoveUnits(HistoryStepType.AlignShapes, bounds =>
        {
            var target = _state.Align.Target switch
            {
                AlignTarget.Artboard => new Bounds(0, 0, _state.Document.ArtboardWidth, _state.Document.ArtboardHeight),
                AlignTarget.Selection => SelectionAlignment.SelectionBounds(bounds),
                _ => bounds[KeyIndex(Units(), _state.Align.Target)],
            };
            return SelectionAlignment.Align(bounds, target, type);
        });
    }

    /// <summary>Spaces the selected objects evenly along the axis, as one step. No step if the gaps are equal or <see cref="CanDistribute"/> is false.</summary>
    public void DistributeSelection(DistributeAxis axis)
    {
        if (CanDistribute)
        {
            MoveUnits(HistoryStepType.DistributeShapes, bounds => SelectionAlignment.Distribute(bounds, axis));
        }
    }

    // The objects that align and distribute work on: the selected shapes and groups that can be selected and that have no selected group
    // around them (a group is one object, its members move with it).
    private IReadOnlyList<Shape> Units()
    {
        var selected = SelectionQueries.SelectedSelectable(_state.Document, _state.SelectedShapeIds);
        var ids = selected.Select(shape => shape.Id).ToHashSet();
        return selected.Where(shape => !HasSelectedAncestor(shape, ids)).ToList();
    }

    // The index of the key object among the units (which are in document order). The first of equal areas wins, so it is the lowest in the stack.
    private int KeyIndex(IReadOnlyList<Shape> units, AlignTarget target)
    {
        var order = _state.SelectedShapeIds;
        var best = 0;
        for (var i = 1; i < units.Count; i++)
        {
            var better = target switch
            {
                AlignTarget.FirstSelected => order.IndexOf(units[i].Id) < order.IndexOf(units[best].Id),
                AlignTarget.LastSelected => order.IndexOf(units[i].Id) > order.IndexOf(units[best].Id),
                AlignTarget.Largest => Area(units[i]) > Area(units[best]),
                _ => Area(units[i]) < Area(units[best]),
            };
            if (better)
            {
                best = i;
            }
        }

        return best;
    }

    private static double Area(Shape shape)
    {
        var bounds = shape.RotatedBounds;
        return bounds.Width * bounds.Height;
    }

    private bool HasUnits(int count) => _state.SelectedShapeIds.Length >= count && Units().Count >= count;

    private bool HasSelectedAncestor(Shape shape, HashSet<Guid> selectedIds)
    {
        var parent = _state.Document.FindShape(shape.Id)?.Parent;
        while (parent is not null)
        {
            if (selectedIds.Contains(parent.Id))
            {
                return true;
            }

            parent = _state.Document.FindShape(parent.Id)?.Parent;
        }

        return false;
    }

    private void MoveUnits(HistoryStepType type, Func<IReadOnlyList<Bounds>, IReadOnlyList<(double Dx, double Dy)>> offsetsFor)
    {
        var units = Units();
        var offsets = offsetsFor(units.Select(unit => unit.RotatedBounds).ToList());
        var replacements = new Dictionary<Guid, Shape>();
        for (var i = 0; i < units.Count; i++)
        {
            if (offsets[i] == (0, 0))
            {
                continue;
            }

            // A group moves through its shapes, a live shape through its children.
            var leaves = SelectionQueries.SelectedTransformLeaves(_state.Document, [units[i].Id]);
            var moved = SelectionTransforms.Move(leaves, offsets[i].Dx, offsets[i].Dy);
            for (var j = 0; j < leaves.Count; j++)
            {
                replacements[leaves[j].Id] = moved[j];
            }
        }

        if (replacements.Count > 0)
        {
            _state.Edit(type, document => document.UpdateShapes(replacements));
        }
    }
}
