# Platform check

Date: 2026-12-25. Avalonia 12.1.6. Tried with throwaway programs outside the repository (removed afterwards).
Linux: on a private virtual X screen (Xvfb). Tablet: TB336FU, Android 16, a temporary app (uninstalled afterwards).

| Case | Linux (X11) | Tablet |
|---|---|---|
| Read a picture from the clipboard | Works (`TryGetBitmapAsync`) | Works, from a content URI set with Android's `ClipboardManager` |
| Read copied image files | Works when Avalonia put them there | A copied image URI arrives as a bitmap, not as a file |
| Text marker (write, read back) | Not tried | Works |
| Drop a file on a window | Works, with the position (`DragDrop`) | Not part of the feature |
| Put a picture on the clipboard | Works | Does nothing (not needed by the design) |

## Result
No gap for the design: the Android head needs no clipboard of its own (task 13 uses Avalonia on both).

## Not tried
- A real file manager or image program as the source on the desktop, and the Wayland desktop itself. A Tk program that offered a file list got no files; this may be Tk.
- A picture copied in another Android app (another app's content URI).
- Windows.
