# Device and desktop check

Date: 2026-12-26. Tablet: TB336FU, Android 16, Debug build. Desktop: Linux, on a private virtual X screen. Only own test pictures were used; the test drawings and pictures were removed afterwards.

## Tablet
| Check | Result |
|---|---|
| Share one picture to the stopped app | New drawing in its size, named after the file |
| Share four 4096 x 3072 photos, one after another, into the running app | All four in the open drawing; 18.5 MB file; no crash |
| Actions panel, File tab | "Import Image…" and "Take Photo" are there |
| Take Photo, then Back in the camera app | Back in the drawing, nothing changed, no file left in the cache |
| Copy writes the clipboard marker | Read back as `presstoshape.copy` |
| Drag one of four large photos | First about 145 ms per frame. With a 384 MB GPU cache 22 ms, the same as with one small picture |
| Memory with four large photos | About 920 MB total PSS |
| Saving the 18.5 MB drawing | About 0.7 s (first time 1.2 s). Autosave does it in the background; leaving the app does it on the UI thread |

A share made with `adb shell am start` needs `-d <uri>` as well, or the app gets no right to read the file.

## Desktop
| Check | Result |
|---|---|
| Drop a picture file on the canvas | Imported, centered on the drop point |
| Crop by menu and ring menu, confirm with Enter | Works |
| Paste a bitmap copied by another program | Imported once the window has the focus |
| Copy an object, then paste | The object, not the older picture |

## Found and fixed
- A shared file without a name was reported as ": The file cannot be read." It is now called "Picture".
- The Crop button did not show in the desktop Properties panel (its section is hidden there). It is now next to the flip buttons.

## Not checked, for the owner
- Gallery "Import…" and "Import Image…" through the Android file picker (the picker shows private files).
- Taking a photo and keeping it.
- Sharing from a real gallery or browser app, several pictures at once.
- Pasting a picture copied in another Android app.
- Crop by finger and pen.
- How it feels with large photos: pan and zoom were not measured, and more than about six 4096 px photos exceed the GPU cache.
- Frame rate with large photos on the desktop.
- Windows, and a real file manager on Wayland as the source of a drop.
