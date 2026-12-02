namespace PressToShape.App.Workspace;

/// <summary>The line a flip mirrors on, through the center of the selection.</summary>
internal enum FlipAxis
{
    /// <summary>Left and right swap: the mirror line is vertical.</summary>
    Horizontal,

    /// <summary>Top and bottom swap: the mirror line is horizontal.</summary>
    Vertical,
}
