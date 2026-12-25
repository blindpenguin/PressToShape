# Design Document

## Overview

Four parts:

1. **Manual:** Markdown pages in `docs/manual/`, built by Zensical.
2. **Publishing:** one reusable workflow that checks on push and deploys from the nightly.
3. **App:** Help menu commands, a link opener, an About dialog and a version stamp.
4. **Screenshots:** a developer tool that renders the real desktop shell headlessly.

## Steering Document Alignment

### Technical Standards (tech.md)
- MVVM as usual: view models reach the browser and the dialog through interfaces in `Services/`.
- The app makes no network access. It hands a fixed address to the system browser.
- New dependency: Zensical 0.1.8 (Python, build of the manual only). No new NuGet package: the tool uses `Avalonia.Headless`, `Avalonia.Skia` and `Avalonia.Fonts.Inter`, which are already in `Directory.Packages.props`.
- `tech.md` (dependency, publishing) and `structure.md` (new folders and projects) get matching entries through the steering approval flow.

### Project Structure (structure.md)

```
mkdocs.yml                              site configuration (docs_dir: docs/manual)
docs/requirements-manual.txt            zensical==0.1.8
docs/manual/*.md                        the pages
docs/manual/images/*.png                rendered screenshots
docs/manual/samples/*.p2s               sample documents for the screenshots
scripts/check-manual.py                 missing-image check
tools/PressToShape.Screenshots/         renders the screenshots
tests/PressToShape.Screenshots.Tests/
.github/workflows/manual.yml
```

## Code Reuse Analysis

- `MenuBarViewModel`: the two existing Help items get commands and User Manual is added. A `HelpMenuCommands` record follows `FileMenuCommands` and `MaskMenuCommands`.
- `IMessageDialogs.ShowErrorAsync`: reports a link that could not be opened.
- `SettingsWindow` / `AvaloniaSettingsDialogs`: pattern for the About window.
- `ToolDefinitions.All` and `MenuBarViewModel.Menus`: the source for the shortcut test.
- `RepoPaths` (App tests): finds the shortcut page.
- `ProjectFile.Read` and `EditorState` (`ReplaceDocument`, `SetSelection`, `EnterGroup`, `ActiveTool`): set up each screenshot.
- `tools/PressToShape.CursorImages`: pattern for a tool with committed output.

## Architecture

```mermaid
graph TD
    Menu[Help menu / F1] --> Help[DesktopShellViewModel help commands]
    Help --> Launcher[IUriLauncher]
    Help --> About[IAboutDialogs]
    About --> AboutVM[AboutViewModel]
    AboutVM --> Launcher
    Tool[Screenshots tool] --> Shell[DesktopShellViewModel + DesktopShellView]
    Tool --> Images[docs/manual/images]
    Nightly[nightly.yml] --> Manual[manual.yml] --> Pages[GitHub Pages]
```

## Components and Interfaces

### Links (`Services/`)
- `AppLinks`: static class with the only addresses the app opens: manual (`https://blindpenguin.github.io/PressToShape/`), shortcuts (`.../shortcuts/`), repository, third-party notices.
- `IUriLauncher`: `Task<bool> OpenAsync(Uri uri)`.
- `AvaloniaUriLauncher`: uses the main window's `Launcher`. No window or an exception gives `false`.
- `LinkOpener`: opens through `IUriLauncher`; on `false` calls `ShowErrorAsync` with a translated message containing the address. Used by the Help commands and the About dialog (R5.4).
- `MessageDialogView`: the message becomes a `SelectableTextBlock`, so the address can be copied. This applies to all message dialogs.

### Help menu
- `HelpMenuCommands(UserManual, Shortcuts, About)`, optional in `MenuBarViewModel`; without it the items stay disabled, so the tablet and existing tests are unaffected.
- `DesktopShellViewModel` takes an optional `HelpServices(IUriLauncher, IAboutDialogs)`, supplied by `AppLayout`.
- `DesktopShellView`: `KeyBinding` for F1. The menu item shows `F1`.

