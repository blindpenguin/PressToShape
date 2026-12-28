# PressToShape.App.Services

Project: PressToShape.App

## AppLinks (class)

`internal static class AppLinks`

Source: `src/PressToShape.App/Services/AppLinks.cs:6-15`

The only web addresses the app opens. None is ever taken from a document or a settings file.

**Members**

- `public Uri Manual { get; }` - _(no documentation)_
- `public Uri Shortcuts { get; }` - _(no documentation)_
- `public Uri Repository { get; }` - _(no documentation)_
- `public Uri ThirdPartyNotices { get; }` - _(no documentation)_

## AppVersion (class)

`internal static class AppVersion`

Source: `src/PressToShape.App/Services/AppVersion.cs:12-55`

The version shown to the user. The nightly workflow stamps a tag into the build (MSBuild property NightlyTag). A local build is told apart by its git commit, which the .NET SDK puts into the informational version.

**Members**

- `public string? NightlyTag { get; }` - The tag stamped into this build, or null.
- `public string? Commit { get; }` - The short git commit this build was made from, or null.
- `public string Text(string? nightlyTag, string? commit, ILocalizer localizer)` - _(no documentation)_
- `public string ReportText(string? nightlyTag, string? commit)` - The version as a report names it, always in English.
- `internal string? CommitOf(string? informationalVersion)` - _(no documentation)_

## AvaloniaAboutDialogs (class)

`internal sealed class AvaloniaAboutDialogs : IAboutDialogs`

Source: `src/PressToShape.App/Services/AvaloniaAboutDialogs.cs:10-31`

Shows the About dialog as a modal window over the main window.

**Members**

- `public AvaloniaAboutDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(AboutViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IAboutDialogs`

## AvaloniaCrashDialogs (class)

`internal sealed class AvaloniaCrashDialogs : ICrashDialogs`

Source: `src/PressToShape.App/Services/AvaloniaCrashDialogs.cs:10-31`

Shows the crash message as a modal window over the main window.

**Members**

- `public AvaloniaCrashDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(CrashReportViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.ICrashDialogs`

## AvaloniaDocumentSettingsDialogs (class)

`internal sealed class AvaloniaDocumentSettingsDialogs : IDocumentSettingsDialogs`

Source: `src/PressToShape.App/Services/AvaloniaDocumentSettingsDialogs.cs:10-25`

Shows the Document Settings dialog as a modal window over the main window.

**Members**

- `public AvaloniaDocumentSettingsDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(DocumentSettingsViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IDocumentSettingsDialogs`

## AvaloniaExportDialogs (class)

`internal sealed class AvaloniaExportDialogs : IExportDialogs`

Source: `src/PressToShape.App/Services/AvaloniaExportDialogs.cs:10-26`

Shows the export dialog as a modal window over the main window.

**Members**

- `public AvaloniaExportDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(ExportViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IExportDialogs`

## AvaloniaFileDialogs (class)

`internal sealed class AvaloniaFileDialogs : IFileDialogs`

Source: `src/PressToShape.App/Services/AvaloniaFileDialogs.cs:17-214`

The platform's file pickers, opened over the main window. A picker that is not available gives null, which the callers treat like Cancel. A picked file with a local path gives that path. A file without one (Android) gives a reference from the PressToShape.App.Services.StorageFileRegistry, or null if there is no registry.

**Members**

- `public AvaloniaFileDialogs(Func<TopLevel?> owner, ILocalizer localizer, StorageFileRegistry? registry = null)` - _(no documentation)_
- `public Task<string?> PickProjectToOpenAsync()` - _(no documentation)_
- `public Task<IReadOnlyList<string>> PickImagesAsync()` - _(no documentation)_
- `public Task<IReadOnlyList<string>> PickForDrawingAsync()` - _(no documentation)_
- `public Task<IReadOnlyList<string>> PickImportAsync()` - _(no documentation)_
- `public Task<string?> PickPaletteToOpenAsync()` - _(no documentation)_
- `public Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)` - _(no documentation)_
- `internal FilePickerSaveOptions BuildPaletteSaveOptions(string title, string baseName, bool hasPaths, FilePickerFileType gpl, FilePickerFileType hex)` - The options of the palette save picker. There is no default extension, which would add .gpl although HEX was chosen. Where files have paths, the suggested name has no ending either, so the chosen type decides. The Android picker has no list of types, so there the name ends in .gpl and the user changes it to .hex.
- `internal PaletteFormat? FormatOf(FilePickerFileType? type)` - The palette format of a chosen file type, or null if the platform did not tell the type.
- `public Task<string?> PickProjectToSaveAsync(string suggestedFileName)` - _(no documentation)_
- `public Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format)` - _(no documentation)_
- `internal FilePickerSaveOptions BuildSaveOptions(string title, string suggestedFileName, string extension, FilePickerFileType fileType)` - The options of the save picker. The default extension is left out when the suggested name has it already, because the Android picker adds it a second time ("plan.p2s.p2s").
- `internal string? ChooseReference(string? localPath, Func<string>? register)` - The local path if there is one, otherwise the registry reference if there is a registry, otherwise null.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.StorageFileRegistry`
- Implements `PressToShape.App.Services.IFileDialogs`

## AvaloniaFontCatalog (class)

`internal sealed class AvaloniaFontCatalog : IFontCatalog`

Source: `src/PressToShape.App/Services/AvaloniaFontCatalog.cs:13-28`

The font families of the system, with the bundled default font in front. Only the names are read: making a typeface of every font to see whether it works loads all font files at startup, and a broken one crashes the native font code.

**Members**

- `public IReadOnlyList<string> Families { get; }` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IFontCatalog`

## AvaloniaMessageDialogs (class)

`internal sealed class AvaloniaMessageDialogs : IMessageDialogs`

Source: `src/PressToShape.App/Services/AvaloniaMessageDialogs.cs:12-93`

Shows the questions and messages as modal dialogs over the main window.

**Members**

