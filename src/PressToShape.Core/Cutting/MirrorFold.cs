using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Mirroring;

namespace PressToShape.Core.Cutting;

/// <summary>Turns a tool into the one for the sources of a mirror.</summary>
internal static class MirrorFold
{
    /// <summary>
    /// The tool together with its reflections, so what is dragged over a copy cuts the source at the reflected place. With joined halves
    /// the hidden half of a source changes like the shown one, which keeps a knife across the whole shape splitting it.
    /// </summary>
    public static CutTool Apply(CutTool tool, MirrorSettings settings)
    {
        var lines = tool.Lines.ToList();
        for (var index = 0; index < (settings.SecondAxis ? 2 : 1); index++)
        {
            var axis = MirrorAxis.Of(settings, index);
            lines.AddRange(lines.Select(line => (IReadOnlyList<(double X, double Y)>)[.. line.Select(point => axis.Reflect(point.X, point.Y))]).ToList());
        }

        return tool.With(lines);
    }
}
