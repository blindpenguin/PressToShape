# Drawing and editing

## Tools

Each tool has a key.

| Tool | Key | What it does |
|---|---|---|
| Select | `V` | Select, move, resize and rotate objects |
| Direct Select | `A` | Select nodes, and single shapes inside groups |
| Pen | `P` | Draw paths |
| Brush | `B` | Draw by hand |
| Node / Curve | `N` | Edit nodes and curves |
| Text | `T` | Add text |
| Rectangle | `M` | Draw rectangles |
| Ellipse | `L` | Draw ellipses |
| Eyedropper | `I` | Pick a color from the drawing |
| Gradient | `G` | Set gradients on the canvas |
| Hand | `H` | Move the view |
| Zoom | `Z` | Click to zoom in, `Alt`+click to zoom out |

## Select and transform

Click an object to select it. `Shift`+click adds or removes one, also where a handle of the selection lies on it. Drag on empty space to select everything the box touches.

- Drag a selected object to move it, or use the arrow keys (`Shift` for larger steps).
- Drag a handle to resize. `Shift` keeps the proportions, `Alt` keeps the center in place.
- Drag the round handle to rotate. `Shift` turns in steps of 15 degrees.
- Type exact values for **X**, **Y**, **W** (width), **H** (height) and the rotation in the **Transform** section of the Properties panel.

With the Select tool, a right-click opens a ring menu with **Group**, **Ungroup**, **Duplicate**, **Delete**, **Lock**, **Hide** and **Arrange**. On empty canvas it offers **Paste** and **Select All**.

## Rounded corners

A selected rectangle has a handle near each corner. Drag one to round all corners; hold `Shift` to round only that corner. The Properties panel has the same values as numbers, with **Link corners**.

## Draw a path with the Pen

- Click to add a corner point. Drag to add a smooth point with curve handles.
- Click the first point to close the path.
- Press `Enter` or double-click to finish an open path. `Escape` throws the unfinished path away.
- To continue an open path, select it and click one of its ends.
- With the path selected, click a segment to add a point, or click a point to delete it.

## Draw by hand with the Brush

Choose the **Brush** (`B`) and drag. The **Brush** section of the Properties panel has two modes:

- **Line** draws a path along your movement with the stroke color, stroke width, cap, join and opacity, and no fill. If you end close to where you started, the path closes. A single click draws nothing.
- **Filled outline** draws a filled shape in the fill color (in the stroke color when **Fill** is **None**), like a real brush stroke. **Taper ends** makes it start and end thin, and **Use pressure** makes it wider the harder you press with a stylus. A mouse always draws at the full **Width**. A single click on the artboard makes a dot; a click beside it adds nothing.

![The Brush with its settings in the Properties panel](images/drawing-brush.png)

**Smoothing** decides how closely the result follows your hand: 0 % keeps every detail, higher values give calmer curves with fewer nodes. Sharp turns stay sharp.

- `[` and `]` make the brush narrower or wider (in **Line** mode: the stroke width).
- `Escape` during a stroke throws it away.
- Each stroke is its own path. It is not selected afterwards, so you can draw the next one right away. Edit it like any path with the node tools.
- The Brush does not snap to the grid, guides or objects.

## Edit nodes

Choose **Node / Curve** (`N`) or **Direct Select** (`A`) and click a path. Its nodes appear as squares.

![The Node / Curve tool on a path, with the Node section in the Properties panel](images/drawing-nodes.png)

- Drag a node or a handle. `Alt`+drag moves one handle on its own and makes the node a corner.
- Drag a segment with **Node / Curve** to bend it.
- Choose **Corner**, **Smooth** or **Symmetric** for the selected nodes. A double-click on a node switches between corner and smooth.
- Press `Delete` to remove the selected nodes.

A rectangle or an ellipse turns into a path the first time you edit its nodes.

## Simplify a path

A path drawn by hand often has more nodes than it needs. Select one or more paths and choose **Path > Simplify**. A bar appears over the canvas:

![The Simplify bar over the canvas, with the strength slider and the node count](images/drawing-simplify.png)

- Drag the slider to remove more. The canvas shows the result and the bar the number of nodes before and after. The strongest setting lets a line move by 2% of the path's size.
- **Apply** keeps the result, **Cancel** or `Escape` leaves the paths as they were. Selecting something else or changing the tool also cancels.

Sharp corners and the ends of open lines stay where they are.

## Turn a stroke into a shape

**Path > Stroke to Path** turns the stroke of a rectangle, ellipse or path into a filled path with the same look, including its width, caps, corners and dashes. You can then edit its outline or use it with the [boolean operations](booleans.md).

- A shape without fill is replaced by the outline.
- A shape with fill becomes a group: the shape without its stroke, with the outline on top. If the shape is transparent, the outline is cut out of the lower part, so it looks as before.
- A text needs **Convert Text to Path** first, and a live shape or generator needs **Expand**.

## Text

With the Text tool, **click** to write text that grows as you type, or **drag a box** to write text that wraps inside it. Press `Escape` or click outside to finish. Double-click a text with the Select tool to edit it again.

Font, size, bold, italic, alignment, line spacing and letter spacing are in the Properties panel. They apply to the whole text object. **Text > Convert Text to Path** turns the letters into shapes.
