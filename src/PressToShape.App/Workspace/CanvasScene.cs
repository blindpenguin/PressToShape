using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>What of the sketch layers a scene holds.</summary>
internal enum SketchParts
{
    /// <summary>Nothing: sketch layers are left out.</summary>
    None,

    /// <summary>What is drawn, without the reference pictures.</summary>
    Drawing,

    /// <summary>What is drawn and the reference pictures below it.</summary>
    All,
}

/// <summary>
/// Turns a document into the shapes to draw on the canvas, so the drawing control needs no geometry rules.
/// </summary>
internal static partial class CanvasScene
{
    /// <summary>
    /// Builds the shapes in drawing order: layers bottom first, shapes bottom first, so later shapes cover earlier ones. Groups are
    /// flattened: only the shapes in them are drawn, in order. Hidden layers, hidden shapes and the shapes of hidden groups are left out.
    /// Locked shapes are drawn like any other.
    /// </summary>
    /// <param name="document">The document to draw.</param>
    /// <param name="zoomPercent">Zoom in percent. 100 means one document unit per screen pixel.</param>
    /// <param name="originX">Screen position of the artboard's left edge.</param>
    /// <param name="originY">Screen position of the artboard's top edge.</param>
    /// <param name="enteredGroupId">The group that was entered. Shapes that are not inside it are marked as dimmed. <c>null</c> dims nothing.</param>
    /// <param name="hiddenShapeId">A shape that is left out because a draft takes its place, for example a path that is being continued, or a text that is being edited. <c>null</c> leaves nothing out.</param>
    /// <param name="measurer">Lays out the texts. Without one, texts have no lines and nothing of them is drawn.</param>
    /// <param name="liveResults">Gives the path of each live shape, which is drawn as one shape without its children. Without it the result is computed on the spot.</param>
    /// <param name="sketches">What of the sketch layers is drawn.</param>
    /// <param name="preview">The pixels of a layer on which a stroke is being drawn.</param>
    public static IReadOnlyList<ScreenShape> Build(Document document, double zoomPercent, double originX, double originY, Guid? enteredGroupId = null, Guid? hiddenShapeId = null, ITextMeasurer? measurer = null, LiveShapeResults? liveResults = null, SketchParts sketches = SketchParts.All, SketchPreview? preview = null)
    {
        ArgumentNullException.ThrowIfNull(document);

        var shapes = new List<ScreenShape>();
        foreach (var layer in document.Layers)
        {
            if (!layer.IsVisible || (layer.Sketch is not null && sketches == SketchParts.None))
            {
                continue;
            }

            var first = shapes.Count;
            if (layer.Sketch is { } sketch)
            {
                // The reference lies below what is drawn over it.
                if (sketches == SketchParts.All && sketch.Reference is { IsVisible: true } reference)
                {
                    shapes.Add(BuildShape(reference, zoomPercent, originX, originY, measurer) with { IsDimmed = enteredGroupId is not null });
                }

                var shown = preview?.LayerId == layer.Id ? preview : null;
                var pixels = BuildSketch(shown?.Raster ?? sketch.Raster, document, zoomPercent, originX, originY);
                if (shown?.Floating is { } floating)
                {
                    var scale = zoomPercent / 100;
                    var box = new ScreenFloating(floating.Picture, originX + floating.X * scale, originY + floating.Y * scale, floating.Width * scale, floating.Height * scale, floating.Rotation);
                    pixels = pixels with { Sketch = pixels.Sketch! with { Floating = box } };
                }

                shapes.Add(pixels with { IsDimmed = enteredGroupId is not null });
            }

            AddShapes(layer.Shapes, shapes, zoomPercent, originX, originY, dimmed: enteredGroupId is not null, enteredGroupId, hiddenShapeId, measurer, liveResults);
            if (layer.Opacity < 1)
            {
                Fade(shapes, first, new ScreenLayer(layer.Opacity));
            }
        }

        return shapes;
    }

