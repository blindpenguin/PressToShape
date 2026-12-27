using Material.Icons;

namespace PressToShape.App.Workspace;

/// <summary>On which layers a tool works.</summary>
internal enum ToolLayers
{
    Shapes,
    Sketch,
    Both,
}

/// <summary>Display data for one tool: name, optional single-key shortcut, icon, and the layers it works on.</summary>
internal sealed record ToolDefinition(Tool Tool, string Name, char? ShortcutKey, MaterialIconKind Icon, ToolLayers Layers = ToolLayers.Shapes)
{
    /// <summary>Whether the tool is offered while a sketch layer is active, or else while a layer of shapes is.</summary>
    public bool Fits(bool sketch) => Layers == ToolLayers.Both || Layers == (sketch ? ToolLayers.Sketch : ToolLayers.Shapes);

    /// <summary>Tooltip text such as "Select (V)", or just the name when there is no shortcut.</summary>
    public string ToolTip => ShortcutKey is { } key ? $"{Name} ({char.ToUpperInvariant(key)})" : Name;
}
