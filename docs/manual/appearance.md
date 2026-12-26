# Appearance

The **Appearance** section of the Properties panel sets **Fill**, **Stroke**, **Stroke width**, the stroke's ends and corners, and **Opacity** of the selection. With nothing selected, it sets what new shapes get: set fill, stroke and stroke width first, then draw. These presets are not saved when the app closes. The brush keeps its own width, new text has no stroke, and opacity can only be set on a selection.

## Line ends and corners

The first two buttons below **Stroke width** set **Stroke cap** (how open lines end: **Flat**, **Round** or **Square**) and **Stroke join** (how corners look: **Sharp**, **Round** or **Beveled**). A square end reaches half the stroke width past the end point, as a round one does. Each button pictures the current choice, or a short dash if the selected shapes differ.

The third button, **Dashes**, breaks the stroke up:

| Choice | Looks |
|---|---|
| **Solid** | An unbroken line, as new shapes start. |
| **Dashed** | Dashes four stroke widths long with gaps of two. |
| **Dotted** | Round dots, two stroke widths apart, whatever the cap is. |
| **Dash-dot** | A dash and a dot in turn. The dot is round with a round cap and square otherwise. |
| **Custom** | Your own **Dash** and **Gap**, in the fields that appear below the buttons (0.1 to 100). |

All lengths are multiples of the stroke width, so a thicker line keeps its look. A round or square cap also ends every dash, which makes the dashes longer and the gaps shorter.

## Copy and paste an appearance

**Edit > Copy Appearance** (`Ctrl+Alt+C`) takes the look of the selected shape, text or live shape: fill, stroke, stroke width, cap, join, dashes and opacity, and from a path its [width points](drawing.md#line-width). **Edit > Paste Appearance** (`Ctrl+Alt+V`) gives it to everything that is selected. In a group or mirror each shape inside gets it, and in a generator its source shapes. Locked and hidden objects stay as they are. Width points go to every path, rectangle and ellipse, at the same share of its length; a copy of a path without any removes them, and a copy of a rectangle, ellipse or text leaves them as they are.

A group, mirror, generator or mask group has no single look to copy: double-click into it and select one shape. The copied look is kept apart from copied objects and stays until the app is closed. Both commands are in the desktop layout only.

## Colors

Click the **Fill** or **Stroke** swatch to open the color picker. You can type a hex value (`#RRGGBB`, or `#RRGGBBAA` with transparency) in the field below the picker, reuse one of the **Recent colors**, use **Pick from canvas**, or choose **None**. The middle tab of the picker shows the swatches of the drawing.

On the desktop, the two squares below the tools show the same fill and stroke: the filled square is the fill, the ring is the stroke, and `?` means that the selected shapes differ. Click one to open the same color picker. **Swap fill and stroke** exchanges the two, and **Reset colors** brings back the colors the app starts with; both leave the stroke width as it is.

A checkerboard behind a color means that it is partly or fully transparent.

The **Palette** belongs to the document. A new drawing starts with a copy of your default palette; a file you open has the swatches it was saved with. **Add to palette** keeps the current color. Click a swatch to use it as fill, or `Shift`+click to use it as stroke.

The **Palette options** button under the **Palette** label has these commands:

- **Load palette** copies a [stored palette](#stored-palettes) into the drawing. If the drawing already has swatches, choose **Add** or **Replace**.
- **Save palette…** stores the swatches of the drawing under a name, so that you can load them in other drawings.
- **Import palette…** reads a GIMP palette (`.gpl`) or a list of hex colors (`.hex`), for example one downloaded from [Lospec](https://lospec.com/palette-list). If the palette already has swatches, choose **Add** to keep them and add the new colors, or **Replace** to use only the colors of the file. A file with more than 256 colors, or with a line that is not a color, is not imported.
- **Export palette…** saves the swatches as `.gpl` or `.hex`. The ending of the file name decides the format. GPL has no transparency, so transparent colors become opaque there; HEX keeps it. On a tablet the suggested name ends in `.gpl`: change it to `.hex` to get a hex list.

## Stored palettes

Stored palettes are kept on your device and are there in every drawing. **Default** is built in: 32 colors that you can duplicate, but not change.

Manage them in **Preferences** (on the desktop **Edit > Preferences…**), in **Palettes**:

- **Import file…** adds a `.gpl` or `.hex` file, named after the GIMP palette's name or else after the file. It does not change the open drawing.
- **Set as default** chooses the palette of new drawings. A star marks it.
- **Rename…**, **Duplicate** and **Delete** work on the selected palette. Deleting the default makes **Default** the default again.
- **Add color**, **Change color** and **Remove color** edit its colors.
- **Restore defaults** makes **Default** the default. It deletes nothing.

Changes apply when you press **OK**; **Cancel** drops them. Changing or deleting a stored palette leaves your drawings as they are.

If a name is already taken when you save or import a palette, choose **Replace** or **Keep both**.

## Eyedropper

Choose the Eyedropper (`I`) and click a shape to give the selection its fill color. `Shift`+click sets the stroke instead. `Ctrl`+click takes the whole gradient of a shape.

## Gradients

Set **Fill type** or **Stroke type** to **Linear gradient** or **Radial gradient**. Then edit the colors on the stop bar: add, move, recolor and delete stops.

![A linear gradient: its line on the canvas and its stops in the Properties panel](images/appearance-gradient.png)

With the **Gradient** tool (`G`), drag across a selected shape to set the direction, or drag the handles. `Shift` keeps the line in steps of 45 degrees. The **Gradient of** switch chooses between fill and stroke.
