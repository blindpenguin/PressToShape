using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

internal sealed partial class EditorState
{
    /// <summary>
    /// The width point that is selected with the Width tool. Like the selected nodes it is part of the editor, not of the document. It is
    /// cleared with them, and dropped when a change of the document leaves no point at its index.
    /// </summary>
    [ObservableProperty] public partial WidthPointRef? SelectedWidthPoint { get; set; }

    /// <summary>
    /// The path as it takes width points: a path without a stroke gets one in the current stroke color (black if there is none), with
    /// the stroke width it has stored, or 1.
    /// </summary>
    public PathShape WithStroke(PathShape path) => path.Appearance.Stroke is not null
        ? path
        : path with
        {
            Appearance = path.Appearance with
            {
                Stroke = DefaultAppearance.Stroke ?? Appearance.Default.Stroke,
                StrokeWidth = WidthHandles.StrokeWidthOf(path),
            },
        };

    /// <summary>The selected paths, rectangles and ellipses (those below selected groups too) that are visible and not locked.</summary>
    public IReadOnlyList<Shape> WidthTargets() => SelectionQueries.SelectedLeaves(Document, SelectedShapeIds)
        .Where(shape => shape is PathShape or RectangleShape or EllipseShape && SelectionQueries.IsSelectable(Document, shape.Id))
        .ToList();

    /// <summary>
    /// Gives every target the line shape, as one step. A rectangle or an ellipse becomes a path and a shape without a stroke gets one.
    /// The even preset only takes points away, so it leaves shapes without points alone.
    /// </summary>
    public void ApplyWidthPreset(WidthPresetType preset, double nibAngle)
    {
        var replacements = new Dictionary<Guid, Shape>();
        foreach (var shape in WidthTargets())
        {
            if (preset == WidthPresetType.Even)
            {
                if (shape is PathShape even && WidthPresets.Apply(even, preset) is var cleared && !ReferenceEquals(cleared, even))
                {
                    replacements[even.Id] = cleared;
                }
            }
            else if (EditablePath.For(shape) is { } path)
            {
                replacements[path.Id] = WidthPresets.Apply(WithStroke(path), preset, nibAngle);
            }
        }

        if (replacements.Count > 0)
        {
            Edit(HistoryStepType.ApplyWidthPreset, document => document.UpdateShapes(replacements));
        }
    }

    /// <summary>The factor at the selected width point, or <c>null</c> without one.</summary>
    public double? SelectedWidthFactor => SelectedWidthPoint is { } point && Document.FindShape(point.ShapeId)?.Shape is PathShape path
        ? path.SubPaths[point.SubPath].Widths[point.Index].Factor
        : null;

    /// <summary>Gives the selected width point another factor, as one step.</summary>
    public void SetSelectedWidthFactor(double factor)
    {
        if (SelectedWidthPoint is not { } point || Document.FindShape(point.ShapeId)?.Shape is not PathShape path)
        {
            return;
        }

        var changed = WidthEditing.SetFactor(path, point.SubPath, point.Index, factor);
        if (!ReferenceEquals(changed, path))
        {
            Edit(HistoryStepType.ChangeWidth, document => document.UpdateShapes(new Dictionary<Guid, Shape> { [changed.Id] = changed }));
        }
    }

    /// <summary>Deletes the selected width point as one step.</summary>
    public void DeleteSelectedWidthPoint()
    {
        if (SelectedWidthPoint is not { } point || Document.FindShape(point.ShapeId)?.Shape is not PathShape path)
        {
            return;
        }

        var changed = WidthEditing.Delete(path, point.SubPath, point.Index);
        SelectedWidthPoint = null;
        Edit(HistoryStepType.DeleteWidthPoint, document => document.UpdateShapes(new Dictionary<Guid, Shape> { [changed.Id] = changed }));
    }

    private void PruneWidthSelection(Document document)
    {
        if (SelectedWidthPoint is { } point
            && !(document.FindShape(point.ShapeId)?.Shape is PathShape path
                && point.SubPath < path.SubPaths.Length
                && point.Index < path.SubPaths[point.SubPath].Widths.Length))
        {
            SelectedWidthPoint = null;
        }
    }
}
