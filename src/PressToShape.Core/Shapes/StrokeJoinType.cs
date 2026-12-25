namespace PressToShape.Core.Shapes;

/// <summary>How the corners of a stroke look.</summary>
public enum StrokeJoinType
{
    /// <summary>The outer edges run on until they meet, up to the miter limit.</summary>
    Sharp,

    /// <summary>A rounded corner.</summary>
    Round,

    /// <summary>A cut-off corner.</summary>
    Bevel,
}