    private static ScreenShape BuildSketch(SketchRaster raster, Document document, double zoomPercent, double originX, double originY)
    {
        var scale = zoomPercent / 100;
        var width = document.ArtboardWidth * scale;
        var height = document.ArtboardHeight * scale;
        return new ScreenShape(ScreenShapeType.Sketch, originX, originY, width, height, Fill: null, Stroke: null, StrokeWidth: 0, Opacity: 1)
        {
            Sketch = new ScreenSketch(raster, originX + raster.Left * scale, originY + raster.Top * scale, raster.UnitsPerPixel * scale, originX, originY, width, height),
        };
    }

    // The shapes from this index on are one faded layer of the document.
    private static void Fade(List<ScreenShape> shapes, int first, ScreenLayer layer)
    {
        for (var i = first; i < shapes.Count; i++)
        {
            shapes[i] = shapes[i] with { DocumentLayer = layer };
        }
    }

    private static void AddShapes(
        IEnumerable<Shape> source,
        List<ScreenShape> target,
        double zoomPercent,
        double originX,
        double originY,
        bool dimmed,
        Guid? enteredGroupId,
        Guid? hiddenShapeId,
        ITextMeasurer? measurer,
        LiveShapeResults? liveResults)
    {
        foreach (var shape in source)
        {
            if (!shape.IsVisible || shape.Id == hiddenShapeId)
            {
                continue;
            }

            if (shape is GroupShape { IsLive: true } live)
            {
                // The children are not drawn: the result path stands for the live shape. A large shape that is still computed shows its last result.
                var path = liveResults is not null ? liveResults.PathFor(live) : LiveShapeGeometry.Compute(live)?.Path;
                if (path is not null)
                {
                    target.Add(BuildShape(path, zoomPercent, originX, originY, measurer) with { IsDimmed = dimmed && live.Id != enteredGroupId });
                }
            }
            else if (shape is GroupShape { Mask: not null } masked)
            {
                var isDimmed = dimmed && !Holds(masked, enteredGroupId);
                AddMasked(masked, target, zoomPercent, originX, originY, isDimmed, enteredGroupId, hiddenShapeId, measurer, liveResults);
            }
            else if (shape is GroupShape { Generator: not null } generator)
            {
                var isEntered = generator.Id == enteredGroupId;
                AddCopies(generator, target, zoomPercent, originX, originY, dimmed || isEntered, measurer, liveResults);
                if (isEntered)
                {
                    AddShapes(generator.Children, target, zoomPercent, originX, originY, dimmed: false, enteredGroupId, hiddenShapeId, measurer, liveResults);
                }
            }
            else if (shape is GroupShape { Mirror: not null } mirror)
            {
                // Inside an entered mirror the result stays at full strength, because it is the picture that is drawn.
                var isDimmed = dimmed && !Holds(mirror, enteredGroupId);
                AddMirrored(mirror, target, zoomPercent, originX, originY, isDimmed, hiddenShapeId, measurer, liveResults);
            }
            else if (shape is GroupShape group)
            {
                // Inside the entered group nothing is dimmed, also not in the groups below it.
                AddShapes(group.Children, target, zoomPercent, originX, originY, dimmed && group.Id != enteredGroupId, enteredGroupId, hiddenShapeId, measurer, liveResults);
            }
            else
            {
                target.Add(BuildShape(shape, zoomPercent, originX, originY, measurer) with { IsDimmed = dimmed });
            }
        }
    }

    /// <summary>Converts one shape, for example a shape that is still being drawn and is not in a document.</summary>
    public static ScreenShape BuildShape(Shape shape, double zoomPercent, double originX, double originY, ITextMeasurer? measurer = null) =>
        BuildShape(shape, zoomPercent, originX, originY, measurer, geometry: null);

