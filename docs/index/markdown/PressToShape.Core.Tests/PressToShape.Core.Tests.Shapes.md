# PressToShape.Core.Tests.Shapes

Project: PressToShape.Core.Tests

## AppearanceTests (class)

`public class AppearanceTests`

Source: `tests/PressToShape.Core.Tests/Shapes/AppearanceTests.cs:7-100`

_(no documentation)_

**Members**

- `public void Default_Always_HasBlueFillDarkStrokeWidthOneAndFullOpacity()` - _(no documentation)_
- `public void With_NullFillAndStroke_MeansNone()` - _(no documentation)_
- `public void With_ChangedFill_LeavesOriginalUnchanged()` - _(no documentation)_
- `public void Constructor_NewInstance_DefaultsToStrokeWidthOneAndFullOpacity()` - _(no documentation)_
- `public void StrokeWidth_NotNegativeAndFinite_IsAccepted(double width)` - _(no documentation)_
- `public void StrokeWidth_Invalid_Throws(double width)` - _(no documentation)_
- `public void Opacity_InRange_IsAccepted(double opacity)` - _(no documentation)_
- `public void Opacity_Invalid_Throws(double opacity)` - _(no documentation)_
- `public void Constructor_InvalidInitializer_Throws()` - _(no documentation)_

## ColorTests (class)

`public class ColorTests`

Source: `tests/PressToShape.Core.Tests/Shapes/ColorTests.cs:6-35`

_(no documentation)_

**Members**

- `public void FromRgb_AnyChannels_SetsAlphaTo255()` - _(no documentation)_
- `public void Constructor_AllChannels_KeepsEachValue()` - _(no documentation)_
- `public void Equals_SameChannels_IsEqual()` - _(no documentation)_
- `public void Equals_DifferentAlpha_IsNotEqual()` - _(no documentation)_

## CompoundPathEditingTests (class)

`public class CompoundPathEditingTests`

Source: `tests/PressToShape.Core.Tests/Shapes/CompoundPathEditingTests.cs:8-227`

_(no documentation)_

**Members**

- `public void MoveNodes_NodeOfSecondSubPath_MovesOnlyThatNode()` - _(no documentation)_
- `public void MoveNodes_NodesOfTwoSubPaths_MovesBoth()` - _(no documentation)_
- `public void MoveNodes_RotatedCompoundPath_KeepsTheOthersOnTheScreen()` - _(no documentation)_
- `public void MoveNodes_IndexOutOfRange_Throws()` - _(no documentation)_
- `public void InsertNode_OnSegmentOfSecondSubPath_AddsThereAndLeavesTheFirstAlone()` - _(no documentation)_
- `public void InsertNode_OnClosingSegmentOfFirstSubPath_AppendsToIt()` - _(no documentation)_
- `public void InsertNode_SegmentOutOfRange_Throws()` - _(no documentation)_
- `public void BendSegment_SegmentOfSecondSubPath_BendsThatSegment()` - _(no documentation)_
- `public void StraightenAndCurveSegment_SecondSubPath_Work()` - _(no documentation)_
- `public void SetNodeType_NodeOfSecondSubPath_AlignsUsingItsOwnNeighbors()` - _(no documentation)_
- `public void RemoveNode_NodeOfFirstSubPath_KeepsTheSecond()` - _(no documentation)_
- `public void RemoveNode_LeavesASubPathWithOneNode_DropsThatSubPath()` - _(no documentation)_
- `public void RemoveNodes_OneNodeOfTwoNodeSubPaths_DropsThatSubPathAndNullWhenNoneLeft()` - _(no documentation)_
- `public void RemoveNodes_SomeNodesOfTwoSubPaths_RemovesEach()` - _(no documentation)_
- `public void Continue_LastNodeOfSecondSubPath_ReturnsItsNodesAsTheyAre()` - _(no documentation)_
- `public void Continue_FirstNodeOfSecondSubPath_ReturnsThemReversed()` - _(no documentation)_
- `public void Continue_NotAnEndOfAnOpenSubPath_Throws(int flatIndex)` - _(no documentation)_
- `public void ReplaceSubPath_ContinuedSecondSubPath_LeavesTheFirstOnScreen()` - _(no documentation)_

## CompoundPathShapeTests (class)

`public class CompoundPathShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/CompoundPathShapeTests.cs:8-249`

_(no documentation)_

**Members**

- `public void Create_TwoSubPaths_BoxIsTheBoundsOfBoth()` - _(no documentation)_
- `public void Create_TwoSubPaths_StoresFractionsOfTheCommonBox()` - _(no documentation)_
- `public void Create_EachSubPathKeepsItsOwnClosedFlag()` - _(no documentation)_
- `public void Create_NoSubPaths_Throws()` - _(no documentation)_
- `public void SubPaths_TooMany_Throws()` - _(no documentation)_
- `public void SubPath_OneNode_Throws()` - _(no documentation)_
- `public void ToDocumentSubPaths_AfterCreate_GivesTheSameNodes()` - _(no documentation)_
- `public void NodeCountAndSegmentCount_CountAllSubPaths()` - _(no documentation)_
- `public void Locate_FlatIndex_GivesSubPathAndNode(int flat, int subPath, int node)` - _(no documentation)_
- `public void Locate_OutOfRange_Throws()` - _(no documentation)_
- `public void LocateSegment_FlatIndex_GivesSubPathAndSegment(int flat, int subPath, int segment)` - _(no documentation)_
- `public void FirstNodeIndexAndFirstSegmentIndex_OfSecondSubPath_SkipTheFirst()` - _(no documentation)_
- `public void Contains_RingWithEvenOdd_HoleIsNotHit()` - _(no documentation)_
- `public void Contains_TwoSquaresWithNonZeroSameWinding_InnerIsHit()` - _(no documentation)_
- `public void Contains_OpenSubPathOfFilledPath_IsFilledLikeClosed()` - _(no documentation)_
- `public void Contains_ClosedWithoutFillAndStroke_InsideIsHitButOutlineSubPathNeedsAStroke()` - _(no documentation)_
- `public void Rebuilt_RotatedCompoundPath_KeepsUnmovedNodesOnTheScreen()` - _(no documentation)_
- `public void Rebuilt_OneSubPathOverload_KeepsTheOtherData()` - _(no documentation)_
- `public void WithRotationApplied_NoRotation_ReturnsTheSameInstance()` - _(no documentation)_
- `public void WithRotationApplied_Rotated_KeepsIdAppearanceAndPlacesNodesOnScreen()` - _(no documentation)_

