# PressToShape.App.Controls

Project: PressToShape.App

## BrushStrokeControl (class)

`internal sealed class BrushStrokeControl : Control`

Source: `src/PressToShape.App/Controls/BrushStrokeControl.cs:16-281`

The brush stroke being drawn, the ring at the pointer of the Brush and the ends it can carry on, above the drawing. Only this control redraws while the pen moves. The finished pieces of a stroke are turned into geometry once.

**Members**

- `public StyledProperty<BrushStrokeState?> StrokeProperty` - _(no documentation)_
- `public StyledProperty<double> ZoomPercentProperty` - _(no documentation)_
- `public StyledProperty<double> OriginXProperty` - _(no documentation)_
- `public StyledProperty<double> OriginYProperty` - _(no documentation)_
- `public StyledProperty<ScreenBrushRing?> RingProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> RingBrushProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> RingHaloBrushProperty` - _(no documentation)_
- `public StyledProperty<ScreenBrushEnds?> EndsProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> EndBrushProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> EndFillBrushProperty` - _(no documentation)_
- `public StyledProperty<double> EndSizeProperty` - _(no documentation)_
- `public BrushStrokeControl()` - _(no documentation)_
- `public BrushStrokeState? Stroke { get; set; }` - _(no documentation)_
- `public double ZoomPercent { get; set; }` - _(no documentation)_
- `public double OriginX { get; set; }` - _(no documentation)_
- `public double OriginY { get; set; }` - _(no documentation)_
- `public ScreenBrushRing? Ring { get; set; }` - _(no documentation)_
- `public IBrush? RingBrush { get; set; }` - _(no documentation)_
- `public IBrush? RingHaloBrush { get; set; }` - The light line around the dark one, so the ring shows on every color.
- `public ScreenBrushEnds? Ends { get; set; }` - _(no documentation)_
- `public IBrush? EndBrush { get; set; }` - The outline of an end mark, and the fill of the one a press would carry on.
- `public IBrush? EndFillBrush { get; set; }` - _(no documentation)_
- `public double EndSize { get; set; }` - _(no documentation)_
- `internal int CachedPieces { get; }` - How many finished pieces have their geometry.
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `public void Render(DrawingContext context)` - _(no documentation)_

## CollapsibleSection (class)

`internal sealed class CollapsibleSection : HeaderedContentControl`

Source: `src/PressToShape.App/Controls/CollapsibleSection.cs:11-21`

A titled section whose whole header row toggles the content. Used by the inspector panels. The look is defined in Styles/Controls.axaml.

**Members**

- `public StyledProperty<bool> IsExpandedProperty` - _(no documentation)_
- `public bool IsExpanded { get; set; }` - _(no documentation)_

## DocumentCanvasControl (class)

`internal partial sealed class DocumentCanvasControl : Control`

Source: `src/PressToShape.App/Controls/DocumentCanvasControl.Brush.cs:9-32`

The outline pieces of a path with a changing width.

**Members**

