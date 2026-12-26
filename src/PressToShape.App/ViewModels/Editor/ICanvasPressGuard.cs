using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>
/// Something that may use up a press on the canvas, so that the active tool does nothing with it, for example a panel that floats over the
/// canvas and closes instead.
/// </summary>
internal interface ICanvasPressGuard
{
    /// <summary>Whether a press with this tool is used up now.</summary>
    bool Claims(Tool tool);

    /// <summary>Acts on a press that was claimed. Called once for each.</summary>
    void Dismiss();
}