## CornerRadiiTests (class)

`public class CornerRadiiTests`

Source: `tests/PressToShape.Core.Tests/Shapes/CornerRadiiTests.cs:7-109`

_(no documentation)_

**Members**

- `public void Zero_Default_IsZeroAndUniform()` - _(no documentation)_
- `public void Uniform_Value_SetsAllCorners()` - _(no documentation)_
- `public void Indexer_Corner_ReturnsItsRadius(Corner corner, double expected)` - _(no documentation)_
- `public void With_Corner_ChangesOnlyThatCorner(Corner corner)` - _(no documentation)_
- `public void Indexer_UndefinedCorner_Throws()` - _(no documentation)_
- `public void With_UndefinedCorner_Throws()` - _(no documentation)_
- `public void IsUniform_DifferentRadii_IsFalse()` - _(no documentation)_
- `public void Limited_WideBox_UsesHalfOfTheHeight()` - _(no documentation)_
- `public void Limited_TallBox_UsesHalfOfTheWidth()` - _(no documentation)_
- `public void Limited_SquareBox_UsesHalfOfTheSide()` - _(no documentation)_
- `public void Limited_ZeroSizeBox_GivesZero()` - _(no documentation)_
- `public void Limited_NegativeValue_BecomesZero()` - _(no documentation)_

## EllipseShapeTests (class)

`public class EllipseShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/EllipseShapeTests.cs:7-82`

_(no documentation)_

**Members**

- `public void Bounds_Ellipse_EqualsPositionAndSize()` - _(no documentation)_
- `public void Contains_Point_IsInsideOrOnTheEllipse(double x, double y, bool expected)` - _(no documentation)_
- `public void Contains_ZeroWidth_ActsAsVerticalSegment(double x, double y, bool expected)` - _(no documentation)_
- `public void Contains_ZeroHeight_ActsAsHorizontalSegment(double x, double y, bool expected)` - _(no documentation)_
- `public void Contains_ZeroWidthAndHeight_ContainsOnlyItsOwnPoint(double x, double y, bool expected)` - _(no documentation)_
- `public void Contains_FarAwayPoint_IsFalse()` - _(no documentation)_

## GroupShapeTests (class)

`public class GroupShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/GroupShapeTests.cs:9-160`

_(no documentation)_

**Members**

- `public void Bounds_OneChild_EqualsChildBounds()` - _(no documentation)_
- `public void Bounds_TwoChildren_IsUnion()` - _(no documentation)_
- `public void Bounds_RotatedChild_UsesRotatedBounds()` - _(no documentation)_
- `public void Bounds_NestedGroups_IncludesInnerGroup()` - _(no documentation)_
- `public void Children_AnyOrder_KeepsOrder()` - _(no documentation)_
- `public void Children_Empty_Throws()` - _(no documentation)_
- `public void Children_DefaultArray_Throws()` - _(no documentation)_
- `public void Children_ContainsNull_Throws()` - _(no documentation)_
- `public void With_NewChildren_RecomputesBox()` - _(no documentation)_
- `public void Name_Null_Throws()` - _(no documentation)_
- `public void Flags_NewShape_VisibleUnlockedWithoutName()` - _(no documentation)_
- `public void Contains_PointOnChild_True()` - _(no documentation)_
- `public void Contains_PointOnHiddenChild_False()` - _(no documentation)_
- `public void Constructor_NoId_GetsUniqueIds()` - _(no documentation)_
- `public void MovedCopy_Group_GivesNewIdsAndMovesAllLeaves()` - _(no documentation)_
- `public void Leaves_PlainShapeAndNestedGroups_ReturnTheNonGroupShapes()` - _(no documentation)_

## LiveShapeGeometryTests (class)

`public class LiveShapeGeometryTests`

Source: `tests/PressToShape.Core.Tests/Shapes/LiveShapeGeometryTests.cs:12-311`

_(no documentation)_

**Members**

- `public void ToPath_AddAndSubtract_GivesTheCutShape()` - _(no documentation)_
- `public void ToPath_ThreeOtherModes_FollowTheirOperation()` - _(no documentation)_
- `public void ToPath_BottomOperation_IsIgnored()` - _(no documentation)_
- `public void ToPath_HiddenChild_IsLeftOut()` - _(no documentation)_
- `public void ToPath_HiddenBottomChild_LetsTheNextVisibleChildStartTheResult()` - _(no documentation)_
- `public void ToPath_OneVisibleChild_IsThatChildsOutline()` - _(no documentation)_
- `public void ToPath_Result_HasEvenOddNoRotationAndTheAppearanceOfTheLiveShape()` - _(no documentation)_
- `public void ToPath_RotatedChild_IsUsedWithTheRotationApplied()` - _(no documentation)_
- `public void Compute_EverythingCutAway_IsEmpty()` - _(no documentation)_
- `public void Compute_NoVisibleChild_IsEmpty()` - _(no documentation)_
- `public void Compute_ChildWithoutFiniteNumbers_IsInvalidAndDoesNotThrow()` - _(no documentation)_
- `public void Compute_SameInstanceTwice_GivesTheSameObject()` - _(no documentation)_
- `public void Compute_EqualButDifferentInstances_GiveEqualResults()` - _(no documentation)_
- `public void Compute_ChangedChild_GivesANewResult()` - _(no documentation)_
- `public void Compute_NormalGroup_Throws()` - _(no documentation)_
- `public void Contains_PointInAHole_IsFalse()` - _(no documentation)_
- `public void Contains_PointOnlyOnACutChildOutsideTheResult_IsFalse()` - _(no documentation)_
- `public void IsLarge_AndNodeCount_CountVisibleChildrenOnly()` - _(no documentation)_
- `public void Compute_LargeShapeWithoutResult_IsNullUntilComputedNow()` - _(no documentation)_
- `public void Contains_LargeShapeWithoutResult_UsesTheChildren()` - _(no documentation)_
- `public void Prime_PutsInAResultAndIsNotOverwritten()` - _(no documentation)_
- `public void ComputeNow_CancelledToken_ThrowsAndRemembersNothing()` - _(no documentation)_
- `public void Compute_SameInputTwice_IsDeterministic()` - _(no documentation)_