### About dialog
- `ViewModels/Desktop/AboutViewModel`: name, version, license notice, commands for the three links.
- `Views/Desktop/AboutWindow`, `Services/IAboutDialogs` and `AvaloniaAboutDialogs`.
- The icon is `packaging/presstoshape.png`, linked into the App project as an `AvaloniaResource` (no copy).

### Version (R6.3, R6.4)
- The App project adds `AssemblyMetadata("NightlyTag")` only when the MSBuild property `NightlyTag` is set.
- `AppVersion` reads it; without it the text is the translated "development build". `InformationalVersion` is not used, because the SDK fills it for local builds too.
- `nightly.yml` passes `-p:NightlyTag=$tag` to the desktop publish.

### Screenshots tool
- `PressToShapeApp` gets an internal constructor taking an `ISettingsStore`, so the tool runs the real themes and styles without touching the user's settings.
- Headless platform with Skia drawing, dark theme, English, Inter font, fixed window size 1440×900 at scale 1. No autosave, no recovery, stub file dialogs.
- `Shots`: a list of `(name, sample, setup)`; `setup` selects objects, the tool or the panel tab. A shot can crop to one region.
- `dotnet run --project tools/PressToShape.Screenshots -- generate` writes all images and removes images that no shot produces.
- `InternalsVisibleTo` for the tool in the App project.

### Shortcut page and test (R4)
- `docs/manual/shortcuts.md` has two checked tables between markers (`<!-- shortcuts:menu -->`, `<!-- shortcuts:tools -->`, `<!-- /shortcuts -->`), with rows such as `| File > Save | Ctrl+S |`. A third, hand-written section lists canvas keys and mouse actions.
- `ShortcutPageTests` builds the menu, collects every item with a gesture (path without mnemonic underscores) and every tool key, and requires the sets to equal the table rows.

### Site and publishing (R2)
- `mkdocs.yml`: navigation, search, light/dark switch, `strict: true`. One version, no version selector.
- `scripts/check-manual.py`: fails when a referenced image does not exist. Zensical documents link and anchor checks but not image checks.
- `manual.yml` runs the check and `zensical build --strict`.
  - On push and pull request touching `docs/manual/**`, `mkdocs.yml`, the requirements file or the script: build only.
  - Called from the nightly (`workflow_call`, inputs `ref` and `deploy`): build, upload and `deploy-pages`.
- A separate workflow is needed for the CI check, because `ci.yml` ignores `docs/**` and `*.md`.
- `nightly.yml`: the release job outputs the commit it built; a `manual` job after it calls `manual.yml` with that commit, with `contents: read`, `pages: write` and `id-token: write`.
- `site/` is added to `.gitignore`.

## Data Models

```
Shot
- Name: string        (file name of the image)
- Sample: string      (file in docs/manual/samples)
- Setup: action on the shell view model
- Crop: region, optional
```

## Error Handling

1. **Browser cannot be opened:** message dialog with the address. Limit: if the system reports success but no browser appears (possible with `xdg-open`), the app cannot detect it.
2. **Sample file missing or invalid:** the tool names the file and exits with 1, leaving existing images unchanged.
3. **Manual build fails on push:** the `manual.yml` run is red; nothing is published.
4. **Publishing fails in the nightly:** the release already exists; the run is red. "Re-run failed jobs" publishes the same commit again.

## Testing Strategy

### Unit Testing (App)
- `LinkOpener`: success, failure shows the dialog with the address.
- Help menu: three enabled items, F1 gesture, each opens the right address or the dialog; disabled without `HelpServices`.
- `AboutViewModel` and `AppVersion`: with and without a tag.
- `ShortcutPageTests`. German entries are covered by `TranslationConsistencyTests`.

### Headless UI
- F1 reaches the command; the About window loads.

### Screenshots tool tests
- Every image referenced by a page has a shot, and every shot is referenced.
- Rendering one shot twice gives identical bytes (R3.4).

### By hand
- Open each link on Linux, build the site locally, and view the first published site after enabling Pages. The Windows link opening is checked by the owner.
