# PressToShape.Core.Tests.Documents

Project: PressToShape.Core.Tests

## ArrangeOperationsTests (class)

`public class ArrangeOperationsTests`

Source: `tests/PressToShape.Core.Tests/Documents/ArrangeOperationsTests.cs:10-250`

_(no documentation)_

**Members**

- `public void Arrange_BottomShape_MovesUp(ArrangeType type, string expected)` - _(no documentation)_
- `public void Arrange_TopShape_MovesDown(ArrangeType type, string expected)` - _(no documentation)_
- `public void Arrange_SeveralSelected_KeepRelativeOrder(ArrangeType type, string expected)` - _(no documentation)_
- `public void Arrange_Forward_EachSelectedMovesOnePlace()` - _(no documentation)_
- `public void Arrange_Backward_EachSelectedMovesOnePlace()` - _(no documentation)_
- `public void Arrange_AdjacentSelected_MoveTogetherPastOneSibling()` - _(no documentation)_
- `public void Arrange_SelectedAlreadyAtTheEnd_Stays()` - _(no documentation)_
- `public void Arrange_EverythingSelected_ReturnsSameDocument()` - _(no documentation)_
- `public void Arrange_NoIds_ReturnsSameDocument()` - _(no documentation)_
- `public void Arrange_UnknownId_Throws()` - _(no documentation)_
- `public void Arrange_InsideGroup_MovesOnlyAmongTheGroupsChildren()` - _(no documentation)_
- `public void Arrange_ChildAndTopLevelShape_AreArrangedAmongTheirOwnSiblings()` - _(no documentation)_
- `public void Arrange_TwoNestedLevels_BothChange()` - _(no documentation)_
- `public void Arrange_KeepsShapesInTheirLayer()` - _(no documentation)_
- `public void Arrange_Result_LeavesOriginalUnchanged()` - _(no documentation)_
- `public void MoveAbove_ShapeBelowTarget_LandsDirectlyAboveIt()` - _(no documentation)_
- `public void MoveAbove_ShapeAboveTarget_LandsDirectlyAboveIt()` - _(no documentation)_
- `public void MoveAbove_AlreadyThere_ReturnsSameDocument()` - _(no documentation)_
- `public void MoveAbove_InsideGroup_Works()` - _(no documentation)_
- `public void MoveAbove_DifferentParentsOrSameShape_Throws()` - _(no documentation)_

## DefaultPaletteTests (class)

`public class DefaultPaletteTests`

Source: `tests/PressToShape.Core.Tests/Documents/DefaultPaletteTests.cs:7-18`

_(no documentation)_

**Members**

- `public void Colors_BuiltIn_Are32DistinctOpaqueColors()` - _(no documentation)_

## DocumentBatchShapeTests (class)

`public class DocumentBatchShapeTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentBatchShapeTests.cs:10-89`

_(no documentation)_

**Members**

- `public void UpdateShapes_ReplacesSeveralShapes_KeepingTheirPlaces()` - _(no documentation)_
- `public void UpdateShapes_NothingToReplace_ReturnsTheSameDocument_AndSharesUnchangedLayers()` - _(no documentation)_
- `public void UpdateShapes_UnknownIdOrWrongId_Throws()` - _(no documentation)_
- `public void RemoveShapes_RemovesSeveral_AcrossLayers()` - _(no documentation)_
- `public void RemoveShapes_EmptyAndUnknown()` - _(no documentation)_
- `public void AddShapes_AddsOnTopInOrder_AndRejectsDuplicateIdsAndUnknownLayers()` - _(no documentation)_

## DocumentGroupTests (class)

`public class DocumentGroupTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentGroupTests.cs:10-239`

_(no documentation)_

**Members**

- `public void FindShape_InNestedGroup_ReturnsParentAndFlags()` - _(no documentation)_
- `public void FindShape_Group_ReturnsGroupWithoutParent()` - _(no documentation)_
- `public void FindShape_HiddenLayerOrGroup_IsNotEffectivelyVisible()` - _(no documentation)_
- `public void UpdateShapes_Leaf_RebuildsGroupBoxes()` - _(no documentation)_
- `public void UpdateShape_LeafInGroup_Changes()` - _(no documentation)_
- `public void UpdateShapes_GroupWithItsOwnBoxChanged_IsRejected()` - _(no documentation)_
- `public void RemoveShapes_LastChild_RemovesGroup()` - _(no documentation)_
- `public void RemoveShape_OneOfTwoChildren_ShrinksGroup()` - _(no documentation)_
- `public void RemoveShapes_UnknownId_Throws()` - _(no documentation)_
- `public void HitTest_GroupMembers_ReturnsLeavesTopmostFirst()` - _(no documentation)_
- `public void HitTest_HiddenShapeAndHiddenGroup_AreSkipped()` - _(no documentation)_
- `public void HitTest_LockedShape_IsStillReported()` - _(no documentation)_
- `public void AddShapes_ToGroup_AppendsAndGrowsBox()` - _(no documentation)_
- `public void AddShapes_UnknownContainer_Throws()` - _(no documentation)_
- `public void AddShapes_ContainerIsPlainShape_Throws()` - _(no documentation)_
- `public void Layers_DuplicateIdInsideGroup_IsRejected()` - _(no documentation)_
- `public void Layers_GroupWithWrongBox_IsRejected()` - _(no documentation)_
- `public void Layers_GroupsNested65Levels_AreRejected()` - _(no documentation)_
- `public void Layers_GroupsNested64Levels_AreAccepted()` - _(no documentation)_

## DocumentGuideTests (class)

`public sealed class DocumentGuideTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentGuideTests.cs:10-153`

_(no documentation)_

**Members**