## NodeTypesTests (class)

`public class NodeTypesTests`

Source: `tests/PressToShape.Core.Tests/Shapes/NodeTypesTests.cs:6-131`

_(no documentation)_

**Members**

- `public void Derive_NoHandles_IsCorner()` - _(no documentation)_
- `public void Derive_OneHandle_IsCorner()` - _(no documentation)_
- `public void Derive_OppositeAndEqual_IsSymmetric()` - _(no documentation)_
- `public void Derive_OppositeAndUnequal_IsSmooth()` - _(no documentation)_
- `public void Derive_SameSide_IsCorner()` - _(no documentation)_
- `public void Derive_AtAnAngle_IsCorner()` - _(no documentation)_
- `public void Derive_ZeroLengthHandle_IsCorner()` - _(no documentation)_
- `public void Derive_FloatingPointNoise_StillCountsAsOnOneLine()` - _(no documentation)_
- `public void Derive_SlightlyOffTheLine_IsCorner()` - _(no documentation)_
- `public void Derive_NodeOfTheStoredKind_IgnoresTheStoredType()` - _(no documentation)_
- `public void Derive_PathNode_GivesTheSameAnswer()` - _(no documentation)_
- `public void Satisfies_NodesWithAtMostOneHandle_IsTrueForEveryType(NodeType type)` - _(no documentation)_
- `public void Satisfies_Corner_IsAlwaysTrue()` - _(no documentation)_
- `public void Satisfies_Smooth_NeedsOppositeHandlesOnOneLine()` - _(no documentation)_
- `public void Satisfies_Symmetric_AlsoNeedsEqualLengths()` - _(no documentation)_
- `public void Satisfies_ZeroLengthHandle_OnlyTheLengthsCanDisagree()` - _(no documentation)_
- `public void Satisfies_PathNode_UsesItsStoredType()` - _(no documentation)_

## PathEditingTests (class)

`public class PathEditingTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathEditingTests.cs:9-315`

_(no documentation)_

**Members**

- `public void InsertNode_OnALine_AddsACornerOnTheLine()` - _(no documentation)_
- `public void InsertNode_OnACurve_KeepsTheCurve(int segment, double t)` - _(no documentation)_
- `public void InsertNode_OnTheClosingSegmentOfAClosedPath_AppendsTheNode()` - _(no documentation)_
- `public void InsertNode_BadArguments_Throw()` - _(no documentation)_
- `public void RemoveNode_MiddleNode_NeighborsConnect()` - _(no documentation)_
- `public void RemoveNode_EndNodeOfAnOpenPath_ShortensThePath()` - _(no documentation)_
- `public void RemoveNode_AtTwoNodes_ReturnsNull()` - _(no documentation)_
- `public void RemoveNode_BadIndex_Throws()` - _(no documentation)_
- `public void Continue_AtTheEnd_ReturnsTheNodesAsTheyAre()` - _(no documentation)_
- `public void Continue_AtTheStart_ReversesTheOrderAndSwapsTheHandles()` - _(no documentation)_
- `public void Continue_ClosedPath_Throws()` - _(no documentation)_
- `public void InsertAndRemove_RotatedPath_KeepEveryOriginalNodeWhereItWas(double rotation)` - _(no documentation)_
- `public void InsertNode_OnACurve_GivesTheNewNodeTheSmoothType()` - _(no documentation)_
- `public void InsertNode_OnALine_GivesTheNewNodeTheCornerType()` - _(no documentation)_
- `public void InsertNode_NewHandlesOnACurve_LieOnTheTangent()` - _(no documentation)_
- `public void InsertNode_KeepsTheTypesOfTheNeighbors()` - _(no documentation)_
- `public void InsertNode_NextToASymmetricNode_TheSymmetricNodeBecomesSmoothBecauseItsHandleIsShorter()` - _(no documentation)_
- `public void Continue_AtTheStart_KeepsTheTypesOfTheReversedNodes()` - _(no documentation)_
- `public void RemoveNode_KeepsTheTypesOfTheOtherNodes()` - _(no documentation)_

## PathMergeEndsTests (class)

`public class PathMergeEndsTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathMergeEndsTests.cs:9-102`

_(no documentation)_

**Members**

- `public void Merge_BothEndsOfOneLine_ClosesIt(MergeTargetType target, double x)` - _(no documentation)_
- `public void Merge_EndsOfTwoLines_JoinsThemInTheDirectionOfTheFirst(int a, int b, double[] xs, int meeting)` - _(no documentation)_
- `public void Merge_TwoObjects_TheUpperOneStaysAndTakesTheOtherLines()` - _(no documentation)_
- `public void Merge_Widths_StayAndFollowThePositionAtTheMeeting(MergeTargetType target, double factor)` - _(no documentation)_
- `public void Merge_ThinnerStroke_KeepsItsThickness()` - _(no documentation)_
- `public void Merge_EndAndInnerNode_IsUnavailable()` - _(no documentation)_

## PathMergeTests (class)

`public class PathMergeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathMergeTests.cs:8-110`

_(no documentation)_

**Members**

- `public void Merge_PickedOneByOne_UsesThePickOrder(MergeTargetType target, double x)` - _(no documentation)_
- `public void Merge_Framed_UsesTheDirectionOfTheLine(MergeTargetType target, double x)` - _(no documentation)_
- `public void Merge_StretchOverTheStartOfAClosedLine_StartsWhereTheStretchStarts()` - _(no documentation)_
- `public void Merge_TwoStretches_EachBecomesOneNode()` - _(no documentation)_
- `public void Merge_OneNodeWouldBeLeft_IsUnavailable(int[] picks, bool threeNodes)` - _(no documentation)_
- `public void Merge_NodesThatAreNoNeighbors_IsUnavailable()` - _(no documentation)_
- `public void Merge_Curves_KeepsTheOuterHandlesAndTellsTheType()` - _(no documentation)_
- `public void Merge_StretchAtTheEndOfAnOpenLine_KeepsTheWidthAtTheEnd()` - _(no documentation)_

## PathNodeEditingMoveTests (class)

