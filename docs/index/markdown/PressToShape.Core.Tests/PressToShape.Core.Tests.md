# PressToShape.Core.Tests

Project: PressToShape.Core.Tests

## AreaCutTests (class)

`public class AreaCutTests`

Source: `tests/PressToShape.Core.Tests/AreaCutTests.cs:10-161`

_(no documentation)_

**Members**

- `public void Cut_EraserAcross_GivesTwoPieces()` - _(no documentation)_
- `public void Cut_EraserAway_DoesNotReach()` - _(no documentation)_
- `public void Cut_EraserTap_MakesAHole()` - _(no documentation)_
- `public void Cut_EraserOverAll_LeavesNothing()` - _(no documentation)_
- `public void Cut_OnePartOfACompoundPath_KeepsTheOtherWithIt()` - _(no documentation)_
- `public void Cut_CrumbLeft_IsDropped()` - _(no documentation)_
- `public void Cut_KnifeAcross_SplitsInTwoWithoutLosingArea()` - _(no documentation)_
- `public void Cut_KnifeNotAcross_DoesNotReach(double from, double to)` - _(no documentation)_
- `public void Cut_KnifeThroughOneSideOfARing_OpensIt()` - _(no documentation)_
- `public void Cut_OpenFilledPath_HasNoOutlineOnTheClosingSide()` - _(no documentation)_
- `public void Cut_OpenFilledPathWithoutStroke_StaysClosed()` - _(no documentation)_
- `public void Cut_KnifeWithGap_LeavesTheGapBetweenTheEdges()` - _(no documentation)_
- `public void Cut_KnifeWithGapAtAnAngle_LeavesNoSliver(double rise)` - _(no documentation)_
- `public void Cut_KnifeWithGapAlongACurve_SplitsInTwo()` - _(no documentation)_
- `public void Cut_KnifeWithGapNotAcross_DoesNotReach()` - _(no documentation)_
- `public void Cut_KnifeWithGapWiderThanThePiece_DropsThePiece()` - _(no documentation)_

## ClipGroupModelTests (class)

`public class ClipGroupModelTests`

Source: `tests/PressToShape.Core.Tests/ClipGroupModelTests.cs:8-35`

_(no documentation)_

**Members**

- `public void MaskChild_ClipGroup_IsTheBottomChild()` - _(no documentation)_
- `public void Bounds_ClipGroup_AreThoseOfTheBase()` - _(no documentation)_
- `public void Covers_ClipGroup_FollowsTheBase(double x, double y, bool expected)` - _(no documentation)_
- `public void Covers_HiddenBase_IsNothing()` - _(no documentation)_

## ClipGroupOperationsTests (class)

`public class ClipGroupOperationsTests`

Source: `tests/PressToShape.Core.Tests/ClipGroupOperationsTests.cs:11-88`

_(no documentation)_

**Members**

- `public ClipGroupOperationsTests()` - _(no documentation)_
- `public void Make_Base_TakesTheBottommostShapeAsBase()` - _(no documentation)_
- `public void Add_ClipGroup_PutsTheShapeOnTop()` - _(no documentation)_
- `public void Remove_LastContent_KeepsTheBaseBelowIt()` - _(no documentation)_
- `public void Remove_Base_Fails()` - _(no documentation)_
- `public void Release_ClipGroup_KeepsTheOrder()` - _(no documentation)_
- `public void SetSettings_ClipGroup_CannotChange(MaskType type, bool invert)` - _(no documentation)_
- `public void Generator_ColorList_ColorsTheBaseOnly()` - _(no documentation)_

## ClipGroupTreeTests (class)

`public class ClipGroupTreeTests`

Source: `tests/PressToShape.Core.Tests/ClipGroupTreeTests.cs:11-78`

_(no documentation)_

**Members**

- `public ClipGroupTreeTests()` - _(no documentation)_
- `public void RemoveShapes_Base_LeavesTheContent()` - _(no documentation)_
- `public void RemoveShapes_AllContent_LeavesTheBase()` - _(no documentation)_
- `public void RemoveShapes_OneContent_KeepsTheGroup()` - _(no documentation)_
- `public void Arrange_Content_StaysAboveTheBase()` - _(no documentation)_
- `public void Arrange_Base_DoesNotMove()` - _(no documentation)_
- `public void MoveAbove_TheBase_PutsContentAtTheBottomOfTheContent()` - _(no documentation)_
- `public void AddShapes_ClipGroup_AddsOnTop()` - _(no documentation)_
- `public void HitTest_InsideTheBase_GivesContentThenBase(double at, int hits)` - _(no documentation)_
- `public void HitTest_OutsideTheBase_HitsNothing()` - _(no documentation)_

## CoreArchitectureTests (class)

`public class CoreArchitectureTests`

Source: `tests/PressToShape.Core.Tests/CoreArchitectureTests.cs:9-89`

_(no documentation)_

**Members**

- `public void CoreAssembly_IsLoadable()` - _(no documentation)_
- `public void Core_References_NoAvaloniaAssembly()` - _(no documentation)_
- `public void Core_References_NoOtherSolutionProject()` - _(no documentation)_
- `public void Clipper2_IsUsedOnlyByBooleanEngine()` - _(no documentation)_

