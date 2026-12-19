using System;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Generators;

/// <summary>Which color of the color list of a generator a copy gets.</summary>
internal static class GeneratorColors
{
    /// <summary>The color of a copy, or <c>null</c> if the list is empty.</summary>
    /// <param name="settings">The settings with the list and the mode.</param>
    /// <param name="copy">The number of the copy.</param>
    /// <param name="progress">The place of the copy from first (0) to last (1).</param>
    /// <param name="random">A random number from 0 to below 1 of this copy.</param>
    public static Color? For(GeneratorSettings settings, int copy, double progress, double random)
    {
        var colors = settings.Colors;
        if (colors.IsEmpty)
        {
            return null;
        }

        return settings.ColorMode switch
        {
            ColorModeType.Random => colors[(int)(random * colors.Length)],
            ColorModeType.InOrder => colors[copy % colors.Length],
            _ => Blend(settings, Math.Clamp(progress, 0, 1) * (colors.Length - 1)),
        };
    }

    private static Color Blend(GeneratorSettings settings, double position)
    {
        var colors = settings.Colors;
        var index = Math.Min((int)position, colors.Length - 1);
        var from = colors[index];
        var to = colors[Math.Min(index + 1, colors.Length - 1)];
        var part = position - index;
        return new Color(Mix(from.R, to.R, part), Mix(from.G, to.G, part), Mix(from.B, to.B, part), Mix(from.A, to.A, part));
    }

    private static byte Mix(byte from, byte to, double part) => (byte)Math.Round(from + (to - from) * part);
}
