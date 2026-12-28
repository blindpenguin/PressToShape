using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using PressToShape.App.Controls;
using PressToShape.App.Workspace;

namespace PressToShape.App.Views.Tablet;

/// <summary>
/// The favorite tools over the left side of the tablet canvas. The code-behind fades the buttons that a press or drag on the canvas comes
/// near: only the view knows where they are.
/// </summary>
public partial class FavoriteToolsView : UserControl
{
    private const string Faded = "faded";

    public FavoriteToolsView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Fades each button that is at most one button width away from <paramref name="position"/>, given in the coordinates of
    /// <paramref name="area"/>, and shows all others. Without a position all buttons show.
    /// </summary>
    internal void FadeNear((double X, double Y)? position, Visual area)
    {
        foreach (var button in this.GetVisualDescendants().OfType<ToolToggleButton>())
        {
            var near = position is { } at
                && button.TranslatePoint(default, area) is { } origin
                && Proximity.IsWithin(at.X, at.Y, origin.X, origin.Y, button.Bounds.Width, button.Bounds.Height, button.Bounds.Width);
            button.Classes.Set(Faded, near);
        }
    }
}
