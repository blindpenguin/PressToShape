using System.Collections.Generic;
using System.Linq;

namespace PressToShape.App.Workspace;

/// <summary>The icons of the tablet tool column, in order. Text is a group of one tool.</summary>
internal static class ToolGroups
{
    public static IReadOnlyList<ToolGroupDefinition> All { get; } =
    [
        new([Tool.Select, Tool.DirectSelect]),
        new([Tool.Pen, Tool.Brush, Tool.Node, Tool.Width]),
        new([Tool.Text]),
        new([Tool.Rectangle, Tool.Ellipse]),
        new([Tool.Eyedropper, Tool.Gradient]),
        new([Tool.Pencil]),
        new([Tool.SketchEraser]),
        new([Tool.Fill]),
        new([Tool.Lasso]),
        new([Tool.Hand, Tool.Zoom]),
    ];

    /// <summary>The group a tool belongs to.</summary>
    public static ToolGroupDefinition Of(Tool tool) => All.First(g => g.Tools.Contains(tool));
}
