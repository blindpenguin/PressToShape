using System;
using System.Collections.Generic;
using System.Linq;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Workspace;

/// <summary>Where the floating bar of a generator goes. Pure functions, screen pixels.</summary>
internal static class GeneratorBarPlacement
{
    // The distance to the canvas edge.
    private const double Edge = 8;

    // How far the bar keeps from the box: below it lies the count stepper, above it the rotate handle.
    private const double BelowStepper = 62;
    private const double AboveBox = 44;

    // Half the size of a stepper, large enough for the touch buttons of the tablet.
    private const double StepperAlong = 80;
    private const double StepperAcross = 30;

    /// <summary>
    /// The top left corner of a bar of the given size: below the generator, else above it, else at the bottom edge. It stays inside the
    /// canvas and clear of the count steppers.
    /// </summary>
    public static (double X, double Y) Of(
        GroupShape generator, double zoomPercent, double originX, double originY, double viewportWidth, double viewportHeight, double width, double height)
    {
        ArgumentNullException.ThrowIfNull(generator);

        var steppers = CountSteppers.Of(generator, zoomPercent, originX, originY);
        var scale = zoomPercent / 100;
        var (sin, cos) = PointMath.SinCos(generator.Rotation);
        var halfHeight = Math.Max((Math.Abs(generator.Width * sin) + Math.Abs(generator.Height * cos)) / 2 * scale, CountSteppers.SmallestHalfBox);
        var centerX = CanvasMapping.ToScreen(generator.CenterX, originX, zoomPercent);
        var centerY = CanvasMapping.ToScreen(generator.CenterY, originY, zoomPercent);

        var right = Math.Max(viewportWidth - width - Edge, Edge);
        var bottom = Math.Max(viewportHeight - height - Edge, Edge);
        var x = Math.Clamp(centerX - width / 2, Edge, right);

        foreach (var y in new[] { centerY + halfHeight + BelowStepper, centerY - halfHeight - AboveBox - height })
        {
            if (y >= Edge && y <= bottom && !Covers(steppers, x, y, width, height))
            {
                return (x, y);
            }
        }

        // At the bottom edge, moved aside if a stepper is there, and at the top edge if there is no way past it.
        if (!Covers(steppers, x, bottom, width, height))
        {
            return (x, bottom);
        }

        var near = steppers.Where(s => Covers([s], Edge, bottom, viewportWidth, height)).ToList();
        foreach (var aside in new[] { near.Min(s => s.X - HalfWidth(s)) - width - 1, near.Max(s => s.X + HalfWidth(s)) + 1 })
        {
            if (aside >= Edge && aside <= right && !Covers(steppers, aside, bottom, width, height))
            {
                return (aside, bottom);
            }
        }

        return (x, Edge);
    }

    private static double HalfWidth(CountStepper stepper) => stepper.Type == CountType.Rows ? StepperAcross : StepperAlong;

    private static double HalfHeight(CountStepper stepper) => stepper.Type == CountType.Rows ? StepperAlong : StepperAcross;

    private static bool Covers(IReadOnlyList<CountStepper> steppers, double x, double y, double width, double height) =>
        steppers.Any(s => x < s.X + HalfWidth(s) && x + width > s.X - HalfWidth(s) && y < s.Y + HalfHeight(s) && y + height > s.Y - HalfHeight(s));
}