- `public StyledProperty<CropOverlay?> CropOverlayProperty` - _(no documentation)_
- `public StyledProperty<IReadOnlyList<ScreenWidthPoint>?> WidthPointsProperty` - The width points of the Width tool.
- `public CropOverlay? CropOverlay { get; set; }` - _(no documentation)_
- `public StyledProperty<IBrush?> ImagePlaceholderBrushProperty` - _(no documentation)_
- `public IReadOnlyList<ScreenWidthPoint>? WidthPoints { get; set; }` - _(no documentation)_
- `public IBrush? ImagePlaceholderBrush { get; set; }` - _(no documentation)_
- `public StyledProperty<Document?> DocumentProperty` - _(no documentation)_
- `public StyledProperty<SketchPreview?> SketchPreviewProperty` - _(no documentation)_
- `public void PaintPicture(DrawingContext context, IReadOnlyList<ScreenShape> shapes, Rect area, double maskScaling = 1)` - Draws the shapes of a scene, and nothing of the editor, into a context whose pixels are the screen pixels of the scene. Unlike the canvas it throws if something cannot be drawn.
- `public StyledProperty<double> ZoomPercentProperty` - Zoom in percent. 100 means one document unit per screen pixel.
- `public StyledProperty<double> OriginXProperty` - Position of the artboard's left edge in this control, in screen pixels.
- `public StyledProperty<double> OriginYProperty` - Position of the artboard's top edge in this control, in screen pixels.
- `public StyledProperty<ScreenShape?> DraftProperty` - The shape that is being drawn, in screen space. It is not part of the document.
- `public StyledProperty<SelectionOverlay?> OverlayProperty` - What is drawn for the selection, in screen space: outlines, frame, handles and the box being dragged.
- `public StyledProperty<ScreenPenOverlay?> PenOverlayProperty` - The nodes and handles of the path that the Pen is drawing, in screen space. They are drawn over the shapes.
- `public StyledProperty<ScreenNodeOverlay?> NodeOverlayProperty` - The nodes and handles of the selected shapes for Direct Select and the Node tool, in screen space. They are drawn over the shapes.
- `public StyledProperty<Guid?> HiddenShapeIdProperty` - A shape that is not drawn because the draft takes its place (a path that is being continued). null hides nothing.
- `public StyledProperty<ITextMeasurer?> TextMeasurerProperty` - Lays out the texts of the document. Without one, texts are not drawn.
- `public StyledProperty<LiveShapeResults?> LiveResultsProperty` - Gives the result of each live shape. Without it the results are computed while drawing.
- `public StyledProperty<IReadOnlyList<LiveChildOutline>?> LiveOutlinesProperty` - The outlines of the children of live shapes, drawn above the shapes.
- `public StyledProperty<IBrush?> LiveAddBrushProperty` - The brush of the outline of the bottom child and of the added children of a live shape. It comes from the theme.
- `public StyledProperty<IBrush?> LiveCutBrushProperty` - The brush of the outline of the children of a live shape that cut. It comes from the theme.
- `public StyledProperty<IBrush?> MirrorAxisBrushProperty` - The brush of the axes of a mirror and of their handles. It comes from the theme.
- `public StyledProperty<double> LiveOutlineThicknessProperty` - The thickness of the outlines of live shape children. It comes from the theme.
- `public StyledProperty<double> LiveOutlineDashProperty` - The length of a dash and of its gap for the outlines that cut, as multiples of the thickness. It comes from the theme.
- `public StyledProperty<IBrush?> SelectionBrushProperty` - The brush of the selection outlines, handle outlines and the selection box. It comes from the theme.
- `public StyledProperty<IBrush?> SelectionHandleFillBrushProperty` - The fill of the handles. It comes from the theme.
- `public StyledProperty<double> HandleSizeProperty` - The side of a selection handle in screen pixels. It comes from the theme, so a layout for touch can draw larger handles.
- `public StyledProperty<Guid?> EnteredGroupIdProperty` - The entered group. Shapes outside it are drawn faded (see PressToShape.App.Workspace.CanvasScene). null when no group is entered.
- `public StyledProperty<double> DimOpacityProperty` - The opacity of the shapes outside the entered group, 0 to 1. It comes from the theme.
- `public StyledProperty<bool> ShowGridProperty` - Whether the grid is drawn, behind the shapes.
- `public StyledProperty<double> GridSpacingProperty` - The distance between grid lines in document units.
- `public StyledProperty<IBrush?> GridBrushProperty` - The brush of the grid lines. It comes from the theme.
- `public StyledProperty<IReadOnlyList<ScreenSnapGuide>?> SnapGuidesProperty` - The guide lines of the object a drag is snapped to, in screen space. They are drawn over everything else.
- `public StyledProperty<IBrush?> GuideBrushProperty` - The brush of the snap guide lines. It comes from the theme.
- `public StyledProperty<IReadOnlyList<ScreenRulerGuide>?> RulerGuidesProperty` - The ruler guides in screen space. They are drawn as lines across the whole control, over the shapes.
- `public StyledProperty<IReadOnlyList<ScreenSmartMarker>?> SmartMarkersProperty` - The markers and labels of the smart guides in screen space. They are drawn last.
- `public StyledProperty<IBrush?> RulerGuideBrushProperty` - The brush of a ruler guide. It comes from the theme.
- `public StyledProperty<IBrush?> RulerGuideSelectedBrushProperty` - The brush of the selected ruler guide. It comes from the theme.
- `public StyledProperty<IBrush?> RulerGuideActiveBrushProperty` - The brush of a ruler guide that the drag is snapped to. It comes from the theme.
- `public StyledProperty<IBrush?> SmartGuideBrushProperty` - The brush of the lines of the smart guide markers. It comes from the theme.
- `public StyledProperty<IBrush?> SmartGuideTextBrushProperty` - The brush of the numbers of the smart guide markers. It comes from the theme.
- `public StyledProperty<IBrush?> SmartGuideLabelBackgroundBrushProperty` - The background of the numbers of the smart guide markers. It comes from the theme.
- `public DocumentCanvasControl()` - _(no documentation)_
- `public IReadOnlyList<LiveChildOutline>? LiveOutlines { get; set; }` - _(no documentation)_
- `public IBrush? LiveAddBrush { get; set; }` - _(no documentation)_
- `public IBrush? LiveCutBrush { get; set; }` - _(no documentation)_
- `public IBrush? MirrorAxisBrush { get; set; }` - _(no documentation)_
- `public double LiveOutlineThickness { get; set; }` - _(no documentation)_
- `public double LiveOutlineDash { get; set; }` - _(no documentation)_
- `public LiveShapeResults? LiveResults { get; set; }` - _(no documentation)_
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `public Document? Document { get; set; }` - _(no documentation)_
- `public SketchPreview? SketchPreview { get; set; }` - The pixels of a sketch layer while a stroke is drawn on it.
- `public double ZoomPercent { get; set; }` - _(no documentation)_
- `public double OriginX { get; set; }` - _(no documentation)_
- `public double OriginY { get; set; }` - _(no documentation)_
- `public ScreenShape? Draft { get; set; }` - _(no documentation)_
- `public SelectionOverlay? Overlay { get; set; }` - _(no documentation)_
- `public ScreenPenOverlay? PenOverlay { get; set; }` - _(no documentation)_
- `public ScreenNodeOverlay? NodeOverlay { get; set; }` - _(no documentation)_
- `public ITextMeasurer? TextMeasurer { get; set; }` - _(no documentation)_
- `public Guid? HiddenShapeId { get; set; }` - _(no documentation)_
- `public IBrush? SelectionBrush { get; set; }` - _(no documentation)_
- `public IBrush? SelectionHandleFillBrush { get; set; }` - _(no documentation)_
- `public Guid? EnteredGroupId { get; set; }` - _(no documentation)_
- `public double DimOpacity { get; set; }` - _(no documentation)_
- `public double HandleSize { get; set; }` - _(no documentation)_
- `public bool ShowGrid { get; set; }` - _(no documentation)_
- `public double GridSpacing { get; set; }` - _(no documentation)_
- `public IBrush? GridBrush { get; set; }` - _(no documentation)_
- `public IReadOnlyList<ScreenSnapGuide>? SnapGuides { get; set; }` - _(no documentation)_
- `public IReadOnlyList<ScreenRulerGuide>? RulerGuides { get; set; }` - _(no documentation)_
- `public IReadOnlyList<ScreenSmartMarker>? SmartMarkers { get; set; }` - _(no documentation)_
- `public IBrush? RulerGuideBrush { get; set; }` - _(no documentation)_
- `public IBrush? RulerGuideSelectedBrush { get; set; }` - _(no documentation)_
- `public IBrush? RulerGuideActiveBrush { get; set; }` - _(no documentation)_
- `public IBrush? SmartGuideBrush { get; set; }` - _(no documentation)_
- `public IBrush? SmartGuideTextBrush { get; set; }` - _(no documentation)_
- `public IBrush? SmartGuideLabelBackgroundBrush { get; set; }` - _(no documentation)_
- `public IBrush? GuideBrush { get; set; }` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `public void Render(DrawingContext context)` - _(no documentation)_
- `internal ImmutablePen DocumentPen(IImmutableBrush? brush, double width, StrokeDash dash, StrokeCapType cap, StrokeJoinType join)` - _(no documentation)_
- `internal Color ToAvalonia(Color color)` - _(no documentation)_

