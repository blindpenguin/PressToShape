# PressToShape.Core.Masking

Project: PressToShape.Core

## MaskGeometry (class)

`public static class MaskGeometry`

Source: `src/PressToShape.Core/Masking/MaskGeometry.cs:14-78`

The area of drawn shapes, for masks. A text counts as its whole box here, the canvas and the export follow its glyphs.

**Members**

- `public bool Covers(Shape shape, double x, double y)` - Whether the shape covers the point as it is drawn: the result of a live shape, the copies of a generator, the result of a mirror, the visible area of a mask group, any visible child of a group, and otherwise the geometry of the shape. Fill and stroke settings do not matter. Whether the shape itself is hidden is not looked at.
- `public Bounds DrawnArea(IReadOnlyList<Shape> shapes)` - The box that holds everything the shapes draw: their boxes with room for strokes and for glyphs that reach out of their text box.

## MaskSettings (record)

`public sealed record MaskSettings : IEquatable<MaskSettings>`

Source: `src/PressToShape.Core/Masking/MaskSettings.cs:21-37`

The settings of a mask group. Immutable, every value is checked.

**Members**

- `public MaskType Type { get; init; }` - What the mask does.
- `public bool Invert { get; init; }` - Whether the mask works the other way round: the content shows outside it.
- `public bool IsLinked { get; init; }` - Whether moving, resizing, turning and flipping the group takes the mask with the content.

## MaskType (enum)

`public enum MaskType`

Source: `src/PressToShape.Core/Masking/MaskSettings.cs:6-18`

What a mask does with its content.

**Members**

- `public Clipping` - The content shows only inside the area of the mask.
- `public Opacity` - The brightness and alpha of the mask give the opacity of the content.
- `public Base` - A clip group: the bottom child is drawn and the others show only inside its area. It is never inverted and always linked.
