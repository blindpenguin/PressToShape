# Sketching

Before you draw with shapes and paths, you can rough the drawing out by hand. A **sketch layer** holds pixels instead of objects: you paint on it with a pencil, rub out with an eraser and fill areas with color, and then trace it on an ordinary layer above.

![A pencil sketch on a sketch layer, with the sketch tools on the left and the Layers panel on the right](images/sketching.png)

## Sketch layers

Press **Add sketch layer** above the layer list, or choose **Layer > Add Sketch Layer**. The new layer is put at the bottom and becomes active. It can be hidden, locked, faded with **Opacity**, moved and duplicated like any layer.

A sketch layer holds no shapes. While it is active, the toolbar shows the sketch tools; select another layer to get the drawing tools back.

## Tools

| Tool | What it does |
|---|---|
| Pencil (`B`) | Draws a grainy line. With a pen, pressing harder makes it darker and wider |
| Eraser (`E`) | Removes pixels of the active sketch layer |
| Color Fill (`G`) | Fills the area around the point you click, up to the lines of this layer and the edge of the artboard |
| Lasso (`L`) | Draw around a part to move, resize, turn or delete it |

The color and the size of the pencil and of the eraser are in the **Properties** panel, and on the tablet also in the bar over the canvas. The sketch has its own color; it does not change the colors of your shapes.

## Moving a part

Draw around it with the **Lasso**. The part gets a frame: drag inside it to move it, drag a handle to resize or turn it. **Confirm**, `Enter`, a press outside the frame or a change of the tool or layer places it. **Cancel** or `Escape` puts it back, and **Delete** removes it.

## Pictures in a sketch

While a sketch layer is active, **Paste**, **Import Image…** and dropping a file put the picture into the sketch. It floats like a lasso part until you place it, and is then pixels of the sketch.

## Reference picture

To sketch over a photo or a drawing, press **Load reference picture** in the **Layers** panel. Move, resize or turn it, then confirm. It lies under the sketch, stays put while you draw, and has its own opacity. **Adjust reference picture** places it again, **Remove reference picture** takes it away. A sketch layer has one reference picture.

## Saving and export

The sketch and its reference are saved in your `.p2s` file. **File > Export…** leaves sketches out; tick **Include sketches** to have them in the file. Reference pictures are never exported.

## Merging

**Merge layer down** and **Merge visible** join sketch layers with sketch layers, not with layers of shapes. If both have a reference picture, you are asked which one to keep.