## GlyphRunAdvance (class)

`internal static class GlyphRunAdvance`

Source: `src/PressToShape.App/Controls/GlyphRunAdvance.cs:6-19`

How far a glyph run moves the pen. It is the sum of the glyph advances, not the width of the ink (Avalonia.Media.GlyphRun.Bounds).

**Members**

- `public double Of(GlyphRun glyphRun)` - The advance of all glyphs of the run, with the letter spacing that shaping put into them. 0 for a run without glyphs.

## GradientStopBar (class)

`internal sealed class GradientStopBar : Control`

Source: `src/PressToShape.App/Controls/GradientStopBar.cs:18-235`

The stops of a gradient on a bar. A press on a stop selects it and drags it, a press elsewhere adds one. With the keyboard: left and right move the selected stop (with Shift by 10 percent), up and down select, Insert adds and Delete removes. The data context is a PressToShape.App.ViewModels.Editor.GradientViewModel.

**Members**

- `public StyledProperty<double> StopSizeProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> OutlineProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> SelectedOutlineProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> CheckerProperty` - _(no documentation)_
- `public double StopSize { get; set; }` - The diameter of a stop.
- `public IBrush? Outline { get; set; }` - _(no documentation)_
- `public IBrush? SelectedOutline { get; set; }` - _(no documentation)_
- `public IBrush? Checker { get; set; }` - Drawn behind the gradient and the stops, so that transparent colors show as such.
- `public double XOf(double position)` - Where the stop at the position is drawn.
- `public void Render(DrawingContext context)` - _(no documentation)_
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `protected void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `protected void OnPointerPressed(PointerPressedEventArgs e)` - _(no documentation)_
- `protected void OnPointerMoved(PointerEventArgs e)` - _(no documentation)_
- `protected void OnPointerReleased(PointerReleasedEventArgs e)` - _(no documentation)_
- `protected void OnPointerCaptureLost(PointerCaptureLostEventArgs e)` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_

## HexColorBox (class)

`internal sealed class HexColorBox : TextBox`

Source: `src/PressToShape.App/Controls/HexColorBox.cs:16-85`

A text field for a color in hex. It shows PressToShape.App.Controls.HexColorBox.Color, and takes a typed color on Enter or when it is left. An entry that is no color, and Escape, bring back the shown color.

**Members**

- `public StyledProperty<Color> ColorProperty` - _(no documentation)_
- `public HexColorBox()` - _(no documentation)_
- `public EventHandler? Chosen` - Raised when the user confirmed a color with Enter, also when it is the one already shown.
- `public Color Color { get; set; }` - _(no documentation)_
- `protected Type StyleKeyOverride { get; }` - _(no documentation)_
- `public bool Commit()` - Takes the typed color. Returns false, and shows the color again, if the text is no color.
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_
- `protected void OnLostFocus(FocusChangedEventArgs e)` - _(no documentation)_

## HoldName (class)

`public sealed class HoldName`

Source: `src/PressToShape.App/Controls/HoldName.cs:18-92`

Shows the name of a button with only an icon while it is held down, for screens without hover. The name is the tool tip of the button, and holding does not run the button. It watches the presses of a whole bar rather than of each button, so that a greyed out button, which gets no input itself, tells its name too.

**Members**

- `internal Func<long> Clock { get; set; }` - The time source. Tests replace it so they need no real time.
- `public HoldName Attach(Control root)` - _(no documentation)_
- `internal void Tick()` - One tick of the timer. Public to the tests only.

## MaskPixels (class)

`internal static class MaskPixels`

Source: `src/PressToShape.App/Controls/MaskPixels.cs:7-35`

Turns the painted pixels of a mask into the alpha that limits the content. Pure functions.

**Members**

- `public void ToAlpha(Span<byte> pixels, MaskType type, bool invert, bool isRgba)` - Replaces every premultiplied pixel by white with the alpha that the mask gives at that place. A clipping mask keeps the alpha. An opacity mask uses the luminance of the premultiplied color, which is luminance times alpha as in SVG.

## NumberFieldBehavior (class)

`internal static class NumberFieldBehavior`

Source: `src/PressToShape.App/Controls/NumberFieldBehavior.cs:15-63`

What a number text box does with focus and keys, for every view that shows PressToShape.App.ViewModels.Editor.NumberFieldViewModels: the value is applied when the box is left or Enter is pressed (which also gives the focus back to the canvas), and the shown value comes back on Escape. A text box takes part when its Tag holds its field view model. The handlers sit on the view, so keys in other text boxes keep their meaning. The view model decides what the value means.

**Members**

- `public void Attach(Interactive view)` - Lets the number fields below view commit and revert.

## OpenFlyoutTracker (class)

`internal sealed class OpenFlyoutTracker`

Source: `src/PressToShape.App/Controls/OpenFlyoutTracker.cs:12-46`

Knows which of some flyouts are open, so the Back button can close the last one that was opened before anything else happens. A menu is not part of a view model, so this is a view-only helper. Used by the tablet status bar (zoom list).

**Members**

- `public EventHandler? Closed` - Raised when a tracked flyout closed, however it was closed.
- `public void Track(params FlyoutBase?[] flyouts)` - Starts to watch the flyouts. Flyouts that are null are skipped.
- `public bool TryCloseLast()` - Closes the flyout that was opened last and is still open, if there is one.

## OverflowToolbar (class)

`internal sealed class OverflowToolbar : Panel`

Source: `src/PressToShape.App/Controls/OverflowToolbar.cs:21-174`

A row of control groups. Groups that do not fit move, as whole controls, from the end of the row into the flyout of a "…" button, and back when there is room again. Because the same controls move, their commands and states stay. A moved group gets the style class PressToShape.App.Controls.OverflowToolbar.OverflowedClass.

**Members**

- `public string OverflowedClass` - _(no documentation)_
- `public StyledProperty<double> SpacingProperty` - _(no documentation)_
- `public StyledProperty<double> ButtonSizeProperty` - _(no documentation)_
- `public StyledProperty<string?> MoreLabelProperty` - _(no documentation)_
- `public OverflowToolbar()` - _(no documentation)_
- `public Controls Groups { get; }` - The groups, in toolbar order.
- `public Button OverflowButton { get; }` - The "…" button. It is shown while at least one group is in its flyout.
- `public double Spacing { get; set; }` - _(no documentation)_
- `public double ButtonSize { get; set; }` - _(no documentation)_
- `public string? MoreLabel { get; set; }` - The tooltip and accessible name of the "…" button.
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `protected Size MeasureOverride(Size availableSize)` - _(no documentation)_
- `protected Size ArrangeOverride(Size finalSize)` - _(no documentation)_

## PaintBrushes (class)

`internal static class PaintBrushes`

Source: `src/PressToShape.App/Controls/PaintBrushes.cs:13-92`

The brush for a paint on a shape whose box is given in the coordinates that are drawn in.

**Members**

- `public IImmutableBrush? Create(Paint? paint, Rect box, Point origin = default(Point))` - The brush, or null for no paint.
- `public IImmutableBrush? CreateSwatch(Paint? paint)` - A brush for a swatch of any size: a gradient relative to the area that is painted, without the turn of a radial one.

## PictureBitmaps (class)

`internal static class PictureBitmaps`

Source: `src/PressToShape.App/Controls/PictureBitmaps.cs:20-57`

The decoded bitmaps of the pictures, decoded once for as long as the picture lives. Static state for the same reason as the memo of the live shapes: the drawing code of canvas and export is static. A bitmap is null for a picture that cannot be decoded.

**Members**

- `public Task<Bitmap?> LoadAsync(PictureData picture)` - The bitmap of the picture. It is decoded on a pool thread, so waiting for it never needs the UI thread.
- `public Task LoadAllAsync(Document document)` - Decodes every picture that the visible layers show.

## PictureControl (class)

`internal sealed class PictureControl : Control`

Source: `src/PressToShape.App/Controls/PictureControl.cs:10-41`

A drawing without anything of the editor, scaled. It is not shown: it is drawn onto a page of an exported file.

**Members**

- `public PictureControl(IReadOnlyList<ScreenShape> shapes, Size size, double scale, double maskScaling, bool transparent)` - _(no documentation)_
- `public void Render(DrawingContext context)` - _(no documentation)_

## RingMenuControl (class)

`internal sealed class RingMenuControl : Panel`

Source: `src/PressToShape.App/Controls/RingMenuControl.cs:23-435`

The ring context menu. It fills the canvas area (so a press beside the ring is caught here and closes it), and draws the wedges, their icons and the center around the point where the ring was opened. It draws what PressToShape.App.ViewModels.Editor.RingMenuViewModel holds and forwards pointer and key input to it; PressToShape.App.Workspace.RingGeometry does the math. The colors and sizes come from the theme (see the styles of the classes ringWedge, ringIcon, ringCenter and ringCenterText).

**Members**

- `public StyledProperty<double> InnerRadiusProperty` - _(no documentation)_
- `public StyledProperty<double> OuterRadiusProperty` - _(no documentation)_
- `public RingMenuControl()` - _(no documentation)_
- `public double InnerRadius { get; set; }` - The radius of the center disc. Wedges start here.
- `public double OuterRadius { get; set; }` - The outer radius of the wedges.
- `public void AdoptPointer(IPointer pointer)` - Takes over a pointer that is already down, for the long press of a finger or a pen: the ring opened under it. Its release then uses the slot it is on, and does nothing on the center (where it started) or beside the ring.
- `protected void OnDataContextChanged(EventArgs e)` - _(no documentation)_
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_
- `protected Size MeasureOverride(Size availableSize)` - _(no documentation)_
- `protected Size ArrangeOverride(Size finalSize)` - _(no documentation)_
- `protected void OnPointerMoved(PointerEventArgs e)` - _(no documentation)_
- `protected void OnPointerExited(PointerEventArgs e)` - _(no documentation)_
- `protected void OnPointerPressed(PointerPressedEventArgs e)` - _(no documentation)_
- `protected void OnPointerReleased(PointerReleasedEventArgs e)` - _(no documentation)_
- `protected void OnPointerCaptureLost(PointerCaptureLostEventArgs e)` - _(no documentation)_
- `protected void OnPointerWheelChanged(PointerWheelEventArgs e)` - _(no documentation)_
- `protected void OnKeyDown(KeyEventArgs e)` - _(no documentation)_

## RulerControl (class)

`internal sealed class RulerControl : Control`

Source: `src/PressToShape.App/Controls/RulerControl.cs:14-147`

A horizontal or vertical ruler. It asks PressToShape.App.Workspace.RulerTicks for the ticks of the current zoom and origin and draws them with the theme brushes. It does not know about documents or the canvas.

**Members**

- `public StyledProperty<Orientation> OrientationProperty` - _(no documentation)_
- `public StyledProperty<double> ZoomPercentProperty` - Zoom in percent. 100 means one document pixel per screen pixel.
- `public StyledProperty<double> OriginPxProperty` - Position of document zero along the ruler, in screen pixels.
- `public RulerControl()` - _(no documentation)_
- `public Orientation Orientation { get; set; }` - _(no documentation)_
- `public double ZoomPercent { get; set; }` - _(no documentation)_
- `public double OriginPx { get; set; }` - _(no documentation)_
- `public void Render(DrawingContext context)` - _(no documentation)_

## SketchImages (class)

`internal sealed class SketchImages`

Source: `src/PressToShape.App/Controls/SketchImages.cs:14-71`

The images of the sketch tiles a canvas shows, so that a tile is copied and uploaded once. Only the tiles of the drawing as it is keep an image. Undo holds many more tiles, and an image and a texture for each of them would take several times their memory.

**Members**

- `public int Count { get; }` - The number of images held.
- `public void Keep(IEnumerable<SketchRaster> rasters)` - Says which rasters are shown now, and lets go of the images of all other tiles.
- `public void Draw(SKCanvas canvas, SketchTile tile, SKRect box, SKSamplingOptions sampling, SKPaint paint)` - Draws a tile into the box, making its image if there is none.

**Relationships**

- Injected into `PressToShape.App.Controls.SketchRenderer.Operation`

## SketchRenderer (class)

`internal static class SketchRenderer`

Source: `src/PressToShape.App/Controls/SketchRenderer.cs:14-115`

Draws the pixels of a sketch layer, on the canvas and in exported pictures.

**Members**

- `public void Draw(DrawingContext context, ScreenSketch sketch, SketchImages? images = null)` - _(no documentation)_
- `public void Paint(SKCanvas canvas, ScreenSketch sketch, double opacity, SketchImages? images = null)` - Draws the tiles that reach the canvas, cut to the artboard. Without images no tile image is kept.
- `internal SKImage ImageOf(SketchTile tile)` - _(no documentation)_

## StrokeStyleIcon (class)

`internal sealed class StrokeStyleIcon : Control`

Source: `src/PressToShape.App/Controls/StrokeStyleIcon.cs:12-114`

Pictures a stroke cap as the end of a thick line, a stroke join as its corner, or a dash style as a line. Without a value it shows a short dash, for shapes that differ. All measures are parts of the control's size.

**Members**

- `public StyledProperty<object?> ValueProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> ForegroundProperty` - _(no documentation)_
- `public StyledProperty<IBrush?> GuideProperty` - _(no documentation)_
- `public object? Value { get; set; }` - A PressToShape.Core.Shapes.StrokeCapType, a PressToShape.Core.Shapes.StrokeJoinType, a PressToShape.Core.Shapes.StrokeDashType or null.
- `public IBrush? Foreground { get; set; }` - _(no documentation)_
- `public IBrush? Guide { get; set; }` - The color of the line through the middle, which shows where the drawn path runs and ends.
- `public void Render(DrawingContext context)` - _(no documentation)_

## TextEditorControl (class)

`internal sealed class TextEditorControl : Canvas`

Source: `src/PressToShape.App/Controls/TextEditorControl.cs:23-323`

The editor of a text on the canvas: a borderless Avalonia.Controls.TextBox at the place of the text, with its font and its rotation, so the user types where the text is. It brings the caret, the selection, the clipboard, the input method and the on-screen keyboard. The control only shows what the view model gives it and reports the content and the end of the editing: it decides nothing about the document.

**Members**

- `public StyledProperty<ScreenShape?> ShapeProperty` - The text that is edited, in screen space with its font. null when nothing is edited: the control is then empty.
- `public StyledProperty<string> EditedTextProperty` - The content of the text. The user's typing is written back to it.
- `public StyledProperty<double> LineHeightProperty` - The height of a line in screen pixels. NaN leaves it to the font.
- `public StyledProperty<ICommand?> CommitCommandProperty` - Ends the editing. Run on Escape and when the editor loses the focus to another control.
- `public AttachedProperty<bool> KeepsEditingProperty` - Set on controls that format the edited text, such as the floating bar and its popups: focus there does not end the editing.
- `public StyledProperty<IBrush?> FallbackForegroundProperty` - The brush of the text when the text has no fill. It comes from the theme.
- `public TextEditorControl()` - _(no documentation)_
- `public ScreenShape? Shape { get; set; }` - _(no documentation)_
- `public string EditedText { get; set; }` - _(no documentation)_
- `public double LineHeight { get; set; }` - _(no documentation)_
- `public void SetKeepsEditing(Control control, bool value)` - _(no documentation)_
- `public bool GetKeepsEditing(Control control)` - _(no documentation)_
- `public ICommand? CommitCommand { get; set; }` - _(no documentation)_
- `public IBrush? FallbackForeground { get; set; }` - _(no documentation)_
- `internal TextBox Box { get; }` - The box that is typed in. For tests.
- `protected void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Tests.TextEditorControlTests.Setup`

## ToolGroupButton (class)

`public sealed class ToolGroupButton : ToolToggleButton`

Source: `src/PressToShape.App/Controls/ToolGroupButton.cs:16-115`

The button of a tool group in the tablet tool column. A tap selects the current tool of the group (see PressToShape.App.Controls.ToolToggleButton). Holding the pointer down for a while runs PressToShape.App.Controls.ToolGroupButton.LongPressCommand (which opens the flyout of the group), and the click that follows the release is then swallowed, so a long press never also selects the tool. The decision is made by PressToShape.App.Workspace.LongPressTracker; this control only passes it pointer events and the time. It looks like a plain toggle button, so the tool styles apply to it.

**Members**

- `public StyledProperty<ICommand?> LongPressCommandProperty` - _(no documentation)_
- `internal Func<long> Clock { get; set; }` - The time source. Tests replace it so they need no real time.
- `public ICommand? LongPressCommand { get; set; }` - Run when the button was held down long enough.
- `protected void OnPointerPressed(PointerPressedEventArgs e)` - _(no documentation)_
- `protected void OnPointerMoved(PointerEventArgs e)` - _(no documentation)_
- `protected void OnPointerReleased(PointerReleasedEventArgs e)` - _(no documentation)_
- `protected void OnPointerCaptureLost(PointerCaptureLostEventArgs e)` - _(no documentation)_
- `protected void OnClick()` - _(no documentation)_
- `protected void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)` - _(no documentation)_
- `internal void OnTimerTick()` - One tick of the timer. Public to the tests only.

**Relationships**

- Inherits `PressToShape.App.Controls.ToolToggleButton`

## ToolToggleButton (class)

`public class ToolToggleButton : ToggleButton`

Source: `src/PressToShape.App/Controls/ToolToggleButton.cs:12-20`

A toggle button for something whose state lives in a view model: a tool in the tool column, or the icon that shows whether a panel is open. Its checked state comes only from the binding. A tap runs the command and does not flip the button by itself, so tapping the active tool again keeps it active (a plain toggle button would show it as off while the tool is still the active one, and would also lose its binding). It looks like a plain toggle button, so the tool styles apply.

**Members**

- `protected Type StyleKeyOverride { get; }` - _(no documentation)_
- `protected void Toggle()` - _(no documentation)_

**Relationships**

- Inherited by `PressToShape.App.Controls.ToolGroupButton`

## TouchSizes (class)

`internal static class TouchSizes`

Source: `src/PressToShape.App/Controls/TouchSizes.cs:11-28`

The sizes for touch and stylus, defined in Styles/Theme.axaml as the dictionary TouchSizes. The tablet layout applies them to its root, so every control below it that looks a size up with DynamicResource gets the touch value, and the desktop keeps its own. The dictionary cannot simply be merged, because Avalonia allows a dictionary only one owner. Its entries are copied instead.

**Members**

- `public string Key` - _(no documentation)_
- `public void ApplyTo(Control root)` - Puts the touch sizes into the resources of root. Does nothing if the application has no such dictionary.