`public class PathNodeEditingMoveTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathNodeEditingMoveTests.cs:8-321`

_(no documentation)_

**Members**

- `public void MoveNodes_OneNode_MovesTheAnchorAndBothHandles()` - _(no documentation)_
- `public void MoveNodes_SeveralNodes_MoveByTheSameDistanceAndOthersStay()` - _(no documentation)_
- `public void MoveNodes_NoIndicesOrZeroDistance_KeepsThePicture()` - _(no documentation)_
- `public void MoveNodes_RepeatedIndex_MovesTheNodeOnce()` - _(no documentation)_
- `public void MoveNodes_RotatedPath_NodesThatWereNotMovedStayWhereTheyAreOnTheScreen(double rotation)` - _(no documentation)_
- `public void MoveNodes_BadIndex_Throws()` - _(no documentation)_
- `public void MoveHandle_CornerNode_MovesOnlyThatHandle()` - _(no documentation)_
- `public void MoveHandle_SmoothNode_TheOtherHandleStaysOppositeWithItsOwnLength()` - _(no documentation)_
- `public void MoveHandle_SmoothNode_MovingTheInHandleTurnsTheOutHandle()` - _(no documentation)_
- `public void MoveHandle_SymmetricNode_TheOtherHandleMirrorsIt()` - _(no documentation)_
- `public void MoveHandle_WithBreakLink_MovesOnlyThatHandleAndMakesACorner()` - _(no documentation)_
- `public void MoveHandle_OntoItsAnchor_RemovesTheHandleAndMakesACorner(NodeHandleSide side)` - _(no documentation)_
- `public void MoveHandle_NodeWithOnlyOneHandle_DoesNotCreateTheOther()` - _(no documentation)_
- `public void MoveHandle_NodeWithoutHandles_GetsTheHandleThatWasMoved()` - _(no documentation)_
- `public void MoveHandle_SmoothNodeWhoseOtherHandleHasNoLength_StaysUsable()` - _(no documentation)_
- `public void MoveHandle_RotatedPath_OtherNodesStayWhereTheyAreOnTheScreen(double rotation)` - _(no documentation)_
- `public void MoveHandle_BadInput_Throws()` - _(no documentation)_
- `public void RemoveNodes_Several_NeighborsConnect()` - _(no documentation)_
- `public void RemoveNodes_DownToOneNode_ReturnsNull()` - _(no documentation)_
- `public void RemoveNodes_DownToTwoNodes_KeepsThePath()` - _(no documentation)_
- `public void RemoveNodes_NothingToRemove_ReturnsTheSamePath()` - _(no documentation)_
- `public void RemoveNodes_ClosedPath_KeepsItClosed()` - _(no documentation)_
- `public void RemoveNodes_RotatedPath_KeepsTheOtherNodesOnTheScreen(double rotation)` - _(no documentation)_
- `public void RemoveNodes_BadIndex_Throws()` - _(no documentation)_
- `public void NodePosition_RotatedPath_IsTheTurnedPosition(double rotation)` - _(no documentation)_
- `public void FromLocal_IsTheInverseOfToLocal()` - _(no documentation)_

## PathNodeEditingSegmentTests (class)

`public class PathNodeEditingSegmentTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathNodeEditingSegmentTests.cs:8-320`

_(no documentation)_

**Members**

- `public void BendSegment_PointOnTheCurve_MovesByTheDistance(double t)` - _(no documentation)_
- `public void BendSegment_NodesDoNotMoveAndOtherSegmentsStay()` - _(no documentation)_
- `public void BendSegment_StraightSegment_BecomesACurveThroughTheMovedPoint()` - _(no documentation)_
- `public void BendSegment_ClosingSegmentOfAClosedPath_Works()` - _(no documentation)_
- `public void BendSegment_SmoothAndSymmetricNodesAtTheEnds_BecomeCorners()` - _(no documentation)_
- `public void BendSegment_NodeWhoseHandlesStillFitItsType_KeepsTheType()` - _(no documentation)_
- `public void BendSegment_NearAnEnd_StaysFiniteAndGentle()` - _(no documentation)_
- `public void BendSegment_NoDistance_ReturnsTheSamePath()` - _(no documentation)_
- `public void BendSegment_ZeroLengthSegment_GivesNoNaN()` - _(no documentation)_
- `public void BendSegment_RotatedPath_AnchorsStayWhereTheyAreOnTheScreen(double rotation)` - _(no documentation)_
- `public void BendSegment_BadInput_Throws()` - _(no documentation)_
- `public void StraightenSegment_RemovesBothHandlesAndMakesCornersOfTheNodesThatLostOne()` - _(no documentation)_
- `public void StraightenSegment_NodeThatLostNothing_KeepsItsType()` - _(no documentation)_
- `public void StraightenSegment_AlreadyStraight_ReturnsTheSamePath()` - _(no documentation)_
- `public void StraightenSegment_ClosingSegment_RemovesItsHandles()` - _(no documentation)_
- `public void CurveSegment_StraightSegment_GetsHandlesAtThirdsOnTheLine()` - _(no documentation)_
- `public void CurveSegment_StraightSegment_DoesNotChangeThePicture()` - _(no documentation)_
- `public void CurveSegment_AlreadyCurved_ReturnsTheSamePath()` - _(no documentation)_
- `public void CurveSegment_SegmentWithOneHandle_CountsAsCurvedAndStaysAsItIs()` - _(no documentation)_
- `public void CurveSegment_NodeWhoseOtherHandleNoLongerFits_BecomesACorner()` - _(no documentation)_
- `public void CurveSegment_SegmentOfNoLength_ReturnsTheSamePath()` - _(no documentation)_
- `public void StraightenAndCurve_RotatedPath_AnchorsStayWhereTheyAre(double rotation)` - _(no documentation)_
- `public void SegmentMethods_BadIndex_Throw()` - _(no documentation)_

## PathNodeEditingTypeTests (class)

`public class PathNodeEditingTypeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathNodeEditingTypeTests.cs:8-259`

_(no documentation)_

**Members**

