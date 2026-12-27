using System;
using PressToShape.Core.Sketching;

namespace PressToShape.App.Workspace;

/// <summary>What the canvas shows of a sketch layer in place of the pixels in the document: during a stroke, or while a picture floats.</summary>
internal sealed record SketchPreview(Guid LayerId, SketchRaster Raster, FloatingSketch? Floating = null);
