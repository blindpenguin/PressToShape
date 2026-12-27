# PressToShape.Core.Sketching

Project: PressToShape.Core

## EraserBrush (class)

`public sealed class EraserBrush : SketchStroke`

Source: `src/PressToShape.Core/Sketching/EraserBrush.cs:6-37`

A hard round eraser. It takes everything away, whatever the pressure.

**Members**

- `public EraserBrush(SketchSession session, double size)` - _(no documentation)_
- `private protected void Paint(SketchSession session, SKPoint from, SKPoint to, float width)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchSession`
- Inherits `PressToShape.Core.Sketching.SketchStroke`

## FloatingSketch (record)

`public sealed record FloatingSketch : IEquatable<FloatingSketch>`

Source: `src/PressToShape.Core/Sketching/FloatingSketch.cs:7-7`

A picture that floats over a sketch until it is placed: cut out with the lasso, pasted or imported. The box is in document units and is turned around its center by Rotation degrees, clockwise, as the box of a shape.

**Members**

- `public FloatingSketch(SketchPicture Picture, double X, double Y, double Width, double Height, double Rotation = 0)` - A picture that floats over a sketch until it is placed: cut out with the lasso, pasted or imported. The box is in document units and is turned around its center by Rotation degrees, clockwise, as the box of a shape.
- `public double Height { get; init; }` - _(no documentation)_
- `public SketchPicture Picture { get; init; }` - _(no documentation)_
- `public double Rotation { get; init; }` - _(no documentation)_
- `public double Width { get; init; }` - _(no documentation)_
- `public double X { get; init; }` - _(no documentation)_
- `public double Y { get; init; }` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchPicture`
- Injected into `PressToShape.App.Workspace.Placement`
- Injected into `PressToShape.App.Workspace.SketchPreview`

## FloodFill (class)

`public static class FloodFill`

Source: `src/PressToShape.Core/Sketching/FloodFill.cs:15-338`

The color fill of a sketch. It fills the connected area that looks like the tapped pixel, bounded by the lines of the raster and the artboard. Pencil lines have holes from the grain, so while searching a line counts one pixel wider; the found area is then grown under the lines, so that no pale seam shows. Real gaps are not closed.

**Members**

- `public bool Fill(SketchSession session, double x, double y, Color color)` - Fills from the position in document units. Returns false if it lies outside the artboard.

## PencilBrush (class)

`public sealed class PencilBrush : SketchStroke`

Source: `src/PressToShape.Core/Sketching/PencilBrush.cs:11-74`

A graphite pencil: dabs at even distances through a grain that is fixed to the page, so going over a place again darkens the same specks. The darkness follows the pressure more than the width does, and not the speed.

**Members**

- `public PencilBrush(SketchSession session, Color color, double size)` - _(no documentation)_
- `private protected float WidthFor(float pressure)` - _(no documentation)_
- `private protected void Paint(SketchSession session, SKPoint from, SKPoint to, float width)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Shapes.Color`
- Depends on (constructor) `PressToShape.Core.Sketching.SketchSession`
- Inherits `PressToShape.Core.Sketching.SketchStroke`

## SketchComposite (class)

`public static class SketchComposite`

Source: `src/PressToShape.Core/Sketching/SketchComposite.cs:8-93`

Makes one sketch of two.

**Members**

- `public SketchRaster Merge(SketchRaster lower, double lowerOpacity, SketchRaster upper, double upperOpacity)` - The upper sketch over the lower one, each faded by its opacity, so that the result at full opacity looks the same. It has the finer pixels of the two. Nothing is cut off, also outside the artboard.

## SketchContent (record)

`public sealed record SketchContent : IEquatable<SketchContent>`

Source: `src/PressToShape.Core/Sketching/SketchContent.cs:7-23`

What a sketch layer holds instead of shapes. Immutable: change it with with.

**Members**

- `public SketchRaster Raster { get; init; }` - The drawn pixels.
- `public ImageShape? Reference { get; init; }` - A picture to draw over, or null. It is not one of the layer's shapes, so it cannot be hit and is not exported. Its opacity is how far it is faded.

## SketchPicture (class)

`public sealed class SketchPicture`

Source: `src/PressToShape.Core/Sketching/SketchPicture.cs:10-54`

Pixels that are not on a raster: red, green, blue and alpha row by row, the colors multiplied by the alpha. Immutable.

**Members**

- `public SketchPicture(int width, int height, ReadOnlySpan<byte> pixels)` - Creates a picture with a copy of these pixels.
- `public SketchPicture? TryDecode(PictureData picture)` - The pixels of a stored picture, or null if it cannot be decoded.
- `public int Width { get; }` - _(no documentation)_
- `public int Height { get; }` - _(no documentation)_
- `public ReadOnlySpan<byte> Pixels { get; }` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Workspace.ScreenFloating`
- Injected into `PressToShape.Core.Sketching.FloatingSketch`