- `public void Guides_NewDocument_AreEmpty()` - _(no documentation)_
- `public void AddGuide_AppendsInOrder()` - _(no documentation)_
- `public void AddGuide_SameIdTwice_Throws()` - _(no documentation)_
- `public void AddGuide_Null_Throws()` - _(no documentation)_
- `public void MoveGuide_ChangesOnlyThatGuide()` - _(no documentation)_
- `public void MoveGuide_UnknownIdOrSamePosition_ReturnsTheSameDocument()` - _(no documentation)_
- `public void MoveGuide_NonFinitePosition_Throws(double position)` - _(no documentation)_
- `public void RemoveGuide_RemovesIt_AndUnknownIdChangesNothing()` - _(no documentation)_
- `public void FindGuide_UnknownId_ReturnsNull()` - _(no documentation)_
- `public void Guide_NonFinitePositionOrEmptyId_Throws()` - _(no documentation)_
- `public void Guides_Init_RejectsDuplicateIdsAndNulls()` - _(no documentation)_
- `public void Guides_DefaultArray_MeansNone()` - _(no documentation)_
- `public void Guides_SurviveOtherEdits_AndLeaveLayersAlone()` - _(no documentation)_
- `public void Guides_AreNotShapes_TheyAreNotHitOrListed()` - _(no documentation)_

## DocumentHitTestTests (class)

`public class DocumentHitTestTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentHitTestTests.cs:9-115`

_(no documentation)_

**Members**

- `public void HitTest_OverlappingShapesInOneLayer_ReturnsTopmostFirst()` - _(no documentation)_
- `public void HitTest_ShapesInTwoLayers_UpperLayerComesBeforeLowerLayer()` - _(no documentation)_
- `public void HitTest_RectangleAndEllipse_EachUsesItsOwnGeometry()` - _(no documentation)_
- `public void HitTest_HiddenLayer_IsSkipped()` - _(no documentation)_
- `public void HitTest_LockedLayer_IsIncluded()` - _(no documentation)_
- `public void HitTest_Miss_ReturnsEmptyListNotNull()` - _(no documentation)_
- `public void HitTest_PointOnRectangleEdge_Hits()` - _(no documentation)_
- `public void HitTest_EllipseBoundingBoxCorner_Misses()` - _(no documentation)_
- `public void HitTest_StrokeWidth_IsIgnored()` - _(no documentation)_

## DocumentIdUniquenessTests (class)

`public class DocumentIdUniquenessTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentIdUniquenessTests.cs:10-160`

_(no documentation)_

**Members**

- `public void Layers_LayerAndItsOwnShapeShareAnId_Throws()` - _(no documentation)_
- `public void Layers_ShapeOfAnEarlierLayerHasTheIdOfALaterLayer_Throws()` - _(no documentation)_
- `public void Layers_ShapeOfALaterLayerHasTheIdOfAnEarlierLayer_Throws()` - _(no documentation)_
- `public void Layers_ShapeInANestedGroupHasTheIdOfALayer_Throws()` - _(no documentation)_
- `public void Layers_GroupHasTheIdOfALayer_Throws()` - _(no documentation)_
- `public void Layers_TwoLayersShareAnId_ThrowsWithTheLayerMessage()` - _(no documentation)_
- `public void Layers_TwoShapesShareAnId_ThrowsWithTheShapeMessage()` - _(no documentation)_
- `public void Layers_AllIdsDifferent_AreAccepted()` - _(no documentation)_
- `public void Guides_GuideHasTheIdOfAShape_IsStillAccepted()` - _(no documentation)_
- `public void AddShape_IdOfALayer_Throws()` - _(no documentation)_
- `public void AddLayer_IdOfAShape_Throws()` - _(no documentation)_
- `public void AddLayer_ShapeWithTheIdOfAnExistingLayer_Throws()` - _(no documentation)_
- `public void InsertLayer_IdOfAShape_Throws()` - _(no documentation)_
- `public void DuplicateLayer_NewLayerIdIsTheIdOfAShape_Throws()` - _(no documentation)_
- `public void DuplicateLayer_NewShapeIdIsTheIdOfALayer_Throws()` - _(no documentation)_
- `public void MoveShapesToLayer_AllIdsDifferent_StillWorks()` - _(no documentation)_

## DocumentLayerTests (class)

`public class DocumentLayerTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentLayerTests.cs:10-205`

_(no documentation)_

**Members**

- `public void Create_FirstLayerName_Has1200By800AndOneVisibleUnlockedLayer()` - _(no documentation)_
- `public void Create_NullName_Throws()` - _(no documentation)_
- `public void WithArtboardSize_InvalidWidth_Throws(double width, double height)` - _(no documentation)_
- `public void WithArtboardSize_InvalidHeight_Throws(double width, double height)` - _(no documentation)_
- `public void WithArtboardSize_Valid_ReturnsNewDocumentAndKeepsOriginal()` - _(no documentation)_
- `public void Layers_EmptyOrDefault_Throws()` - _(no documentation)_
- `public void AddLayer_NewLayer_IsPlacedOnTopAndOriginalStaysUnchanged()` - _(no documentation)_
- `public void AddLayer_NewLayer_SharesExistingLayerInstances()` - _(no documentation)_
- `public void AddLayer_DuplicateId_ThrowsAndLeavesDocumentUnchanged()` - _(no documentation)_
- `public void AddLayer_Null_Throws()` - _(no documentation)_
- `public void RemoveLayer_ExistingLayer_RemovesItAndKeepsTheOrderOfTheOthers()` - _(no documentation)_
- `public void RemoveLayer_LayerWithShapes_RemovesItsShapes()` - _(no documentation)_
- `public void RemoveLayer_LastLayer_Throws()` - _(no documentation)_
- `public void RemoveLayer_UnknownId_Throws()` - _(no documentation)_
- `public void UpdateLayer_NameVisibilityAndLock_ChangesOnlyThatLayer()` - _(no documentation)_
- `public void UpdateLayer_UnknownId_Throws()` - _(no documentation)_
- `public void UpdateLayer_ChangeReturnsOtherId_Throws()` - _(no documentation)_
- `public void UpdateLayer_ChangeReturnsNull_Throws()` - _(no documentation)_
- `public void UpdateLayer_NullChange_Throws()` - _(no documentation)_