- `public void SetNodeType_ToCorner_RemovesTheHandlesForASharpPoint()` - _(no documentation)_
- `public void SetNodeType_ToSmoothWithBothHandles_TheOutDirectionWinsAndTheInHandleKeepsItsLength()` - _(no documentation)_
- `public void SetNodeType_ToSymmetricWithBothHandles_TheInHandleGetsTheOutLength()` - _(no documentation)_
- `public void SetNodeType_NodeWithOnlyAnInHandle_TheOutHandleFollowsIt()` - _(no documentation)_
- `public void SetNodeType_NodeWithOnlyAnOutHandle_TheInHandleIsACreatedThirdOfTheWayToThePreviousNodeForSmooth()` - _(no documentation)_
- `public void SetNodeType_NodeWithoutHandles_GetsHandlesOnTheLineBetweenItsNeighbors(NodeType type)` - _(no documentation)_
- `public void SetNodeType_SymmetricWithNeighborsAtDifferentDistances_BothHandlesGetTheShorterThird()` - _(no documentation)_
- `public void SetNodeType_SmoothWithNeighborsAtDifferentDistances_HandlesKeepTheirOwnThird()` - _(no documentation)_
- `public void SetNodeType_FirstNodeOfAnOpenPath_OnlyGetsTheOutHandle()` - _(no documentation)_
- `public void SetNodeType_LastNodeOfAnOpenPath_OnlyGetsTheInHandle()` - _(no documentation)_
- `public void SetNodeType_FirstNodeOfAClosedPath_UsesTheLastNodeAsItsPreviousNeighbor()` - _(no documentation)_
- `public void SetNodeType_NeighborsOnTheSameSpot_CreatesNoHandleAndNoNaN()` - _(no documentation)_
- `public void SetNodeType_NeighborOnTheSpotOfTheNode_OnlyTheOtherSideGetsAHandle()` - _(no documentation)_
- `public void SetNodeType_SeveralNodes_ChangesAllOfThem()` - _(no documentation)_
- `public void SetNodeType_NoIndices_ReturnsTheSamePath()` - _(no documentation)_
- `public void SetNodeType_BadInput_Throws()` - _(no documentation)_
- `public void SetNodeType_RotatedPath_EveryAnchorStaysWhereItIsOnTheScreen(double rotation)` - _(no documentation)_
- `public void SetNodeType_NodesNotInTheList_AreUntouched()` - _(no documentation)_

## PathNodeTests (class)

`public class PathNodeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathNodeTests.cs:7-116`

_(no documentation)_

**Members**

- `public void Create_AnchorOnly_HasNoHandles()` - _(no documentation)_
- `public void Create_WithBothHandles_KeepsThem()` - _(no documentation)_
- `public void Create_NonFiniteAnchor_Throws(double x, double y)` - _(no documentation)_
- `public void Create_NonFiniteHandle_Throws()` - _(no documentation)_
- `public void Create_HalfAHandle_Throws()` - _(no documentation)_
- `public void Equals_SameValues_AreEqual()` - _(no documentation)_
- `public void DocumentNode_ValidAndInvalidValues_FollowTheSameRules()` - _(no documentation)_
- `public void FillRule_Default_IsNonZero()` - _(no documentation)_
- `public void Type_NotGiven_IsCorner()` - _(no documentation)_
- `public void Type_Given_IsKept(NodeType type)` - _(no documentation)_
- `public void Type_NotDefined_Throws()` - _(no documentation)_
- `public void Equals_NodesThatDifferOnlyInType_AreNotEqual()` - _(no documentation)_

## PathReversalTests (class)

`public class PathReversalTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathReversalTests.cs:8-182`

_(no documentation)_

**Members**

- `public void Reverse_OpenPath_ReversesTheOrderAndSwapsTheHandles()` - _(no documentation)_
- `public void Reverse_ClosedPath_KeepsTheFirstNodeFirst()` - _(no documentation)_
- `public void Reverse_CompoundPath_ReversesEachSubPathInPlaceAndKeepsTheirOrder()` - _(no documentation)_
- `public void Reverse_NodeTypes_StayValid()` - _(no documentation)_
- `public void Reverse_RotatedPath_KeepsEveryNodeAtTheSamePlaceOnTheScreen()` - _(no documentation)_
- `public void Reverse_LooksTheSame_HitTestsAgree()` - _(no documentation)_
- `public void Reverse_KeepsIdAppearanceNameFlagsAndFillRule()` - _(no documentation)_
- `public void Reverse_Twice_GivesTheSameNodes(bool closed)` - _(no documentation)_
- `public void Reverse_DoesNotChangeTheInput_AndNullThrows()` - _(no documentation)_

## PathShapeGeometryTests (class)

`public class PathShapeGeometryTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathShapeGeometryTests.cs:8-199`

_(no documentation)_

**Members**

- `public void Rebuilt_MovedNode_EveryNodeStaysWhereItWasOnTheScreen(double rotation)` - _(no documentation)_
- `public void Rebuilt_Edit_KeepsIdAppearanceNameFlagsAndRotation()` - _(no documentation)_
- `public void Rebuilt_FewerThanTwoNodes_Throws()` - _(no documentation)_
- `public void Contains_PentagramCenterWithNonZero_IsInside()` - _(no documentation)_
- `public void Contains_PentagramCenterWithEvenOdd_IsOutside()` - _(no documentation)_
- `public void Contains_PentagramPointOfTheStar_IsInsideWithBothRules(FillRule rule)` - _(no documentation)_
- `public void Contains_OutsideAClosedFilledPath_IsAMiss()` - _(no documentation)_
- `public void Contains_ThinStrokeOfAnUnfilledOpenPath_IsHitNearTheLineOnly()` - _(no documentation)_
- `public void Contains_WideStroke_HitsWithinHalfTheStrokeWidth()` - _(no documentation)_
- `public void Contains_UnfilledOpenCurve_DoesNotHitTheEmptyInside()` - _(no documentation)_
- `public void Contains_FilledOpenPath_IsFilledAcrossTheGapButTheClosingLineIsNotAnOutline()` - _(no documentation)_
- `public void Contains_RotatedPath_UsesTheTurnedPath()` - _(no documentation)_
- `public void Contains_CurvedClosedPath_FollowsTheCurve()` - _(no documentation)_

## PathShapeNodeTypeTests (class)

`public class PathShapeNodeTypeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathShapeNodeTypeTests.cs:7-125`

_(no documentation)_

**Members**

