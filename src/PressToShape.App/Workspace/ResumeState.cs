using System;
using System.Globalization;

namespace PressToShape.App.Workspace;

/// <summary>
/// Where the user was when the system may end the app: the open drawing and the view on it. The platform keeps it as a short text and
/// gives it back only when it ended the app itself. The text is untrusted.
/// </summary>
internal sealed record ResumeState(Guid Id, double Zoom, double PanX, double PanY)
{
    public string Write() => string.Create(CultureInfo.InvariantCulture, $"{Id:N};{Zoom:R};{PanX:R};{PanY:R}");

    /// <summary>Returns <c>null</c> for a missing or damaged text.</summary>
    public static ResumeState? Read(string? text)
    {
        var parts = text?.Split(';');
        return parts is { Length: 4 }
            && Guid.TryParseExact(parts[0], "N", out var id)
            && Number(parts[1], out var zoom) && zoom > 0
            && Number(parts[2], out var x)
            && Number(parts[3], out var y)
                ? new ResumeState(id, zoom, x, y)
                : null;
    }

    private static bool Number(string text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
}

/// <summary>How the shell and the platform hand the <see cref="ResumeState"/> text to each other.</summary>
/// <param name="Take">Gives the text the platform kept, once, or <c>null</c>.</param>
/// <param name="OnCapture">Receives the call that gives the text to keep.</param>
internal sealed record ResumeHooks(Func<string?> Take, Action<Func<string?>> OnCapture);