## DocumentPaletteTests (class)

`public class DocumentPaletteTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentPaletteTests.cs:9-137`

_(no documentation)_

**Members**

- `public void Create_NewDocument_HasEmptyPalette()` - _(no documentation)_
- `public void AddSwatch_NewColors_AppendsInOrder()` - _(no documentation)_
- `public void AddSwatch_ColorAlreadyInPalette_ReturnsSameInstance()` - _(no documentation)_
- `public void AddSwatch_SameRgbWithOtherAlpha_IsAnotherSwatch()` - _(no documentation)_
- `public void RemoveSwatchAt_ValidIndex_RemovesOnlyThatSwatch()` - _(no documentation)_
- `public void AddSwatches_SomeNewColors_AppendsOnlyThoseInOrder()` - _(no documentation)_
- `public void AddSwatches_NothingNew_ReturnsSameInstance()` - _(no documentation)_
- `public void AddSwatches_ResultOver256_IsAllowed()` - _(no documentation)_
- `public void ReplacePalette_OtherColors_ReplacesThem()` - _(no documentation)_
- `public void ReplacePalette_SameColorsInSameOrder_ReturnsSameInstance()` - _(no documentation)_
- `public void RemoveSwatchAt_BadIndex_Throws(int index)` - _(no documentation)_
- `public void AddSwatch_Document_KeepsLayersAndShapes()` - _(no documentation)_
- `public void Palette_DefaultArray_BecomesEmpty()` - _(no documentation)_
- `public void Palette_DuplicateColorsInInit_AreRemoved()` - _(no documentation)_

## DocumentResizeArtboardTests (class)

`public sealed class DocumentResizeArtboardTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentResizeArtboardTests.cs:11-102`

_(no documentation)_

**Members**

- `public void ResizeArtboard_Grow_KeepsTheDistanceToTheAnchor(double anchorX, double anchorY, double x, double y)` - _(no documentation)_
- `public void ResizeArtboard_Shrink_MovesBack_AndKeepsWhatFallsOutside()` - _(no documentation)_
- `public void ResizeArtboard_MovesHiddenAndLockedShapes_OfEveryLayer()` - _(no documentation)_
- `public void ResizeArtboard_MovesGroups_WithTheirMirrorAndGenerator()` - _(no documentation)_
- `public void ResizeArtboard_MovesEachGuideAlongItsAxis()` - _(no documentation)_
- `public void ResizeArtboard_SameSize_ReturnsTheSameDocument()` - _(no documentation)_
- `public void ResizeArtboard_AnchorOutside_Throws(double anchorX, double anchorY)` - _(no documentation)_

## DocumentShapeTests (class)

`public class DocumentShapeTests`

Source: `tests/PressToShape.Core.Tests/Documents/DocumentShapeTests.cs:10-168`

_(no documentation)_

**Members**

- `public void AddShape_TwoShapes_AreStackedBottomFirstInTheRightLayer()` - _(no documentation)_
- `public void AddShape_Shape_LeavesOriginalUnchangedAndSharesOtherLayers()` - _(no documentation)_
- `public void AddShape_DuplicateIdInOtherLayer_ThrowsAndLeavesDocumentUnchanged()` - _(no documentation)_
- `public void AddShape_UnknownLayer_Throws()` - _(no documentation)_
- `public void AddShape_Null_Throws()` - _(no documentation)_
- `public void UpdateShape_GeometryAndAppearance_ReplacesShapeAndKeepsItsPlace()` - _(no documentation)_
- `public void UpdateShape_ChangeToOtherShapeType_IsAllowedWithSameId()` - _(no documentation)_
- `public void UpdateShape_UnknownId_Throws()` - _(no documentation)_
- `public void UpdateShape_ChangeReturnsOtherId_Throws()` - _(no documentation)_
- `public void UpdateShape_ChangeReturnsNull_Throws()` - _(no documentation)_
- `public void UpdateShape_NullChange_Throws()` - _(no documentation)_
- `public void RemoveShape_ExistingShape_RemovesOnlyThatShape()` - _(no documentation)_
- `public void RemoveShape_UnknownId_Throws()` - _(no documentation)_
- `public void FindShape_ExistingShape_ReturnsShapeAndItsLayer()` - _(no documentation)_
- `public void FindShape_UnknownId_ReturnsNullWithoutThrowing()` - _(no documentation)_
- `public void FindShape_AfterRemove_ReturnsNull()` - _(no documentation)_

## FlagOperationsTests (class)

`public class FlagOperationsTests`

Source: `tests/PressToShape.Core.Tests/Documents/FlagOperationsTests.cs:10-243`

_(no documentation)_

**Members**

- `public void SetHidden_Leaf_HidesOnlyThatLeaf()` - _(no documentation)_
- `public void SetHidden_False_ShowsAgain()` - _(no documentation)_
- `public void SetHidden_Group_ChangesOnlyTheGroupsOwnFlag()` - _(no documentation)_
- `public void SetHidden_GroupAndItsChildTogether_ChangesBoth()` - _(no documentation)_
- `public void SetHidden_KeepsIdsAndBoxOfGroups()` - _(no documentation)_
- `public void SetLocked_AndUnlock_Work()` - _(no documentation)_
- `public void SetLocked_Group_ChildIsEffectivelyLockedButKeepsItsFlag()` - _(no documentation)_
- `public void SetHiddenAndLocked_NoChange_ReturnSameDocument()` - _(no documentation)_
- `public void SetHiddenAndLocked_UnknownId_Throws()` - _(no documentation)_
- `public void ShowAll_NestedHiddenShapes_AreShown()` - _(no documentation)_
- `public void UnlockAll_NestedLockedShapes_AreUnlocked()` - _(no documentation)_
- `public void ShowAllAndUnlockAll_NothingToChange_ReturnSameDocument()` - _(no documentation)_
- `public void ShowAllAndUnlockAll_DoNotTouchLayers()` - _(no documentation)_
- `public void Rename_Shape_SetsTrimmedName()` - _(no documentation)_
- `public void Rename_EmptyOrBlank_ClearsTheName(string name)` - _(no documentation)_
- `public void Rename_SameName_ReturnsSameDocument()` - _(no documentation)_
- `public void Rename_GroupInsideGroup_Works()` - _(no documentation)_
- `public void Rename_UnknownIdOrNullName_Throws()` - _(no documentation)_
- `public void FlagOperations_Result_LeaveOriginalUnchanged()` - _(no documentation)_