- `public void Create_NodesWithTypes_StoresTheTypes()` - _(no documentation)_
- `public void ToDocumentNodes_AfterCreate_ReturnsTheTypes()` - _(no documentation)_
- `public void With_ResizedBox_KeepsTheTypes()` - _(no documentation)_
- `public void Rebuilt_WithTypedNodes_KeepsTheTypesAndTheScreenPositions(double rotation)` - _(no documentation)_
- `public void Rebuilt_ChangedNodeTypes_AreTheNewOnes()` - _(no documentation)_
- `public void ToLocal_PositionOnTheScreen_IsTheInverseOfTheRotation(double rotation)` - _(no documentation)_
- `public void ToLocal_WithoutRotation_ChangesNothing()` - _(no documentation)_
- `public void ToLocalDelta_QuarterTurn_TurnsTheDistanceBack()` - _(no documentation)_

## PathShapeTests (class)

`public class PathShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/PathShapeTests.cs:9-228`

_(no documentation)_

**Members**

- `public void Create_Line_BoxIsTheBoxOfTheEndPoints()` - _(no documentation)_
- `public void Create_Triangle_StoresNodesAsFractionsOfTheBox()` - _(no documentation)_
- `public void Create_CurveThatOvershootsItsAnchors_BoxReachesTheCurveNotTheHandles()` - _(no documentation)_
- `public void Create_ClosedPathWithACurvedClosingSegment_BoxIncludesTheClosingCurve()` - _(no documentation)_
- `public void Create_FewerThanTwoNodes_Throws()` - _(no documentation)_
- `public void SubPaths_FewerThanTwoNodesOrDefault_Throws()` - _(no documentation)_
- `public void Create_HorizontalLine_HasZeroHeightAndKeepsItsPosition()` - _(no documentation)_
- `public void Create_VerticalLine_HasZeroWidthAndKeepsItsPosition()` - _(no documentation)_
- `public void Create_TwoEqualPoints_HasZeroSizeWithoutNaN()` - _(no documentation)_
- `public void ToDocumentNodes_AfterCreate_ReturnsTheGivenNodes()` - _(no documentation)_
- `public void With_DoubledWidth_ScalesThePicture()` - _(no documentation)_
- `public void With_NewPosition_MovesThePicture()` - _(no documentation)_
- `public void With_WidthZeroAndBack_RestoresThePicture()` - _(no documentation)_
- `public void MovedCopy_Path_MovesTheBoxAndGetsANewId()` - _(no documentation)_
- `public void RotatedBounds_RotatedPath_IsTheTurnedBox()` - _(no documentation)_
- `public void Segments_ClosedTriangle_HasThreeLines()` - _(no documentation)_
- `public void Segments_OpenPath_HasOneLessThanNodes()` - _(no documentation)_

## RectangleShapeRadiiTests (class)

`public class RectangleShapeRadiiTests`

Source: `tests/PressToShape.Core.Tests/Shapes/RectangleShapeRadiiTests.cs:7-149`

_(no documentation)_

**Members**

- `public void Radii_NewRectangle_IsZero()` - _(no documentation)_
- `public void Radii_InvalidValue_Throws(double value)` - _(no documentation)_
- `public void EffectiveRadii_RadiusAboveLimit_IsLimitedButStoredValueIsKept()` - _(no documentation)_
- `public void EffectiveRadii_ResizedSmallerAndLargerAgain_ReturnsToTheStoredValue()` - _(no documentation)_
- `public void Radii_MovedAndRotated_AreKept()` - _(no documentation)_
- `public void Equals_DifferentRadii_AreNotEqual()` - _(no documentation)_
- `public void Contains_SquareCorners_HitsTheCornerPoints()` - _(no documentation)_
- `public void Contains_RoundedCorner_MissesTheCutOffArea()` - _(no documentation)_
- `public void Contains_RoundedCorner_HitsInsideTheArcAndOnTheStraightParts()` - _(no documentation)_
- `public void Contains_OnlyOneCornerRounded_OtherCornersStaySquare()` - _(no documentation)_
- `public void Contains_RadiusAboveLimit_UsesTheEffectiveRadius()` - _(no documentation)_
- `public void Contains_Rotated_RoundsTheRotatedCorners()` - _(no documentation)_
- `public void Contains_OutsideTheBox_IsFalse()` - _(no documentation)_

## RectangleShapeTests (class)

`public class RectangleShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/RectangleShapeTests.cs:8-131`

_(no documentation)_

**Members**

- `public void Bounds_Rectangle_EqualsPositionAndSize()` - _(no documentation)_
- `public void Bounds_WithStroke_DoesNotIncludeStrokeWidth()` - _(no documentation)_
- `public void Constructor_NoId_GetsNonEmptyUniqueIds()` - _(no documentation)_
- `public void Constructor_NoAppearance_UsesDefault()` - _(no documentation)_
- `public void With_ChangedGeometry_KeepsIdAndLeavesOriginalUnchanged()` - _(no documentation)_
- `public void Constructor_ZeroWidthAndHeight_IsAllowed()` - _(no documentation)_
- `public void Width_Invalid_Throws(double width)` - _(no documentation)_
- `public void Height_Invalid_Throws(double height)` - _(no documentation)_
- `public void Position_NotFinite_Throws(double value)` - _(no documentation)_
- `public void Position_Negative_IsAllowed()` - _(no documentation)_
- `public void Id_Empty_Throws()` - _(no documentation)_
- `public void Appearance_Null_Throws()` - _(no documentation)_
- `public void Contains_Point_IncludesEdges(double x, double y, bool expected)` - _(no documentation)_

## ShapeConversionRoundedTests (class)

`public class ShapeConversionRoundedTests`

Source: `tests/PressToShape.Core.Tests/Shapes/ShapeConversionRoundedTests.cs:7-178`

_(no documentation)_

**Members**