## CutOperationsTests (class)

`public class CutOperationsTests`

Source: `tests/PressToShape.Core.Tests/CutOperationsTests.cs:11-222`

_(no documentation)_

**Members**

- `public void Apply_NothingSelected_CutsEverythingReached()` - _(no documentation)_
- `public void Apply_Selection_CutsOnlyThat()` - _(no documentation)_
- `public void Apply_HiddenAndLocked_StayAsTheyAre()` - _(no documentation)_
- `public void Apply_NotReached_KeepsTheInstance()` - _(no documentation)_
- `public void Apply_CoveredShape_IsRemovedWithItsEmptyGroup()` - _(no documentation)_
- `public void Apply_MemberOfAGroup_StaysInIt()` - _(no documentation)_
- `public void Apply_TextAndPicture_AreReportedAndKept()` - _(no documentation)_
- `public void Apply_RotatedShape_PiecesLieWhereItWas()` - _(no documentation)_
- `public void Apply_KnifeThroughTheCorners_Splits(double rotation)` - _(no documentation)_
- `public void Apply_ScissorsOnAnEllipse_OpensItAndKeepsTheFill()` - _(no documentation)_
- `public void Apply_ScissorsOnAnOpenLine_GiveTwoObjects()` - _(no documentation)_
- `public void Apply_Scissors_TakeOnlyTheTopmostOutline()` - _(no documentation)_
- `public void Apply_ScissorsOnALockedOutline_ChangeNothing()` - _(no documentation)_
- `public void Apply_KnifeWithGapOnAFrame_GivesTwoClosedFrames()` - _(no documentation)_
- `public void Apply_KnifeWithoutGapOnAFrame_OnlyBreaksTheOutline()` - _(no documentation)_
- `public void Apply_KnifeWithGapNotAcrossAFrame_ChangesNothing()` - _(no documentation)_
- `public void Apply_KnifeWithGapOnAFrameWithAHole_JoinsTheHoleToTheFrames()` - _(no documentation)_
- `public void Apply_KnifeWithGapOnAFrameOfVariableWidth_KeepsTheWidths()` - _(no documentation)_
- `public void Apply_KnifeWithGapOnClosedAndOpenSubPaths_CutsEachItsWay()` - _(no documentation)_

## CutShapes (class)

`internal static class CutShapes`

Source: `tests/PressToShape.Core.Tests/CutShapes.cs:10-32`

_(no documentation)_

**Members**

- `public Color Black` - _(no documentation)_
- `public Color Red` - _(no documentation)_
- `public Appearance Filled { get; }` - _(no documentation)_
- `public Appearance Outlined { get; }` - _(no documentation)_
- `public DocumentSubPath Line(bool closed, params (double X, double Y)[] points)` - _(no documentation)_
- `public DocumentSubPath Square(double x, double y, double size)` - _(no documentation)_
- `public PathShape Path(Appearance appearance, params DocumentSubPath[] subPaths)` - _(no documentation)_
- `public double Area(IReadOnlyList<DocumentSubPath> subPaths)` - _(no documentation)_
- `public double Length(DocumentSubPath subPath)` - _(no documentation)_

## DocumentHistoryBudgetTests (class)

`public class DocumentHistoryBudgetTests`

Source: `tests/PressToShape.Core.Tests/DocumentHistoryBudgetTests.cs:9-72`

_(no documentation)_

**Members**

- `public void Record_OverTheBudget_DropsTheOldestSteps()` - _(no documentation)_
- `public void Record_SharedTiles_CountOnce()` - _(no documentation)_
- `public void Record_OneStepOverTheBudgetAlone_IsKept()` - _(no documentation)_
- `public void Record_WithoutSketches_KeepsAllSteps()` - _(no documentation)_

## FakeTextMeasurer (class)

`internal sealed class FakeTextMeasurer : ITextMeasurer`

Source: `tests/PressToShape.Core.Tests/FakeTextMeasurer.cs:14-81`

A deterministic text engine for tests. Each character is 0.6 * FontSize + LetterSpacing wide, a line is FontSize * LineSpacing * 1.2 high and the first baseline is one font size below the top. Area text wraps on spaces at the box width (a word longer than the width stays whole on its own line), \n always breaks. Alignment is relative to the box width for area text and to the widest line for point text.

**Members**

- `public double CharWidth(TextShape text)` - _(no documentation)_
- `public double CharWidth(TextShape text)` - _(no documentation)_
- `public double CharWidth(TextShape text)` - _(no documentation)_
- `public double LineHeight(TextShape text)` - _(no documentation)_
- `public double LineHeight(TextShape text)` - _(no documentation)_
- `public double LineHeight(TextShape text)` - _(no documentation)_
- `public TextLayoutResult Layout(TextShape text)` - _(no documentation)_
- `public TextLayoutResult Layout(TextShape text)` - _(no documentation)_
- `public TextLayoutResult Layout(TextShape text)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.Core.Shapes.ITextMeasurer`

## FakeTextMeasurerTests (class)

`public class FakeTextMeasurerTests`

Source: `tests/PressToShape.Core.Tests/FakeTextMeasurerTests.cs:7-113`

