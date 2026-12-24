using System;

namespace PressToShape.App.Workspace;

/// <summary>
/// How wide the two side panels of the desktop layout are shown. The canvas keeps at least <see cref="MinimumCanvas"/>: the missing space is taken
/// from both panels equally, but neither goes below <see cref="Minimum"/>. When even that is not enough, the canvas takes what is left.
/// </summary>
internal static class PanelWidths
{
    /// <summary>The narrowest a side panel can be.</summary>
    public const double Minimum = 280;

    /// <summary>The widest a side panel can be.</summary>
    public const double Maximum = 520;

    /// <summary>The width of the right panel until the user moves its splitter.</summary>
    public const double DefaultInspector = 330;

    /// <summary>The width the canvas keeps while the panels can still give way.</summary>
    public const double MinimumCanvas = 300;

    /// <param name="available">The width shared by the panels and the canvas, without the tool column and the splitters.</param>
    /// <param name="leftWanted">The wanted width of the left panel.</param>
    /// <param name="rightWanted">The wanted width of the right panel.</param>
    /// <param name="showLeft">Whether the left panel is shown. A hidden panel has no width.</param>
    public static (double Left, double Right) Fit(double available, double leftWanted, double rightWanted, bool showLeft)
    {
        var right = Math.Clamp(rightWanted, Minimum, Maximum);
        var left = showLeft ? Math.Clamp(leftWanted, Minimum, Maximum) : 0;
        var missing = left + right + MinimumCanvas - available;
        if (missing <= 0)
        {
            return (left, right);
        }

        if (!showLeft)
        {
            return (0, Math.Max(Minimum, right - missing));
        }

        // Half from each. What one panel cannot give, the other one gives.
        var fromLeft = Math.Min(missing / 2, left - Minimum);
        var fromRight = Math.Min(missing - fromLeft, right - Minimum);
        fromLeft = Math.Min(missing - fromRight, left - Minimum);
        return (left - fromLeft, right - fromRight);
    }
}
