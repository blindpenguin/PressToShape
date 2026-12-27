using SkiaSharp;

namespace PressToShape.Core.Sketching;

/// <summary>A hard round eraser. It takes everything away, whatever the pressure.</summary>
public sealed class EraserBrush : SketchStroke
{
    /// <param name="session">What to erase from.</param>
    /// <param name="size">The width of the eraser in pixels of the raster.</param>
    public EraserBrush(SketchSession session, double size)
        : base(session, size)
    {
        Tip.StrokeCap = SKStrokeCap.Round;
        Tip.BlendMode = SKBlendMode.Clear;
        Tip.StrokeWidth = Size;
    }

    private protected override void Paint(SketchSession session, SKPoint from, SKPoint to, float width)
    {
        var bounds = new SKRect(from.X, from.Y, from.X, from.Y);
        bounds.Union(new SKRect(to.X, to.Y, to.X, to.Y));
        bounds.Inflate(width / 2 + 1, width / 2 + 1);
        session.Draw(bounds, create: false, canvas =>
        {
            if (from == to)
            {
                Tip.Style = SKPaintStyle.Fill;
                canvas.DrawCircle(from, width / 2, Tip);
            }
            else
            {
                Tip.Style = SKPaintStyle.Stroke;
                canvas.DrawLine(from, to, Tip);
            }
        });
    }
}
