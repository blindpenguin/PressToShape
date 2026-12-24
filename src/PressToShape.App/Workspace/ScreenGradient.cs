using System.Collections.Generic;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>A handle of the Gradient tool in screen pixels.</summary>
/// <param name="Type">What it changes.</param>
/// <param name="Center">Its middle.</param>
/// <param name="Color">The color of a stop dot, <c>null</c> for the handles of the geometry.</param>
/// <param name="IsSelected">Whether it stands for the selected stop.</param>
internal readonly record struct ScreenGradientHandle(GradientHandleType Type, ScreenPoint Center, Color? Color, bool IsSelected);

/// <summary>The gradient of one shape on the screen: its lines and its handles, in the order they are drawn.</summary>
internal sealed record ScreenGradient(IReadOnlyList<ScreenLine> Lines, IReadOnlyList<ScreenGradientHandle> Handles);
