# PressToShape.App

Project: PressToShape.App

## AppLayout (class)

`internal static class AppLayout`

Source: `src/PressToShape.App/AppLayout.cs:24-143`

Chooses the layout, in this one place, by the kind of application: an application with a window (Linux, Windows) shows the desktop layout, an Android activity shows the tablet layout. The two layouts share the document, the tools and the file logic, and differ in the shell around them. The choice takes what it needs as arguments, so it can be tested without the real settings file.

**Members**

- `public void Choose(IApplicationLifetime? lifetime, ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IReadOnlyList<string>? arguments = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)` - _(no documentation)_
- `internal Func<Control> TabletFactory(ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, IDrawingLibrary? drawings = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)` - The call that builds the tablet layout when the activity asks for its view. Nothing is built before that.
- `internal TabletShellView CreateTabletShell(ISettingsStore settings, ILocalizer localizer, Func<Action?> exitRequested, IRecoveryStore? recovery = null, IDrawingLibrary? drawings = null, ResumeHooks? resume = null, IIncomingQueue<PictureSource>? incoming = null, ICamera? camera = null, IPaletteStore? palettes = null, ICrashReportStore? crashes = null, Func<string, bool>? share = null, IIncomingQueue<SharedDrawing>? incomingDrawings = null)` - _(no documentation)_

## PressToShapeApp (class)

`public partial class PressToShapeApp : Application`

Source: `src/PressToShape.App/PressToShapeApp.axaml.cs:18-151`

_(no documentation)_

**Members**

- `public long MaxPictureBytes` - The largest picture file that is taken. A head need not read more of one.
- `public PressToShapeApp()` - _(no documentation)_
- `internal PressToShapeApp(ISettingsStore settingsStore)` - For tools that run the real application without touching the user's settings file.
- `public Action? ExitRequested { get; set; }` - Ends the app. The Android head sets it to the call that finishes the activity. It is read when the user leaves the app, so the head can set it after the layout was created. The desktop layout closes its window and does not use it.
- `public string? ResumeState { get; set; }` - The text the Android head kept when the system ended the app, or null. It is taken once, when the layout starts.
- `public IReadOnlyList<string> StartArguments { get; set; }` - The command line of the desktop head. It is read when the layout is built.
- `public Func<string?>? CaptureResumeState { get; private set; }` - Gives the text for the Android head to keep, or null when there is nothing to come back to.
- `public void Initialize()` - _(no documentation)_
- `public void OnFrameworkInitializationCompleted()` - _(no documentation)_
- `public Func<Task<SharedPicture?>>? TakePhoto { get; set; }` - Takes a photo. The Android head sets it before the layout is created, if there is a camera app. The result is null if the user cancelled.
- `public Func<string, bool>? ShareText { get; set; }` - Offers a text to other apps. The Android head sets it. The result is false if nothing could take it.
- `public void ReceivePictures(IReadOnlyList<SharedPicture> pictures)` - The Android head hands over pictures that another app shared. They wait until the layout can take them. Called on the UI thread.
- `public long MaxDrawingBytes` - The largest drawing that is taken. A head need not read more of one.
- `public void ReceiveDrawings(IReadOnlyList<SharedDrawing> drawings)` - The Android head hands over drawings that another app asked to open. Called on the UI thread.

**Relationships**

- Depends on (constructor) `PressToShape.App.Settings.ISettingsStore`

## SharedDrawing (record)

`public sealed record SharedDrawing : IEquatable<SharedDrawing>`

Source: `src/PressToShape.App/SharedDrawing.cs:7-7`

A drawing that another app asked this app to open.

**Members**

- `public SharedDrawing(string Name, byte[]? Content, bool IsTooLarge = false)` - A drawing that another app asked this app to open.
- `public byte[]? Content { get; init; }` - The file, or null if it could not be read.
- `public bool IsTooLarge { get; init; }` - Whether it was not read because it is larger than a drawing may be.
- `public string Name { get; init; }` - The file name, or an empty text if the other app did not tell it.

## SharedPicture (record)

`public sealed record SharedPicture : IEquatable<SharedPicture>`

Source: `src/PressToShape.App/SharedPicture.cs:7-7`

A picture that another app shared, as a platform head read it.

**Members**

- `public SharedPicture(string Name, byte[]? Content, bool IsTooLarge = false)` - A picture that another app shared, as a platform head read it.
- `public byte[]? Content { get; init; }` - The content of the file, or null if it could not be read.
- `public bool IsTooLarge { get; init; }` - Whether it was not read because it is larger than PressToShape.App.PressToShapeApp.MaxPictureBytes.
- `public string Name { get; init; }` - The file name, or an empty text if there is none.

## ViewLocator (class)

`internal class ViewLocator : IDataTemplate`

Source: `src/PressToShape.App/ViewLocator.cs:12-37`

Given a view model, returns the corresponding view if possible.

**Members**

- `public Control? Build(object? param)` - _(no documentation)_
- `public bool Match(object? data)` - _(no documentation)_
