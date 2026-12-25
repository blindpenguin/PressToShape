using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Avalonia;

namespace PressToShape.App.Workspace;

/// <summary>One connected screen.</summary>
/// <param name="WorkingArea">The part of the screen windows can use, in screen pixels.</param>
/// <param name="Scaling">Screen pixels per window unit.</param>
/// <param name="IsPrimary">Whether this is the main screen.</param>
internal sealed record ScreenArea(PixelRect WorkingArea, double Scaling, bool IsPrimary);

/// <summary>
/// Where the window was: its position in screen pixels and its size in window units, both of the window when it is not maximized.
/// </summary>
internal sealed record WindowPlacement(int X, int Y, double Width, double Height, bool Maximized)
{
    // Height of the strip at the top that has to be on a screen, so that the window can be dragged.
    private const double TitleHeight = 32;
    private const double GrabWidth = 100;

    /// <summary>The stored placement, or <c>null</c> if there is none or it is damaged.</summary>
    public static WindowPlacement? Read(JsonElement? value)
    {
        if (value is not { ValueKind: JsonValueKind.Object } json)
        {
            return null;
        }

        try
        {
            var placement = json.Deserialize<WindowPlacement>();
            return placement is { Width: > 0, Height: > 0 } && double.IsFinite(placement.Width) && double.IsFinite(placement.Height)
                ? placement
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public JsonElement ToJson() => JsonSerializer.SerializeToElement(this);

    /// <summary>
    /// The placement to open with on the connected screens: unchanged if at least half of the window and enough of its top to drag it are on
    /// them, else centered on the main screen and no larger than it. <c>null</c> without a screen.
    /// </summary>
    public WindowPlacement? Fit(IReadOnlyList<ScreenArea> screens)
    {
        ArgumentNullException.ThrowIfNull(screens);
        if (screens.Count == 0)
        {
            return null;
        }

        return IsReachable(screens) ? this : CenteredOn(screens.FirstOrDefault(screen => screen.IsPrimary) ?? screens[0]);
    }

    /// <summary>
    /// The placement for a window that is on <paramref name="screen"/> now. If the normal position is on another screen, which happens when a
    /// maximized window is moved, it is centered on this one.
    /// </summary>
    public WindowPlacement OnScreen(ScreenArea screen)
    {
        ArgumentNullException.ThrowIfNull(screen);
        var bounds = PixelBounds(screen.Scaling);
        return screen.WorkingArea.Contains(new PixelPoint(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2)) ? this : CenteredOn(screen);
    }

    private PixelRect PixelBounds(double scaling) => new(X, Y, (int)Math.Min(Width * scaling, int.MaxValue / 2), (int)Math.Min(Height * scaling, int.MaxValue / 2));

    private bool IsReachable(IReadOnlyList<ScreenArea> screens)
    {
        var scaling = screens.MaxBy(screen => Area(screen.WorkingArea.Intersect(PixelBounds(screen.Scaling))))!.Scaling;
        var bounds = PixelBounds(scaling);
        var visible = screens.Sum(screen => Area(screen.WorkingArea.Intersect(bounds)));
        var title = new PixelRect(bounds.X, bounds.Y, bounds.Width, (int)(TitleHeight * scaling));
        return visible * 2 >= Area(bounds) && screens.Any(screen =>
        {
            var shown = screen.WorkingArea.Intersect(title);
            return shown.Width >= GrabWidth * scaling && shown.Height >= title.Height / 2;
        });
    }

    private WindowPlacement CenteredOn(ScreenArea screen)
    {
        var area = screen.WorkingArea;
        var width = Math.Min(Width, area.Width / screen.Scaling);
        var height = Math.Min(Height, area.Height / screen.Scaling - TitleHeight);
        return this with
        {
            X = area.X + (int)((area.Width - width * screen.Scaling) / 2),
            Y = area.Y + (int)((area.Height - (height + TitleHeight) * screen.Scaling) / 2),
            Width = width,
            Height = height,
        };
    }

    private static long Area(PixelRect rect) => (long)Math.Max(0, rect.Width) * Math.Max(0, rect.Height);
}
