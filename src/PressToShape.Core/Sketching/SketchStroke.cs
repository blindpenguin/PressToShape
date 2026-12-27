using System;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>
/// One stroke on a <see cref="SketchSession"/>: <see cref="Begin"/> where the pen or pointer goes down, <see cref="MoveTo"/> for each
/// sample and <see cref="End"/> where it lifts. Positions are in document units. The corners between samples are smoothed. A pressure
/// runs from 0 to 1; without one, a medium pressure is taken.
/// </summary>
public abstract class SketchStroke : IDisposable
{
    private const int Pieces = 4;
    private const float MediumPressure = 0.5f;

    private readonly SketchSession _session;
    private SKPoint _last;
    private SKPoint _lastMiddle;
    private float _lastWidth;
    private bool _down;

    private protected SketchStroke(SketchSession session, double size)
    {
        ArgumentNullException.ThrowIfNull(session);

        _session = session;
        Size = (float)Guard.FinitePositive(size, nameof(size));
    }

    /// <summary>What the stroke paints with. It is disposed with the stroke.</summary>
    private protected SKPaint Tip { get; } = new() { IsAntialias = true };

    /// <summary>The width of the tip in pixels of the raster.</summary>
    private protected float Size { get; }

    /// <summary>The pressure of the latest sample.</summary>
    private protected float Pressure { get; private set; }

    public void Begin(double x, double y, double? pressure = null)
    {
        _last = _lastMiddle = _session.ToPixel(x, y);
        Pressure = Clamped(pressure);
        _lastWidth = WidthFor(Pressure);
        _down = true;
        Paint(_session, _last, _last, _lastWidth);
    }

    public void MoveTo(double x, double y, double? pressure = null)
    {
        if (!_down)
        {
            return;
        }

        var next = _session.ToPixel(x, y);
        var width = (_lastWidth + WidthFor(Clamped(pressure))) / 2;
        var middle = Between(_last, next, 0.5f);

        // A quadratic curve from middle to middle, painted in short pieces.
        var from = _lastMiddle;
        for (var i = 1; i <= Pieces; i++)
        {
            var t = i / (float)Pieces;
            var to = Between(Between(_lastMiddle, _last, t), Between(_last, middle, t), t);
            Paint(_session, from, to, width);
            from = to;
        }

        (_last, _lastMiddle, _lastWidth) = (next, middle, width);
        Pressure = Clamped(pressure);
    }

    /// <summary>Paints the rest of the line, up to the latest sample.</summary>
    public void End()
    {
        if (_down)
        {
            _down = false;
            Paint(_session, _lastMiddle, _last, _lastWidth);
        }
    }

    public void Dispose()
    {
        Tip.Dispose();
        GC.SuppressFinalize(this);
    }

    private protected virtual float WidthFor(float pressure) => Size;

    private protected abstract void Paint(SketchSession session, SKPoint from, SKPoint to, float width);

    private static float Clamped(double? pressure) =>
        pressure is { } value && double.IsFinite(value) ? (float)Math.Clamp(value, 0, 1) : MediumPressure;

    private static SKPoint Between(SKPoint a, SKPoint b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
}
