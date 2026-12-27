# Device check: Merge nodes (2026-12-27)

Release build. Scratch drawings only, deleted afterwards.

## Desktop (Linux, private X display)
- Two brush lines, both ends picked with click and Shift-click, Path > Merge Nodes > In the Middle: one object, merged node selected.
- With "Taper ends" on, the joined line is pinched where the two meet: the widths stay, as designed.

## Tablet
- One end tapped with the pen or finger, the other held: both picked, the floating bar offers Merge.
- Merge > At first: one object, the node sits at the end picked first and stays selected, Merge is greyed out. One Undo restores both lines.
- Found and fixed: the choices in the popup closed it and did nothing (the popup closed before the command ran). Test: `Press_OnAMergeChoice_MergesAndClosesThePopup`.

## Not checked on a device
- Merge from the Properties panel on the tablet, "In the middle" and "At last" on the tablet, closing a line, rotated objects (unit tests only).
- Windows.
