namespace PressToShape.Core.Generators;

/// <summary>How a generator places its copies.</summary>
public enum GeneratorLayoutType
{
    Grid,
    Circle,
    Scatter,
}

/// <summary>The form of the area of the scatter layout.</summary>
public enum ScatterAreaType
{
    Rectangle,
    Ellipse,
}

/// <summary>How a copy chooses its source when there are several.</summary>
public enum SourcePickType
{
    InOrder,
    Random,
}

/// <summary>What orders the copies from first to last for the start and end values.</summary>
public enum ProgressType
{
    CopyNumber,
    Distance,
}

/// <summary>What the color list of a generator replaces.</summary>
public enum ColorTargetType
{
    Fill,
    Stroke,
    Both,
}

/// <summary>How a copy gets its color from the color list.</summary>
public enum ColorModeType
{
    Random,
    InOrder,
    Gradient,
}
