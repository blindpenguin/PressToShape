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

## BrushPreviewTests (class)

`public class BrushPreviewTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushPreviewTests.cs:10-143`

_(no documentation)_

**Members**

- `public void Add_LongStroke_WorksOnABoundedNumberOfPoints(bool taper, bool pressure)` - _(no documentation)_
- `public void Add_More_NeverChangesAFrozenPiece(bool taper)` - _(no documentation)_
- `public void Add_PiecesJoinAndReachThePen()` - _(no documentation)_
- `public void Add_InAnyBatches_GivesTheSameLine(int size)` - _(no documentation)_
- `public void Add_WithoutMovement_HasNoLine()` - _(no documentation)_
- `public void Add_PenBackAtTheStart_ClosesTheLine()` - _(no documentation)_
- `public void Add_WithTaper_NarrowsBothEnds()` - _(no documentation)_
- `public void Line_StrokeOfThirtySeconds_IsBuiltQuickly()` - _(no documentation)_

## BrushRibbonTests (class)

`public class BrushRibbonTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushRibbonTests.cs:7-73`

_(no documentation)_

**Members**

- `public void Outline_StraightLine_CoversTheWidthAndRoundEnds()` - _(no documentation)_
- `public void Outline_Factors_NarrowTheLine()` - _(no documentation)_
- `public void Outline_RightAngle_CoversBothArms()` - _(no documentation)_
- `public void Outline_OddInput_IsFinite(double width)` - _(no documentation)_

## BrushTestGeometry (class)

`internal static class BrushTestGeometry`

Source: `tests/PressToShape.Core.Tests/Brush/BrushTestGeometry.cs:7-36`

_(no documentation)_

**Members**

- `public int Winding(IReadOnlyList<DocumentSubPath> paths, double x, double y)` - _(no documentation)_

## BrushWidthTests (class)

`public sealed class BrushWidthTests`

Source: `tests/PressToShape.Core.Tests/Brush/BrushWidthTests.cs:9-73`

_(no documentation)_

**Members**

- `public void Line_Pressure_GivesFewPointsThatFollowItWithinTheTolerance()` - _(no documentation)_
- `public void Line_NoPressureReported_IsEven()` - _(no documentation)_
- `public void Line_Taper_PointsBothEndsOverFourBrushWidths()` - _(no documentation)_
- `public void Line_EndingAtItsStart_ClosesOnlyWithoutTaper(bool taper, bool closed)` - _(no documentation)_
- `public void LinePreview_Taper_HasThePointedEnds()` - _(no documentation)_

## PathExtensionTests (class)

`public class PathExtensionTests`

Source: `tests/PressToShape.Core.Tests/Brush/PathExtensionTests.cs:8-126`

_(no documentation)_

**Members**

- `public void Find_AtAnEnd_GivesThatEnd(double x, double y, bool atStart, double position, double heading)` - _(no documentation)_
- `public void Find_ShortlyBeforeAnEnd_GivesTheTail()` - _(no documentation)_
- `public void Find_FarFromTheEnds_GivesNothing(double x, double y)` - _(no documentation)_
- `public void Trim_TailAtTheStart_TurnsTheLineAndCutsIt()` - _(no documentation)_
- `public void Combine_TaperedEnd_LeavesNoThinSpotAndOneNodeAtTheJoin()` - _(no documentation)_
- `public void Combine_EvenLines_HaveNoWidthPoints()` - _(no documentation)_
- `public void Close_BackAtTheStart_GivesAClosedLineWithoutAThinSpot()` - _(no documentation)_
- `public void Join_OtherLine_ScalesItsWidthAndKeepsNoGap(bool atStart)` - _(no documentation)_
- `public void Combine_ManyWidthPoints_StaysWithinTheLimit()` - _(no documentation)_
- `public void Line_WithAStartFactor_StartsThereDespiteALightTouch()` - _(no documentation)_