- `public AvaloniaMessageDialogs(Func<Window?> owner, ILocalizer localizer)` - _(no documentation)_
- `public Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)` - _(no documentation)_
- `public Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)` - _(no documentation)_
- `public Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)` - _(no documentation)_
- `public Task<string?> AskPaletteNameAsync(string title, string suggested)` - _(no documentation)_
- `public Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)` - _(no documentation)_
- `public Task<PenOnlyChoice> AskPenOnlyAsync()` - _(no documentation)_
- `public Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)` - _(no documentation)_
- `public Task ShowErrorAsync(string message)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Implements `PressToShape.App.Services.IMessageDialogs`

## AvaloniaNewDocumentDialogs (class)

`internal sealed class AvaloniaNewDocumentDialogs : INewDocumentDialogs`

Source: `src/PressToShape.App/Services/AvaloniaNewDocumentDialogs.cs:10-32`

Shows the new document dialog as a modal window over the main window.

**Members**

- `public AvaloniaNewDocumentDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(NewDocumentViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.INewDocumentDialogs`

## AvaloniaRecoveryDialogs (class)

`internal sealed class AvaloniaRecoveryDialogs : IRecoveryDialogs`

Source: `src/PressToShape.App/Services/AvaloniaRecoveryDialogs.cs:10-32`

Shows the recovery dialog as a modal window over the main window.

**Members**

- `public AvaloniaRecoveryDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(RecoveryViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IRecoveryDialogs`

## AvaloniaSettingsDialogs (class)

`internal sealed class AvaloniaSettingsDialogs : ISettingsDialogs`

Source: `src/PressToShape.App/Services/AvaloniaSettingsDialogs.cs:10-32`

Shows the settings as a modal window over the main window.

**Members**

- `public AvaloniaSettingsDialogs(Func<Window?> owner)` - _(no documentation)_
- `public Task ShowAsync(SettingsViewModel viewModel)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.ISettingsDialogs`

## AvaloniaSystemClipboard (class)

`internal sealed class AvaloniaSystemClipboard : ISystemClipboard`

Source: `src/PressToShape.App/Services/AvaloniaSystemClipboard.cs:18-134`

The clipboard of the window or view that owner gives.

**Members**

- `public AvaloniaSystemClipboard(Func<TopLevel?> owner, ILocalizer localizer)` - The clipboard of the window or view that owner gives.
- `public Task WriteMarkerAsync(string id)` - _(no documentation)_
- `public Task<bool> WriteTextAsync(string text)` - _(no documentation)_
- `public Task<string?> ReadTextAsync()` - _(no documentation)_
- `public Task<bool> HasPictureAsync()` - _(no documentation)_
- `public Task<IReadOnlyList<PictureSource>> ReadPicturesAsync()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Implements `PressToShape.App.Services.ISystemClipboard`

## AvaloniaTextLayouts (class)

`internal static class AvaloniaTextLayouts`

Source: `src/PressToShape.App/Services/AvaloniaTextLayouts.cs:12-60`

Builds the Avalonia layout of a text. The measurer reads the lines from it, the outliner reads the glyphs, so both see the same layout as the canvas.

**Members**

- `public TextLayout Build(TextShape text)` - _(no documentation)_

## AvaloniaTextMeasurer (class)

`internal sealed class AvaloniaTextMeasurer : ITextMeasurer`

Source: `src/PressToShape.App/Services/AvaloniaTextMeasurer.cs:12-50`

Lays out a text with Avalonia's text engine (see PressToShape.App.Services.AvaloniaTextLayouts). Point text is not wrapped, area text wraps at the width of its box. A font family that is not installed gets the fallback font of the platform. If the engine cannot lay the text out, the result is empty and the document is not touched.

**Members**

- `public TextLayoutResult Layout(TextShape text)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.Core.Shapes.ITextMeasurer`

## AvaloniaTextOutliner (class)

`internal sealed class AvaloniaTextOutliner : ITextOutliner`

Source: `src/PressToShape.App/Services/AvaloniaTextOutliner.cs:20-135`

Gives the glyph contours of a text. Avalonia has no public way to read the contours of a geometry, so this takes the glyphs that Avalonia shaped for the canvas (their ids and positions, see PressToShape.App.Services.AvaloniaTextLayouts) and reads the outline of each glyph from the font file with SkiaSharp. The outlines are exactly where the canvas draws the glyphs.

A font collection file (TTC) is read as its first font, so glyphs of the other fonts of the collection come out wrong. Contours that overlap are not merged, the compound path is filled even-odd.

**Members**

- `public IReadOnlyList<DocumentSubPath>? Outline(TextShape text)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.Core.Shapes.ITextOutliner`

## AvaloniaUriLauncher (class)

`internal sealed class AvaloniaUriLauncher : IUriLauncher`

Source: `src/PressToShape.App/Services/AvaloniaUriLauncher.cs:8-36`

Opens addresses through the launcher of the main window.

**Members**

- `public AvaloniaUriLauncher(Func<Window?> owner)` - _(no documentation)_
- `public Task<bool> OpenAsync(Uri uri)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IUriLauncher`

## CrashReportFacts (record)

`internal sealed record CrashReportFacts : IEquatable<CrashReportFacts>`

Source: `src/PressToShape.App/Services/CrashReportText.cs:9-9`

What a report says about the app and the device. The home folder is only used to take it out of the text.

**Members**

- `public CrashReportFacts(string Version, string System, string Runtime, string HomeFolder)` - What a report says about the app and the device. The home folder is only used to take it out of the text.
- `public string HomeFolder { get; init; }` - _(no documentation)_
- `public string Runtime { get; init; }` - _(no documentation)_
- `public string System { get; init; }` - _(no documentation)_
- `public string Version { get; init; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Services.CrashReportStore`

## CrashReportStore (class)

`internal sealed class CrashReportStore : ICrashReportStore`

Source: `src/PressToShape.App/Services/CrashReportStore.cs:15-115`

Reports as text files, named by their time: .new.txt waits to be announced, .log.txt is a background error and .txt has been announced. Only the newest ones are kept.

**Members**

- `public CrashReportStore(string folder, CrashReportFacts facts, TimeProvider time)` - _(no documentation)_
- `public string DefaultFolder { get; }` - The folder in the user's local application data: PressToShape/crashes.
- `public string Folder { get; }` - _(no documentation)_
- `public void Write(Exception error, bool endsApp)` - _(no documentation)_
- `public string? TakeUnannounced()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.CrashReportFacts`
- Implements `PressToShape.App.Services.ICrashReportStore`

## CrashReportText (class)

`internal partial static class CrashReportText`

Source: `src/PressToShape.App/Services/CrashReportText.cs:15-125`

Builds the text of a crash report without the user's personal data. Reports are for developers, so they are in English. The removal is by pattern: when in doubt it takes too much.

**Members**

- `public string Build(CrashReportFacts facts, Exception error, DateTimeOffset time)` - _(no documentation)_
- `internal string ScrubMessage(string message, string home)` - _(no documentation)_
- `internal string ScrubStackTrace(string trace, string home)` - _(no documentation)_
- `internal string ReplaceHome(string text, string home)` - _(no documentation)_

## CrashReporter (class)

`internal sealed class CrashReporter`

Source: `src/PressToShape.App/Services/CrashReporter.cs:6-27`

What happens with an error nothing handled. It neither handles the error nor keeps the app running.

**Members**

- `public CrashReporter(ICrashReportStore store)` - What happens with an error nothing handled. It neither handles the error nor keeps the app running.
- `public void Crashed(Exception? error)` - An error that ends the app.
- `public void Background(Exception? error)` - An error of a background task that nobody waited for. The app keeps running.

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.ICrashReportStore`

## CrashReporting (class)

`public static class CrashReporting`

Source: `src/PressToShape.App/Services/CrashReporting.cs:8-36`

Writes a report for errors nothing handles. The heads call PressToShape.App.Services.CrashReporting.Install before anything else.

**Members**

- `public void Install()` - Hooks the handlers of the process. Later calls do nothing.
- `public void Crashed(Exception error)` - For a head that learns of an error that ends the app in a way of its own. Does nothing before PressToShape.App.Services.CrashReporting.Install.
- `internal ICrashReportStore CreateStore()` - _(no documentation)_

## CrashServices (record)

`internal sealed record CrashServices : IEquatable<CrashServices>`

Source: `src/PressToShape.App/Services/CrashServices.cs:8-8`

What the message about a crash needs from the outside.

**Members**

- `public CrashServices(ICrashReportStore Store, ICrashDialogs Dialogs, IUriLauncher? Launcher = null, Func<string, bool>? Share = null)` - What the message about a crash needs from the outside.
- `public ICrashDialogs Dialogs { get; init; }` - _(no documentation)_
- `public IUriLauncher? Launcher { get; init; }` - Opens the folder of the reports, or null where that is not offered.
- `public Func<string, bool>? Share { get; init; }` - Hands a report to other apps, or null where that is not offered.
- `public ICrashReportStore Store { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.ICrashDialogs`
- Depends on (constructor) `PressToShape.App.Services.ICrashReportStore`
- Depends on (constructor) `PressToShape.App.Services.IUriLauncher`
- Injected into `PressToShape.App.Services.FileServices`

## DelegateAppShutdown (class)

`internal sealed class DelegateAppShutdown : IAppShutdown`

Source: `src/PressToShape.App/Services/DelegateAppShutdown.cs:6-16`

Ends the app by calling a delegate. The Android head gives it the call that finishes the activity.

**Members**

- `public DelegateAppShutdown(Action shutdown)` - _(no documentation)_
- `public void Shutdown()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IAppShutdown`

## DesktopAppShutdown (class)

`internal sealed class DesktopAppShutdown : IAppShutdown`

Source: `src/PressToShape.App/Services/DesktopAppShutdown.cs:10-19`

Closes the application when it runs with a classic desktop lifetime. Does nothing otherwise. It closes the main window instead of shutting down directly, so the window's closing handler can ask about unsaved changes.

**Members**

- `public void Shutdown()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IAppShutdown`

## DocumentExporter (class)

`internal sealed class DocumentExporter : IDocumentExporter`

Source: `src/PressToShape.App/Services/DocumentExporter.cs:26-234`

Exports the artboard. Pictures and PDF are drawn with the drawing code of the canvas, so that they look like the editor shows them; SVG is written from the document.

**Members**

- `public int PreviewSide` - The largest width or height of the preview picture in pixels.
- `public DocumentExporter(ITextMeasurer measurer)` - _(no documentation)_
- `public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_
- `public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Implements `PressToShape.App.Services.IDocumentExporter`

## DrawingEntry (record)

`internal sealed record DrawingEntry : IEquatable<DrawingEntry>`

Source: `src/PressToShape.App/Services/IDrawingLibrary.cs:12-12`

What the library knows about a drawing without reading it.

**Members**

- `public DrawingEntry(Guid Id, string? Name, DateTimeOffset ChangedAt, bool IsThumbnailCurrent, bool IsReadable)` - What the library knows about a drawing without reading it.
- `public DateTimeOffset ChangedAt { get; init; }` - When the drawing was last written.
- `public Guid Id { get; init; }` - The drawing.
- `public bool IsReadable { get; init; }` - Whether there is a file that can be tried to open. Its content is only checked when it is read.
- `public bool IsThumbnailCurrent { get; init; }` - Whether there is a thumbnail of the drawing as it is now.
- `public string? Name { get; init; }` - Its name, or null when it was lost.

**Relationships**

- Injected into `PressToShape.App.ViewModels.Tablet.GalleryItemViewModel`

## ExportFailedException (class)

`internal sealed class ExportFailedException : Exception`

Source: `src/PressToShape.App/Services/IDocumentExporter.cs:24-30`

An export could not be made.

**Members**

- `public ExportFailedException(Exception inner)` - _(no documentation)_

## ExportFormat (enum)

`internal enum ExportFormat`

Source: `src/PressToShape.App/Services/ExportOptions.cs:4-11`

The file formats a drawing can be exported to, in the order the dialog lists them.

**Members**

- `public Png` - _(no documentation)_
- `public Jpeg` - _(no documentation)_
- `public Webp` - _(no documentation)_
- `public Svg` - _(no documentation)_
- `public Pdf` - _(no documentation)_

## ExportFormats (class)

`internal static class ExportFormats`

Source: `src/PressToShape.App/Services/ExportOptions.cs:22-49`

What the formats differ in.

**Members**

- `public string Name(this ExportFormat format)` - _(no documentation)_
- `public string Extension(this ExportFormat format)` - The file ending with its dot.
- `public bool HasSize(this ExportFormat format)` - Whether the format is a picture of pixels, so it has a size.
- `public bool HasTransparency(this ExportFormat format)` - _(no documentation)_
- `public bool HasQuality(this ExportFormat format)` - _(no documentation)_

## ExportOptions (record)

`internal sealed record ExportOptions : IEquatable<ExportOptions>`

Source: `src/PressToShape.App/Services/ExportOptions.cs:19-19`

What to export. A format that has no use for a value ignores it.

**Members**

- `public ExportOptions(ExportFormat Format, int Width, int Height, bool Transparent, int Quality, bool IncludeSketches = false)` - What to export. A format that has no use for a value ignores it.
- `public ExportFormat Format { get; init; }` - _(no documentation)_
- `public int Height { get; init; }` - The height of a picture in pixels.
- `public bool IncludeSketches { get; init; }` - Whether the visible sketch layers are exported too. Their reference pictures never are.
- `public int Quality { get; init; }` - From 1 to 100, for JPEG and WebP.
- `public bool Transparent { get; init; }` - Whether the background is left empty instead of white. JPEG is always white.
- `public int Width { get; init; }` - The width of a picture in pixels.

## ExportPreview (record)

`internal sealed record ExportPreview : IEquatable<ExportPreview>`

Source: `src/PressToShape.App/Services/IDocumentExporter.cs:10-10`

How an export would look, and how large its file would be.

**Members**

- `public ExportPreview(Bitmap? Picture, long FileSize)` - How an export would look, and how large its file would be.
- `public long FileSize { get; init; }` - _(no documentation)_
- `public Bitmap? Picture { get; init; }` - _(no documentation)_

## ExportServices (record)

`internal sealed record ExportServices : IEquatable<ExportServices>`

Source: `src/PressToShape.App/Services/ExportServices.cs:6-6`

What export needs besides the file services: its dialog, the exporter and the settings for the last choices.

**Members**

- `public ExportServices(IExportDialogs Dialogs, IDocumentExporter Exporter, ISettingsStore Settings)` - What export needs besides the file services: its dialog, the exporter and the settings for the last choices.
- `public IExportDialogs Dialogs { get; init; }` - _(no documentation)_
- `public IDocumentExporter Exporter { get; init; }` - _(no documentation)_
- `public ISettingsStore Settings { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IDocumentExporter`
- Depends on (constructor) `PressToShape.App.Services.IExportDialogs`
- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Workspace.DocumentFileService`

## FileServices (record)

`internal sealed record FileServices : IEquatable<FileServices>`

Source: `src/PressToShape.App/Services/FileServices.cs:25-49`

What the file actions need from the outside: settings, files, file pickers and message dialogs.

**Members**

- `public FileServices(ISettingsStore Settings, IFileStore Files, IFileDialogs Dialogs, IMessageDialogs Messages, bool RemembersRecentFiles = true, ISettingsDialogs? SettingsDialogs = null, INewDocumentDialogs? NewDocumentDialogs = null, ITextMeasurer? TextMeasurer = null, ITextOutliner? TextOutliner = null, IFontCatalog? FontCatalog = null, IRecoveryStore? Recovery = null, IRecoveryDialogs? RecoveryDialogs = null, TimeProvider? Time = null, IExportDialogs? ExportDialogs = null, IDocumentExporter? DocumentExporter = null, IDocumentSettingsDialogs? DocumentSettingsDialogs = null, IPictureImporter? PictureImporter = null, ISystemClipboard? SystemClipboard = null, ICamera? Camera = null, IPaletteStore? Palettes = null, CrashServices? Crashes = null, IAppLauncher? AppLauncher = null, IFileAssociation? FileAssociation = null, IFileAssociation? SvgAssociation = null)` - What the file actions need from the outside: settings, files, file pickers and message dialogs.
- `public ISettingsStore Settings { get; init; }` - _(no documentation)_
- `public IFileStore Files { get; init; }` - _(no documentation)_
- `public IFileDialogs Dialogs { get; init; }` - _(no documentation)_
- `public IMessageDialogs Messages { get; init; }` - _(no documentation)_
- `public bool RemembersRecentFiles { get; init; }` - Whether the recently used files are kept in the settings. Off where a file reference does not survive a restart (Android): the list then lives in memory while the app runs.
- `public ISettingsDialogs? SettingsDialogs { get; init; }` - Shows the settings window. null where there is none: "Preferences…" is then disabled.
- `public INewDocumentDialogs? NewDocumentDialogs { get; init; }` - Shows the new document dialog. null where there is none: New then creates a document of the default size.
- `public ITextMeasurer? TextMeasurer { get; init; }` - Measures texts. null uses Avalonia's text engine, tests pass a fake.
- `public ITextOutliner? TextOutliner { get; init; }` - Gives the glyph contours of texts. null uses Avalonia's fonts, tests pass a fake.
- `public IFontCatalog? FontCatalog { get; init; }` - The font families to choose from. null uses the fonts of the system, tests pass a fake.
- `public IRecoveryStore? Recovery { get; init; }` - Keeps the recovery copies. null turns autosave and recovery off.
- `public IRecoveryDialogs? RecoveryDialogs { get; init; }` - Offers the waiting copies at start. null offers none.
- `public TimeProvider? Time { get; init; }` - The clock of autosave. null uses the system clock, tests pass their own.
- `public IExportDialogs? ExportDialogs { get; init; }` - Asks what to export. null where there is none: nothing is exported then.
- `public IDocumentExporter? DocumentExporter { get; init; }` - Makes the exported files. null draws with Avalonia, tests pass a fake.
- `public IDocumentSettingsDialogs? DocumentSettingsDialogs { get; init; }` - Shows the Document Settings dialog. null where there is none: the menu item is then disabled.
- `public IPictureImporter? PictureImporter { get; init; }` - Turns files into pictures. null uses SkiaSharp, tests pass their own.
- `public ISystemClipboard? SystemClipboard { get; init; }` - The clipboard of the system, for pasting pictures. null keeps Paste to the copied objects.
- `public ICamera? Camera { get; init; }` - The camera of the device, or null where photos are not taken.
- `public IPaletteStore? Palettes { get; init; }` - The stored palettes. null offers only the built-in one.
- `public CrashServices? Crashes { get; init; }` - Tells of a crash of an earlier run. null tells of none.
- `public IAppLauncher? AppLauncher { get; init; }` - _(no documentation)_
- `public IFileAssociation? FileAssociation { get; init; }` - _(no documentation)_
- `public IFileAssociation? SvgAssociation { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.CrashServices`
- Depends on (constructor) `PressToShape.App.Services.IAppLauncher`
- Depends on (constructor) `PressToShape.App.Services.ICamera`
- Depends on (constructor) `PressToShape.App.Services.IDocumentExporter`
- Depends on (constructor) `PressToShape.App.Services.IDocumentSettingsDialogs`
- Depends on (constructor) `PressToShape.App.Services.IExportDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileAssociation`
- Depends on (constructor) `PressToShape.App.Services.IFileDialogs`
- Depends on (constructor) `PressToShape.App.Services.IFileStore`
- Depends on (constructor) `PressToShape.App.Services.IFontCatalog`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.INewDocumentDialogs`
- Depends on (constructor) `PressToShape.App.Services.IPictureImporter`
- Depends on (constructor) `PressToShape.App.Services.IRecoveryDialogs`
- Depends on (constructor) `PressToShape.App.Services.IRecoveryStore`
- Depends on (constructor) `PressToShape.App.Services.ISettingsDialogs`
- Depends on (constructor) `PressToShape.App.Services.ISystemClipboard`
- Depends on (constructor) `PressToShape.App.Settings.IPaletteStore`
- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextMeasurer`
- Depends on (constructor) `PressToShape.Core.Shapes.ITextOutliner`
- Injected into `PressToShape.App.Tests.EditorShellTransformCommandsTests.BareShell`
- Injected into `PressToShape.App.Tests.EditorShellViewModelRingTests.BareShell`
- Injected into `PressToShape.App.Tests.EditorShellViewModelTests.BareShell`
- Injected into `PressToShape.App.Tests.OpenSettingsCommandTests.BareShell`
- Injected into `PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.EditorShellViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## GlyphOutlines (class)

`internal static class GlyphOutlines`

Source: `src/PressToShape.App/Services/GlyphOutlines.cs:9-126`

Reads the contours of a Skia path (the outline of a glyph) into sub-paths of the document.

**Members**

- `public IReadOnlyList<DocumentSubPath> FromPath(SKPath path, double offsetX, double offsetY)` - The contours of the path, moved by the offset. Every contour is closed: it ends at its start, or a closing line joins it. Quadratic curves become cubic ones, conic curves are cut into quadratic ones. A contour with fewer than two points is left out.

## HelpServices (record)

`internal sealed record HelpServices : IEquatable<HelpServices>`

Source: `src/PressToShape.App/Services/HelpServices.cs:4-4`

What the Help menu needs from the outside: the browser and the About dialog.

**Members**

- `public HelpServices(IUriLauncher Launcher, IAboutDialogs AboutDialogs)` - What the Help menu needs from the outside: the browser and the About dialog.
- `public IAboutDialogs AboutDialogs { get; init; }` - _(no documentation)_
- `public IUriLauncher Launcher { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IAboutDialogs`
- Depends on (constructor) `PressToShape.App.Services.IUriLauncher`
- Injected into `PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`

## IAboutDialogs (interface)

`internal interface IAboutDialogs`

Source: `src/PressToShape.App/Services/IAboutDialogs.cs:7-11`

Shows the About dialog.

**Members**

- `public Task ShowAsync(AboutViewModel viewModel)` - Shows the dialog and returns when it is closed.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaAboutDialogs`
- Implemented by `PressToShape.App.Tests.DesktopShellHelpTests.FakeAboutDialogs`
- Injected into `PressToShape.App.Services.HelpServices`

## IAppLauncher (interface)

`internal interface IAppLauncher`

Source: `src/PressToShape.App/Services/IAppLauncher.cs:4-8`

Starts the app again, for a further drawing that gets a window of its own.

**Members**

- `public bool OpenInNewWindow(string path)` - Opens the file in a new window. Returns whether the app could be started.

**Relationships**

- Implemented by `PressToShape.App.Services.ProcessAppLauncher`
- Implemented by `PressToShape.App.Tests.StartWithFilesTests.FakeAppLauncher`
- Injected into `PressToShape.App.Services.FileServices`

## IAppShutdown (interface)

`internal interface IAppShutdown`

Source: `src/PressToShape.App/Services/IAppShutdown.cs:4-7`

Lets view models close the application without referencing Avalonia types.

**Members**

- `public void Shutdown()` - _(no documentation)_

**Relationships**

- Implemented by `PressToShape.App.Services.DelegateAppShutdown`
- Implemented by `PressToShape.App.Services.DesktopAppShutdown`
- Implemented by `PressToShape.App.Tests.FakeShutdown`
- Injected into `PressToShape.App.ViewModels.Desktop.DesktopShellViewModel`
- Injected into `PressToShape.App.ViewModels.Desktop.MenuBarViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## ICamera (interface)

`internal interface ICamera`

Source: `src/PressToShape.App/Services/ICamera.cs:7-14`

Takes a photo with the camera app of the device.

**Members**

- `public bool IsAvailable { get; }` - Whether there is a camera app. Without one, taking a photo is not offered.
- `public Task<PictureSource?> TakePhotoAsync()` - The photo, or null if the user cancelled.

**Relationships**

- Implemented by `PressToShape.App.PressToShapeApp.HeadCamera`
- Implemented by `PressToShape.App.Tests.CameraTests.Camera`
- Injected into `PressToShape.App.Services.FileServices`

## ICrashDialogs (interface)

`internal interface ICrashDialogs`

Source: `src/PressToShape.App/Services/ICrashDialogs.cs:7-11`

Tells the user that the app ended unexpectedly.

**Members**

- `public Task ShowAsync(CrashReportViewModel viewModel)` - Shows the message and returns when it is closed.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaCrashDialogs`
- Implemented by `PressToShape.App.Services.OverlayCrashDialogs`
- Implemented by `PressToShape.App.Tests.CrashAnnouncementTests.Dialogs`
- Injected into `PressToShape.App.Services.CrashServices`

## ICrashReportStore (interface)

`internal interface ICrashReportStore`

Source: `src/PressToShape.App/Services/ICrashReportStore.cs:6-18`

The crash reports on this device. Nothing here throws: reporting an error must not cause another.

**Members**

- `public string Folder { get; }` - The folder the reports are in.
- `public void Write(Exception error, bool endsApp)` - Writes a report. Only one that ends the app is announced at the next start.
- `public string? TakeUnannounced()` - The text of the newest report that has not been announced, or null. All waiting reports count as announced afterwards.

**Relationships**

- Implemented by `PressToShape.App.Services.CrashReportStore`
- Implemented by `PressToShape.App.Tests.FakeCrashReportStore`
- Injected into `PressToShape.App.Services.CrashReporter`
- Injected into `PressToShape.App.Services.CrashServices`

## IDocumentExporter (interface)

`internal interface IDocumentExporter`

Source: `src/PressToShape.App/Services/IDocumentExporter.cs:13-21`

Turns a document into the bytes of an exported file. Call it on the UI thread.

**Members**

- `public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - The file with the artboard.
- `public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_

**Relationships**

- Implemented by `PressToShape.App.Services.DocumentExporter`
- Implemented by `PressToShape.App.Tests.ExportServiceTests.FailingExporter`
- Implemented by `PressToShape.App.Tests.ExportViewModelTests.FakeExporter`
- Implemented by `PressToShape.App.Tests.FakeThumbnails`
- Injected into `PressToShape.App.Services.ExportServices`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.ExportViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`

## IDocumentSettingsDialogs (interface)

`internal interface IDocumentSettingsDialogs`

Source: `src/PressToShape.App/Services/IDocumentSettingsDialogs.cs:7-14`

Shows the Document Settings dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

**Members**

- `public Task ShowAsync(DocumentSettingsViewModel viewModel)` - Shows the dialog and returns when it is closed. PressToShape.App.ViewModels.Editor.DocumentSettingsViewModel.IsConfirmed says whether to apply; a dialog that cannot be shown or is closed in any other way leaves it false.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaDocumentSettingsDialogs`
- Implemented by `PressToShape.App.Services.OverlayDocumentSettingsDialogs`
- Implemented by `PressToShape.App.Tests.DocumentSettingsShellTests.FakeDialogs`
- Injected into `PressToShape.App.Services.FileServices`

## IDrawingLibrary (interface)

`internal interface IDrawingLibrary`

Source: `src/PressToShape.App/Services/IDrawingLibrary.cs:19-51`

The drawings that the app keeps itself, for the gallery. A drawing is a project file with a name and a thumbnail. Every write replaces a file only once the new content is complete. The content is untrusted. Safe to use from any thread.

All members throw System.IO.IOException or System.UnauthorizedAccessException when the storage fails.

**Members**

- `public IReadOnlyList<DrawingEntry> List()` - All drawings, in no particular order.
- `public bool HasReopenMarker { get; set; }` - A mark that stays over a restart. It is set while a drawing is reopened, to notice a reopening that ended the app.
- `public byte[] Read(Guid id)` - The project file of a drawing.
- `public Guid Create(string name, byte[] bytes)` - Adds a drawing and returns its id.
- `public void Write(Guid id, byte[] bytes)` - Replaces the project file of a drawing and notes the time.
- `public void SetName(Guid id, string name)` - Renames a drawing. The time of the last change stays.
- `public Guid Duplicate(Guid id, string name)` - Adds a copy of a drawing, changed now, and returns its id.
- `public void Delete(Guid id)` - Removes a drawing for good.
- `public byte[]? ReadThumbnail(Guid id)` - The thumbnail as PNG, or null when there is none.
- `public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)` - Stores the thumbnail of the drawing as it was at changedAt.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalDrawingLibrary`
- Implemented by `PressToShape.App.Tests.FakeDrawingLibrary`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`
- Injected into `PressToShape.App.Workspace.DrawingSaver`

## IExportDialogs (interface)

`internal interface IExportDialogs`

Source: `src/PressToShape.App/Services/IExportDialogs.cs:7-14`

Shows the export dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

**Members**

- `public Task ShowAsync(ExportViewModel viewModel)` - Shows the dialog, starts its preview and returns when it is closed. PressToShape.App.ViewModels.Editor.ExportViewModel.IsConfirmed says whether to export; a dialog that cannot be shown or is closed in any other way leaves it false.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaExportDialogs`
- Implemented by `PressToShape.App.Services.OverlayExportDialogs`
- Implemented by `PressToShape.App.Tests.FakeExportDialogs`
- Injected into `PressToShape.App.Services.ExportServices`
- Injected into `PressToShape.App.Services.FileServices`

## IFileAssociation (interface)

`internal interface IFileAssociation`

Source: `src/PressToShape.App/Services/IFileAssociation.cs:6-18`

The registration that opens drawings with this app on a double-click, for the current user only.

**Members**

- `public bool IsRegistered { get; }` - _(no documentation)_
- `public Task<bool> RegisterAsync()` - Registers this program. On failure nothing is left half done and the result is false.
- `public Task<bool> UnregisterAsync()` - Removes what was registered. Returns whether that worked.
- `public Task RefreshAsync()` - Registers again if the app is registered for another place or file name than the running one.

**Relationships**

- Implemented by `PressToShape.App.Services.LinuxFileAssociation`
- Implemented by `PressToShape.App.Tests.FileAssociationSettingsTests.FakeAssociation`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.SettingsViewModel`

## IFileDialogs (interface)

`internal interface IFileDialogs`

Source: `src/PressToShape.App/Services/IFileDialogs.cs:7-32`

The file pickers. Each returns a local file path, or null if the user cancelled.

**Members**

- `public Task<string?> PickProjectToOpenAsync()` - Lets the user pick a project file (.p2s) to open.
- `public Task<string?> PickProjectToSaveAsync(string suggestedFileName)` - Lets the user choose where to save a project file. The suggested name includes the .p2s ending.
- `public Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format)` - Lets the user choose where to export the SVG. The suggested name includes the .svg ending.
- `public Task<IReadOnlyList<string>> PickImagesAsync()` - Lets the user pick pictures to import. Empty if the user cancelled.
- `public Task<IReadOnlyList<string>> PickForDrawingAsync()` - Lets the user pick pictures and SVG files to import into the drawing. Empty if the user cancelled.
- `public Task<IReadOnlyList<string>> PickImportAsync()` - Lets the user pick drawings and pictures to import into the gallery. Empty if the user cancelled.
- `public Task<string?> PickPaletteToOpenAsync()` - Lets the user pick a palette file to import.
- `public Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)` - Lets the user choose where to export the palette. The suggested name is baseName, without a folder or ending.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaFileDialogs`
- Implemented by `PressToShape.App.Tests.FakeFileDialogs`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.PaletteFileService`

## IFileStore (interface)

`internal interface IFileStore`

Source: `src/PressToShape.App/Services/IFileStore.cs:7-28`

Reads and writes whole files. Lets the file actions be tested without a real file system, and lets a platform without file paths supply its own storage.

**Members**

- `public Task<byte[]> ReadAllBytesAsync(string path, long maxBytes, CancellationToken cancellationToken = default(CancellationToken))` - Reads a whole file.
- `public Task WriteAllBytesAtomicAsync(string path, byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))` - Writes a whole file so that an existing file is only replaced once the new content is complete. If writing fails, the existing file stays as it was and no partial file stays behind.
- `public void Release(string path)` - Tells the store that a path will not be used again, so it can free what it holds for it (the file of a system picker). Does nothing for a path that the store does not hold. The default does nothing, because a normal file path holds nothing.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalFileStore`
- Implemented by `PressToShape.App.Services.StorageFileStore`
- Implemented by `PressToShape.App.Tests.FakeFileStore`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.Tests.DocumentFileServiceTests.Setup`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.PaletteFileService`

## IFontCatalog (interface)

`internal interface IFontCatalog`

Source: `src/PressToShape.App/Services/IFontCatalog.cs:6-10`

The font families the user can choose for a text. A small interface of ours, so the Properties view model needs no fonts in tests.

**Members**

- `public IReadOnlyList<string> Families { get; }` - The names of the font families, the default font first, then the installed fonts in alphabetical order. No name twice.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaFontCatalog`
- Implemented by `PressToShape.App.Tests.PropertiesTextTests.FakeFontCatalog`
- Implemented by `PressToShape.App.Tests.PropertiesViewTextTests.Fonts`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.InspectorViewModel`
- Injected into `PressToShape.App.ViewModels.Editor.PropertiesViewModel`

## IIncomingQueue<T> (interface)

`internal interface IIncomingQueue<T>`

Source: `src/PressToShape.App/Services/IIncomingQueue.cs:7-17`

What the platform hands to the app, for example files shared by another app. It waits here until the layout takes it.

**Members**

- `public EventHandler? Arrived` - Raised when something was added.
- `public bool HasItems { get; }` - Whether something is waiting.
- `public IReadOnlyList<T> Take()` - Removes and returns what is waiting, the oldest first.

**Relationships**

- Implemented by `PressToShape.App.Services.IncomingQueue<T>`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## IMessageDialogs (interface)

`internal interface IMessageDialogs`

Source: `src/PressToShape.App/Services/IMessageDialogs.cs:7-38`

The questions and messages shown to the user. The texts are translated by the caller.

**Members**

- `public Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)` - Asks whether unsaved changes of the named document should be saved. Closing the question counts as Cancel.
- `public Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)` - Asks what to do when the named file has changed since the restored drawing was based on it. Closing counts as Cancel.
- `public Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)` - Asks whether new colors are added to the swatches or replace them. Closing counts as Cancel. The title is that of an import unless another is given.
- `public Task<string?> AskPaletteNameAsync(string title, string suggested)` - Asks for the name of a palette. null if the user cancels.
- `public Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)` - Asks what to do about a palette name that is taken. Closing counts as Cancel.
- `public Task<PenOnlyChoice> AskPenOnlyAsync()` - Asks whether only the pen shall draw. Closing the question counts as no answer.
- `public Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)` - Asks which reference picture a merge of sketch layers keeps. The result is the index of the chosen layer, or null for Cancel, which closing the question counts as.
- `public Task ShowErrorAsync(string message)` - Shows an error message and returns when the user has dismissed it.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaMessageDialogs`
- Implemented by `PressToShape.App.Services.OverlayMessageDialogs`
- Implemented by `PressToShape.App.Tests.FakeMessageDialogs`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.Services.LinkOpener`
- Injected into `PressToShape.App.ViewModels.Editor.PaletteSettingsServices`
- Injected into `PressToShape.App.ViewModels.Editor.PenQuestion`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.AutosaveController`
- Injected into `PressToShape.App.Workspace.CommandRunner`
- Injected into `PressToShape.App.Workspace.DocumentFileService`
- Injected into `PressToShape.App.Workspace.DrawingSaver`
- Injected into `PressToShape.App.Workspace.GeneratorEditor`
- Injected into `PressToShape.App.Workspace.ImageImport`
- Injected into `PressToShape.App.Workspace.LayerEditor`
- Injected into `PressToShape.App.Workspace.LiveShapeEditor`
- Injected into `PressToShape.App.Workspace.MaskEditor`
- Injected into `PressToShape.App.Workspace.MirrorEditor`
- Injected into `PressToShape.App.Workspace.PaletteFileService`
- Injected into `PressToShape.App.Workspace.PathEditor`
- Injected into `PressToShape.App.Workspace.StoredPaletteActions`

