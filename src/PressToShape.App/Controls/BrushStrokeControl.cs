using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using PressToShape.App.Workspace;
using PressToShape.Core.Brush;
using PressToShape.Core.Mirroring;

namespace PressToShape.App.Controls;

/// <summary>
/// The brush stroke being drawn, the ring at the pointer of the Brush and the ends it can carry on, above the drawing. Only this control redraws while the pen
/// moves. The finished pieces of a stroke are turned into geometry once.
/// </summary>
internal sealed class BrushStrokeControl : Control
{
    public static readonly StyledProperty<BrushStrokeState?> StrokeProperty =
        AvaloniaProperty.Register<BrushStrokeControl, BrushStrokeState?>(nameof(Stroke));

    public static readonly StyledProperty<double> ZoomPercentProperty =
        AvaloniaProperty.Register<BrushStrokeControl, double>(nameof(ZoomPercent), 100);

    public static readonly StyledProperty<double> OriginXProperty =
        AvaloniaProperty.Register<BrushStrokeControl, double>(nameof(OriginX));

    public static readonly StyledProperty<double> OriginYProperty =
        AvaloniaProperty.Register<BrushStrokeControl, double>(nameof(OriginY));

    public static readonly StyledProperty<ScreenBrushRing?> RingProperty =
        AvaloniaProperty.Register<BrushStrokeControl, ScreenBrushRing?>(nameof(Ring));

    public static readonly StyledProperty<CutTrail?> TrailProperty =
        AvaloniaProperty.Register<BrushStrokeControl, CutTrail?>(nameof(Trail));

    public static readonly StyledProperty<IBrush?> EraserTrailBrushProperty =
        AvaloniaProperty.Register<BrushStrokeControl, IBrush?>(nameof(EraserTrailBrush));

    public static readonly StyledProperty<IBrush?> RingBrushProperty =
        AvaloniaProperty.Register<BrushStrokeControl, IBrush?>(nameof(RingBrush));

    public static readonly StyledProperty<IBrush?> RingHaloBrushProperty =
        AvaloniaProperty.Register<BrushStrokeControl, IBrush?>(nameof(RingHaloBrush));

    public static readonly StyledProperty<ScreenBrushEnds?> EndsProperty =
        AvaloniaProperty.Register<BrushStrokeControl, ScreenBrushEnds?>(nameof(Ends));

    public static readonly StyledProperty<IBrush?> EndBrushProperty =
        AvaloniaProperty.Register<BrushStrokeControl, IBrush?>(nameof(EndBrush));

    public static readonly StyledProperty<IBrush?> EndFillBrushProperty =
        AvaloniaProperty.Register<BrushStrokeControl, IBrush?>(nameof(EndFillBrush));

    public static readonly StyledProperty<double> EndSizeProperty =
        AvaloniaProperty.Register<BrushStrokeControl, double>(nameof(EndSize));

    // The ring keeps this width at every zoom.
    private const double RingThickness = 1;

    private const double NearGrowth = 1.5;

    // The geometry of the finished pieces, for the stroke and the drawing mode it was made for.
    private readonly List<StreamGeometry> _frozen = [];
    private IReadOnlyList<BrushPreviewPiece>? _frozenSource;
    private bool _frozenAsRibbon;

    static BrushStrokeControl()
    {
        AffectsRender<BrushStrokeControl>(
            StrokeProperty, ZoomPercentProperty, OriginXProperty, OriginYProperty, RingProperty, RingBrushProperty, RingHaloBrushProperty,
            EndsProperty, EndBrushProperty, EndFillBrushProperty, EndSizeProperty, TrailProperty, EraserTrailBrushProperty);
    }

    public BrushStrokeControl()
    {
        IsHitTestVisible = false;
    }

    public BrushStrokeState? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public double ZoomPercent
    {
        get => GetValue(ZoomPercentProperty);
        set => SetValue(ZoomPercentProperty, value);
    }

    public double OriginX
    {
        get => GetValue(OriginXProperty);
        set => SetValue(OriginXProperty, value);
    }

