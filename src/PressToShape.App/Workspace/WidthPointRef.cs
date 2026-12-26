using System;

namespace PressToShape.App.Workspace;

/// <summary>One width point of a path: the shape, the sub-path and the index of the point on it.</summary>
internal readonly record struct WidthPointRef(Guid ShapeId, int SubPath, int Index);
