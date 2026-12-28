using System.Threading.Tasks;
using PressToShape.Core.IO.Svg;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.Core.Tests;

public sealed class SvgImportPaintTests
{
    private const string Black = "<stop offset='0' stop-color='#000'/><stop offset='100%' stop-color='#fff'/>";

    [Fact]
    public async Task Read_NoPaint_IsFilledBlackWithoutStroke()
    {
        var shape = await SvgReads.Single<RectangleShape>("<rect width='1' height='1'/>");

        Assert.Equal(new SolidPaint(new Color(0, 0, 0, 255)), shape.Appearance.Fill);
        Assert.Null(shape.Appearance.Stroke);
    }

    [Fact]
    public async Task Read_StrokeSettings_AreScaledWithTheShape()
    {
        var shape = await SvgReads.Single<PathShape>(
            "<path d='M0 0H9' transform='scale(2)' fill='none' stroke='red' stroke-opacity='0.5' stroke-width='3' " +
            "stroke-linecap='round' stroke-linejoin='bevel' opacity='0.5'/>");

        var look = shape.Appearance;
        Assert.Null(look.Fill);
        Assert.Equal(new SolidPaint(new Color(255, 0, 0, 128)), look.Stroke);
        Assert.Equal((6, StrokeCapType.Round, StrokeJoinType.Bevel, 0.5), (look.StrokeWidth, look.StrokeCap, look.StrokeJoin, look.Opacity));
    }

    [Theory]
    [InlineData("8 4", StrokeDashType.Dashed, 0)]
    [InlineData("6 6", StrokeDashType.Custom, 0)]
    [InlineData("6", StrokeDashType.Custom, 0)]
    [InlineData("6 2 2 2", StrokeDashType.Custom, 1)]
    public async Task Read_Dashes_BecomeOneDashAndGap(string dashes, StrokeDashType type, int notes)
    {
        var result = await SvgReads.Body($"<path d='M0 0H9' stroke='red' stroke-width='2' stroke-dasharray='{dashes}'/>");

        Assert.Equal(type, result.Layers[0].Shapes[0].Appearance.Dash.Type);
        Assert.Equal(notes, result.Count(SvgNoteType.DashPattern));
    }

    [Theory]
    [InlineData("x2='1'", "")]
    [InlineData("x1='10' x2='10' y1='20' y2='60' gradientUnits='userSpaceOnUse'", "")]
    [InlineData("x2='1' y2='1'", "")]
    [InlineData("x2='1' gradientTransform='rotate(30) skewX(20)'", "")]
    [InlineData("x2='1' y2='1'", " transform='rotate(40 40 40)'")]
    public async Task Read_LinearGradient_HasTheSameColorsAsTheFile(string gradient, string transform)
    {
        var shape = await SvgReads.Single<RectangleShape>(
            $"<linearGradient id='g' {gradient}>{Black}</linearGradient><rect x='10' y='20' width='60' height='40' fill='url(#g)'{transform}/>");

        // The color of the file at a point: its place in the units of the gradient, projected on the gradient's line.
        var paint = Assert.IsType<LinearGradientPaint>(shape.Appearance.Fill);
        var toDocument = SvgMatrix.Parse(transform.Length > 0 ? "rotate(40 40 40)" : null);
        if (!gradient.Contains("userSpaceOnUse", System.StringComparison.Ordinal))
        {
            toDocument = toDocument.Times(SvgMatrix.Translate(10, 20)).Times(SvgMatrix.Scale(60, 40));
        }

        toDocument = toDocument.Times(SvgMatrix.Parse(gradient.Contains("skewX", System.StringComparison.Ordinal) ? "rotate(30) skewX(20)" : null));
        var (from, to) = gradient.Contains("userSpaceOnUse", System.StringComparison.Ordinal)
            ? ((10.0, 20.0), (10.0, 60.0))
            : ((0.0, 0.0), (1.0, gradient.Contains("y2='1'", System.StringComparison.Ordinal) ? 1.0 : 0.0));
        foreach (var share in new[] { 0.2, 0.5, 0.8 })
        {
            // A point of the band at this share, off the line itself.
            var onLine = (from.Item1 + (to.Item1 - from.Item1) * share, from.Item2 + (to.Item2 - from.Item2) * share);
            var aside = (onLine.Item1 - (to.Item2 - from.Item2) * 0.3, onLine.Item2 + (to.Item1 - from.Item1) * 0.3);
            var (x, y) = toDocument.Apply(aside);

            var color = GradientGeometry.ColorAt(paint, shape.Bounds, shape.Rotation, x, y);

            Assert.InRange(color.R, share * 255 - 2, share * 255 + 2);
        }
    }

    [Fact]
    public async Task Read_RadialGradient_FromAReference_KeepsCenterAxesAndFocus()
    {
        var shape = await SvgReads.Single<RectangleShape>(
            $"<radialGradient id='base'>{Black}</radialGradient><radialGradient id='g' href='#base' fx='0.75'/>" +
            "<rect width='40' height='20' fill='url(#g)'/>");

        var paint = Assert.IsType<RadialGradientPaint>(shape.Appearance.Fill);
        Assert.Equal((0.5, 0.5, 0.5, 0.5, 0.5), (paint.Center.X, paint.Center.Y, paint.AxisX.X, paint.AxisY.Y, paint.Focal.X));
    }

    [Fact]
    public async Task Read_WhatAPaintCannotBe_IsNotedOrFallsBack()
    {
        var result = await SvgReads.Body(
            $"<linearGradient id='g' spreadMethod='repeat'>{Black}</linearGradient><linearGradient id='one'><stop stop-color='red'/></linearGradient>" +
            "<pattern id='p'/><rect width='1' height='1' fill='url(#g)'/><rect width='1' height='1' fill='url(#one)'/>" +
            "<rect width='1' height='1' fill='url(#p) blue'/>");

        var shapes = result.Layers[0].Shapes;
        Assert.Equal(new SolidPaint(new Color(255, 0, 0, 255)), shapes[1].Appearance.Fill);
        Assert.Equal(new SolidPaint(new Color(0, 0, 255, 255)), shapes[2].Appearance.Fill);
        Assert.Equal((1, 1), (result.Count(SvgNoteType.GradientSpread), result.Count(SvgNoteType.Pattern)));
    }
}
