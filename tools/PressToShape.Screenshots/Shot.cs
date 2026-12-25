using System;
using Avalonia;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Desktop;

namespace PressToShape.Screenshots;

/// <summary>One picture of the manual.</summary>
/// <param name="Name">The file name of the image, without extension.</param>
/// <param name="Sample">The file in <c>docs/manual/samples</c> that is opened.</param>
/// <param name="Setup">Arranges the window after the document was opened: selection, tool, panel tab.</param>
/// <param name="Crop">The part of the window to keep, in pixels. <c>null</c> keeps the whole window.</param>
/// <param name="Dialog">A dialog to show instead of the main window, at its own size.</param>
internal sealed record Shot(
    string Name,
    string Sample,
    Action<DesktopShellViewModel>? Setup = null,
    PixelRect? Crop = null,
    Func<DesktopShellViewModel, Window>? Dialog = null);