## INewDocumentDialogs (interface)

`internal interface INewDocumentDialogs`

Source: `src/PressToShape.App/Services/INewDocumentDialogs.cs:7-14`

Shows the new document dialog: a modal window on the desktop, an overlay inside the layout where there are no windows.

**Members**

- `public Task ShowAsync(NewDocumentViewModel viewModel)` - Shows the dialog and returns when it is closed. The result is in PressToShape.App.ViewModels.Editor.NewDocumentViewModel.Outcome. A dialog that cannot be shown or is closed in any other way counts as PressToShape.App.ViewModels.Editor.NewDocumentOutcome.Cancelled.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaNewDocumentDialogs`
- Implemented by `PressToShape.App.Services.OverlayNewDocumentDialogs`
- Implemented by `PressToShape.App.Tests.CrashAnnouncementTests.Dialogs`
- Implemented by `PressToShape.App.Tests.DocumentFileServiceNewTests.FakeNewDocumentDialogs`
- Implemented by `PressToShape.App.Tests.StartDialogTests.FakeDialogs`
- Implemented by `PressToShape.App.Tests.StartWithFilesTests.FakeNewDocumentDialogs`
- Implemented by `PressToShape.App.Tests.TabletShellViewModelTests.SizeDialog`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.Workspace.DocumentFileService`

