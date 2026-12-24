using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Drawing inside a mirror: while a mirror is entered, new shapes become its sources.
internal sealed partial class EditorState
{
    /// <summary>The mirror that is entered, or that holds the entered group, or <c>null</c>.</summary>
    public GroupShape? EnteredMirror
    {
        get
        {
            var id = EnteredGroupId;
            while (id is { } current && Document.FindShape(current) is { } found)
            {
                if (found.Shape is GroupShape { Mirror: not null } mirror)
                {
                    return mirror;
                }

                id = found.Parent?.Id;
            }

            return null;
        }
    }

    /// <summary>Whether a new shape can be drawn: into the entered mirror, or else into the active layer if it is shown and not locked.</summary>
    public bool CanDraw => EnteredMirror is not null
        ? SelectionQueries.IsSelectable(Document, EnteredGroupId!.Value)
        : Document.Layers.FirstOrDefault(layer => layer.Id == ActiveLayerId) is { IsVisible: true, IsLocked: false };

    /// <summary>The document with the new shape on top of the entered group if it belongs to a mirror, otherwise on top of the active layer.</summary>
    public Document WithDrawnShape(Document document, Shape shape)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(shape);

        return EnteredMirror is not null && document.FindShape(EnteredGroupId!.Value) is { Shape: GroupShape group }
            ? document.UpdateShapes(new System.Collections.Generic.Dictionary<Guid, Shape> { [group.Id] = group with { Children = group.Children.Add(shape) } })
            : document.AddShape(ActiveLayerId, shape);
    }
}
