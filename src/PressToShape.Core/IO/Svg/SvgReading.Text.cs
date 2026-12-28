using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

// Text. One text element becomes one text object, in the style of its first letters.
internal sealed partial class SvgReading
{
    private sealed class TextLines
    {
        public List<(StringBuilder Text, double? X, double Y)> Lines { get; } = [(new StringBuilder(), null, 0)];

        public SvgScope? First { get; set; }

        public bool IsMixed { get; set; }

        public bool KeepsSpace { get; set; }

        public double Y { get; set; }
    }

    private TextShape? Text(XElement element, SvgScope scope)
    {
        var lines = new TextLines
        {
            KeepsSpace = element.Attribute(XNamespace.Xml + "space")?.Value == "preserve" || scope.Style["white-space"]?.StartsWith("pre", StringComparison.Ordinal) == true,
        };
        var startX = First(element, "x", scope.ViewWidth);
        var startY = First(element, "y", scope.ViewHeight) ?? 0;
        lines.Y = startY;
        lines.Lines[0] = (lines.Lines[0].Text, startX, startY);
        Gather(element, scope, lines);

        // White space that only lays out the file is not part of the text.
        var texts = lines.Lines.Select(line => lines.KeepsSpace ? line.Text.ToString().Replace('\n', ' ') : Collapsed(line.Text.ToString())).ToList();
        var text = string.Join('\n', texts);
        if (lines.First is not { } first || string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        if (text.Length > TextShape.MaxTextLength)
        {
            Note(SvgNoteType.ObjectOverLimit);
            return null;
        }

        if (lines.IsMixed)
        {
            Note(SvgNoteType.MixedTextStyle);
        }

        return Placed(text, lines, first);
    }

    private static string Collapsed(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static double? First(XElement element, string name, double percentOf) =>
        SvgLength.Parse(Value(element, name)?.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(), percentOf);

    private void Gather(XElement element, SvgScope scope, TextLines lines)
    {
        foreach (var node in element.Nodes())
        {
            if (node is XText literal)
            {
                // Indentation between elements, which our own export writes too, is not part of the text.
                if (element.HasElements && literal.Value.Contains('\n', StringComparison.Ordinal) && string.IsNullOrWhiteSpace(literal.Value))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(literal.Value))
                {
                    if (lines.First is not { } first)
                    {
                        lines.First = scope;
                    }
                    else if (FontKey(first.Style) != FontKey(scope.Style))
                    {
                        lines.IsMixed = true;
                    }
                }

                lines.Lines[^1].Text.Append(literal.Value);
                continue;
            }

            if (node is not XElement child || child.Name.LocalName is "title" or "desc")
            {
                continue;
            }

            if (child.Name.LocalName == "textPath")
            {
                Note(SvgNoteType.TextOnPath);
            }

            var style = scope.Style.Child(_sheet.Declared(child));
            if (style["display"] == "none")
            {
                continue;
            }

            var y = First(child, "y", scope.ViewHeight) ?? lines.Y + (First(child, "dy", scope.ViewHeight) ?? 0);
            var x = First(child, "x", scope.ViewWidth);
            if (Math.Abs(y - lines.Y) > 0.01)
            {
                if (lines.First is null)
                {
                    lines.Lines[^1] = (lines.Lines[^1].Text, x ?? lines.Lines[^1].X, y);
                }
                else
                {
                    lines.Lines.Add((new StringBuilder(), x, y));
                }

                lines.Y = y;
            }
            else if (lines.First is null && x is not null)
            {
                lines.Lines[^1] = (lines.Lines[^1].Text, x, lines.Lines[^1].Y);
            }

            Gather(child, scope with { Style = style, Depth = scope.Depth + 1 }, lines);
        }
    }

    private static string FontKey(SvgStyle style) =>
        string.Join('|', style["font-family"], style["font-size"], style["font-weight"], style["font-style"], style["fill"]);

    private TextShape Placed(string text, TextLines lines, SvgScope first)
    {
        var style = first.Style;
        var matrix = first.Matrix;
        var scale = matrix.ScaleY;
        var fontSize = FontSize(style);
        var family = style["font-family"]?.Split(',')[0].Trim().Trim('"', '\'') ?? string.Empty;
        if (family.Length is 0 or > TextShape.MaxFontFamilyLength || family is "sans-serif" or "serif" or "monospace" or "system-ui")
        {
            family = TextShape.DefaultFontFamily;
        }

        var alignment = style["text-anchor"] switch { "middle" => TextAlignType.Center, "end" => TextAlignType.Right, _ => TextAlignType.Left };
        var spacing = SvgLength.Parse(style["letter-spacing"], fontSize: fontSize) ?? 0;
        var shape = new TextShape
        {
            Text = text,
            FontFamily = family,
            FontSize = Math.Clamp(fontSize * scale, TextShape.MinFontSize, TextShape.MaxFontSize),
            IsBold = style["font-weight"] is "bold" or "bolder" || (SvgLength.Parse(style["font-weight"]) ?? 400) >= 600,
            IsItalic = style["font-style"] is "italic" or "oblique",
            Alignment = alignment,
            LetterSpacing = Math.Clamp(spacing * scale, TextShape.MinLetterSpacing, TextShape.MaxLetterSpacing),
        };

        var layout = _options.Measurer.Layout(shape);
        if (lines.Lines.Count > 1 && layout.Lines.Count > 1)
        {
            var natural = layout.Lines[1].Baseline - layout.Lines[0].Baseline;
            var wanted = (lines.Lines[1].Y - lines.Lines[0].Y) * scale;
            if (natural > 0 && wanted > 0)
            {
                shape = shape with { LineSpacing = Math.Clamp(wanted / natural, TextShape.MinLineSpacing, TextShape.MaxLineSpacing) };
                layout = _options.Measurer.Layout(shape);
            }
        }

        NoteSlant(matrix);
        if (matrix.IsMirrored)
        {
            Note(SvgNoteType.MirroredText);
        }
        else if (Math.Abs(matrix.ScaleX - matrix.ScaleY) > 0.01 * matrix.ScaleY)
        {
            Note(SvgNoteType.UnevenScale);
        }

        // The point the file gives is on the first baseline, at the start, middle or end of the line.
        var width = layout.Width;
        var height = layout.Height;
        var baseline = layout.Lines.Count > 0 ? layout.Lines[0].Baseline : shape.FontSize;
        var anchor = alignment switch { TextAlignType.Center => width / 2, TextAlignType.Right => width, _ => 0 };
        var (px, py) = matrix.Apply((lines.Lines[0].X ?? 0, lines.Lines[0].Y));
        var angle = matrix.IsMirrored ? 0 : matrix.Angle;
        var (sin, cos) = Math.SinCos(angle * Math.PI / 180);
        var (dx, dy) = (width / 2 - anchor, height / 2 - baseline);
        var centerX = px + dx * cos - dy * sin;
        var centerY = py + dx * sin + dy * cos;
        shape = shape with { X = centerX - width / 2, Y = centerY - height / 2, Width = width, Height = height, Rotation = angle };

        // The stroke of a text scales with it, which Appearance does from the matrix of the scope.
        return Count(shape with { Appearance = Appearance(first, new Bounds(shape.X, shape.Y, width, height), shape) });
    }

    private static double FontSize(SvgStyle style)
    {
        var size = SvgLength.Parse(style["font-size"], percentOf: 16) ?? 16;
        return size > 0 ? size : 16;
    }
}