## SketchRaster (record)

`public sealed record SketchRaster : IEquatable<SketchRaster>`

Source: `src/PressToShape.Core/Sketching/SketchRaster.cs:11-78`

The pixels of a sketch layer, as tiles that exist only where something is drawn. Immutable. Pixel (0, 0) of the tile at (0, 0) lies at PressToShape.Core.Sketching.SketchRaster.Left, PressToShape.Core.Sketching.SketchRaster.Top in the document.

**Members**

- `public int MaxSide` - The most pixels along the longer side of the artboard a new raster has.
- `public double Left { get; init; }` - The x position of the origin in document units.
- `public double Top { get; init; }` - The y position of the origin in document units.
- `public double UnitsPerPixel { get; }` - The width and height of a pixel in document units. It stays when the artboard is resized.
- `public ImmutableDictionary<TilePosition, SketchTile> Tiles { get; private init; }` - The tiles with something on them.
- `public SketchRaster ForArtboard(double width, double height)` - An empty raster for an artboard of this size: one pixel per document unit, or coarser so that the longer side has at most PressToShape.Core.Sketching.SketchRaster.MaxSide pixels.
- `public SketchRaster Create(double left, double top, double unitsPerPixel)` - An empty raster with pixels of this size and its origin at this position, as a file holds it.
- `public SketchRaster With(IEnumerable<KeyValuePair<TilePosition, SketchTile?>> changes)` - Returns a raster with these tiles replaced. A null or blank tile removes the one at its position.
- `public SketchRaster Moved(double dx, double dy)` - Returns the same pixels, moved by this many document units.

**Relationships**

- Injected into `PressToShape.App.Workspace.Placement`
- Injected into `PressToShape.App.Workspace.ScreenSketch`
- Injected into `PressToShape.App.Workspace.SketchPreview`
- Injected into `PressToShape.Core.Sketching.SketchSession`

## SketchSelection (class)

`public static class SketchSelection`

Source: `src/PressToShape.Core/Sketching/SketchSelection.cs:10-155`

Takes a part of a sketch out, and puts a floating picture onto one.

**Members**

- `public FloatingSketch? Cut(SketchSession session, IReadOnlyList<(double X, double Y)> outline)` - Takes the pixels inside the outline out of the sketch. The outline is closed by itself; its points are in document units. Returns null, and changes nothing, if there is nothing drawn inside it. The box of the result fits what was drawn.
- `public void Place(SketchSession session, FloatingSketch floating)` - Draws the floating picture onto the sketch, over what is there. What lies outside the artboard is dropped. A picture that is neither scaled nor turned is copied pixel by pixel, on the nearest whole pixel, so it does not blur.

## SketchSession (class)

`public sealed class SketchSession : IDisposable`

Source: `src/PressToShape.Core/Sketching/SketchSession.cs:11-180`

Painting on a raster. A tile is copied into a bitmap the first time it is touched, and PressToShape.Core.Sketching.SketchSession.Commit returns a new raster; the raster it was opened on stays as it is. Nothing is painted outside the artboard.

**Members**