## IOrphanedCopy (interface)

`internal interface IOrphanedCopy : IDisposable`

Source: `src/PressToShape.App/Services/IRecoveryStore.cs:32-41`

A copy left behind by an instance that no longer runs.

**Members**

- `public byte[] Read()` - Reads the copy.
- `public void Delete()` - Removes the copy.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalRecoveryStore.Orphan`
- Implemented by `PressToShape.App.Tests.FakeOrphan`
- Injected into `PressToShape.App.ViewModels.Editor.RecoveryCandidate`
- Injected into `PressToShape.App.Workspace.UnreadableCopy`

## IPickedFile (interface)

`internal interface IPickedFile`

Source: `src/PressToShape.App/Services/IPickedFile.cs:10-20`

A file that the user picked, seen through the two things the app needs from it: its name and its streams. It exists because Avalonia's IStorageFile cannot be implemented by other code, so the file store could not be tested with a fake.

**Members**

- `public string Name { get; }` - The file name without a folder.
- `public Task<Stream> OpenReadAsync()` - Opens the file for reading.
- `public Task<Stream> OpenWriteAsync()` - Opens the file for writing. This empties the file, as it does on Android.

**Relationships**

- Implemented by `PressToShape.App.Services.PickedStorageFile`
- Implemented by `PressToShape.App.Tests.FakePickedFile`

## IPictureImporter (interface)

`internal interface IPictureImporter`

Source: `src/PressToShape.App/Services/IPictureImporter.cs:29-36`

Turns the content of a file into a picture as a drawing stores it.

**Members**

- `public Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default(CancellationToken))` - The picture of the file: upright, at most PressToShape.Core.Images.PictureData.MaxSide pixels on a side and without descriptive data. The work runs on a pool thread.

**Relationships**

- Implemented by `PressToShape.App.Services.PictureImporter`
- Implemented by `PressToShape.App.Tests.CameraTests.Importer`
- Implemented by `PressToShape.App.Tests.GalleryImageImportTests.Importer`
- Implemented by `PressToShape.App.Tests.ImageDropTests.Importer`
- Implemented by `PressToShape.App.Tests.ImageImportTests.FakeImporter`
- Implemented by `PressToShape.App.Tests.IncomingPicturesTests.Importer`
- Implemented by `PressToShape.App.Tests.PasteImageTests.Importer`
- Implemented by `PressToShape.App.Tests.SketchImportTests.FakeImporter`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Tablet.GalleryViewModel`
- Injected into `PressToShape.App.Workspace.ImageImport`
- Injected into `PressToShape.App.Workspace.SvgLoader`