_(no documentation)_

**Members**

- `public void Layout_EmptyText_HasNoLines()` - _(no documentation)_
- `public void Layout_PointText_OneLineHasSizeOfItsCharacters()` - _(no documentation)_
- `public void Layout_Newline_BreaksTheLine()` - _(no documentation)_
- `public void Layout_PointText_DoesNotWrap()` - _(no documentation)_
- `public void Layout_AreaText_WrapsOnSpacesAtTheBoxWidth()` - _(no documentation)_
- `public void Layout_AreaTextNarrowBox_KeepsOneWordPerLine()` - _(no documentation)_
- `public void Layout_PointText_AlignsShorterLinesToTheWidest(TextAlignType alignment, double expectedX)` - _(no documentation)_
- `public void Layout_AreaText_AlignsToTheBox(TextAlignType alignment, double expectedX)` - _(no documentation)_
- `public void Outline_TextWithBlanks_GivesOneContourPerVisibleCharacter()` - _(no documentation)_
- `public void Outline_NothingVisible_ReturnsNull(string content)` - _(no documentation)_

## FakeTextOutliner (class)

`internal sealed class FakeTextOutliner : ITextOutliner`

Source: `tests/PressToShape.Core.Tests/FakeTextMeasurer.cs:84-118`

A deterministic outliner for tests: one square contour for each character that is not white space.

**Members**

- `public IReadOnlyList<DocumentSubPath>? Outline(TextShape text)` - _(no documentation)_
- `public IReadOnlyList<DocumentSubPath>? Outline(TextShape text)` - _(no documentation)_
- `public IReadOnlyList<DocumentSubPath>? Outline(TextShape text)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.Core.Shapes.ITextOutliner`

## FloodFillTests (class)

`public class FloodFillTests`

Source: `tests/PressToShape.Core.Tests/FloodFillTests.cs:9-146`

_(no documentation)_

**Members**

- `public FloodFillTests(ITestOutputHelper output)` - _(no documentation)_
- `public void Fill_InsideAPencilSquare_StaysInsideDespiteTheGrain(double pressure)` - _(no documentation)_
- `public void Fill_BesideALine_LeavesNoSeamAndKeepsTheLine()` - _(no documentation)_
- `public void Fill_AreaWithAGap_LeaksPastIt()` - _(no documentation)_
- `public void Fill_AFilledArea_RecolorsIt()` - _(no documentation)_
- `public void Fill_EmptyRaster_CoversTheArtboardOnly()` - _(no documentation)_
- `public void Fill_OutsideTheArtboard_DoesNothing()` - _(no documentation)_
- `public void Fill_FullPageOfTheLargestSize_PrintsItsTime()` - _(no documentation)_

## GradientGeometryTests (class)

`public class GradientGeometryTests`

Source: `tests/PressToShape.Core.Tests/GradientGeometryTests.cs:7-74`

_(no documentation)_

**Members**

- `public void ColorAt_Linear_InterpolatesAndPads(double x, byte red)` - _(no documentation)_
- `public void ColorAt_RotatedShape_TurnsTheGradient()` - _(no documentation)_
- `public void ColorAt_Radial_GrowsFromTheCenter()` - _(no documentation)_
- `public void ColorAt_RadialFocal_StartsAtTheFocalPoint()` - _(no documentation)_
- `public void Default_Box_FadesFromTopToBottom()` - _(no documentation)_
- `public void Default_FlatLine_RunsAlongTheLine()` - _(no documentation)_
- `public void ToFraction_IsTheReverseOfToPoint()` - _(no documentation)_

## GradientRebaseTests (class)

`public class GradientRebaseTests`

Source: `tests/PressToShape.Core.Tests/GradientRebaseTests.cs:9-27`

_(no documentation)_

**Members**

- `public void Apply_OtherBoxWithoutRotation_KeepsTheColors(bool radial)` - _(no documentation)_

## GradientTransformTests (class)

`public class GradientTransformTests`

Source: `tests/PressToShape.Core.Tests/GradientTransformTests.cs:7-48`

_(no documentation)_

**Members**

- `public void MirrorX_Linear_MirrorsThePoints()` - _(no documentation)_
- `public void MirrorX_Text_KeepsTheGradient()` - _(no documentation)_
- `public void Generator_Copies_KeepTheGradientUnlessTheListColorsThem(bool hasColors)` - _(no documentation)_

## LayerOpacityTests (class)

`public class LayerOpacityTests`

Source: `tests/PressToShape.Core.Tests/LayerOpacityTests.cs:9-62`

_(no documentation)_

**Members**

- `public void Opacity_NewLayer_IsOne()` - _(no documentation)_
- `public void Opacity_OutOfRange_Throws(double opacity)` - _(no documentation)_
- `public void SetOpacity_SameValue_ReturnsTheSameDocument()` - _(no documentation)_
- `public void WriteThenRead_KeepsTheOpacity(double opacity)` - _(no documentation)_
- `public void Write_OpaqueLayer_HasNoOpacityEntry()` - _(no documentation)_
- `public void SvgExport_FadedLayerOnly_GetsAGroupOpacity(double opacity, bool written)` - _(no documentation)_

