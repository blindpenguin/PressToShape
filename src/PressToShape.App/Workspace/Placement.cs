using System;
using PressToShape.Core.History;
using PressToShape.Core.Shapes;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>
/// A picture that floats over a sketch layer until it is placed. The document is not changed while it floats, so saving keeps every
/// pixel.
/// </summary>
/// <param name="LayerId">The sketch layer it goes into.</param>
/// <param name="Original">The pixels of the layer in the document.</param>
/// <param name="Rest">The pixels without the floating ones.</param>
/// <param name="Floating">Where the picture floats now.</param>
/// <param name="Start">Where it was when it started to float. Placing it there changes nothing, if it was cut from the layer.</param>
/// <param name="Step">The history step of placing it.</param>
internal sealed record Placement(Guid LayerId, SketchRaster Original, SketchRaster Rest, FloatingSketch Floating, FloatingSketch Start, HistoryStepType Step)
{
    /// <summary>The reference picture that is placed, instead of pixels. The floating picture only carries its box then.</summary>
    public ImageShape? Reference { get; init; }
}