## IProcessRunner (interface)

`internal interface IProcessRunner`

Source: `src/PressToShape.App/Services/IProcessRunner.cs:6-10`

Runs a tool of the system to its end.

**Members**

- `public bool Run(string program, IReadOnlyList<string> arguments)` - Returns whether the tool was found and ended with success.

**Relationships**

- Implemented by `PressToShape.App.Services.ProcessRunner`
- Implemented by `PressToShape.App.Tests.LinuxFileAssociationTests.FakeProcesses`
- Injected into `PressToShape.App.Services.LinuxFileAssociation`

## IRecoveryDialogs (interface)

`internal interface IRecoveryDialogs`

Source: `src/PressToShape.App/Services/IRecoveryDialogs.cs:7-11`

Shows the recovery dialog.

**Members**

- `public Task ShowAsync(RecoveryViewModel viewModel)` - Shows the dialog and returns when it is closed.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaRecoveryDialogs`
- Implemented by `PressToShape.App.Tests.CrashAnnouncementTests.Dialogs`
- Implemented by `PressToShape.App.Tests.EditorShellAutosaveTests.FakeRecoveryDialogs`
- Implemented by `PressToShape.App.Tests.StartWithFilesTests.FakeRecoveryDialogs`
- Injected into `PressToShape.App.Services.FileServices`

## IRecoverySlot (interface)

`internal interface IRecoverySlot : IDisposable`

Source: `src/PressToShape.App/Services/IRecoveryStore.cs:20-29`

The recovery copy of one instance. Disposing it releases the hold and keeps the copy. Safe to use from any thread.

**Members**

- `public void Write(byte[] bytes)` - Replaces the copy. A failed write leaves the previous copy as it was.
- `public void Delete()` - Removes the copy. A copy that cannot be removed is left behind without an error.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalRecoveryStore.Slot`
- Implemented by `PressToShape.App.Tests.FakeSlot`
- Injected into `PressToShape.App.Workspace.AutosaveController`