## LineCutTests (class)

`public class LineCutTests`

Source: `tests/PressToShape.Core.Tests/LineCutTests.cs:9-114`

_(no documentation)_

**Members**

- `public void Cut_EraserAcross_RemovesTheCoveredStretch()` - _(no documentation)_
- `public void Cut_EraserBeside_DoesNotReach()` - _(no documentation)_
- `public void Cut_EraserOverAll_LeavesNothing()` - _(no documentation)_
- `public void Cut_KnifeTwice_GivesThreeLines()` - _(no documentation)_
- `public void Cut_KnifeWithGap_RemovesAStretchAsLongAsTheGap()` - _(no documentation)_
- `public void Cut_KnifeGapsOverlapping_Merge()` - _(no documentation)_
- `public void Cut_KnifeGapNearAnEnd_ShortensTheLine()` - _(no documentation)_
- `public void Cut_KnifeGapLongerThanTheLine_LeavesNothing()` - _(no documentation)_
- `public void Cut_BreakAtAnEnd_DoesNothing(double x)` - _(no documentation)_
- `public void Cut_BreakClosed_OpensThere()` - _(no documentation)_
- `public void Cut_ClosedCutTwice_JoinsOverTheStart()` - _(no documentation)_
- `public void Cut_VariableWidth_StaysWhereItWas()` - _(no documentation)_

## MaskCommandRulesTests (class)

`public class MaskCommandRulesTests`

Source: `tests/PressToShape.Core.Tests/MaskCommandRulesTests.cs:11-85`

_(no documentation)_

**Members**

- `public void Boolean_WithMaskObject_IsRefused()` - _(no documentation)_
- `public void Combine_WithMaskGroup_IsRefused()` - _(no documentation)_
- `public void MirrorMake_ContentOfAMaskGroup_IsAccepted()` - _(no documentation)_
- `public void MirrorMake_MaskObject_IsRefused()` - _(no documentation)_
- `public void ReleaseMirrorThatIsTheMask_KeepsOneMaskObject()` - _(no documentation)_
- `public void ConvertToPaths_SelectedMaskGroup_ConvertsContentAndMask()` - _(no documentation)_

## MaskGeometryTests (class)

`public class MaskGeometryTests`

Source: `tests/PressToShape.Core.Tests/MaskGeometryTests.cs:10-95`

_(no documentation)_

**Members**

- `public void Contains_TypeAndInvert_LimitsContent(MaskType type, bool invert, bool insideMask, bool outsideMask)` - _(no documentation)_
- `public void Contains_OutsideContent_IsFalse()` - _(no documentation)_
- `public void Contains_HiddenMask_IsContent()` - _(no documentation)_
- `public void Covers_GroupMask_IsUnionOfVisibleParts()` - _(no documentation)_
- `public void Covers_NestedMask_IsItsVisibleArea()` - _(no documentation)_
- `public void Covers_MirrorMask_UsesReflection()` - _(no documentation)_
- `public void Covers_GeneratorMask_UsesCopies()` - _(no documentation)_

## MaskInMirrorGeneratorTests (class)

`public class MaskInMirrorGeneratorTests`

Source: `tests/PressToShape.Core.Tests/MaskInMirrorGeneratorTests.cs:12-77`

_(no documentation)_

**Members**

- `public void Mirror_ReflectsMaskGroupAsAWhole()` - _(no documentation)_
- `public void Generator_CopiesStructureAndColorsContentOnly()` - _(no documentation)_
- `public void Expand_MirrorAndGenerator_GiveNewIdsToNestedShapes()` - _(no documentation)_

## MaskModelTests (class)

`public class MaskModelTests`

Source: `tests/PressToShape.Core.Tests/MaskModelTests.cs:11-100`

_(no documentation)_

**Members**

- `public void Bounds_Clipping_IsOverlapOfContentAndMask()` - _(no documentation)_
- `public void Bounds_Inverted_IsContent(MaskType type)` - _(no documentation)_
- `public void Bounds_NoOverlap_IsMask()` - _(no documentation)_
- `public void Bounds_HiddenMask_IsContent()` - _(no documentation)_
- `public void Bounds_HiddenContent_IsLeftOut()` - _(no documentation)_
- `public void Bounds_ChildrenChanged_Follows()` - _(no documentation)_
- `public void Leaves_MaskGroup_IsOneLeaf()` - _(no documentation)_
- `public void Mask_OnMirror_Throws()` - _(no documentation)_
- `public void Document_MaskGroupWithOneChild_Throws()` - _(no documentation)_
- `public void MaskSettings_UnknownType_Throws()` - _(no documentation)_

## MaskOperationsTests (class)

`public class MaskOperationsTests`

Source: `tests/PressToShape.Core.Tests/MaskOperationsTests.cs:11-120`

_(no documentation)_

**Members**

- `public void Make_TopmostIsMaskAndGroupTakesItsPlace()` - _(no documentation)_
- `public void Make_AcrossLayers_GoesToTopmostLayer()` - _(no documentation)_
- `public void Make_OneShapeOrLocked_Fails()` - _(no documentation)_
- `public void Add_PutsShapesBelowMask()` - _(no documentation)_
- `public void Remove_Content_GoesAboveGroup()` - _(no documentation)_
- `public void Remove_LastContent_DropsGroup()` - _(no documentation)_
- `public void Remove_Mask_Fails()` - _(no documentation)_
- `public void SetSettings_ChangesType()` - _(no documentation)_
- `public void Release_GivesContentThenMask()` - _(no documentation)_

