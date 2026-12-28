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
| Width | `W` | Make parts of a line thick or thin |
| Eraser | `E` | Rub out parts of shapes |
| Knife | `K` | Split shapes |
| Scissors | `C` | Break an outline |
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

## Draw with the pen only

On a screen that you draw on with a pen, a resting hand can leave marks. **Draw with the pen only** prevents that. Switch it in the **View** menu, with its button in the status bar or under **Canvas** in the preferences. As long as you have not chosen, the app also asks the first time a pen touches the canvas.

While it is on:

- The pen and the mouse work as usual.
- Two fingers move and zoom the view. Dragging one finger does nothing, except with the Hand tool.
- A tap with a finger selects (Select, Direct Select and Node), zooms (Zoom) or picks a color (Eyedropper and **Pick from canvas**). With the Select tool, holding a finger opens the ring menu, and with the node tools holding it on a node picks that node too.
- Fingers never draw, move or reshape anything.

### Shift and Alt on the tablet

While **Draw with the pen only** is on, the tablet layout shows a **Shift** and an **Alt** button at the bottom left. They do what the keys do.

- **Hold** a button and put the pen down: it counts for that stroke.
- **Tap** a button: it stays on for the next stroke, drag or tap of the pen. Tap it again to switch it off.

Many tablets ignore your finger as soon as the pen touches the screen. On such a tablet, lift the finger and put it down again for the next stroke, and you cannot press or release a button in the middle of a stroke.

## Straight lines

Hold `Shift` while you use the Brush, the pencil, an eraser or the knife: the stroke becomes a straight line from its start to the pen. A line that is almost level, upright or diagonal snaps to it. Let go of `Shift` before the stroke ends to get your freehand stroke back.

A straight Brush line has the same width along its whole length; **Taper ends** still applies. A straight pencil line takes its darkness from how hard you press at the moment.

## Draw a path with the Pen

- Click to add a corner point. Drag to add a smooth point with curve handles.
- Click the first point to close the path.
- Press `Enter` or double-click to finish an open path. `Escape` throws the unfinished path away.
- To continue an open path, select it and click one of its ends.
- With the path selected, click a segment to add a point, or click a point to delete it.

## Draw by hand with the Brush

Choose the **Brush** (`B`) and drag. It draws a path along your movement in the stroke color (in the fill color when **Stroke** is **None**), with no fill. The **Brush** section of the Properties panel sets how:

- **Width** is the stroke width of the line.
- **Use pressure** makes the line wider the harder you press with a stylus. A mouse always draws at the full width.
- **Taper ends** makes the line start and end in a point.

