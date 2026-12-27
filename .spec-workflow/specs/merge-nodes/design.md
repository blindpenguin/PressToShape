# Design: merge path nodes

## Overview

A Core class holds the merge rules. `NodeEditor` runs it as one history step, and three places call `NodeEditor`. The
editor additionally remembers the order in which nodes were picked, and a long press picks nodes by touch.

## Steering alignment

Rules in Core without UI, UI in App (`structure.md`). No new packages.

## Code reuse

- `PathNodeEditing`, `PathBuffer`, `WidthRemap.Removed`, `NodeTypes`: editing and collapsing nodes.
- `PathExtension` (`Reversed`, the node and width concatenation of `Append`): joining two lines.
- `NodeEditor.Targets()`: hidden and locked objects, rectangle and ellipse conversion.
- The sibling rule of the Brush's join (`CanvasInteraction.BrushExtend.cs`): same layer and group.
- `LongPressTracker` and `CanvasAreaViewModel.LongPress.cs`: holding a node.

## Components

### Core: `Shapes/PathMerge.cs`

- `enum MergeTargetType { First, Middle, Last }`
- Input: the paths with their picked nodes, each with its pick rank, in Layers order (upper first).
- `CanMerge(...)` and `Merge(...)`; `Merge` returns the changed paths, the removed object and the merged nodes.
- **Which case:** exactly two picked nodes that are both ends of open lines, and not neighbors on a two-node line, make a
  join or a close. Otherwise each stretch of picked neighbors is collapsed. Picked single nodes are left alone.
- **Unavailable:** nothing to merge, or any line would end with one node.
- **Order:** the lower rank is "first". Equal ranks (frame pick): along the line, starting where the stretch starts, also
  when it runs over the start of a closed line. Two ends on two objects: the upper object's end. On one line: its start.
- **Position:** the first or last node's anchor, or the average of the anchors.
- **Handles:** the incoming handle of the stretch's start and the outgoing handle of its end, moved along. Smooth if they
  lie on one line, otherwise corner.
- **Widths, stretch:** `WidthRemap.Removed`, as when the other nodes of the stretch are deleted.
- **Widths, join or close:** the width points of both ends are kept unchanged, without the Brush's ramp. The merged
  node takes the first end's width, the last end's, or the average, matching the position. Widths of the other object
  are scaled by the ratio of the stroke widths.

### Core: two objects

The upper object stays (look, name, rotation). The lower object's nodes are converted into its frame, its line is turned
so that the ends meet, its other sub-paths move over, and the lower object is removed. The joined line runs in the
direction of the upper line.

### App: pick order

`EditorState.Nodes.cs` keeps a rank per selected node beside `SelectedNodes`, which stays a set, so its users do not
change.

| Pick | Rank |
|---|---|
| Plain click | The node alone, rank 0 |
| Shift-click or long press | One higher than the highest |
| Frame, segment click | One shared new rank for all of them |

### App: actions

- `NodeEditor.Merge(MergeTargetType)` and `CanMerge`: one step `HistoryStepType.MergeNodes` ("Merge nodes"), then the
  merged nodes are selected.
- **Properties, Node section:** a "Merge" row with **At first**, **In the middle**, **At last**, shown for both node
  tools (outside `ShowNodeTypeTools`).
- **Floating bar:** one **Merge** button that opens a popup with the three actions.
- **Desktop Path menu:** submenu **Merge Nodes** with the three entries (`PathMenuCommands`, `MenuBarViewModel`).

### App: long press

- The press is watched for a finger or pen on a node with Direct Select or the Node tool.
- A press on a node replaces the pick at once, so the pick from before the press is remembered. When the long press
  fires, the drag is aborted, that pick is restored and the node is toggled.
- Moving beyond the slop ends the watching, and the drag works as before. The ring menu stays with the Select tool.

## Data

No change to the file format. The pick rank is editor state only.

## Error handling

Unavailable merges are greyed out, so there are no messages. A width list over its limit is reduced, as after a Brush
join.

## Testing

- Core: each case, position, handles and type, widths, closed-line wrap, rotated objects, one-node results.
- App: pick ranks, `NodeEditor.Merge` as one undo step, enabled state, sibling rule, long press with a fake clock, the
  menu, translations.
- Manual: `docs/manual/drawing.md`, its Node screenshot, and `feature-gap.md`.
- Desktop on a private display; touch and pen on the owner's tablet.
