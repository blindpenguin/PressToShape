# Tablet: usability problems and ideas

Status: **collected** (2026-12-26). Observations of the owner on the tablet, with ideas. Nothing here is decided or built.
Each item that is picked up goes through a spec.
Items 1 and 2 were built on 2026-12-26 (spec `tablet-panel`), item 3 (spec `pen-only-drawing`), item 4 (spec `tablet-floating-bar`), item 5 (spec `brush-performance`) and item 6 (spec `brush-extend-path`).

## 1. The Properties panel opens and closes slowly

**Problem:** showing or hiding the panel takes a noticeable moment.

**Measured** (2026-12-26, on the tablet, release build, one rectangle selected): Properties takes about 530 ms to open and
110 ms to close. With nothing selected it is about 450 and 100 ms. Layers takes about 40 to 60 ms and History about 15 ms
to open. Debug builds are slower still.

**Cause:** closing sets the panel's content to nothing (`TabletPanelViewModel`), so the view is thrown away and built again
at every opening. A trial that kept the views and only hid them opened in 4 to 5 ms and closed in 2 ms. The first opening
stayed at about 670 ms.

**Done:** the views are kept and Properties is built ahead; it opens in a few milliseconds.

## 2. A tap on the canvas draws while the panel is open

**Problem:** with a drawing tool active and the panel open, a tap on the canvas (often meant to get back to the drawing)
starts a shape at once.

**Done:** with Pen, Brush, Rectangle, Ellipse or Text, the first press only closes the panel. With the other tools the panel
now stays open. There is no pin (decided).

## 3. The palm draws

**Problem:** a hand resting on the screen makes the drawing tool react.

**Done:** the switch "Draw with the pen only", off by default, asked at the first pen touch. Fingers then move the view and tap to
select, and never draw or move anything. A palm is not recognized as such.

**What is known** (see [palm-detection.md](palm-detection.md)): while the pen is near, this tablet rejects touches by itself. A
palm **without** the pen near was never tested. A reliable detection of a palm is not something we can promise: Android sent
no palm signal in the tests, and the size of a palm contact was not measured.

**Ideas**
- **Pen draws, fingers navigate** (a setting, as other apps have it): with it on, only the pen uses drawing tools; one or two
  fingers move and zoom the view, and taps still work on buttons and for selecting. It does not have to recognize a palm, so
  it is reliable. Recommended.
  - Switch it on by itself the first time a pen is used, with a short notice, or leave that to the user.
  - Decide per action: drawing and node editing by pen only; selecting and moving objects by finger too?
- **Contact size:** ignore large touches. Needs a hook in the Android project and samples of real palm sizes. A wrong limit
  would also swallow fingers.
- Keep the finger-and-pen idea from the palm notes (a held finger as a modifier) in mind: this tablet ends the finger when
  the pen arrives, so it cannot work here.

## 4. Every small setting needs the panel

**Problem:** changing one value means opening the panel, finding the section, changing it and closing the panel.

**Ideas**
- **A. A floating bar** over the canvas that shows the few settings that fit what is selected or which tool is active. The
  app already has bars like this (generator, crop, Simplify). Recommended.

  | Selected or active | On the bar |
  |---|---|
  | Object | fill, stroke, stroke width, opacity |
  | Node | Corner, Smooth, Symmetric; straight or curved segment; delete |
  | Text | font size, bold, italic, alignment |
  | Brush | width, smoothing |

  It sits at a fixed edge or near the selection, never under the hand, and hides while something is dragged.
- **B. The ring menu** (long press) with slots that depend on the selection, for example the node types on a node. Good for
  choices with a few fixed answers. Poor for values such as width or opacity, which need a slider. Today its slots are the
  same for every object.
- **C. Both:** the bar for values, the ring for actions.
- A "more…" button on the bar opens the panel at the matching section.
- Later: let the user choose what is on the bar or the ring (see "Customizable ring slots" in the
  [feature gap](feature-gap.md)).

**Done** (spec `tablet-floating-bar`, 2026-12-26): a bar at the top of the canvas with the settings of the brush, the text,
the selected object or node, or the next shape. More opens the panel at the matching section. The ring menu is unchanged.

## 5. The Brush lags on long strokes

**Problem:** a clear delay on the tablet with long lines, mostly with curves. Still clearly laggy on a Release build (the owner, 2026-12-26).
Desktop not tried.

**What is known** (from the code, and timed on the desktop PC, not on the tablet):

- Every pen position reprocesses the whole stroke from its start, including each of the several positions one event carries.
- With pen pressure the line has a changing width. Its outline is rebuilt from the whole stroke to draw it: about 5 ms at 4,000
  positions on the desktop PC, and about 1 ms for the smoothing. Drawing that outline on screen was not timed.

**Done** (spec `brush-performance`, 2026-12-26): one update per pen event, the finished part is kept, and the stroke has its own layer.

## 6. A path cannot be continued

**Problem:** after lifting the pen, for example to move the view, the line cannot be extended.

**Ideas:** drawing from an end of a path continues it. A larger step: short strokes that build up one longer brush line.

**Done** (spec `brush-extend-path`, 2026-12-26): a Brush stroke from an end of a line carries it on, redraws its tail, closes it
or joins another line.

## 7. The floating bar flashes while drawing (done)

**Problem** (the owner, 2026-12-28): the bar of item 4 goes away and comes back with every stroke, which is very distracting.
It can also be in the way where it is.

**Idea** (the owner): put it at the side and keep it there, like a stripped-down version of the desktop's Properties panel on
the left, with the content of the floating bar.

**Done** (2026-12-28, spec `tablet-side-bar`): the bar is now a slim column of icons docked left of the canvas, and it does
not change during a stroke.