Pressure and tapering become [width points](#line-width), so you can correct the line afterwards. If you end close to where you started, the path closes, unless **Taper ends** is on. A single click on the artboard makes a dot; a click beside it adds nothing.

![The Brush with its settings in the Properties panel](images/drawing-brush.png)

### Carry on a line

With **Extend strokes** on, you can draw a long line in several short strokes. The Brush marks the two ends of one open line: the selected one, or without a selection the one you drew last. A mark grows when the mouse or a hovering pen is near enough.

- **Extend:** start at a mark and draw on. The line keeps its color and width.
- **Redraw the end:** start on the line a little before an end and draw towards that end. The rest of the line is replaced.
- **Close:** end the stroke on the other mark.
- **Join:** end the stroke on the end of another open line in the same layer and group. The two become one line.

Any open path with a single part works, also one made with the Pen. Every stroke is one step to undo. A click still makes a dot, and a stroke that starts somewhere else makes a new line.

**Smoothing** decides how closely the result follows your hand: 0 % keeps every detail, higher values give calmer curves with fewer nodes. Sharp turns stay sharp.

- `[` and `]` make the brush narrower or wider.
- `Escape` during a stroke throws it away.
- Each stroke is its own path. It is not selected afterwards, so you can draw the next one right away. Edit it like any path with the node tools.
- The Brush does not snap to the grid, guides or objects.

## Line width

A line does not need the same width everywhere. Paths, rectangles and ellipses can have **width points**, each with its width in percent of the stroke width: 0 % is a sharp tip, 100 % the plain width, and there is no practical upper limit. Between the points the width changes smoothly.

![The Width tool on a path, with the Width section in the Properties panel](images/drawing-width.png)

Choose the **Width** tool (`W`) and click a line to select it.

- Drag away from a place on the line to add a point there and set its width. Drag towards the line to make it thinner.
- Drag one of the two handles of a point to change its width.
- Drag the point itself to move it along the line.
- Click a point to select it. Type its **Point width** in the **Width** section of the Properties panel, or press `Delete` to remove it.
- `Escape` during a drag puts the line back.

The **Width** section also has ready-made shapes, with the Width, Select and Direct Select tools: **Even width** (removes the points), **Taper both ends**, **Taper start**, **Taper end**, **Swell in middle** and **Nib**, which draws like a flat pen held at the **Nib angle**. A shape replaces the points of every selected line, which you can then change one by one.

A rectangle or an ellipse turns into a path when it gets its first point. A shape without a stroke gets one. Width points stay at their place when you edit nodes, and go along into the project file, every export and **Stroke to Path**.

## Edit nodes

Choose **Node / Curve** (`N`) or **Direct Select** (`A`) and click a path. Its nodes appear as squares.

![The Node / Curve tool on a path, with the Node section in the Properties panel](images/drawing-nodes.png)

- Drag a node or a handle. `Alt`+drag moves one handle on its own and makes the node a corner.
- **Corner** removes the handles of the node, which makes a sharp point. **Smooth** and **Symmetric** give it handles on one line. Double-clicking a node switches between corner and smooth.
- Drag a segment with **Node / Curve** to bend it.
- Choose **Corner**, **Smooth** or **Symmetric** for the selected nodes. A double-click on a node switches between corner and smooth.
- Press `Delete` to remove the selected nodes.
- To select several nodes, drag a frame around them or `Shift`+click them one by one. By touch or pen, hold a node to add it to the selection, or to remove it.

A rectangle or an ellipse turns into a path the first time you edit its nodes.

### Merge nodes

**Merge** makes one node out of several. It is in the **Node** section of the Properties panel, on the tablet also in the bar over the canvas, and on the desktop under **Path > Merge Nodes**.

- **Neighbors:** each unbroken stretch of selected neighbors becomes one node.
- **Two line ends:** select the two ends of one open line to close it, or one end of each of two lines to join them. Two objects must be in the same layer and group. The result looks like the upper one.

Choose where the merged node sits: **At first**, **In the middle** or **At last**. "First" and "last" follow the order in which you selected the nodes. Nodes caught with one frame follow the direction of the line, and of two line ends caught together the one of the upper object is first.

The thickness of brush lines stays as it was. **Merge** is greyed out when there is nothing to merge or a line would be left with a single node.

## Simplify a path

A path drawn by hand often has more nodes than it needs. Select one or more paths and choose **Path > Simplify**. A bar appears over the canvas:

![The Simplify bar over the canvas, with the strength slider and the node count](images/drawing-simplify.png)

- Drag the slider to remove more. The canvas shows the result and the bar the number of nodes before and after. The strongest setting lets a line move by 2% of the path's size.
- **Apply** keeps the result, **Cancel** or `Escape` leaves the paths as they were. Selecting something else or changing the tool also cancels.

Sharp corners and the ends of open lines stay where they are.

## Turn a stroke into a shape

**Path > Stroke to Path** turns the stroke of a rectangle, ellipse or path into a filled path with the same look, including its width and width points, caps, corners and dashes. You can then edit its outline or use it with the [boolean operations](booleans.md).

- A shape without fill is replaced by the outline.
- A shape with fill becomes a group: the shape without its stroke, with the outline on top. If the shape is transparent, the outline is cut out of the lower part, so it looks as before.
- A text needs **Convert Text to Path** first, and a live shape or generator needs **Expand**.

## Erase and cut

Three tools take shapes apart. They work on ordinary layers; a sketch layer has its own [eraser](sketching.md).

![The eraser dragged across the drawing](images/drawing-cut.png)

| Tool | What it does |
|---|---|
| Eraser (`E`) | Removes the area you drag over. A click removes a circle |
| Knife (`K`) | Splits shapes along the line you draw |
| Scissors (`C`) | Breaks an outline where you click |

**Eraser.** The circle at the pointer shows its size. Change it with `[` and `]` or under **Eraser** in the Properties panel, on the tablet in the bar over the canvas. A shape that you cover completely is deleted. With a stylus that has an eraser end, turn the pen around to erase with any tool.

**Knife.** Draw across a shape, from outside to outside; a cut that stops inside changes nothing. Hold `Shift` for a straight cut.

**Knife gap.** Set **Gap** under **Knife** in the Properties panel (on the tablet in the bar over the canvas), or change it with `[` and `]`, to cut the pieces apart, for example into comic panels or tiles. While you drag you see the strip that will be removed. The gap is the distance between the edges of the pieces, so thick outlines make the visible space narrower. A shape with only an outline, such as an empty frame, becomes separate closed frames; an open line loses a part as long as the gap. Set the gap to 0 to cut without one.

**Scissors.** Click the outline of a shape. A closed shape opens at that point, an open line becomes two objects.

With objects selected, the eraser and the knife cut only those, and the pieces stay selected. Without a selection they cut everything they cross. Hidden and locked objects are never cut.

- Each separate piece is its own object with the same colors, line style and place in the stacking order.
- A shape without fill is cut along its line only, except by a knife with a gap (see above).
- A rectangle or ellipse becomes a path when it is cut.
- Members of groups and the sources of [mirrors](mirrors.md) are cut where you see them. A [mask](masks.md) shape is cut only when you select it, and stays one object.
- Text, pictures, live shapes and generators are not cut; a message names them. Turn them into shapes first.

## Text

With the Text tool, **click** to write text that grows as you type, or **drag a box** to write text that wraps inside it. Press `Escape` or click outside to finish. Double-click a text with the Select tool to edit it again.

Font, size, bold, italic, alignment, line spacing and letter spacing are in the Properties panel. They apply to the whole text object. **Text > Convert Text to Path** turns the letters into shapes.
