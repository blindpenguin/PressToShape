using System;
using System.Collections.Generic;
using System.Globalization;

namespace PressToShape.Core.IO.Svg;

/// <summary>A node of an outline that is being read, in the units of the element, before any transform.</summary>
internal sealed class SvgNode(double x, double y)
{
    public (double X, double Y) Point { get; set; } = (x, y);

    public (double X, double Y)? In { get; set; }

    public (double X, double Y)? Out { get; set; }
}

/// <summary>One line of an outline that is being read.</summary>
internal sealed class SvgOutline
{
    public List<SvgNode> Nodes { get; } = [];

    public bool IsClosed { get; set; }
}

/// <summary>Reads the <c>d</c> attribute of a path. As SVG asks, bad data ends the path at the last good command.</summary>
internal static class SvgPathData
{
    public static List<SvgOutline> Parse(string data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var builder = new Builder();
        var scanner = new SvgScanner(data);
        var command = '\0';
        while (!scanner.AtEnd)
        {
            if (scanner.TryLetter(out var letter))
            {
                command = letter;
            }
            else if (command is '\0' or 'z' or 'Z')
            {
                break;
            }

            // Only a move can start a path.
            if ((!builder.HasStarted && command is not ('m' or 'M')) || !Step(command, ref scanner, builder))
            {
                break;
            }

            // More pairs after a move are lines.
            command = command switch { 'm' => 'l', 'M' => 'L', _ => command };
        }

        return builder.Finish();
    }

    private static bool Step(char command, ref SvgScanner scanner, Builder path)
    {
        var relative = char.IsAsciiLetterLower(command);
        var (originX, originY) = relative ? path.Current : (0, 0);
        Span<double> n = stackalloc double[6];
        switch (char.ToUpperInvariant(command))
        {
            case 'M' when scanner.TryNumbers(n[..2]):
                path.MoveTo((originX + n[0], originY + n[1]));
                return true;
            case 'L' when scanner.TryNumbers(n[..2]):
                path.LineTo((originX + n[0], originY + n[1]));
                return true;
            case 'H' when scanner.TryNumbers(n[..1]):
                path.LineTo((originX + n[0], path.Current.Y));
                return true;
            case 'V' when scanner.TryNumbers(n[..1]):
                path.LineTo((path.Current.X, originY + n[0]));
                return true;
            case 'C' when scanner.TryNumbers(n):
                path.CubicTo((originX + n[0], originY + n[1]), (originX + n[2], originY + n[3]), (originX + n[4], originY + n[5]));
                return true;
            case 'S' when scanner.TryNumbers(n[..4]):
                path.CubicTo(path.ReflectedCubic, (originX + n[0], originY + n[1]), (originX + n[2], originY + n[3]));
                return true;
            case 'Q' when scanner.TryNumbers(n[..4]):
                path.QuadraticTo((originX + n[0], originY + n[1]), (originX + n[2], originY + n[3]));
                return true;
            case 'T' when scanner.TryNumbers(n[..2]):
                path.QuadraticTo(path.ReflectedQuadratic, (originX + n[0], originY + n[1]));
                return true;
            case 'A' when scanner.TryNumbers(n[..3]) && scanner.TryFlag(out var large) && scanner.TryFlag(out var sweep) && scanner.TryNumbers(n.Slice(3, 2)):
                path.ArcTo(n[0], n[1], n[2], large, sweep, (originX + n[3], originY + n[4]));
                return true;
            case 'Z':
                path.Close();
                return true;
            default:
                return false;
        }
    }

    private sealed class Builder
    {
        private readonly List<SvgOutline> _outlines = [];
        private SvgOutline? _open;
        private (double X, double Y) _start;
        private (double X, double Y)? _cubicControl;
        private (double X, double Y)? _quadraticControl;

        public bool HasStarted { get; private set; }

        public (double X, double Y) Current { get; private set; }

        public (double X, double Y) ReflectedCubic => Reflected(_cubicControl);

        public (double X, double Y) ReflectedQuadratic => Reflected(_quadraticControl);

        public void MoveTo((double X, double Y) point)
        {
            End();
            HasStarted = true;
            _start = Current = point;
        }

        public void LineTo((double X, double Y) point) => Add(point, null, null);

        public void CubicTo((double X, double Y) first, (double X, double Y) second, (double X, double Y) end)
        {
            Add(end, first, second);
            _cubicControl = second;
        }

        public void QuadraticTo((double X, double Y) control, (double X, double Y) end)
        {
            var first = (Current.X + 2 * (control.X - Current.X) / 3, Current.Y + 2 * (control.Y - Current.Y) / 3);
            var second = (end.X + 2 * (control.X - end.X) / 3, end.Y + 2 * (control.Y - end.Y) / 3);
            Add(end, first, second);
            _quadraticControl = control;
        }

