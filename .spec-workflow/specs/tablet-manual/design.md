# Design Document: Tablet chapter of the manual

## Overview

The screenshot tool learns a second layout: it shows the real `TabletShellView` in a headless window of 1280x800 and
drives it through `TabletShellViewModel`. Three new Markdown pages use the pictures. The app does not change.

## Code Reuse Analysis

- `ScreenshotRenderer`: headless start, `Settle`, `Capture`, `FixedSettingsStore`.
- `ShotRenderer`: sample reading, cropping, the all-or-nothing `Generate`.
- `AppLayout.CreateTabletShell` as the model for the wiring. It is not called: it uses Android's file registry and the
  overlay dialogs, which the pictures do not need. The tool builds the shell with the same public constructor, as the
  view tests do.
- `IDrawingLibrary`: the tool implements it in memory. `InternalsVisibleTo` for the tool exists already.

## Components

### Shots (`Shot.cs`, `Shots.cs`)
- `Shot(Name, Sample)` becomes the base record, with `DesktopShot(Setup, Crop, Dialog)` (today's record) and
  `TabletShot(Setup, Crop)`, where `Setup` is an `Action<TabletShellViewModel>`.
- `Sample` of a tablet shot is the drawing that is open. A gallery shot shows the gallery instead.

### `SampleLibrary` (new)
An in-memory `IDrawingLibrary` filled from `docs/manual/samples`: every sample under a readable fixed name ("Landscape",
"Gradient", ...) with a fixed local time, so the date texts are the same on every machine. Writes stay in memory.

### `ScreenshotRenderer.RenderTablet`
1. Build the shell with `FixedSettingsStore`, the sample library and headless services; show the view in a window.
2. Wait for the gallery listing and `Gallery.Thumbnails` by pumping the dispatcher.
3. For an editor shot, open the sample through its gallery item, the way a tap does.
4. Run `Setup`, settle, capture, then `ReleaseAutosave` and close.

The settings have **Draw with the pen only** on, so Shift and Alt are in the picture.

### Pictures

| Name | Shows |
|---|---|
| `tablet-gallery` | the gallery |
| `tablet-gallery-select` | select mode with two ticks |
| `tablet-screen` | landscape drawing, a shape selected, bar over the canvas |
| `tablet-tool-menu` | the tool menu open |
| `tablet-actions` | the actions panel open |
| `tablet-layers` | the Layers panel over the canvas |
| `tablet-knife` | the knife with a gap, the strip while cutting |

### Pages
- `tablet-getting-started.md`, `tablet-screen.md`, `tablet-pen.md`, directly in `docs/manual/` (the image test reads
  only that folder). `mkdocs.yml` gets a "Tablet" section after "Getting started".
- `index.md` names both layouts and links the section; `limitations.md` gets a tablet part; `drawing.md` keeps a short
  Shift and Alt note with a link to `tablet-pen.md`.
- `.claude/rules/user-manual.md`: the rule names desktop and tablet.

## Error Handling

A missing or unreadable sample fails the whole run with its name, as today. A tablet shot whose drawing does not open
(no item, or the gallery stays open) fails the run too, instead of writing a wrong picture.

## Testing Strategy

- `ShotTests`: the two existing image-list tests cover the new shots. Add: a tablet shot rendered twice gives the same
  bytes (the gallery one, which has dates and thumbnails); `SampleLibrary` reads no folder but the samples.
- Every new picture is looked at once; page statements are checked against the code.
- `zensical build --strict` for links and images, if the pinned version can be installed; otherwise CI's nightly build
  is the first check, and this is reported.
