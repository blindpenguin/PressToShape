using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace PressToShape.App.Views.Editor;

/// <summary>
/// Gives the keyboard focus back to the canvas after a panel is done with it, so that the tool keys, the arrow keys, Delete and Escape
/// act on the drawing again. Does nothing where there is no canvas, as in a view shown on its own.
/// </summary>
internal static class CanvasFocus
{
    public static void Restore(Visual from) =>
        TopLevel.GetTopLevel(from)?.GetVisualDescendants().OfType<CanvasAreaView>().FirstOrDefault()?.FocusCanvas();

    /// <summary>
    /// The same after a flyout of <paramref name="button"/> closed. It waits until the flyout has handed the focus back, and leaves the focus
    /// alone if something else has taken it.
    /// </summary>
    public static void RestoreAfterFlyout(Control button) => Dispatcher.UIThread.Post(() =>
    {
        var focused = TopLevel.GetTopLevel(button)?.FocusManager?.GetFocusedElement();
        if (focused is null || ReferenceEquals(focused, button))
        {
            Restore(button);
        }
    });
}
