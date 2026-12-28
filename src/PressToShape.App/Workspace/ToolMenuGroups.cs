using System.Collections.Generic;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.Workspace;

/// <summary>A titled group of the tool menu. The title is English and translated when it is shown.</summary>
internal sealed record ToolMenuGroup(string Title, IReadOnlyList<Tool> Tools);

/// <summary>The groups of the tool menu of the tablet layout, in order.</summary>
internal static class ToolMenuGroups
{
    private static readonly IReadOnlyList<ToolMenuGroup> Shapes =
    [
        new(N("Select"), [Tool.Select, Tool.DirectSelect]),
        new(N("Draw"), [Tool.Pen, Tool.Brush, Tool.Node, Tool.Width]),
        new(N("Cut"), [Tool.Eraser, Tool.Knife, Tool.Scissors]),
        new(N("Shapes and text"), [Tool.Rectangle, Tool.Ellipse, Tool.Text]),
        new(N("Color and view"), [Tool.Eyedropper, Tool.Gradient, Tool.Hand, Tool.Zoom]),
    ];

    private static readonly IReadOnlyList<ToolMenuGroup> Sketch =
    [
        new(N("Sketch"), [Tool.Pencil, Tool.SketchEraser, Tool.Fill, Tool.Lasso]),
        new(N("View"), [Tool.Hand, Tool.Zoom]),
    ];

    /// <summary>The groups for a sketch layer or for a layer of shapes.</summary>
    public static IReadOnlyList<ToolMenuGroup> For(bool sketch) => sketch ? Sketch : Shapes;
}