- `public void ToPath_ZeroRadii_GivesTheFourCornerNodesOfBefore()` - _(no documentation)_
- `public void ToPath_RadiusOnlyAboveTheLimit_StillRoundsWithTheLimit()` - _(no documentation)_
- `public void ToPath_OneRoundedCorner_HasFiveNodes(Corner corner)` - _(no documentation)_
- `public void ToPath_AllCornersRounded_HasEightNodes()` - _(no documentation)_
- `public void ToPath_AllCornersRounded_NodesSitAtTheEndsOfTheArcs()` - _(no documentation)_
- `public void ToPath_RoundedCorner_ArcPointsLieOnTheCircle()` - _(no documentation)_
- `public void ToPath_Rounded_KeepsIdNameFlagsBoxRotationAndAppearance()` - _(no documentation)_
- `public void ToPath_Rounded_ContainsTheSamePointsAsTheRoundedRectangle(double rotation)` - _(no documentation)_
- `public void Corners_ZeroRadius_StartAndEndAreTheCornerPoint()` - _(no documentation)_
- `public void Corners_Radii_GiveClockwiseArcEnds()` - _(no documentation)_

## ShapeConversionTests (class)

`public class ShapeConversionTests`

Source: `tests/PressToShape.Core.Tests/Shapes/ShapeConversionTests.cs:7-173`

_(no documentation)_

**Members**

- `public void ToPath_Rectangle_KeepsIdNameFlagsBoxRotationAndAppearance()` - _(no documentation)_
- `public void ToPath_Ellipse_KeepsIdNameFlagsBoxRotationAndAppearance()` - _(no documentation)_
- `public void ToPath_Rectangle_HasFourCornerNodesInOrder()` - _(no documentation)_
- `public void ToPath_Ellipse_HasFourSymmetricNodesWithTheCircleHandles()` - _(no documentation)_
- `public void ToPath_Rectangle_ContainsTheSamePointsAsTheRectangle(double rotation)` - _(no documentation)_
- `public void ToPath_Ellipse_ContainsTheSamePointsAsTheEllipseWithinTheApproximation(double rotation)` - _(no documentation)_
- `public void ToPath_ZeroSizeShapes_GiveNoNaN()` - _(no documentation)_
- `public void ToPath_PathGroupAndNull_AreNotConverted()` - _(no documentation)_

## ShapeMirroringTests (class)

`public class ShapeMirroringTests`

Source: `tests/PressToShape.Core.Tests/Shapes/ShapeMirroringTests.cs:7-120`

_(no documentation)_

**Members**

- `public void MirrorX_Rectangle_SwapsTheRadiiOfLeftAndRightCorners()` - _(no documentation)_
- `public void MirrorX_Ellipse_ReturnsTheSameShape()` - _(no documentation)_
- `public void MirrorX_Text_IsNotMirrored()` - _(no documentation)_
- `public void MirrorX_Path_MirrorsAnchorsAndHandlesInsideTheUnchangedBox()` - _(no documentation)_
- `public void MirrorX_CompoundClosedPath_KeepsTheSubPathStructure()` - _(no documentation)_
- `public void MirrorX_TwiceOnPath_GivesTheOriginalNodes()` - _(no documentation)_
- `public void MirrorX_Group_Throws()` - _(no documentation)_
- `public void MirrorX_Null_Throws()` - _(no documentation)_

## ShapeRotationTests (class)

`public class ShapeRotationTests`

Source: `tests/PressToShape.Core.Tests/Shapes/ShapeRotationTests.cs:8-223`

_(no documentation)_

**Members**

- `public void Rotation_Default_IsZero()` - _(no documentation)_
- `public void Rotation_IsNormalizedToZeroUpTo360(double input, double expected)` - _(no documentation)_
- `public void Rotation_NotFinite_IsRejected(double value)` - _(no documentation)_
- `public void With_Rotation_KeepsIdAndEverythingElse()` - _(no documentation)_
- `public void Center_IsTheMiddleOfTheBox()` - _(no documentation)_
- `public void Contains_TheCenter_AlwaysHits(double rotation)` - _(no documentation)_
- `public void Contains_Rectangle_Unrotated_UsesTheBox()` - _(no documentation)_
- `public void Contains_Rectangle_Rotated90_SwapsWidthAndHeightAroundTheCenter()` - _(no documentation)_
- `public void Contains_Rectangle_Rotated45_CornerOfTheUnturnedBoxIsOutside()` - _(no documentation)_
- `public void Contains_Rectangle_Rotated180_IsTheSameAsUnrotated()` - _(no documentation)_
- `public void Contains_Rectangle_PositiveRotationTurnsClockwise()` - _(no documentation)_
- `public void Contains_Ellipse_Rotated90_SwapsTheRadii()` - _(no documentation)_
- `public void Contains_Ellipse_Rotated45_HitsAlongTheTurnedAxis()` - _(no documentation)_
- `public void Contains_ZeroSizeShapes_StillWorkWhenRotated()` - _(no documentation)_
- `public void RotatedBounds_Unrotated_EqualsBounds()` - _(no documentation)_
- `public void RotatedBounds_Rotated90_SwapsWidthAndHeightAroundTheCenter()` - _(no documentation)_
- `public void RotatedBounds_Rotated45_IsTheDiagonalBox()` - _(no documentation)_
- `public void RotatedBounds_ContainTheTurnedCorners()` - _(no documentation)_
- `public void Document_HitTest_FindsARotatedShapeWhereItIs()` - _(no documentation)_

## StrokeDashTests (class)

`public sealed class StrokeDashTests`

Source: `tests/PressToShape.Core.Tests/Shapes/StrokeDashTests.cs:7-50`

_(no documentation)_

**Members**

- `public void Default_IsSolid_WithoutAPattern()` - _(no documentation)_
- `public void DashDot_TheDotFollowsTheCap(StrokeCapType cap, double[] pattern)` - _(no documentation)_
- `public void Dashed_AndDotted_HaveTheirPatterns_AndDotsAreRound()` - _(no documentation)_
- `public void ToCustom_StartsWithTheLengthsOfTheStyleBefore()` - _(no documentation)_
- `public void Custom_OutsideTheLimits_Throws(double dash, double gap)` - _(no documentation)_

## StrokeStyleTests (class)

`public sealed class StrokeStyleTests`

Source: `tests/PressToShape.Core.Tests/Shapes/StrokeStyleTests.cs:14-192`

_(no documentation)_

**Members**

