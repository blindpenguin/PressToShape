# PressToShape.Core.Tests.PathOperations

Project: PressToShape.Core.Tests

## BooleanEngineLiveFoldTests (class)

`public class BooleanEngineLiveFoldTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/BooleanEngineLiveFoldTests.cs:12-164`

_(no documentation)_

**Members**

- `public void Compute_AddThenSubtract_JoinsAndCuts()` - _(no documentation)_
- `public void Compute_SubtractThenAdd_OrderMatters()` - _(no documentation)_
- `public void Compute_Intersect_KeepsOnlyTheOverlapWithTheResultSoFar()` - _(no documentation)_
- `public void Compute_Exclude_RemovesTheOverlap()` - _(no documentation)_
- `public void Compute_OperationOfTheFirstOperand_IsIgnored()` - _(no documentation)_
- `public void Compute_SameOperationForAll_EqualsTheOldOverload(PathOperationType type)` - _(no documentation)_
- `public void Compute_SubtractEverything_GivesAnEmptyResult()` - _(no documentation)_
- `public void Compute_AddAfterAnEmptyResult_StartsAgainWithTheOperand()` - _(no documentation)_
- `public void Compute_IntersectAfterAnEmptyResult_StaysEmpty()` - _(no documentation)_
- `public void Compute_SameInputTwice_GivesTheSameResult()` - _(no documentation)_
- `public void Compute_CancelledToken_Throws()` - _(no documentation)_
- `public void Compute_FewerThanTwoOperands_Throws()` - _(no documentation)_

## BooleanEngineTests (class)

`public class BooleanEngineTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/BooleanEngineTests.cs:11-249`

_(no documentation)_

**Members**

- `public void Union_OverlappingSquares_GivesOneStraightOutlineWithTheUnionArea()` - _(no documentation)_
- `public void Union_DisjointSquares_GivesTwoSubPaths()` - _(no documentation)_
- `public void Union_SquaresSharingAnEdge_AreMerged()` - _(no documentation)_
- `public void Difference_SquareInsideSquare_LeavesAHole()` - _(no documentation)_
- `public void Difference_CoveredBottomOperand_IsEmpty()` - _(no documentation)_
- `public void Intersection_OverlappingSquares_GivesTheOverlap()` - _(no documentation)_
- `public void Intersection_SeparateSquares_IsEmpty()` - _(no documentation)_
- `public void Exclusion_OverlappingSquares_RemovesTheOverlap()` - _(no documentation)_
- `public void Difference_ThreeOperands_CutsEveryUpperOneOutOfTheBottomOne()` - _(no documentation)_
- `public void Exclusion_ThreeIdenticalSquares_KeepsTheAreaCoveredAnOddNumberOfTimes()` - _(no documentation)_
- `public void Exclusion_TwoIdenticalSquares_IsEmpty()` - _(no documentation)_
- `public void Union_OperandWithEvenOddHole_KeepsTheHoleWhereNothingFillsIt()` - _(no documentation)_
- `public void Intersection_RotatedSquareWithItsUnrotatedSelf_GivesARegularOctagon()` - _(no documentation)_
- `public void Intersection_CircleWithHalfPlaneSquare_KeepsTheCurvesAsFewNodes()` - _(no documentation)_
- `public void Union_TwoSeparateCircles_KeepsEachAsItsFourOriginalNodes()` - _(no documentation)_
- `public void Difference_CircleInsideCircle_GivesTwoCurvedSubPathsWithTheRingArea()` - _(no documentation)_
- `public void Difference_CrescentOutlineStaysWithinTheToleranceOfTheTwoCircles()` - _(no documentation)_
- `public void Compute_SameInputTwice_GivesEqualResults()` - _(no documentation)_
- `public void Compute_CancelledToken_Throws()` - _(no documentation)_
- `public void Compute_FewerThanTwoOperands_Throws()` - _(no documentation)_
- `public void Compute_UndefinedOperation_Throws()` - _(no documentation)_

## Clipper2BehaviorTests (class)

`public class Clipper2BehaviorTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/Clipper2BehaviorTests.cs:16-112`

Documents how the Clipper2 package behaves for the boolean operations (spec boolean-operations, task 2). Finding about Z: see PressToShape.Core.Tests.PathOperations.Clipper2BehaviorTests.PointD_HasNoZValue_SoSourceTagsAreMatchedByPosition. The NuGet build of 1.5.4 is compiled without USINGZ, so a point has no Z value and there is no Z callback. The engine therefore matches result points to the flattened source points and source edges by position (the fallback of the design).

