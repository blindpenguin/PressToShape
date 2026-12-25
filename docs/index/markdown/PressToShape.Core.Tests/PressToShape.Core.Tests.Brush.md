# PressToShape.Core.Tests.Brush

Project: PressToShape.Core.Tests

## BrushFilledTests (class)

`public sealed class BrushFilledTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushFilledTests.cs:11-116`

_(no documentation)_

**Members**

- `public void Filled_StraightStroke_HasTheBrushWidthAndRoundEnds()` - _(no documentation)_
- `public void Filled_Taper_NarrowsBothEnds()` - _(no documentation)_
- `public void Filled_Pressure_SetsTheWidth(double pressure, double height)` - _(no documentation)_
- `public void Filled_PressureOffOrNotReported_UsesTheFullWidth()` - _(no documentation)_
- `public void Filled_Click_GivesADotWithoutTaper()` - _(no documentation)_
- `public void Filled_CrossingStroke_FillsTheCrossingAndKeepsTheLoopOpen()` - _(no documentation)_
- `public void Filled_NoPositions_ReturnsNothing()` - _(no documentation)_
- `public void Filled_LongStroke_IsQuick(double width)` - _(no documentation)_

## BrushLineTests (class)

`public sealed class BrushLineTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushLineTests.cs:11-167`

_(no documentation)_

**Members**

- `public void Line_ArcWithShake_FollowsItWithFewNodes(double smoothing)` - _(no documentation)_
- `public void LinePreview_WhileDrawing_KeepsWhatIsAlreadyDrawn(double smoothing)` - _(no documentation)_
- `public void Line_WholePixelPositionsWithoutSmoothing_StillHasFewNodes()` - _(no documentation)_
- `public void Line_SharpTurn_KeepsACornerNode()` - _(no documentation)_
- `public void Line_EndingAtItsStart_Closes()` - _(no documentation)_
- `public void Line_SmallWiggleAroundItsStart_StaysOpen()` - _(no documentation)_
- `public void Line_Zoomed_UsesScreenPixelsForTheAccuracy()` - _(no documentation)_
- `public void Line_NoMovement_ReturnsNull()` - _(no documentation)_
- `public void Line_DegenerateMovements_GiveAPath(double smoothing)` - _(no documentation)_
- `internal List<BrushSample> Segment(double x1, double y1, double x2, double y2)` - _(no documentation)_
- `internal double DistanceTo(DocumentSubPath path, double x, double y)` - _(no documentation)_

## BrushTestGeometry (class)

`internal static class BrushTestGeometry`

Source: `tests/PressToShape.Core.Tests/Brush/BrushTestGeometry.cs:7-36`

_(no documentation)_

**Members**

- `public int Winding(IReadOnlyList<DocumentSubPath> paths, double x, double y)` - _(no documentation)_
