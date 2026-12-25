# Appearance

The **Appearance** section of the Properties panel sets **Fill**, **Stroke**, **Stroke width**, the stroke's ends and corners, and **Opacity** of the selection. With nothing selected, it sets what new shapes get.

## Line ends and corners

The two buttons below **Stroke width** set **Stroke cap** (how open lines end: **Flat**, **Round** or **Square**) and **Stroke join** (how corners look: **Sharp**, **Round** or **Beveled**). A square end reaches half the stroke width past the end point, as a round one does. Each button pictures the current choice, or a dash if the selected shapes differ.

## Copy and paste an appearance

**Edit > Copy Appearance** (`Ctrl+Alt+C`) takes the look of the selected shape, text or live shape: fill, stroke, stroke width, cap, join and opacity. **Edit > Paste Appearance** (`Ctrl+Alt+V`) gives it to everything that is selected. In a group or mirror each shape inside gets it, and in a generator its source shapes. Locked and hidden objects stay as they are.

A group, mirror, generator or mask group has no single look to copy: double-click into it and select one shape. The copied look is kept apart from copied objects and stays until the app is closed. Both commands are in the desktop layout only.

## Colors

Click the **Fill** or **Stroke** swatch to open the color picker. You can type a hex value (`#RRGGBB`, or `#RRGGBBAA` with transparency) in the field below the picker, reuse one of the **Recent colors**, or use **Pick from canvas**.

A checkerboard behind a color means that it is partly or fully transparent.

The **Palette** belongs to the document. **Add to palette** keeps the current color. Click a swatch to use it as fill, or `Shift`+click to use it as stroke.

## Eyedropper

Choose the Eyedropper (`I`) and click a shape to give the selection its fill color. `Shift`+click sets the stroke instead. `Ctrl`+click takes the whole gradient of a shape.

## Gradients

Set **Fill type** or **Stroke type** to **Linear gradient** or **Radial gradient**. Then edit the colors on the stop bar: add, move, recolor and delete stops.

![A linear gradient: its line on the canvas and its stops in the Properties panel](images/appearance-gradient.png)

With the **Gradient** tool (`G`), drag across a selected shape to set the direction, or drag the handles. `Shift` keeps the line in steps of 45 degrees. The **Gradient of** switch chooses between fill and stroke.
