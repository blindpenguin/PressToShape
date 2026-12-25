using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Masking;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

// Mask groups. A group gives one entry that carries its content and its mask, so the control only has to combine the two.
internal static partial class CanvasScene
{
    private static readonly Color Solid = Color.FromRgb(255, 255, 255);

    private static void AddMasked(
        GroupShape masked,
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
        var settings = masked.Mask!;
        var mask = masked.MaskChild;
        var source = masked.ContentChildren;
        var isClipGroup = settings.Type == MaskType.Base;

        // The content of a clip group belongs to its base.
        if (isClipGroup && !mask.IsVisible)
        {
            return;
        }

        List<ScreenShape> Drawn(IEnumerable<Shape> shapes)
        {
            var drawn = new List<ScreenShape>();
            AddShapes(shapes, drawn, zoomPercent, originX, originY, dimmed: false, enteredGroupId, hiddenShapeId, measurer, liveResults);
            return drawn;
        }

        var content = Drawn(source);
        if (content.Count == 0 && !isClipGroup)
        {
            return;
        }

        List<ScreenShape>? paint = null;
        List<ScreenShape> under = [];
        List<ScreenShape> over = [];
        if (mask.IsVisible)
        {
            paint = Drawn([mask]);
            if (isClipGroup)
            {
                // The base is drawn twice around the content: its fills below it, its strokes on top.
                under = paint.Select(shape => Repainted(shape, entry => entry with { Stroke = null, StrokeWidth = 0 })).ToList();
                over = paint.Select(shape => Repainted(shape, entry => WithoutPicture(entry) with { Fill = null })).ToList();
            }

            if (settings.Type != MaskType.Opacity)
            {
                paint = paint.Select(PaintedSolid).ToList();
            }
        }

        var area = source.IsEmpty ? default : MaskGeometry.DrawnArea(source);
        if (paint is not null && !settings.Invert)
        {
            area = Overlap(area, MaskGeometry.DrawnArea([mask]));
        }

        var scale = zoomPercent / 100;
        var x = CanvasMapping.ToScreen(area.X, originX, zoomPercent);
        var y = CanvasMapping.ToScreen(area.Y, originY, zoomPercent);
        target.Add(new ScreenShape(
            ScreenShapeType.Masked,
            CanvasMapping.ToScreen(masked.X, originX, zoomPercent),
            CanvasMapping.ToScreen(masked.Y, originY, zoomPercent),
            masked.Width * scale,
            masked.Height * scale,
            Fill: null,
            Stroke: null,
            StrokeWidth: 0,
            masked.Appearance.Opacity,
            IsDimmed: dimmed,
            Masked: new ScreenMask(content, paint, settings.Type, settings.Invert, x, y, area.Width * scale, area.Height * scale)
            {
                Under = under,
                Over = over,
            }));
    }

    // The area of a clipping mask does not depend on how the mask is painted.
    private static ScreenShape PaintedSolid(ScreenShape shape) => shape.Masked is null
        ? WithoutPicture(shape) with { Fill = Solid, Stroke = null, StrokeWidth = 0, Opacity = 1, Layer = null }
        : Repainted(shape, PaintedSolid) with { Opacity = 1, Layer = null };

    // Where only the area or the stroke of a shape counts, an image is its box.
    private static ScreenShape WithoutPicture(ScreenShape shape) =>
        shape.Image is null ? shape : shape with { Type = ScreenShapeType.Rectangle, Image = null };

    // Changes the paint of every shape that is drawn. A mask group in it keeps its own mask.
    private static ScreenShape Repainted(ScreenShape shape, Func<ScreenShape, ScreenShape> paint) => shape.Masked is { } inner
        ? shape with
        {
            Masked = inner with
            {
                Under = [.. inner.Under.Select(entry => Repainted(entry, paint))],
                Content = [.. inner.Content.Select(entry => Repainted(entry, paint))],
                Over = [.. inner.Over.Select(entry => Repainted(entry, paint))],
            },
        }
        : paint(shape);

    private static Bounds Overlap(Bounds first, Bounds second)
    {
        var left = Math.Max(first.X, second.X);
        var top = Math.Max(first.Y, second.Y);
        var right = Math.Min(first.X + first.Width, second.X + second.Width);
        var bottom = Math.Min(first.Y + first.Height, second.Y + second.Height);
        return new Bounds(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
    }
}
