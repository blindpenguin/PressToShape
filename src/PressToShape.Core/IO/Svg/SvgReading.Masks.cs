using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

// Clip paths and masks: a group whose topmost object is the mask.
internal sealed partial class SvgReading
{
    private Shape Masked(Shape shape, XElement element, SvgStyle style, SvgScope scope)
    {
        var result = shape;
        if (style["clip-path"] is { } clip && clip != "none")
        {
            result = Wrapped(result, ByUrl(clip), "clipPath", MaskType.Clipping, scope);
        }

        if (style["mask"] is { } mask && mask != "none")
        {
            result = Wrapped(result, ByUrl(mask), "mask", MaskType.Opacity, scope);
        }

        return result;
    }

    private Shape Wrapped(Shape content, XElement? definition, string expected, MaskType type, SvgScope scope)
    {
        if (definition?.Name.LocalName != expected || !_open.Add(definition))
        {
            Note(SvgNoteType.DamagedElement);
            return content;
        }

        try
        {
            var units = Value(definition, type == MaskType.Clipping ? "clipPathUnits" : "maskContentUnits");
            var matrix = scope.Matrix;
            if (units == "objectBoundingBox")
            {
                // The box is taken in the document, which is right as long as the content is not turned.
                var box = content.RotatedBounds;
                matrix = SvgMatrix.Translate(box.X, box.Y).Times(SvgMatrix.Scale(Math.Max(box.Width, 1e-6), Math.Max(box.Height, 1e-6)));
            }

            var style = SvgStyle.Empty.Child(_sheet.Declared(definition));
            var inner = new SvgScope(
                matrix.Times(SvgMatrix.Parse(Value(definition, "transform"))), style, scope.ViewWidth, scope.ViewHeight, scope.Depth + 1);
            var mask = type == MaskType.Clipping ? ClipShape(definition, inner) : MaskShape(definition, inner);
            if (mask is null)
            {
                // Nothing shows through an empty clip.
                return content with { IsVisible = false };
            }

            // The content keeps its own flags, the group takes its place.
            var children = content is GroupShape { IsPlain: true, Name: "" } group && group.Appearance.Opacity >= 1
                ? group.Children
                : [content];
            return Count(new GroupShape { Children = children.Add(mask), Mask = new MaskSettings { Type = type } });
        }
        finally
        {
            _open.Remove(definition);
        }
    }

    // The area of a clip path. Several shapes become one path.
    private Shape? ClipShape(XElement definition, SvgScope scope)
    {
        var shapes = definition.Elements().SelectMany(child => ReadElement(child, scope)).Where(shape => shape.IsVisible).ToList();
        if (shapes.Count <= 1)
        {
            return shapes.Count == 0 ? null : Filled(shapes[0]);
        }

        var lines = shapes.SelectMany(SubPathsOf).ToList();
        if (lines.Count == 0 || lines.Count > PathShape.MaxSubPaths)
        {
            Note(SvgNoteType.ObjectOverLimit);
            return Filled(shapes[0]);
        }

        var path = PathShape.Create(lines);
        return Count(path with { Appearance = White(path) });
    }

    private Shape? MaskShape(XElement definition, SvgScope scope)
    {
        var shapes = definition.Elements().SelectMany(child => ReadElement(child, scope)).ToImmutableArray();
        return shapes.Length switch
        {
            0 => null,
            1 => shapes[0],
            _ => Count(new GroupShape { Children = shapes }),
        };
    }

    private static Shape Filled(Shape shape) => shape is GroupShape or ImageShape ? shape : shape with { Appearance = White(shape) };

    private static Appearance White(Shape shape) => shape.Appearance with { Fill = new Color(255, 255, 255, 255), Stroke = null, Opacity = 1 };

    // The outline of a shape in the document, with its turn worked in. Texts and pictures have none.
    private IEnumerable<DocumentSubPath> SubPathsOf(Shape shape)
    {
        var turn = shape.Rotation == 0
            ? SvgMatrix.Identity
            : SvgMatrix.Translate(shape.CenterX, shape.CenterY)
                .Times(SvgMatrix.Rotate(shape.Rotation))
                .Times(SvgMatrix.Translate(-shape.CenterX, -shape.CenterY));
        switch (shape)
        {
            case GroupShape group:
                return group.Children.SelectMany(SubPathsOf);
            case TextShape or ImageShape:
                Note(SvgNoteType.UnsupportedElement, "clipPath");
                return [];
            case PathShape path:
                return Turned(path.ToDocumentSubPaths());
            default:
                return Turned(ShapeConversion.ToPath(shape)?.ToDocumentSubPaths() ?? []);
        }

        IEnumerable<DocumentSubPath> Turned(IEnumerable<DocumentSubPath> lines) =>
            lines.Select(line => new DocumentSubPath([.. line.Nodes.Select(node => Node(Plain(node), turn))], line.IsClosed));

        static SvgNode Plain(DocumentNode node) => new(node.X, node.Y)
        {
            In = node.InX is { } inX ? (inX, node.InY!.Value) : null,
            Out = node.OutX is { } outX ? (outX, node.OutY!.Value) : null,
        };
    }
}
