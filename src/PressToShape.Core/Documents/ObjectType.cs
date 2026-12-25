using System;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>What the user sees an object as. Objects are numbered per type.</summary>
public enum ObjectType
{
    Rectangle,
    Ellipse,
    Path,
    Text,
    Group,
    LiveShape,
    Generator,
    Mirror,
    ClippingMask,
    OpacityMask,
    ClipGroup,
    Image,
}

/// <summary>Tells the <see cref="ObjectType"/> of a shape.</summary>
public static class ObjectTypes
{
    public static ObjectType Of(Shape shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        return shape switch
        {
            GroupShape { IsLive: true } => ObjectType.LiveShape,
            GroupShape { Generator: not null } => ObjectType.Generator,
            GroupShape { Mirror: not null } => ObjectType.Mirror,
            GroupShape { Mask.Type: MaskType.Clipping } => ObjectType.ClippingMask,
            GroupShape { Mask.Type: MaskType.Opacity } => ObjectType.OpacityMask,
            GroupShape { Mask: not null } => ObjectType.ClipGroup,
            GroupShape => ObjectType.Group,
            EllipseShape => ObjectType.Ellipse,
            PathShape => ObjectType.Path,
            TextShape => ObjectType.Text,
            ImageShape => ObjectType.Image,
            _ => ObjectType.Rectangle,
        };
    }
}