**Members**

- `public void PointD_HasNoZValue_SoSourceTagsAreMatchedByPosition()` - _(no documentation)_
- `public void Union_OfOverlappingSquares_GivesOneOutlineWithTheUnionArea()` - _(no documentation)_
- `public void Difference_OfSquareInsideSquare_GivesOuterAndHoleWithOppositeWinding()` - _(no documentation)_
- `public void Intersect_OfOverlappingSquares_GivesTheOverlap()` - _(no documentation)_
- `public void Xor_OfOverlappingSquares_RemovesTheOverlap()` - _(no documentation)_
- `public void Intersect_OfDisjointSquares_IsEmpty()` - _(no documentation)_
- `public void Union_OfDisjointSquares_GivesTwoOutlines()` - _(no documentation)_
- `public void Union_OfSquaresSharingAnEdge_MergesThem()` - _(no documentation)_
- `public void Difference_OfCoveredSquare_IsEmpty()` - _(no documentation)_
- `public void Union_RunTwice_GivesTheSameResult()` - _(no documentation)_

## CurveFittingTests (class)

`public class CurveFittingTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/CurveFittingTests.cs:10-92`

_(no documentation)_

**Members**

- `public void Fit_PolygonAlongOneFlattenedSegment_BecomesOneCubic()` - _(no documentation)_
- `public void Fit_PolygonRunningAgainstTheCurve_StillKeepsTheCurve()` - _(no documentation)_
- `public void Fit_ChordAcrossABigArc_IsALine()` - _(no documentation)_
- `public void Fit_PolygonWithoutAnySource_IsLines()` - _(no documentation)_
- `public void Fit_KeptCurveNodes_HaveTheTypeTheirHandlesGive()` - _(no documentation)_

## PathSimplifierTests (class)

`public class PathSimplifierTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/PathSimplifierTests.cs:11-88`

_(no documentation)_

**Members**

- `public void Simplify_ManyNodes_RemovesThemAndStaysClose(double strength)` - _(no documentation)_
- `public void Simplify_Corners_StayInPlace()` - _(no documentation)_
- `public void Simplify_OpenCompoundPath_KeepsEveryPartAndItsEnds()` - _(no documentation)_
- `public void Simplify_NothingToRemove_ReturnsTheSamePath()` - _(no documentation)_

## StrokeOutlinerTests (class)

`public class StrokeOutlinerTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/StrokeOutlinerTests.cs:10-139`

_(no documentation)_

**Members**

- `public void Outline_Line_EndsAsTheCapSays(StrokeCapType cap, double left, double right)` - _(no documentation)_
- `public void Outline_Corner_LooksAsTheJoinSays(StrokeJoinType join, double cornerAlongDiagonal)` - _(no documentation)_
- `public void Outline_VerySharpMiter_IsBeveled()` - _(no documentation)_
- `public void Outline_Circle_StaysHalfTheWidthFromTheLineWithFewNodes()` - _(no documentation)_
- `public void Outline_Dashed_GivesEveryDash(StrokeCapType cap, int dashes)` - _(no documentation)_
- `public void Outline_Dotted_GivesRoundDots()` - _(no documentation)_
- `public void Outline_ClosedDashed_JoinsTheDashOverTheStart()` - _(no documentation)_
- `public void Outline_NoWidth_IsEmpty()` - _(no documentation)_

## StrokeOutlinerWidthTests (class)

`public class StrokeOutlinerWidthTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/StrokeOutlinerWidthTests.cs:8-70`

_(no documentation)_

**Members**

- `public void Outline_Swell_IsWiderInTheMiddle()` - _(no documentation)_
- `public void Outline_TaperedEnds_ArePointed()` - _(no documentation)_
- `public void Outline_Cap_HasTheWidthOfItsEnd(StrokeCapType cap, double length)` - _(no documentation)_
- `public void Outline_DashedSwell_HasDashesOfTheLocalWidth()` - _(no documentation)_
- `public void Outline_ClosedLineWithJoin_CoversTheCorner()` - _(no documentation)_

## WidthStrokeGeometryTests (class)

`public class WidthStrokeGeometryTests`

Source: `tests/PressToShape.Core.Tests/PathOperations/WidthStrokeGeometryTests.cs:7-34`

_(no documentation)_

**Members**

- `public void Contains_InsideASwellAndADashGap_IsHit()` - _(no documentation)_
- `public void Pieces_SameShape_AreComputedOnce()` - _(no documentation)_