    public double OriginY
    {
        get => GetValue(OriginYProperty);
        set => SetValue(OriginYProperty, value);
    }

    public ScreenBrushRing? Ring
    {
        get => GetValue(RingProperty);
        set => SetValue(RingProperty, value);
    }

    /// <summary>The trail of the eraser or knife.</summary>
    public CutTrail? Trail
    {
        get => GetValue(TrailProperty);
        set => SetValue(TrailProperty, value);
    }

    /// <summary>What the eraser is about to remove.</summary>
    public IBrush? EraserTrailBrush
    {
        get => GetValue(EraserTrailBrushProperty);
        set => SetValue(EraserTrailBrushProperty, value);
    }

    public IBrush? RingBrush
    {
        get => GetValue(RingBrushProperty);
        set => SetValue(RingBrushProperty, value);
    }

    /// <summary>The light line around the dark one, so the ring shows on every color.</summary>
    public IBrush? RingHaloBrush
    {
        get => GetValue(RingHaloBrushProperty);
        set => SetValue(RingHaloBrushProperty, value);
    }

    public ScreenBrushEnds? Ends
    {
        get => GetValue(EndsProperty);
        set => SetValue(EndsProperty, value);
    }

    /// <summary>The outline of an end mark, and the fill of the one a press would carry on.</summary>
    public IBrush? EndBrush
    {
        get => GetValue(EndBrushProperty);
        set => SetValue(EndBrushProperty, value);
    }

    public IBrush? EndFillBrush
    {
        get => GetValue(EndFillBrushProperty);
        set => SetValue(EndFillBrushProperty, value);
    }

    public double EndSize
    {
        get => GetValue(EndSizeProperty);
        set => SetValue(EndSizeProperty, value);
    }