## IRecoveryStore (interface)

`internal interface IRecoveryStore`

Source: `src/PressToShape.App/Services/IRecoveryStore.cs:7-17`

Where the recovery copies are kept. Lets autosave be tested without a real file system.

**Members**

- `public IRecoverySlot CreateSlot()` - The place for the copy of one running instance. Nothing is created until it is written to.
- `public IReadOnlyList<IOrphanedCopy> ClaimOrphans()` - The copies whose instance no longer runs. Each one is held for the caller until it is disposed, so a second instance that starts meanwhile does not get it. Returns nothing when the store cannot be read.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalRecoveryStore`
- Implemented by `PressToShape.App.Tests.FakeRecoveryStore`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Tablet.TabletShellViewModel`

## ISettingsDialogs (interface)

`internal interface ISettingsDialogs`

Source: `src/PressToShape.App/Services/ISettingsDialogs.cs:7-14`

Shows the settings window: a modal window on the desktop, an overlay inside the layout where there are no windows.

**Members**

- `public Task ShowAsync(SettingsViewModel viewModel)` - Shows the settings and returns when they are closed. The result is not returned: the caller listens to PressToShape.App.ViewModels.Editor.SettingsViewModel.CloseRequested and applies the values only after OK. A dialog closed in any other way counts as Cancel.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaSettingsDialogs`
- Implemented by `PressToShape.App.Services.OverlaySettingsDialogs`
- Implemented by `PressToShape.App.Tests.FakeSettingsDialogs`
- Implemented by `PressToShape.App.Tests.PalettesSettingsPageViewModelTests.FakeSettingsDialogs`
- Injected into `PressToShape.App.Services.FileServices`

## ISystemClipboard (interface)

`internal interface ISystemClipboard`

Source: `src/PressToShape.App/Services/ISystemClipboard.cs:11-27`

The clipboard of the system, as far as images and SVG texts need it. Copied objects stay in the app (PressToShape.App.Workspace.ShapeClipboard). The system clipboard only gets a marker then, so that a picture copied before does not count as the newest any more.

**Members**

- `public Task WriteMarkerAsync(string id)` - Replaces the content by the marker of a copy of objects. A clipboard that cannot be written stays as it is.
- `public Task<bool> WriteTextAsync(string text)` - Replaces the content by a text. Returns false if the clipboard cannot be written.
- `public Task<string?> ReadTextAsync()` - The text on the clipboard, or null if there is none or it cannot be read.
- `public Task<bool> HasPictureAsync()` - Whether a picture or picture files are on the clipboard. False if it cannot be read.
- `public Task<IReadOnlyList<PictureSource>> ReadPicturesAsync()` - The picture or the picture files on the clipboard. Empty if there are none or it cannot be read.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaSystemClipboard`
- Implemented by `PressToShape.App.Tests.CrashReportViewModelTests.TextClipboard`
- Implemented by `PressToShape.App.Tests.PasteImageTests.FakeClipboard`
- Injected into `PressToShape.App.Services.FileServices`
- Injected into `PressToShape.App.ViewModels.Editor.CrashReportViewModel`

## IUriLauncher (interface)

`internal interface IUriLauncher`

Source: `src/PressToShape.App/Services/IUriLauncher.cs:7-11`

Opens an address in the system's browser.

**Members**

- `public Task<bool> OpenAsync(Uri uri)` - Returns false when the system could not open the address. It does not throw.

**Relationships**

- Implemented by `PressToShape.App.Services.AvaloniaUriLauncher`
- Implemented by `PressToShape.App.Tests.FakeUriLauncher`
- Injected into `PressToShape.App.Services.CrashServices`
- Injected into `PressToShape.App.Services.HelpServices`
- Injected into `PressToShape.App.Services.LinkOpener`
- Injected into `PressToShape.App.ViewModels.Editor.CrashReportViewModel`

## IUserFiles (interface)

`internal interface IUserFiles`

Source: `src/PressToShape.App/Services/IUserFiles.cs:4-15`

Plain file access in the user's folders. Failures are thrown.

**Members**

- `public bool Exists(string path)` - _(no documentation)_
- `public byte[] Read(string path)` - _(no documentation)_
- `public void Write(string path, byte[] bytes)` - Writes the file and creates its folder.
- `public void Delete(string path)` - Deletes the file. A missing one is not a failure.

**Relationships**

- Implemented by `PressToShape.App.Services.LocalUserFiles`
- Implemented by `PressToShape.App.Tests.LinuxFileAssociationTests.FakeUserFiles`
- Injected into `PressToShape.App.Services.LinuxFileAssociation`

## IncomingQueue<T> (class)

`internal sealed class IncomingQueue<T> : IIncomingQueue<T>`

Source: `src/PressToShape.App/Services/IncomingQueue.cs:7-33`

The queue of what comes in. Used from the UI thread only.

**Members**

- `public EventHandler? Arrived` - _(no documentation)_
- `public bool HasItems { get; }` - _(no documentation)_
- `public void Add(IReadOnlyList<T> items)` - _(no documentation)_
- `public IReadOnlyList<T> Take()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IIncomingQueue<T>`

## LinkOpener (class)

`internal sealed class LinkOpener`

Source: `src/PressToShape.App/Services/LinkOpener.cs:8-33`

Opens a web address, and shows it in a message when that fails, so it can be copied.

**Members**

- `public LinkOpener(IUriLauncher launcher, IMessageDialogs messages, ILocalizer localizer)` - _(no documentation)_
- `public Task OpenAsync(Uri uri)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Services.IMessageDialogs`
- Depends on (constructor) `PressToShape.App.Services.IUriLauncher`
- Injected into `PressToShape.App.ViewModels.Desktop.AboutViewModel`

## LinuxFileAssociation (class)

`internal sealed class LinuxFileAssociation : IFileAssociation`

Source: `src/PressToShape.App/Services/LinuxFileAssociation.cs:19-191`

