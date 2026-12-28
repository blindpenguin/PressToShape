namespace PressToShape.App.Workspace;

/// <summary>The drawing and editing tools shown in the tool column.</summary>
internal enum Tool
{
    Select,
    DirectSelect,
    Pen,
    Brush,
    Node,
    Width,
    Eraser,
    Knife,
    Scissors,
    Text,
    Rectangle,
    Ellipse,
    Eyedropper,
    Gradient,
    Hand,
    Zoom,

    // The tools of a sketch layer.
    Pencil,
    SketchEraser,
    Fill,
    Lasso,
}