## GroupOperationsTests (class)

`public class GroupOperationsTests`

Source: `tests/PressToShape.Core.Tests/Documents/GroupOperationsTests.cs:11-247`

_(no documentation)_

**Members**

- `public void Group_TwoOfThree_ReplacesAtTopmostPositionKeepingOrder()` - _(no documentation)_
- `public void Group_TopMembersFirst_GroupStaysOnTop()` - _(no documentation)_
- `public void Group_GroupAndShape_NestsGroup()` - _(no documentation)_
- `public void Group_MembersOfOneGroup_GroupsInsideThatGroup()` - _(no documentation)_
- `public void Group_DifferentLayers_Throws()` - _(no documentation)_
- `public void Group_DifferentParents_Throws()` - _(no documentation)_
- `public void Group_OneIdOrRepeatedId_Throws()` - _(no documentation)_
- `public void Group_UnknownId_Throws()` - _(no documentation)_
- `public void Group_GroupIdAlreadyUsed_Throws()` - _(no documentation)_
- `public void Group_Result_LeavesOriginalUnchanged()` - _(no documentation)_
- `public void Ungroup_Group_ReplacesByChildrenInPlace()` - _(no documentation)_
- `public void Ungroup_ChildrenKeepTheirOwnFlagsAndGroupFlagsAreDropped()` - _(no documentation)_
- `public void Ungroup_SeveralGroups_UngroupsEach()` - _(no documentation)_
- `public void Ungroup_OuterGroup_KeepsInnerGroup()` - _(no documentation)_
- `public void Ungroup_InnerGroup_StaysInsideOuter()` - _(no documentation)_
- `public void Ungroup_PlainShape_Throws()` - _(no documentation)_
- `public void Ungroup_UnknownId_Throws()` - _(no documentation)_
- `public void Ungroup_NoIds_ReturnsSameDocument()` - _(no documentation)_
- `public void Ungroup_AfterGroup_MembersMoveToTheTopmostPosition()` - _(no documentation)_

## LayerOperationsTests (class)

`public class LayerOperationsTests`

Source: `tests/PressToShape.Core.Tests/Documents/LayerOperationsTests.cs:10-237`

_(no documentation)_

**Members**

- `public void DuplicateLayer_Layer_InsertsCopyAboveWithSameFlagsAndLook()` - _(no documentation)_
- `public void DuplicateLayer_LayerWithGroup_GivesNewIdsToEveryShapeAndGroup()` - _(no documentation)_
- `public void DuplicateLayer_EmptyLayer_InsertsEmptyCopy()` - _(no documentation)_
- `public void DuplicateLayer_UnknownLayer_Throws()` - _(no documentation)_
- `public void MergeLayerDown_TwoLayers_PutsUpperShapesOnTopOfLowerAndKeepsLowerLayer()` - _(no documentation)_
- `public void MergeLayerDown_UpperLayerWithGroup_KeepsGroup()` - _(no documentation)_
- `public void MergeLayerDown_BottomLayer_Throws()` - _(no documentation)_
- `public void MergeLayerDown_UnknownLayer_Throws()` - _(no documentation)_
- `public void MoveShapesToLayer_OneShape_GoesToTopOfTargetLayer()` - _(no documentation)_
- `public void MoveShapesToLayer_ShapesFromTwoLayers_KeepDocumentOrder()` - _(no documentation)_
- `public void MoveShapesToLayer_MemberOfGroup_LeavesGroupAndGroupStays()` - _(no documentation)_
- `public void MoveShapesToLayer_AllMembersOfGroup_RemovesEmptyGroup()` - _(no documentation)_
- `public void MoveShapesToLayer_GroupAndItsMember_MovesGroupOnce()` - _(no documentation)_
- `public void MoveShapesToLayer_IntoOwnLayer_GoesToTop()` - _(no documentation)_
- `public void MoveShapesToLayer_NoIds_ReturnsSameDocument()` - _(no documentation)_
- `public void MoveShapesToLayer_UnknownIds_Throw()` - _(no documentation)_
- `public void LayerOperations_Applied_LeaveOriginalDocumentUnchanged()` - _(no documentation)_

## LayerReorderTests (class)

`public class LayerReorderTests`

Source: `tests/PressToShape.Core.Tests/Documents/LayerReorderTests.cs:10-159`

_(no documentation)_

**Members**

- `public void InsertLayer_AtIndex_PlacesTheLayer(int index, string[] expected)` - _(no documentation)_
- `public void InsertLayer_BadIndex_Throws(int index)` - _(no documentation)_
- `public void InsertLayer_ExistingId_Throws()` - _(no documentation)_
- `public void MoveLayerToIndex_Up_SwapsWithNeighbour()` - _(no documentation)_
- `public void MoveLayerToIndex_ToBottom_PlacesAtBottom()` - _(no documentation)_
- `public void MoveLayerToIndex_SameIndex_ReturnsSameDocument()` - _(no documentation)_
- `public void MoveLayerToIndex_UnknownId_Throws()` - _(no documentation)_
- `public void MoveLayerToIndex_BadIndex_Throws(int index)` - _(no documentation)_
- `public void MoveLayerAbove_LayerBelowTarget_GoesAboveTarget()` - _(no documentation)_
- `public void MoveLayerAbove_LayerAboveTarget_GoesDirectlyAboveTarget()` - _(no documentation)_
- `public void MoveLayerAbove_AlreadyDirectlyAbove_ReturnsSameDocument()` - _(no documentation)_
- `public void MoveLayerAbove_SameLayer_Throws()` - _(no documentation)_
- `public void MoveLayerAbove_UnknownId_Throws()` - _(no documentation)_
- `public void MoveLayerToIndex_Moved_KeepsLayersFlagsAndShapesAndOriginal()` - _(no documentation)_