        public void ArcTo(double radiusX, double radiusY, double degrees, bool large, bool sweep, (double X, double Y) end)
        {
            if (end == Current)
            {
                return;
            }

            var curves = SvgArc.ToCubics(Current, radiusX, radiusY, degrees, large, sweep, end);
            if (curves.Count == 0)
            {
                LineTo(end);
                return;
            }

            foreach (var (first, second, point) in curves)
            {
                Add(point, first, second);
            }
        }

        public void Close()
        {
            if (_open is { } outline)
            {
                // A last node on top of the first is the same node: its incoming handle moves over.
                if (outline.Nodes.Count > 2 && Near(outline.Nodes[^1].Point, _start))
                {
                    outline.Nodes[0].In = outline.Nodes[^1].In;
                    outline.Nodes.RemoveAt(outline.Nodes.Count - 1);
                }

                outline.IsClosed = true;
            }

            End();
            Current = _start;
        }

        public List<SvgOutline> Finish()
        {
            End();
            return _outlines;
        }

        private void Add((double X, double Y) end, (double X, double Y)? first, (double X, double Y)? second)
        {
            if (_open is null)
            {
                _open = new SvgOutline();
                _open.Nodes.Add(new SvgNode(Current.X, Current.Y));
                _start = Current;
            }

            _open.Nodes[^1].Out = first;
            _open.Nodes.Add(new SvgNode(end.X, end.Y) { In = second });
            Current = end;
            _cubicControl = _quadraticControl = null;
        }

        private void End()
        {
            if (_open is { Nodes.Count: >= 2 })
            {
                _outlines.Add(_open);
            }

            _open = null;
            _cubicControl = _quadraticControl = null;
        }

        private (double X, double Y) Reflected((double X, double Y)? control) =>
            control is { } c ? (2 * Current.X - c.X, 2 * Current.Y - c.Y) : Current;

        private static bool Near((double X, double Y) a, (double X, double Y) b) => Math.Abs(a.X - b.X) < 1e-6 && Math.Abs(a.Y - b.Y) < 1e-6;
    }
}

/// <summary>Takes numbers, flags and command letters off a list as SVG writes them, where separators are often left out.</summary>
internal ref struct SvgScanner(string text)
{
    private readonly ReadOnlySpan<char> _text = text;
    private int _at;

    public bool AtEnd
    {
        get
        {
            Skip();
            return _at >= _text.Length;
        }
    }

    public bool TryLetter(out char letter)
    {
        Skip();
        letter = _at < _text.Length ? _text[_at] : '\0';
        if (!char.IsAsciiLetter(letter))
        {
            return false;
        }

        _at++;
        return true;
    }

    public bool TryFlag(out bool flag)
    {
        Skip();
        flag = _at < _text.Length && _text[_at] == '1';
        if (_at >= _text.Length || _text[_at] is not ('0' or '1'))
        {
            return false;
        }

        _at++;
        return true;
    }

    public bool TryNumbers(scoped Span<double> numbers)
    {
        for (var i = 0; i < numbers.Length; i++)
        {
            if (!TryNumber(out numbers[i]))
            {
                return false;
            }
        }

        return true;
    }

    public bool TryNumber(out double number)
    {
        Skip();
        var start = _at;
        var at = _at;
        if (at < _text.Length && _text[at] is '+' or '-')
        {
            at++;
        }

        at = Digits(at);
        if (at < _text.Length && _text[at] == '.')
        {
            at = Digits(at + 1);
        }

        // An "e" belongs to the number only if digits follow: "2em" is a length.
        if (at + 1 < _text.Length && _text[at] is 'e' or 'E')
        {
            var exponent = _text[at + 1] is '+' or '-' ? at + 2 : at + 1;
            if (exponent < _text.Length && char.IsAsciiDigit(_text[exponent]))
            {
                at = Digits(exponent);
            }
        }

        if (!double.TryParse(_text[start..at], NumberStyles.Float, CultureInfo.InvariantCulture, out number) || !double.IsFinite(number))
        {
            return false;
        }

        _at = at;
        return true;
    }

    /// <summary>The text that is left, without separators in front.</summary>
    public string Rest()
    {
        Skip();
        return _text[_at..].ToString().Trim();
    }

    private readonly int Digits(int at)
    {
        while (at < _text.Length && char.IsAsciiDigit(_text[at]))
        {
            at++;
        }

        return at;
    }

    private void Skip()
    {
        while (_at < _text.Length && (char.IsWhiteSpace(_text[_at]) || _text[_at] == ','))
        {
            _at++;
        }
    }
}
