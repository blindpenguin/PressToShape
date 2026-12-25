namespace PressToShape.Core.Shapes;

/// <summary>The style of the dashes of a stroke, see <see cref="StrokeDash"/>.</summary>
public enum StrokeDashType
{
    /// <summary>An unbroken line.</summary>
    Solid,

    /// <summary>Dashes of one length.</summary>
    Dashed,

    /// <summary>Round dots.</summary>
    Dotted,

    /// <summary>A dash and a dot in turn.</summary>
    DashDot,

    /// <summary>A dash and a gap of the user's own.</summary>
    Custom,
}
