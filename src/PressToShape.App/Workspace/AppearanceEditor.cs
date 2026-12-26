using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Copy Appearance and Paste Appearance: takes the look of one object and gives it to the selected ones.</summary>
internal sealed class AppearanceEditor
{
    private readonly EditorState _state;

    public AppearanceEditor(EditorState state) => _state = state ?? throw new ArgumentNullException(nameof(state));

    /// <summary>Whether exactly one object with an appearance of its own is selected: a shape, a text or a live group.</summary>
    public bool CanCopy => Source() is not null;

    /// <summary>Whether an appearance was copied and a selected object can take it.</summary>
    public bool CanPaste => _state.CopiedAppearance is not null && !IsBusy && Targets().Any();

    public void Copy()
    {
        if (Source() is { } source)
        {
            _state.CopiedWidths = source is PathShape path ? WidthSharing.Of(path.ToDocumentSubPaths()[0]) : null;
            _state.CopiedAppearance = source.Appearance;
        }
    }

    /// <summary>Gives every target the copied appearance, as one step. No step if they all have it already.</summary>
    public void Paste()
    {
        if (_state.CopiedAppearance is not { } appearance || IsBusy)
        {
            return;
        }

        // An image keeps no fill and no stroke, so it is compared after the paste: it may already look the same.
        var replacements = Targets()
            .Select(shape => (Old: shape, New: WithWidths(shape, _state.CopiedWidths) with { Appearance = appearance }))
            .Where(pair => pair.New.Appearance != pair.Old.Appearance || !SameWidths(pair.Old, pair.New))
            .ToDictionary(pair => pair.Old.Id, pair => pair.New);
        if (replacements.Count > 0)
        {
            _state.Edit(HistoryStepType.PasteAppearance, document => document.UpdateShapes(replacements));
        }
    }

    // A rectangle or an ellipse becomes a path when it gets points.
    private static Shape WithWidths(Shape shape, IReadOnlyList<(double Share, double Factor)>? widths) => widths switch
    {
        null => shape,
        _ when shape is PathShape path => WidthSharing.Apply(path, widths),
        { Count: > 0 } when ShapeConversion.ToPath(shape) is { } converted => WidthSharing.Apply(converted, widths),
        _ => shape,
    };

    private static bool SameWidths(Shape before, Shape after) => before is PathShape old && after is PathShape changed
        ? old.SubPaths.Zip(changed.SubPaths).All(pair => pair.First.Widths.SequenceEqual(pair.Second.Widths))
        : ReferenceEquals(before.GetType(), after.GetType());

    private bool IsBusy => _state.IsDragInProgress || _state.TextEdit is not null;

    private Shape? Source() =>
        !IsBusy && SelectionQueries.SelectedShapes(_state.Document, _state.SelectedShapeIds) is [var shape] && HasOwnAppearance(shape)
            ? shape
            : null;

    // The shapes a fill change reaches, without those that are hidden or locked, or inside a group that is.
    private IEnumerable<Shape> Targets() =>
        SelectionQueries.SelectedShapes(_state.Document, _state.SelectedShapeIds).SelectMany(Targets);

    private static IEnumerable<Shape> Targets(Shape shape) => shape switch
    {
        { IsVisible: false } or { IsLocked: true } => [],
        GroupShape { IsLive: false } group => group.Children.SelectMany(Targets),
        _ => [shape],
    };

    // A normal group, a generator, a mirror and a mask group show the looks of the shapes in them.
    private static bool HasOwnAppearance(Shape shape) => shape is not GroupShape group || group.IsLive;
}
