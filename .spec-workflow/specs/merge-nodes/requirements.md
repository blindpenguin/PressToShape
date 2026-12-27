# Requirements: merge path nodes

## Introduction

Path nodes can be moved, changed and deleted, but not merged. This spec adds **Merge**: neighboring nodes collapse into
one, and two line ends become one node, which closes a line or joins two lines.

It serves "Edit paths node by node" of `product.md` on the desktop and the tablet.

## Requirements

### R1: What can be merged

**User story:** As a user, I want to merge picked nodes, so that I can clean up a shape or connect lines.

1. WHEN neighboring nodes of a line are picked THEN each unbroken stretch of picked neighbors SHALL become one node. On
   a closed line a stretch may run over its start.
2. WHEN exactly two nodes are picked AND both are ends of open lines THEN Merge SHALL connect them: two ends of one line
   close it, ends of two lines make one line.
3. The two lines MAY be parts of one object or two objects. Two objects SHALL be joinable only when both are in the same
   layer and group. The result is one object with the look of the upper one.
4. IF a merge would leave a line with a single node THEN Merge SHALL be unavailable.
5. IF the picked nodes hold neither a stretch of neighbors nor two line ends THEN Merge SHALL be unavailable.
6. Hidden and locked objects SHALL stay unchanged, as with the other node edits.

### R2: Where the merged node sits

**User story:** As a user, I want to choose where the merged node ends up, so that the shape stays as I want it.

1. Merge SHALL offer three actions: **At first**, **In the middle** and **At last**.
2. WHEN the nodes were picked one by one THEN "first" and "last" SHALL mean the node picked first and last.
3. WHEN the nodes were picked with a frame THEN "first" and "last" SHALL follow the direction of the line. Nodes added
   one by one afterwards count as picked later.
4. WHEN two ends were caught by one frame AND belong to two lines THEN "first" SHALL be the end of the upper object. On
   one line it is the line's start.
5. "In the middle" SHALL be the average position of the merged nodes.
6. WHEN several stretches are merged at once THEN the action SHALL apply to each stretch on its own.
7. Ends that are apart SHALL both move to that place; no segment is added between them.

### R3: Result

**User story:** As a user, I want the drawing to keep its character after a merge, so that I need little repair.

1. The handles that point to the remaining neighbors SHALL keep their shape and move with the node.
2. The merged node SHALL be smooth if these handles lie on one line, otherwise a corner.
3. The line's thickness (width points) SHALL stay where it was along the line, also across a join.
4. The merged nodes SHALL be picked afterwards.
5. A merge SHALL be one undo step.
6. A rectangle or ellipse SHALL become a path in the same step, as with the other node edits.

### R4: Where Merge is offered

**User story:** As a user, I want Merge next to the other node actions, so that I find it.

1. The Node section of the Properties panel SHALL offer the three actions with Direct Select and with the Node tool.
2. The tablet's floating bar SHALL offer them when nodes are picked.
3. The desktop **Path** menu SHALL offer them.
4. An action that is unavailable SHALL be greyed out.
5. All texts SHALL be translated, and the user manual SHALL describe Merge.

### R5: Picking nodes one by one by touch

**User story:** As a tablet user, I want to add single nodes to the pick, so that I can choose the order without a
keyboard.

1. WHEN a finger or pen holds a node with Direct Select or the Node tool THEN the node SHALL be added to the picked
   nodes, or removed if it already is one.
2. Holding a node SHALL NOT move it. A drag that starts right away moves nodes as before.

## Non-goals

- A keyboard shortcut for Merge.
- Joining closed lines, or ends across layers or groups.
- Adding a segment between two ends instead of merging them.
- Merging by dragging one node onto another.
- Showing Corner, Smooth and Symmetric with Direct Select (a separate item of the feature gap).

## Non-Functional Requirements

- **Architecture:** the merge rules live in Core, without UI, and are unit-tested.
- **Performance:** a merge on a path with 1000 nodes shows at once.
- **Usability:** buttons have tooltips and accessible names and are large enough for touch on the tablet.
- **Verification:** desktop on the owner's PC, touch and pen on the owner's tablet. No emulator.
