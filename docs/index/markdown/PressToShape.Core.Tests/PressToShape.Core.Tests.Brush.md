# PressToShape.Core.Tests.Brush

Project: PressToShape.Core.Tests

## BrushLineTests (class)

`public sealed class BrushLineTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushLineTests.cs:11-169`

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

## BrushWidthTests (class)

`public sealed class BrushWidthTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushWidthTests.cs:10-74`

_(no documentation)_

**Members**

- `public void Line_Pressure_GivesFewPointsThatFollowItWithinTheTolerance()` - _(no documentation)_
- `public void Line_NoPressureReported_IsEven()` - _(no documentation)_
- `public void Line_Taper_PointsBothEndsOverFourBrushWidths()` - _(no documentation)_
- `public void Line_EndingAtItsStart_ClosesOnlyWithoutTaper(bool taper, bool closed)` - _(no documentation)_
- `public void LinePreview_Taper_HasThePointedEnds()` - _(no documentation)_
