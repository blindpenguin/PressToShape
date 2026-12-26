using System.Collections.Generic;
using PressToShape.Core.Brush;
using PressToShape.Core.Mirroring;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>The brush stroke being drawn, as it is shown. A new instance stands for every change.</summary>
/// <param name="Frozen">The finished pieces. The list only grows while the stroke goes on.</param>
/// <param name="End">The rest of the line up to the pen.</param>
/// <param name="Appearance">How the line is painted.</param>
/// <param name="Axes">The axes of the entered mirror, each of which reflects everything before it.</param>
internal sealed class BrushStrokeState(IReadOnlyList<BrushPreviewPiece> Frozen, BrushPreviewPiece End, Appearance Appearance, IReadOnlyList<MirrorAxis> Axes)
{
    public IReadOnlyList<BrushPreviewPiece> Frozen { get; } = Frozen;

    public BrushPreviewPiece End { get; } = End;

    public Appearance Appearance { get; } = Appearance;

    public IReadOnlyList<MirrorAxis> Axes { get; } = Axes;
}
