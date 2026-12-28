# Getting started on a tablet

The Android app has the same drawing tools as the desktop app in a layout made for a pen and fingers. It needs Android 6 or newer and is used in landscape.

## Installing

Download the file ending in `-android.apk` from the newest [nightly release](https://github.com/blindpenguin/PressToShape/releases), open it on the tablet and allow the installation from that source.

!!! warning "Updating removes your drawings"
    Every nightly build is signed with a new key, so Android does not install a newer one over the old. You have to uninstall the old app first, and **that deletes all drawings in the gallery**. Before you update, save a copy of every drawing you want to keep (**⋮** on its tile, **Save a Copy…**). After installing, bring them back with **Import…**.

## The gallery

The app starts with the gallery: every drawing with its picture, name and the time of the last change, the newest first.

![The gallery with six drawings and the buttons Select, New and Import](images/tablet-gallery.png)

- Tap a drawing to open it.
- **New** asks for the size and starts an empty drawing. It appears in the gallery once you have drawn something.
- **Import…** adds a drawing from a `.p2s` file, or makes a new drawing from a picture or an [SVG file](files.md#svg-files).
- The **⋮** button of a tile, or holding the tile, offers **Rename…**, **Duplicate**, **Save a Copy…** and **Delete**.

## Deleting several drawings

Tap **Select**, then tap the drawings you want to remove, or **Select all**. **Delete** asks once and then removes them for good. **Cancel**, or Android's Back, ends the selection without deleting.

![The gallery in select mode with two drawings ticked](images/tablet-gallery-select.png)

## Your first drawing

1. Tap **New**, pick a size and press **Create**.
2. Tap the **Rectangle** button at the left and draw with the pen. The first time the pen touches the canvas, the app asks whether to [draw with the pen only](tablet-pen.md).
3. Tap a color button at the bottom left to choose the fill or the outline color.
4. Tap the gallery button at the top left to go back.

There is no Save: the app saves your drawing by itself while you work and when you leave it. To hand it to someone, use **Save a Copy…** or **Export…** in the [actions panel](tablet-screen.md#the-actions-panel).

Next: [The tablet screen](tablet-screen.md).
