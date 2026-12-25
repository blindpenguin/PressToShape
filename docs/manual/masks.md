# Masks and clip groups

A mask limits where objects are visible. All three types are made from two or more selected objects, in **Object > Mask**.

| Command | Which object masks | Is it drawn? |
|---|---|---|
| **Make Clipping Mask** | The topmost one | No. The others show only inside it. |
| **Make Opacity Mask** | The topmost one | No. White shows, black hides, gray fades. |
| **Clip to Bottom Shape** | The bottom one | Yes. The others are clipped to it, and its outline is drawn on top. |

**Clip to Bottom Shape** is handy for shadows and highlights that follow a shape.

![A clip group: a band and a dot clipped to the circle below them](images/masks-clip-group.png)

## Working with a mask

- Double-click it to edit the objects inside.
- **Add to Mask** and **Remove from Mask** change what is in it.
- For a clipping or opacity mask, the Properties panel has **Type**, **Invert** and **Link content and mask**. Switch the link off to move the content without the mask.
- **Release Mask** turns it back into ordinary objects.

For a soft fade, give the mask object of an opacity mask a [gradient](appearance.md#gradients) from white to black.
