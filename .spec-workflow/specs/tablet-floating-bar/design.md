# Design Document

## Overview

A new bar in the tablet shell shows parts of what the Properties panel already knows. It gets its values and actions from
`PropertiesViewModel` and `NodeEditor`, so there is no second copy of the rules.

## Steering Document Alignment

UI only, in `PressToShape.App` (`structure.md`). No Core change and no new packages.

## Code Reuse Analysis

- `PropertiesViewModel`: `Fill`, `Stroke`, `StrokeWidth`, `OpacityPercent`, the brush fields, `FontSize`, bold, italic, alignment,
  the opacity drag (`Begin/Preview/End`).
- `NodeEditor`: node types, segments, delete, `TypeOfSelection`.
- `ColorPickerView` in a flyout, as in the panel. `NumberFieldViewModel` for typed values.
- `TabletPanelViewModel.Open` for "More". The style `floatingBar`.

## Components and Interfaces

### FloatingBarViewModel (`ViewModels/Tablet/FloatingBarViewModel.cs`)
- `Content`: None, Node, Brush, Text, Object or NextShape, chosen by the table of R1.3. Each control has a `Show…` property; fill,
  stroke, width and opacity follow `ShowAppearance` and `ShowFillAndStroke` of the panel.
- `IsVisible`: content not None, and no drag, crop, Simplify, ring menu or open Properties panel. (The ring menu would lie under
  the bar.)
- `MoreCommand`: expands the section that matches the content, opens the panel and asks the Properties view to scroll to it.
- Node buttons call `NodeEditor` directly, with both node tools; the panel is unchanged.

### BarNumberViewModel (`ViewModels/Tablet/BarNumberViewModel.cs`)
- A label, a `NumberFieldViewModel`, the slider range, and `Begin/Preview/End`.
- Ranges: stroke width 0–100, font size 6–200, opacity and smoothing 0–100, brush width 1–200. Typed values have the field's range.

### PropertiesViewModel (new part `PropertiesViewModel.Drag.cs`)
- Drag support like the one for opacity, for stroke width and font size: preview on the canvas, one step at the end. With nothing
  selected the values go to the defaults. Brush width and smoothing are preferences and have no history.

### Brush content
- Width and color go to the brush. With one selected line they also change that line, as one step: its stroke width, and its
  stroke color. The color also becomes the default stroke, which the next stroke takes.
- The color field is its own `ColorFieldViewModel`, so the panel's fields keep their meaning.

### TextEditorControl
- Focus that moves into the floating bar or one of its popups does not end the editing (R5.2). An attached property marks these
  controls; buttons of the bar are also not focusable.
- A press on a button that takes no focus moves it to the view behind the bar, and so does closing a popup. The editor then takes
  the focus back.

### Formatting the edited text (found in the device check)
The canvas draws a draft of the edited text. So far a format change only reaches selected texts and the settings for the next
text, so the draft stays as it was.
- While a text is edited, font size, bold, italic, alignment and text color change the draft, as a whole (a text has one format),
  and show at once. The settings are also remembered for the next text, as before.
- `TextEditSession` takes the format and the fill, and counts them as a change. `TextEditResult` applies them with the content, so
  ending the edit records one step for both, and the recovery copy has them.
- A point text is measured again after a format change.
- The rule is in `PropertiesViewModel`, so it holds for the panel too. On desktop, pressing into the panel ends the editing first,
  so nothing changes there.
- Tests: each setting on a new and on an existing text; one undo step; an edit that only changes the format is recorded.

### FloatingBarView (`Views/Tablet/FloatingBarView.axaml`)
- In `TabletShellView`, in the canvas cell, top center. Number and color buttons open flyouts; a canvas press closes a flyout and
  is used up by it (R6.4).
- Sizes and colors from `Theme.axaml`; touch-sized buttons.

## Data Models

None. Nothing is saved.

## Error Handling

1. **The selection changes while a popup is open** (undo, a key): the popup closes; a running preview is dropped.
2. **Text that is not a number or out of range:** the field reverts, as in the panel.

## Testing Strategy

- **View models:** the content and visibility table; each command; brush with and without a selected line as one step; drags give
  one step; More opens the panel at the right section.
- **Headless:** the bar shows in the tablet shell and not on desktop; a text edit survives using the bar.
- **Device:** adb for taps and popups (also that the closing tap draws nothing); the owner tries it with the pen.
