using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

internal sealed partial class CanvasAreaViewModel
{
    // A mouse or pen press that the guard took: its moves and its release mean nothing to the tool.
    private bool _pressClaimed;

    // The same for a finger. The guard acts only when it lifts, because a second finger makes the press the start of a gesture.
    private bool _touchClaimed;

    /// <summary>May use up a press before the tool gets it. Without one every press reaches the tool.</summary>
    public ICanvasPressGuard? PressGuard { get; set; }

    /// <summary>
    /// Whether a press now would be used up by <see cref="PressGuard"/>. The view asks before it takes the focus: taking it ends the typing of a
    /// text, which changes the drawing. A pick from the canvas is never claimed.
    /// </summary>
    public bool ClaimsPress => _state.ColorPick == ColorPickTarget.None && PressGuard?.Claims(_state.ActiveTool) == true;
}
