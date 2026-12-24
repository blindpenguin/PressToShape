using System;
using PressToShape.Core.Masking;

namespace PressToShape.App.Controls;

/// <summary>Turns the painted pixels of a mask into the alpha that limits the content. Pure functions.</summary>
internal static class MaskPixels
{
    // The SVG luminance weights 0.2126, 0.7152 and 0.0722 in 65536ths.
    private const int Red = 13933;
    private const int Green = 46871;
    private const int Blue = 4732;

    /// <summary>
    /// Replaces every premultiplied pixel by white with the alpha that the mask gives at that place. A clipping mask keeps the alpha. An
    /// opacity mask uses the luminance of the premultiplied color, which is luminance times alpha as in SVG.
    /// </summary>
    /// <param name="pixels">Four bytes per pixel, BGRA or RGBA, alpha last.</param>
    /// <param name="type">What the mask does.</param>
    /// <param name="invert">Whether the mask works the other way round.</param>
    /// <param name="isRgba">Whether red is the first byte instead of blue.</param>
    public static void ToAlpha(Span<byte> pixels, MaskType type, bool invert, bool isRgba)
    {
        var first = isRgba ? Red : Blue;
        var third = isRgba ? Blue : Red;
        for (var i = 0; i + 3 < pixels.Length; i += 4)
        {
            int alpha = type == MaskType.Clipping
                ? pixels[i + 3]
                : (pixels[i] * first + pixels[i + 1] * Green + pixels[i + 2] * third + 32768) >> 16;
            var result = (byte)(invert ? 255 - alpha : alpha);
            pixels.Slice(i, 4).Fill(result);
        }
    }
}
