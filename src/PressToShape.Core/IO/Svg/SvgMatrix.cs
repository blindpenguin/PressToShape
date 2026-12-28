using System;

namespace PressToShape.Core.IO.Svg;

/// <summary>A transform as SVG writes it: x' = A x + C y + E and y' = B x + D y + F.</summary>
internal readonly record struct SvgMatrix(double A, double B, double C, double D, double E, double F)
{
    public static SvgMatrix Identity { get; } = new(1, 0, 0, 1, 0, 0);

    public static SvgMatrix Translate(double x, double y) => new(1, 0, 0, 1, x, y);

    public static SvgMatrix Scale(double x, double y) => new(x, 0, 0, y, 0, 0);

    public static SvgMatrix Rotate(double degrees)
    {
        var (sin, cos) = Math.SinCos(degrees * Math.PI / 180);
        return new(cos, sin, -sin, cos, 0, 0);
    }

    public double Determinant => A * D - B * C;

    public bool IsFinite => double.IsFinite(A) && double.IsFinite(B) && double.IsFinite(C) && double.IsFinite(D) && double.IsFinite(E) && double.IsFinite(F);

    /// <summary>The length of the x side of a unit square after the transform.</summary>
    public double ScaleX => Math.Sqrt(A * A + B * B);

    /// <summary>The length of the y side of a unit square after the transform.</summary>
    public double ScaleY => Math.Sqrt(C * C + D * D);

    /// <summary>The direction of the x axis after the transform, in degrees.</summary>
    public double Angle => Math.Atan2(B, A) * 180 / Math.PI;

    /// <summary>Whether a right angle does not stay one.</summary>
    public bool IsSlanted => Math.Abs(A * C + B * D) > 1e-6 * ScaleX * ScaleY;

    public bool IsMirrored => Determinant < 0;

    /// <summary>The transform that applies <paramref name="inner"/> first and then this one.</summary>
    public SvgMatrix Times(SvgMatrix inner) => new(
        A * inner.A + C * inner.B,
        B * inner.A + D * inner.B,
        A * inner.C + C * inner.D,
        B * inner.C + D * inner.D,
        A * inner.E + C * inner.F + E,
        B * inner.E + D * inner.F + F);

    public (double X, double Y) Apply((double X, double Y) point) => (A * point.X + C * point.Y + E, B * point.X + D * point.Y + F);

    /// <summary>Reads a <c>transform</c> attribute. A list with an error counts as far as it could be read.</summary>
    public static SvgMatrix Parse(string? text)
    {
        var result = Identity;
        var rest = text ?? string.Empty;
        Span<double> n = stackalloc double[6];
        while (rest.IndexOf('(') is var open && open > 0 && rest.IndexOf(')', open) is var close && close > open)
        {
            var name = rest[..open].Trim(' ', ',', '\t', '\r', '\n');
            var scanner = new SvgScanner(rest[(open + 1)..close]);
            var count = 0;
            while (count < n.Length && scanner.TryNumber(out n[count]))
            {
                count++;
            }

            SvgMatrix? next = (name, count) switch
            {
                ("matrix", 6) => new(n[0], n[1], n[2], n[3], n[4], n[5]),
                ("translate", 1) => Translate(n[0], 0),
                ("translate", 2) => Translate(n[0], n[1]),
                ("scale", 1) => Scale(n[0], n[0]),
                ("scale", 2) => Scale(n[0], n[1]),
                ("rotate", 1) => Rotate(n[0]),
                ("rotate", 3) => Translate(n[1], n[2]).Times(Rotate(n[0])).Times(Translate(-n[1], -n[2])),
                ("skewX", 1) => new(1, 0, Math.Tan(n[0] * Math.PI / 180), 1, 0, 0),
                ("skewY", 1) => new(1, Math.Tan(n[0] * Math.PI / 180), 0, 1, 0, 0),
                _ => null,
            };
            if (next is not { } matrix)
            {
                break;
            }

            result = result.Times(matrix);
            rest = rest[(close + 1)..];
        }

        return result;
    }
}