The registration on Linux, after the freedesktop.org rules, in the user's data folder. For drawings: a launcher, a file type for *.p2s and two icons. The launcher is the only application of the new type, so no default application has to be set, and removing the files is enough. For SVG files: a second launcher that is not listed in the menus, so that the app is offered for them. The system knows their type already, and no default is set. Both use the app icon, which stays while one of them is there.

**Members**

- `public LinuxFileAssociation(IUserFiles files, IProcessRunner processes, string dataFolder, string? programPath, bool forSvg = false)` - The registration on Linux, after the freedesktop.org rules, in the user's data folder. For drawings: a launcher, a file type for *.p2s and two icons. The launcher is the only application of the new type, so no default application has to be set, and removing the files is enough. For SVG files: a second launcher that is not listed in the menus, so that the app is offered for them. The system knows their type already, and no default is set. Both use the app icon, which stays while one of them is there.
- `public string DataFolder(Func<string, string?> environment, string home)` - The user's data folder by the XDG rules: XDG_DATA_HOME if it is a full path.
- `public bool IsRegistered { get; }` - _(no documentation)_
- `public Task<bool> RegisterAsync()` - _(no documentation)_
- `public Task<bool> UnregisterAsync()` - _(no documentation)_
- `public Task RefreshAsync()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.IProcessRunner`
- Depends on (constructor) `PressToShape.App.Services.IUserFiles`
- Implements `PressToShape.App.Services.IFileAssociation`

## LocalDrawingLibrary (class)

`internal sealed class LocalDrawingLibrary : IDrawingLibrary`

Source: `src/PressToShape.App/Services/LocalDrawingLibrary.cs:13-264`

The drawings as folders: <id>/drawing.p2s with the project file, info.json with the name and the times, and thumb.png. Listing reads only the info files.

**Members**

- `public LocalDrawingLibrary(string folder, TimeProvider? time = null)` - _(no documentation)_
- `public string DefaultFolder { get; }` - The folder in the user's local application data: PressToShape/drawings.
- `public bool HasReopenMarker { get; set; }` - _(no documentation)_
- `public IReadOnlyList<DrawingEntry> List()` - _(no documentation)_
- `public byte[] Read(Guid id)` - _(no documentation)_
- `public Guid Create(string name, byte[] bytes)` - _(no documentation)_
- `public void Write(Guid id, byte[] bytes)` - _(no documentation)_
- `public void SetName(Guid id, string name)` - _(no documentation)_
- `public Guid Duplicate(Guid id, string name)` - _(no documentation)_
- `public void Delete(Guid id)` - _(no documentation)_
- `public byte[]? ReadThumbnail(Guid id)` - _(no documentation)_
- `public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IDrawingLibrary`

## LocalFileStore (class)

`internal sealed class LocalFileStore : IFileStore`

Source: `src/PressToShape.App/Services/LocalFileStore.cs:13-80`

The real file system. Writing goes to a temporary file in the same folder first and then replaces the target, so a failed write cannot damage an existing file. Errors are thrown, the caller shows them to the user. The file work runs on a pool thread, so the calling (UI) thread never waits for the disk.

**Members**

