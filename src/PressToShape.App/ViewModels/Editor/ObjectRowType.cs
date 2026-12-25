namespace PressToShape.App.ViewModels.Editor;

/// <summary>What a row of the object list stands for. It decides the icon and the default name.</summary>
internal enum ObjectRowType
{
    /// <summary>A layer. The row is a header with the layer's name, and has no toggles.</summary>
    Layer,

    /// <summary>A rectangle.</summary>
    Rectangle,

    /// <summary>An ellipse.</summary>
    Ellipse,

    /// <summary>An imported picture.</summary>
    Image,

    /// <summary>A group, which has rows of its own below it.</summary>
    Group,

    /// <summary>A live shape, which has rows for its children below it.</summary>
    LiveShape,

    /// <summary>A generator, which has its sources below it.</summary>
    Generator,

    /// <summary>A mirror, which has its sources below it.</summary>
    Mirror,

    /// <summary>A mask group that clips, which has its content and its mask below it.</summary>
    ClippingMask,

    /// <summary>A mask group that fades, which has its content and its mask below it.</summary>
    OpacityMask,

    /// <summary>A clip group, which has its base and the content that is clipped to it below it.</summary>
    ClipGroup,

    /// <summary>A path.</summary>
    Path,

    /// <summary>A text.</summary>
    Text,
}
