namespace PressToShape.Core.Shapes;

/// <summary>How the ends of an open line look.</summary>
public enum StrokeCapType
{
    /// <summary>The line stops at its end point.</summary>
    Flat,

    /// <summary>A half circle past the end point.</summary>
    Round,

    /// <summary>Half the stroke width past the end point, with square corners.</summary>
    Square,
}
