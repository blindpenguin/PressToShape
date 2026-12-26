using System;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>
/// Whether the selection stays when the user chooses a tool. A drawing tool starts something new, so nothing stays selected, unless it can work
/// on what is selected: the Pen adds to a path, and the Node and Width tools edit shapes that are or convert to paths.
/// </summary>
internal static class ToolSelection
{
    public static bool Keeps(Tool tool, EditorState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return tool switch
        {
            Tool.Rectangle or Tool.Ellipse or Tool.Text or Tool.Brush => false,
            Tool.Pen => state.SelectedShapeId is { } id && state.Document.FindShape(id)?.Shape is PathShape,
            // A generator or a mirror is no path, although its sources could be.
            Tool.Node or Tool.Width => !state.SelectedShapeIds.Any(id => state.Document.FindShape(id)?.Shape is GroupShape { Generator: not null } or GroupShape { Mirror: not null })
                && EditablePath.OnScreenOfSelection(state.Document, state.SelectedShapeIds).Count > 0,
            _ => true,
        };
    }
}