    // With the screen geometry of a path that was built before, it is not built again.
    private static ScreenShape BuildShape(Shape shape, double zoomPercent, double originX, double originY, ITextMeasurer? measurer, ScreenPath? geometry)
    {
        ArgumentNullException.ThrowIfNull(shape);

        var scale = zoomPercent / 100;
        var type = shape switch
        {
            RectangleShape => ScreenShapeType.Rectangle,
            EllipseShape => ScreenShapeType.Ellipse,
            PathShape => ScreenShapeType.Path,
            TextShape => ScreenShapeType.Text,
            ImageShape => ScreenShapeType.Image,
            _ => throw new NotSupportedException($"Shape type {shape.GetType().Name} cannot be drawn."),
        };

        var appearance = shape.Appearance;
        var hasStroke = appearance.Stroke is not null && appearance.StrokeWidth > 0;

        return new ScreenShape(
            type,
            CanvasMapping.ToScreen(shape.X, originX, zoomPercent),
            CanvasMapping.ToScreen(shape.Y, originY, zoomPercent),
            shape.Width * scale,
            shape.Height * scale,
            appearance.Fill,
            hasStroke ? appearance.Stroke : null,
            hasStroke ? appearance.StrokeWidth * scale : 0,
            appearance.Opacity,
            shape.Rotation,
            Path: shape is PathShape path ? geometry ?? BuildPath(path, scale) : null,
            Corners: shape is RectangleShape { EffectiveRadii.IsZero: false } rectangle ? Scaled(rectangle.EffectiveRadii, scale) : null,
            Text: shape is TextShape text ? BuildText(text, scale, measurer) : null,
            StrokeCap: appearance.StrokeCap,
            StrokeJoin: appearance.StrokeJoin,
            Dash: appearance.Dash,
            Image: shape is ImageShape image ? new ScreenImage(image.Picture, image.Crop, image.IsFlipped) : null,
            StrokePieces: shape is PathShape varying && WidthStrokeGeometry.Applies(varying) ? BuildStrokePieces(varying, scale) : null);
    }

    private static IReadOnlyList<IReadOnlyList<(double X, double Y)>> BuildStrokePieces(PathShape path, double scale) =>
        [.. WidthStrokeGeometry.Pieces(path).Select(piece => piece.Select(point => ((point.X - path.X) * scale, (point.Y - path.Y) * scale)).ToArray())];

    // The lines are laid out at the size of the document and then scaled, so the line breaks do not change with the zoom.
    private static ScreenText BuildText(TextShape text, double scale, ITextMeasurer? measurer)
    {
        var lines = measurer is null
            ? []
            : measurer.Layout(text).Lines.Select(line => new ScreenTextLine(line.Text, line.X * scale, line.Baseline * scale)).ToArray();
        return new ScreenText(lines, text.FontFamily, text.FontSize * scale, text.IsBold, text.IsItalic, text.LetterSpacing * scale, text.Alignment, text.IsArea);
    }

    private static CornerRadii Scaled(CornerRadii radii, double scale) =>
        new(radii.TopLeft * scale, radii.TopRight * scale, radii.BottomRight * scale, radii.BottomLeft * scale);

    // Fractions of the box become screen pixels from the box's top left corner, so the control needs no knowledge of the model.
    private static ScreenPath BuildPath(PathShape path, double scale)
    {
        var width = path.Width * scale;
        var height = path.Height * scale;
        var subPaths = ImmutableArray.CreateBuilder<ScreenSubPath>(path.SubPaths.Length);
        foreach (var subPath in path.SubPaths)
        {
            var nodes = ImmutableArray.CreateBuilder<ScreenPathNode>(subPath.Nodes.Length);
            foreach (var node in subPath.Nodes)
            {
                nodes.Add(new ScreenPathNode(
                    node.X * width,
                    node.Y * height,
                    node.InX * width,
                    node.InY * height,
                    node.OutX * width,
                    node.OutY * height));
            }

            subPaths.Add(new ScreenSubPath(nodes.MoveToImmutable(), subPath.IsClosed));
        }

        return new ScreenPath(subPaths.MoveToImmutable(), path.FillRule);
    }
}
