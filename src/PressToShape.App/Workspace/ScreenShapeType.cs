namespace PressToShape.App.Workspace;

/// <summary>The geometry a <see cref="ScreenShape"/> is drawn with.</summary>
internal enum ScreenShapeType
{
    Rectangle,
    Ellipse,

    /// <summary>A path of lines and curves. The shape's <see cref="ScreenShape.Path"/> holds its outline.</summary>
    Path,

    /// <summary>A text. The shape's <see cref="ScreenShape.Text"/> holds its lines.</summary>
    Text,

    /// <summary>A mask group, see <see cref="ScreenShape.Masked"/>.</summary>
    Masked,

    /// <summary>The pixels of a sketch layer, see <see cref="ScreenShape.Sketch"/>.</summary>
    Sketch,

    /// <summary>A picture, see <see cref="ScreenShape.Image"/>.</summary>
    Image,
}
