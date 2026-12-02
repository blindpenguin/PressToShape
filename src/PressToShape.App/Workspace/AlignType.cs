namespace PressToShape.App.Workspace;

/// <summary>The edge or center that the Align commands line up.</summary>
internal enum AlignType
{
    /// <summary>The left edges.</summary>
    Left,

    /// <summary>The horizontal centers.</summary>
    Center,

    /// <summary>The right edges.</summary>
    Right,

    /// <summary>The top edges.</summary>
    Top,

    /// <summary>The vertical centers.</summary>
    Middle,

    /// <summary>The bottom edges.</summary>
    Bottom,
}
