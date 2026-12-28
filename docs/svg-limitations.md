# SVG import: current limitations

As of 2026-12-28, for later work on W3C (SVG 1.1 / SVG 2) conformance. The list comes from reading
`src/PressToShape.Core/IO/Svg/`. No W3C test suite has been run, so expect it to be incomplete.

- **Reported:** the message after an import names it.
- **Silent:** nothing tells the user. These are the ones to look at first.

## Silently different

### Rendering
- A nested `svg`, a `symbol` or `preserveAspectRatio="... slice"` does not clip content outside its viewport
  (embedded pictures are cropped).
- A color in an unknown syntax (`hwb()`, `lab()`, `lch()`, `color()`, `context-fill`, `var()`) gives no paint.
- `em`, `%` and keyword font sizes do not depend on the parent's size: `em` and `%` count from 16 px, keywords give 16 px.
  `em` in other lengths is 16 px too.
- Units such as `vw`, `vh` or `ch`, and `calc()`, are not understood.
- Not read at all: `stroke-dashoffset`, `stroke-miterlimit`, `paint-order`, `vector-effect`, `mix-blend-mode`,
  `color-interpolation`, `clip-rule`.
- A clip path of several shapes becomes one path, so overlaps may differ.
- A clip path on a `clipPath` element itself is not applied.
- `clipPathUnits="objectBoundingBox"` uses the box in the document, which is off for turned content.
- `mask-type="alpha"`, `maskUnits` and the mask's own region are not read.
- A radial gradient's `fr` is not read, and its focal point is limited.

### Text
- Only the first value of an `x`, `y` or `dy` list counts. `dx`, `rotate`, `textLength` and `lengthAdjust` are not read.
- Only the first line's `x` counts.
- Not read: the `font` shorthand, `dominant-baseline`, `alignment-baseline`, `baseline-shift`, `text-decoration`,
  `writing-mode`, `direction`, `word-spacing`, `font-stretch`, `font-variant`.
- Only the first font family is used. Web fonts are not loaded.

### Styles and structure
- Geometry and `transform` given as CSS properties are not read (attributes only).
- `switch` does not test `systemLanguage` or `requiredFeatures`.
- A broken path is kept up to the error without a note (the spec allows this).
- `animate` and the like inside a shape are ignored.

## Left out or changed, reported

- Filters, patterns (the fallback color is used) and markers.
- Gradient spread `reflect` and `repeat` (shown as `pad`).
- Dash patterns longer than one dash and one gap.
- Slant on rectangles, ellipses, texts and pictures.
- Mirrored texts (shown unmirrored).
- Stroke width or text under an uneven scale (one width is used).
- Mixed text styles (the first style is used), text on a path.
- Style rules other than type, class and id selectors: combinators, attribute and pseudo selectors, all at-rules.
- Elements that are not supported, such as `foreignObject` or `script`.
- Linked pictures, and embedded ones that cannot be read (only base64 `data:` URIs are).
- Damaged elements, such as a reference to a missing `id` or a CSS shape in `clip-path`.

## By design

- Nothing outside the file is read: no other files, no network, no scripts.
- Limits: 32 MB of XML, 20,000 objects, 200,000 nodes, 64 levels, and the app's largest page size.
- Only top-level Inkscape layers become layers. Other groups stay groups.
- Arcs and rounded corners with unequal radii become cubic curves.
- Live shapes, generators and mirrors of our own export come back as plain shapes.
