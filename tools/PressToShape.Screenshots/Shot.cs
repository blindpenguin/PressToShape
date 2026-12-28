using System;
using Avalonia;
using Avalonia.Controls;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Tablet;

namespace PressToShape.Screenshots;

/// <summary>One picture of the manual.</summary>
/// <param name="Name">The file name of the image, without extension.</param>
/// <param name="Sample">The file in <c>docs/manual/samples</c> that is opened.</param>
internal abstract record Shot(string Name, string Sample);

/// <summary>A picture of the desktop layout.</summary>
/// <param name="Name">The file name of the image, without extension.</param>
/// <param name="Sample">The file in <c>docs/manual/samples</c> that is opened.</param>
/// <param name="Setup">Arranges the window after the document was opened: selection, tool, panel tab.</param>
/// <param name="Crop">The part of the window to keep, in pixels. <c>null</c> keeps the whole window.</param>
/// <param name="Dialog">A dialog to show instead of the main window, at its own size.</param>
internal sealed record DesktopShot(
    string Name,
    string Sample,
    Action<DesktopShellViewModel>? Setup = null,
    PixelRect? Crop = null,
    Func<DesktopShellViewModel, Window>? Dialog = null) : Shot(Name, Sample);

/// <summary>A picture of the tablet layout.</summary>
/// <param name="Name">The file name of the image, without extension.</param>
/// <param name="Sample">The sample that is open, or <c>null</c> for a picture of the gallery.</param>
/// <param name="Setup">Arranges the layout: selection, tool, panel.</param>
internal sealed record TabletShot(string Name, string? Sample, Action<TabletShellViewModel>? Setup = null) : Shot(Name, Sample ?? string.Empty);