    /// <summary>How many finished pieces have their geometry.</summary>
    internal int CachedPieces => _frozen.Count;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StrokeProperty && Stroke is null)
        {
            _frozen.Clear();
            _frozenSource = null;
        }
    }

    public override void Render(DrawingContext context)
    {
        DrawStroke(context);
        DrawTrail(context);
        DrawEnds(context);
        DrawRing(context);
    }

    private void DrawStroke(DrawingContext context)
    {
        if (Stroke is not { } stroke || stroke.Appearance.Stroke is not { } paint)
        {
            return;
        }

        // A width anywhere makes the whole line an area, so it looks alike from end to end.
        var ribbon = stroke.End.Widths is not null || stroke.Frozen.Any(piece => piece.Widths is not null);
        if (!ReferenceEquals(_frozenSource, stroke.Frozen) || _frozenAsRibbon != ribbon)
        {
            _frozen.Clear();
            _frozenSource = stroke.Frozen;
            _frozenAsRibbon = ribbon;
        }

        for (var i = _frozen.Count; i < stroke.Frozen.Count; i++)
        {
            _frozen.Add(Geometry(stroke.Frozen[i], stroke, ribbon));
        }

        // One geometry, so a see-through stroke is not darker where its pieces overlap and a gradient spans the whole line.
        var group = new GeometryGroup { FillRule = FillRule.NonZero };
        group.Children.AddRange(_frozen);
        if (stroke.End.Points.Count > 0)
        {
            group.Children.Add(Geometry(stroke.End, stroke, ribbon));
        }

        if (group.Children.Count == 0)
        {
            return;
        }

        var appearance = stroke.Appearance;
        var scale = ZoomPercent / 100;
        using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(OriginX, OriginY)))
        using (context.PushOpacity(appearance.Opacity))
        {
            var brush = PaintBrushes.Create(paint, group.Bounds);
            if (ribbon)
            {
                context.DrawGeometry(brush, null, group);
            }
            else
            {
                var pen = DocumentCanvasControl.DocumentPen(brush, appearance.StrokeWidth, appearance.Dash, appearance.StrokeCap, appearance.StrokeJoin);
                context.DrawGeometry(null, pen, group);
            }
        }
    }

    // One figure for the piece and one for each of its reflections.
    private static StreamGeometry Geometry(BrushPreviewPiece piece, BrushStrokeState stroke, bool ribbon)
    {
        var outline = ribbon ? BrushRibbon.Outline(piece.Points, piece.Widths, stroke.Appearance.StrokeWidth) : piece.Points;
        var geometry = new StreamGeometry();
        using var path = geometry.Open();
        path.SetFillRule(FillRule.NonZero);
        foreach (var (points, mirrored) in Copies(outline, stroke.Axes))
        {
            // A mirrored polygon runs the other way round, which would cut a hole where it covers another one.
            var count = points.Count;
            Point At(int i) => mirrored && ribbon ? new Point(points[count - 1 - i].X, points[count - 1 - i].Y) : new Point(points[i].X, points[i].Y);
            path.BeginFigure(At(0), isFilled: ribbon);
            for (var i = 1; i < count; i++)
            {
                path.LineTo(At(i));
            }

            path.EndFigure(isClosed: ribbon);
        }

        return geometry;
    }

    private static List<(IReadOnlyList<(double X, double Y)> Points, bool Mirrored)> Copies(
        IReadOnlyList<(double X, double Y)> points, IReadOnlyList<MirrorAxis> axes)
    {
        List<(IReadOnlyList<(double X, double Y)> Points, bool Mirrored)> copies = [(points, false)];
        foreach (var axis in axes)
        {
            copies.AddRange(copies.Select(copy =>
                ((IReadOnlyList<(double X, double Y)>)[.. copy.Points.Select(p => axis.Reflect(p.X, p.Y))], !copy.Mirrored)).ToList());
        }

        return copies;
    }

    // The eraser shows the area it covers, the knife a thin line with the colors of the ring, on the strip of its gap if it has one.
    private void DrawTrail(DrawingContext context)
    {
        if (Trail is not { Points.Count: > 0 } trail)
        {
            return;
        }

        var scale = ZoomPercent / 100;
        Point OnScreen((double X, double Y) point) => new(OriginX + (point.X * scale), OriginY + (point.Y * scale));
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(OnScreen(trail.Points[0]), isFilled: false);

            // A tap has one point; the line back to it gives the round tip.
            foreach (var point in trail.Points.Count == 1 ? trail.Points : trail.Points.Skip(1))
            {
                path.LineTo(OnScreen(point));
            }

            path.EndFigure(isClosed: false);
        }

        if (trail.Width > 0)
        {
            var cap = trail.IsStrip ? PenLineCap.Flat : PenLineCap.Round;
            context.DrawGeometry(null, new Pen(EraserTrailBrush, trail.Width * scale, lineCap: cap, lineJoin: PenLineJoin.Round), geometry);
        }

        if ((trail.Width <= 0 || trail.IsStrip) && RingBrush is { } brush && RingHaloBrush is { } halo)
        {
            context.DrawGeometry(null, new Pen(halo, RingThickness * 3), geometry);
            context.DrawGeometry(null, new Pen(brush, RingThickness), geometry);
        }
    }

    private void DrawEnds(DrawingContext context)
    {
        if (Ends is not { } ends || EndBrush is not { } brush || EndFillBrush is not { } fill)
        {
            return;
        }

        var near = ends.Near;
        Draw(ends.Start, near == 0);
        Draw(ends.End, near == 1);

        // A round mark, larger and filled with the outline color when a press there would carry the line on.
        void Draw((double X, double Y) at, bool active)
        {
            var radius = EndSize / 2 * (active ? NearGrowth : 1);
            context.DrawEllipse(active ? brush : fill, new Pen(active ? fill : brush, RingThickness), new Point(at.X, at.Y), radius, radius);
        }
    }

    private void DrawRing(DrawingContext context)
    {
        if (Ring is not { } ring || RingBrush is not { } brush || RingHaloBrush is not { } halo)
        {
            return;
        }

        var center = new Point(ring.X, ring.Y);
        var radius = ring.Diameter / 2;
        context.DrawEllipse(null, new Pen(halo, RingThickness), center, radius + RingThickness, radius + RingThickness);
        context.DrawEllipse(null, new Pen(brush, RingThickness), center, radius, radius);
    }
}
