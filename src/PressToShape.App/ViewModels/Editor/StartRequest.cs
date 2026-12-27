using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>What the desktop app was started with.</summary>
/// <param name="Paths">The full paths of the drawings to open, in the given order.</param>
/// <param name="OffersRecovery">Whether waiting recovery copies are offered. A window that the app opened itself does not.</param>
internal sealed record StartRequest(IReadOnlyList<string> Paths, bool OffersRecovery)
{
    /// <summary>The argument with which the app starts a window of its own. It is not a path.</summary>
    public const string OpenedByAppArgument = "--opened-by-app";

    public static StartRequest None { get; } = new([], true);

    /// <summary>Reads the command line. A relative path counts from the folder the app is started in.</summary>
    public static StartRequest FromArguments(IReadOnlyList<string> arguments)
    {
        var paths = arguments
            .Where(argument => argument != OpenedByAppArgument && !string.IsNullOrWhiteSpace(argument))
            .Select(Path.GetFullPath)
            .ToList();
        return new StartRequest(paths, !arguments.Contains(OpenedByAppArgument));
    }
}
