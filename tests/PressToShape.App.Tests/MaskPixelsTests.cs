using PressToShape.App.Controls;
using PressToShape.Core.Masking;
using Xunit;

namespace PressToShape.App.Tests;

public class MaskPixelsTests
{
    // A half transparent red pixel, premultiplied, in BGRA order.
    private static byte[] HalfRed() => [0, 0, 128, 128];

    [Theory]
    [InlineData(MaskType.Clipping, false, false, 128)]
    [InlineData(MaskType.Clipping, true, false, 127)]
    [InlineData(MaskType.Opacity, false, false, 27)]
    [InlineData(MaskType.Opacity, true, false, 228)]
    [InlineData(MaskType.Opacity, false, true, 9)]
    public void ToAlpha_Pixel_GivesWhiteWithAlpha(MaskType type, bool invert, bool isRgba, int expected)
    {
        var pixels = HalfRed();

        MaskPixels.ToAlpha(pixels, type, invert, isRgba);

        var alpha = (byte)expected;
        Assert.Equal([alpha, alpha, alpha, alpha], pixels);
    }
}
