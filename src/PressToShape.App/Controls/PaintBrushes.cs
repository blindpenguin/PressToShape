using System;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;
using CoreColor = PressToShape.Core.Shapes.Color;

namespace PressToShape.App.Controls;

/// <summary>The brush for a paint on a shape whose box is given in the coordinates that are drawn in.</summary>
internal static class PaintBrushes
{
    /// <summary>The brush, or <c>null</c> for no paint.</summary>
    /// <param name="paint">The fill or stroke of the shape.</param>
    /// <param name="box">The box of the shape before its rotation.</param>
    /// <param name="origin">Where the drawing has its zero point, for a drawing call that moves it, such as a line of text.</param>
    public static IImmutableBrush? Create(Paint? paint, Rect box, Point origin = default)
    {
        var bounds = new Bounds(box.X, box.Y, box.Width, box.Height);
        switch (paint)
        {
            case null:
                return null;
            case LinearGradientPaint linear:
                var line = GradientGeometry.Resolve(linear, bounds);

                // A line without length paints its last color, as SVG does.
                if (line.StartX == line.EndX && line.StartY == line.EndY)
                {
                    return Solid(linear.Stops[^1].Color);
                }

                return new ImmutableLinearGradientBrush(
                    Stops(linear),
                    startPoint: At(line.StartX - origin.X, line.StartY - origin.Y),
                    endPoint: At(line.EndX - origin.X, line.EndY - origin.Y));
            case RadialGradientPaint radial:
                var ellipse = GradientGeometry.Resolve(radial, bounds);
                if (ellipse.XX * ellipse.YY - ellipse.YX * ellipse.XY == 0)
                {
                    return Solid(radial.Stops[^1].Color);
                }

                // The unit circle, mapped to the ellipse.
                var matrix = new Matrix(ellipse.XX, ellipse.XY, ellipse.YX, ellipse.YY, ellipse.CenterX - origin.X, ellipse.CenterY - origin.Y);
                return new ImmutableRadialGradientBrush(
                    Stops(radial),
                    transform: new ImmutableTransform(matrix),
                    transformOrigin: At(0, 0),
                    center: At(0, 0),
                    gradientOrigin: At(ellipse.FocalX, ellipse.FocalY),
                    radiusX: new RelativeScalar(1, RelativeUnit.Absolute),
                    radiusY: new RelativeScalar(1, RelativeUnit.Absolute));
            default:
                return Solid(paint.FlatColor);
        }
    }

    /// <summary>A brush for a swatch of any size: a gradient relative to the area that is painted, without the turn of a radial one.</summary>
    public static IImmutableBrush? CreateSwatch(Paint? paint)
    {
        switch (paint)
        {
            case null:
                return null;
            case LinearGradientPaint linear:
                return new ImmutableLinearGradientBrush(
                    Stops(linear),
                    startPoint: new RelativePoint(linear.Start.X, linear.Start.Y, RelativeUnit.Relative),
                    endPoint: new RelativePoint(linear.End.X, linear.End.Y, RelativeUnit.Relative));
            case RadialGradientPaint radial:
                var center = new RelativePoint(radial.Center.X, radial.Center.Y, RelativeUnit.Relative);
                return new ImmutableRadialGradientBrush(
                    Stops(radial),
                    center: center,
                    gradientOrigin: center,
                    radiusX: new RelativeScalar(Math.Max(0.01, Math.Abs(radial.AxisX.X) + Math.Abs(radial.AxisY.X)), RelativeUnit.Relative),
                    radiusY: new RelativeScalar(Math.Max(0.01, Math.Abs(radial.AxisX.Y) + Math.Abs(radial.AxisY.Y)), RelativeUnit.Relative));
            default:
                return Solid(paint.FlatColor);
        }
    }

    private static ImmutableSolidColorBrush Solid(CoreColor color) => new(DocumentCanvasControl.ToAvalonia(color));

    private static ImmutableGradientStop[] Stops(GradientPaint paint) =>
        [.. paint.Stops.Select(stop => new ImmutableGradientStop(stop.Position, DocumentCanvasControl.ToAvalonia(stop.Color)))];

    private static RelativePoint At(double x, double y) => new(x, y, RelativeUnit.Absolute);
}
