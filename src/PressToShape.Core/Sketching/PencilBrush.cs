using System;
using PressToShape.Core.Shapes;
using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>
/// A graphite pencil: dabs at even distances through a grain that is fixed to the page, so going over a place again darkens the same
/// specks. The darkness follows the pressure more than the width does, and not the speed.
/// </summary>
public sealed class PencilBrush : SketchStroke
{
    private const int GrainSize = 256;
    private const int GrainScale = 2;

    private static readonly SKShader Grain = CreateGrain();

    private readonly Color _color;
    private float _untilDab;

    /// <param name="session">What to paint on.</param>
    /// <param name="color">The color of the pencil.</param>
    /// <param name="size">The width of the tip in pixels of the raster.</param>
    public PencilBrush(SketchSession session, Color color, double size)
        : base(session, size)
    {
        _color = color;
        Tip.Shader = Grain;
    }

    private protected override float WidthFor(float pressure) => Size * (0.7f + 0.8f * pressure);

    private protected override void Paint(SketchSession session, SKPoint from, SKPoint to, float width)
    {
        var spacing = Math.Max(1f, width / 5);
        var length = SKPoint.Distance(from, to);
        var at = _untilDab;
        if (at <= length)
        {
            // Dabs overlap about four deep, so each has its share of the darkness the pressure asks for.
            var darkness = 0.12f + 0.83f * Pressure;
            var alpha = (byte)Math.Max(1, _color.A * (1 - MathF.Pow(1 - darkness, 0.25f)));
            Tip.Color = new SKColor(_color.R, _color.G, _color.B, alpha);
        }

        while (at <= length)
        {
            var t = length == 0 ? 0 : at / length;
            var center = new SKPoint(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t);
            var bounds = new SKRect(center.X, center.Y, center.X, center.Y);
            bounds.Inflate(width / 2 + 1, width / 2 + 1);
            session.Draw(bounds, create: true, canvas => canvas.DrawCircle(center, width / 2, Tip));
            at += spacing;
        }

        _untilDab = at - length;
    }

    private static SKShader CreateGrain()
    {
        var random = new Random(7);
        var bitmap = new SKBitmap(new SKImageInfo(GrainSize, GrainSize, SKColorType.Alpha8, SKAlphaType.Premul));
        for (var x = 0; x < GrainSize; x++)
        {
            for (var y = 0; y < GrainSize; y++)
            {
                var value = random.NextDouble();
                bitmap.SetPixel(x, y, new SKColor(0, 0, 0, (byte)(30 + 225 * value * value)));
            }
        }

        return SKShader.CreateBitmap(bitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat, SKMatrix.CreateScale(GrainScale, GrainScale));
    }
}
