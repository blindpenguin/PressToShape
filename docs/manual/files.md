# Files

## New and open

- **File > New** (`Ctrl+N`) opens the new document dialog. It offers presets under **Paper**, **Screen**, **Square** and **Device**, and a **Custom size** in `px`, `mm` or `in`, in **Portrait** or **Landscape**.
- **File > Open…** (`Ctrl+O`) opens a PressToShape file.
- **File > Open Recent** lists the files you used last.

## Save and export

- **File > Save** (`Ctrl+S`) and **File > Save As…** (`Ctrl+Shift+S`) write a PressToShape file (`.p2s`). It keeps layers, groups, live shapes, generators, mirrors and masks editable.
- **File > Export…** (`Ctrl+E`, also the toolbar's **Export** button, and on the tablet in the overflow menu) opens a window with a preview of the result and the size of the file. Choose the format, set its options and press **Export** to pick the file. The window remembers your choices. Hidden objects and whatever lies outside the artboard are left out.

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
