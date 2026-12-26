# PressToShape.Benchmarks

Project: PressToShape.Benchmarks

## GeneratorBenchmarks (class)

`public class GeneratorBenchmarks`

Source: `tests/PressToShape.Benchmarks/GeneratorBenchmarks.cs:16-71`

One change of a generator as a drag makes it: new settings, the copies and the scene the canvas draws. The budget of the requirements: 500 copies of a simple shape at least 30 times a second (33 ms), 2000 copies under 200 ms. The last case draws the most shapes a generator can (2000 copies of a group of five).

**Members**

- `public int Shapes { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public int Change()` - _(no documentation)_
- `public int DragHandle()` - _(no documentation)_

## GradientBenchmarks (class)

`public class GradientBenchmarks`

Source: `tests/PressToShape.Benchmarks/GradientBenchmarks.cs:21-99`

500 gradient shapes, with the real renderer. The budget of the requirements: dragging a handle at least 30 times a second (33 ms). One drag move changes the gradient, builds the handles of all shapes and redraws.

**Members**

- `public bool Radial { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public void Cleanup()` - _(no documentation)_
- `public byte Redraw()` - _(no documentation)_
- `public byte Drag()` - _(no documentation)_

## LiveShapeBenchmarks (class)

`public class LiveShapeBenchmarks`

Source: `tests/PressToShape.Benchmarks/LiveShapeBenchmarks.cs:17-89`

How long the result of a live shape takes: four overlapping wavy outlines with the same number of curved nodes each, combined in the four modes (the first is the bottom, then Add, Subtract, Exclude). The 200 node case is the budget of the requirements (under 200 ms for a live shape of normal size); the larger sizes show whether PressToShape.Core.PathOperations.BooleanEngine.BackgroundNodeLimit also fits a fold of more than two operands. Total nodes are four times the parameter. The result of a live shape is remembered for one instance, so every run computes a new shape.

**Members**

- `public int NodesPerChild { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public int Result()` - _(no documentation)_
- `public int FoldOnly()` - _(no documentation)_

## MaskBenchmarks (class)

`public class MaskBenchmarks`

Source: `tests/PressToShape.Benchmarks/MaskBenchmarks.cs:20-93`

One redraw of the canvas with a mask group that fills the window, with the real renderer. The budget of the requirements: 500 nodes at least 30 times a second (33 ms). The content has four paths of 100 nodes, the mask or base is a fifth one.

**Members**

- `public MaskType Type { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public void Cleanup()` - _(no documentation)_
- `public byte Redraw()` - _(no documentation)_

## MirrorBenchmarks (class)

`public class MirrorBenchmarks`

Source: `tests/PressToShape.Benchmarks/MirrorBenchmarks.cs:15-54`

One change of a mirror as a drag of its axis makes it: new settings, the joined result and the scene the canvas draws. The budget of the requirements: 500 source nodes at least 30 times a second (33 ms). The last case is the largest mirror a document may hold.

**Members**

- `public int Nodes { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public int Change()` - _(no documentation)_

## PathOperationBenchmarks (class)

`public class PathOperationBenchmarks`

Source: `tests/PressToShape.Benchmarks/PathOperationBenchmarks.cs:15-66`

How long a boolean operation takes for two overlapping outlines with the same number of curved nodes each. The 200 node case is the budget of the requirements (under 200 ms); the larger sizes show where the work should leave the UI thread (PressToShape.Core.PathOperations.BooleanEngine.BackgroundNodeLimit). Total nodes are twice the parameter.

**Members**

- `public int NodesPerOperand { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public int Union()` - _(no documentation)_
- `public int Difference()` - _(no documentation)_

## Program (class)

`internal static class Program`

Source: `tests/PressToShape.Benchmarks/Program.cs:6-25`

_(no documentation)_

## ShapeOperationBenchmarks (class)

`public class ShapeOperationBenchmarks`

Source: `tests/PressToShape.Benchmarks/ShapeOperationBenchmarks.cs:20-136`

How long the shape operations take on a large drawing: a grid of rectangles and ellipses on one layer, all of them selected. Every benchmark leaves the state as it found it (changes are undone and everything is selected again), so runs are comparable. Benchmarks whose description says "reselect" include the cost of selecting all again. The numbers should grow roughly in proportion to the shape count. A jump by far more than 10 times from 1,000 to 10,000 shapes means a step became quadratic.

**Members**

- `public int ShapeCount { get; set; }` - _(no documentation)_
- `public int[] Counts { get; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public void SelectAll()` - _(no documentation)_
- `public void MarqueeSelect()` - _(no documentation)_
- `public int Overlay()` - _(no documentation)_
- `public int HitTest()` - _(no documentation)_
- `public void HandleDrag()` - _(no documentation)_
- `public void GroupMove()` - _(no documentation)_
- `public void Nudge()` - _(no documentation)_
- `public void Duplicate()` - _(no documentation)_
- `public void Cut()` - _(no documentation)_
- `public void CopyPaste()` - _(no documentation)_
- `public bool Values()` - _(no documentation)_
- `public byte[] SaveProject()` - _(no documentation)_
- `public byte[] ExportSvg()` - _(no documentation)_

## WidthStrokeBenchmarks (class)

`public class WidthStrokeBenchmarks`

Source: `tests/PressToShape.Benchmarks/WidthStrokeBenchmarks.cs:10-32`

What a drag of a width point costs: the stroke pieces of a wavy line, computed anew for every move.

**Members**

- `public int Nodes { get; set; }` - _(no documentation)_
- `public void Setup()` - _(no documentation)_
- `public int Pieces()` - _(no documentation)_