- `public void Appearance_NewShape_HasFlatCapsAndSharpJoins()` - _(no documentation)_
- `public void Appearance_UndefinedCapOrJoin_Throws()` - _(no documentation)_
- `public void ProjectFile_CapAndJoin_SurviveARoundTrip(StrokeCapType cap, StrokeJoinType join)` - _(no documentation)_
- `public void ProjectFile_Defaults_AreNotWritten()` - _(no documentation)_
- `public void ProjectFile_UnknownCapOrJoin_IsInvalid(string written, string broken)` - _(no documentation)_
- `public void SvgExport_CapAndJoin_AreWritten(StrokeCapType cap, StrokeJoinType join, string? linecap, string? linejoin, string? miterLimit)` - _(no documentation)_
- `public void SvgExport_NoStroke_HasNoCapOrJoinAttributes()` - _(no documentation)_
- `public void ToPath_Shape_KeepsCapAndJoin()` - _(no documentation)_
- `public void GeneratorCopies_Source_KeepsCapAndJoin()` - _(no documentation)_
- `public void MirrorGeometry_Source_KeepsCapAndJoin()` - _(no documentation)_
- `public TheoryData<StrokeDash> Dashes { get; }` - _(no documentation)_
- `public void ProjectFile_Dash_SurvivesARoundTrip(StrokeDash dash)` - _(no documentation)_
- `public void ProjectFile_Solid_WritesNoDashEntries()` - _(no documentation)_
- `public void ProjectFile_BrokenDash_IsInvalid(string written, string broken)` - _(no documentation)_
- `public void SvgExport_Dash_IsWrittenInStrokeWidths(StrokeDashType type, string pattern, string? linecap)` - _(no documentation)_
- `public void SvgExport_Solid_HasNoDashArray()` - _(no documentation)_

## TextShapeTests (class)

`public class TextShapeTests`

Source: `tests/PressToShape.Core.Tests/Shapes/TextShapeTests.cs:7-146`

_(no documentation)_

**Members**

- `public void New_Default_HasDocumentedDefaults()` - _(no documentation)_
- `public void FontSize_InsideRange_IsAccepted(double size)` - _(no documentation)_
- `public void FontSize_OutsideRange_Throws(double size)` - _(no documentation)_
- `public void LineSpacing_AtLimit_IsAccepted(double spacing)` - _(no documentation)_
- `public void LineSpacing_OutsideRange_Throws(double spacing)` - _(no documentation)_
- `public void LetterSpacing_AtLimit_IsAccepted(double spacing)` - _(no documentation)_
- `public void LetterSpacing_OutsideRange_Throws(double spacing)` - _(no documentation)_
- `public void Text_Null_Throws()` - _(no documentation)_
- `public void Text_AtMaxLength_IsAcceptedAndOneMoreThrows()` - _(no documentation)_
- `public void FontFamily_EmptyOrBlank_Throws(string name)` - _(no documentation)_
- `public void FontFamily_TooLong_Throws()` - _(no documentation)_
- `public void With_ChangedText_KeepsIdAndOtherValues()` - _(no documentation)_
- `public void With_InvalidValue_Throws()` - _(no documentation)_
- `public void Contains_Point_IsInsideTheBox(double x, double y, bool expected)` - _(no documentation)_
- `public void Contains_RotatedQuarterTurn_FollowsTheTurnedBox()` - _(no documentation)_

## WidthEditingTests (class)

`public class WidthEditingTests`

Source: `tests/PressToShape.Core.Tests/Shapes/WidthEditingTests.cs:9-81`

_(no documentation)_

**Members**

- `public void AddSetMoveDelete_ChangeThePoints()` - _(no documentation)_
- `public void Apply_Preset_ShapesStartMiddleAndEnd(WidthPresetType preset, double start, double middle, double end)` - _(no documentation)_
- `public void Apply_TaperEndOnClosedLine_PointsAtTheStartNode()` - _(no documentation)_
- `public void Apply_Nib_IsThickAcrossTheAngle()` - _(no documentation)_
- `public void Reduce_FollowsTheSamplesWithFewPoints()` - _(no documentation)_

## WidthPathEditingTests (class)

`public class WidthPathEditingTests`

Source: `tests/PressToShape.Core.Tests/Shapes/WidthPathEditingTests.cs:7-83`

_(no documentation)_

**Members**

- `public void Create_KeepsWidths()` - _(no documentation)_
- `public void Reverse_TurnsPositionsRound()` - _(no documentation)_
- `public void InsertNode_KeepsThePlaceOfThePoints()` - _(no documentation)_
- `public void RemoveNode_SharesTheJoinedLength()` - _(no documentation)_
- `public void RemoveNode_AtAnEnd_DropsThePointsThatAreCutOff()` - _(no documentation)_
- `public void ReplaceSubPath_ContinuedFromTheStart_TurnsPositionsRound()` - _(no documentation)_
- `public void WithClosed_Opening_DropsPointsOfTheClosingSegment()` - _(no documentation)_

## WidthProfileTests (class)

`public class WidthProfileTests`

Source: `tests/PressToShape.Core.Tests/Shapes/WidthProfileTests.cs:8-90`

_(no documentation)_

**Members**

- `public void FactorAt_NoPoints_IsPlain()` - _(no documentation)_
- `public void FactorAt_OnePointInTheMiddle_LeavesOpenEndsPlain()` - _(no documentation)_
- `public void FactorAt_PointsAtTheEnds_ReachZeroWithoutGoingBelow()` - _(no documentation)_
- `public void FactorAt_SinglePointOnClosedLine_FadesToPlainHalfALapAway()` - _(no documentation)_
- `public void FactorAt_ClosedLine_FlowsAcrossTheStart()` - _(no documentation)_
- `public void ArcLengths_PositionAndLength_AreInverse()` - _(no documentation)_
- `public void Widths_OffTheLine_AreRejected(double position)` - _(no documentation)_
- `public void Widths_OutOfOrder_AreRejected()` - _(no documentation)_

## WidthTransferTests (class)

`public class WidthTransferTests`

Source: `tests/PressToShape.Core.Tests/Shapes/WidthTransferTests.cs:12-85`

_(no documentation)_

**Members**

- `public void Union_KeepsTheWidthOnSurvivingParts()` - _(no documentation)_
- `public void Apply_NoWidths_ReturnsTheResults()` - _(no documentation)_
- `public void Simplify_KeepsTheSwellAtItsPlace()` - _(no documentation)_
- `public void MirrorJoin_GivesBothHalvesTheWidth()` - _(no documentation)_
