using System;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Sketching;

/// <summary>What a sketch layer holds instead of shapes. Immutable: change it with <c>with</c>.</summary>
public sealed record SketchContent
{
    private readonly SketchRaster _raster = null!;

    /// <summary>The drawn pixels.</summary>
    public required SketchRaster Raster
    {
        get => _raster;
        init => _raster = value ?? throw new ArgumentNullException(nameof(Raster));
    }

    /// <summary>
    /// A picture to draw over, or null. It is not one of the layer's shapes, so it cannot be hit and is not exported. Its opacity is how
    /// far it is faded.
    /// </summary>
    public ImageShape? Reference { get; init; }
}
