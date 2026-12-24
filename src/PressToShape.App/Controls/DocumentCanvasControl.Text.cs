using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;
using PressToShape.App.Services;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Controls;

internal sealed partial class DocumentCanvasControl
{
    // Each line is drawn on its own at the position the scene gives it, so the line breaks are the ones of the document at any zoom. The fill
    // is the text of the line. The stroke is the outline of its glyphs, which a text layout does not draw by itself.
    private static void DrawText(DrawingContext context, ScreenShape shape)
    {
        if (shape.Text is not { Lines.Count: > 0 } text)
        {
            return;
        }

        if (shape.Fill is null && shape.Stroke is null)
        {
            return;
        }

        // A gradient spans the box of the whole text, not each line.
        var box = new Rect(shape.X, shape.Y, shape.Width, shape.Height);
        var fill = PaintBrushes.Create(shape.Fill, box);

        var typeface = TextFonts.TypefaceFor(text.FontFamily, text.IsBold, text.IsItalic);
        foreach (var line in text.Lines)
        {
            if (line.Text.Length == 0)
            {
                continue;
            }

            var layout = LayoutLine(line.Text, typeface, text, fill);
            try
            {
                var top = new Point(shape.X + line.X, shape.Y + line.Baseline - layout.TextLines[0].Baseline);

                // A text layout draws relative to the line, so a gradient is moved back by where the line is.
                if (shape.Fill is GradientPaint)
                {
                    layout.Dispose();
                    layout = LayoutLine(line.Text, typeface, text, PaintBrushes.Create(shape.Fill, box, top));
                }

                if (fill is not null)
                {
                    layout.Draw(context, top);
                }

                if (shape.Stroke is not null)
                {
                    DrawGlyphOutlines(context, layout.TextLines[0], top, shape, box);
                }
            }
            finally
            {
                layout.Dispose();
            }
        }
    }

    private static TextLayout LayoutLine(string line, Typeface typeface, ScreenText text, IBrush? fill) => new(
        line,
        typeface,
        text.FontSize,
        fill,
        TextAlignment.Left,
        TextWrapping.NoWrap,
        TextTrimming.None,
        textDecorations: null,
        FlowDirection.LeftToRight,
        maxWidth: double.PositiveInfinity,
        maxHeight: double.PositiveInfinity,
        lineHeight: double.NaN,
        text.LetterSpacing,
        maxLines: 0,
        fontFeatures: null,
        textStyleOverrides: null);

    // The geometry of a glyph run has its baseline in the coordinates of the line, so it is moved by the top left corner of the line and by
    // the advance of the runs before it (their glyph advances, not the width of their ink).
    private static void DrawGlyphOutlines(DrawingContext context, TextLine line, Point top, ScreenShape shape, Rect box)
    {
        var x = top.X;
        foreach (var run in line.TextRuns)
        {
            if (run is not ShapedTextRun { GlyphRun: { } glyphRun })
            {
                continue;
            }

            var pen = new ImmutablePen(PaintBrushes.Create(shape.Stroke, box, new Point(x, top.Y)), shape.StrokeWidth);
            using (context.PushTransform(Matrix.CreateTranslation(x, top.Y)))
            {
                context.DrawGeometry(null, pen, glyphRun.BuildGeometry());
            }

            x += GlyphRunAdvance.Of(glyphRun);
        }
    }
}
