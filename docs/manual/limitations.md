# Current limitations

PressToShape is in development. These are things you might expect that are not there yet.

## Drawing and editing

- Pen pressure works only with the [Brush](drawing.md). The Brush does not snap.
- A line is equally wide on both sides, and its width cannot jump at one place. Text has no width points.
- No star, polygon, arc or spiral tools.
- The eraser, knife and scissors do not cut text, pictures, live shapes or generators.
- The eraser is round and ignores pen pressure.
- No skew, and no rotating or scaling around a point you choose.

## Appearance

- The stroke cannot be moved to the inside or outside of an outline.
- A custom dash pattern has one dash and one gap.
- No arrowheads, patterns, blend modes, blur or drop shadow.
- One fill and one stroke per object.

## Paths

- No offset path and no tracing of pictures.

## Text

- One format for a whole text object. No text on a path.

## Document and files

- One artboard per document. Changing its size does not scale the drawing.
- Pixels are the only unit in the editor.
- SVG files are [read](files.md#svg-files), but not written back: use **Export**. Pictures can be [imported](images.md) as PNG, JPEG and WebP only, not as HEIC, GIF or BMP.
- No editing of the pixels of a picture, and no linked pictures.
- No symbols or reusable assets.

## On a tablet

- Only Android tablets, in landscape. Tested on one tablet, a Lenovo with a stylus.
- Updating the app means uninstalling it, which deletes the drawings in the gallery (see [Installing](tablet-getting-started.md#installing)).
- In the gallery, only deleting works on several drawings at once: copies are saved one at a time.
- The favorite tools cannot be moved or reordered, and there is no left-handed layout.
- The **Help** menu of the desktop app, with this manual, is not there.