## MaskProtectionTests (class)

`public class MaskProtectionTests`

Source: `tests/PressToShape.Core.Tests/MaskProtectionTests.cs:11-78`

_(no documentation)_

**Members**

- `public void Arrange_ContentUp_StaysBelowMask(ArrangeType type)` - _(no documentation)_
- `public void Arrange_Mask_DoesNotMove(ArrangeType type)` - _(no documentation)_
- `public void MoveAbove_MaskOrAboveMask_DoesNothing()` - _(no documentation)_
- `public void Group_WithMask_Throws()` - _(no documentation)_
- `public void Ungroup_GroupThatIsTheMask_Throws()` - _(no documentation)_
- `public void IsMaskObject_OnlyTheMask()` - _(no documentation)_

## MaskTreeTests (class)

`public class MaskTreeTests`

Source: `tests/PressToShape.Core.Tests/MaskTreeTests.cs:11-99`

_(no documentation)_

**Members**

- `public void HitTest_NotEntered_HitsVisibleContentOnly()` - _(no documentation)_
- `public void HitTest_Entered_HitsClippedContentAndMaskLast()` - _(no documentation)_
- `public void RemoveShapes_Mask_LeavesContentInPlace()` - _(no documentation)_
- `public void RemoveShapes_AllContent_RemovesGroupWithMask()` - _(no documentation)_
- `public void RemoveShapes_SomeContent_KeepsMaskGroup()` - _(no documentation)_
- `public void RemoveShapes_MaskOfAnInnerMaskThatIsTheOuterMask_KeepsOuterMask()` - _(no documentation)_

## MergeVisibleTests (class)

`public class MergeVisibleTests`

Source: `tests/PressToShape.Core.Tests/MergeVisibleTests.cs:8-82`

_(no documentation)_

**Members**

- `public void MergeDown_FadedUpperLayer_MultipliesIntoItsShapesOnly()` - _(no documentation)_
- `public void MergeDown_FadedLowerLayer_FadesItsShapesAndGroupChildren()` - _(no documentation)_
- `public void MergeVisible_Runs_BecomeOneLayerEachAndKeepTheOrder()` - _(no documentation)_
- `public void MergeVisible_NoNeighbors_ReturnsTheSameDocument()` - _(no documentation)_

## MirrorCutTests (class)

`public class MirrorCutTests`

Source: `tests/PressToShape.Core.Tests/MirrorCutTests.cs:13-103`

_(no documentation)_

**Members**

- `public void Apply_DragOverTheCopy_CutsTheSourceThere()` - _(no documentation)_
- `public void Apply_TwoAxes_DragOverTheFarCopy_CutsTheSource()` - _(no documentation)_
- `public void Apply_KnifeAcrossJoinedHalves_SplitsTheSource()` - _(no documentation)_
- `public void Apply_MaskNotSelected_IsLeftAlone()` - _(no documentation)_
- `public void Apply_MaskSelected_IsCutAndStaysOneObject()` - _(no documentation)_
- `public void Apply_MaskErased_ReleasesTheContent()` - _(no documentation)_
- `public void Apply_KnifeWithGapOverTheCopy_LeavesTheGapInTheSource()` - _(no documentation)_

## ObjectNumberFieldTests (class)

`public sealed class ObjectNumberFieldTests`

Source: `tests/PressToShape.Core.Tests/ObjectNumberFieldTests.cs:9-60`

_(no documentation)_

**Members**

- `public void Number_Negative_Throws()` - _(no documentation)_
- `public void ProjectFile_NumberedShape_KeepsItsNumber()` - _(no documentation)_
- `public void ProjectFile_NegativeNumber_IsInvalid()` - _(no documentation)_
- `public void Reidentify_Group_CopiesHaveNoNumbers()` - _(no documentation)_
- `public void ObjectTypes_Group_TellsLiveFromPlain(bool live, ObjectType expected)` - _(no documentation)_

## ObjectNumberingTests (class)

`public sealed class ObjectNumberingTests`

Source: `tests/PressToShape.Core.Tests/ObjectNumberingTests.cs:9-98`

_(no documentation)_

**Members**

- `public void Apply_UnnumberedDocument_NumbersPerTypeBottomFirst()` - _(no documentation)_
- `public void Apply_NewShape_GetsHighestPlusOne()` - _(no documentation)_
- `public void Apply_ReorderedAndRebuiltShapes_KeepTheirNumbers()` - _(no documentation)_
- `public void Apply_ChangedType_GetsTheNextNumberOfTheNewType()` - _(no documentation)_
- `public void Apply_NewShapeWithATakenNumber_GetsAnotherOne()` - _(no documentation)_
- `public void Apply_NothingToNumber_ReturnsTheSameInstance()` - _(no documentation)_
- `public void Apply_ManyShapes_NumbersEachOnce()` - _(no documentation)_

