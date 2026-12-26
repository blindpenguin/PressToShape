# Design Document

## Overview

One saved switch, read by the canvas view model. While it is on, a finger press no longer reaches the tool when it lands;
it is remembered and, if it turns out to be a tap, replayed when the finger lifts. A first pen press raises the question.

## Steering Document Alignment

`tech.md` and `structure.md`: the rules live in view models and are tested without a UI. No new packages.

## Code Reuse Analysis

- `SnapPreferences`: the pattern for a saved switch with a `Changed` event.
- `TouchGestureTracker` and `ApplyTouch`: one finger, second finger and cancel are already told apart.
- The claimed press of `tablet-panel` (`CanvasAreaViewModel.PressGuard`): a press that starts nothing.
- `WatchLongPress` / `Tick`: ring menu and the eyedropper's long press.
- `IMessageDialogs` / `MessageDialogViewModel`: the question, on both layouts.
- `StatusBarViewModel`, `MenuBarViewModel`, `SettingsViewModel`: where the other switches are.

## Components and Interfaces

### `PenPreferences` (new, `Workspace/`)
`bool PenOnly` (effective value, false when unset), `bool IsDecided` (a value is stored), `Changed`. Stored as
`AppSettings.PenOnly`. Writing the value the user already sees does not store anything, so OK in the settings window
without touching the switch keeps the question open. Lives in `EditorState` next to `Snapping`.

### `PenQuestion` (new, `ViewModels/Editor/`)
`bool TakesPenPress()`: true when undecided and not yet asked in this run; it then asks with
`IMessageDialogs.AskPenOnlyAsync()`, which returns `Yes`, `No` or `Dismissed`. Yes and No are stored, Dismissed is not.
Errors are handled as for the other background commands of the shell.

### `CanvasAreaViewModel` (new partial file `CanvasAreaViewModel.Pen.cs`)
- **Pen press:** if `PenQuestion.TakesPenPress()`, the press is claimed (no panel dismiss, no tool action, no focus
  change).
- **Finger press while `PenOnly`:**
  - **Hand tool:** unchanged.
  - **Every other tool:** nothing starts. The position is kept and the long press is watched (ring with Select, gradient
    with the Eyedropper or a color pick; both already decided by `WatchLongPress` / `Tick`).
  - **Move:** beyond the tap distance it is no longer a tap, and the long press is cancelled.
  - **Release of a tap:**
    - panel claims it: `Dismiss()` (R4.2);
    - Select, Direct Select, Node, Zoom, Eyedropper, or a color pick: `PointerPressed` and `PointerReleased` at the press
      position, so it is exactly a click without a move; then the double-tap count, for Select only;
    - drawing tools, Width, Gradient: nothing.
  - **Nothing is replayed** while a text is being typed, a crop is active, or another pointer is dragging.
  - **Second finger or cancel:** the finger is forgotten, nothing is aborted.
- `bool TakesFocus(InputPointerType)` replaces the view's use of `ClaimsPress`: false for a claimed press and for a finger
  while `PenOnly` (except Hand), so typed text is not committed.

The eyedropper's long press needs the pending pick that a press sets up. For it the long press replays the press first,
then takes the gradient.

### `CanvasAreaView`
`OnRulerPressed` ignores a finger while `PenOnly` (R3.9).

### Switches
- `SettingsViewModel.PenOnly`, a check box on the Canvas page; Restore defaults sets it off.
- `StatusBarViewModel.PenOnly`, a toggle in both status bar views (icon `FountainPenTip`).
- Desktop View menu item next to the snapping items.

### Texts
"Draw with the pen only" (switch, menu, tooltip). Question: title "Draw with the pen only?", message "Fingers then move the
view and pick things, and only the pen draws. You can change this in the Canvas settings or with the button in the status
bar.", buttons "Yes" and "No". German in `de.po`.

## Data Models

`AppSettings.PenOnly` (raw JSON, missing means never decided).

## Error Handling

1. **Settings file damaged or unwritable:** as for the other switches, the default applies.
2. **Question closed with Back or Escape:** `Dismissed`. The tablet's Back already closes the topmost dialog; the desktop
   dialog gets an Escape key binding that closes with the cancel result.
3. **Switch flipped while a finger is down:** the press keeps the rule it started with.

## Testing Strategy

- `PenPreferencesTests`: unset, stored, damaged, writing the effective value.
- `PenQuestionTests`: asks once, stores Yes and No, not Dismissed.
- `CanvasAreaViewModelPenOnlyTests`: per tool, a finger drag changes nothing; taps select without moving; double-tap; ring;
  gradient pick; Hand pans; two fingers; panel; typed text kept; off means today's behavior; pen and mouse unchanged.
- Settings, status bar and menu view model tests; translation and manual tests as they exist.
- Desktop manual page and screenshots are updated.
- On the tablet with `adb` (`input tap`, `swipe`, `stylus`): question, finger and pen behavior. Two fingers, a real palm
  and the pen screen of a desktop computer are **not** tested by me.
