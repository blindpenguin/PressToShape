using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Controls;

/// <summary>
/// Pictures a stroke cap as the end of a thick line, or a stroke join as its corner. Without a value it shows a dash, for shapes that
/// differ. All measures are parts of the control's size.
/// </summary>
internal sealed class StrokeStyleIcon : Control
{
    public static readonly StyledProperty<object?> ValueProperty = AvaloniaProperty.Register<StrokeStyleIcon, object?>(nameof(Value));

    public static readonly StyledProperty<IBrush?> ForegroundProperty = AvaloniaProperty.Register<StrokeStyleIcon, IBrush?>(nameof(Foreground));

    public static readonly StyledProperty<IBrush?> GuideProperty = AvaloniaProperty.Register<StrokeStyleIcon, IBrush?>(nameof(Guide));

    static StrokeStyleIcon() => AffectsRender<StrokeStyleIcon>(ValueProperty, ForegroundProperty, GuideProperty);

    /// <summary>A <see cref="StrokeCapType"/>, a <see cref="StrokeJoinType"/> or <c>null</c>.</summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>The color of the line through the middle, which shows where the drawn path runs and ends.</summary>
    public IBrush? Guide
    {
        get => GetValue(GuideProperty);
        set => SetValue(GuideProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var size = Bounds.Width;
        switch (Value)
        {
            case StrokeCapType cap:
                Stroke(context, size * 0.55, cap switch
                {
                    StrokeCapType.Round => PenLineCap.Round,
                    StrokeCapType.Square => PenLineCap.Square,
                    _ => PenLineCap.Flat,
                }, PenLineJoin.Miter, new Point(0, size * 0.5), new Point(size * 0.65, size * 0.5));
                break;
            case StrokeJoinType join:
                Stroke(context, size * 0.45, PenLineCap.Flat, join switch
                {
                    StrokeJoinType.Round => PenLineJoin.Round,
                    StrokeJoinType.Bevel => PenLineJoin.Bevel,
                    _ => PenLineJoin.Miter,
                }, new Point(size * 0.25, size), new Point(size * 0.25, size * 0.25), new Point(size, size * 0.25));
                break;
            default:
                context.DrawLine(new Pen(Foreground, size * 0.12), new Point(size * 0.25, size * 0.5), new Point(size * 0.75, size * 0.5));
                break;
        }
    }

    private void Stroke(DrawingContext context, double thickness, PenLineCap cap, PenLineJoin join, params Point[] points)
    {
        var geometry = new StreamGeometry();
        using (var figure = geometry.Open())
        {
            figure.BeginFigure(points[0], isFilled: false);
            for (var i = 1; i < points.Length; i++)
            {
                figure.LineTo(points[i]);
            }

            figure.EndFigure(isClosed: false);
        }

        context.DrawGeometry(null, new Pen(Foreground, thickness, lineCap: cap, lineJoin: join), geometry);
        context.DrawGeometry(null, new Pen(Guide, 1), geometry);
    }
}
