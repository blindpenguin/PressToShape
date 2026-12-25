namespace PressToShape.App.Workspace;

/// <summary>
/// The layout the canvas handles are placed for. It follows the app's layout and not the input type: handles are drawn before anything
/// presses them, and what is drawn is what can be grabbed.
/// </summary>
internal enum HandleLayout
{
    Desktop,

    /// <summary>The tablet layout: handles leave the middle of a shape free and stay apart by the size of a finger.</summary>
    Touch,
}