## LayerTests (class)

`public class LayerTests`

Source: `tests/PressToShape.Core.Tests/Documents/LayerTests.cs:9-98`

_(no documentation)_

**Members**

- `public void Constructor_Defaults_VisibleUnlockedAndEmpty()` - _(no documentation)_
- `public void Constructor_NoId_GetsNonEmptyUniqueIds()` - _(no documentation)_
- `public void Name_EmptyString_IsAllowed()` - _(no documentation)_
- `public void Name_Null_ThrowsOnCreationAndWith()` - _(no documentation)_
- `public void Id_Empty_Throws()` - _(no documentation)_
- `public void Shapes_DefaultArray_BecomesEmpty()` - _(no documentation)_
- `public void With_NameVisibilityAndLock_ChangesCopyAndLeavesOriginalUnchanged()` - _(no documentation)_
- `public void With_Shapes_KeepsGivenShapesInOrder()` - _(no documentation)_
- `public void ShapeLocation_LayerAndShape_AreKept()` - _(no documentation)_

## LiveGroupModelTests (class)

`public class LiveGroupModelTests`

Source: `tests/PressToShape.Core.Tests/Documents/LiveGroupModelTests.cs:10-169`

_(no documentation)_

**Members**

- `public void LiveOperation_Default_IsUnion()` - _(no documentation)_
- `public void LiveOperation_UndefinedValue_Throws()` - _(no documentation)_
- `public void IsLive_Default_IsFalse()` - _(no documentation)_
- `public void Leaves_LiveGroup_IsOneLeaf()` - _(no documentation)_
- `public void Leaves_NormalGroupAroundLiveGroup_GivesTheLiveGroup()` - _(no documentation)_
- `public void Box_LiveGroup_IsTheUnionOfTheChildren()` - _(no documentation)_
- `public void With_Children_KeepsIsLiveAndTheAppearance()` - _(no documentation)_
- `public void Translate_LiveGroup_KeepsFlagAndOperations()` - _(no documentation)_
- `public void Reidentify_LiveGroup_KeepsFlagOperationsAndGivesNewIds()` - _(no documentation)_
- `public void MovedCopy_LiveGroup_KeepsFlagAndOperations()` - _(no documentation)_
- `public void Replace_ChildOfLiveGroup_KeepsFlagAndAppearance()` - _(no documentation)_
- `public void RemoveShapes_LastChildOfLiveGroup_RemovesTheLiveGroup()` - _(no documentation)_
- `public void RemoveShapes_OneOfTwoChildren_KeepsTheLiveGroup()` - _(no documentation)_
- `public void Leaves_SelectionOfLiveGroup_DoesNotReachTheChildren()` - _(no documentation)_

## LiveGroupValidationTests (class)

`public class LiveGroupValidationTests`

Source: `tests/PressToShape.Core.Tests/Documents/LiveGroupValidationTests.cs:10-113`

_(no documentation)_

**Members**

- `public void AddShapes_LiveGroupWithRectangleEllipseAndClosedPath_IsAccepted()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithOpenPath_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithOneOpenSubPathAmongClosedOnes_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithGroupChild_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithLiveGroupChild_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithTextChild_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupInsideNormalGroup_IsAccepted()` - _(no documentation)_
- `public void AddShapes_NormalGroupWithTextAndOpenPath_IsStillAccepted()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithTooManyChildren_Throws()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithMaxChildren_IsAccepted()` - _(no documentation)_
- `public void AddShapes_LiveGroupWithTooManyNodes_Throws()` - _(no documentation)_

## LiveShapeEditTests (class)

`public class LiveShapeEditTests`

Source: `tests/PressToShape.Core.Tests/Documents/LiveShapeEditTests.cs:12-359`

_(no documentation)_

**Members**

- `public void Remove_MiddleChild_GoesAboveTheLiveShapeWithUnionAndItsOwnLook()` - _(no documentation)_
- `public void Remove_BottomChild_TheNextOneBecomesTheStart()` - _(no documentation)_
- `public void Remove_LastChild_RemovesTheLiveShape()` - _(no documentation)_
- `public void Remove_LiveShapeInsideAGroup_ChildGoesIntoThatGroup()` - _(no documentation)_
- `public void Remove_RefusedCases_AreInvalid()` - _(no documentation)_
- `public void Remove_HiddenChild_IsAllowed()` - _(no documentation)_
- `public void Expand_ReplacesTheLiveShapeWithItsResultPathInPlace()` - _(no documentation)_
- `public void Expand_EqualsTheDestructiveBooleanForTheSameShapes()` - _(no documentation)_
- `public void Expand_EmptyResult_FailsWithEmptyAndLeavesTheDocument()` - _(no documentation)_
- `public void Expand_NotLiveLockedOrHidden_IsInvalid()` - _(no documentation)_
- `public void Expand_CancelledToken_Throws()` - _(no documentation)_
- `public void Expand_LiveShapeInsideAGroup_StaysInTheGroup()` - _(no documentation)_
- `public void Release_GivesTheChildrenBackInOrderAtTheSamePlace()` - _(no documentation)_
- `public void Release_AfterMake_GivesBackTheSameShapes()` - _(no documentation)_
- `public void Release_LiveShapeInsideAGroup_ChildrenGoIntoThatGroup()` - _(no documentation)_
- `public void Release_NotLiveLockedOrHidden_IsInvalid()` - _(no documentation)_
- `public void SetOperation_Child_ChangesItsOperationAndTheResult()` - _(no documentation)_
- `public void SetOperation_BottomChild_IsStoredButHasNoEffect()` - _(no documentation)_
- `public void SetOperation_SameOperation_GivesTheSameDocument()` - _(no documentation)_
- `public void SetOperation_RefusedCases_AreInvalid()` - _(no documentation)_
- `public void HasAcceptableChildren_NormalLiveShape_IsTrue()` - _(no documentation)_
- `public void HasAcceptableChildren_TooManyChildrenOrAGroupChild_IsFalse()` - _(no documentation)_
- `public void HasAcceptableChildren_Null_Throws()` - _(no documentation)_

