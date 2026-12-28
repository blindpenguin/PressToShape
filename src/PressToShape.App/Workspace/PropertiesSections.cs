using System;

namespace PressToShape.App.Workspace;

/// <summary>Which sections of the Properties tab are relevant for a tool.</summary>
internal static class PropertiesSections
{
    /// <summary>
    /// The sections to show for <paramref name="tool"/>. A rule and not a table. The throwing arm only covers values
    /// outside the enum (the compiler asks for it). A test covers every <see cref="Tool"/> value, so a new tool fails there until it is placed here.
    /// </summary>
    public static PropertiesSection For(Tool tool) => tool switch
    {
        Tool.Select =>
            PropertiesSection.Transform | PropertiesSection.Corners | PropertiesSection.Appearance | PropertiesSection.Text | PropertiesSection.Align
            | PropertiesSection.PathOperations | PropertiesSection.QuickActions,
        Tool.DirectSelect =>
            PropertiesSection.Transform | PropertiesSection.Corners | PropertiesSection.Appearance | PropertiesSection.Text | PropertiesSection.Path
            | PropertiesSection.Node | PropertiesSection.Align | PropertiesSection.PathOperations | PropertiesSection.QuickActions,
        Tool.Rectangle or Tool.Ellipse => PropertiesSection.Appearance,
        Tool.Text => PropertiesSection.Appearance | PropertiesSection.Text,
        Tool.Gradient => PropertiesSection.Appearance,
        Tool.Pen => PropertiesSection.Appearance | PropertiesSection.Path,
        Tool.Brush => PropertiesSection.Appearance | PropertiesSection.Brush,
        Tool.Node => PropertiesSection.Appearance | PropertiesSection.Path | PropertiesSection.Node,
        Tool.Width => PropertiesSection.Appearance,
        Tool.Eraser => PropertiesSection.Eraser,
        Tool.Knife => PropertiesSection.Knife,
        Tool.Eyedropper or Tool.Hand or Tool.Zoom or Tool.Scissors => PropertiesSection.None,
        Tool.Pencil or Tool.SketchEraser or Tool.Fill => PropertiesSection.Sketch,
        Tool.Lasso => PropertiesSection.None,
        _ => throw new ArgumentOutOfRangeException(nameof(tool), tool, null),
    };
}
