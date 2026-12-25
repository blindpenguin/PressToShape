using System.Linq;
using Avalonia;
using Avalonia.Media;
using PressToShape.App.Workspace;

namespace PressToShape.App.Controls;

/// <summary>The filled brush stroke being drawn, and the ring at the pointer of the Brush.</summary>
internal sealed partial class DocumentCanvasControl
{
    public static readonly StyledProperty<ScreenBrushStroke?> BrushStrokeProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, ScreenBrushStroke?>(nameof(BrushStroke));

    public static readonly StyledProperty<ScreenBrushRing?> BrushRingProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, ScreenBrushRing?>(nameof(BrushRing));

    public static readonly StyledProperty<IBrush?> BrushCursorBrushProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, IBrush?>(nameof(BrushCursorBrush));

    public static readonly StyledProperty<IBrush?> BrushCursorHaloBrushProperty =
        AvaloniaProperty.Register<DocumentCanvasControl, IBrush?>(nameof(BrushCursorHaloBrush));

    public ScreenBrushStroke? BrushStroke
    {
        get => GetValue(BrushStrokeProperty);
        set => SetValue(BrushStrokeProperty, value);
    }

    public ScreenBrushRing? BrushRing
    {
        get => GetValue(BrushRingProperty);
        set => SetValue(BrushRingProperty, value);
    }

    public IBrush? BrushCursorBrush
    {
        get => GetValue(BrushCursorBrushProperty);
        set => SetValue(BrushCursorBrushProperty, value);
    }

    /// <summary>The light line around the dark one, so the ring shows on every color.</summary>
    public IBrush? BrushCursorHaloBrush
    {
        get => GetValue(BrushCursorHaloBrushProperty);
        set => SetValue(BrushCursorHaloBrushProperty, value);
    }

    private void DrawBrushStroke(DrawingContext context)
    {
        if (BrushStroke is not { Pieces.Count: > 0 } stroke)
        {
            return;
        }

        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.SetFillRule(FillRule.NonZero);
            foreach (var piece in stroke.Pieces)
            {
                path.BeginFigure(new Point(piece[0].X, piece[0].Y), isFilled: true);
                foreach (var point in piece.Skip(1))
                {
                    path.LineTo(new Point(point.X, point.Y));
                }

                path.EndFigure(isClosed: true);
            }
        }

        using (context.PushOpacity(stroke.Opacity))
        {
            context.DrawGeometry(PaintBrushes.Create(stroke.Fill, geometry.Bounds), null, geometry);
        }
    }

    private void DrawBrushRing(DrawingContext context)
    {
        if (BrushRing is not { } ring || BrushCursorBrush is not { } brush || BrushCursorHaloBrush is not { } halo)
        {
            return;
        }

        var center = new Point(ring.X, ring.Y);
        var radius = ring.Diameter / 2;
        context.DrawEllipse(null, new Pen(halo, OutlineThickness), center, radius + OutlineThickness, radius + OutlineThickness);
        context.DrawEllipse(null, new Pen(brush, OutlineThickness), center, radius, radius);
    }
}