## LiveShapeHitTestTests (class)

`public class LiveShapeHitTestTests`

Source: `tests/PressToShape.Core.Tests/Documents/LiveShapeHitTestTests.cs:10-129`

_(no documentation)_

**Members**

- `public void HitTest_HoleOfALiveShape_LetsTheClickThrough()` - _(no documentation)_
- `public void HitTest_ResultOfALiveShape_ReturnsTheChildrenUnderThePoint()` - _(no documentation)_
- `public void HitTest_PointOutsideTheResult_HitsNothing()` - _(no documentation)_
- `public void HitTest_EnteredLiveShape_ReturnsACutterThatLiesInAHole()` - _(no documentation)_
- `public void HitTest_AnotherGroupEntered_LiveShapeStillFollowsItsResult()` - _(no documentation)_
- `public void HitTest_LiveShapeInsideAnEnteredNormalGroup_FollowsItsResult()` - _(no documentation)_
- `public void HitTest_HiddenLiveShape_IsSkipped()` - _(no documentation)_
- `public void HitTest_HiddenChild_IsNotReturned()` - _(no documentation)_
- `public void HitTest_NormalGroup_IsUnchanged()` - _(no documentation)_
- `public void HitTest_WithoutTheEnteredGroupParameter_BehavesLikeNull()` - _(no documentation)_

## LiveShapeMakeAddTests (class)

`public class LiveShapeMakeAddTests`

Source: `tests/PressToShape.Core.Tests/Documents/LiveShapeMakeAddTests.cs:12-430`

_(no documentation)_

**Members**

- `public void Make_TwoRectangles_ReplacesThemWithOneLiveShape()` - _(no documentation)_
- `public void Make_SetsTheOperations_BottomIsUnionOthersTheChosenOne()` - _(no documentation)_
- `public void Make_ResultIsTheSameAsTheDestructiveOperation(PathOperationType operation)` - _(no documentation)_
- `public void Make_OperandsGivenInAnyOrder_BottomChildIsTheLowestInTheDocument()` - _(no documentation)_
- `public void Make_LiveShapeTakesThePlaceOfTheBottomOperandInTheStack()` - _(no documentation)_
- `public void Make_StartsWithTheAppearanceOfTheBottomOperandAndKeepsTheChildrensOwn()` - _(no documentation)_
- `public void Make_OperandsInDifferentLayers_LiveShapeIsInTheLayerOfTheBottomOperand()` - _(no documentation)_
- `public void Make_BottomOperandInAGroup_LiveShapeStaysInThatGroup()` - _(no documentation)_
- `public void Make_RotatedChild_KeepsItsRotation()` - _(no documentation)_
- `public void Make_DoesNotChangeTheInputDocument()` - _(no documentation)_
- `public void Make_FewerThanTwoOrRepeatedIds_IsInvalid()` - _(no documentation)_
- `public void Make_UnknownId_IsInvalid()` - _(no documentation)_
- `public void Make_GroupTextOpenPathOrLiveShape_IsInvalid()` - _(no documentation)_
- `public void Make_ClosedPathOperand_IsAccepted()` - _(no documentation)_
- `public void Make_LockedHiddenOrOperandOfALockedGroup_IsInvalid()` - _(no documentation)_
- `public void Make_ChildOfALiveShape_IsInvalid()` - _(no documentation)_
- `public void Make_UndefinedOperation_Throws()` - _(no documentation)_
- `public void Make_Undo_RestoresTheOperandsAndTheirOrder()` - _(no documentation)_
- `public void Add_Shapes_AreAppendedAsTopChildrenInStackingOrder()` - _(no documentation)_
- `public void Add_SingleShape_IsEnough()` - _(no documentation)_
- `public void Add_KeepsTheLiveShapeInPlaceAndItsAppearance()` - _(no documentation)_
- `public void Add_ShapeFromAGroup_LeavesTheGroup()` - _(no documentation)_
- `public void Add_LiveShapeInsideAGroup_UpdatesTheGroupBox()` - _(no documentation)_
- `public void Add_RefusedCases_AreInvalid()` - _(no documentation)_
- `public void Add_LockedOrHiddenLiveShapeOrShape_IsInvalid()` - _(no documentation)_
- `public void Add_TooManyChildren_IsInvalid()` - _(no documentation)_
- `public void Add_DoesNotChangeTheInputDocument()` - _(no documentation)_
- `public void Add_AddedShapeChangesTheResult()` - _(no documentation)_

## PathShapeOperationsBooleanTests (class)

`public class PathShapeOperationsBooleanTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsBooleanTests.cs:12-297`

_(no documentation)_

**Members**

