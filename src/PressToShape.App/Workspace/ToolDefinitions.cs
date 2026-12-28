using System.Collections.Generic;
using System.Linq;
using Material.Icons;
using static PressToShape.App.Localization.Localizer;

namespace PressToShape.App.Workspace;

/// <summary>The ordered list of tools, in the order shown in the mockup, with Illustrator-style shortcuts.</summary>
internal static class ToolDefinitions
{
    public static IReadOnlyList<ToolDefinition> All { get; } =
    [
        new(Tool.Select, N("Select"), 'V', MaterialIconKind.CursorDefault),
        new(Tool.DirectSelect, N("Direct Select"), 'A', MaterialIconKind.CursorDefaultOutline),
        new(Tool.Pen, N("Pen"), 'P', MaterialIconKind.Pen),
        new(Tool.Brush, N("Brush"), 'B', MaterialIconKind.Brush),
        new(Tool.Node, N("Node / Curve"), 'N', MaterialIconKind.VectorBezier),
        new(Tool.Width, N("Width"), 'W', MaterialIconKind.ArrowExpandVertical),
        new(Tool.Eraser, N("Eraser"), 'E', MaterialIconKind.Eraser),
        new(Tool.Knife, N("Knife"), 'K', MaterialIconKind.BoxCutter),
        new(Tool.Scissors, N("Scissors"), 'C', MaterialIconKind.ContentCut),
        new(Tool.Text, N("Text"), 'T', MaterialIconKind.FormatText),
        new(Tool.Rectangle, N("Rectangle"), 'M', MaterialIconKind.SquareRoundedOutline),
        new(Tool.Ellipse, N("Ellipse"), 'L', MaterialIconKind.EllipseOutline),
        new(Tool.Eyedropper, N("Eyedropper"), 'I', MaterialIconKind.Eyedropper),
        new(Tool.Gradient, N("Gradient"), 'G', MaterialIconKind.GradientHorizontal),
        new(Tool.Pencil, N("Pencil"), 'B', MaterialIconKind.LeadPencil, ToolLayers.Sketch),
        new(Tool.SketchEraser, N("Eraser"), 'E', MaterialIconKind.Eraser, ToolLayers.Sketch),
        new(Tool.Fill, N("Color Fill"), 'G', MaterialIconKind.FormatColorFill, ToolLayers.Sketch),
        new(Tool.Lasso, N("Lasso"), 'L', MaterialIconKind.Lasso, ToolLayers.Sketch),
        new(Tool.Hand, N("Hand"), 'H', MaterialIconKind.HandBackLeftOutline, ToolLayers.Both),
        new(Tool.Zoom, N("Zoom"), 'Z', MaterialIconKind.Magnify, ToolLayers.Both),
    ];

    public static ToolDefinition Get(Tool tool) => All.First(d => d.Tool == tool);

    /// <summary>
    /// Finds the tool for a shortcut key, ignoring case, among the tools of a sketch layer or of a layer of shapes. Returns null for
    /// unknown keys.
    /// </summary>
    public static ToolDefinition? FindByShortcut(char key, bool sketch = false)
    {
        var upper = char.ToUpperInvariant(key);
        return All.FirstOrDefault(d => d.Fits(sketch) && d.ShortcutKey is { } k && char.ToUpperInvariant(k) == upper);
    }
}