## PaintTests (class)

`public class PaintTests`

Source: `tests/PressToShape.Core.Tests/PaintTests.cs:7-67`

_(no documentation)_

**Members**

- `public void Equals_SameContent_IsTrue()` - _(no documentation)_
- `public void Equals_OtherStopOrGeometry_IsFalse()` - _(no documentation)_
- `public void Stops_Unsorted_AreSorted()` - _(no documentation)_
- `public void Stops_WrongCount_Throws(int count)` - _(no documentation)_
- `public void Stops_BadPosition_Throws(double position)` - _(no documentation)_
- `public void Focal_OutsideEllipse_ThrowsAndCanBeClamped()` - _(no documentation)_

## ProjectFileContent (class)

`internal static class ProjectFileContent`

Source: `tests/PressToShape.Core.Tests/ProjectFileContent.cs:8-48`

The JSON inside a written project file, and a project file around a changed JSON.

**Members**

- `public string Json(byte[] file)` - _(no documentation)_
- `public (string Name, byte[] Content)[] Entries(byte[] file)` - _(no documentation)_
- `public byte[] Pack(string json)` - _(no documentation)_
- `public byte[] Pack(params (string Name, byte[] Content)[] entries)` - _(no documentation)_

## ProjectFileSketchTests (class)

`public class ProjectFileSketchTests`

Source: `tests/PressToShape.Core.Tests/ProjectFileSketchTests.cs:14-167`

_(no documentation)_

**Members**

- `public void Write_ThenRead_GivesTheSameSketch()` - _(no documentation)_
- `public void Write_ReadDocumentAgain_GivesTheSameBytes()` - _(no documentation)_
- `public void Write_Reference_IsKeptWithItsPicture()` - _(no documentation)_
- `public void Read_LostOrDamagedTile_OpensWithoutItAndSaysSo(bool damaged)` - _(no documentation)_
- `public void Read_TileThatUnpacksToMore_IsDamaged()` - _(no documentation)_
- `public void Read_ScaleBelowOneUnit_IsRefused()` - _(no documentation)_
- `public void Fits_SmallSketch_IsTrue()` - _(no documentation)_
- `public void TryWrite_MoreTilesThanAFileMayHold_ReturnsNull()` - _(no documentation)_

## SketchBrushTests (class)

`public class SketchBrushTests`

Source: `tests/PressToShape.Core.Tests/SketchBrushTests.cs:8-123`

_(no documentation)_

**Members**

- `public void Pencil_RepeatedOrPressedHarder_IsDarker()` - _(no documentation)_
- `public void Pencil_WithoutPressure_PaintsAsWithMediumPressure()` - _(no documentation)_
- `public void Pencil_SameStroke_GivesTheSamePixels()` - _(no documentation)_
- `public void Pencil_LeavesTheOpenedRasterAndUntouchedTiles()` - _(no documentation)_
- `public void Pencil_OutsideTheArtboard_PaintsNothingThere()` - _(no documentation)_
- `public void Eraser_OverTheLine_ClearsItAway()` - _(no documentation)_
- `public void Eraser_WhereNothingIs_ReturnsTheSameRaster()` - _(no documentation)_
- `public void Session_ReportsTouchedTilesOnce_AndShowsThemBeforeTheCommit()` - _(no documentation)_

## SketchLayerOperationTests (class)

`public class SketchLayerOperationTests`

Source: `tests/PressToShape.Core.Tests/SketchLayerOperationTests.cs:12-109`

_(no documentation)_

**Members**

- `public void Duplicate_SketchLayer_CopiesPixelsAndReference()` - _(no documentation)_
- `public void MergeDown_SketchIntoShapes_IsRefused()` - _(no documentation)_
- `public void MergeDown_TwoSketches_JoinsThePixelsAndKeepsTheOnlyReference()` - _(no documentation)_
- `public void MergeDown_TwoReferences_NeedsAChoice()` - _(no documentation)_
- `public void MergeVisible_RunsEndWhereTheTypeChanges()` - _(no documentation)_
- `public void MergeVisible_TwoRunsWithReferences_TakesTheChosenOfEach()` - _(no documentation)_

## SketchRasterTests (class)

`public class SketchRasterTests`

Source: `tests/PressToShape.Core.Tests/SketchRasterTests.cs:13-100`

_(no documentation)_

**Members**

- `public void With_OneTile_SharesTheUnchangedTiles()` - _(no documentation)_
- `public void With_NullOrBlankTile_RemovesIt()` - _(no documentation)_
- `public void Tile_CopiesItsPixels()` - _(no documentation)_
- `public void ForArtboard_LongerSide_IsAtMostMaxSidePixels(double width, double height, double expected)` - _(no documentation)_
- `public void Document_SketchLayerWithShapes_IsRejected()` - _(no documentation)_
- `public void ResizeArtboard_MovesPixelsAndReference_WithoutLoss()` - _(no documentation)_
- `public void SkiaSharp_NativeLibrary_Loads()` - _(no documentation)_

## SketchSelectionTests (class)

`public class SketchSelectionTests`

Source: `tests/PressToShape.Core.Tests/SketchSelectionTests.cs:8-151`