- `public void Boolean_TwoRectangles_ReplacesThemWithOnePath()` - _(no documentation)_
- `public void Boolean_TakesTheAppearanceNameAndFlagsOfTheBottomOperand()` - _(no documentation)_
- `public void Boolean_OperandsGivenInAnyOrder_BottomOneIsTheLowestInTheDocument()` - _(no documentation)_
- `public void Boolean_ResultTakesThePlaceOfTheBottomOperandInTheStack()` - _(no documentation)_
- `public void Boolean_OperandsInDifferentLayers_ResultIsInTheLayerOfTheBottomOperand()` - _(no documentation)_
- `public void Boolean_BottomOperandInAGroup_ResultStaysInThatGroup()` - _(no documentation)_
- `public void Boolean_OtherOperandWasTheOnlyChildOfAGroup_TheEmptyGroupGoes()` - _(no documentation)_
- `public void Boolean_RotatedAndRoundedOperands_UseWhatYouSee()` - _(no documentation)_
- `public void Boolean_EllipseAndRectangle_KeepsTheCurve()` - _(no documentation)_
- `public void Boolean_EmptyResult_FailsWithEmptyAndLeavesTheDocument()` - _(no documentation)_
- `public void Boolean_Difference_CutsUpperOperandsFromTheBottomOne()` - _(no documentation)_
- `public void Boolean_Undo_RestoresTheOperandsAndTheirOrder()` - _(no documentation)_
- `public void Boolean_DoesNotChangeTheInputDocument()` - _(no documentation)_
- `public void Boolean_FewerThanTwoOrRepeatedIds_IsInvalid()` - _(no documentation)_
- `public void Boolean_Group_IsInvalid()` - _(no documentation)_
- `public void Boolean_OpenPath_IsInvalid()` - _(no documentation)_
- `public void Boolean_ClosedPathOperand_IsAccepted()` - _(no documentation)_
- `public void Boolean_LockedOrHiddenOperand_IsInvalid()` - _(no documentation)_
- `public void Boolean_OperandOfALockedLayerOrGroup_IsInvalid()` - _(no documentation)_
- `public void Boolean_CancelledToken_Throws()` - _(no documentation)_

## PathShapeOperationsCombineTests (class)

`public class PathShapeOperationsCombineTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsCombineTests.cs:10-210`

_(no documentation)_

**Members**

- `public void Combine_BigAndSmallCircle_ShowsAHoleInTheMiddle()` - _(no documentation)_
- `public void Combine_KeepsTheNodesInDocumentCoordinatesAndTakesTheBottomAppearance()` - _(no documentation)_
- `public void Combine_RotatedOperand_IsCombinedAsItLooks()` - _(no documentation)_
- `public void Combine_GroupHiddenOrFewerThanTwo_IsInvalid()` - _(no documentation)_
- `public void BreakApart_CompoundPath_GivesOnePathPerSubPathInOrder()` - _(no documentation)_
- `public void BreakApart_KeepsAppearanceNameFillRuleAndRotation()` - _(no documentation)_
- `public void BreakApart_RotatedPath_EveryNodeStaysWhereItWasOnTheScreen()` - _(no documentation)_
- `public void BreakApart_PathInAGroup_PiecesStayInTheGroup()` - _(no documentation)_
- `public void BreakApart_OneSubPathOtherShapeOrLockedOrUnknown_IsInvalid()` - _(no documentation)_
- `public void CombineThenBreakApart_GivesBackTheShapesAsPaths()` - _(no documentation)_
- `public void Operations_NullArguments_Throw()` - _(no documentation)_

## PathShapeOperationsConvertTests (class)

`public class PathShapeOperationsConvertTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsConvertTests.cs:9-155`

_(no documentation)_

**Members**

- `public void ConvertToPaths_RectangleAndEllipse_BecomePathsWithTheSameIdsAndPlaces()` - _(no documentation)_
- `public void ConvertToPaths_RoundedRectangle_LooksTheSame()` - _(no documentation)_
- `public void ConvertToPaths_SelectedGroup_ConvertsItsShapesAndKeepsTheGroup()` - _(no documentation)_
- `public void ConvertToPaths_NestedGroups_AreReached()` - _(no documentation)_
- `public void ConvertToPaths_LockedAndHiddenShapes_AreSkipped()` - _(no documentation)_
- `public void ConvertToPaths_ShapesInALockedGroupOrLayer_AreSkipped()` - _(no documentation)_
- `public void ConvertToPaths_PathsGroupsWithoutShapesAndUnknownIds_AreIgnored_AndTheSameDocumentComesBack()` - _(no documentation)_
- `public void ConvertibleShapeIds_ListsEachConvertibleShapeOnce()` - _(no documentation)_
- `public void ConvertToPaths_DoesNotChangeTheInput_AndNullsThrow()` - _(no documentation)_

## PathShapeOperationsReverseTests (class)

`public class PathShapeOperationsReverseTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsReverseTests.cs:9-103`

_(no documentation)_

**Members**

- `public void ReverseDirections_Path_IsReversedWithTheSameIdAndPlace()` - _(no documentation)_
- `public void ReverseDirections_PathInASelectedGroup_IsReversed()` - _(no documentation)_
- `public void ReverseDirections_RectanglesEllipsesLockedAndHidden_AreIgnored_AndTheSameDocumentComesBack()` - _(no documentation)_
- `public void ReversibleShapeIds_ListsEachPathOnce_AndSelectedGroupsGiveTheirPaths()` - _(no documentation)_
- `public void ReverseDirections_Twice_GivesTheOriginalFirstNode()` - _(no documentation)_
- `public void ReverseDirections_DoesNotChangeTheInput_AndNullsThrow()` - _(no documentation)_

## PathShapeOperationsStrokeTests (class)

`public class PathShapeOperationsStrokeTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsStrokeTests.cs:10-151`

_(no documentation)_

**Members**

