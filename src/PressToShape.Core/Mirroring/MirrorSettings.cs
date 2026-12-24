using System;

namespace PressToShape.Core.Mirroring;

/// <summary>A side of a mirror axis. The positive side is the one the normal of the axis points to (see <see cref="MirrorAxis"/>).</summary>
public enum MirrorSide
{
    /// <summary>The side the normal points to: right of a vertical axis.</summary>
    Positive,

    /// <summary>The other side.</summary>
    Negative,
}

/// <summary>The settings of a mirror. Immutable, every value is checked.</summary>
public sealed record MirrorSettings
{
    private readonly double _x;
    private readonly double _y;
    private readonly double _angle;
    private readonly MirrorSide _keep1;
    private readonly MirrorSide _keep2;

    /// <summary>The x of the point of the first axis, where the second axis crosses it.</summary>
    public double X
    {
        get => _x;
        init => _x = Guard.Finite(value, nameof(X));
    }

    /// <summary>The y of that point.</summary>
    public double Y
    {
        get => _y;
        init => _y = Guard.Finite(value, nameof(Y));
    }

    /// <summary>The angle of the first axis in degrees: 0 is vertical, positive turns clockwise. Stored from 0 to below 360.</summary>
    public double Angle
    {
        get => _angle;
        init
        {
            var turned = Guard.Finite(value, nameof(Angle)) % 360;
            turned = turned < 0 ? turned + 360 : turned;
            _angle = turned >= 360 ? 0 : turned;
        }
    }

    /// <summary>Whether there is a second axis, at 90 degrees to the first.</summary>
    public bool SecondAxis { get; init; }

    /// <summary>Whether each shape is joined with its reflection. Without it the reflection is a copy.</summary>
    public bool JoinHalves { get; init; } = true;

    /// <summary>The side of the first axis that stays when a shape crosses it.</summary>
    public MirrorSide Keep1
    {
        get => _keep1;
        init => _keep1 = Checked(value);
    }

    /// <summary>The side of the second axis that stays when a shape crosses it.</summary>
    public MirrorSide Keep2
    {
        get => _keep2;
        init => _keep2 = Checked(value);
    }

    private static MirrorSide Checked(MirrorSide side) =>
        Enum.IsDefined(side) ? side : throw new ArgumentOutOfRangeException(nameof(side), side, "The side is not defined.");
}
