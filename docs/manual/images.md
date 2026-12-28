# Pictures

A drawing can hold pictures, for example a photo to trace over, a sketch or a logo. A picture is an object like any other: it sits in a layer, can be moved, resized, rotated, flipped, grouped, masked and made see-through with **Opacity**. It has no fill or stroke.

## Adding pictures

PressToShape reads **PNG**, **JPEG** and **WebP**.

- **File > Import…** adds one or several pictures to the middle of the artboard. It also takes [SVG files](files.md#svg-files), which arrive as layers of objects.
- **Drop** picture files from your file manager onto the canvas. They are placed where you drop them.
- **Paste** (`Ctrl+V`) adds a picture or screenshot you copied in another program. Paste always takes what you copied last, whether that was a picture or objects in PressToShape.

A picture keeps one pixel per drawing pixel, and is made smaller if it would not fit on the artboard. Several pictures are placed a little apart, and one **Undo** removes them all.

The picture is stored inside your `.p2s` file, so there is no second file to keep. The pictures of a drawing can take at most 128 MB together. On the way in:

- A picture longer than 4096 pixels is scaled down to 4096.
- It is turned the right way up, and information such as the place and the camera is removed.
- If the drawing file would get too large to be saved, the picture is not added.

On a [sketch layer](sketching.md) these ways add the picture to the sketch instead.

## Resizing

Dragging a corner keeps the proportions of a picture. Hold `Shift` to stretch it freely.

## Cropping

Select one picture and choose **Object > Crop Image**, or the crop button in the **Properties** panel or the ring menu.

![A picture in crop mode: the parts that are cut off are dimmed](images/images-crop.png)

Drag the edges and corners of the frame, then press **Confirm** or `Enter`. **Cancel** or `Escape` leaves the picture as it was. Nothing is thrown away: crop again to bring the hidden parts back.

## Working with pictures

- The [Eyedropper](appearance.md) picks colors from a picture.
- Pictures work inside [masks](masks.md), [mirrors](mirrors.md) and [generators](generators.md).
- **File > Export…** includes pictures in every format.

## On the tablet

- **Import…** and **Take Photo** are on the **File** tab of the actions panel, the **⋮** button. **Take Photo** is there if the tablet has a camera app.
- **Import** in the gallery makes a new drawing from each picture, in the picture's size, and from each [SVG file](files.md#svg-files).
- **Open with** from another app makes a new drawing from an SVG file, as does sharing one to PressToShape.
- **Share** pictures to PressToShape from another app. They go into the open drawing, or become a new one.
