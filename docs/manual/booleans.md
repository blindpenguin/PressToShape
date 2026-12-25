# Boolean operations and live shapes

Select two or more rectangles, ellipses or closed paths, then combine their areas.

## One-time operations

In the **Path** menu:

| Command | Result |
|---|---|
| **Union** | Everything covered by any shape |
| **Difference** | The bottom shape minus the others |
| **Intersection** | Only what all shapes cover |
| **Exclusion** | What an odd number of shapes covers |

The originals are replaced by one path with the look of the bottom shape. `Ctrl+Z` brings them back.

**Path > Combine** puts shapes into one path without changing their outlines, so that inner shapes become holes. **Break Apart** splits it again.

## Live shapes

A live shape does the same but keeps the parts editable. Choose **Path > Live Shape > Make** and one of the four operations.

![A live shape selected: the outlines of its parts are shown over the result](images/booleans-live-shape.png)

- Double-click the live shape to move and edit its parts. The result follows while you drag.
- Each part has its own **Mode** in the Properties panel: **Add**, **Subtract**, **Intersect** or **Exclude**. Parts are applied from the bottom up.
- The live shape has its own fill and stroke. Those of the parts are not drawn.
- **Path > Live Shape > Expand** turns the result into an ordinary path. **Release** gives you the parts back.