- `public Task<byte[]> ReadAllBytesAsync(string path, long maxBytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_
- `public Task WriteAllBytesAtomicAsync(string path, byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_
- `internal void WriteAllBytesAtomic(string path, byte[] bytes)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IFileStore`

## LocalRecoveryStore (class)

`internal sealed class LocalRecoveryStore : IRecoveryStore`

Source: `src/PressToShape.App/Services/LocalRecoveryStore.cs:13-192`

Recovery copies as files: <id>.p2r with the copy and <id>.lock, which the owner holds open without sharing while it runs. A copy whose lock can be opened has no running owner.

**Members**

- `public LocalRecoveryStore(string folder)` - _(no documentation)_
- `public string DefaultFolder { get; }` - The folder in the user's local application data: PressToShape/recovery.
- `public IRecoverySlot CreateSlot()` - _(no documentation)_
- `public IReadOnlyList<IOrphanedCopy> ClaimOrphans()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IRecoveryStore`

## LocalUserFiles (class)

`internal sealed class LocalUserFiles : IUserFiles`

Source: `src/PressToShape.App/Services/LocalUserFiles.cs:6-21`

The real files.

**Members**

- `public bool Exists(string path)` - _(no documentation)_
- `public byte[] Read(string path)` - _(no documentation)_
- `public void Write(string path, byte[] bytes)` - _(no documentation)_
- `public void Delete(string path)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IUserFiles`

## OverlayCrashDialogs (class)

`internal sealed class OverlayCrashDialogs : ICrashDialogs`

Source: `src/PressToShape.App/Services/OverlayCrashDialogs.cs:9-19`

Shows the crash message for a platform without windows: inside the layout, through a PressToShape.App.ViewModels.Tablet.CrashReportDialogHost.

**Members**

- `public OverlayCrashDialogs(CrashReportDialogHost host)` - _(no documentation)_
- `public Task ShowAsync(CrashReportViewModel viewModel)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.CrashReportDialogHost`
- Implements `PressToShape.App.Services.ICrashDialogs`

## OverlayDocumentSettingsDialogs (class)

`internal sealed class OverlayDocumentSettingsDialogs : IDocumentSettingsDialogs`

Source: `src/PressToShape.App/Services/OverlayDocumentSettingsDialogs.cs:9-16`

Shows the Document Settings dialog for a platform without windows: inside the layout, through a PressToShape.App.ViewModels.Tablet.DocumentSettingsDialogHost.

**Members**

- `public OverlayDocumentSettingsDialogs(DocumentSettingsDialogHost host)` - _(no documentation)_
- `public Task ShowAsync(DocumentSettingsViewModel viewModel)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.DocumentSettingsDialogHost`
- Implements `PressToShape.App.Services.IDocumentSettingsDialogs`

## OverlayExportDialogs (class)

`internal sealed class OverlayExportDialogs : IExportDialogs`

Source: `src/PressToShape.App/Services/OverlayExportDialogs.cs:9-22`

Shows the export dialog for a platform without windows: inside the layout, through an PressToShape.App.ViewModels.Tablet.ExportDialogHost.

**Members**

- `public OverlayExportDialogs(ExportDialogHost host)` - _(no documentation)_
- `public Task ShowAsync(ExportViewModel viewModel)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.ExportDialogHost`
- Implements `PressToShape.App.Services.IExportDialogs`

## OverlayMessageDialogs (class)

`internal sealed class OverlayMessageDialogs : IMessageDialogs`

Source: `src/PressToShape.App/Services/OverlayMessageDialogs.cs:14-84`

The questions and messages for a platform without windows: they are shown inside the layout through a PressToShape.App.ViewModels.Tablet.MessageDialogHost. The texts and the results are the same as in PressToShape.App.Services.AvaloniaMessageDialogs.

**Members**

- `public OverlayMessageDialogs(MessageDialogHost host, ILocalizer localizer)` - _(no documentation)_
- `public Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)` - _(no documentation)_
- `public Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)` - _(no documentation)_
- `public Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)` - _(no documentation)_
- `public Task<string?> AskPaletteNameAsync(string title, string suggested)` - _(no documentation)_
- `public Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)` - _(no documentation)_
- `public Task<PenOnlyChoice> AskPenOnlyAsync()` - _(no documentation)_
- `public Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)` - _(no documentation)_
- `public Task ShowErrorAsync(string message)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.MessageDialogHost`
- Implements `PressToShape.App.Services.IMessageDialogs`

## OverlayNewDocumentDialogs (class)

`internal sealed class OverlayNewDocumentDialogs : INewDocumentDialogs`

Source: `src/PressToShape.App/Services/OverlayNewDocumentDialogs.cs:9-19`

Shows the new document dialog for a platform without windows: inside the layout, through a PressToShape.App.ViewModels.Tablet.NewDocumentDialogHost.

**Members**

- `public OverlayNewDocumentDialogs(NewDocumentDialogHost host)` - _(no documentation)_
- `public Task ShowAsync(NewDocumentViewModel viewModel)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.NewDocumentDialogHost`
- Implements `PressToShape.App.Services.INewDocumentDialogs`

## OverlaySettingsDialogs (class)

`internal sealed class OverlaySettingsDialogs : ISettingsDialogs`

Source: `src/PressToShape.App/Services/OverlaySettingsDialogs.cs:9-19`

Shows the settings for a platform without windows: inside the layout, through a PressToShape.App.ViewModels.Tablet.SettingsDialogHost.

**Members**

- `public OverlaySettingsDialogs(SettingsDialogHost host)` - _(no documentation)_
- `public Task ShowAsync(SettingsViewModel viewModel)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.ViewModels.Tablet.SettingsDialogHost`
- Implements `PressToShape.App.Services.ISettingsDialogs`

## OverwriteChoice (enum)

`internal enum OverwriteChoice`

Source: `src/PressToShape.App/Services/OverwriteChoice.cs:4-14`

The user's answer to the question what to do when the file to save to has changed.

**Members**

- `public Overwrite` - Replace the file.
- `public SaveAs` - Choose another file.
- `public Cancel` - Do not save.

## PaletteClashChoice (enum)

`internal enum PaletteClashChoice`

Source: `src/PressToShape.App/Services/PaletteClashChoice.cs:4-9`

The answer to a palette name that is taken.

**Members**

- `public Replace` - _(no documentation)_
- `public KeepBoth` - _(no documentation)_
- `public Cancel` - _(no documentation)_

## PaletteImportChoice (enum)

`internal enum PaletteImportChoice`

Source: `src/PressToShape.App/Services/PaletteImportChoice.cs:4-9`

What to do with imported colors when the drawing has swatches already.

**Members**

- `public Add` - _(no documentation)_
- `public Replace` - _(no documentation)_
- `public Cancel` - _(no documentation)_

## PenOnlyChoice (enum)

`internal enum PenOnlyChoice`

Source: `src/PressToShape.App/Services/PenOnlyChoice.cs:4-14`

The user's answer to the question whether only the pen shall draw.

**Members**

- `public Dismissed` - The question was closed without an answer.
- `public Yes` - Only the pen draws.
- `public No` - Fingers draw too.

## PickedPaletteTarget (record)

`internal sealed record PickedPaletteTarget : IEquatable<PickedPaletteTarget>`

Source: `src/PressToShape.App/Services/PickedPaletteTarget.cs:8-8`

Where the user wants a palette to be exported.

**Members**

- `public PickedPaletteTarget(string Path, PaletteFormat? Format)` - Where the user wants a palette to be exported.
- `public PaletteFormat? Format { get; init; }` - The file type chosen in the dialog, or null if the platform does not tell it.
- `public string Path { get; init; }` - The picked path or file reference.

## PickedPictures (class)

`internal static class PickedPictures`

Source: `src/PressToShape.App/Services/PickedPictures.cs:9-32`

Picture sources for files that the system hands over as objects: from the clipboard or a drop.

**Members**

- `public PictureSource Source(IStorageFile file)` - _(no documentation)_

## PickedStorageFile (class)

`internal sealed class PickedStorageFile : IPickedFile`

Source: `src/PressToShape.App/Services/PickedStorageFile.cs:9-20`

A file from the platform's file picker, as an PressToShape.App.Services.IPickedFile.

**Members**

- `public PickedStorageFile(IStorageFile file)` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public Task<Stream> OpenReadAsync()` - _(no documentation)_
- `public Task<Stream> OpenWriteAsync()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IPickedFile`

## PictureImportError (enum)

`internal enum PictureImportError`

Source: `src/PressToShape.App/Services/IPictureImporter.cs:8-18`

Why a file cannot become a picture of a drawing.

**Members**

- `public Unsupported` - The content is not a PNG, JPEG or WebP file.
- `public Damaged` - The content starts like a picture but cannot be decoded.
- `public TooLarge` - The file or the picture is larger than the app accepts, or there is not enough memory for it.

## PictureImportResult (record)

`internal readonly record PictureImportResult : IEquatable<PictureImportResult>`

Source: `src/PressToShape.App/Services/IPictureImporter.cs:21-26`

A picture, or why there is none.

**Members**

- `public PictureImportResult(PictureData? Picture, PictureImportError? Error)` - A picture, or why there is none.
- `public PictureImportError? Error { get; init; }` - _(no documentation)_
- `public PictureData? Picture { get; init; }` - _(no documentation)_
- `public PictureImportResult Success(PictureData picture)` - _(no documentation)_
- `public PictureImportResult Failure(PictureImportError error)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Images.PictureData`

## PictureImporter (class)

`internal sealed class PictureImporter : IPictureImporter`

Source: `src/PressToShape.App/Services/PictureImporter.cs:14-169`

Imports pictures with SkiaSharp. A file that is upright and small enough keeps its bytes, only without its descriptive data, so it loses no quality. Another one is decoded, turned, scaled and encoded again in its own format.

**Members**

- `public int MaxFileBytes` - The largest file that is looked at, in bytes.
- `public int MaxSourceSide` - The largest width or height of a picture that is decoded to be scaled down.
- `public Task<PictureImportResult> ImportAsync(byte[] file, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IPictureImporter`

## PictureSampler (class)

`internal static class PictureSampler`

Source: `src/PressToShape.App/Services/PictureSampler.cs:11-55`

Reads the color of a picture as an image shows it.

**Members**

- `public Color? ColorAt(ImageShape image, double x, double y)` - The color of the image at a point of the document, with crop, flip and rotation applied. null where the picture is fully transparent, and for a picture that cannot be decoded. A point outside the box takes the nearest pixel of the edge.

## ProcessAppLauncher (class)

`internal sealed class ProcessAppLauncher : IAppLauncher`

Source: `src/PressToShape.App/Services/ProcessAppLauncher.cs:10-46`

Starts the running program again, as a process of its own.

**Members**

- `public ProcessAppLauncher(Action<ProcessStartInfo> start, Func<string, string?> environment, string? programPath)` - Starts the running program again, as a process of its own.
- `public ProcessAppLauncher()` - _(no documentation)_
- `public string? ProgramPath(Func<string, string?> environment, string? runningPath)` - The file that starts this app again. Inside an AppImage the running file is in a mounted folder that goes away with the process, so it is the image itself.
- `public bool OpenInNewWindow(string path)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IAppLauncher`

## ProcessRunner (class)

`internal sealed class ProcessRunner : IProcessRunner`

Source: `src/PressToShape.App/Services/ProcessRunner.cs:9-43`

Runs the real tools.

**Members**

- `public bool Run(string program, IReadOnlyList<string> arguments)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IProcessRunner`

## StorageFileRegistry (class)

`internal sealed class StorageFileRegistry`

Source: `src/PressToShape.App/Services/StorageFileRegistry.cs:12-52`

Remembers the files that the platform's file picker returned, and hands out a text reference for each. The rest of the app works with file paths as text, but the Android picker gives no path, only a handle. A reference looks like storage:<id>/<file name>, so code that shows "the name after the last slash" shows the real file name. References only live as long as the app runs.

**Members**

- `public string Register(IStorageFile file)` - Remembers a file from the platform's file picker and returns its reference.
- `public string Register(IPickedFile file)` - Remembers a picked file and returns its reference.
- `public void Unregister(string reference)` - Forgets the file of a reference, so its platform handle can be released. A reference that is unknown, or no reference, does nothing.
- `public bool IsReference(string path)` - Whether a path is a reference of this registry. Such a name is the user's choice in the system picker and is never changed by the app.
- `public bool TryGet(string reference, out IPickedFile? file)` - Finds the file of a reference that PressToShape.App.Services.StorageFileRegistry.Register gave out.

**Relationships**

- Injected into `PressToShape.App.Services.AvaloniaFileDialogs`
- Injected into `PressToShape.App.Services.StorageFileStore`

## StorageFileStore (class)

`internal sealed class StorageFileStore : IFileStore`

Source: `src/PressToShape.App/Services/StorageFileStore.cs:14-133`

Reads and writes the files that the user picked (see PressToShape.App.Services.StorageFileRegistry). A picked file cannot be replaced through a temporary file, because the app has no access to its folder, and opening it for writing empties it at once. So a write first reads the old content, and if the write fails the old content is written back. If the app is killed in the middle of a write, the file can stay cut short. Errors of the platform are passed on as System.IO.IOException, so callers handle them like any other file error.

**Members**

- `public StorageFileStore(StorageFileRegistry registry)` - _(no documentation)_
- `public Task<byte[]> ReadAllBytesAsync(string path, long maxBytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_
- `public Task WriteAllBytesAtomicAsync(string path, byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_
- `public void Release(string path)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.App.Services.StorageFileRegistry`
- Implements `PressToShape.App.Services.IFileStore`

## TextFonts (class)

`internal static class TextFonts`

Source: `src/PressToShape.App/Services/TextFonts.cs:9-58`

Turns the font settings of a text into the typeface Avalonia draws with.

**Members**

- `public Typeface TypefaceFor(string name, bool bold, bool italic)` - The typeface for the font settings. A font that is on the system but that Avalonia cannot use (for example a Type 1 font such as "Courier 10 Pitch") would throw when text is laid out or drawn, so the default font is used for it instead. The name in the document is not changed.
- `public bool IsUsable(string name, bool bold, bool italic)` - Whether Avalonia can make a glyph typeface for the font in this style. The answer is remembered.
- `public FontFamily FamilyFor(string name)` - _(no documentation)_
- `internal FontFamily FamilyFor(string name, bool bundledAvailable)` - The family for the name, given whether the bundled font is registered.

## UnsavedChoice (enum)

`internal enum UnsavedChoice`

Source: `src/PressToShape.App/Services/UnsavedChoice.cs:4-14`

The user's answer to the question what to do with unsaved changes.

**Members**

- `public Save` - Save the changes, then go on.
- `public DontSave` - Throw the changes away and go on.
- `public Cancel` - Do not go on.
