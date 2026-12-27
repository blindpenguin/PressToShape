using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PressToShape.Core.Documents;

namespace PressToShape.App.Workspace;

internal sealed partial class EditorState
{
    /// <summary>
    /// The nodes that are selected with Direct Select or the Node tool. Part of the editor, not of the document: it is not saved and not
    /// undone. It is cleared when the shape selection or the tool changes and when a document is opened or created. Changes of the document
    /// (an undo, for example) drop the references that no longer fit.
    /// </summary>
    [ObservableProperty] public partial ImmutableHashSet<NodeRef> SelectedNodes { get; private set; } = ImmutableHashSet<NodeRef>.Empty;

    /// <summary>
    /// The selected nodes with their rank in the order of picking, as merging needs it: nodes picked one after the other have rising
    /// ranks, nodes picked together (a frame, a segment) share one.
    /// </summary>
    public ImmutableDictionary<NodeRef, int> NodePicks { get; private set; } = ImmutableDictionary<NodeRef, int>.Empty;

    /// <summary>Whether at least one node is selected.</summary>
    public bool HasSelectedNodes => !SelectedNodes.IsEmpty;

    /// <summary>Replaces the selected nodes, all picked together. Repeated nodes count once.</summary>
    public void SetNodeSelection(IEnumerable<NodeRef> nodes)
    {
        System.ArgumentNullException.ThrowIfNull(nodes);

        SetNodes(nodes.Distinct().ToImmutableDictionary(node => node, _ => 0));
    }

    /// <summary>Adds the nodes that are not selected yet, all picked together after the selected ones.</summary>
    public void AddToNodeSelection(IEnumerable<NodeRef> nodes)
    {
        System.ArgumentNullException.ThrowIfNull(nodes);

        var rank = NextRank();
        SetNodes(NodePicks.AddRange(nodes.Distinct().Where(node => !NodePicks.ContainsKey(node)).Select(node => KeyValuePair.Create(node, rank))));
    }

    /// <summary>Adds the node to the selected nodes, or removes it if it is selected.</summary>
    public void ToggleNode(NodeRef node)
    {
        // Remove gives back the same dictionary when the node is not in it.
        var without = NodePicks.Remove(node);
        SetNodes(ReferenceEquals(without, NodePicks) ? NodePicks.Add(node, NextRank()) : without);
    }

    /// <summary>Selects what <see cref="NodePicks"/> held before, with its order.</summary>
    public void RestoreNodePicks(ImmutableDictionary<NodeRef, int> picks)
    {
        System.ArgumentNullException.ThrowIfNull(picks);

        SetNodes(picks);
    }

    /// <summary>Clears the selected nodes.</summary>
    public void ClearNodeSelection() => SetNodes(ImmutableDictionary<NodeRef, int>.Empty);

    private int NextRank() => NodePicks.IsEmpty ? 0 : NodePicks.Values.Max() + 1;

    private void SetNodes(ImmutableDictionary<NodeRef, int> picks)
    {
        NodePicks = picks;
        if (SelectedNodes.SetEquals(picks.Keys))
        {
            return;
        }

        SelectedNodes = picks.Keys.ToImmutableHashSet();
        OnPropertyChanged(nameof(HasSelectedNodes));
    }

    // After a change of the document: a reference to a shape that is gone, or to a node that no longer exists, is dropped.
    private void PruneNodeSelection(Document document)
    {
        if (SelectedNodes.IsEmpty)
        {
            return;
        }

        SetNodes(NodePicks.RemoveRange(SelectedNodes.Where(node => node.Index < 0 || node.Index >= NodeCountOf(document, node.ShapeId))));
    }

    // A path has its nodes. A rectangle and an ellipse have the nodes of the path they would become: four, and a rectangle one more for
    // each rounded corner. Everything else has none.
    private static int NodeCountOf(Document document, System.Guid shapeId) =>
        document.FindShape(shapeId)?.Shape is { } shape ? EditablePath.For(shape)?.NodeCount ?? 0 : 0;
}
