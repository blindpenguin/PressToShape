using System;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Drawing inside a mirror or a mask group: while one is entered, new shapes become its sources or its content.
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

    /// <summary>
    /// Whether a new shape can be drawn: into the entered mirror or mask group, or else into the active layer if it is shown and not
    /// locked. Never while a sketch layer is active.
    /// </summary>
    public bool CanDraw => !IsSketchLayerActive && (DrawsIntoEnteredGroup
        ? SelectionQueries.IsSelectable(Document, EnteredGroupId!.Value)
        : Document.Layers.FirstOrDefault(layer => layer.Id == ActiveLayerId) is { IsVisible: true, IsLocked: false });

    /// <summary>Whether new shapes go into the entered group: it is a mirror or a mask group, or inside one.</summary>
    public bool DrawsIntoEnteredGroup
    {
        get
        {
            var id = EnteredGroupId;
            while (id is { } current && Document.FindShape(current) is { } found)
            {
                if (found.Shape is GroupShape { Mirror: not null } or GroupShape { Mask: not null })
                {
                    return true;
                }

                id = found.Parent?.Id;
            }

            return false;
        }
    }

    /// <summary>
    /// The document with the new shape on top of the entered group if it takes new shapes (see <see cref="DrawsIntoEnteredGroup"/>), in a
    /// mask group directly below the mask, otherwise on top of the active layer.
    /// </summary>
    public Document WithDrawnShape(Document document, Shape shape)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(shape);

        return DrawsIntoEnteredGroup && document.FindShape(EnteredGroupId!.Value) is { Shape: GroupShape group }
            ? document.AddShapes(group.Id, [shape])
            : document.AddShape(ActiveLayerId, shape);
    }
}
