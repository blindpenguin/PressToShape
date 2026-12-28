using System;
using PressToShape.App.Settings;
using PressToShape.Core.Shapes;

namespace PressToShape.App.Services;

/// <summary>What the file actions need from the outside: settings, files, file pickers and message dialogs.</summary>
/// <param name="RemembersRecentFiles">Whether the recently used files are kept in the settings. Off where a file reference does not survive a restart (Android): the list then lives in memory while the app runs.</param>
/// <param name="SettingsDialogs">Shows the settings window. <c>null</c> where there is none: "Preferences…" is then disabled.</param>
/// <param name="NewDocumentDialogs">Shows the new document dialog. <c>null</c> where there is none: New then creates a document of the default size.</param>
/// <param name="TextMeasurer">Measures texts. <c>null</c> uses Avalonia's text engine, tests pass a fake.</param>
/// <param name="TextOutliner">Gives the glyph contours of texts. <c>null</c> uses Avalonia's fonts, tests pass a fake.</param>
/// <param name="Recovery">Keeps the recovery copies. <c>null</c> turns autosave and recovery off.</param>
/// <param name="RecoveryDialogs">Offers the waiting copies at start. <c>null</c> offers none.</param>
/// <param name="ExportDialogs">Asks what to export. <c>null</c> where there is none: nothing is exported then.</param>
/// <param name="DocumentExporter">Makes the exported files. <c>null</c> draws with Avalonia, tests pass a fake.</param>
/// <param name="DocumentSettingsDialogs">Shows the Document Settings dialog. <c>null</c> where there is none: the menu item is then disabled.</param>
/// <param name="Time">The clock of autosave. <c>null</c> uses the system clock, tests pass their own.</param>
/// <param name="PictureImporter">Turns files into pictures. <c>null</c> uses SkiaSharp, tests pass their own.</param>
/// <param name="SystemClipboard">The clipboard of the system, for pasting pictures. <c>null</c> keeps Paste to the copied objects.</param>
/// <param name="Camera">The camera of the device, or <c>null</c> where photos are not taken.</param>
/// <param name="Palettes">The stored palettes. <c>null</c> offers only the built-in one.</param>
/// <param name="Crashes">Tells of a crash of an earlier run. <c>null</c> tells of none.</param>
/// <param name="FontCatalog">The font families to choose from. <c>null</c> uses the fonts of the system, tests pass a fake.</param>
internal sealed record FileServices(
    ISettingsStore Settings,
    IFileStore Files,
    IFileDialogs Dialogs,
    IMessageDialogs Messages,
    bool RemembersRecentFiles = true,
    ISettingsDialogs? SettingsDialogs = null,
    INewDocumentDialogs? NewDocumentDialogs = null,
    ITextMeasurer? TextMeasurer = null,
    ITextOutliner? TextOutliner = null,
    IFontCatalog? FontCatalog = null,
    IRecoveryStore? Recovery = null,
    IRecoveryDialogs? RecoveryDialogs = null,
    TimeProvider? Time = null,
    IExportDialogs? ExportDialogs = null,
    IDocumentExporter? DocumentExporter = null,
    IDocumentSettingsDialogs? DocumentSettingsDialogs = null,
    IPictureImporter? PictureImporter = null,
    ISystemClipboard? SystemClipboard = null,
    ICamera? Camera = null,
    IPaletteStore? Palettes = null,
    CrashServices? Crashes = null,
    IAppLauncher? AppLauncher = null,
    IFileAssociation? FileAssociation = null,
    IFileAssociation? SvgAssociation = null);
