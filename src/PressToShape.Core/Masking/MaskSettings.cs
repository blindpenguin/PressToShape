using System;

namespace PressToShape.Core.Masking;

/// <summary>What a mask does with its content.</summary>
public enum MaskType
{
    /// <summary>The content shows only inside the area of the mask.</summary>
    Clipping,

    /// <summary>The brightness and alpha of the mask give the opacity of the content.</summary>
    Opacity,

    /// <summary>
    /// A clip group: the bottom child is drawn and the others show only inside its area. It is never inverted and always linked.
    /// </summary>
    Base,
}

/// <summary>The settings of a mask group. Immutable, every value is checked.</summary>
public sealed record MaskSettings
{
    private readonly MaskType _type;

    /// <summary>What the mask does.</summary>
    public MaskType Type
    {
        get => _type;
        init => _type = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(Type), value, "The type is not defined.");
    }

    /// <summary>Whether the mask works the other way round: the content shows outside it.</summary>
    public bool Invert { get; init; }

    /// <summary>Whether moving, resizing, turning and flipping the group takes the mask with the content.</summary>
    public bool IsLinked { get; init; } = true;
}