_(no documentation)_

**Members**

- `public void Cut_PartInside_IsTakenOutAndTheBoxFitsIt()` - _(no documentation)_
- `public void Cut_PutBack_GivesTheSamePixels()` - _(no documentation)_
- `public void Cut_NothingInside_ReturnsNullAndChangesNothing()` - _(no documentation)_
- `public void Place_MovedBetweenPixels_StaysSharp()` - _(no documentation)_
- `public void Place_ScaledAndTurned_CoversTheTurnedBox()` - _(no documentation)_
- `public void Place_PartOutsideTheArtboard_IsDropped()` - _(no documentation)_
- `public void Merge_FadedLayers_KeepTheirLook()` - _(no documentation)_
- `public void Merge_OtherOriginAndFinerPixels_KeepsThePositions()` - _(no documentation)_

## StraightLineTests (class)

`public class StraightLineTests`

Source: `tests/PressToShape.Core.Tests/StraightLineTests.cs:7-51`

_(no documentation)_

**Members**

- `public void End_NearAStep_TurnsToItAndKeepsTheLength(double degrees, double expected)` - _(no documentation)_
- `public void End_AwayFromEveryStep_IsThePointer(double degrees)` - _(no documentation)_
- `public void Points_AreEvenlySpacedAndIncludeBothEnds()` - _(no documentation)_
- `public void Points_WithoutLength_AreTheStartAndTheEnd()` - _(no documentation)_

## SvgImportMaskTests (class)

`public sealed class SvgImportMaskTests`

Source: `tests/PressToShape.Core.Tests/SvgImportMaskTests.cs:10-56`

_(no documentation)_

**Members**

- `public Task Read_ClipPath_IsAClippingMaskOnTop()` - _(no documentation)_
- `public Task Read_ClipPathOfSeveralShapes_IsOnePath()` - _(no documentation)_
- `public Task Read_Mask_IsAnOpacityMask()` - _(no documentation)_
- `public Task Read_EmptyOrMissingOrSelfReferringClip_Ends()` - _(no documentation)_

## SvgImportPaintTests (class)

`public sealed class SvgImportPaintTests`

Source: `tests/PressToShape.Core.Tests/SvgImportPaintTests.cs:8-107`

_(no documentation)_

**Members**

- `public Task Read_NoPaint_IsFilledBlackWithoutStroke()` - _(no documentation)_
- `public Task Read_StrokeSettings_AreScaledWithTheShape()` - _(no documentation)_
- `public Task Read_Dashes_BecomeOneDashAndGap(string dashes, StrokeDashType type, int notes)` - _(no documentation)_
- `public Task Read_LinearGradient_HasTheSameColorsAsTheFile(string gradient, string transform)` - _(no documentation)_
- `public Task Read_RadialGradient_FromAReference_KeepsCenterAxesAndFocus()` - _(no documentation)_
- `public Task Read_WhatAPaintCannotBe_IsNotedOrFallsBack()` - _(no documentation)_

## SvgImportRoundTripTests (class)

`public sealed class SvgImportRoundTripTests`

Source: `tests/PressToShape.Core.Tests/SvgImportRoundTripTests.cs:15-151`

_(no documentation)_

**Members**

- `public Task Shapes_KeepTypeBoxTurnAndLook()` - _(no documentation)_
- `public Task Layers_KeepNameOpacityAndGroups()` - _(no documentation)_
- `public Task Texts_KeepWordsPlaceAndStyle(TextAlignType alignment, double rotation)` - _(no documentation)_
- `public Task Pictures_KeepCropFlipAndTurn()` - _(no documentation)_
- `public Task Masks_StayMasks(MaskType type)` - _(no documentation)_

## SvgImportShapeTests (class)

`public sealed class SvgImportShapeTests`

Source: `tests/PressToShape.Core.Tests/SvgImportShapeTests.cs:9-100`

_(no documentation)_

**Members**

- `public Task Read_Rect_WithRoundCorners()` - _(no documentation)_
- `public Task Read_Rect_WithUnevenRadii_IsAPath()` - _(no documentation)_
- `public Task Read_TurnedAndScaledRect_StaysARectangle()` - _(no documentation)_
- `public Task Read_SlantedRect_LosesTheSlantAndKeepsItsSides()` - _(no documentation)_
- `public Task Read_CircleAndEllipse()` - _(no documentation)_
- `public Task Read_LinePolylinePolygon_ArePaths()` - _(no documentation)_
- `public Task Read_SlantedPath_KeepsItsExactOutline()` - _(no documentation)_
- `public Task Read_UseAndSymbolAndNestedSvg_PlaceTheirContent()` - _(no documentation)_
- `public Task Read_NothingToDraw_IsDroppedWithoutANote()` - _(no documentation)_

## SvgImportTests (class)

`public sealed class SvgImportTests`

Source: `tests/PressToShape.Core.Tests/SvgImportTests.cs:12-169`

_(no documentation)_

**Members**