- `public SketchSession(SketchRaster raster, double artboardWidth, double artboardHeight)` - _(no documentation)_
- `public SKPoint ToPixel(double x, double y)` - The position in the pixels of the raster of a position in the document.
- `internal double UnitsPerPixel { get; }` - _(no documentation)_
- `internal (double X, double Y) ToDocument(double x, double y)` - _(no documentation)_
- `public IReadOnlyList<TilePosition> TakeTouched()` - The tiles painted on since the last call, to draw again.
- `public SketchTile? Tile(TilePosition position)` - A copy of the tile as it is now, painted or not, or null if there is nothing at this position.
- `public SketchRaster Commit()` - The raster with what was painted. Returns the opened raster if nothing changed.
- `public void Dispose()` - _(no documentation)_
- `internal SKRectI PageArea { get; }` - _(no documentation)_
- `internal ReadOnlySpan<byte> Read(TilePosition position)` - _(no documentation)_
- `internal Span<byte> Opened(TilePosition position)` - _(no documentation)_
- `internal Span<byte> Write(TilePosition position)` - _(no documentation)_
- `internal void Draw(SKRect bounds, bool create, Action<SKCanvas> draw)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchRaster`
- Injected into `PressToShape.Core.Sketching.EraserBrush`
- Injected into `PressToShape.Core.Sketching.PencilBrush`
- Injected into `PressToShape.Core.Sketching.SketchStroke`

## SketchStroke (class)

`public abstract class SketchStroke : IDisposable`

Source: `src/PressToShape.Core/Sketching/SketchStroke.cs:11-97`

One stroke on a PressToShape.Core.Sketching.SketchSession: PressToShape.Core.Sketching.SketchStroke.Begin where the pen or pointer goes down, PressToShape.Core.Sketching.SketchStroke.MoveTo for each sample and PressToShape.Core.Sketching.SketchStroke.End where it lifts. Positions are in document units. The corners between samples are smoothed. A pressure runs from 0 to 1; without one, a medium pressure is taken.

**Members**

- `private protected SketchStroke(SketchSession session, double size)` - _(no documentation)_
- `private protected SKPaint Tip { get; }` - What the stroke paints with. It is disposed with the stroke.
- `private protected float Size { get; }` - The width of the tip in pixels of the raster.
- `private protected float Pressure { get; private set; }` - The pressure of the latest sample.
- `public void Begin(double x, double y, double? pressure = null)` - _(no documentation)_
- `public void MoveTo(double x, double y, double? pressure = null)` - _(no documentation)_
- `public void End()` - Paints the rest of the line, up to the latest sample.
- `public void Dispose()` - _(no documentation)_
- `private protected float WidthFor(float pressure)` - _(no documentation)_
- `private protected void Paint(SketchSession session, SKPoint from, SKPoint to, float width)` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Sketching.SketchSession`
- Inherited by `PressToShape.Core.Sketching.EraserBrush`
- Inherited by `PressToShape.Core.Sketching.PencilBrush`

## SketchTile (class)

`public sealed class SketchTile`

Source: `src/PressToShape.Core/Sketching/SketchTile.cs:9-40`

A square of PressToShape.Core.Sketching.SketchTile.Size x PressToShape.Core.Sketching.SketchTile.Size pixels of a sketch, row by row, four bytes per pixel in the order red, green, blue and alpha, the colors multiplied by the alpha. Immutable, so rasters and undo steps share the tiles that did not change.

**Members**

- `public int Size` - The width and height of a tile in pixels.
- `public int ByteCount` - The number of bytes of a tile.
- `public SketchTile(ReadOnlySpan<byte> pixels)` - Creates a tile with a copy of these pixels.
- `internal byte[]? Packed { get; set; }` - _(no documentation)_
- `public ReadOnlySpan<byte> Pixels { get; }` - The bytes of the tile.
- `public bool IsBlank { get; }` - Whether every pixel is transparent. A raster does not keep such a tile.

## TilePosition (record)

`public readonly record TilePosition : IEquatable<TilePosition>`

Source: `src/PressToShape.Core/Sketching/TilePosition.cs:6-6`

The column and row of a tile, counted in tiles from the origin of its raster. Negative left of and above the origin.

**Members**

- `public TilePosition(int X, int Y)` - The column and row of a tile, counted in tiles from the origin of its raster. Negative left of and above the origin.
- `public int X { get; init; }` - _(no documentation)_
- `public int Y { get; init; }` - _(no documentation)_
