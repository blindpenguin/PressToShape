using System;
using System.Collections.Generic;
using System.Linq;

namespace PressToShape.App.Workspace;

/// <summary>Decides how many toolbar groups fit. The groups that do not fit are the last ones.</summary>
internal static class ToolbarOverflow
{
    /// <param name="widths">The width of each group, in toolbar order.</param>
    /// <param name="spacing">The space between two neighbors.</param>
    /// <param name="available">The width of the toolbar.</param>
    /// <param name="buttonWidth">The width of the overflow button. It only takes room when not all groups fit.</param>
    /// <returns>How many groups, from the start, stay in the toolbar.</returns>
    public static int CountFitting(IReadOnlyList<double> widths, double spacing, double available, double buttonWidth)
    {
        ArgumentNullException.ThrowIfNull(widths);

        if (widths.Sum() + spacing * Math.Max(0, widths.Count - 1) <= available)
        {
            return widths.Count;
        }

        var used = buttonWidth;
        var count = 0;
        while (count < widths.Count && used + widths[count] + spacing <= available)
        {
            used += widths[count] + spacing;
            count++;
        }

        return count;
    }
}