- `public Task Read_PageSize_ComesFromSizeOrViewBox(string size, double width, double height)` - _(no documentation)_
- `public Task Read_ViewBox_ScalesTheContent()` - _(no documentation)_
- `public Task ToDocument_WithoutAPage_FitsTheContent()` - _(no documentation)_
- `public Task Read_InkscapeLayersAndLooseShapes_KeepTheirOrder()` - _(no documentation)_
- `public Task Read_GroupsAndHidden_AreKept()` - _(no documentation)_
- `public Task Read_Compressed_IsTheSameAsPlain()` - _(no documentation)_
- `public Task Read_Unreadable_GivesAnError(string text, SvgImportError error)` - _(no documentation)_
- `public Task Read_EntityBombOrExternalEntity_LoadsNothing()` - _(no documentation)_
- `public Task Read_DeepNesting_GivesAnError()` - _(no documentation)_
- `public Task Read_TooMany_GivesAnError()` - _(no documentation)_
- `public Task Read_UseThatHoldsItself_Ends()` - _(no documentation)_
- `public Task Read_UsesThatMultiplyEachOther_GiveAnError()` - _(no documentation)_
- `public Task Read_WhatCannotBeShown_IsNoted()` - _(no documentation)_

## SvgImportTextImageTests (class)

`public sealed class SvgImportTextImageTests`

Source: `tests/PressToShape.Core.Tests/SvgImportTextImageTests.cs:9-74`

_(no documentation)_

**Members**

- `public Task Read_Text_KeepsBaselineAndAnchor(string anchor, double x)` - _(no documentation)_
- `public Task Read_TextLines_BecomeLineBreaksWithTheirSpacing()` - _(no documentation)_
- `public Task Read_MixedStyles_BecomeTheFirstStyleWithANote()` - _(no documentation)_
- `public Task Read_EmbeddedPicture_KeepsItsProportionsInTheBox()` - _(no documentation)_
- `public Task Read_MirroredPicture_IsFlipped()` - _(no documentation)_
- `public Task Read_LinkedAndBrokenPictures_AreLeftOutAndNamed()` - _(no documentation)_

## SvgReads (class)

`internal static class SvgReads`

Source: `tests/PressToShape.Core.Tests/SvgReads.cs:13-45`

_(no documentation)_

**Members**

- `public string Png` - _(no documentation)_
- `public SvgImportOptions Options()` - _(no documentation)_
- `public Task<SvgImportResult> Read(string svg)` - _(no documentation)_
- `public Task<SvgImportResult> Body(string body, string size = "width='100' height='100'")` - _(no documentation)_
- `public Task<T> Single<T>(string body)` - _(no documentation)_
- `public int Count(this SvgImportResult result, SvgNoteType type)` - _(no documentation)_
- `public void Near(double expected, double actual)` - _(no documentation)_
- `public void Box(Shape shape, double x, double y, double width, double height)` - _(no documentation)_

## SvgSketchTests (class)

`public class SvgSketchTests`

Source: `tests/PressToShape.Core.Tests/SvgSketchTests.cs:16-73`

_(no documentation)_

**Members**

- `public void ToUtf8_Default_LeavesSketchLayersOut()` - _(no documentation)_
- `public void ToUtf8_WithSketches_WritesAPictureInItsPlaceWithoutTheReference()` - _(no documentation)_
- `public void ToUtf8_HiddenOrEmptySketch_WritesNoPicture()` - _(no documentation)_

## SvgStyleTests (class)

`public sealed class SvgStyleTests`

Source: `tests/PressToShape.Core.Tests/SvgStyleTests.cs:7-54`

_(no documentation)_

**Members**

- `public void Declared_Weight_DecidesWhatHolds(string element, string expected)` - _(no documentation)_
- `public void Declared_TypeRuleAndList_Apply()` - _(no documentation)_
- `public void Declared_Important_BeatsTheStyleAttribute()` - _(no documentation)_
- `public void Add_WhatIsNotUnderstood_IsCountedAndSkipped()` - _(no documentation)_
- `public void Child_TakesOverInheritedPropertiesOnly()` - _(no documentation)_

## SvgValueTests (class)

`public sealed class SvgValueTests`

Source: `tests/PressToShape.Core.Tests/SvgValueTests.cs:8-111`

_(no documentation)_

**Members**

- `public void PathData_LinesRelativeAndAbsolute_GiveTheirPoints()` - _(no documentation)_
- `public void PathData_ClosedWithACurveBackToTheStart_HasNoDoubleNode()` - _(no documentation)_
- `public void PathData_Quadratics_BecomeCubics()` - _(no documentation)_
- `public void PathData_ArcWithJoinedFlags_EndsAtItsTarget()` - _(no documentation)_
- `public void PathData_SubPathsAndACommandAfterClose_AreSeparateOutlines()` - _(no documentation)_
- `public void PathData_BadData_KeepsWhatWasGood(string data, int outlines)` - _(no documentation)_
- `public void Transform_List_AppliesTheLastFirst()` - _(no documentation)_
- `public void Transform_SkewAndMirror_AreRecognized()` - _(no documentation)_
- `public void Color_EveryForm_IsRead(string text, byte r, byte g, byte b, byte a)` - _(no documentation)_
- `public void Color_Unknown_IsNone(string text)` - _(no documentation)_
- `public void Length_Units_AreAt96PerInch(string text, double expected)` - _(no documentation)_
