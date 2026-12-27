# Files

## New and open

- **File > New** (`Ctrl+N`) opens the new document dialog. It offers presets under **Paper**, **Screen**, **Square** and **Device**, and a **Custom size** in `px`, `mm` or `in`, in **Portrait** or **Landscape**.
- **File > Open…** (`Ctrl+O`) opens a PressToShape file.
- **File > Open Recent** lists the files you used last.

## Open a drawing from outside

**From the command line** (Linux and Windows), give the path of one or more `.p2s` files, for example `PressToShape.Desktop logo.p2s`. Each file opens in a window of its own, without the new document dialog. If you restore [unsaved work](#autosave-and-recovery) at that start, the files open in further windows.

**By double-click** (Linux): switch on **Open .p2s files with PressToShape** under **Edit > Preferences…**, in **General**, and press **OK**. For your user account only, this

- opens `.p2s` files in PressToShape when you double-click them,
- gives them the PressToShape icon,
- adds PressToShape to the application menu.

Switching it off removes all three. If you move the app, or start a newer AppImage with another file name, start it once by hand: it then updates the registration.

On Windows there is no such switch yet. You can choose PressToShape yourself with **Open with** in the Explorer.

## Artboard size

**File > Document Settings…** (on the tablet on the **File** tab of the actions panel, the **⋮** button) changes the size of the artboard of the open document.

![The Document Settings dialog](images/files-document-settings.png)

- Enter **Width** and **Height** in `px`, `mm` or `in`, or turn the artboard with **Portrait** and **Landscape**. A value you do not touch keeps its exact size. The dialog remembers the unit you applied last.
- The **Anchor** picks what stays put. With the center, the artboard grows or shrinks evenly on all sides; with **Top left**, only at the right and bottom.
- The drawing and the guides move along. Nothing is scaled, cut off or deleted, so what lies outside a smaller artboard is still there.

**Apply** is one undo step, and the view then shows the whole artboard.

## Save and export

- **File > Save** (`Ctrl+S`) and **File > Save As…** (`Ctrl+Shift+S`) write a PressToShape file (`.p2s`). It keeps layers, groups, live shapes, generators, mirrors and masks editable. A `.p2s` file is a ZIP file that holds the drawing and its [pictures](images.md). Versions of PressToShape from before this format cannot open it.
- **File > Export…** (`Ctrl+E`, also the toolbar's **Export** button, and on the tablet on the **File** tab of the actions panel, the **⋮** button) opens a window with a preview of the result and the size of the file. Choose the format, set its options and press **Export** to pick the file. The window remembers your choices. Hidden objects and whatever lies outside the artboard are left out.

![The export window with the preview on the left and the options on the right](images/files-export.png)

| Format | Good for | Options |
|---|---|---|
| PNG | Sharing online | Size, transparent background |
| JPEG | Small files that every program opens | Size, quality. The background is always white. |
| WebP | Small files for the web | Size, quality, transparent background |
| SVG | Other drawing programs and browsers | Transparent background |
| PDF | Printing and sending | Transparent background |

**Size** is in pixels, or **1x**, **2x** and **4x** of the artboard; width and height keep the proportions, and neither can exceed 8192. Without a transparent background, the background is white. A PDF has one page as large as the artboard; shapes and text stay sharp at any zoom, and mask groups are stored as pictures at 300 dpi. PressToShape cannot open any of these files again, so keep your `.p2s` file.

When there are unsaved changes, PressToShape asks before it replaces the drawing or closes.

## Autosave and recovery

While you work, PressToShape keeps a private **recovery copy** of unsaved changes. It never writes into your own file by itself.

If the app or the computer stops unexpectedly, the next start offers **Recover unsaved work**. **Restore** opens a drawing, still marked as unsaved. **Discard** deletes that copy.

You can switch this off with **Keep a recovery copy of unsaved work** under **Edit > Preferences…**, in **General**.

## Crash reports

If PressToShape ends unexpectedly, it saves a report on your device. At the next start, after the recovery of unsaved work, a message tells you so. Nothing is sent anywhere.

- **Copy report** puts the text on the clipboard, to paste into a bug report.
- **Open log folder** (Linux and Windows) shows the report files.
- **Share** (tablet) hands the text to another app.

A report holds the version of PressToShape, the operating system, the time and the technical details of the error. It holds no drawing content. Your home folder and file names are taken out; this works by pattern, so read a report before you publish it.

The five newest reports are kept, in `~/.local/share/PressToShape/crashes` on Linux and `%LOCALAPPDATA%\PressToShape\crashes` on Windows. On the tablet they are in the app's private storage.
