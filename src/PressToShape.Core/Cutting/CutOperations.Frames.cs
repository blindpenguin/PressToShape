using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Cutting;

// With a gap, a closed outline without a fill is cut like an area, so each side of the gap gets a closed frame.
public static partial class CutOperations
{
    private sealed partial class Run
    {
        // As Lines, for a knife with a gap: the closed sub-paths are cut as areas and only the open ones as lines.
        private IReadOnlyList<IReadOnlyList<DocumentSubPath>>? Framed(PathShape path, CutTool cutter)
        {
            var subPaths = path.ToDocumentSubPaths();
            var closed = subPaths.Where(line => line.IsClosed).ToList();
            var open = subPaths.Where(line => !line.IsClosed).ToList();
            if (closed.Count == 0)
            {
                return Lines(path, cutter);
            }

            PathShape Only(List<DocumentSubPath> lines) => PathShape.Create(lines, path.FillRule) with { Appearance = path.Appearance };

            var frames = AreaCut.Cut(Only(closed), cutter, cancellationToken);
            if (open.Count == 0)
            {
                return frames;
            }

            var lines = Lines(Only(open), cutter);
            if (frames is null && lines is null)
            {
                return null;
            }

            var first = frames ?? [closed];
            var second = lines ?? [open];
            List<DocumentSubPath> kept = [.. first.Take(1).SelectMany(item => item), .. second.Take(1).SelectMany(item => item)];
            return kept.Count == 0 ? [] : [kept, .. first.Skip(1), .. second.Skip(1)];
        }
    }
}
