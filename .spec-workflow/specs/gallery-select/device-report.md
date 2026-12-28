# Device report: Select mode in the gallery

Tablet TB336FU, Android 17, Release build. Taps injected with `adb`.

| Check | Result |
|---|---|
| Select, tick two tiles | count, check marks and accent borders; tile menus hidden |
| Cancel | mode left, nothing deleted |
| Delete two test drawings | one question naming 2 drawings; only those two gone; mode left |
| Select all | every tile ticked, "14 selected" |
| Android Back while selecting | mode left, app stays, nothing deleted |

Not checked: a long press in select mode on the device (covered by a headless test), an unreadable recovery copy and a
failing delete (view model tests only).
