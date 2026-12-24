using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Generators;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Masking;

/// <summary>
/// The area of drawn shapes, for masks. A text counts as its whole box here, the canvas and the export follow its glyphs.
/// </summary>
public static class MaskGeometry
{
    // Miters reach at most this many stroke widths past a corner with the canvas limit of 10 (SVG uses 4 by default).
    private const double StrokeReach = 5;

    /// <summary>
    /// Whether the shape covers the point as it is drawn: the result of a live shape, the copies of a generator, the result of a mirror,
    /// the visible area of a mask group, any visible child of a group, and otherwise the geometry of the shape. Fill and stroke settings
    /// do not matter. Whether the shape itself is hidden is not looked at.
    /// </summary>
    public static bool Covers(Shape shape, double x, double y) => shape switch
    {
        GroupShape { IsLive: true } live => LiveShapeGeometry.Contains(live, x, y),
        GroupShape { Generator: not null } generator => GeneratorCopies.Contains(generator, x, y),
        GroupShape { Mirror: not null } mirror => MirrorGeometry.ShapeAt(mirror, x, y) is not null,
        GroupShape { Mask: { } settings } masked => CoversMasked(masked, settings, x, y),
        GroupShape group => group.Children.Any(child => child.IsVisible && Covers(child, x, y)),
        _ => shape.Contains(x, y),
    };

    /// <summary>
    /// The box that holds everything the shapes draw: their boxes with room for strokes and for glyphs that reach out of their text box.
    /// </summary>
    public static Bounds DrawnArea(IReadOnlyList<Shape> shapes)
    {
        ArgumentNullException.ThrowIfNull(shapes);

        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var pad = shapes.Max(Reach) + 1;
        var left = boxes.Min(box => box.X) - pad;
        var top = boxes.Min(box => box.Y) - pad;
        return new Bounds(left, top, boxes.Max(box => box.X + box.Width) + pad - left, boxes.Max(box => box.Y + box.Height) + pad - top);
    }

    private static double Reach(Shape shape) => shape switch
    {
        GroupShape { IsLive: true } live => live.Appearance.StrokeWidth * StrokeReach,
        GroupShape { Generator: not null } generator => Largest(GeneratorCopies.Of(generator).Copies.SelectMany(copy => copy)),
        GroupShape { Mirror: not null } mirror => Largest(MirrorGeometry.Of(mirror).Shapes),
        GroupShape group => Largest(group.Children),
        TextShape text => Math.Max(text.FontSize, text.Appearance.StrokeWidth * StrokeReach),
        _ => shape.Appearance.StrokeWidth * StrokeReach,
    };

    private static double Largest(IEnumerable<Shape> shapes) => shapes.Select(Reach).DefaultIfEmpty(0).Max();

    // Visible content, limited by the mask. Brightness and alpha do not count, so an inverted opacity mask limits nothing.
    private static bool CoversMasked(GroupShape masked, MaskSettings settings, double x, double y)
    {
        var mask = masked.MaskChild;
        if (settings.Type == MaskType.Base)
        {
            return mask.IsVisible && Covers(mask, x, y);
        }

        var content = masked.ContentChildren.Any(child => child.IsVisible && Covers(child, x, y));

        if (!content || !mask.IsVisible || (settings is { Invert: true, Type: MaskType.Opacity }))
        {
            return content;
        }

        return Covers(mask, x, y) != settings.Invert;
    }
}