- `public void StrokeToPath_NoFill_ReplacesTheShapeWithItsOutline()` - _(no documentation)_
- `public void StrokeToPath_Filled_GivesAGroupOfShapeAndOutline()` - _(no documentation)_
- `public void StrokeToPath_HalfTransparent_CutsTheOutlineOutOfTheFill()` - _(no documentation)_
- `public void StrokeToPath_RotatedOpenPath_StaysInPlace()` - _(no documentation)_
- `public void StrokeToPath_GradientStroke_KeepsTheColorsInPlace()` - _(no documentation)_
- `public void StrokeToPath_Group_ReachesInsideAndKeepsTheSelection()` - _(no documentation)_
- `public void StrokeToPath_HiddenLockedOrUnstroked_FailsWithoutChange()` - _(no documentation)_

## PathShapeOperationsWidthTests (class)

`public class PathShapeOperationsWidthTests`

Source: `tests/PressToShape.Core.Tests/Documents/PathShapeOperationsWidthTests.cs:9-28`

_(no documentation)_

**Members**

- `public void CombineAndBreakApart_KeepTheWidthsOfEachLine()` - _(no documentation)_

## ShapeTreeTests (class)

`public class ShapeTreeTests`

Source: `tests/PressToShape.Core.Tests/Documents/ShapeTreeTests.cs:12-249`

_(no documentation)_

**Members**

- `public void Leaves_PlainShape_ReturnsItself()` - _(no documentation)_
- `public void Leaves_NestedGroups_ReturnsLeavesBottomFirst()` - _(no documentation)_
- `public void Find_ShapeInNestedGroup_ReturnsParentChain()` - _(no documentation)_
- `public void Find_TopLevelShape_HasNoParent()` - _(no documentation)_
- `public void Find_UnknownId_ReturnsNull()` - _(no documentation)_
- `public void Replace_Leaf_RebuildsAncestorBoxes()` - _(no documentation)_
- `public void Replace_NoMatch_ReturnsSameArray()` - _(no documentation)_
- `public void Remove_OneOfTwoChildren_UpdatesGroupBox()` - _(no documentation)_
- `public void Remove_LastChild_RemovesGroupAndEmptyAncestors()` - _(no documentation)_
- `public void Remove_GroupAndItsChild_CountsBoth()` - _(no documentation)_
- `public void Remove_UnknownId_MatchesNothing()` - _(no documentation)_
- `public void Reidentify_NestedGroup_GivesFreshUniqueIds()` - _(no documentation)_
- `public void Translate_Group_MovesAllLeavesAndBox()` - _(no documentation)_
- `public void EffectiveState_HiddenGroup_HidesChild()` - _(no documentation)_
- `public void EffectiveState_LockedGroup_LocksChildButChildFlagStays()` - _(no documentation)_
- `public void Depth_NestedGroups_CountsLevels()` - _(no documentation)_
- `public void Walks_64Levels_Work()` - _(no documentation)_
- `public void Walks_65Levels_Throw()` - _(no documentation)_

## TextOperationsTests (class)

`public class TextOperationsTests`

Source: `tests/PressToShape.Core.Tests/Documents/TextOperationsTests.cs:10-257`

_(no documentation)_

**Members**

- `public void Create_OnALayer_AddsTheTextAboveTheOthers()` - _(no documentation)_
- `public void Create_UnknownContainer_Throws()` - _(no documentation)_
- `public void SetText_NewContent_ReplacesItAndKeepsTheRest()` - _(no documentation)_
- `public void SetText_SameContent_ReturnsTheSameDocument()` - _(no documentation)_
- `public void SetText_UnknownId_Throws()` - _(no documentation)_
- `public void SetText_NotAText_Throws()` - _(no documentation)_
- `public void SetFormat_OnlyTheSetValues_AreChanged()` - _(no documentation)_
- `public void SetFormat_SeveralTexts_ChangesAllOfThem()` - _(no documentation)_
- `public void SetFormat_TextInsideASelectedGroup_IsChanged()` - _(no documentation)_
- `public void SetFormat_OtherShapesAndUnknownIds_AreIgnored()` - _(no documentation)_
- `public void SetFormat_LockedOrHiddenText_IsNotChanged()` - _(no documentation)_
- `public void SetFormat_NothingDiffers_ReturnsTheSameDocument()` - _(no documentation)_
- `public void SetFormat_InvalidValue_Throws()` - _(no documentation)_
- `public void ApplyLayout_PointText_TakesTheMeasuredSize()` - _(no documentation)_
- `public void ApplyLayout_AreaText_KeepsItsBox()` - _(no documentation)_
- `public void ApplyLayout_SameSize_ReturnsTheSameDocument()` - _(no documentation)_
- `public void ApplyLayout_RotatedText_KeepsTheTurnedTopLeftCorner(double rotation)` - _(no documentation)_
- `public void ApplyLayout_UnknownId_Throws()` - _(no documentation)_
- `public void TextFormatChange_ApplyTo_WithNothingSet_EqualsTheText()` - _(no documentation)_

## TextOutlineTests (class)

`public class TextOutlineTests`

Source: `tests/PressToShape.Core.Tests/Documents/TextOutlineTests.cs:10-173`

_(no documentation)_

**Members**

- `public void ConvertToOutlines_Text_BecomesOneEvenOddCompoundPathWithTheSameLook()` - _(no documentation)_
- `public void ConvertToOutlines_TextInTheMiddle_KeepsItsPlaceInTheStack()` - _(no documentation)_
- `public void ConvertToOutlines_RotatedText_LooksTheSameOnTheScreen()` - _(no documentation)_
- `public void ConvertToOutlines_EmptyOrBlankText_IsSkipped()` - _(no documentation)_
- `public void ConvertToOutlines_TooManyContours_IsSkipped()` - _(no documentation)_
- `public void ConvertToOutlines_LockedOrHiddenText_IsSkipped()` - _(no documentation)_
- `public void ConvertToOutlines_TextInASelectedGroup_IsConverted()` - _(no documentation)_
- `public void ConvertToOutlines_SeveralTexts_ConvertsAllInOneDocumentChange()` - _(no documentation)_
- `public void ConvertToOutlines_NothingSelected_ReturnsTheSameDocument()` - _(no documentation)_
