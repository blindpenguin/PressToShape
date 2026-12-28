# PressToShape.App.Tests

Project: PressToShape.App.Tests

## AboutViewModelTests (class)

`public class AboutViewModelTests`

Source: `tests/PressToShape.App.Tests/AboutViewModelTests.cs:7-31`

_(no documentation)_

**Members**

- `public void Version_WithATag_ShowsTheTag()` - _(no documentation)_
- `public void Links_EachOpensItsFixedAddress()` - _(no documentation)_

## AboutWindowTests (class)

`public class AboutWindowTests`

Source: `tests/PressToShape.App.Tests/AboutWindowTests.cs:14-51`

_(no documentation)_

**Members**

- `public void Window_Shown_HasTheIconAndThreeLinks()` - _(no documentation)_
- `public void Escape_ClosesTheWindow()` - _(no documentation)_

## ActionsPanelViewModelTests (class)

`public class ActionsPanelViewModelTests`

Source: `tests/PressToShape.App.Tests/ActionsPanelViewModelTests.cs:13-150`

_(no documentation)_

**Members**

- `public void Tabs_AreTheSixTabsInOrder()` - _(no documentation)_
- `public void Tab_HasTheHeadingsAndCommandsInOrder(int tab, string expected)` - _(no documentation)_
- `public void Buttons_RunTheCommandsTheyAreNamedAfter()` - _(no documentation)_
- `public void Toggle_OpensAndCloses()` - _(no documentation)_
- `public void Reopening_ShowsTheTabThatWasUsedLast()` - _(no documentation)_
- `public void RunningACommand_ClosesThePanel()` - _(no documentation)_
- `public void ChoosingALanguage_SwitchesAndMarksIt_AndTranslatesTheTexts()` - _(no documentation)_
- `public void GeneratorBar_ShowsItsSwitch_AndChangesIt()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## ActionsPanelViewTests (class)

`public class ActionsPanelViewTests`

Source: `tests/PressToShape.App.Tests/ActionsPanelViewTests.cs:19-105`

_(no documentation)_

**Members**

- `public void EveryTab_FitsTheTabletWithoutScrolling_WithLargeTargetsAndWholeTexts(string language)` - _(no documentation)_
- `public void ALowWindow_ScrollsTheContent_KeepsTheTabs_AndStartsAtTheTopAgain()` - _(no documentation)_

## ActionsTabViewModelTests (class)

`public class ActionsTabViewModelTests`

Source: `tests/PressToShape.App.Tests/ActionsTabViewModelTests.cs:10-98`

_(no documentation)_

**Members**

- `public void Command_WhenRun_ClosesBeforeItRunsTheItem()` - _(no documentation)_
- `public void Command_WhenTheItemCannotRun_CannotRun()` - _(no documentation)_
- `public void Command_WhenAvailabilityChanges_RaisesCanExecuteChanged()` - _(no documentation)_
- `public void IsChecked_WhenTheItemIsRefreshed_Follows()` - _(no documentation)_
- `public void Texts_WhenTheLanguageChanges_AreTranslatedWithoutMnemonics()` - _(no documentation)_
- `public void AccessibleName_WhenTheTabHasTheLabelTwice_StartsWithTheHeading()` - _(no documentation)_

## AlignPreferencesTests (class)

`public sealed class AlignPreferencesTests`

Source: `tests/PressToShape.App.Tests/AlignPreferencesTests.cs:8-151`

_(no documentation)_

**Members**

- `public void Constructor_EmptyStore_UsesTheSelection()` - _(no documentation)_
- `public void Target_SetToArtboard_IsRestoredByANewInstance()` - _(no documentation)_
- `public void Target_SetBackToSelection_IsRestoredByANewInstance()` - _(no documentation)_
- `public void Constructor_DamagedOrUnknownValue_UsesTheSelectionAndLeavesTheFileAlone(string stored)` - _(no documentation)_
- `public void Target_UndefinedValue_IsIgnored()` - _(no documentation)_
- `public void Changed_RaisedOnlyOnARealChange()` - _(no documentation)_
- `public void Target_Changed_KeepsTheOtherSettingsEntries()` - _(no documentation)_
- `public void InMemory_Changed_DoesNotTouchAnyStore()` - _(no documentation)_
- `public void EditorState_WithoutPreferences_HasItsOwnInMemoryTarget()` - _(no documentation)_
- `public void EditorState_WithPreferences_UsesThem()` - _(no documentation)_
- `public void Target_EveryValue_IsStoredAsItsTextAndRestored(int value, string text)` - _(no documentation)_

## AppArchitectureTests (class)

`public class AppArchitectureTests`

Source: `tests/PressToShape.App.Tests/AppArchitectureTests.cs:10-60`

_(no documentation)_

**Members**

- `public void App_DoesNotReference_PlatformHeads(string head)` - _(no documentation)_
- `public void OnlyEditorState_AssignsTheDocument()` - _(no documentation)_
- `public void DocumentAssignmentPattern_FlagsAssignmentsOnly(string line, bool expected)` - _(no documentation)_

## AppLayoutTests (class)

`public class AppLayoutTests`

Source: `tests/PressToShape.App.Tests/AppLayoutTests.cs:17-144`

_(no documentation)_

**Members**

- `public void AnApplicationWithAWindow_GetsTheDesktopLayout()` - _(no documentation)_
- `public void WithoutALifetime_NothingHappens()` - _(no documentation)_
- `public void TheTabletFactory_BuildsTheTabletLayout_OnlyWhenCalled()` - _(no documentation)_
- `public void EveryCallOfTheFactory_GivesAnIndependentLayout()` - _(no documentation)_
- `public void LeavingTheTabletLayout_CallsTheExitThatTheHeadSetLate()` - _(no documentation)_
- `public void LeavingBeforeTheHeadSetTheExit_DoesNotCrash()` - _(no documentation)_
- `public void TheTabletLayout_ShowsItsDialogsInsideTheLayout_NotInAWindow()` - _(no documentation)_
- `public void TheTabletLayout_UsesTheGivenSettings_ForTheLanguageAndNotTheRealFile()` - _(no documentation)_
- `public void NullArguments_Throw()` - _(no documentation)_

## AppVersionTests (class)

`public class AppVersionTests`

Source: `tests/PressToShape.App.Tests/AppVersionTests.cs:6-36`

_(no documentation)_

**Members**

- `public void Text_WithANightlyTag_IsTheTag()` - _(no documentation)_
- `public void Text_WithoutATag_IsDevelopmentBuild(string? tag)` - _(no documentation)_
- `public void Text_LocalBuild_NamesTheCommit()` - _(no documentation)_
- `public void CommitOf_InformationalVersion_IsTheShortCommit(string? version, string? expected)` - _(no documentation)_
- `public void ReportText_NamesTheBuild(string? tag, string? commit, string expected)` - _(no documentation)_

## AppearanceEditorTests (class)

`public class AppearanceEditorTests`

Source: `tests/PressToShape.App.Tests/AppearanceEditorTests.cs:12-156`

_(no documentation)_

**Members**

- `public AppearanceEditorTests()` - _(no documentation)_
- `public void Paste_SeveralShapes_GivesThemAllValuesInOneStep()` - _(no documentation)_
- `public void Paste_ShapesHaveItAlready_RecordsNoStep()` - _(no documentation)_
- `public void CanCopy_SeveralShapesOrAContainer_IsFalse()` - _(no documentation)_
- `public void Copy_LiveGroup_TakesItsOwnAppearance()` - _(no documentation)_
- `public void Paste_GroupGeneratorAndMirror_ReachTheShapesInside()` - _(no documentation)_
- `public void Paste_HiddenOrLockedShapesInAGroup_StayAsTheyAre()` - _(no documentation)_
- `public void CanPaste_NothingCopiedOrNothingSelected_IsFalse()` - _(no documentation)_
- `public void Copy_Shape_LeavesTheDocumentAndTheObjectClipboardAlone()` - _(no documentation)_

## AppearanceWidthTests (class)

`public class AppearanceWidthTests`

Source: `tests/PressToShape.App.Tests/AppearanceWidthTests.cs:8-58`

_(no documentation)_

**Members**

- `public void Paste_FromAPathWithPoints_PutsThemAtTheSameShares()` - _(no documentation)_
- `public void Paste_FromAPathWithPoints_ConvertsARectangle()` - _(no documentation)_
- `public void Paste_FromAnEvenPath_RemovesThePoints()` - _(no documentation)_
- `public void Paste_FromARectangle_LeavesThePoints()` - _(no documentation)_

## AutosaveControllerTests (class)

`public class AutosaveControllerTests`

Source: `tests/PressToShape.App.Tests/AutosaveControllerTests.cs:13-182`

_(no documentation)_

**Members**

- `public AutosaveControllerTests()` - _(no documentation)_
- `public Task Tick_UnsavedChange_WritesAfterTheQuietTime()` - _(no documentation)_
- `public Task Tick_NothingUnsaved_WritesNothing()` - _(no documentation)_
- `public Task Tick_WritingChangesNothingInTheEditor()` - _(no documentation)_
- `public Task Tick_NewTextInAnUntouchedDrawing_IsProtected()` - _(no documentation)_
- `public Task Session_Saved_RemovesTheCopyAtOnce()` - _(no documentation)_
- `public Task Preference_TurnedOffAndOn_RemovesAndWritesAgain()` - _(no documentation)_
- `public Task Tick_WriteFails_ReportsOnceAndRetries()` - _(no documentation)_
- `public Task Tick_WriteFailsDuringADrag_ReportsAfterIt()` - _(no documentation)_
- `public void FlushNow_UnsavedChange_WritesBeforeReturning()` - _(no documentation)_
- `public Task Stop_RemovesTheCopyAndWritesNoMore()` - _(no documentation)_
- `public Task Dispose_UnsavedWork_KeepsTheCopy()` - _(no documentation)_

## AutosavePreferencesTests (class)

`public class AutosavePreferencesTests`

Source: `tests/PressToShape.App.Tests/AutosavePreferencesTests.cs:7-36`

_(no documentation)_

**Members**

- `public void Enabled_StoredValue_IsReadTolerantly(string? stored, bool expected)` - _(no documentation)_
- `public void Enabled_Changed_IsSavedAndAnnouncedOnce()` - _(no documentation)_

## AutosaveScheduleTests (class)

`public class AutosaveScheduleTests`

Source: `tests/PressToShape.App.Tests/AutosaveScheduleTests.cs:7-46`

_(no documentation)_

**Members**

- `public void IsDue_NoChange_IsFalse()` - _(no documentation)_
- `public void IsDue_TenQuietSeconds_IsTrue()` - _(no documentation)_
- `public void IsDue_ChangesKeepComing_IsTrueAfterThirtySeconds()` - _(no documentation)_
- `public void Reset_AfterAChange_IsNotDue()` - _(no documentation)_

## AvaloniaFileDialogsTests (class)

`public class AvaloniaFileDialogsTests`

Source: `tests/PressToShape.App.Tests/AvaloniaFileDialogsTests.cs:9-103`

_(no documentation)_

**Members**

- `public void BuildPaletteSaveOptions_SuggestsAnEndingOnlyWithoutPaths(bool hasPaths, string expected)` - _(no documentation)_
- `public void FormatOf_FileType_GivesItsFormat(string pattern, PaletteFormat? expected)` - _(no documentation)_
- `public void ChooseReference_WithALocalPath_ReturnsThePathAndDoesNotRegister()` - _(no documentation)_
- `public void ChooseReference_WithoutAPath_RegistersAndReturnsTheReference()` - _(no documentation)_
- `public void ChooseReference_WithoutAPathAndWithoutRegistry_ReturnsNull()` - _(no documentation)_
- `public void BuildSaveOptions_SuggestedNameWithTheEnding_PassesNoDefaultExtension(string suggested, string extension)` - _(no documentation)_
- `public void BuildSaveOptions_SuggestedNameWithoutTheEnding_KeepsTheDefaultExtension(string suggested, string extension)` - _(no documentation)_
- `public void BuildSaveOptions_SetsTitleOverwritePromptAndTheFileType()` - _(no documentation)_
- `public void Constructor_NullOwnerOrLocalizer_Throws()` - _(no documentation)_

## AvaloniaTextMeasurerTests (class)

`public class AvaloniaTextMeasurerTests`

Source: `tests/PressToShape.App.Tests/AvaloniaTextMeasurerTests.cs:9-169`

_(no documentation)_

**Members**

- `public void Layout_EmptyText_HasNoLines()` - _(no documentation)_
- `public void Layout_PointText_OneLineWithPositiveSize()` - _(no documentation)_
- `public void Layout_Newline_GivesTwoLinesWithGrowingBaselines()` - _(no documentation)_
- `public void Layout_PointText_DoesNotWrap()` - _(no documentation)_
- `public void Layout_AreaTextNarrowBox_WrapsAtWordBoundaries()` - _(no documentation)_
- `public void Layout_Bold_IsNotNarrowerThanRegular()` - _(no documentation)_
- `public void Layout_LetterSpacing_MakesTheTextWider()` - _(no documentation)_
- `public void Layout_LineSpacing_ScalesTheLineHeight()` - _(no documentation)_
- `public void Layout_BiggerFont_IsBiggerInBothDirections()` - _(no documentation)_
- `public void Layout_AreaTextAlignment_ShiftsAShortLineIntoTheBox(TextAlignType alignment)` - _(no documentation)_
- `public void Layout_PointTextCenter_ShiftsTheShorterLineByHalfTheDifference()` - _(no documentation)_
- `public void Layout_FontNotInstalled_DoesNotThrowAndStillMeasures()` - _(no documentation)_
- `public void FamilyFor_DefaultFontNameWithTheBundledFont_IsTheBundledFont(string name)` - _(no documentation)_
- `public void FamilyFor_DefaultFontNameWithoutTheBundledFont_KeepsTheName()` - _(no documentation)_
- `public void FamilyFor_OtherName_KeepsTheName()` - _(no documentation)_
- `public void FamilyFor_InTheTestApplication_DoesNotThrow()` - _(no documentation)_

## BackRequestGuardTests (class)

`public class BackRequestGuardTests`

Source: `tests/PressToShape.App.Tests/BackRequestGuardTests.cs:6-53`

_(no documentation)_

**Members**

- `public void ConsumeIfSamePress_WithoutAClose_IsFalse()` - _(no documentation)_
- `public void ConsumeIfSamePress_RightAfterAClose_IsTrueOnce()` - _(no documentation)_
- `public void ConsumeIfSamePress_AtTheEndOfTheWindow_IsTrue()` - _(no documentation)_
- `public void ConsumeIfSamePress_AfterTheWindow_IsFalse()` - _(no documentation)_
- `public void NoteClosed_Again_StartsANewWindow()` - _(no documentation)_

## BrushPreferencesTests (class)

`public sealed class BrushPreferencesTests`

Source: `tests/PressToShape.App.Tests/BrushPreferencesTests.cs:8-77`

_(no documentation)_

**Members**

- `public void Constructor_NoSettings_GivesTheDefaults()` - _(no documentation)_
- `public void Set_Values_AreReadAgain()` - _(no documentation)_
- `public void Set_OutOfRange_IsBroughtIntoTheRange()` - _(no documentation)_
- `public void Constructor_DamagedValues_GivesTheDefaults()` - _(no documentation)_
- `public void Step_GrowsWithTheWidth(double width, bool wider, double expected)` - _(no documentation)_

## BrushTargetTests (class)

`public sealed class BrushTargetTests`

Source: `tests/PressToShape.App.Tests/BrushTargetTests.cs:11-90`

_(no documentation)_

**Members**

- `public void Target_WithNothingSelected_IsTheLineOfTheLastStroke()` - _(no documentation)_
- `public void Target_WithASelectedLine_IsThatLine_AndTheLastOneIsForgotten()` - _(no documentation)_
- `public void Target_SwitchedOff_IsNone()` - _(no documentation)_
- `public void Target_AfterChoosingAToolAndBack_IsKept(string tool)` - _(no documentation)_
- `public void Target_DeletedOrDocumentReplaced_IsForgotten()` - _(no documentation)_
- `public void Target_Locked_IsNone()` - _(no documentation)_

## CameraTests (class)

`public class CameraTests`

Source: `tests/PressToShape.App.Tests/CameraTests.cs:12-61`

_(no documentation)_

**Members**

- `public void Actions_OfferThePhoto_OnlyWithACamera(bool available)` - _(no documentation)_
- `public Task TakePhoto_AddsItToTheDrawing_AndCancelChangesNothing()` - _(no documentation)_

## CanvasAreaViewBrushTests (class)

`public sealed class CanvasAreaViewBrushTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewBrushTests.cs:18-127`

_(no documentation)_

**Members**

- `public void Drag_PreviewAndRingReachTheControlAndRender()` - _(no documentation)_
- `public void Drag_KnifeWithAGap_DrawsTheStrip()` - _(no documentation)_
- `public void Drag_TwoQuickDabs_AreTwoStrokes()` - _(no documentation)_
- `public void Render_LongStroke_KeepsTheGeometryOfFinishedPieces()` - _(no documentation)_

## CanvasAreaViewGuideTests (class)

`public sealed class CanvasAreaViewGuideTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewGuideTests.cs:17-176`

_(no documentation)_

**Members**

- `public void DragFromTheHorizontalRuler_IntoTheCanvas_MakesAHorizontalGuide()` - _(no documentation)_
- `public void DragFromTheVerticalRuler_MakesAVerticalGuide()` - _(no documentation)_
- `public void ReleaseOverTheRuler_MakesNoGuide()` - _(no documentation)_
- `public void TheGuideReachesTheControl_AndStaysAfterThePointerLeaves()` - _(no documentation)_
- `public void Escape_DuringTheDrag_CancelsIt()` - _(no documentation)_
- `public void ARightClickOnTheRuler_DoesNothing()` - _(no documentation)_
- `public void WithTheRulersOff_ThereIsNothingToDragFrom()` - _(no documentation)_
- `public void ADragOnTheCanvas_MovesAnExistingGuide_AndTheDeleteKeyRemovesTheSelectedOne()` - _(no documentation)_

## CanvasAreaViewModelBrushTests (class)

`public sealed class CanvasAreaViewModelBrushTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelBrushTests.cs:11-100`

_(no documentation)_

**Members**

- `public void PointerHover_WideBrush_ShowsARingInsteadOfThePointer()` - _(no documentation)_
- `public void PointerHover_ThinLine_ShowsTheCrosshair()` - _(no documentation)_
- `public void PointerLeft_HidesTheRing()` - _(no documentation)_
- `public void TouchDrag_ShowsTheStrokeButNoRing()` - _(no documentation)_
- `public void BrushMoved_WhileDrawing_RaisesOnlyThePositionTheRingAndTheStroke()` - _(no documentation)_
- `public void BrushEnds_WithALine_MarksBothEndsAndTheOneNearThePointer()` - _(no documentation)_

## CanvasAreaViewModelDoubleTapTests (class)

`public class CanvasAreaViewModelDoubleTapTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelDoubleTapTests.cs:11-181`

_(no documentation)_

**Members**

- `public void DoubleTap_OnAGroup_EntersItAndSelectsTheChildUnderTheFinger()` - _(no documentation)_
- `public void SingleTap_OnAGroup_OnlySelectsIt()` - _(no documentation)_
- `public void TwoTaps_TooFarApartInTime_DoNotEnter()` - _(no documentation)_
- `public void TwoTaps_OnDifferentSpots_DoNotEnter()` - _(no documentation)_
- `public void DoubleTap_OnEmptySpaceInsideAnEnteredGroup_LeavesIt()` - _(no documentation)_
- `public void TapBesideTheEnteredGroup_LeavesItWithoutADoubleTap()` - _(no documentation)_
- `public void TapThenADragOfTheSameShape_StillDragsAndIsNoDoubleTap()` - _(no documentation)_
- `public void DoubleTap_WithAnotherTool_DoesNothing()` - _(no documentation)_
- `public void TwoFingerGesture_BetweenTaps_BreaksTheDoubleTap()` - _(no documentation)_
- `public void DoubleClick_WithAnotherToolByTouch_PressesAsATouch()` - _(no documentation)_
- `public void DoubleClick_WithAnotherToolByPen_PressesAsAPen()` - _(no documentation)_
- `public void DoubleClick_WithAnotherToolByMouse_PressesAsAMouse()` - _(no documentation)_

## CanvasAreaViewModelGridTests (class)

`public sealed class CanvasAreaViewModelGridTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelGridTests.cs:9-109`

_(no documentation)_

**Members**

- `public void Properties_Default_AreGridOffSpacingTenRulersOn()` - _(no documentation)_
- `public void Properties_FollowThePreferences_AndRaiseTheChange()` - _(no documentation)_
- `public void SnapGuidesOnScreen_ConvertsToScreenPixels_AtFullZoom()` - _(no documentation)_
- `public void SnapGuidesOnScreen_FollowTheZoom(double zoom)` - _(no documentation)_
- `public void SnapGuidesOnScreen_FollowThePan()` - _(no documentation)_
- `public void SnapGuidesOnScreen_ChangeRaisesTheProperty_AndClearingEmptiesIt()` - _(no documentation)_

## CanvasAreaViewModelGuideTests (class)

`public sealed class CanvasAreaViewModelGuideTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelGuideTests.cs:10-278`

_(no documentation)_

**Members**

- `public void Defaults_SmartGuidesOffShowGuidesOn_NothingDrawn()` - _(no documentation)_
- `public void ScreenGuides_ConvertWithZoomAndOrigin_AndCarrySelectedAndActive(double zoom)` - _(no documentation)_
- `public void ScreenGuides_Hidden_WhenShowGuidesIsOff()` - _(no documentation)_
- `public void ScreenGuides_AndMarkers_RaiseWhenTheirSourcesChange()` - _(no documentation)_
- `public void SmartGuidesSetting_IsForwarded()` - _(no documentation)_
- `public void ScreenMarkers_ConvertLinesAndPoints()` - _(no documentation)_
- `public void ScreenMarkers_TextUsesTheNumberFormatOfTheLanguage(string language, double value, string expected)` - _(no documentation)_
- `public void RulerDrag_FromBeginToRelease_MakesAGuide()` - _(no documentation)_
- `public void RulerDrag_VerticalUsesTheX()` - _(no documentation)_
- `public void RulerDrag_ReleasedOnARulerOrOutside_MakesNoGuide(double x, double y)` - _(no documentation)_
- `public void RulerDrag_Canceled_MakesNoGuide()` - _(no documentation)_
- `public void GuidePointerMethods_WithoutADrag_DoNothing()` - _(no documentation)_
- `public void Escape_DuringAGuideDrag_RestoresTheGuide()` - _(no documentation)_
- `public void MovingAGuideWithThePointer_AndDroppingItOnTheRuler_DeletesIt()` - _(no documentation)_
- `public void Cursor_OverAGuide_ShowsAResizeCursorForItsDirection_AndWhileMovingIt()` - _(no documentation)_
- `public void Cursor_HandToolOrHiddenGuides_ShowNoGuideCursor()` - _(no documentation)_
- `public void DeleteSelection_DeletesASelectedGuide()` - _(no documentation)_

## CanvasAreaViewModelLongPressTests (class)

`public class CanvasAreaViewModelLongPressTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelLongPressTests.cs:12-272`

_(no documentation)_

**Members**

- `public void Tick_FingerHeldStill_OpensTheRingAtThePressAfterTheDelay()` - _(no documentation)_
- `public void Tick_BeforeTheDelay_DoesNothing()` - _(no documentation)_
- `public void Tick_FingerMovedPastTheSlop_DoesNotOpen()` - _(no documentation)_
- `public void Tick_FingerReleasedBeforeTheDelay_DoesNotOpen()` - _(no documentation)_
- `public void Tick_FingerTwitchedWithinTheSlop_UndoesTheMoveItStarted()` - _(no documentation)_
- `public void Release_AfterTheLongPress_KeepsTheRingOpenAndIsNoTap()` - _(no documentation)_
- `public void Tick_SecondFingerArrives_CancelsTheLongPress()` - _(no documentation)_
- `public void Tick_WithAnotherTool_DoesNotWatch()` - _(no documentation)_
- `public void Tick_Mouse_NeverLongPresses()` - _(no documentation)_
- `public void Tick_Pen_LongPressesLikeAFinger()` - _(no documentation)_
- `public void Tick_PenMovedPastTheSlop_DoesNotOpen()` - _(no documentation)_
- `public void Tick_NothingWatched_DoesNothing()` - _(no documentation)_
- `public void Tick_OnEmptyCanvas_OpensTheEmptyCanvasRing()` - _(no documentation)_
- `public void Cancel_PenPressThenCaptureLost_StopsTheWatchAndTheRingStaysClosed()` - _(no documentation)_
- `public void Tick_PenPressWithoutCancel_StillOpensTheRing()` - _(no documentation)_
- `public void Tick_EyedropperHeld_TakesTheWholeGradient_WithoutARing()` - _(no documentation)_

## CanvasAreaViewModelNodeTests (class)

`public class CanvasAreaViewModelNodeTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelNodeTests.cs:12-322`

_(no documentation)_

**Members**

- `public void DoubleClick_OnACornerNodeWithTheNodeTool_MakesItSmooth()` - _(no documentation)_
- `public void DoubleClick_AgainOnTheNode_MakesItACorner()` - _(no documentation)_
- `public void DoubleClick_OnASymmetricNode_MakesItACorner()` - _(no documentation)_
- `public void DoubleClick_AwayFromAnyNode_ChangesNothing()` - _(no documentation)_
- `public void DoubleClick_WithDirectSelect_IsAPlainPressAndDoesNotConvert()` - _(no documentation)_
- `public void DoubleClick_OnACornerOfARectangle_ConvertsItAndMakesTheNodeSmooth()` - _(no documentation)_
- `public void DoubleTap_OnANodeWithTheNodeTool_ChangesItsType()` - _(no documentation)_
- `public void Delete_WithSelectedNodes_RemovesTheNodesAsOneStep()` - _(no documentation)_
- `public void Delete_AllNodes_DeletesTheShape()` - _(no documentation)_
- `public void Delete_WithoutSelectedNodes_DeletesTheShapeAsBefore()` - _(no documentation)_
- `public void Delete_WithTheSelectTool_StillDeletesTheShape()` - _(no documentation)_
- `public void ArrowKeys_WithSelectedNodes_MoveTheNodesNotTheShape()` - _(no documentation)_
- `public void ArrowKeys_Left_And_Up_MoveTheOtherWay()` - _(no documentation)_
- `public void ArrowKeys_Repeated_AreOneStep()` - _(no documentation)_
- `public void ArrowKeys_WithoutSelectedNodes_MoveTheShapeAsBefore()` - _(no documentation)_
- `public void ArrowKeys_WithTheSelectTool_MoveTheShapeEvenIfNodesWereSelected()` - _(no documentation)_
- `public void Cursor_OverANodeWithANodeTool_IsTheOpenHand()` - _(no documentation)_
- `public void Cursor_AwayFromEverything_IsTheArrow()` - _(no documentation)_
- `public void Cursor_OverASegmentIsAGrabTargetForTheNodeToolButNotForDirectSelect()` - _(no documentation)_
- `public void Cursor_WhileDraggingANode_IsTheClosedHand_AndTheOpenHandAfterwards()` - _(no documentation)_
- `public void Cursor_ForOtherTools_IsUnchanged()` - _(no documentation)_
- `public void Cursor_WhenThePointerLeaves_IsTheArrowAgain()` - _(no documentation)_

## CanvasAreaViewModelPenOnlyTests (class)

`public class CanvasAreaViewModelPenOnlyTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelPenOnlyTests.cs:11-206`

_(no documentation)_

**Members**

- `public void Drag_WithOneFinger_ChangesNothing(string tool)` - _(no documentation)_
- `public void Tap_WithASelectionTool_SelectsWithoutMoving(string tool)` - _(no documentation)_
- `public void Tap_Twice_WithTheNodeTool_DoesNotChangeTheShape()` - _(no documentation)_
- `public void Drag_WithTheHandTool_MovesTheView()` - _(no documentation)_
- `public void Tap_WithTheZoomTool_Zooms()` - _(no documentation)_
- `public void TwoFingers_MoveTheViewAndChangeNothing()` - _(no documentation)_
- `public void Tap_WithAClaimingPanel_DismissesIt_ADragDoesNot()` - _(no documentation)_
- `public void Pen_WithTheSwitchOn_Draws()` - _(no documentation)_
- `public void Finger_WithTheSwitchOff_DrawsAsBefore()` - _(no documentation)_
- `public void PointerPressed_FirstPen_AsksAndDrawsNothing()` - _(no documentation)_

## CanvasAreaViewModelPenTests (class)

`public class CanvasAreaViewModelPenTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelPenTests.cs:9-264`

_(no documentation)_

**Members**

- `public void Press_OnTheSquareOfTheFirstPoint_ClosesThePath(bool tablet, double offset, bool closes)` - _(no documentation)_
- `public void Enter_WhileThePenDraws_FinishesThePath()` - _(no documentation)_
- `public void Enter_WithoutADrawing_IsNotHandledAndKeepsTheSelection()` - _(no documentation)_
- `public void Escape_WhileThePenDraws_DropsThePathAndKeepsTheSelection()` - _(no documentation)_
- `public void Escape_WithoutADrawing_StillClearsTheSelection()` - _(no documentation)_
- `public void Hover_WithThePenAndANode_ShowsThePreviewSegment()` - _(no documentation)_
- `public void Hover_WithAnotherTool_DoesNotTouchThePen()` - _(no documentation)_
- `public void Hover_ThePenWithoutNodes_ShowsNothing()` - _(no documentation)_
- `public void Release_AfterAClick_ShowsThePreviewAtTheReleasePosition()` - _(no documentation)_
- `public void Drag_WithCapture_PullsOutTheHandles()` - _(no documentation)_
- `public void CursorType_ForThePen_IsTheCrosshair()` - _(no documentation)_
- `public void PenOverlay_WithoutADrawing_IsNull()` - _(no documentation)_
- `public void PenOverlay_AfterClicks_ListsTheNodesInScreenPixels()` - _(no documentation)_
- `public void PenOverlay_AfterZoomingIn_FollowsTheZoomAndTheOrigin()` - _(no documentation)_
- `public void PenOverlay_SmoothNode_CarriesItsHandlesInScreenPixels()` - _(no documentation)_
- `public void PenOverlay_HoveringTheFirstNodeOfThree_HighlightsIt()` - _(no documentation)_
- `public void PenOverlay_AndHiddenShapeId_RaisePropertyChanged()` - _(no documentation)_
- `public void ContinuingAPath_HidesItInTheCanvas()` - _(no documentation)_

## CanvasAreaViewModelPressGuardTests (class)

`public class CanvasAreaViewModelPressGuardTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelPressGuardTests.cs:9-156`

_(no documentation)_

**Members**

- `public void PointerPressed_Claimed_DismissesAtOnceAndDrawsNothing(bool pen)` - _(no documentation)_
- `public void PointerPressed_AfterAClaimedPress_Draws()` - _(no documentation)_
- `public void Cancel_AClaimedPress_TheNextPressDraws()` - _(no documentation)_
- `public void Touch_Claimed_DismissesWhenTheFingerLiftsAndDrawsNothing()` - _(no documentation)_
- `public void Touch_ASecondFinger_DoesNotDismissAndDrawsNothing()` - _(no documentation)_
- `public void Touch_CancelledBySystem_DoesNotDismiss_AndTheNextTouchIsClaimedAgain()` - _(no documentation)_
- `public void PointerPressed_Claimed_LeavesAPenPathInProgress()` - _(no documentation)_
- `public void ClaimsPress_DuringAColorPick_IsFalse()` - _(no documentation)_

## CanvasAreaViewModelRadiusTests (class)

`public class CanvasAreaViewModelRadiusTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelRadiusTests.cs:10-60`

_(no documentation)_

**Members**

- `public void Escape_DuringTheDragOfARadiusHandle_PutsTheRadiiBackAndRecordsNoStep()` - _(no documentation)_
- `public void Escape_AfterTheRadiusDragEnded_KeepsTheRadii()` - _(no documentation)_

## CanvasAreaViewModelRingTests (class)

`public class CanvasAreaViewModelRingTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelRingTests.cs:13-243`

_(no documentation)_

**Members**

- `public void OpenContextMenu_OnASelectedShape_OpensTheSelectionRingAndKeepsTheSelection()` - _(no documentation)_
- `public void OpenContextMenu_OnAnUnselectedShape_SelectsItFirst()` - _(no documentation)_
- `public void OpenContextMenu_OnEmptyCanvas_ClearsTheSelectionAndOpensTheEmptyCanvasRing()` - _(no documentation)_
- `public void OpenContextMenu_WhileOpen_MovesTheRingToTheNewPoint()` - _(no documentation)_
- `public void OpenContextMenu_WithAnotherTool_DoesNothing()` - _(no documentation)_
- `public void OpenContextMenu_DuringADrag_DoesNothing()` - _(no documentation)_
- `public void OpenContextMenu_DuringAPan_DoesNothing()` - _(no documentation)_
- `public void OpenContextMenu_DuringAColorPick_DoesNothing()` - _(no documentation)_
- `public void OpenContextMenu_WithoutARing_DoesNothing()` - _(no documentation)_
- `public void KeyPressed_ContextMenuWithASelection_OpensInTheMiddleOfTheSelectionWithTheFirstSlotFocused()` - _(no documentation)_
- `public void KeyPressed_ContextMenuWithoutASelection_OpensTheEmptyCanvasRingInTheMiddleOfTheViewport()` - _(no documentation)_
- `public void KeyPressed_ContextMenuWithAnotherTool_IsNotHandled()` - _(no documentation)_
- `public void SelectionChange_WhileOpen_ClosesTheRing()` - _(no documentation)_
- `public void DocumentChange_WhileOpen_ClosesTheRing()` - _(no documentation)_
- `public void OpenContextMenu_AddsNoHistoryStep()` - _(no documentation)_

## CanvasAreaViewModelSnapNudgeTests (class)

`public sealed class CanvasAreaViewModelSnapNudgeTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelSnapNudgeTests.cs:11-151`

_(no documentation)_

**Members**

- `public void Arrow_SnapToGridOn_MovesTheTopLeftCornerToTheNextLine()` - _(no documentation)_
- `public void Arrow_SnapToGridOn_ABoxOnTheLineMovesOneFullSpacing()` - _(no documentation)_
- `public void Arrow_SnapToGridOnWithShift_MovesTenSpacings()` - _(no documentation)_
- `public void Arrow_SnapToGridOff_KeepsTheOldSteps()` - _(no documentation)_
- `public void Arrow_SnapToObjectsOnly_DoesNotUseTheGrid()` - _(no documentation)_
- `public void Arrow_SeveralPresses_AreOneUndoStep()` - _(no documentation)_
- `public void Arrow_SeveralShapes_UseTheTopLeftOfTheirCommonBox()` - _(no documentation)_
- `public void Arrow_WithSelectedNodes_UsesTheTopLeftOfTheNodes()` - _(no documentation)_
- `public void Arrow_SnapToGridOffWithNodes_KeepsTheOldStep()` - _(no documentation)_

## CanvasAreaViewModelTests (class)

`public class CanvasAreaViewModelTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelTests.cs:12-1209`

_(no documentation)_

**Members**

- `public void ArtboardScreenSize_FollowsZoom()` - _(no documentation)_
- `public void Artboard_IsCentered_WhenSmallerThanViewport()` - _(no documentation)_
- `public void Origin_StaysCentered_WhenViewportOrZoomChanges()` - _(no documentation)_
- `public void Origin_IsCenteredWithOverflowOnBothSides_WhenArtboardIsLargerThanViewport()` - _(no documentation)_
- `public void ZeroViewport_GivesFiniteValues_WithoutErrors()` - _(no documentation)_
- `public void ZoomChange_RaisesNotificationsForDerivedValues()` - _(no documentation)_
- `public void ViewportChange_RaisesOriginNotifications()` - _(no documentation)_
- `public void ArtboardSizeChange_UpdatesScreenSize()` - _(no documentation)_
- `public void Document_IsTheDocumentOfTheState()` - _(no documentation)_
- `public void DocumentChange_RaisesDocumentNotification()` - _(no documentation)_
- `public void NewArtboardSize_ChangesArtboardPropertiesAndOrigins()` - _(no documentation)_
- `public void ZoomChange_DoesNotRaiseDocumentNotification()` - _(no documentation)_
- `public void Pointer_DrawAtZoom200WithAnOrigin_CreatesTheShapeAtTheDocumentPosition()` - _(no documentation)_
- `public void Draft_DuringADrag_IsInScreenSpaceAndNullAfterwards()` - _(no documentation)_
- `public void DeleteSelection_SelectedShape_RemovesIt()` - _(no documentation)_
- `public void Cancel_DuringADrag_ClearsTheDraft()` - _(no documentation)_
- `public void Origin_FollowsTheViewOffset()` - _(no documentation)_
- `public void ViewportChanges_ReachTheStateAndLimitTheOffset()` - _(no documentation)_
- `public void Pointer_DrawAtAViewOffsetAndZoom_LandsUnderThePointer()` - _(no documentation)_
- `public void Wheel_WithoutModifier_MovesTheView(double deltaY, double deltaX, double expectedPanX, double expectedPanY)` - _(no documentation)_
- `public void Wheel_WithShift_MovesTheViewHorizontally()` - _(no documentation)_
- `public void Wheel_WithShiftAndAHorizontalDelta_KeepsTheHorizontalDelta()` - _(no documentation)_
- `public void Wheel_WithControl_ZoomsAroundThePointer()` - _(no documentation)_
- `public void Wheel_WithControlDown_ZoomsOut()` - _(no documentation)_
- `public void Wheel_WithControlAtTheZoomLimit_ChangesNothing()` - _(no documentation)_
- `public void Wheel_AtThePanLimit_ReturnsFalse()` - _(no documentation)_
- `public void Wheel_NonFiniteOrZeroDelta_IsIgnored(double deltaX, double deltaY)` - _(no documentation)_
- `public void Wheel_NonFinitePointerPosition_IsIgnored()` - _(no documentation)_
- `public void Wheel_WhileADragIsInProgress_IsIgnored()` - _(no documentation)_
- `public void Wheel_NeverTouchesTheDocumentOrTheHistory()` - _(no documentation)_
- `public void HandTool_Drag_FollowsThePointerOneToOne_AndCreatesNothing()` - _(no documentation)_
- `public void HandTool_PressOnAShape_DoesNotSelectOrMoveIt()` - _(no documentation)_
- `public void HandTool_DragFarAway_IsLimited_AndRecoversWhenTheDragComesBack()` - _(no documentation)_
- `public void Pan_Cancel_EndsItAndFurtherMovesDoNothing()` - _(no documentation)_
- `public void MiddleDrag_PansWithAnyTool_AndTheToolStays()` - _(no documentation)_
- `public void MiddlePress_WhileALeftDragIsInProgress_IsIgnored()` - _(no documentation)_
- `public void Pan_BlocksUndoAndTheHistoryUntilItEnds()` - _(no documentation)_
- `public void ChangingTheToolDuringAPan_EndsIt()` - _(no documentation)_
- `public void ZoomTool_Click_ZoomsInOneStepAroundTheClickedPoint()` - _(no documentation)_
- `public void ZoomTool_AltClick_ZoomsOutOneStep()` - _(no documentation)_
- `public void ZoomTool_AtTheLimits_ChangesNothing()` - _(no documentation)_
- `public void ZoomTool_Click_DoesNotSelectOrDrawAnything()` - _(no documentation)_
- `public void CursorType_FollowsTheActiveTool()` - _(no documentation)_
- `public void CursorType_EyedropperToolOrAPick_IsTheEyedropper_AndRaisesPropertyChanged()` - _(no documentation)_
- `public void CursorType_ZoomToolWithAlt_IsTheZoomOutMagnifier_AndBackWhenAltIsReleased()` - _(no documentation)_
- `public void IsAltHeld_SetToTheSameValue_RaisesNothing()` - _(no documentation)_
- `public void CursorType_OtherToolsWithAlt_IgnoreAlt(string tool, string expected)` - _(no documentation)_
- `public void CursorType_AHandleUnderThePointerWithAlt_IgnoresAlt()` - _(no documentation)_
- `public void CursorType_SelectingTheZoomToolWhileAltIsHeld_ShowsTheMinusAtOnce()` - _(no documentation)_
- `public void Pointer_MovePressAndRelease_TakeTheAltStateFromTheirArgument()` - _(no documentation)_
- `public void Pointer_ReleaseAfterAPanWithAlt_KeepsAltHeld()` - _(no documentation)_
- `public void ZoomTool_AltHeld_StillZoomsOutOnClick()` - _(no documentation)_
- `public void CursorType_DuringAPan_IsAClosedHand_AndBackAfterwards()` - _(no documentation)_
- `public void Drawing_AfterPanningAndZooming_StillLandsUnderThePointer()` - _(no documentation)_
- `public void ScrollRange_IsTheAllowedOffsetRange_AndFollowsZoomViewportAndArtboard()` - _(no documentation)_
- `public void ScrollValue_IsTheNegatedOffset_AndSettingItPansTheOtherWay()` - _(no documentation)_
- `public void ScrollValue_SetOutsideTheRange_IsLimited()` - _(no documentation)_
- `public void ScrollValue_AtTheOffsetLimit_IsAtTheEndOfTheRange()` - _(no documentation)_
- `public void ScrollBars_WithoutACanvasSize_CannotScroll()` - _(no documentation)_
- `public void ScrollProperties_RaiseNotificationsForWheelDragZoomAndResize()` - _(no documentation)_
- `public void ScrollValue_SetToTheCurrentValue_ChangesNothing()` - _(no documentation)_
- `public void ScrollBars_NeverCreateHistoryOrDirtyState()` - _(no documentation)_
- `public void Overlay_OneShape_HasOutlineFrameAndHandles_AndFollowsZoomAndOrigin()` - _(no documentation)_
- `public void Overlay_SeveralOrNoShapesOrOtherTools()` - _(no documentation)_
- `public void Overlay_Notifies_OnSelectionToolSelectionBoxViewportAndDocumentChange()` - _(no documentation)_
- `public void Modifiers_ReachTheInteraction_ShiftAddsToTheSelection_AndShiftKeepsTheRatio()` - _(no documentation)_
- `public void Hover_OverEachHandle_SetsTheMatchingCursor_AndAwayResetsIt()` - _(no documentation)_
- `public void Hover_OverARotatedShapesHandle_TurnsTheResizeCursor()` - _(no documentation)_
- `public void Cursor_DuringAHandleDrag_StaysTheHandlesCursor_EvenAwayFromIt()` - _(no documentation)_
- `public void Cursor_OtherToolsNeverShowHandleCursors()` - _(no documentation)_
- `public void PointerLeft_ClearsTheHover()` - _(no documentation)_
- `public void ArrowKeys_NudgeByOne_ShiftByTen_AndRepeatedKeysMergeIntoOneStep()` - _(no documentation)_
- `public void Escape_ClearsTheSelection()` - _(no documentation)_
- `public void Keys_DoNothingWithoutASelectionOrDuringADrag()` - _(no documentation)_
- `public void DeleteSelection_OfSeveralShapes_RemovesAllOfThem()` - _(no documentation)_
- `public void SharedEditor_IsUsedForKeys()` - _(no documentation)_

## CanvasAreaViewModelTextTests (class)

`public class CanvasAreaViewModelTextTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelTextTests.cs:12-224`

_(no documentation)_

**Members**

- `public void Initially_NoTextIsEdited()` - _(no documentation)_
- `public void ClickWithTheTextTool_StartsEditingAndNotifies()` - _(no documentation)_
- `public void EditedText_Set_ChangesTheDraftAndMeasuresAPointText()` - _(no documentation)_
- `public void EditedText_SetToTheSameValue_DoesNotNotify()` - _(no documentation)_
- `public void EditedText_Set_DoesNotChangeTheDocumentUntilCommit()` - _(no documentation)_
- `public void EditedText_Set_WithoutEditing_DoesNothing()` - _(no documentation)_
- `public void EditedText_AreaText_KeepsItsBox()` - _(no documentation)_
- `public void CommitTextEditCommand_EndsTheEditingAndPutsTheTextIntoTheDocument()` - _(no documentation)_
- `public void EditedTextLineHeight_IsTheLineHeightOfTheFontAtTheZoom()` - _(no documentation)_
- `public void ZoomChange_UpdatesTheScreenShapeOfTheEditedText()` - _(no documentation)_
- `public void EditingAnExistingText_ShowsItsContentAndHidesItOnTheCanvas()` - _(no documentation)_
- `public void WithoutAMeasurer_TheLineHeightIsLeftToTheEditor()` - _(no documentation)_
- `public void LowerViewport_WhileTextIsEdited_KeepsTheTextVisibleOnTheTablet(bool tablet)` - _(no documentation)_

## CanvasAreaViewModelTopShiftTests (class)

`public class CanvasAreaViewModelTopShiftTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelTopShiftTests.cs:8-66`

_(no documentation)_

**Members**

- `public void ExpectTopShift_WithTheNewHeight_KeepsTheArtboardOnScreen(double shift)` - _(no documentation)_
- `public void ExpectTopShift_IsUsedOnce()` - _(no documentation)_
- `public void Pointer_PressThenRelease_IsDownOnlyInBetween()` - _(no documentation)_
- `public void Cancel_AfterAPress_IsNoLongerDown()` - _(no documentation)_

## CanvasAreaViewModelTouchTests (class)

`public class CanvasAreaViewModelTouchTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewModelTouchTests.cs:12-400`

_(no documentation)_

**Members**

- `public void OneFinger_DrawsARectangle_AsOneHistoryStep()` - _(no documentation)_
- `public void OneFinger_WithTheSelectTool_MovesTheShape()` - _(no documentation)_
- `public void OneFinger_WithTheHandTool_PansTheView()` - _(no documentation)_
- `public void AfterAFingerIsUp_TheNextFingerDrawsAgain_WithAnotherId()` - _(no documentation)_
- `public void SecondFinger_DuringDrawing_LeavesNoShapeAndNoStep()` - _(no documentation)_
- `public void SecondFinger_DuringAMove_PutsTheShapeBackAndRecordsNothing()` - _(no documentation)_
- `public void SecondFinger_DuringAResize_PutsTheShapeBack()` - _(no documentation)_
- `public void SecondFinger_WithTheHandTool_EndsThePanAndStartsTheGesture()` - _(no documentation)_
- `public void Pinch_ZoomsAroundTheMidpointOfTheFingers()` - _(no documentation)_
- `public void Pinch_MovingTogether_ZoomsOut()` - _(no documentation)_
- `public void TwoFingersMovingTogether_PanTheView()` - _(no documentation)_
- `public void Pinch_IsKeptInsideTheZoomRange()` - _(no documentation)_
- `public void WhileTwoFingersMoveTheView_UndoIsBlocked_AndTheDocumentIsUntouched()` - _(no documentation)_
- `public void AfterTheGesture_TheLiftingFingerDoesNotDraw_ButTheNextTouchDoes()` - _(no documentation)_
- `public void AThirdFinger_DoesNotDisturbTheGesture()` - _(no documentation)_
- `public void TouchCancelled_DuringAMove_PutsTheShapeBackAndForgetsTheFinger()` - _(no documentation)_
- `public void TouchCancelled_AfterANormalRelease_ChangesNothing()` - _(no documentation)_
- `public void TouchCancelled_DuringAGesture_EndsItAndFreesTheHistory()` - _(no documentation)_
- `public void Finger_FifteenPixelsFromAHandle_GrabsIt_ButTheMouseDoesNot()` - _(no documentation)_
- `public void TouchGrabSize_CanBeChanged()` - _(no documentation)_
- `public void Mouse_StillDrawsWithTheExistingMethods()` - _(no documentation)_

## CanvasAreaViewSnapTests (class)

`public sealed class CanvasAreaViewSnapTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewSnapTests.cs:17-115`

_(no documentation)_

**Members**

- `public void Rulers_FollowTheSetting()` - _(no documentation)_
- `public void Grid_AppearsWhenShowGridIsSet()` - _(no documentation)_
- `public void Guides_ReachTheControl()` - _(no documentation)_
- `public void Desktop_ShowsTheRulersByDefault()` - _(no documentation)_
- `public void Tablet_HidesTheRulersByDefault_AndShowsThemWhenTheSettingSaysSo()` - _(no documentation)_

## CanvasAreaViewTextFocusTests (class)

`public class CanvasAreaViewTextFocusTests`

Source: `tests/PressToShape.App.Tests/CanvasAreaViewTextFocusTests.cs:18-46`

_(no documentation)_

**Members**

- `public void Release_AfterAPressThatOpenedAText_KeepsItOpenAndFocused()` - _(no documentation)_

## CanvasInteractionBrushExtendTests (class)

`public sealed class CanvasInteractionBrushExtendTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionBrushExtendTests.cs:12-212`

_(no documentation)_

**Members**

- `public void Stroke_FromAnEnd_ExtendsTheLine(double x1, double y1, double x2, double y2, double first, double last)` - _(no documentation)_
- `public void Stroke_FromBesideAnEnd_LeavesNoJog()` - _(no documentation)_
- `public void Undo_AfterExtending_GivesTheLineBack()` - _(no documentation)_
- `public void Stroke_ShortlyBeforeAnEndTowardsIt_ReplacesTheTail()` - _(no documentation)_
- `public void Stroke_NotFromAnEndOrTowardsIt_IsANewLine(double x1, double y1, double x2, double y2)` - _(no documentation)_
- `public void Stroke_SwitchedOff_IsANewLine()` - _(no documentation)_
- `public void Stroke_BackToTheOtherEnd_ClosesTheLine()` - _(no documentation)_
- `public void Stroke_EndingOnAnotherLine_JoinsIt(double x1, double y1, double x2, double y2)` - _(no documentation)_
- `public void Stroke_EndingOnALineOfAnotherLayer_DoesNotJoin()` - _(no documentation)_
- `public void Move_WhileExtending_HidesTheLineAndShowsItsRest()` - _(no documentation)_
- `public void Click_AtAnEnd_AddsADot()` - _(no documentation)_

## CanvasInteractionBrushTests (class)

`public sealed class CanvasInteractionBrushTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionBrushTests.cs:11-261`

_(no documentation)_

**Members**

- `public void Release_Stroke_AddsAnUnselectedPathWithoutFillInTheBrushWidth()` - _(no documentation)_
- `public void Release_PenPressure_AddsWidthPoints()` - _(no documentation)_
- `public void Release_WithoutStrokeColor_UsesTheFillColorOrTheDefault(bool hasFill)` - _(no documentation)_
- `public void Release_Click_AddsADotOnlyOnTheArtboard(double x, double y, int shapes)` - _(no documentation)_
- `public void Release_DragOutsideTheArtboard_AddsTheStroke()` - _(no documentation)_
- `public void Release_Stroke_IsOneUndoStep()` - _(no documentation)_
- `public void Release_Click_AddsAFilledDotOfTheBrushWidth()` - _(no documentation)_
- `public void Drag_ShowsTheStrokeWithoutChangingTheDocument()` - _(no documentation)_
- `public void Interrupted_Stroke_AddsNothing(bool abort)` - _(no documentation)_
- `public void Press_WithASelection_ClearsIt()` - _(no documentation)_
- `public void Release_SnappingOn_KeepsThePositions()` - _(no documentation)_
- `public void Press_LockedLayer_DrawsNothing()` - _(no documentation)_
- `public void Release_InEnteredMirror_AddsASource()` - _(no documentation)_
- `public void Release_AfterBatches_AddsTheSamePathAsSinglePositions()` - _(no documentation)_

## CanvasInteractionContextMenuTests (class)

`public class CanvasInteractionContextMenuTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionContextMenuTests.cs:9-129`

_(no documentation)_

**Members**

- `public void SelectForContextMenu_OnASelectedObject_KeepsTheWholeSelection()` - _(no documentation)_
- `public void SelectForContextMenu_OnAnotherObject_SelectsOnlyIt()` - _(no documentation)_
- `public void SelectForContextMenu_OnAMemberOfAGroup_SelectsTheGroup()` - _(no documentation)_
- `public void SelectForContextMenu_InAnEnteredGroup_SelectsTheMember()` - _(no documentation)_
- `public void SelectForContextMenu_OnEmptyCanvas_ClearsTheSelection()` - _(no documentation)_
- `public void SelectForContextMenu_OnAHiddenOrLockedObject_CountsAsEmptyCanvas(double x)` - _(no documentation)_
- `public void SelectForContextMenu_OnAHandleOfTheSelection_KeepsTheSelection()` - _(no documentation)_
- `public void SelectForContextMenu_AddsNoHistoryStep()` - _(no documentation)_

## CanvasInteractionDragToleranceTests (class)

`public class CanvasInteractionDragToleranceTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionDragToleranceTests.cs:10-130`

_(no documentation)_

**Members**

- `public void Press_MovedWithinTolerance_SelectsWithoutMoving(int type, double distance)` - _(no documentation)_
- `public void PressOnSelected_MovedByTolerance_MovesByTheWholeDistance(int type, double distance)` - _(no documentation)_
- `public void Press_DraggedBackNearTheStart_KeepsMoving()` - _(no documentation)_
- `public void Press_ZoomedIn_ToleranceIsInScreenPixels()` - _(no documentation)_
- `public void PressOnUnselected_Dragged_DrawsABoxThatLeavesThatShapeOut(int type)` - _(no documentation)_
- `public void PressOnUnselected_WithTheMouse_MovesAtOnce()` - _(no documentation)_
- `public void PressOnResizeHandle_MovedWithinTolerance_DoesNotResize()` - _(no documentation)_

## CanvasInteractionGroupTests (class)

`public class CanvasInteractionGroupTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionGroupTests.cs:13-327`

_(no documentation)_

**Members**

- `public void Click_OnAMember_SelectsTheOutermostGroup()` - _(no documentation)_
- `public void Click_InTheGapOfAGroup_SelectsNothing()` - _(no documentation)_
- `public void ShiftClick_OnAMemberAndAPlainShape_TogglesTheGroupAndTheShape()` - _(no documentation)_
- `public void DoubleClick_OnAGroup_EntersItAndSelectsTheChildUnderThePointer()` - _(no documentation)_
- `public void Click_AfterEntering_SelectsChildrenAndIgnoresShapesOutsideTheGroup()` - _(no documentation)_
- `public void DoubleClick_OnAPlainShape_DoesNothing()` - _(no documentation)_
- `public void DoubleClick_OnANestedGroupInsideTheEnteredGroup_EntersTheInnerGroup()` - _(no documentation)_
- `public void DoubleClick_OnEmptySpaceInsideAnEnteredGroup_LeavesIt()` - _(no documentation)_
- `public void Click_OnEmptySpaceBesideTheEnteredGroup_LeavesIt()` - _(no documentation)_
- `public void Click_OnEmptySpaceInsideTheBoxOfTheEnteredGroup_OnlyClearsTheSelection()` - _(no documentation)_
- `public void DoubleClick_WithAnotherTool_DoesNothing()` - _(no documentation)_
- `public void Move_Group_IsOneStepAndMovesAllLeaves()` - _(no documentation)_
- `public void Move_Group_UndoRestoresTheDocument()` - _(no documentation)_
- `public void Resize_Group_IsOneStepAndKeepsTheLayout()` - _(no documentation)_
- `public void Rotate_Group_IsOneStepAndTheGroupStaysUpright()` - _(no documentation)_
- `public void Rubberband_AtTopLevel_SelectsGroupsNotMembers()` - _(no documentation)_
- `public void Rubberband_InsideAnEnteredGroup_SelectsItsChildren()` - _(no documentation)_
- `public void Click_OnALockedOrHiddenShape_SelectsWhatIsBelow()` - _(no documentation)_
- `public void Click_OnAMemberOfALockedGroup_SelectsNothing()` - _(no documentation)_
- `public void DeleteSelection_Group_RemovesTheWholeGroupAsOneStep()` - _(no documentation)_
- `public void Escape_InAnEnteredGroup_LeavesIt()` - _(no documentation)_

## CanvasInteractionGuideSnapTests (class)

`public sealed class CanvasInteractionGuideSnapTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionGuideSnapTests.cs:11-236`

_(no documentation)_

**Members**

- `public void Move_SnapsAnEdgeToAGuide_AndTheGuideIsActiveWhileDragging()` - _(no documentation)_
- `public void Move_SnapsToAHorizontalGuide()` - _(no documentation)_
- `public void AGuideWinsATieAgainstAnObjectEdge()` - _(no documentation)_
- `public void ANearerObjectEdge_WinsOverAGuide()` - _(no documentation)_
- `public void NoSnap_WithSnapToObjectsOff_ShowGuidesOff_OrCtrl()` - _(no documentation)_
- `public void Resize_SnapsTheMovingEdgeToAGuide()` - _(no documentation)_
- `public void Draw_SnapsTheCornersToGuides()` - _(no documentation)_
- `public void Pen_PointsSnapToGuides()` - _(no documentation)_
- `public void Nodes_SnapToGuides()` - _(no documentation)_
- `public void ADraggedGuide_DoesNotSnap_ToOtherGuides()` - _(no documentation)_
- `public void Abort_ClearsTheActiveGuides()` - _(no documentation)_
- `public void DeleteSelectedGuide_IsOneStep_AndUndoBringsItBack()` - _(no documentation)_
- `public void DeleteSelectedGuide_WithoutASelection_DoesNothing()` - _(no documentation)_
- `public void DeleteSelection_DeletesASelectedGuide_ButAShapeSelectionKeepsPriority()` - _(no documentation)_

## CanvasInteractionGuideTests (class)

`public sealed class CanvasInteractionGuideTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionGuideTests.cs:9-292`

_(no documentation)_

**Members**

- `public void BeginGuideFromRuler_MovesAndEnds_MakeAGuide()` - _(no documentation)_
- `public void BeginGuideFromRuler_Vertical_UsesTheX()` - _(no documentation)_
- `public void WhileMaking_TheGuideFollowsThePointerInThePreview()` - _(no documentation)_
- `public void DroppedOutsideTheCanvas_MakesNoGuideAndNoStep()` - _(no documentation)_
- `public void BeginGuideFromRuler_SwitchesShowGuidesOn()` - _(no documentation)_
- `public void PressOnAGuide_Moves_AndKeepsTheGrabOffset()` - _(no documentation)_
- `public void PressOnAGuide_SelectsIt_AndAClickMakesNoStep()` - _(no documentation)_
- `public void HitDistance_IsFourForMouseAndTwelveForTouch(bool touch, double distance, bool hits)` - _(no documentation)_
- `public void HitDistance_ScalesWithTheZoom()` - _(no documentation)_
- `public void MovedAndDroppedOutside_DeletesTheGuide_AsOneStep()` - _(no documentation)_
- `public void Abort_RestoresTheGuide_AndRecordsNothing()` - _(no documentation)_
- `public void UndoAndRedo_FollowTheGuideSteps()` - _(no documentation)_
- `public void AGuideWinsOverAShapeOnlyWithinThePressDistance()` - _(no documentation)_
- `public void ShowGuidesOff_GuidesAreIgnored()` - _(no documentation)_
- `public void AnyToolMovesAGuide_ButThePenDrawingAndAColorPickDoNot()` - _(no documentation)_
- `public void PenToolWithoutAPath_CanMoveAGuide()` - _(no documentation)_
- `public void ThePositionIsNotSnapped()` - _(no documentation)_

## CanvasInteractionLiveShapeTests (class)

`public class CanvasInteractionLiveShapeTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionLiveShapeTests.cs:10-157`

_(no documentation)_

**Members**

- `public void Click_OnTheResult_SelectsTheLiveShape()` - _(no documentation)_
- `public void Click_InAHole_SelectsWhatIsBelow()` - _(no documentation)_
- `public void DoubleClick_OnTheResult_EntersTheLiveShapeAndSelectsTheChildUnderThePointer()` - _(no documentation)_
- `public void Click_InTheHoleWhileEntered_SelectsTheCutter()` - _(no documentation)_
- `public void Click_BesideTheEnteredLiveShape_LeavesIt()` - _(no documentation)_
- `public void Drag_OnTheResult_MovesTheLiveShapeWithAllItsChildren()` - _(no documentation)_
- `public void ChangePosition_OfTheLiveShape_MovesItsChildren()` - _(no documentation)_
- `public void Nudge_TheLiveShape_MovesItsChildren()` - _(no documentation)_
- `public void Resize_TheLiveShape_ScalesItsChildren()` - _(no documentation)_
- `public void Rotate_TheLiveShape_KeepsAValidGroup()` - _(no documentation)_

## CanvasInteractionNodeDragTests (class)

`public class CanvasInteractionNodeDragTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionNodeDragTests.cs:12-519`

_(no documentation)_

**Members**

- `public void DragANode_MovesItWithItsHandlesAsOneStep()` - _(no documentation)_
- `public void DragANode_ThenUndo_PutsItBack()` - _(no documentation)_
- `public void DragANode_ThatIsNotSelected_MakesItTheOnlySelectedNode()` - _(no documentation)_
- `public void DragOneOfSeveralSelectedNodes_MovesAllOfThemByTheSameDistance()` - _(no documentation)_
- `public void Shift_LimitsTheMoveToTheLargerAxis()` - _(no documentation)_
- `public void DragBackToTheStart_MakesNoStep()` - _(no documentation)_
- `public void ManySmallMoves_DoNotDrift()` - _(no documentation)_
- `public void ShiftClickOnANode_DoesNotStartADrag()` - _(no documentation)_
- `public void DragANode_OfARotatedPath_MovesItByTheDistanceOnTheScreen(double rotation)` - _(no documentation)_
- `public void DragAHandle_OfASymmetricNode_MirrorsTheOtherHandle()` - _(no documentation)_
- `public void DragAHandle_OfASmoothNode_TheOtherKeepsItsLength()` - _(no documentation)_
- `public void DragAHandle_OfACornerNode_MovesOnlyThatHandle()` - _(no documentation)_
- `public void DragAHandle_WithAlt_MovesOnlyThatHandleAndMakesACorner()` - _(no documentation)_
- `public void DragAHandle_ToWithinTwoPixelsOfItsAnchor_RemovesIt()` - _(no documentation)_
- `public void DragAHandle_KeepsTheDistanceBetweenThePointerAndTheHandle()` - _(no documentation)_
- `public void DragTheHandleOfANeighborTowardASelectedNode_MovesIt()` - _(no documentation)_
- `public void DragAHandle_OfARotatedPath_FollowsThePointerOnTheScreen()` - _(no documentation)_
- `public void DragASegment_WithTheNodeTool_BendsItSoThePointFollows()` - _(no documentation)_
- `public void DragASegment_SelectsItsTwoNodes()` - _(no documentation)_
- `public void DragASegment_ClosingSegmentOfAClosedPath_Bends()` - _(no documentation)_
- `public void DragASegment_WithDirectSelect_DoesNotBend()` - _(no documentation)_
- `public void DragACornerOfARectangle_ConvertsItToAPathInTheSameStep()` - _(no documentation)_
- `public void ClickingACornerOfARectangle_WithoutMoving_DoesNotConvertIt()` - _(no documentation)_
- `public void DragANodeOfAnEllipse_ConvertsItAndMovesTheNode()` - _(no documentation)_
- `public void Abort_DuringANodeDrag_PutsTheDocumentBackAndMakesNoStep()` - _(no documentation)_
- `public void Abort_DuringAHandleDragAndABend_PutsTheDocumentBack()` - _(no documentation)_
- `public void ChangingTheToolDuringADrag_EndsItWithoutAnException()` - _(no documentation)_
- `public void LockedPath_CannotBeDragged()` - _(no documentation)_
- `public void ClickingOneOfSeveralSelectedNodes_WithoutMoving_StillReducesTheSelection()` - _(no documentation)_
- `public void DraggingOneOfSeveralSelectedNodes_KeepsTheSelectionAfterTheRelease()` - _(no documentation)_

## CanvasInteractionNodeSelectTests (class)

`public class CanvasInteractionNodeSelectTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionNodeSelectTests.cs:10-364`

_(no documentation)_

**Members**

- `public void Click_OnANode_SelectsOnlyThatNode(bool nodeTool)` - _(no documentation)_
- `public void Click_OnAnotherNode_ReplacesTheSelection()` - _(no documentation)_
- `public void ShiftClick_AddsAndRemovesNodes()` - _(no documentation)_
- `public void Click_OnOneOfSeveralSelectedNodesWithoutAMove_SelectsOnlyThatNode()` - _(no documentation)_
- `public void Press_OnOneOfSeveralSelectedNodes_KeepsTheSelectionUntilTheButtonGoesUp()` - _(no documentation)_
- `public void Click_OnANodeOfAnUnselectedPath_DoesNotSelectNodes()` - _(no documentation)_
- `public void Click_InsideAShape_PicksItAndClearsTheNodes()` - _(no documentation)_
- `public void Click_OnAShapeInsideAGroup_PicksTheShapeWithoutEnteringTheGroup(bool nodeTool)` - _(no documentation)_
- `public void Click_OnAShapeInsideALockedGroup_DoesNothing()` - _(no documentation)_
- `public void ShiftClick_OnAnotherShape_AddsItToTheSelection()` - _(no documentation)_
- `public void Drag_OnAShape_DoesNotMoveIt()` - _(no documentation)_
- `public void RubberBand_AroundNodesOfTheSelectedPath_SelectsThem()` - _(no documentation)_
- `public void RubberBand_WithShift_AddsToTheSelectedNodes()` - _(no documentation)_
- `public void RubberBand_ThatStaysTiny_ClearsTheNodeSelection()` - _(no documentation)_
- `public void RubberBand_WithNothingSelected_SelectsShapes()` - _(no documentation)_
- `public void SelectingNodes_OfSeveralSelectedPaths_WorksForBoth()` - _(no documentation)_
- `public void HiddenOrLockedPath_ShowsAndSelectsNoNodes()` - _(no documentation)_
- `public void Rectangle_ShowsItsFourCornersAsNodes_AndStaysARectangle()` - _(no documentation)_
- `public void Ellipse_ShowsItsFourNodes()` - _(no documentation)_
- `public void PathInsideASelectedGroup_ShowsItsNodes()` - _(no documentation)_
- `public void Touch_UsesTheLargerGrabArea()` - _(no documentation)_
- `public void Zoom_ChangesTheGrabDistanceInDocumentUnits()` - _(no documentation)_
- `public void SelectTool_AndPen_AreNotAffected()` - _(no documentation)_
- `public void ChangingTheShapeSelection_ClearsTheNodeSelection()` - _(no documentation)_

## CanvasInteractionPenEditTests (class)

`public class CanvasInteractionPenEditTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionPenEditTests.cs:11-378`

_(no documentation)_

**Members**

- `public void Press_OnTheEndOfTheSelectedOpenPath_ContinuesIt()` - _(no documentation)_
- `public void Continue_FromTheEnd_AppendsNodesAndReplacesThePathInOneStep()` - _(no documentation)_
- `public void Continue_FromTheStart_ReversesThePathAndAppendsAtTheOldStart()` - _(no documentation)_
- `public void Continue_ThenUndo_RestoresTheOriginalPath()` - _(no documentation)_
- `public void Continue_KeepsTheLookNameAndFillRuleOfTheOldPath()` - _(no documentation)_
- `public void Continue_DiscardedWithEscape_LeavesTheOriginalAlone()` - _(no documentation)_
- `public void Continue_FinishedAtOnceWithoutANewNode_MakesNoStep()` - _(no documentation)_
- `public void Continue_ThenClickOnTheOtherEnd_ClosesThePath()` - _(no documentation)_
- `public void Continue_ChangingTheTool_FinishesThePathWithItsNewNodes()` - _(no documentation)_
- `public void Press_OnAMiddleNode_DeletesItInOneStep()` - _(no documentation)_
- `public void Press_OnANodeOfAClosedPath_DeletesIt()` - _(no documentation)_
- `public void Delete_DownToOneNode_RemovesTheWholePath()` - _(no documentation)_
- `public void Press_OnASegment_AddsANodeThereInOneStep()` - _(no documentation)_
- `public void Add_OnACurvedSegment_KeepsTheCurve()` - _(no documentation)_
- `public void Press_AwayFromThePath_DrawsANewPathAsBefore()` - _(no documentation)_
- `public void Press_WithoutASelection_DrawsANewPath()` - _(no documentation)_
- `public void Press_OnALockedPath_ChangesNothingAndStartsANewPath()` - _(no documentation)_
- `public void Press_TwentyPixelsFromAnEnd_OnlyATouchContinues()` - _(no documentation)_
- `public void Press_NearANodeWhenZoomedIn_UsesScreenPixels()` - _(no documentation)_
- `public void Continue_RotatedPath_BakesTheRotationIntoTheNodesAndKeepsThemOnScreen()` - _(no documentation)_
- `public void Add_OnARotatedPath_KeepsTheRotation()` - _(no documentation)_
- `public void Add_ThenUndo_RestoresThePath()` - _(no documentation)_
- `public void Continue_RotatedPathWithTypedNodes_KeepsTheTypes()` - _(no documentation)_

## CanvasInteractionPenTests (class)

`public class CanvasInteractionPenTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionPenTests.cs:10-317`

_(no documentation)_

**Members**

- `public void Click_ThreeTimesThenFinish_AddsOneOpenPathToTheActiveLayerAndSelectsIt()` - _(no documentation)_
- `public void Finish_NewPath_HasTheDefaultAppearance()` - _(no documentation)_
- `public void Drawing_AWholePath_IsOneUndoStep()` - _(no documentation)_
- `public void Drag_OnPress_MakesACurvedSegment()` - _(no documentation)_
- `public void Click_OnTheFirstNodeOfThree_ClosesAndFinishesThePath()` - _(no documentation)_
- `public void DoubleClick_OnTheLastNode_FinishesOpenWithoutAnExtraNode()` - _(no documentation)_
- `public void DoubleTap_NearTheLastNodeByTouch_UsesTheLargerDistance()` - _(no documentation)_
- `public void ClickAtTheSamePlaceByMouse_FarEnoughForMouseButNotTouch_AddsANodeByMouse()` - _(no documentation)_
- `public void FinishPen_WithOneNode_CreatesNothing()` - _(no documentation)_
- `public void FinishPen_NothingDrawn_ReturnsFalse()` - _(no documentation)_
- `public void DiscardPen_AfterNodes_DropsThePathWithoutAStep()` - _(no documentation)_
- `public void ChangingTheTool_WithTwoNodes_FinishesTheOpenPath()` - _(no documentation)_
- `public void ChangingTheTool_WithOneNode_DropsThePath()` - _(no documentation)_
- `public void Draw_HiddenOrLockedLayer_CreatesNothing()` - _(no documentation)_
- `public void Draw_LayerLockedWhileDrawing_DropsThePathOnTheNextPress()` - _(no documentation)_
- `public void Drawing_ShowsTheDraftAndTheOverlayAndClearsThemAfterwards()` - _(no documentation)_
- `public void Press_WhileDown_BlocksUndoUntilRelease()` - _(no documentation)_
- `public void Abort_DuringAPress_TakesBackThatNodeAndKeepsTheEarlierOnes()` - _(no documentation)_
- `public void Zoomed_DistancesAreInScreenPixels()` - _(no documentation)_
- `public void OtherTools_DoNotTouchThePen()` - _(no documentation)_

## CanvasInteractionRadiusDirectSelectTests (class)

`public class CanvasInteractionRadiusDirectSelectTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionRadiusDirectSelectTests.cs:11-136`

_(no documentation)_

**Members**

- `public void DragARadiusHandle_WithDirectSelect_ChangesTheRadii()` - _(no documentation)_
- `public void DragWithDirectSelect_ShiftChangesOnlyThatCorner()` - _(no documentation)_
- `public void Press_OnTheSameSpotWithTheNodeTool_StartsNoRadiusDragAndDoesNotChangeTheRadii()` - _(no documentation)_
- `public void Press_OnARadiusHandleWithDirectSelect_WinsOverANodeAtTheSameSpot()` - _(no documentation)_
- `public void Press_OnANodeOfASquareRectangle_StillSelectsTheNode()` - _(no documentation)_
- `public void DragANodeOfARoundedRectangle_ConvertsItToALookAlikePathInOneStep()` - _(no documentation)_
- `public void Undo_AfterEditingANodeOfARoundedRectangle_GivesBackTheRectangleWithItsRadii()` - _(no documentation)_
- `public void RoundedRectangle_ShowsAllNodesOfItsOutlineAsSelectable()` - _(no documentation)_

## CanvasInteractionRadiusTests (class)

`public class CanvasInteractionRadiusTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionRadiusTests.cs:10-342`

_(no documentation)_

**Members**

- `public void DragFromTheCenter_TouchLayout_MovesASmallOrFullyRoundedRectangle(double side, double radius)` - _(no documentation)_
- `public void DragARadiusHandle_WithoutShift_SetsAllFourRadii()` - _(no documentation)_
- `public void DragARadiusHandle_WithShift_ChangesOnlyThatCorner()` - _(no documentation)_
- `public void DragARadiusHandle_WithAPen_BehavesLikeAMouse()` - _(no documentation)_
- `public void DragARadiusHandle_ByMouseWithTheToggleOff_StillChangesAllWithoutShift()` - _(no documentation)_
- `public void DragARadiusHandle_ByMouseWithTheToggleOn_ChangesOneCornerWithShift()` - _(no documentation)_
- `public void DragARadiusHandle_ByTouchWithTheToggleOn_ChangesAllFour()` - _(no documentation)_
- `public void DragARadiusHandle_ByTouchWithTheToggleOff_ChangesOnlyThatCorner()` - _(no documentation)_
- `public void DragARadiusHandle_IsOneStepAndUndoPutsTheRadiiBack()` - _(no documentation)_
- `public void DragARadiusHandle_BackToTheStart_RecordsNoStep()` - _(no documentation)_
- `public void DragARadiusHandle_JustPressedOffTheCenter_DoesNotChangeTheRadius()` - _(no documentation)_
- `public void DragARadiusHandle_PastTheLimit_StopsAtHalfOfTheShorterSide()` - _(no documentation)_
- `public void DragARadiusHandle_TowardTheCorner_StopsAtZero()` - _(no documentation)_
- `public void DragARadiusHandle_DuringTheDrag_ShowsThePreviewAndMarksTheDrag()` - _(no documentation)_
- `public void Abort_DuringTheDrag_PutsTheRadiiBackWithoutAStep()` - _(no documentation)_
- `public void DragARadiusHandle_LeavesTheSelectionPositionAndSizeAlone()` - _(no documentation)_
- `public void Press_ByTouchBetweenTheCornerAndTheRadiusHandle_GrabsTheRadiusHandleNotTheResizeHandle()` - _(no documentation)_
- `public void Press_OnTheCornerResizeHandle_StillResizes()` - _(no documentation)_
- `public void Press_InTheMiddleOfTheRectangle_StillMoves()` - _(no documentation)_
- `public void Press_OnTheHandleOfALockedRectangle_StartsNoRadiusDrag()` - _(no documentation)_
- `public void Press_OnASmallRectangle_StartsNoRadiusDrag()` - _(no documentation)_
- `public void Press_WithTwoShapesSelected_StartsNoRadiusDrag()` - _(no documentation)_
- `public void DragARadiusHandle_OnARotatedRectangle_UsesTheRotatedFrame()` - _(no documentation)_
- `public void DragARadiusHandle_ZoomedIn_FollowsTheScreenInset()` - _(no documentation)_

## CanvasInteractionShiftHandleTests (class)

`public sealed class CanvasInteractionShiftHandleTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionShiftHandleTests.cs:9-132`

_(no documentation)_

**Members**

- `public void ShiftClick_OnAResizeHandle_AddsAndRemovesTheObjectUnderIt()` - _(no documentation)_
- `public void ShiftClick_OnTheHandleOfTheOnlyObjectThere_RemovesIt()` - _(no documentation)_
- `public void ShiftClick_OnTheRotateHandle_AddsTheObjectUnderIt()` - _(no documentation)_
- `public void ShiftClick_OnAHandleOverNothing_KeepsTheSelection()` - _(no documentation)_
- `public void ShiftClick_WithJitter_ChangesNoShape()` - _(no documentation)_
- `public void ShiftDrag_OnAHandle_ResizesAlsoWhenItComesBack()` - _(no documentation)_
- `public void Cancel_DuringAShiftPressOnAHandle_DoesNotToggleLater()` - _(no documentation)_

## CanvasInteractionSmartLabelTests (class)

`public sealed class CanvasInteractionSmartLabelTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSmartLabelTests.cs:9-175`

_(no documentation)_

**Members**

- `public void Move_WithSmartGuidesOn_ShowsTheDistanceToTheNeighbours()` - _(no documentation)_
- `public void Move_WithSmartGuidesOff_ShowsNoLabels()` - _(no documentation)_
- `public void Move_WithCtrl_ShowsNoLabels_AndCtrlReleasedShowsThemAgain()` - _(no documentation)_
- `public void Labels_DisappearOnReleaseCancelAndAbort()` - _(no documentation)_
- `public void Labels_UseThePositionAfterTheSnap()` - _(no documentation)_
- `public void Labels_WorkWithBothSnapsOff()` - _(no documentation)_
- `public void Labels_ARotatedShapeIsMeasuredFromTheBoundsOfItsOutline()` - _(no documentation)_
- `public void Move_IsStillOneUndoStep()` - _(no documentation)_
- `public void TheDraggedShapesAreNoNeighbours()` - _(no documentation)_
- `public void SettingChangedAfterThePress_AppliesFromTheNextDrag()` - _(no documentation)_

## CanvasInteractionSmartNodeTests (class)

`public sealed class CanvasInteractionSmartNodeTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSmartNodeTests.cs:11-180`

_(no documentation)_

**Members**

- `public void Node_SnapsToTheMiddleOfASegmentOfAnotherPath()` - _(no documentation)_
- `public void Node_SnapsToTheCrossingOfTwoOtherPaths()` - _(no documentation)_
- `public void Node_TheEditedPathsOwnSegmentsAreNoTargets()` - _(no documentation)_
- `public void SeveralNodes_KeepTheirOffsets()` - _(no documentation)_
- `public void Handle_EndSnapsToAPathPoint()` - _(no documentation)_
- `public void Marker_ShowsWhileDraggingAndClearsOnReleaseAndAbort()` - _(no documentation)_
- `public void Off_Ctrl_AndBending_DoNotSnap()` - _(no documentation)_
- `public void Drag_IsOneUndoStep()` - _(no documentation)_

## CanvasInteractionSmartPenTests (class)

`public sealed class CanvasInteractionSmartPenTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSmartPenTests.cs:10-155`

_(no documentation)_

**Members**

- `public void Point_SnapsToTheMiddleOfASegment()` - _(no documentation)_
- `public void Point_SnapsToTheCrossingOfTwoSegments()` - _(no documentation)_
- `public void Hover_ShowsAPathPointMarker_AndFinishClearsIt()` - _(no documentation)_
- `public void Hover_NothingNear_ShowsNoMarker()` - _(no documentation)_
- `public void Point_SmartGuidesOffOrCtrl_DoesNotSnap()` - _(no documentation)_
- `public void ANodeAtTheSameDistance_WinsOverTheSegmentMiddle()` - _(no documentation)_
- `public void ThePointTargetIsRebuiltAfterThePointerMovesFar()` - _(no documentation)_
- `public void FinishingAndClosing_StillWin()` - _(no documentation)_
- `public void ContinuedPath_IsNoTargetOfItself()` - _(no documentation)_

## CanvasInteractionSmartSizeTests (class)

`public sealed class CanvasInteractionSmartSizeTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSmartSizeTests.cs:10-216`

_(no documentation)_

**Members**

- `public void Resize_CornerSnapsWidthAndHeightToAnotherObject()` - _(no documentation)_
- `public void Resize_ShowsSizeMarkersWhileDragging_AndClearsThemAfter()` - _(no documentation)_
- `public void Resize_WithKeepProportions_OnlyTheNearerAxisSnaps_AndTheOtherFollows()` - _(no documentation)_
- `public void Resize_FromCenter_SnapsWithHalfTheOffset_AndKeepsTheCenter()` - _(no documentation)_
- `public void Resize_OutsideTolerance_DoesNotSnap()` - _(no documentation)_
- `public void Resize_OffCtrlOrARotatedFrame_DoesNotSnap()` - _(no documentation)_
- `public void Resize_CancelRestoresTheShape_AndOneUndoStepOtherwise()` - _(no documentation)_
- `public void Draw_WidthAndHeightSnapToAnotherObject()` - _(no documentation)_
- `public void Draw_WithShift_TheSquareSnapsItsLargerSide()` - _(no documentation)_
- `public void Draw_WithAlt_GrowsFromThePressPointAndSnaps()` - _(no documentation)_
- `public void Draw_ShowsMarkersAndLabelsWhileDragging_AndClearsThemOnCancel()` - _(no documentation)_
- `public void Draw_Labels_ShowTheDistanceToNeighbours()` - _(no documentation)_
- `public void Draw_WithSmartGuidesOffOrCtrl_DoesNotSnap()` - _(no documentation)_
- `public void Draw_Ellipse_Works()` - _(no documentation)_

## CanvasInteractionSmartSpacingTests (class)

`public sealed class CanvasInteractionSmartSpacingTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSmartSpacingTests.cs:11-205`

_(no documentation)_

**Members**

- `public void Move_SnapsToAnExistingGap_AndShowsTheEqualGaps()` - _(no documentation)_
- `public void Move_SnapsToTheMiddleBetweenTwoNeighbours()` - _(no documentation)_
- `public void Move_ShowsTheMarkersWhileDraggingAndClearsThemAfter()` - _(no documentation)_
- `public void Move_OutsideTheTolerance_DoesNotSnap()` - _(no documentation)_
- `public void Move_WithSmartGuidesOffOrCtrl_DoesNotSnap()` - _(no documentation)_
- `public void Move_AnEdgeSnapThatIsNearer_WinsOverEqualSpacing()` - _(no documentation)_
- `public void Move_EqualSpacingThatIsNearer_WinsOverAnEdge()` - _(no documentation)_
- `public void Move_AbortRestoresTheShape_AndOneUndoStepOtherwise()` - _(no documentation)_
- `public void ResizeRightEdge_SnapsTheGapAfterTheBox()` - _(no documentation)_
- `public void ResizeLeftEdge_SnapsTheGapBeforeTheBox()` - _(no documentation)_
- `public void ResizeOfARotatedFrame_DoesNotSnapOrShowMarkers()` - _(no documentation)_
- `public void Resize_WithCtrl_DoesNotSnap()` - _(no documentation)_

## CanvasInteractionSnapDrawTests (class)

`public sealed class CanvasInteractionSnapDrawTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSnapDrawTests.cs:10-144`

_(no documentation)_

**Members**

- `public void Rectangle_SnapToGrid_BothCornersSnapOnBothAxes()` - _(no documentation)_
- `public void Ellipse_SnapToGrid_Snaps()` - _(no documentation)_
- `public void Rectangle_SnapToObjects_CornerLinesUpWithAnotherShape()` - _(no documentation)_
- `public void Rectangle_ShiftAfterSnapping_KeepsASquare()` - _(no documentation)_
- `public void Rectangle_AltAfterSnapping_KeepsTheCenterAtTheSnappedStart()` - _(no documentation)_
- `public void Rectangle_CtrlSuspendsSnapping()` - _(no documentation)_
- `public void Rectangle_BothSnapsOff_DrawsAsBefore()` - _(no documentation)_
- `public void Rectangle_IsOneUndoStepAndRemovesTheGuides()` - _(no documentation)_
- `public void Rectangle_Cancelled_RemovesTheGuides()` - _(no documentation)_

## CanvasInteractionSnapMoveTests (class)

`public sealed class CanvasInteractionSnapMoveTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSnapMoveTests.cs:10-261`

_(no documentation)_

**Members**

- `public void Move_SnapToGridOn_EdgeJumpsOntoTheLine()` - _(no documentation)_
- `public void Move_SnapToGridOn_NearestOfEdgeAndCenterWins()` - _(no documentation)_
- `public void Move_BothSnapsOff_DoesNotSnap()` - _(no documentation)_
- `public void Move_SnapToObjects_RightEdgeLinesUpWithTheEdgeOfAnotherShape()` - _(no documentation)_
- `public void Move_SnapToObjects_ShowsAGuideWhileDraggingAndRemovesItOnRelease()` - _(no documentation)_
- `public void Move_Cancelled_RemovesTheGuides()` - _(no documentation)_
- `public void Move_Aborted_RemovesTheGuidesAndRestoresTheShape()` - _(no documentation)_
- `public void Move_ObjectTargetBeatsANearerGridLine()` - _(no documentation)_
- `public void Move_CtrlHeld_SuspendsSnappingAndShowsNoGuide()` - _(no documentation)_
- `public void Move_CtrlReleasedDuringTheDrag_SnapsAgainFromTheNextMove()` - _(no documentation)_
- `public void Move_SnapsToTheArtboardEdge()` - _(no documentation)_
- `public void Move_LockedShapeIsATarget_HiddenShapeIsNot()` - _(no documentation)_
- `public void Move_TheDraggedShapeIsNoTargetOfItself()` - _(no documentation)_
- `public void Move_RotatedShape_SnapsByTheBoundsOfItsOutline()` - _(no documentation)_
- `public void Move_OneUndoStepForTheWholeDrag()` - _(no documentation)_
- `public void Move_InsideAGroup_SnapsToTheSiblingsButNotToTheGroupBox()` - _(no documentation)_

## CanvasInteractionSnapNodeTests (class)

`public sealed class CanvasInteractionSnapNodeTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSnapNodeTests.cs:11-239`

_(no documentation)_

**Members**

- `public void Node_SnapToGrid_JumpsOntoTheLine()` - _(no documentation)_
- `public void Node_SnapToObjects_LinesUpWithANodeOfAnotherPath()` - _(no documentation)_
- `public void Node_SnapToObjects_LinesUpWithAnotherNodeOfTheSamePath()` - _(no documentation)_
- `public void Node_TheDraggedNodeAndTheOwnBoxAreNoTargets()` - _(no documentation)_
- `public void Node_SeveralNodes_MoveByTheSameSnappedDistance()` - _(no documentation)_
- `public void Node_ShiftAxisLock_StillWorksAfterSnapping()` - _(no documentation)_
- `public void Handle_SnapToGrid_TheEndOfTheHandleLandsOnTheLine()` - _(no documentation)_
- `public void Handle_TheNodeThatOwnsTheHandleIsNoTarget()` - _(no documentation)_
- `public void Node_CtrlSuspendsSnapping()` - _(no documentation)_
- `public void Node_ShowsAGuideWhileDraggingAndClearsItOnRelease()` - _(no documentation)_
- `public void Node_Aborted_RestoresTheNodesAndClearsTheGuides()` - _(no documentation)_
- `public void Node_IsOneUndoStep()` - _(no documentation)_
- `public void Bend_DoesNotSnap()` - _(no documentation)_

## CanvasInteractionSnapPenTests (class)

`public sealed class CanvasInteractionSnapPenTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSnapPenTests.cs:9-186`

_(no documentation)_

**Members**

- `public void Pen_SnapToGrid_NewPointsLandOnGridLines()` - _(no documentation)_
- `public void Pen_SnapToObjects_PointLinesUpWithAnotherShape()` - _(no documentation)_
- `public void Pen_SnapToObjects_PointLinesUpWithANodeOfTheSamePath()` - _(no documentation)_
- `public void Pen_ClickOnTheFirstNode_StillClosesThePath()` - _(no documentation)_
- `public void Pen_ClickOnTheLastNode_StillFinishesThePath()` - _(no documentation)_
- `public void Pen_DraggedHandleEnd_Snaps()` - _(no documentation)_
- `public void Pen_HoverPreview_ShowsTheSnappedPosition()` - _(no documentation)_
- `public void Pen_CtrlSuspendsSnapping()` - _(no documentation)_
- `public void Pen_BothSnapsOff_PlacesPointsWhereClicked()` - _(no documentation)_
- `public void Pen_Finished_RemovesTheGuides()` - _(no documentation)_
- `public void Pen_ContinuingAPath_SnapsToTheNodesOfThePathBeingDrawn()` - _(no documentation)_

## CanvasInteractionSnapResizeTests (class)

`public sealed class CanvasInteractionSnapResizeTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSnapResizeTests.cs:9-197`

_(no documentation)_

**Members**

- `public void Resize_CornerSnapsToTheGridOnBothAxes()` - _(no documentation)_
- `public void Resize_SideHandleSnapsOnlyItsOwnAxis()` - _(no documentation)_
- `public void Resize_SnapToObjects_EdgeLinesUpWithAnotherShape()` - _(no documentation)_
- `public void Resize_OppositeEdgesStayFixed()` - _(no documentation)_
- `public void Resize_KeepProportions_OnlyTheNearerAxisSnaps()` - _(no documentation)_
- `public void Resize_FromCenterWithAlt_StillWorksWithSnapping()` - _(no documentation)_
- `public void Resize_CtrlSuspendsSnapping()` - _(no documentation)_
- `public void Resize_RotatedFrame_DoesNotSnap()` - _(no documentation)_
- `public void Rotate_StillUsesTheFifteenDegreeSnapOnly()` - _(no documentation)_
- `public void Resize_ShowsAGuideWhileDraggingAndClearsItOnRelease()` - _(no documentation)_
- `public void Resize_Aborted_RestoresTheShapeAndRemovesTheGuides()` - _(no documentation)_
- `public void Resize_BothSnapsOff_BehavesAsBefore()` - _(no documentation)_

## CanvasInteractionSuspendSnapTests (class)

`public sealed class CanvasInteractionSuspendSnapTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionSuspendSnapTests.cs:7-56`

_(no documentation)_

**Members**

- `public void PointerMethods_WithoutTheArgument_DoNotSuspend()` - _(no documentation)_
- `public void PointerMethods_WithTheArgument_SuspendForThatEvent()` - _(no documentation)_
- `public void CanvasAreaViewModel_PassesTheArgumentToTheInteraction()` - _(no documentation)_

## CanvasInteractionTests (class)

`public class CanvasInteractionTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionTests.cs:11-1586`

_(no documentation)_

**Members**

- `public void Draw_Rectangle_AddsARectangleOnTheActiveLayer()` - _(no documentation)_
- `public void Draw_Ellipse_AddsAnEllipse()` - _(no documentation)_
- `public void Draw_AnyDragDirection_GivesTheNormalizedRectangle(double x1, double y1, double x2, double y2)` - _(no documentation)_
- `public void Draw_UsesTheCoreDefaultAppearanceAndANewId()` - _(no documentation)_
- `public void Draw_Twice_PutsTheNewShapeOnTop()` - _(no documentation)_
- `public void Draw_Finished_SelectsTheNewShapeAndKeepsTheTool()` - _(no documentation)_
- `public void Draw_InTheMiddleOfTheDrag_ShowsTheDraftOutsideTheDocument()` - _(no documentation)_
- `public void Draw_SmallerThanTwoScreenPixels_AddsNothing(double zoom, double width, double height)` - _(no documentation)_
- `public void Draw_ExactlyTwoScreenPixels_AddsTheShape(double zoom, double width, double height)` - _(no documentation)_
- `public void Draw_HiddenActiveLayer_CreatesNothing()` - _(no documentation)_
- `public void Draw_LockedActiveLayer_CreatesNothing()` - _(no documentation)_
- `public void Draw_LayerLockedDuringTheDrag_CreatesNothing()` - _(no documentation)_
- `public void Draw_OnTheOtherLayerWhenItIsActive_UsesThatLayer()` - _(no documentation)_
- `public void Draw_OutsideTheArtboard_IsCreatedAtTheGivenPosition()` - _(no documentation)_
- `public void Draw_ToolChangedDuringTheDrag_DropsTheDraftAndAddsNothing()` - _(no documentation)_
- `public void Cancel_DuringDrawing_DropsTheDraft()` - _(no documentation)_
- `public void OtherTools_Drag_DoNothing()` - _(no documentation)_
- `public void MoveAndRelease_WithoutPress_DoNothing()` - _(no documentation)_
- `public void Constructor_NullState_Throws()` - _(no documentation)_
- `public void Select_ClickOnOverlap_SelectsTheTopmostShape()` - _(no documentation)_
- `public void Select_ClickOnTheBackShapeOnly_SelectsIt()` - _(no documentation)_
- `public void Select_ClickInTheCornerOfAnEllipse_Misses()` - _(no documentation)_
- `public void Select_ClickOnEmptySpace_ClearsTheSelection()` - _(no documentation)_
- `public void Select_TopShapeInLockedLayer_SelectsTheUnlockedShapeBelow()` - _(no documentation)_
- `public void Select_OnlyLockedShapeUnderThePointer_ClearsTheSelection()` - _(no documentation)_
- `public void Select_ShapeInHiddenLayer_IsSkipped()` - _(no documentation)_
- `public void Move_DragSelectedShape_FollowsThePointerByTheSameDocumentDistance(double zoom)` - _(no documentation)_
- `public void Move_ManySmallMoves_DoNotDrift()` - _(no documentation)_
- `public void Move_OnlyThePositionChanges()` - _(no documentation)_
- `public void Move_EllipseKeepsItsType()` - _(no documentation)_
- `public void Move_PointerFarOutsideTheCanvas_StillFollows()` - _(no documentation)_
- `public void Move_PressOnEmptySpaceAndDrag_MovesNothing()` - _(no documentation)_
- `public void Move_ShapeInLockedLayer_IsNotMoved()` - _(no documentation)_
- `public void Move_Cancel_KeepsTheReachedPositionAndEndsTheDrag()` - _(no documentation)_
- `public void DeleteSelection_SelectedShape_RemovesItAndClearsTheSelection()` - _(no documentation)_
- `public void DeleteSelection_NothingSelected_DoesNothing()` - _(no documentation)_
- `public void Draw_Rectangle_IsOneStepOfTheRightType()` - _(no documentation)_
- `public void Draw_Ellipse_IsOneStepOfTheRightType()` - _(no documentation)_
- `public void Draw_TooSmallOrBlockedOrCancelled_IsNoStep()` - _(no documentation)_
- `public void Move_ManyPointerMoves_AreOneMoveStep_AndUndoGoesBackToTheStart()` - _(no documentation)_
- `public void Move_ClickWithoutMovement_IsNoStep_AndKeepsTheDocumentInstance()` - _(no documentation)_
- `public void Move_PressOnEmptySpaceAndDrag_IsNoStep()` - _(no documentation)_
- `public void Move_CancelAfterMovement_IsOneStepWithTheReachedPosition()` - _(no documentation)_
- `public void Move_ToolChangeAfterMovement_IsOneStep()` - _(no documentation)_
- `public void Move_CancelWithoutMovement_IsNoStep()` - _(no documentation)_
- `public void Delete_IsOneStep_AndUndoBringsTheShapeBack()` - _(no documentation)_
- `public void Delete_WithoutSelection_IsNoStep()` - _(no documentation)_
- `public void DragFlag_IsSetDuringEveryDragAndClearedAtTheEnd()` - _(no documentation)_
- `public void Undo_DuringADrag_IsRefused()` - _(no documentation)_
- `public void ShiftClick_AddsAndRemovesShapes_AndMovesNothing()` - _(no documentation)_
- `public void ShiftPress_OnASelectedShape_RemovesItAndADragAfterwardsMovesNothing()` - _(no documentation)_
- `public void ClickOnEmptySpace_ClearsTheSelection_ButShiftClickKeepsIt()` - _(no documentation)_
- `public void ClickOnAnUnselectedShape_SelectsOnlyIt()` - _(no documentation)_
- `public void PressOnASelectedShape_KeepsTheSelection_AndMovesAllOfThemAsOneStep()` - _(no documentation)_
- `public void ClickOnASelectedShape_WithoutMovement_MakesNoStep_AndKeepsTheOthers()` - _(no documentation)_
- `public void MovingBackToTheStart_RestoresThePositionsWithoutAStep()` - _(no documentation)_
- `public void MovingSeveralShapes_UsesDocumentUnits_AtAnyZoom(double zoom)` - _(no documentation)_
- `public void SelectionBox_SelectsTouchedShapes_AndShowsTheBoxWhileDragging()` - _(no documentation)_
- `public void SelectionBox_DraggedBackwards_Works()` - _(no documentation)_
- `public void SelectionBox_WithShift_AddsToTheSelection()` - _(no documentation)_
- `public void SelectionBox_WithoutShift_ReplacesTheSelection()` - _(no documentation)_
- `public void TinyBox_IsAClick_ThatClearsTheSelection()` - _(no documentation)_
- `public void TinyBox_IsMeasuredInScreenPixels()` - _(no documentation)_
- `public void SelectionBox_SkipsHiddenAndLockedLayers()` - _(no documentation)_
- `public void ClickOnAShapeOfALockedLayer_ActsLikeEmptySpace()` - _(no documentation)_
- `public void CancelAndToolChange_DuringABox_DropTheBox()` - _(no documentation)_
- `public void CancelDuringAMoveOfSeveralShapes_KeepsTheReachedPositionAsOneStep()` - _(no documentation)_
- `public void SelectionChanges_CreateNoHistorySteps()` - _(no documentation)_
- `public void ResizeDrag_BottomRight_ChangesTheSizeAsOneStep_AndUndoRestores()` - _(no documentation)_
- `public void Press_ByTouch_FifteenPixelsFromAHandle_StartsAResize()` - _(no documentation)_
- `public void Press_ByMouseOrPen_FifteenPixelsFromAHandle_DoesNotGrabIt(int deviceType)` - _(no documentation)_
- `public void Press_ByTouch_UsesTheConfiguredGrabSize()` - _(no documentation)_
- `public void Press_ByTouch_InTheMiddleOfAShape_MovesItInsteadOfResizing()` - _(no documentation)_
- `public void Abort_DuringDrawing_DropsTheDraftAndRecordsNothing()` - _(no documentation)_
- `public void Abort_DuringAMove_PutsTheDocumentBackAndRecordsNothing()` - _(no documentation)_
- `public void Abort_DuringAResize_PutsTheDocumentBackAndRecordsNothing()` - _(no documentation)_
- `public void Abort_DuringARotate_PutsTheDocumentBackAndRecordsNothing()` - _(no documentation)_
- `public void Abort_DuringAMarquee_DropsTheBoxAndKeepsTheSelection()` - _(no documentation)_
- `public void Abort_WithoutADrag_DoesNothing()` - _(no documentation)_
- `public void Abort_ThenANewDrag_WorksAsUsual()` - _(no documentation)_
- `public void Cancel_AfterAMove_StillKeepsTheReachedPosition()` - _(no documentation)_
- `public void ResizeDrag_AnEdgeHandle_ChangesOnlyOneSide()` - _(no documentation)_
- `public void ResizeDrag_PressedAFewPixelsOffTheHandle_DoesNotJump()` - _(no documentation)_
- `public void ResizeDrag_ShiftKeepsTheRatio_AltResizesAroundTheCenter()` - _(no documentation)_
- `public void ResizeDrag_PastTheOppositeEdge_Flips()` - _(no documentation)_
- `public void ResizeDrag_OfARotatedShape_FollowsTheTurnedFrame()` - _(no documentation)_
- `public void ResizeDrag_OfSeveralShapes_ScalesThemTogether()` - _(no documentation)_
- `public void RotateDrag_TheHandleFollowsThePointer_AsOneStep()` - _(no documentation)_
- `public void RotateDrag_ShiftSnapsToFifteenDegrees_AndAStartAngleIsRespected()` - _(no documentation)_
- `public void RotateDrag_OfSeveralShapes_TurnsThemAroundTheFrameCenter()` - _(no documentation)_
- `public void ClickOnAHandle_WithoutMovement_MakesNoStep()` - _(no documentation)_
- `public void HandleHit_WinsOverAShapeBelow()` - _(no documentation)_
- `public void HandleSize_IsConstantOnTheScreen_SoItIsGrabbableAtLowZoom()` - _(no documentation)_
- `public void CancelOrToolChange_DuringAResize_KeepTheReachedStateAsOneStep()` - _(no documentation)_
- `public void HoverHandle_OnlyWithoutADragAndWithTheSelectTool()` - _(no documentation)_
- `public void DeleteSelection_OfSeveralShapes_IsOneStep_AndClearsTheSelection()` - _(no documentation)_
- `public void DeleteSelection_WithoutSelection_DoesNothing()` - _(no documentation)_
- `public void Draw_WithShift_MakesASquare_InEveryDragDirection()` - _(no documentation)_
- `public void Draw_WithShift_MakesACircle()` - _(no documentation)_
- `public void Draw_WithAlt_UsesThePressPointAsTheCenter()` - _(no documentation)_
- `public void Draw_WithShiftAndAlt_MakesASquareAroundTheCenter()` - _(no documentation)_
- `public void Draw_ModifiersCanChangeDuringTheDrag_AndTheReleaseDecides()` - _(no documentation)_

## CanvasInteractionTextTests (class)

`public class CanvasInteractionTextTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionTextTests.cs:11-494`

_(no documentation)_

**Members**

- `public void Click_OnEmptyCanvas_StartsEditingANewPointTextAndLeavesTheDocumentAlone()` - _(no documentation)_
- `public void Drag_OnEmptyCanvas_StartsEditingANewAreaTextWithTheDraggedBox()` - _(no documentation)_
- `public void Drag_FromTheBottomRightToTheTopLeft_UsesTheSameBox()` - _(no documentation)_
- `public void Drag_BelowTheClickThreshold_IsAPointText()` - _(no documentation)_
- `public void Drag_WhileDragging_ShowsTheBoxAsTheSelectionBox()` - _(no documentation)_
- `public void Drag_WithSnapToGrid_SnapsTheCorners()` - _(no documentation)_
- `public void Click_WithSnapToGrid_SnapsThePosition()` - _(no documentation)_
- `public void NewText_UsesTheRememberedFormatAndTheCurrentFillWithoutAStroke()` - _(no documentation)_
- `public void Commit_NewTextWithContent_CreatesItSelectsItAndMeasuresItsBox()` - _(no documentation)_
- `public void Commit_NewTextThatStaysEmpty_LeavesNothingBehind()` - _(no documentation)_
- `public void Commit_NewText_IsOneUndoStepThatRemovesTheWholeText()` - _(no documentation)_
- `public void Commit_AreaText_KeepsTheDraggedBox()` - _(no documentation)_
- `public void Press_OnAText_EditsItAndSelectsIt()` - _(no documentation)_
- `public void Commit_ExistingTextWithOtherContent_ReplacesItAsOneStepAndKeepsTheFormat()` - _(no documentation)_
- `public void Commit_ExistingTextUnchanged_MakesNoStep()` - _(no documentation)_
- `public void Commit_ExistingTextErased_RemovesIt()` - _(no documentation)_
- `public void Press_OnALockedText_DoesNothing()` - _(no documentation)_
- `public void Press_OnAHiddenText_StartsANewTextInstead()` - _(no documentation)_
- `public void Press_OnAShape_StartsANewTextOnTopOfIt()` - _(no documentation)_
- `public void Press_InALockedLayer_CreatesNothing()` - _(no documentation)_
- `public void Press_WhileEditing_CommitsTheTextAndStartsAnother()` - _(no documentation)_
- `public void Press_WithTheSelectToolWhileEditing_CommitsTheText()` - _(no documentation)_
- `public void ChoosingAnotherTool_WhileEditing_CommitsTheText()` - _(no documentation)_
- `public void Undo_WhileEditingAnExistingText_EndsTheEditingWhenTheTextIsGone()` - _(no documentation)_
- `public void ReplaceDocument_WhileEditing_DropsTheEditing()` - _(no documentation)_
- `public void CommitTextEdit_WithoutEditing_DoesNothing()` - _(no documentation)_
- `public void CanvasArea_HiddenShapeId_IsTheTextThatIsEdited()` - _(no documentation)_
- `public void CanvasArea_HiddenShapeId_IsNullForANewText()` - _(no documentation)_
- `public void DoubleClick_WithTheSelectToolOnAText_StartsEditingIt()` - _(no documentation)_
- `public void DoubleClick_WithTheSelectToolOnAText_ThenTyping_ReplacesTheContent()` - _(no documentation)_
- `public void DoubleClick_WithTheSelectToolOnARectangle_DoesNotStartEditing()` - _(no documentation)_
- `public void DoubleClick_WithTheSelectToolOnALockedText_DoesNotStartEditing()` - _(no documentation)_
- `public void DoubleClick_OnATextInsideAGroup_EntersTheGroupFirstAndEditsOnTheNextDoubleClick()` - _(no documentation)_
- `public void DoubleClick_OnAnotherTextWhileEditing_CommitsTheFirstAndEditsTheSecond()` - _(no documentation)_

## CanvasInteractionToolSelectionTests (class)

`public sealed class CanvasInteractionToolSelectionTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionToolSelectionTests.cs:10-84`

_(no documentation)_

**Members**

- `public void ToolChange_Selection_IsKeptOnlyIfTheToolCanWorkOnIt(object value, string shape, bool kept)` - _(no documentation)_
- `public void ToolChange_FromAPenDrawingToRectangle_FinishesThePathAndSelectsNothing()` - _(no documentation)_

## CanvasInteractionWidthTests (class)

`public class CanvasInteractionWidthTests`

Source: `tests/PressToShape.App.Tests/CanvasInteractionWidthTests.cs:10-162`

_(no documentation)_

**Members**

- `public void DragFromTheLine_AddsAPointWithTheDraggedWidthAsOneStep()` - _(no documentation)_
- `public void DragFromTheLine_WithThePropertiesPanel_ShowsTheNewPoint(double x)` - _(no documentation)_
- `public void ClickOnTheLine_AddsNothing()` - _(no documentation)_
- `public void DragAHandle_ChangesTheWidthByTheMovement()` - _(no documentation)_
- `public void DragAHandleOfAZeroWidth_GrabsItAtTheMinimumDistance()` - _(no documentation)_
- `public void DragThePoint_MovesItAlongTheLine()` - _(no documentation)_
- `public void Abort_RestoresTheLine()` - _(no documentation)_
- `public void Delete_RemovesTheSelectedPointAndKeepsTheShape()` - _(no documentation)_
- `public void DragOnARectangleWithoutStroke_ConvertsItAndAddsAStrokeInOneStep()` - _(no documentation)_

## CanvasMappingTests (class)

`public class CanvasMappingTests`

Source: `tests/PressToShape.App.Tests/CanvasMappingTests.cs:6-45`

_(no documentation)_

**Members**

- `public void ToDocument_KnownValues_ReturnsDocumentPosition(double screen, double origin, double zoom, double expected)` - _(no documentation)_
- `public void ToScreen_KnownValues_ReturnsScreenPosition(double value, double origin, double zoom, double expected)` - _(no documentation)_
- `public void ToScreenThenToDocument_AnyZoomAndOrigin_ReturnsTheStart(double zoom, double origin)` - _(no documentation)_

## CanvasSceneClipGroupTests (class)

`public class CanvasSceneClipGroupTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneClipGroupTests.cs:10-59`

_(no documentation)_

**Members**

- `public void Build_ClipGroup_SplitsTheBaseAroundTheContent()` - _(no documentation)_
- `public void Build_GroupBase_SplitsEveryPart()` - _(no documentation)_
- `public void Build_HiddenContent_StillDrawsTheBase()` - _(no documentation)_
- `public void Build_HiddenBase_GivesNoEntry()` - _(no documentation)_

## CanvasSceneGeneratorTests (class)

`public class CanvasSceneGeneratorTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneGeneratorTests.cs:10-55`

_(no documentation)_

**Members**

- `public void Build_Generator_DrawsTheCopiesOnly()` - _(no documentation)_
- `public void Build_Entered_DrawsFadedCopiesAndThenTheSources()` - _(no documentation)_
- `public void Build_Faded_PutsTheCopiesInOneLayer()` - _(no documentation)_

## CanvasSceneGroupTests (class)

`public class CanvasSceneGroupTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneGroupTests.cs:10-115`

_(no documentation)_

**Members**

- `public void Build_Groups_AreFlattenedInDrawingOrder()` - _(no documentation)_
- `public void Build_HiddenShapeHiddenGroupAndItsChildren_AreLeftOut()` - _(no documentation)_
- `public void Build_HiddenGroupFlagDoesNotChangeTheChildrensOwnFlag_ButTheyAreStillLeftOut()` - _(no documentation)_
- `public void Build_LockedShapesAndGroups_AreDrawn()` - _(no documentation)_
- `public void Build_NoEnteredGroup_DimsNothing()` - _(no documentation)_
- `public void Build_EnteredGroup_DimsEverythingOutsideIt()` - _(no documentation)_
- `public void Build_EnteredNestedGroup_DimsSiblingsOfItsParentsToo()` - _(no documentation)_
- `public void Build_EnteredOuterGroup_DimsNothingInsideIt()` - _(no documentation)_
- `public void Build_RotatedLeafInGroup_KeepsItsRotationAndPosition()` - _(no documentation)_

## CanvasSceneLiveShapeTests (class)

`public class CanvasSceneLiveShapeTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneLiveShapeTests.cs:12-103`

_(no documentation)_

**Members**

- `public void Build_LiveShape_IsOneEvenOddPathWithTheLiveShapesFill()` - _(no documentation)_
- `public void Build_LiveShapeWithEmptyResult_DrawsNothing()` - _(no documentation)_
- `public void Build_HiddenLiveShape_DrawsNothing()` - _(no documentation)_
- `public void Build_LiveShapeWithResults_UsesTheService()` - _(no documentation)_
- `public void Build_LiveShapeOutsideTheEnteredGroup_IsDimmed()` - _(no documentation)_
- `public void Build_LiveShapeInsideAGroup_IsDrawnAmongItsSiblings()` - _(no documentation)_
- `public void State_DocumentWithoutTheLiveShape_ForgetsItsResult()` - _(no documentation)_

## CanvasSceneMaskTests (class)

`public class CanvasSceneMaskTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneMaskTests.cs:11-61`

_(no documentation)_

**Members**

- `public void Build_Clipping_PaintsMaskSolid()` - _(no documentation)_
- `public void Build_Opacity_KeepsMaskPaint()` - _(no documentation)_
- `public void Build_HiddenMask_HasNoMask()` - _(no documentation)_
- `public void Build_MaskGroupInMirror_GivesEntriesForBothSides()` - _(no documentation)_

## CanvasScenePathTests (class)

`public class CanvasScenePathTests`

Source: `tests/PressToShape.App.Tests/CanvasScenePathTests.cs:10-123`

_(no documentation)_

**Members**

- `public void BuildShape_Path_PutsTheBoxAndTheNodesInScreenPixels(double zoom)` - _(no documentation)_
- `public void BuildShape_ClosedPath_CarriesTheClosedFlagAndTheFillRule()` - _(no documentation)_
- `public void BuildShape_RotatedPathWithAStroke_CarriesRotationAndAppearance()` - _(no documentation)_
- `public void BuildShape_StraightHorizontalPath_HasZeroHeightAndFiniteNodes()` - _(no documentation)_
- `public void BuildShape_RectangleAndEllipse_HaveNoPathData()` - _(no documentation)_
- `public void Build_PathInAGroup_IsFlattenedLikeOtherShapes()` - _(no documentation)_
- `public void Build_HiddenPath_IsLeftOut()` - _(no documentation)_

## CanvasSceneRoundedTests (class)

`public class CanvasSceneRoundedTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneRoundedTests.cs:7-61`

_(no documentation)_

**Members**

- `public void BuildShape_SquareRectangle_HasNoCorners()` - _(no documentation)_
- `public void BuildShape_RoundedRectangle_ScalesTheRadiiByTheZoom()` - _(no documentation)_
- `public void BuildShape_RadiusAboveTheLimit_IsPassedLimited()` - _(no documentation)_
- `public void BuildShape_FlatRectangle_HasNoCorners()` - _(no documentation)_
- `public void BuildShape_EllipseAndPath_HaveNoCorners()` - _(no documentation)_
- `public void BuildShape_RotatedRoundedRectangle_KeepsTheRotationAndTheRadii()` - _(no documentation)_

## CanvasSceneTests (class)

`public class CanvasSceneTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneTests.cs:10-261`

_(no documentation)_

**Members**

- `public void Build_NoShapes_ReturnsEmptyList()` - _(no documentation)_
- `public void Build_NullDocument_Throws()` - _(no documentation)_
- `public void Build_ShapesInTwoLayers_AreOrderedBottomLayerFirstThenBottomShapeFirst()` - _(no documentation)_
- `public void Build_HiddenLayer_IsSkippedAndComesBackWhenShownAgain()` - _(no documentation)_
- `public void Build_LockedLayer_IsDrawn()` - _(no documentation)_
- `public void Build_EmptyLayerBetweenFilledLayers_DrawsOnlyTheShapes()` - _(no documentation)_
- `public void Build_Zoom_ScalesPositionAndSizeFromTheOrigin(double zoom, double originX, double originY, double x, double y, double expectedWidth, double expectedHeight)` - _(no documentation)_
- `public void BuildShape_CapAndJoin_ArePassedOn()` - _(no documentation)_
- `public void Build_StrokeWidth_IsScaledWithTheZoom()` - _(no documentation)_
- `public void Build_NoFill_StaysNull()` - _(no documentation)_
- `public void Build_NoStroke_GivesNullStrokeAndZeroWidth()` - _(no documentation)_
- `public void Build_StrokeWidthZero_GivesNullStroke()` - _(no documentation)_
- `public void Build_OpacityAndAlpha_ArePassedThrough()` - _(no documentation)_
- `public void Build_RectangleAndEllipse_GetTheirTypes()` - _(no documentation)_
- `public void Build_ZeroSizeShape_IsKept()` - _(no documentation)_
- `public void Build_ShapeOutsideTheArtboard_IsKept()` - _(no documentation)_
- `public void Build_SameDocumentTwice_DoesNotChangeTheDocument()` - _(no documentation)_
- `public void BuildShape_ShapeInDocument_EqualsTheMatchingBuildEntry()` - _(no documentation)_
- `public void BuildShape_NullShape_Throws()` - _(no documentation)_
- `public void BuildShape_PassesTheRotationThrough_AndUprightShapesHaveNone()` - _(no documentation)_
- `public void Build_PassesTheRotationOfEveryShape_AndKeepsTheBoxUnturned()` - _(no documentation)_

## CanvasSceneTextTests (class)

`public class CanvasSceneTextTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneTextTests.cs:11-186`

_(no documentation)_

**Members**

- `public void Build_Text_IsATextShapeWithItsBoxAndLines()` - _(no documentation)_
- `public void Build_Zoom_ScalesTheBoxTheLinesAndTheFont()` - _(no documentation)_
- `public void Build_Zoom_KeepsTheLineBreaksOfTheDocument()` - _(no documentation)_
- `public void Build_LineX_FollowsTheAlignmentAndTheZoom()` - _(no documentation)_
- `public void Build_RotatedText_PassesTheRotationThrough()` - _(no documentation)_
- `public void Build_AppearanceOfTheText_IsUsedLikeForOtherShapes()` - _(no documentation)_
- `public void Build_HiddenText_IsLeftOut()` - _(no documentation)_
- `public void Build_TextThatIsBeingEdited_IsLeftOutWhenItIsTheHiddenShape()` - _(no documentation)_
- `public void Build_TextOutsideTheEnteredGroup_IsDimmed()` - _(no documentation)_
- `public void Build_TextInsideAGroup_IsFlattenedAndDrawn()` - _(no documentation)_
- `public void Build_EmptyText_HasNoLines()` - _(no documentation)_
- `public void Build_WithoutAMeasurer_TextHasNoLines()` - _(no documentation)_
- `public void BuildShape_OtherShapes_HaveNoText()` - _(no documentation)_

## CanvasSceneWidthTests (class)

`public class CanvasSceneWidthTests`

Source: `tests/PressToShape.App.Tests/CanvasSceneWidthTests.cs:8-29`

_(no documentation)_

**Members**

- `public void BuildShape_WidthPoints_GivesScaledPiecesRelativeToTheBox()` - _(no documentation)_
- `public void BuildShape_EvenStroke_HasNoPieces()` - _(no documentation)_

## ClipGroupEditingTests (class)

`public class ClipGroupEditingTests`

Source: `tests/PressToShape.App.Tests/ClipGroupEditingTests.cs:10-110`

_(no documentation)_

**Members**

- `public ClipGroupEditingTests()` - _(no documentation)_
- `public void WithDrawnShape_Entered_AddsOnTop()` - _(no documentation)_
- `public void Nudge_Group_MovesBaseAndContent()` - _(no documentation)_
- `public void CanMoveAbove_Base_IsTrueForContentOnly()` - _(no documentation)_
- `public void Outlines_ClipGroup_HasNone(bool entered)` - _(no documentation)_
- `public Task MakeAsync_Base_MakesClipGroupAsOneStep()` - _(no documentation)_
- `public void ObjectList_ClipGroup_HasItsNameAndMarksTheBase()` - _(no documentation)_
- `public void MaskPanel_ClipGroup_IsNotShown()` - _(no documentation)_

## ColorEditorViewTests (class)

`public class ColorEditorViewTests`

Source: `tests/PressToShape.App.Tests/ColorEditorViewTests.cs:15-78`

_(no documentation)_

**Members**

- `public void SwatchTab_ShowsTheDrawingPaletteAndAppliesAClick(string opener)` - _(no documentation)_
- `public void SwatchTab_EmptyPalette_SaysSo()` - _(no documentation)_
- `public void Swatches_None_HidesTheTab()` - _(no documentation)_

## ColorFieldViewModelTests (class)

`public class ColorFieldViewModelTests`

Source: `tests/PressToShape.App.Tests/ColorFieldViewModelTests.cs:9-287`

_(no documentation)_

**Members**

- `public void BeginUpdatesEnd_PreviewEachChange_AndCommitOnce()` - _(no documentation)_
- `public void BeginAndEndWithoutChange_CommitNothing()` - _(no documentation)_
- `public void EndEdit_OnlyOnce_AndASecondSessionCommitsAgain()` - _(no documentation)_
- `public void Update_WithoutBeginEdit_IsIgnored()` - _(no documentation)_
- `public void SetNone_AndSetColor_ApplyAtOnce()` - _(no documentation)_
- `public void ToggleNone_RemovesTheColor_AndGivesTheShownColorBack()` - _(no documentation)_
- `public void ToggleNone_OnAMixedField_RemovesTheColors()` - _(no documentation)_
- `public void NoneFromTheShapes_ShowsNoColor_ButKeepsAStartValueForThePicker()` - _(no documentation)_
- `public void Mixed_ShowsNoColor_AndTheFirstUpdateMakesItAColor()` - _(no documentation)_
- `public void Update_WithTheShownStartColorOnANoneField_IsIgnored_ButANewColorMakesItAColor()` - _(no documentation)_
- `public void IsNone_IsFalseWhileDisabled()` - _(no documentation)_
- `public void IsNone_IsTrueOnlyWithoutColorAndNotMixed()` - _(no documentation)_
- `public void Update_OnANoneField_MakesItAColor()` - _(no documentation)_
- `public void Values_RefreshWhenNotEditing_AndAreKeptWhileEditing()` - _(no documentation)_
- `public void Disabled_IgnoresEditsAndSettings()` - _(no documentation)_
- `public void AlphaIsPartOfTheColor()` - _(no documentation)_
- `public void NotifiesPropertyChanges()` - _(no documentation)_
- `public void Constructor_NullDelegates_Throw()` - _(no documentation)_

## ColorHexInputTests (class)

`public class ColorHexInputTests`

Source: `tests/PressToShape.App.Tests/ColorHexInputTests.cs:11-41`

_(no documentation)_

**Members**

- `public void Convert_ColorWithAlpha_WritesRrggbbaaWithoutTheHash()` - _(no documentation)_
- `public void ConvertBack_EightDigits_ReadsTheAlphaLast()` - _(no documentation)_
- `public void ConvertBack_SixDigits_IsOpaque()` - _(no documentation)_
- `public void ConvertBack_InvalidText_IsNotAColor(string text)` - _(no documentation)_

## ColorPickerPopupTests (class)

`public class ColorPickerPopupTests`

Source: `tests/PressToShape.App.Tests/ColorPickerPopupTests.cs:14-52`

_(no documentation)_

**Members**

- `public void Popup_FromTheToolColumnAndFromProperties_IsTheSame(string square, string row)` - _(no documentation)_

## CommandRunnerTests (class)

`public sealed class CommandRunnerTests`

Source: `tests/PressToShape.App.Tests/CommandRunnerTests.cs:11-97`

_(no documentation)_

**Members**

- `public Task RunAsync_Success_IsOneStepBetweenTheHooksAndSelectsTheShapes()` - _(no documentation)_
- `public Task RunAsync_Failure_ExplainsItAndChangesNothing(PathOperationFailure failure, string message)` - _(no documentation)_
- `public Task RunAsync_ThrowingOperation_CountsAsFailed()` - _(no documentation)_
- `public Task RunAsync_InBackground_IsBusyUntilTheWorkEnds()` - _(no documentation)_
- `public Task RunAsync_DocumentChangedMeanwhile_DropsTheResult()` - _(no documentation)_

## CompoundPathNodeToolTests (class)

`public class CompoundPathNodeToolTests`

Source: `tests/PressToShape.App.Tests/CompoundPathNodeToolTests.cs:10-204`

_(no documentation)_

**Members**

- `public void SetType_NodesOfTwoSubPaths_ChangesBothInOneStep()` - _(no documentation)_
- `public void Nudge_NodeOfSecondSubPath_MovesOnlyThatNode()` - _(no documentation)_
- `public void DeleteSelected_NodeOfFirstSubPath_KeepsBothSubPaths()` - _(no documentation)_
- `public void DeleteSelected_NodeOfATwoNodeSubPath_RemovesThatSubPath()` - _(no documentation)_
- `public void DeleteSelected_ThenUndo_BringsTheSubPathBack()` - _(no documentation)_
- `public void CanChangeSegment_NeighborsInOneSubPath_IsTrue()` - _(no documentation)_
- `public void CanChangeSegment_LastNodeOfOneSubPathAndFirstOfTheNext_IsFalse()` - _(no documentation)_
- `public void CanChangeSegment_ClosingSegmentOfAClosedSubPath_IsTrue()` - _(no documentation)_
- `public void CurveSelectedSegment_SegmentOfSecondSubPath_GivesThatSegmentHandles()` - _(no documentation)_
- `public void VisibleHandles_NodeAtTheEndOfFirstSubPath_DoesNotReachIntoTheNext()` - _(no documentation)_
- `public void PenContinue_OnTheEndOfSecondSubPath_AppendsThereAndKeepsTheFirstSubPath()` - _(no documentation)_
- `public void BuildShape_Ring_HasTwoSubPathsAndTheFillRule()` - _(no documentation)_

## CoreColorConverterTests (class)

`public class CoreColorConverterTests`

Source: `tests/PressToShape.App.Tests/CoreColorConverterTests.cs:11-67`

_(no documentation)_

**Members**

- `public void Convert_KeepsAllChannelsIncludingAlpha()` - _(no documentation)_
- `public void ConvertBack_KeepsAllChannelsIncludingAlpha()` - _(no documentation)_
- `public void RoundTrip_EveryAlphaAndSampleColors_IsLossless()` - _(no documentation)_
- `public void WrongInput_GivesNull()` - _(no documentation)_
- `public void BrushConverter_MakesASolidBrushWithTheColor()` - _(no documentation)_
- `public void BrushConverter_DoesNotConvertBack()` - _(no documentation)_

## CountStepperTests (class)

`public class CountStepperTests`

Source: `tests/PressToShape.App.Tests/CountStepperTests.cs:10-162`

_(no documentation)_

**Members**

- `public void Refresh_Grid_HasColumnsBelowAndRowsAtTheRight()` - _(no documentation)_
- `public void Refresh_CircleAndScatter_HaveOneStepper(object layout, string count)` - _(no documentation)_
- `public void Refresh_OtherTool_HidesTheSteppers()` - _(no documentation)_
- `public void Refresh_ChangedRadius_MovesTheStepperOnlyWithTheBox()` - _(no documentation)_
- `public void Step_Click_ChangesTheCountAsOneStep(bool shift, int expected)` - _(no documentation)_
- `public void Step_Rows_UpAddsAndKeepsTheFirstCopy()` - _(no documentation)_
- `public void Step_AtOne_CannotDecrease()` - _(no documentation)_
- `public void Refresh_GridAtTheCopyLimit_CannotIncrease()` - _(no documentation)_
- `public void Hold_ManyRepeats_GetsFasterAndIsOneStep()` - _(no documentation)_
- `public void Hold_Escape_PutsTheCountBackAndRecordsNothing()` - _(no documentation)_

## CountStepperViewTests (class)

`public class CountStepperViewTests`

Source: `tests/PressToShape.App.Tests/CountStepperViewTests.cs:20-131`

_(no documentation)_

**Members**

- `public void Click_OnAnArrow_ChangesTheCountKeepsTheSelectionAndIsOneStep()` - _(no documentation)_
- `public void Press_OnAnArrow_HoldsUntilTheRelease()` - _(no documentation)_
- `public void Arrows_HaveTheirIcons()` - _(no documentation)_
- `public void Release_AfterTheArrowReachedItsLimit_EndsTheHold()` - _(no documentation)_
- `public void Press_OnTheNumber_DoesNotReachTheCanvas()` - _(no documentation)_

## CrashAnnouncementTests (class)

`public class CrashAnnouncementTests`

Source: `tests/PressToShape.App.Tests/CrashAnnouncementTests.cs:14-122`

_(no documentation)_

**Members**

- `public Task Start_AfterACrash_TellsOfItBeforeTheNewDocumentDialog()` - _(no documentation)_
- `public Task Start_WithoutACrash_ShowsNoMessage()` - _(no documentation)_
- `public Task Start_CopyRestored_TellsOfTheCrashAfterTheRecovery()` - _(no documentation)_
- `public Task Start_LeftDuringRecovery_KeepsTheReportForTheNextStart()` - _(no documentation)_
- `public Task Start_MessageFails_GoesOn()` - _(no documentation)_
- `public Task TabletStart_AfterACrash_TellsOfItOverTheGallery()` - _(no documentation)_

## CrashReportStoreTests (class)

`public sealed class CrashReportStoreTests : IDisposable`

Source: `tests/PressToShape.App.Tests/CrashReportStoreTests.cs:10-116`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void TakeUnannounced_NoFolder_IsNull()` - _(no documentation)_
- `public void TakeUnannounced_Crashes_GivesTheNewestOnce()` - _(no documentation)_
- `public void TakeUnannounced_BackgroundError_IsNotAnnounced()` - _(no documentation)_
- `public void TakeUnannounced_NewestIsEmptyOrTooLarge_GivesAnOlderOne()` - _(no documentation)_
- `public void TakeUnannounced_CutOffWrite_IsRemoved()` - _(no documentation)_
- `public void Write_MoreThanFive_KeepsTheNewest()` - _(no documentation)_
- `public Task Write_AtTheSameTime_LeavesWholeReports()` - _(no documentation)_
- `public void Write_FolderCannotBeMade_DoesNotThrow()` - _(no documentation)_

## CrashReportTextTests (class)

`public sealed class CrashReportTextTests`

Source: `tests/PressToShape.App.Tests/CrashReportTextTests.cs:8-97`

_(no documentation)_

**Members**

- `public void Scrub_Message_HidesPathsAndFileNames(string home, string message, string expected)` - _(no documentation)_
- `public void Scrub_StackTrace_KeepsOnlyTheSourceFileName(string line, string expected)` - _(no documentation)_
- `public void Scrub_HomeFolder_IsNotReplacedInsideALongerName()` - _(no documentation)_
- `public void Build_HoldsVersionSystemTimeAndTheExceptionChain()` - _(no documentation)_
- `public void Build_ThrownException_KeepsTheMethodName()` - _(no documentation)_
- `public void Build_VeryDeepChain_IsCutOff()` - _(no documentation)_

## CrashReportViewModelTests (class)

`public class CrashReportViewModelTests`

Source: `tests/PressToShape.App.Tests/CrashReportViewModelTests.cs:12-107`

_(no documentation)_

**Members**

- `public Task Copy_TellsHowItWent(bool succeeds, string status)` - _(no documentation)_
- `public Task OpenFolder_OpensTheFolderOfTheReports(bool succeeds, string? status)` - _(no documentation)_
- `public void Share_HandsOverTheReport(bool succeeds, string? status)` - _(no documentation)_
- `public void Actions_WithASharer_OfferShareInsteadOfTheFolder()` - _(no documentation)_
- `public void Close_AsksToClose()` - _(no documentation)_

## CrashReportViewTests (class)

`public sealed class CrashReportViewTests`

Source: `tests/PressToShape.App.Tests/CrashReportViewTests.cs:12-45`

_(no documentation)_

**Members**

- `public void Window_Close_ClosesTheWindow()` - _(no documentation)_
- `public Task Overlay_IsOpenUntilTheMessageAsksToClose()` - _(no documentation)_

## CrashReporterTests (class)

`public sealed class CrashReporterTests`

Source: `tests/PressToShape.App.Tests/CrashReporterTests.cs:7-43`

_(no documentation)_

**Members**

- `public void Crashed_Error_IsStoredAsEndingTheApp()` - _(no documentation)_
- `public void Background_Error_IsStoredAsNotEndingTheApp()` - _(no documentation)_
- `public void Crashed_SameErrorTwice_IsStoredOnce()` - _(no documentation)_

## CropControlTests (class)

`public class CropControlTests`

Source: `tests/PressToShape.App.Tests/CropControlTests.cs:15-46`

_(no documentation)_

**Members**

- `public void Bar_IsShownInCropModeAndItsButtonsEndIt()` - _(no documentation)_

## CropSessionTests (class)

`public class CropSessionTests`

Source: `tests/PressToShape.App.Tests/CropSessionTests.cs:9-228`

_(no documentation)_

**Members**

- `public CropSessionTests()` - _(no documentation)_
- `public void BeginCrop_WithoutOneImage_DoesNothing()` - _(no documentation)_
- `public void Drag_Corner_MovesTheFrameAndLeavesTheDocument(bool touch)` - _(no documentation)_
- `public void Drag_Side_MovesOneEdge()` - _(no documentation)_
- `public void Drag_PastThePicture_StaysInside()` - _(no documentation)_
- `public void Drag_PastTheOtherEdge_LeavesOnePixel()` - _(no documentation)_
- `public void Drag_FlippedImage_MovesTheMirroredEdge()` - _(no documentation)_
- `public void Drag_RotatedImage_FollowsTheTurnedHandles()` - _(no documentation)_
- `public void Confirm_AppliesOneStepThatUndoes()` - _(no documentation)_
- `public void Crop_Again_CanShowTheWholePicture()` - _(no documentation)_
- `public void Confirm_WithoutAChange_AddsNoStep()` - _(no documentation)_
- `public void Cancel_ChangesNothing()` - _(no documentation)_
- `public void Abort_DuringADrag_RestoresTheFrame()` - _(no documentation)_
- `public void Press_AwayFromTheHandles_KeepsTheSelectionAndTheMode()` - _(no documentation)_
- `public void Crop_IsDiscarded_WhenSomethingElseChanges(string what)` - _(no documentation)_

## CropViewTests (class)

`public class CropViewTests`

Source: `tests/PressToShape.App.Tests/CropViewTests.cs:11-81`

_(no documentation)_

**Members**

- `public void CropImageCommand_StartsCropModeWithBarAndOverlay()` - _(no documentation)_
- `public void KeyPressed_InCropMode_EndsIt(bool confirm)` - _(no documentation)_
- `public void KeyPressed_ArrowInCropMode_DoesNotMoveTheImage()` - _(no documentation)_
- `public void Scene_InCropMode_LeavesOutTheImageAlsoInsideAGroup()` - _(no documentation)_

## CursorImageFilesTests (class)

`public class CursorImageFilesTests`

Source: `tests/PressToShape.App.Tests/CursorImageFilesTests.cs:10-58`

_(no documentation)_

**Members**

- `public void EveryCursorTypeButArrow_HasAnImageOfTheRightSize_AtEverySize()` - _(no documentation)_
- `public void CursorsFolder_HoldsNoOtherFiles()` - _(no documentation)_

## CursorImagesTests (class)

`public class CursorImagesTests`

Source: `tests/PressToShape.App.Tests/CursorImagesTests.cs:9-142`

_(no documentation)_

**Members**

- `public void SizeFor_Scale_ReturnsNearestSize(double scale, int expected)` - _(no documentation)_
- `public void SizeFor_ScaleNotUsable_ReturnsSmallSize(double scale)` - _(no documentation)_
- `public void Sizes_AreTheTwoImageSizes()` - _(no documentation)_
- `public void FileName_EveryTypeButArrow_HasAName()` - _(no documentation)_
- `public void FileName_Arrow_HasNone()` - _(no documentation)_
- `public void FileName_AllImages_AreUnique()` - _(no documentation)_
- `public void FileName_Type_MatchesTheToolOutput(string typeName, int size, string expected)` - _(no documentation)_
- `public void Hotspot_At64_IsDoubleTheHotspotAt32()` - _(no documentation)_
- `public void Hotspot_Magnifier_IsTheLensCenter()` - _(no documentation)_
- `public void Hotspot_Eyedropper_IsTheTipOfThePipette()` - _(no documentation)_
- `public void Hotspot_OtherTypes_AreTheImageCenter()` - _(no documentation)_
- `public void SizeDependentMembers_UnknownSize_Throw(int size)` - _(no documentation)_
- `public void Hotspot_Arrow_Throws()` - _(no documentation)_

## CutInteractionTests (class)

`public sealed class CutInteractionTests`

Source: `tests/PressToShape.App.Tests/CutInteractionTests.cs:13-226`

_(no documentation)_

**Members**

- `public CutInteractionTests()` - _(no documentation)_
- `public void Drag_AcrossBothShapes_CutsThemAsOneStep(string tool)` - _(no documentation)_
- `public void Drag_WithASelection_SelectsThePieces()` - _(no documentation)_
- `public void Drag_BeforeTheRelease_ShowsTheTrailAndChangesNothing()` - _(no documentation)_
- `public void Abort_DuringADrag_LeavesNoTrace()` - _(no documentation)_
- `public void Scissors_ClickOnAnOutline_OpensIt()` - _(no documentation)_
- `public void Drag_OverText_ReportsItOnce()` - _(no documentation)_
- `public Task Cut_LargeDrawingChangedMeanwhile_IsDropped()` - _(no documentation)_
- `public void ViewModel_EraserPointer_IsARingOfTheEraserSizeAndTheKeysChangeIt()` - _(no documentation)_
- `public void EraserEnd_OnAVectorLayer_ErasesAndKeepsTheTool()` - _(no documentation)_
- `public void EraserEnd_OnASketchLayer_ErasesPixels()` - _(no documentation)_
- `public void ViewModel_EraserEndHovering_ShowsTheEraserRing()` - _(no documentation)_
- `public void KnifeGap_DragShowsAStripAndTheReleaseCutsIt()` - _(no documentation)_
- `public void KnifeGap_WithShift_ShowsAndCutsAStraightStrip()` - _(no documentation)_
- `public void KnifeGap_Keys_GoFromNoneAndBack()` - _(no documentation)_

## CutPreferencesTests (class)

`public sealed class CutPreferencesTests`

Source: `tests/PressToShape.App.Tests/CutPreferencesTests.cs:7-85`

_(no documentation)_

**Members**

- `public void New_WithoutSettings_HasTheDefaults()` - _(no documentation)_
- `public void Change_IsKeptForTheNextStart()` - _(no documentation)_
- `public void EraserWidth_OutOfRange_IsBroughtIn(double set, double expected)` - _(no documentation)_
- `public void New_WithBrokenSettings_HasTheDefaults()` - _(no documentation)_
- `public void KnifeGap_IsNoneAtFirstAndKeptForTheNextStart()` - _(no documentation)_
- `public void KnifeGap_OutOfRange_IsBroughtIn(double set, double expected)` - _(no documentation)_
- `public void New_WithABrokenGap_CutsWithoutOne(string json)` - _(no documentation)_

## DefaultAppearanceTests (class)

`public class DefaultAppearanceTests`

Source: `tests/PressToShape.App.Tests/DefaultAppearanceTests.cs:9-71`

_(no documentation)_

**Members**

- `public void DefaultAppearance_NewState_IsTheModelDefault()` - _(no documentation)_
- `public void Draw_ChangedDefault_ShapeUsesIt(bool ellipse)` - _(no documentation)_
- `public void Draw_PenPath_UsesTheDefaultStrokeWidth()` - _(no documentation)_
- `public void Draw_UnchangedDefault_ShapeUsesModelDefault()` - _(no documentation)_
- `public void UndoRedoAndReplaceDocument_DoNotChangeTheDefault()` - _(no documentation)_

## DefaultPathCollection (class)

`public sealed class DefaultPathCollection`

Source: `tests/PressToShape.App.Tests/DefaultPathTests.cs:11-16`

_(no documentation)_

**Members**

- `public string Name` - _(no documentation)_

## DefaultPathTests (class)

`public sealed class DefaultPathTests`

Source: `tests/PressToShape.App.Tests/DefaultPathTests.cs:18-42`

_(no documentation)_

**Members**

- `public void DefaultPaths_UserFoldersDoNotExistYet_AreStillInThem()` - _(no documentation)_

## DelegateAppShutdownTests (class)

`public class DelegateAppShutdownTests`

Source: `tests/PressToShape.App.Tests/DelegateAppShutdownTests.cs:7-40`

_(no documentation)_

**Members**

- `public void Shutdown_CallsTheDelegate_EachTime()` - _(no documentation)_
- `public void Shutdown_ReadsTheTargetWhenCalled_SoALateAssignmentWorks()` - _(no documentation)_
- `public void Constructor_NullDelegate_Throws()` - _(no documentation)_

## DesktopShellFocusTests (class)

`public class DesktopShellFocusTests`

Source: `tests/PressToShape.App.Tests/DesktopShellFocusTests.cs:19-109`

_(no documentation)_

**Members**

- `public void Delete_AfterTheFocusLeftTheCanvas_DeletesTheSelection()` - _(no documentation)_
- `public void Escape_AfterTheFocusLeftTheCanvas_Deselects()` - _(no documentation)_
- `public void Enter_InANumberField_GivesTheKeysBackToTheCanvas()` - _(no documentation)_
- `public void ClosingAColorPicker_GivesTheFocusBackToTheCanvas()` - _(no documentation)_

## DesktopShellHelpKeyTests (class)

`public class DesktopShellHelpKeyTests`

Source: `tests/PressToShape.App.Tests/DesktopShellHelpKeyTests.cs:12-33`

_(no documentation)_

**Members**

- `public void F1_Pressed_OpensTheManual()` - _(no documentation)_

## DesktopShellHelpTests (class)

`public class DesktopShellHelpTests`

Source: `tests/PressToShape.App.Tests/DesktopShellHelpTests.cs:10-65`

_(no documentation)_

**Members**

- `public void HelpItems_WithHelpServices_AreEnabled()` - _(no documentation)_
- `public void HelpItems_WithoutHelpServices_AreDisabled()` - _(no documentation)_
- `public void ManualAndShortcuts_Chosen_OpenTheirPages()` - _(no documentation)_
- `public void About_Chosen_ShowsTheDialog()` - _(no documentation)_

## DesktopShellKeyBindingTests (class)

`public class DesktopShellKeyBindingTests`

Source: `tests/PressToShape.App.Tests/DesktopShellKeyBindingTests.cs:16-161`

_(no documentation)_

**Members**

- `public void TheShell_HasAKeyBindingForCtrlShiftO_ThatIsTheConvertCommand()` - _(no documentation)_
- `public void CtrlShiftO_WithARectangleSelected_ConvertsItToAPathAsOneStep()` - _(no documentation)_
- `public void CtrlCloseBracket_WithAShapeSelected_RotatesItClockwiseAsOneStep()` - _(no documentation)_
- `public void CtrlOpenBracket_WithAShapeSelected_RotatesItCounterclockwise()` - _(no documentation)_
- `public void CtrlShiftH_WithAShapeSelected_FlipsItAsOneStep()` - _(no documentation)_
- `public void RotateShortcut_WithNothingSelected_DoesNothing()` - _(no documentation)_
- `public void RotateShortcut_WhileATextBoxHasFocus_IsLeftToTheTextBox()` - _(no documentation)_

## DesktopShellPanelTests (class)

`public sealed class DesktopShellPanelTests`

Source: `tests/PressToShape.App.Tests/DesktopShellPanelTests.cs:16-152`

_(no documentation)_

**Members**

- `public void Panels_DefaultWindow_PropertiesLeftOfTheCanvasAndInspectorRight()` - _(no documentation)_
- `public void Shortcuts_RightAfterTheWindowOpens_WorkWithoutAClick()` - _(no documentation)_
- `public void F4_TogglesThePanelAndTheCanvasTakesItsSpace()` - _(no documentation)_
- `public void NarrowWindow_ShrinksThePanelsButKeepsTheWantedWidth()` - _(no documentation)_
- `public void SplitterKeys_SaveTheNewWidth()` - _(no documentation)_
- `public void SplitterDrag_SavesTheWidthAndStopsBeforeTheCanvasGetsTooNarrow()` - _(no documentation)_

## DesktopShellRulerKeyTests (class)

`public class DesktopShellRulerKeyTests`

Source: `tests/PressToShape.App.Tests/DesktopShellRulerKeyTests.cs:11-31`

_(no documentation)_

**Members**

- `public void CtrlR_Pressed_TogglesTheRulers()` - _(no documentation)_

## DesktopShellViewModelTests (class)

`public class DesktopShellViewModelTests`

Source: `tests/PressToShape.App.Tests/DesktopShellViewModelTests.cs:13-975`

_(no documentation)_

**Members**

- `public void Shell_CreatesAllRegions()` - _(no documentation)_
- `public void ToolSelectedInToolbox_IsReflectedInToolbar()` - _(no documentation)_
- `public void ToolToggledInToolbar_IsReflectedInToolbox()` - _(no documentation)_
- `public void ZoomFromEveryRoute_ShowsTheSameValue()` - _(no documentation)_
- `public void FitToWindow_UsesTheCanvasViewport_FromMenuAndStatusBar()` - _(no documentation)_
- `public void FitToWindow_WithoutViewport_LeavesZoomUnchanged()` - _(no documentation)_
- `public void WindowMenu_SwitchesTheInspectorTab()` - _(no documentation)_
- `public void Quit_CallsTheInjectedShutdown()` - _(no documentation)_
- `public void SelectionState_FlowsToAllRegions()` - _(no documentation)_
- `public void ShortcutCommands_DoWhatTheMenuItemsDo()` - _(no documentation)_
- `public void FirstViewportSize_FitsTheArtboardOnce()` - _(no documentation)_
- `public void LanguageSwitch_ChangesTextInEveryRegion()` - _(no documentation)_
- `public void Shell_Starts_WithOneEmptyLayerNamedInTheCurrentLanguage()` - _(no documentation)_
- `public void Shell_Starts_WithTheSameDocumentInCanvasAndLayersPanel()` - _(no documentation)_
- `public void HidingALayerInThePanel_ChangesTheCanvasDocument()` - _(no documentation)_
- `public void DrawingARectangle_ShowsInDocumentLayersPanelAndSelection()` - _(no documentation)_
- `public void WindowTitle_Untitled_ShowsUntitledAndTheProductName()` - _(no documentation)_
- `public void WindowTitle_AfterAnEdit_HasAnAsterisk()` - _(no documentation)_
- `public Task WindowTitle_AfterSaveAs_ShowsTheFileNameWithoutAsterisk()` - _(no documentation)_
- `public Task WindowTitle_AfterOpen_ShowsTheOpenedFile()` - _(no documentation)_
- `public void WindowTitle_FollowsTheLanguage()` - _(no documentation)_
- `public Task Commands_CallTheService()` - _(no documentation)_
- `public Task OpenRecentMenuEntry_OpensTheFile()` - _(no documentation)_
- `public Task ConfirmCloseAsync_Clean_IsTrueWithoutAQuestion()` - _(no documentation)_
- `public Task ConfirmCloseAsync_Dirty_FollowsTheAnswer()` - _(no documentation)_
- `public Task ConfirmCloseAsync_SaveAnswer_SavesFirst()` - _(no documentation)_
- `public Task OpeningAFile_FitsTheArtboardToTheWindow()` - _(no documentation)_
- `public Task RecentFiles_ArePersistedInTheSettings()` - _(no documentation)_
- `public void RecentFiles_FromTheSettings_AppearInTheMenuAtStart()` - _(no documentation)_
- `public void UndoAndRedo_AtStart_AreDisabledInMenuToolbarAndAsCommands()` - _(no documentation)_
- `public void UndoAndRedo_EnableAndDisableWithTheHistory()` - _(no documentation)_
- `public void UndoAndRedo_AreDisabledWhileADragIsInProgress()` - _(no documentation)_
- `public void UndoRedoAndJump_EndToEnd_ThroughCanvasLayersHistoryAndTitle()` - _(no documentation)_
- `public void Undo_AfterAMoveDrag_RestoresThePositionInOneStep()` - _(no documentation)_
- `public void LayerToggle_IsUndoableFromTheLayersPanel()` - _(no documentation)_
- `public Task NewAndOpen_ClearTheHistoryAndSaveKeepsIt()` - _(no documentation)_
- `public void ShortcutCommands_ExistForUndoAndRedo()` - _(no documentation)_
- `public Task NewAndOpen_CenterTheArtboardAgain()` - _(no documentation)_
- `public void FitArtboardMenuItem_ResetsTheOffset()` - _(no documentation)_
- `public void EveryZoomRoute_KeepsTheCenterOfTheCanvasFixed()` - _(no documentation)_
- `public void FitRoutes_ResetTheOffset_ActualSizeDoesNot()` - _(no documentation)_
- `public void WheelZoomAndPan_ThenDrawing_LandsUnderThePointerInDocumentCoordinates()` - _(no documentation)_
- `public void PanAndZoom_DoNotCreateHistoryOrDirtyState_AndUndoIsBlockedDuringAPan()` - _(no documentation)_
- `public void HandAndZoomTools_DoNotEditTheDocument()` - _(no documentation)_
- `public void ResizingTheCanvas_LimitsTheOffsetAgain()` - _(no documentation)_
- `public void ScrollBarValues_FollowTheStatusBarZoomAndTheWheel()` - _(no documentation)_
- `public void TheShell_SharesOneSelectionEditor_WithTheCanvasAndTheInspector()` - _(no documentation)_
- `public void EditCommands_AreDisabledWithoutSelectionOrClipboard()` - _(no documentation)_
- `public void EditCommands_FollowTheSelection_AndNotify()` - _(no documentation)_
- `public void CopyAndPaste_CommandsWork_AndPasteFollowsTheClipboardAndTheActiveLayer()` - _(no documentation)_
- `public void CutDuplicateDeleteAndSelectCommands_DoTheirWork()` - _(no documentation)_
- `public void TheEditMenuItems_UseTheShellCommands()` - _(no documentation)_
- `public void Constructor_Desktop_ShowsLayersAndNoCommandSections()` - _(no documentation)_

## DialogWindowCloseTests (class)

`public class DialogWindowCloseTests`

Source: `tests/PressToShape.App.Tests/DialogWindowCloseTests.cs:13-106`

_(no documentation)_

**Members**

- `public void MessageDialog_ThePreviousViewModelRequestsClose_DoesNotCloseTheWindow()` - _(no documentation)_
- `public void MessageDialog_TheCurrentViewModelRequestsClose_ClosesTheWindowOnce()` - _(no documentation)_
- `public void MessageDialog_AfterTheWindowClosed_AnotherRequestIsIgnored()` - _(no documentation)_
- `public void Settings_ThePreviousViewModelRequestsClose_DoesNotCloseTheWindow()` - _(no documentation)_
- `public void Settings_TheCurrentViewModelRequestsClose_ClosesTheWindowOnce()` - _(no documentation)_

## DistanceLabelsTests (class)

`public sealed class DistanceLabelsTests`

Source: `tests/PressToShape.App.Tests/DistanceLabelsTests.cs:12-105`

_(no documentation)_

**Members**

- `public void Build_OneNeighbourOnEachSide_GivesFourLabels()` - _(no documentation)_
- `public void Build_TheNearestOfSeveralOnASide()` - _(no documentation)_
- `public void Build_NoNeighbour_GivesNoLabel()` - _(no documentation)_
- `public void Build_NeighbourThatDoesNotOverlapOnTheOtherAxis_IsIgnored()` - _(no documentation)_
- `public void Build_TouchingOrOverlappingBoxes_GiveNoLabelOnThatAxis()` - _(no documentation)_
- `public void Build_TheLineIsInTheMiddleOfTheOverlap()` - _(no documentation)_
- `public void Build_NonFiniteBox_GivesNothing()` - _(no documentation)_
- `public void Build_ZeroSizeDraggedBox_Works()` - _(no documentation)_

## DocumentCanvasControlClipGroupTests (class)

`public class DocumentCanvasControlClipGroupTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlClipGroupTests.cs:15-115`

_(no documentation)_

**Members**

- `public void ClipGroup_ContentShowsOnlyInsideTheBase()` - _(no documentation)_
- `public void ClipGroup_OutlineOfTheBaseIsOnTop()` - _(no documentation)_
- `public void ClipGroup_GroupOpacity_FadesAsOneImage()` - _(no documentation)_
- `public void ClipGroup_HiddenBase_DrawsNothing()` - _(no documentation)_
- `public void ClipGroup_GroupBase_ClipsToEveryPart()` - _(no documentation)_

## DocumentCanvasControlGradientTests (class)

`public class DocumentCanvasControlGradientTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlGradientTests.cs:17-162`

_(no documentation)_

**Members**

- `public void Linear_FadesAcrossTheShape()` - _(no documentation)_
- `public void Linear_RotatedShape_TurnsWithIt()` - _(no documentation)_
- `public void Radial_StartsAtTheFocalPoint()` - _(no documentation)_
- `public void Stroke_TakesTheGradient()` - _(no documentation)_
- `public void Clip_GroupContent_KeepsTheGradient()` - _(no documentation)_
- `public void OpacityMask_GradientGivesASoftFade()` - _(no documentation)_
- `public void Text_LaterLines_ContinueTheGradient()` - _(no documentation)_

## DocumentCanvasControlGridTests (class)

`public sealed class DocumentCanvasControlGridTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlGridTests.cs:14-78`

_(no documentation)_

**Members**

- `public void Render_GridOn_DoesNotThrow()` - _(no documentation)_
- `public void Render_GridAtAnyZoom_DoesNotThrow(double zoom)` - _(no documentation)_
- `public void Render_GridWithoutBrushOrSpacingZero_DoesNotThrow()` - _(no documentation)_
- `public void Render_GuidesDrawn_DoesNotThrow()` - _(no documentation)_
- `public void Render_WithoutADocument_DrawsNothingAndDoesNotThrow()` - _(no documentation)_
- `public void Properties_Default_GridIsOffWithSpacingTenAndNoGuides()` - _(no documentation)_

## DocumentCanvasControlImageTests (class)

`public class DocumentCanvasControlImageTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlImageTests.cs:22-172`

_(no documentation)_

**Members**

- `public Task Render_Image_DrawsThePicture()` - _(no documentation)_
- `public Task Render_Flipped_MirrorsThePicture()` - _(no documentation)_
- `public Task Render_Cropped_StretchesTheShownPartToTheBox()` - _(no documentation)_
- `public Task Render_Turned_TurnsThePicture()` - _(no documentation)_
- `public Task Render_ImageAsClippingMask_ShowsTheContentInItsBox()` - _(no documentation)_
- `public Task Render_DamagedPicture_DrawsThePlaceholder()` - _(no documentation)_
- `public Task Render_CropMode_DimsWhatIsCutOff()` - _(no documentation)_
- `public void Export_Png_HoldsThePicture()` - _(no documentation)_

## DocumentCanvasControlMaskTests (class)

`public class DocumentCanvasControlMaskTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlMaskTests.cs:15-121`

_(no documentation)_

**Members**

- `public void Render_Clipping_ShowsContentInsideMaskOnly()` - _(no documentation)_
- `public void Render_InvertedClipping_ShowsContentOutsideMask()` - _(no documentation)_
- `public void Render_OpacityMask_UsesLuminance()` - _(no documentation)_
- `public void Render_NestedMasks_AppliesBoth()` - _(no documentation)_
- `public void Render_StrokeAtContentEdge_IsNotCutOff()` - _(no documentation)_
- `public void Render_HiddenMask_ShowsAllContent()` - _(no documentation)_

## DocumentCanvasControlNodeTests (class)

`public class DocumentCanvasControlNodeTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlNodeTests.cs:18-112`

_(no documentation)_

**Members**

- `public void Render_OverlayWithSelectedAndUnselectedNodesAndHandles_DoesNotThrow()` - _(no documentation)_
- `public void Render_TouchSizedHandles_DoesNotThrow()` - _(no documentation)_
- `public void Render_EmptyOrMissingOverlay_DoesNotThrow()` - _(no documentation)_
- `public void Render_OverlayWithoutBrushes_DoesNotThrow()` - _(no documentation)_
- `public void Binding_DeliversTheNodeOverlayOfTheViewModelToTheControl()` - _(no documentation)_

## DocumentCanvasControlPathTests (class)

`public class DocumentCanvasControlPathTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlPathTests.cs:13-143`

_(no documentation)_

**Members**

- `public void Render_OpenAndClosedPaths_DoesNotThrow()` - _(no documentation)_
- `public void Render_RotatedPathWithOpacityAndNoFill_DoesNotThrow()` - _(no documentation)_
- `public void Render_StraightLinePathAndPathWithoutStroke_DoesNotThrow()` - _(no documentation)_
- `public void Render_PathAsDraft_DoesNotThrow()` - _(no documentation)_
- `public void Render_PenOverlayWithAndWithoutNodes_DoesNotThrow()` - _(no documentation)_
- `public void Render_HiddenShapeId_DoesNotThrow()` - _(no documentation)_
- `public void ScreenPenOverlay_From_MapsNodesHandlesAndTheHighlightToTheScreen()` - _(no documentation)_

## DocumentCanvasControlRadiusHandleTests (class)

`public class DocumentCanvasControlRadiusHandleTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlRadiusHandleTests.cs:14-73`

_(no documentation)_

**Members**

- `public void Render_SelectOverlayWithRadiusHandles_DoesNotThrow()` - _(no documentation)_
- `public void Render_DirectSelectOverlayWithRadiusHandlesAtTouchSize_DoesNotThrow()` - _(no documentation)_
- `public void Render_OverlayWithoutRadiusHandles_DoesNotThrow()` - _(no documentation)_

## DocumentCanvasControlRoundedTests (class)

`public class DocumentCanvasControlRoundedTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlRoundedTests.cs:12-51`

_(no documentation)_

**Members**

- `public void Render_RoundedRectangles_DoesNotThrow()` - _(no documentation)_
- `public void Render_RoundedRectangleWithoutFillOrStrokeAndWithOpacity_DoesNotThrow()` - _(no documentation)_
- `public void Render_FlatRoundedRectangle_DoesNotThrow()` - _(no documentation)_

## DocumentCanvasControlSmartTests (class)

`public sealed class DocumentCanvasControlSmartTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlSmartTests.cs:14-119`

_(no documentation)_

**Members**

- `public void Render_RulerGuides_DoesNotThrow()` - _(no documentation)_
- `public void Render_EveryMarkerType_DoesNotThrow()` - _(no documentation)_
- `public void Render_WithoutBrushes_OrWithoutADocument_DoesNotThrow()` - _(no documentation)_
- `public void Render_MarkersWithTheLineBrushOnlyOrWithoutTextBrush_DoesNotThrow()` - _(no documentation)_
- `public void Properties_Default_AreEmpty()` - _(no documentation)_
- `public void ThemeBrushes_ExistForBothVariants()` - _(no documentation)_

## DocumentCanvasControlTextTests (class)

`public class DocumentCanvasControlTextTests`

Source: `tests/PressToShape.App.Tests/DocumentCanvasControlTextTests.cs:13-99`

_(no documentation)_

**Members**

- `public void Render_FilledText_DoesNotThrow()` - _(no documentation)_
- `public void Render_StrokedTextWithACharacterOfAnotherScript_DoesNotThrow()` - _(no documentation)_
- `public void Render_StrokedTextWithoutFill_DoesNotThrow()` - _(no documentation)_
- `public void Render_FillAndStrokeRotatedWithOpacityAtZoom_DoesNotThrow()` - _(no documentation)_
- `public void Render_AreaTextWithTheDefaultFont_DoesNotThrow()` - _(no documentation)_
- `public void Render_EmptyTextAndTextWithEmptyLines_DoesNotThrow()` - _(no documentation)_
- `public void Render_NoNeedForAMeasurerToBeSet_DoesNotThrow()` - _(no documentation)_

## DocumentExporterTests (class)

`public class DocumentExporterTests`

Source: `tests/PressToShape.App.Tests/DocumentExporterTests.cs:22-310`

_(no documentation)_

**Members**

- `public void Picture_Background_IsWhiteOrTransparent(int type)` - _(no documentation)_
- `public void Picture_Jpeg_IsWhiteEvenIfTransparencyIsAsked()` - _(no documentation)_
- `public void Picture_LowerQuality_GivesASmallerFile(int type)` - _(no documentation)_
- `public void Picture_Size_ScalesTheDrawing()` - _(no documentation)_
- `public void Picture_ShapeReachingOutside_IsCutAtTheArtboard()` - _(no documentation)_
- `public void Picture_HiddenShape_IsLeftOut()` - _(no documentation)_
- `public void Picture_ClipGroup_ShowsContentInsideTheMaskOnly()` - _(no documentation)_
- `public void Picture_MaskGroupAtAHigherResolution_LooksTheSame()` - _(no documentation)_
- `public void Picture_Generator_DrawsItsCopies()` - _(no documentation)_
- `public void Pdf_HasOnePageOfTheArtboardSize()` - _(no documentation)_
- `public void Pdf_MaskGroup_IsStoredAt300Dpi()` - _(no documentation)_
- `public void Preview_GivesAPictureAndTheSizeOfTheFile(int type)` - _(no documentation)_
- `public void Picture_StrokeTurnedIntoAPath_LooksLikeTheStroke(string type)` - _(no documentation)_
- `public void Picture_Dashes_HaveGaps_AndDotsAreDrawn(int type, int cap, int[] drawn, int[] empty)` - _(no documentation)_

## DocumentFileServiceNewTests (class)

`public sealed class DocumentFileServiceNewTests`

Source: `tests/PressToShape.App.Tests/DocumentFileServiceNewTests.cs:14-307`

_(no documentation)_

**Members**

- `public Task AskNewSize_Created_GivesTheSizeAndChangesNothing()` - _(no documentation)_
- `public Task New_Desktop_DialogOffersFiles()` - _(no documentation)_
- `public Task New_Created_ReplacesTheDocumentWithTheChosenSize()` - _(no documentation)_
- `public Task New_UnsavedChanges_AsksBeforeTheDialogAndCancelSkipsIt()` - _(no documentation)_
- `public Task New_NoUnsavedChanges_ShowsTheDialogWithoutAQuestion()` - _(no documentation)_
- `public Task New_DialogCancelled_KeepsTheDocument()` - _(no documentation)_
- `public Task New_WithoutADialogService_CreatesTheDefaultDocument()` - _(no documentation)_
- `public Task New_WhileTheDialogIsOpen_IsIgnored()` - _(no documentation)_
- `public Task ShowNewDocumentDialog_WithoutAService_ChangesNothing()` - _(no documentation)_
- `public Task ShowNewDocumentDialog_UnsavedChanges_DoesNotAsk()` - _(no documentation)_
- `public Task Dialog_OpenFile_LoadsTheDocumentWithoutAskingAgain()` - _(no documentation)_
- `public Task Dialog_OpenFileCancelled_StaysOpenAndKeepsTheDocument()` - _(no documentation)_
- `public Task Dialog_OpenRecentMissing_ShowsTheErrorRemovesTheEntryAndStays()` - _(no documentation)_
- `public Task Dialog_OpenRecent_LoadsTheFile()` - _(no documentation)_

## DocumentFileServiceReleaseTests (class)

`public sealed class DocumentFileServiceReleaseTests`

Source: `tests/PressToShape.App.Tests/DocumentFileServiceReleaseTests.cs:11-232`

_(no documentation)_

**Members**

- `public Task Open_FirstFile_ReleasesNothing()` - _(no documentation)_
- `public Task Open_AnotherFile_ReleasesThePreviousOne()` - _(no documentation)_
- `public Task Open_TheCurrentFileAgain_ReleasesNothing()` - _(no documentation)_
- `public Task Open_FileThatCannotBeRead_ReleasesThePickedOneAndKeepsTheCurrent()` - _(no documentation)_
- `public Task Open_NotAProjectFile_ReleasesThePickedOne()` - _(no documentation)_
- `public Task Open_TheCurrentFileThatCannotBeRead_DoesNotReleaseIt()` - _(no documentation)_
- `public Task SaveAs_AnotherFile_ReleasesThePreviousOne()` - _(no documentation)_
- `public Task SaveAs_TheCurrentFile_ReleasesNothingAndSaveStillWorks()` - _(no documentation)_
- `public Task SaveAs_WriteFails_ReleasesThePickedFileAndKeepsTheCurrent()` - _(no documentation)_
- `public Task Save_CurrentFileWriteFails_DoesNotReleaseIt()` - _(no documentation)_
- `public Task New_AfterOpeningAFile_ReleasesIt()` - _(no documentation)_
- `public Task New_WithoutAFile_ReleasesNothing()` - _(no documentation)_
- `public Task Export_ReleasesTheChosenFileAndKeepsTheCurrent()` - _(no documentation)_
- `public Task Export_WriteFails_StillReleasesTheChosenFile()` - _(no documentation)_
- `public Task Export_Cancelled_ReleasesNothing()` - _(no documentation)_

## DocumentFileServiceRestoreTests (class)

`public class DocumentFileServiceRestoreTests`

Source: `tests/PressToShape.App.Tests/DocumentFileServiceRestoreTests.cs:10-104`

_(no documentation)_

**Members**

- `public DocumentFileServiceRestoreTests()` - _(no documentation)_
- `public Task Restore_IsUnsavedAndBelongsToTheFile()` - _(no documentation)_
- `public Task Save_FileUnchanged_WritesWithoutAsking()` - _(no documentation)_
- `public Task Save_FileChanged_FollowsTheAnswer(bool overwrite, bool saved, int width)` - _(no documentation)_
- `public Task Save_FileChangedAndSaveAs_KeepsBoth()` - _(no documentation)_
- `public Task Save_FileGone_WritesWithoutAsking()` - _(no documentation)_

## DocumentFileServiceTests (class)

`public sealed class DocumentFileServiceTests : IDisposable`

Source: `tests/PressToShape.App.Tests/DocumentFileServiceTests.cs:18-827`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public Task Save_WithoutAFile_AsksForOneAndWritesTheProject()` - _(no documentation)_
- `public Task Save_WithAFile_WritesWithoutADialog()` - _(no documentation)_
- `public Task SaveAs_Cancelled_WritesNothingAndChangesNothing()` - _(no documentation)_
- `public Task SaveAs_WithAReferenceFromTheSystemPicker_KeepsTheReferenceAsItIs(string reference)` - _(no documentation)_
- `public Task Export_WithAReferenceFromTheSystemPicker_KeepsTheReferenceAsItIs()` - _(no documentation)_
- `public Task SaveAs_AddsTheEndingOnlyWhenMissing(string chosen, string expected)` - _(no documentation)_
- `public Task SaveAs_ChangesTheTargetOfLaterSaves_AndSuggestsTheFileName()` - _(no documentation)_
- `public Task Save_WriteFailure_KeepsTheOldBytesTheDirtyStateAndShowsTheFileName()` - _(no documentation)_
- `public Task SaveAs_WriteFailure_DoesNotChangeTheSessionOrTheRecentList()` - _(no documentation)_
- `public Task Save_DocumentEditedWhileWriting_StaysDirty()` - _(no documentation)_
- `public Task Save_DialogThrows_ShowsAnErrorAndStops()` - _(no documentation)_
- `public Task Save_ErrorTexts_AreTranslated()` - _(no documentation)_
- `public Task Export_WritesAValidSvgAndLeavesSessionAndRecentAlone()` - _(no documentation)_
- `public Task Export_DocumentWithAText_WritesItsLinesFromTheMeasurer()` - _(no documentation)_
- `public Task Export_OfASavedDocument_SuggestsItsNameAndKeepsItClean()` - _(no documentation)_
- `public Task Export_Cancelled_WritesNothing()` - _(no documentation)_
- `public Task Export_WriteFailure_ShowsAnErrorWithTheFileName()` - _(no documentation)_
- `public Task Export_DialogThrows_ShowsAnError()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_
- `public Task Save_SavesWhatTheDocumentHoldsRightNow_NotAnOlderState()` - _(no documentation)_
- `public Task ConfirmDiscard_Clean_IsTrueWithoutAQuestion()` - _(no documentation)_
- `public Task ConfirmDiscard_DirtyAndDontSave_IsTrueWithoutWriting()` - _(no documentation)_
- `public Task ConfirmDiscard_DirtyAndCancel_IsFalseWithoutWriting()` - _(no documentation)_
- `public Task ConfirmDiscard_SaveAnswerWithAFile_SavesAndContinues()` - _(no documentation)_
- `public Task ConfirmDiscard_SaveAnswerButTheFileDialogIsCancelled_Stops()` - _(no documentation)_
- `public Task ConfirmDiscard_SaveAnswerButTheWriteFails_StopsAndShowsTheError()` - _(no documentation)_
- `public Task New_Clean_ReplacesTheDocumentWithoutAQuestion()` - _(no documentation)_
- `public Task New_NamesTheLayerInTheCurrentLanguage()` - _(no documentation)_
- `public Task New_Dirty_ClearsTheSelection()` - _(no documentation)_
- `public Task New_Dirty_CancelKeepsEverything()` - _(no documentation)_
- `public Task New_Dirty_SaveAnswerSavesThenReplaces()` - _(no documentation)_
- `public Task Open_ValidFile_ReplacesTheDocumentAndResetsTheSession()` - _(no documentation)_
- `public Task Open_Cancelled_ChangesNothing()` - _(no documentation)_
- `public Task Open_DirtyAndCancelledQuestion_DoesNotEvenShowThePicker()` - _(no documentation)_
- `public Task Open_PickerThrows_ShowsAnErrorAndChangesNothing()` - _(no documentation)_
- `public Task Open_BadFile_ShowsTheReasonAndChangesNothing(string content, string reason)` - _(no documentation)_
- `public Task Open_FileTooLarge_ShowsTheReason()` - _(no documentation)_
- `public Task Open_ReadFailure_ShowsTheReason()` - _(no documentation)_
- `public Task Open_ErrorTexts_AreTranslated()` - _(no documentation)_
- `public Task OpenRecent_ExistingFile_OpensItAndMovesItToTheTop()` - _(no documentation)_
- `public Task OpenRecent_Dirty_AsksFirst()` - _(no documentation)_
- `public Task OpenRecent_MissingFile_ShowsAnErrorAndRemovesTheEntry()` - _(no documentation)_
- `public Task OpenRecent_DamagedFile_ShowsAnErrorButKeepsTheEntry()` - _(no documentation)_
- `public Task OpenRecent_BlankPath_DoesNothing()` - _(no documentation)_
- `public Task SaveThenOpen_WithTheRealFileStoreInATempFolder_RoundTrips()` - _(no documentation)_
- `public Task New_ResetsTheHistory()` - _(no documentation)_
- `public Task Open_ResetsTheHistory()` - _(no documentation)_
- `public Task Open_FailedOrCancelled_KeepsTheHistory()` - _(no documentation)_
- `public Task SaveAndExport_KeepTheHistory()` - _(no documentation)_

## DocumentPresetsTests (class)

`public sealed class DocumentPresetsTests`

Source: `tests/PressToShape.App.Tests/DocumentPresetsTests.cs:8-62`

_(no documentation)_

**Members**

- `public void Groups_Table_HasTheAgreedGroupsAndSizes()` - _(no documentation)_
- `public void Groups_EveryPreset_HasAValidSize()` - _(no documentation)_
- `public void Groups_Names_AreUnique()` - _(no documentation)_
- `public void Groups_IsoPaper_IsTheMillimeterSizeAt96DpiRounded(string name, double widthMm, double heightMm)` - _(no documentation)_

## DocumentSessionTests (class)

`public class DocumentSessionTests`

Source: `tests/PressToShape.App.Tests/DocumentSessionTests.cs:11-217`

_(no documentation)_

**Members**

- `public void New_StartDocument_IsCleanWithoutAFile()` - _(no documentation)_
- `public void IsDirty_AfterAnEdit_IsTrueAndNotifies()` - _(no documentation)_
- `public void IsDirty_AfterALayerToggle_IsTrue()` - _(no documentation)_
- `public void IsDirty_EditThenChangedBackToAnEqualDocument_StaysDirty()` - _(no documentation)_
- `public void IsDirty_ReplacingTheDocumentWithTheSavedInstance_IsClean()` - _(no documentation)_
- `public void MarkSaved_WithTheWrittenInstance_MakesItCleanAndSetsThePath()` - _(no documentation)_
- `public void MarkSaved_WithAnOlderInstanceWhileTheDocumentChanged_StaysDirty()` - _(no documentation)_
- `public void Reset_SetsThePathAndClearsDirty()` - _(no documentation)_
- `public void Reset_WithoutAPath_HasNoFile()` - _(no documentation)_
- `public void DisplayName_IsTheFileNameWithoutTheFolder(string path, string expected)` - _(no documentation)_
- `public void Arguments_Invalid_Throw()` - _(no documentation)_
- `public void ZoomOrToolChanges_DoNotMakeTheDocumentDirty()` - _(no documentation)_
- `public void Undo_BackToTheSavedInstance_IsClean_AndRedoIsDirtyAgain()` - _(no documentation)_
- `public void Save_ThenUndo_IsDirty_AndRedoIsCleanAgain()` - _(no documentation)_
- `public void Save_DoesNotTouchTheHistory()` - _(no documentation)_

## DocumentSettingsShellTests (class)

`public class DocumentSettingsShellTests`

Source: `tests/PressToShape.App.Tests/DocumentSettingsShellTests.cs:13-129`

_(no documentation)_

**Members**

- `public Task Apply_NewSize_IsOneUndoStep_MovesTheContent_AndFitsTheView()` - _(no documentation)_
- `public Task UnchangedSizeOrCancel_LeavesTheDocument(bool apply)` - _(no documentation)_
- `public void Command_WithoutDialogs_IsDisabled()` - _(no documentation)_
- `public void Command_DuringADrag_IsDisabled()` - _(no documentation)_
- `public Task Command_FinishesAPenPathFirst_SoItMovesWithTheContent()` - _(no documentation)_
- `public Task TabletBackOrLeave_ClosesOnlyTheDialog(bool back)` - _(no documentation)_

## DocumentSettingsViewModelTests (class)

`public class DocumentSettingsViewModelTests`

Source: `tests/PressToShape.App.Tests/DocumentSettingsViewModelTests.cs:7-121`

_(no documentation)_

**Members**

- `public void New_ShowsTheSizeInPx_WithTheCenterAnchor()` - _(no documentation)_
- `public void Apply_UntouchedValuesInAnotherUnit_StayExact()` - _(no documentation)_
- `public void Apply_TypedValue_IsConvertedFromTheUnit_AndTheOtherStaysExact()` - _(no documentation)_
- `public void UnitChange_ConvertsATypedValue()` - _(no documentation)_
- `public void SetOrientation_SwapsTheExactSizes()` - _(no documentation)_
- `public void InvalidWidth_DisablesApply(string text)` - _(no documentation)_
- `public void SizeOfTheDocumentOutsideTheLimits_CanStillBeApplied()` - _(no documentation)_
- `public void Apply_RemembersTheUnit_AndCancelDoesNot()` - _(no documentation)_
- `public void Anchor_IsTheSelectedOne()` - _(no documentation)_

## DocumentSettingsViewTests (class)

`public class DocumentSettingsViewTests`

Source: `tests/PressToShape.App.Tests/DocumentSettingsViewTests.cs:13-40`

_(no documentation)_

**Members**

- `public void View_HasNineNamedAnchors_AndDefaultAndCancelButtons()` - _(no documentation)_

## DocumentSizeTests (class)

`public sealed class DocumentSizeTests`

Source: `tests/PressToShape.App.Tests/DocumentSizeTests.cs:7-55`

_(no documentation)_

**Members**

- `public void ToPx_Value_ConvertsAt96Dpi(double value, SizeUnit unit, double expected)` - _(no documentation)_
- `public void FromPx_Value_ConvertsAt96Dpi(double px, SizeUnit unit, double expected)` - _(no documentation)_
- `public void ToPxFromPx_RoundTrip_GivesTheSameValue(SizeUnit unit)` - _(no documentation)_
- `public void ToPx_UnknownUnit_Throws()` - _(no documentation)_
- `public void IsValidPx_Value_FollowsTheLimits(double px, bool expected)` - _(no documentation)_

## DoubleTapDetectorTests (class)

`public class DoubleTapDetectorTests`

Source: `tests/PressToShape.App.Tests/DoubleTapDetectorTests.cs:6-73`

_(no documentation)_

**Members**

- `public void Tap_FirstTap_IsNotADoubleTap()` - _(no documentation)_
- `public void Tap_SecondTapSoonAndNear_IsADoubleTap()` - _(no documentation)_
- `public void Tap_SecondTapTooLate_StartsANewCount()` - _(no documentation)_
- `public void Tap_SecondTapTooFar_StartsANewCount()` - _(no documentation)_
- `public void Tap_ThirdTapRightAfterADoubleTap_IsNotAnotherDoubleTap()` - _(no documentation)_
- `public void Reset_ForgetsTheLastTap()` - _(no documentation)_
- `public void Tap_TimeGoingBackwards_IsNotADoubleTap()` - _(no documentation)_

## DrawingSaverTests (class)

`public class DrawingSaverTests`

Source: `tests/PressToShape.App.Tests/DrawingSaverTests.cs:14-141`

_(no documentation)_

**Members**

- `public DrawingSaverTests()` - _(no documentation)_
- `public Task Tick_NoChange_StoresNothing()` - _(no documentation)_
- `public Task Tick_FirstChange_CreatesTheDrawingAfterTheQuietTime()` - _(no documentation)_
- `public Task Tick_ChangesKeepComing_SavesAfterTheLongestWait()` - _(no documentation)_
- `public Task SaveNow_TextBeingTyped_IsIncludedAndTheEditGoesOn()` - _(no documentation)_
- `public Task SaveNow_ExistingDrawing_ReplacesIt()` - _(no documentation)_
- `public Task Tick_WriteFails_ReportsOnceAndTriesAgain()` - _(no documentation)_
- `public Task SaveNow_WriteFails_SaysSo()` - _(no documentation)_
- `public void FlushNow_UnsavedChange_IsStoredAtOnce()` - _(no documentation)_
- `public void Unique_TakenName_GetsTheNextFreeNumber(string wanted, string expected)` - _(no documentation)_

## EditorShellAutosaveTests (class)

`public class EditorShellAutosaveTests`

Source: `tests/PressToShape.App.Tests/EditorShellAutosaveTests.cs:14-144`

_(no documentation)_

**Members**

- `public Task Start_CopyRestored_ShowsItAndTakesItOver()` - _(no documentation)_
- `public Task Start_OwnCopyCannotBeWritten_KeepsTheOldOneUntilDiscarded()` - _(no documentation)_
- `public Task Start_UnreadableCopyClosed_KeepsIt()` - _(no documentation)_
- `public Task ConfirmClose_UnsavedWork_RemovesTheCopyOnlyWhenDiscarded(bool discard)` - _(no documentation)_
- `public void ReleaseAutosave_KeepsTheCopy()` - _(no documentation)_
- `public Task TextStillBeingTyped_CloseOrNew_AsksAboutIt(bool close)` - _(no documentation)_

## EditorShellTransformCommandsTests (class)

`public sealed class EditorShellTransformCommandsTests`

Source: `tests/PressToShape.App.Tests/EditorShellTransformCommandsTests.cs:13-184`

_(no documentation)_

**Members**

- `public void Commands_NothingSelected_AreAllDisabled()` - _(no documentation)_
- `public void Commands_SelectionTarget_FollowTheNumberOfSelectedObjects(int count, bool quarter, bool align, bool distribute)` - _(no documentation)_
- `public void Commands_ArtboardTarget_AlignNeedsOneObjectAndDistributeStillThree()` - _(no documentation)_
- `public void AlignCommands_TargetChanged_RaiseCanExecuteChangedAtOnce()` - _(no documentation)_
- `public void SelectionChange_RaisesCanExecuteChanged()` - _(no documentation)_
- `public void RotateClockwise_Executed_ChangesTheDocumentAndNamesTheStep()` - _(no documentation)_
- `public void FlipHorizontal_Executed_MirrorsTheShapes()` - _(no documentation)_
- `public void AlignLeft_Executed_AlignsAndUndoRestores()` - _(no documentation)_
- `public void DistributeHorizontally_Executed_SpacesTheShapes()` - _(no documentation)_
- `public void Commands_DuringADrag_AreDisabledAndComeBackAfterwards()` - _(no documentation)_
- `public void Commands_WhileATextIsEdited_AreDisabled()` - _(no documentation)_

## EditorShellViewModelRingTests (class)

`public class EditorShellViewModelRingTests`

Source: `tests/PressToShape.App.Tests/EditorShellViewModelRingTests.cs:16-200`

_(no documentation)_

**Members**

- `public void Slot_RunsTheSameCommandAsTheMenu_WithTheSameHistoryEntry(string key, string? submenu)` - _(no documentation)_
- `public void Group_ThroughTheRing_CanBeUndoneInOneStep()` - _(no documentation)_
- `public void Group_WithOneObjectSelected_DoesNothingAndAddsNoHistoryEntry()` - _(no documentation)_
- `public void EmptyCanvas_PasteRunsWhenTheClipboardHasShapes()` - _(no documentation)_
- `public void EmptyCanvas_PasteWithNothingCopied_IsUnavailable()` - _(no documentation)_
- `public void EmptyCanvas_SelectAllSelectsEveryShape()` - _(no documentation)_
- `public void DesktopShell_HasTheRingWithItsContent()` - _(no documentation)_
- `public void TabletShell_HasTheRingWithItsContent()` - _(no documentation)_

## EditorShellViewModelTests (class)

`public class EditorShellViewModelTests`

Source: `tests/PressToShape.App.Tests/EditorShellViewModelTests.cs:15-215`

_(no documentation)_

**Members**

- `public void NewShell_IsUntitledAndClean()` - _(no documentation)_
- `public void AnEdit_MakesTheShellDirty_AndRaisesTheNameNotifications()` - _(no documentation)_
- `public Task SaveAs_GivesTheFileNameAndClearsTheDirtyMark()` - _(no documentation)_
- `public void DocumentName_FollowsTheLanguage()` - _(no documentation)_
- `public void SharedRegions_UseTheSameEditorState()` - _(no documentation)_
- `public void UndoAndRedo_FollowTheHistory()` - _(no documentation)_
- `public Task ConfirmClose_WithoutChanges_AllowsClosingWithoutAQuestion()` - _(no documentation)_
- `public Task ConfirmClose_WithChanges_AsksAndFollowsTheAnswer()` - _(no documentation)_
- `public Task TryConfirmClose_WithoutChanges_AllowsClosingWithoutAMessage()` - _(no documentation)_
- `public Task TryConfirmClose_QuestionAnswered_FollowsTheAnswerWithoutAMessage()` - _(no documentation)_
- `public Task TryConfirmClose_TheQuestionFails_KeepsTheWindowOpenAndShowsOneError()` - _(no documentation)_
- `public Task TryConfirmClose_TheErrorCannotBeShown_StillDoesNotThrow()` - _(no documentation)_
- `public Task TryConfirmClose_Cancelled_IsNotSwallowed()` - _(no documentation)_
- `public void FitToWindow_UsesTheCanvasViewport()` - _(no documentation)_

## EditorStateActiveLayerTests (class)

`public class EditorStateActiveLayerTests`

Source: `tests/PressToShape.App.Tests/EditorStateActiveLayerTests.cs:9-113`

_(no documentation)_

**Members**

- `public void NewState_ActivatesTheTopLayer()` - _(no documentation)_
- `public void Undo_OfAddedLayerAboveActive_ActivatesTheLayerBelow()` - _(no documentation)_
- `public void Undo_OfLayerAddedInTheMiddle_ActivatesTheLayerBelowIt()` - _(no documentation)_
- `public void Edit_RemovingTheActiveMiddleLayer_ActivatesTheLayerBelow()` - _(no documentation)_
- `public void Edit_RemovingTheActiveBottomLayer_ActivatesTheNewBottomLayer()` - _(no documentation)_
- `public void Redo_OfDeletedActiveLayer_ActivatesTheLayerBelow()` - _(no documentation)_
- `public void Edit_RemovingAnotherLayer_KeepsTheActiveLayer()` - _(no documentation)_
- `public void ReplaceDocument_ActivatesTheTopLayerOfTheNewDocument()` - _(no documentation)_

## EditorStateGroupTests (class)

`public class EditorStateGroupTests`

Source: `tests/PressToShape.App.Tests/EditorStateGroupTests.cs:12-274`

_(no documentation)_

**Members**

- `public void EnterGroup_Group_SetsEnteredGroup()` - _(no documentation)_
- `public void EnterGroup_PlainShapeUnknownIdHiddenOrLockedGroup_DoesNothing()` - _(no documentation)_
- `public void EnterGroup_SelectedGroup_ClearsTheSelectionOfTheGroupItself()` - _(no documentation)_
- `public void EnterGroup_SelectedChildren_StaySelected()` - _(no documentation)_
- `public void LeaveGroup_EnteredGroup_LeavesAndSelectsIt()` - _(no documentation)_
- `public void LeaveGroup_NestedGroup_EntersTheOuterGroup()` - _(no documentation)_
- `public void LeaveGroup_NothingEntered_DoesNothing()` - _(no documentation)_
- `public void EnteredGroup_Undo_ClearedWhenGroupIsGone()` - _(no documentation)_
- `public void EnteredGroup_Delete_Clears()` - _(no documentation)_
- `public void EnteredGroup_Ungroup_Clears()` - _(no documentation)_
- `public void EnteredGroup_HiddenOrLocked_Clears()` - _(no documentation)_
- `public void EnteredGroup_ChangeInsideTheGroup_StaysEntered()` - _(no documentation)_
- `public void ReplaceDocument_NewDocument_ClearsTheEnteredGroup()` - _(no documentation)_
- `public void SetSelection_IdsWithDifferentParents_KeepsTheFirstParentsIds()` - _(no documentation)_
- `public void SetSelection_GroupAndPlainShapeOnTopLevel_BothSelected()` - _(no documentation)_
- `public void SetSelection_ChildOfHiddenGroup_IsLeftOut()` - _(no documentation)_
- `public void Selection_GroupGetsHidden_LeavesTheSelection()` - _(no documentation)_
- `public void Selection_ChildSelectedThenGroupLocked_LeavesTheSelection()` - _(no documentation)_
- `public void Selection_AllMembersRemoved_GroupDisappearsFromTheSelection()` - _(no documentation)_

## EditorStateNodeTests (class)

`public class EditorStateNodeTests`

Source: `tests/PressToShape.App.Tests/EditorStateNodeTests.cs:12-219`

_(no documentation)_

**Members**

- `public void NewState_HasNoSelectedNodes()` - _(no documentation)_
- `public void SetNodeSelection_Nodes_AreSelectedOnceEach()` - _(no documentation)_
- `public void ToggleNode_TwiceAddsThenRemoves()` - _(no documentation)_
- `public void ClearNodeSelection_RemovesEveryNode()` - _(no documentation)_
- `public void Changes_RaisePropertyChanged()` - _(no documentation)_
- `public void SetNodeSelection_SameNodes_RaisesNothing()` - _(no documentation)_
- `public void ChangingTheShapeSelection_ClearsTheNodes()` - _(no documentation)_
- `public void SelectingAnotherShape_ClearsTheNodes()` - _(no documentation)_
- `public void ChangingTheTool_ClearsTheNodes()` - _(no documentation)_
- `public void SettingTheSameTool_KeepsTheNodes()` - _(no documentation)_
- `public void ReplaceDocument_ClearsTheNodes()` - _(no documentation)_
- `public void AnOrdinaryEdit_KeepsTheNodes()` - _(no documentation)_
- `public void UndoOfADeletedNode_DropsTheReferenceToTheNodeThatIsGone()` - _(no documentation)_
- `public void UndoOfADeletedShape_DropsTheReferenceToTheShape()` - _(no documentation)_
- `public void ARectangleAllowsTheFourCornerIndices()` - _(no documentation)_
- `public void ANodeIndexBeyondThePathIsDroppedWhenTheDocumentChanges()` - _(no documentation)_

## EditorStateNumberingTests (class)

`public sealed class EditorStateNumberingTests`

Source: `tests/PressToShape.App.Tests/EditorStateNumberingTests.cs:10-53`

_(no documentation)_

**Members**

- `public void Edit_NewShapes_AreNumberedAndKeptByUndoAndRedo()` - _(no documentation)_
- `public void Commit_PreviewedShape_IsNumberedThen()` - _(no documentation)_
- `public void ReplaceDocument_UnnumberedShapes_AreNumbered()` - _(no documentation)_

## EditorStatePenTests (class)

`public class EditorStatePenTests`

Source: `tests/PressToShape.App.Tests/EditorStatePenTests.cs:10-122`

_(no documentation)_

**Members**

- `public void NewState_HasNoPenOverlayAndNoContinuedPath()` - _(no documentation)_
- `public void PenOverlay_WhenSet_RaisesPropertyChanged()` - _(no documentation)_
- `public void ActiveTool_Changed_ResetsThePenState()` - _(no documentation)_
- `public void ActiveTool_SetToTheSameTool_KeepsThePenState()` - _(no documentation)_
- `public void ReplaceDocument_ResetsThePenState()` - _(no documentation)_
- `public void Edit_WhileThePenDraws_KeepsThePenState()` - _(no documentation)_
- `public void Build_HiddenShapeId_LeavesThatShapeOut()` - _(no documentation)_
- `public void Build_HiddenShapeIdInsideAGroup_LeavesThatShapeOut()` - _(no documentation)_
- `public void Build_NoHiddenShapeId_DrawsEverything()` - _(no documentation)_

## EditorStateRoundedRectangleTests (class)

`public class EditorStateRoundedRectangleTests`

Source: `tests/PressToShape.App.Tests/EditorStateNodeTests.cs:221-292`

_(no documentation)_

**Members**

- `public void LinkCornerRadii_NewState_IsOn()` - _(no documentation)_
- `public void LinkCornerRadii_Changed_RaisesPropertyChanged()` - _(no documentation)_
- `public void SetNodeSelection_RectangleWithRoundedCorners_AllowsAllItsNodes(int roundedCorners, int nodeCount)` - _(no documentation)_
- `public void Edit_RadiusRemoved_DropsNodeSelectionsThatNoLongerExist()` - _(no documentation)_
- `public void Edit_RadiusAdded_KeepsTheNodeSelection()` - _(no documentation)_

## EditorStateSmartTests (class)

`public sealed class EditorStateSmartTests`

Source: `tests/PressToShape.App.Tests/EditorStateSmartTests.cs:11-156`

_(no documentation)_

**Members**

- `public void Defaults_AreEmpty()` - _(no documentation)_
- `public void Properties_RaisePropertyChanged()` - _(no documentation)_
- `public void SelectGuide_ClearsTheShapeSelection()` - _(no documentation)_
- `public void SelectingAShape_ClearsTheGuideSelection()` - _(no documentation)_
- `public void ClearingTheShapeSelection_KeepsTheGuideSelection()` - _(no documentation)_
- `public void SelectGuide_UnknownId_DoesNothing()` - _(no documentation)_
- `public void ClearGuideSelection_Clears()` - _(no documentation)_
- `public void UndoOfAGuideCreate_ClearsAStaleSelection()` - _(no documentation)_
- `public void DeletingTheSelectedGuide_ClearsTheSelection()` - _(no documentation)_
- `public void SmartMarker_PathPointType_IsAPoint()` - _(no documentation)_
- `public void SmartMarkers_Cleared_AreEmptyAgain()` - _(no documentation)_

## EditorStateSnapTests (class)

`public sealed class EditorStateSnapTests`

Source: `tests/PressToShape.App.Tests/EditorStateSnapTests.cs:8-114`

_(no documentation)_

**Members**

- `public void Snapping_Default_IsInMemoryWithTheDefaults()` - _(no documentation)_
- `public void Snapping_Given_IsUsed()` - _(no documentation)_
- `public void SnapGuides_Default_IsEmpty()` - _(no documentation)_
- `public void SnapGuides_Set_RaisesPropertyChanged()` - _(no documentation)_
- `public void ChangingASetting_IsNoEditAndNoStepAndLeavesTheDocumentAlone()` - _(no documentation)_
- `public void ChangingASetting_DoesNotRecordAHistoryStep()` - _(no documentation)_
- `public void ChangingASetting_DoesNotMarkTheDocumentAsChanged()` - _(no documentation)_
- `public void DesktopShell_UsesTheSettingsFileAndShowsRulersByDefault()` - _(no documentation)_
- `public void TabletShell_HidesRulersByDefault()` - _(no documentation)_

## EditorStateTests (class)

`public class EditorStateTests`

Source: `tests/PressToShape.App.Tests/EditorStateTests.cs:12-1046`

_(no documentation)_

**Members**

- `public void NewState_HasExpectedDefaults()` - _(no documentation)_
- `public void SetZoom_OutsideRange_IsClamped()` - _(no documentation)_
- `public void ZoomIn_AndZoomOut_StepThroughPresets()` - _(no documentation)_
- `public void ZoomIn_AtMaximum_StaysAtMaximum()` - _(no documentation)_
- `public void ZoomToActualSize_Sets100()` - _(no documentation)_
- `public void ZoomToFit_UsesArtboardAndViewport()` - _(no documentation)_
- `public void ZoomToFit_WithoutViewportSize_DoesNothing()` - _(no documentation)_
- `public void Changes_RaisePropertyChanged()` - _(no documentation)_
- `public void SetZoom_ToSameValue_DoesNotRaisePropertyChanged()` - _(no documentation)_
- `public void NewState_WithoutDocument_HasAnEmptyDefaultDocument()` - _(no documentation)_
- `public void NewState_WithDocument_KeepsThatDocument()` - _(no documentation)_
- `public void Document_Replaced_RaisesDocumentAndArtboardNotifications()` - _(no documentation)_
- `public void ArtboardSize_FollowsTheDocument()` - _(no documentation)_
- `public void Zoom_Changed_LeavesTheDocumentUntouched()` - _(no documentation)_
- `public void UpdateLayer_ChangesTheLayerAndKeepsTheOldDocumentUnchanged()` - _(no documentation)_
- `public void UpdateLayer_UnknownLayer_ThrowsAndKeepsTheDocument()` - _(no documentation)_
- `public void ZoomToFit_UsesTheArtboardOfTheDocument()` - _(no documentation)_
- `public void NewState_ActiveLayerIsTheTopmost()` - _(no documentation)_
- `public void NewState_HasNoSelectionAndNoDraft()` - _(no documentation)_
- `public void Document_ActiveLayerRemoved_FallsBackToTheTopmostLayer()` - _(no documentation)_
- `public void Document_OtherLayerRemoved_KeepsTheActiveLayer()` - _(no documentation)_
- `public void Select_Shape_SetsSelectionAndHasSelection()` - _(no documentation)_
- `public void Select_Null_ClearsSelection()` - _(no documentation)_
- `public void Document_UnrelatedEdit_KeepsTheSelection()` - _(no documentation)_
- `public void Document_SelectedShapeRemoved_ClearsTheSelection()` - _(no documentation)_
- `public void Document_LayerOfSelectedShapeRemoved_ClearsTheSelection()` - _(no documentation)_
- `public void Draft_Set_RaisesPropertyChanged()` - _(no documentation)_
- `public void Edit_RecordsAStepAndSetsTheDocument()` - _(no documentation)_
- `public void Edit_ReturningTheSameInstance_RecordsNothing()` - _(no documentation)_
- `public void Edit_WhenTheChangeThrows_ChangesNothing()` - _(no documentation)_
- `public void PreviewThenCommit_RecordsOneStep()` - _(no documentation)_
- `public void Commit_WithoutAChange_RecordsNothing()` - _(no documentation)_
- `public void UndoRedoAndJump_SetTheDocumentAndRaiseTheNotifications()` - _(no documentation)_
- `public void UndoRedoAndJump_WithNothingToDo_DoNothing()` - _(no documentation)_
- `public void Undo_KeepsTheSelectionWhileTheShapeExists_AndClearsItOtherwise()` - _(no documentation)_
- `public void Undo_OfADeletedShape_BringsItBackWithoutSelection()` - _(no documentation)_
- `public void CanUndoAndCanRedo_FollowTheDragFlag()` - _(no documentation)_
- `public void ReplaceDocument_ResetsTheHistoryAndShowsTheDocument()` - _(no documentation)_
- `public void UndoBeyondTheLimit_IsNotPossible()` - _(no documentation)_
- `public void Arguments_Invalid_Throw()` - _(no documentation)_
- `public void NewState_HasNoOffsetAndNoViewport()` - _(no documentation)_
- `public void SetPan_StoresTheOffset_AndNotifies()` - _(no documentation)_
- `public void SetPan_BeyondTheLimit_IsLimited()` - _(no documentation)_
- `public void SetPan_NonFiniteValues_LeaveThatAxisUnchanged()` - _(no documentation)_
- `public void PanBy_AddsTheDistance_AndIgnoresNonFiniteDistances()` - _(no documentation)_
- `public void SetViewport_SmallerThanTheOffsetAllows_LimitsTheOffsetAgain()` - _(no documentation)_
- `public void SetViewport_NonFiniteOrNegative_BecomesUnknown()` - _(no documentation)_
- `public void ZoomAround_KeepsTheDocumentPointUnderTheAnchor()` - _(no documentation)_
- `public void CenterAnchoredRoutes_KeepTheCenterOfTheCanvasFixed(double target)` - _(no documentation)_
- `public void ZoomInZoomOutAndActualSize_KeepTheCenter()` - _(no documentation)_
- `public void ZoomAround_OutsideTheRange_StopsAtTheLimit(double target, double expected)` - _(no documentation)_
- `public void ZoomAround_AtTheLimitAlready_ChangesNothingAndRaisesNothing()` - _(no documentation)_
- `public void ZoomAround_NaN_IsTreatedAsTheDefaultZoomByTheClamp_AndStaysFinite()` - _(no documentation)_
- `public void ZoomAround_AnchorAtTheCanvasEdge_StillLimitsTheOffset()` - _(no documentation)_
- `public void ZoomToFit_ResetsTheOffset_AndFits()` - _(no documentation)_
- `public void ZoomToFit_WithoutAViewport_KeepsTheZoomButResetsTheOffset()` - _(no documentation)_
- `public void ViewChanges_NeverTouchTheDocumentTheHistoryOrTheDragFlag()` - _(no documentation)_
- `public void ArtboardSizeChange_LimitsTheOffsetAgain()` - _(no documentation)_
- `public void SetSelection_KeepsTheGivenOrder_AndLeavesOutRepeatsAndUnknownIds()` - _(no documentation)_
- `public void SelectOnly_ReplacesTheSelection_AndSelectedShapeIdIsTheSingleId()` - _(no documentation)_
- `public void ToggleSelected_AddsAndRemoves()` - _(no documentation)_
- `public void Selection_IgnoresShapesOfHiddenAndLockedLayers()` - _(no documentation)_
- `public void LockingOrHidingALayer_RemovesItsShapesFromTheSelection()` - _(no documentation)_
- `public void Selection_AfterEditingASelectedShapeOrAnotherLayer_Stays()` - _(no documentation)_
- `public void Selection_AfterDeleteUndoAndRedo_FollowsWhatExists()` - _(no documentation)_
- `public void ReplaceDocument_ClearsTheSelection()` - _(no documentation)_
- `public void ClearSelection_WhenAlreadyEmpty_RaisesNothing()` - _(no documentation)_
- `public void SelectionChanges_RaiseTheDerivedNotifications_AndCreateNoHistory()` - _(no documentation)_
- `public void Edit_WithExtend_MergesIntoTheLastStepOfTheSameType()` - _(no documentation)_
- `public void SelectionRepair_OnALargeDocument_KeepsAllSelectedShapes()` - _(no documentation)_

## ExportServiceTests (class)

`public class ExportServiceTests`

Source: `tests/PressToShape.App.Tests/ExportServiceTests.cs:12-110`

_(no documentation)_

**Members**

- `public ExportServiceTests()` - _(no documentation)_
- `public Task Export_Confirmed_WritesTheFileAndLeavesTheDocument()` - _(no documentation)_
- `public Task Export_DialogCancelled_AsksForNoFile()` - _(no documentation)_
- `public Task Export_FileSelectionCancelled_MakesNothing()` - _(no documentation)_
- `public Task Export_Fails_SaysSoAndWritesNothing()` - _(no documentation)_
- `public Task Export_Svg_HasAWhiteBackgroundUnlessTransparent()` - _(no documentation)_

## ExportViewModelTests (class)

`public class ExportViewModelTests`

Source: `tests/PressToShape.App.Tests/ExportViewModelTests.cs:13-208`

_(no documentation)_

**Members**

- `public void Start_NothingSaved_OffersPngOfTheArtboardOnWhite()` - _(no documentation)_
- `public void Format_ShowsItsOptions(int type, bool size, bool transparent, bool quality)` - _(no documentation)_
- `public void Options_Jpeg_IsNeverTransparent()` - _(no documentation)_
- `public void TypingASide_SetsTheOtherInProportion()` - _(no documentation)_
- `public void SizeAboveTheLimit_IsBroughtDownToFit()` - _(no documentation)_
- `public void InvalidSize_BlocksExportOfPicturesOnly(string text)` - _(no documentation)_
- `public void Export_RemembersTheChoices_CancelDoesNot()` - _(no documentation)_
- `public void Start_InvalidSetting_UsesTheDefaults(string json)` - _(no documentation)_
- `public Task Preview_AfterTheOptionsRest_ShowsTheFileSize()` - _(no documentation)_
- `public Task Preview_OptionChanged_ReplacesTheWaitingOne()` - _(no documentation)_
- `public Task Preview_Fails_SaysSoAndExportStaysPossible()` - _(no documentation)_
- `public Task Stop_CancelsTheWaitingPreview()` - _(no documentation)_

## EyedropperImageTests (class)

`public class EyedropperImageTests`

Source: `tests/PressToShape.App.Tests/EyedropperImageTests.cs:12-105`

_(no documentation)_

**Members**

- `public void Pick_Image_TakesThePixelAtThePoint()` - _(no documentation)_
- `public void Pick_FlippedImage_TakesTheMirroredPixel()` - _(no documentation)_
- `public void Pick_CroppedImage_TakesThePixelOfTheShownPart()` - _(no documentation)_
- `public void Pick_RotatedImage_TakesThePixelUnderThePoint()` - _(no documentation)_
- `public void Pick_TransparentPart_TakesWhatLiesBelow()` - _(no documentation)_
- `public void Pick_ImageInAMirror_TakesThePixelOrWhatLiesBelow(double x, bool onPicture)` - _(no documentation)_

## EyedropperTests (class)

`public class EyedropperTests`

Source: `tests/PressToShape.App.Tests/EyedropperTests.cs:11-155`

_(no documentation)_

**Members**

- `public void Click_OnAShapeWithFill_ReportsTheFillWithAlphaAndEndsThePick()` - _(no documentation)_
- `public void Click_OnAShapeWithoutFill_ReportsTheStroke()` - _(no documentation)_
- `public void Click_OnAShapeWithNoFillAndNoStroke_ReportsNothingAndEndsThePick()` - _(no documentation)_
- `public void Click_OverlappingShapes_TakesTheTopmost()` - _(no documentation)_
- `public void Click_OnEmptyCanvas_ChangesNothingAndEndsThePick()` - _(no documentation)_
- `public void Click_DuringAPickWithTheSelectTool_DoesNotSelectOrDrag()` - _(no documentation)_
- `public void Click_AfterThePickEnded_WorksAsBefore()` - _(no documentation)_
- `public void Escape_DuringAPick_EndsItWithoutAColorAndWithoutClearingTheSelection()` - _(no documentation)_
- `public void CanvasClick_DuringAPick_IsTakenByThePickWithAnyTool(string toolName)` - _(no documentation)_

## EyedropperToolTests (class)

`public class EyedropperToolTests`

Source: `tests/PressToShape.App.Tests/EyedropperToolTests.cs:11-126`

_(no documentation)_

**Members**

- `public void Click_OnAShape_SetsTheFillOfTheSelectionAsOneStep()` - _(no documentation)_
- `public void ShiftClick_OnAShape_SetsTheStrokeToTheShapesFillColor()` - _(no documentation)_
- `public void Click_WithNothingSelected_ChangesTheDefaultsAndNoStep()` - _(no documentation)_
- `public void Click_OnEmptyCanvas_ChangesNothing()` - _(no documentation)_
- `public void Click_StaysOnTheEyedropperToolAndKeepsTheSelection()` - _(no documentation)_
- `public void FlyoutPick_StillWorksWithAnotherToolActive()` - _(no documentation)_

## FakeCatalog (class)

`internal sealed class FakeCatalog : ITranslationCatalog`

Source: `tests/PressToShape.App.Tests/FakeLocalizer.cs:7-17`

A dictionary-based translation catalog for tests.

**Members**

- `public FakeCatalog(Dictionary<string, string> entries)` - _(no documentation)_
- `public string? Translate(string text)` - Keys are the message id, or "context|id" for texts with a context.
- `public string? Translate(string context, string text)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Localization.ITranslationCatalog`

## FakeCatalogSource (class)

`internal sealed class FakeCatalogSource : ICatalogSource`

Source: `tests/PressToShape.App.Tests/FakeLocalizer.cs:20-37`

A catalog source for tests: one dictionary per language code. Counts the loads.

**Members**

- `public int LoadCount { get; private set; }` - _(no documentation)_
- `public FakeCatalogSource Add(string code, Dictionary<string, string> entries)` - _(no documentation)_
- `public ITranslationCatalog? Load(string languageCode)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Localization.ICatalogSource`

## FakeCrashReportStore (class)

`internal sealed class FakeCrashReportStore : ICrashReportStore`

Source: `tests/PressToShape.App.Tests/FakeCrashReportStore.cs:7-24`

_(no documentation)_

**Members**

- `public List<(Exception Error, bool EndsApp)> Written { get; }` - _(no documentation)_
- `public string? Unannounced { get; set; }` - The report that waits to be announced. It is given once.
- `public string Folder { get; set; }` - _(no documentation)_
- `public void Write(Exception error, bool endsApp)` - _(no documentation)_
- `public string? TakeUnannounced()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.ICrashReportStore`

## FakeDrawingLibrary (class)

`internal sealed class FakeDrawingLibrary : IDrawingLibrary`

Source: `tests/PressToShape.App.Tests/FakeDrawingLibrary.cs:10-113`

Drawings in memory. Every change gets a later time than the one before.

**Members**

- `public Dictionary<Guid, Stored> Drawings { get; }` - _(no documentation)_
- `public int WriteCount { get; private set; }` - _(no documentation)_
- `public Exception? Failure { get; set; }` - _(no documentation)_
- `public HashSet<Guid> Undeletable { get; }` - Drawings whose delete fails.
- `public bool HasReopenMarker { get; set; }` - _(no documentation)_
- `public Guid Add(string? name, byte[] bytes, bool readable = true)` - _(no documentation)_
- `public IReadOnlyList<DrawingEntry> List()` - _(no documentation)_
- `public byte[] Read(Guid id)` - _(no documentation)_
- `public Guid Create(string name, byte[] bytes)` - _(no documentation)_
- `public void Write(Guid id, byte[] bytes)` - _(no documentation)_
- `public void SetName(Guid id, string name)` - _(no documentation)_
- `public Guid Duplicate(Guid id, string name)` - _(no documentation)_
- `public void Delete(Guid id)` - _(no documentation)_
- `public byte[]? ReadThumbnail(Guid id)` - _(no documentation)_
- `public void WriteThumbnail(Guid id, byte[] png, DateTimeOffset changedAt)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IDrawingLibrary`

### FakeDrawingLibrary.Stored (class)

`internal sealed class FakeDrawingLibrary.Stored`

Source: `tests/PressToShape.App.Tests/FakeDrawingLibrary.cs:99-112`

_(no documentation)_

**Members**

- `public string? Name { get; set; }` - _(no documentation)_
- `public byte[] Bytes { get; set; }` - _(no documentation)_
- `public DateTimeOffset ChangedAt { get; set; }` - _(no documentation)_
- `public DateTimeOffset? ThumbnailAt { get; set; }` - _(no documentation)_
- `public byte[]? Thumbnail { get; set; }` - _(no documentation)_
- `public bool IsReadable { get; set; }` - _(no documentation)_

## FakeExportDialogs (class)

`internal sealed class FakeExportDialogs : IExportDialogs`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:128-147`

Chooses a format in the export dialog and confirms it, or cancels.

**Members**

- `public ExportFormat Format { get; set; }` - _(no documentation)_
- `public bool Transparent { get; set; }` - _(no documentation)_
- `public bool Confirms { get; set; }` - _(no documentation)_
- `public Task ShowAsync(ExportViewModel viewModel)` - _(no documentation)_
- `public ExportServices Services(ISettingsStore? settings = null)` - Services that export through the real exporter, which needs no window for SVG.

**Relationships**

- Implements `PressToShape.App.Services.IExportDialogs`

## FakeFileDialogs (class)

`internal sealed class FakeFileDialogs : IFileDialogs`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:58-125`

Returns queued answers instead of showing pickers, and records what it was asked.

**Members**

- `public Queue<string?> OpenAnswers { get; }` - _(no documentation)_
- `public Queue<string?> SaveAnswers { get; }` - _(no documentation)_
- `public Queue<string?> ExportAnswers { get; }` - _(no documentation)_
- `public List<string> SuggestedSaveNames { get; }` - _(no documentation)_
- `public List<string> SuggestedExportNames { get; }` - _(no documentation)_
- `public int OpenCount { get; private set; }` - _(no documentation)_
- `public Exception? Failure { get; set; }` - _(no documentation)_
- `public Queue<string[]> ImageAnswers { get; }` - _(no documentation)_
- `public Task<IReadOnlyList<string>> PickImagesAsync()` - _(no documentation)_
- `public Task<IReadOnlyList<string>> PickForDrawingAsync()` - Takes the image answers too: in the drawing both pickers stand for "choose files".
- `public Queue<string[]> ImportAnswers { get; }` - For an import of several files. Without one, the next open answer is the one file that is picked.
- `public Task<IReadOnlyList<string>> PickImportAsync()` - _(no documentation)_
- `public Task<string?> PickProjectToOpenAsync()` - _(no documentation)_
- `public Task<string?> PickProjectToSaveAsync(string suggestedFileName)` - _(no documentation)_
- `public List<ExportFormat> AskedFormats { get; }` - _(no documentation)_
- `public Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format)` - _(no documentation)_
- `public Queue<string?> PaletteOpenAnswers { get; }` - _(no documentation)_
- `public Queue<PickedPaletteTarget?> PaletteSaveAnswers { get; }` - _(no documentation)_
- `public List<string> SuggestedPaletteNames { get; }` - _(no documentation)_
- `public Task<string?> PickPaletteToOpenAsync()` - _(no documentation)_
- `public Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IFileDialogs`
- Injected into `PressToShape.App.Tests.TestShell`

## FakeFileStore (class)

`internal sealed class FakeFileStore : IFileStore`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:14-55`

An in-memory file system. Can be told to fail on write or read.

**Members**

- `public Dictionary<string, byte[]> Files { get; }` - _(no documentation)_
- `public Exception? WriteFailure { get; set; }` - _(no documentation)_
- `public Exception? ReadFailure { get; set; }` - _(no documentation)_
- `public int WriteCount { get; private set; }` - _(no documentation)_
- `public List<string> Released { get; }` - The paths that the service said it will not use again.
- `public void Release(string path)` - _(no documentation)_
- `public Task<byte[]> ReadAllBytesAsync(string path, long maxBytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_
- `public Task WriteAllBytesAtomicAsync(string path, byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IFileStore`
- Injected into `PressToShape.App.Tests.TestShell`

## FakeLocalizer (class)

`internal static class FakeLocalizer`

Source: `tests/PressToShape.App.Tests/FakeLocalizer.cs:40-47`

Creates real PressToShape.App.Localization.Localizer instances with fake German translations.

**Members**

- `public Localizer Create(string initialLanguage = "en", Dictionary<string, string>? german = null)` - _(no documentation)_

## FakeMessageDialogs (class)

`internal sealed class FakeMessageDialogs : IMessageDialogs`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:150-239`

Answers the unsaved-changes question with a fixed or queued choice, and records questions and errors.

**Members**

- `public UnsavedChoice Answer { get; set; }` - _(no documentation)_
- `public List<string> Questions { get; }` - _(no documentation)_
- `public List<string> Errors { get; }` - _(no documentation)_
- `public Exception? AskFailure { get; set; }` - Thrown by the unsaved-changes question, to test the flows that ask it.
- `public Exception? ErrorFailure { get; set; }` - Thrown by the error message, to test a dialog that cannot be shown.
- `public Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)` - _(no documentation)_
- `public int? ReferenceAnswer { get; set; }` - _(no documentation)_
- `public List<IReadOnlyList<string>> ReferenceQuestions { get; }` - _(no documentation)_
- `public Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)` - _(no documentation)_
- `public PenOnlyChoice PenOnlyAnswer { get; set; }` - _(no documentation)_
- `public int PenOnlyQuestions { get; private set; }` - _(no documentation)_
- `public Task<PenOnlyChoice> AskPenOnlyAsync()` - _(no documentation)_
- `public OverwriteChoice OverwriteAnswer { get; set; }` - _(no documentation)_
- `public List<string> OverwriteQuestions { get; }` - _(no documentation)_
- `public Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)` - _(no documentation)_
- `public PaletteImportChoice PaletteAnswer { get; set; }` - _(no documentation)_
- `public int PaletteQuestionCount { get; private set; }` - _(no documentation)_
- `public string? PaletteQuestionTitle { get; private set; }` - _(no documentation)_
- `public Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)` - _(no documentation)_
- `public Queue<string?> NameAnswers { get; }` - The names typed into the name question, in order. None left, or null, means cancel.
- `public List<string> SuggestedPaletteNames { get; }` - _(no documentation)_
- `public PaletteClashChoice ClashAnswer { get; set; }` - _(no documentation)_
- `public List<(string Name, bool CanReplace)> ClashQuestions { get; }` - _(no documentation)_
- `public Task<string?> AskPaletteNameAsync(string title, string suggested)` - _(no documentation)_
- `public Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)` - _(no documentation)_
- `public Task ShowErrorAsync(string message)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IMessageDialogs`
- Injected into `PressToShape.App.Tests.SelectionAndPropertiesIntegrationTests.Session`
- Injected into `PressToShape.App.Tests.TestShell`

## FakeOrphan (class)

`internal sealed class FakeOrphan : IOrphanedCopy`

Source: `tests/PressToShape.App.Tests/FakeRecoveryStore.cs:46-59`

_(no documentation)_

**Members**

- `public FakeOrphan(byte[] bytes)` - _(no documentation)_
- `public bool Deleted { get; private set; }` - _(no documentation)_
- `public bool Disposed { get; private set; }` - _(no documentation)_
- `public bool TooLarge { get; set; }` - _(no documentation)_
- `public byte[] Read()` - _(no documentation)_
- `public void Delete()` - _(no documentation)_
- `public void Dispose()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IOrphanedCopy`

## FakePaletteStore (class)

`internal sealed class FakePaletteStore : IPaletteStore`

Source: `tests/PressToShape.App.Tests/FakePaletteStore.cs:6-29`

_(no documentation)_

**Members**

- `public PaletteData Data { get; set; }` - _(no documentation)_
- `public FakePaletteStore WithEmptyDefault()` - A store whose default palette is empty, so that new drawings have no swatches.
- `public bool FailsToSave { get; set; }` - _(no documentation)_
- `public int Saves { get; private set; }` - _(no documentation)_
- `public PaletteData Load()` - _(no documentation)_
- `public void Save(PaletteData data)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Settings.IPaletteStore`

## FakePickedFile (class)

`internal sealed class FakePickedFile : IPickedFile`

Source: `tests/PressToShape.App.Tests/FakePickedFile.cs:12-101`

A picked file kept in memory. Like the Android one, opening it for writing empties it at once. It can be told to fail after a number of written bytes, to simulate a full disk, and to fail when it is opened.

**Members**

- `public FakePickedFile(string name, byte[]? content = null)` - _(no documentation)_
- `public byte[] Content { get; set; }` - _(no documentation)_
- `public int? FailWritingAfterBytes { get; set; }` - Writing fails after this many bytes of one write stream. null means it never fails.
- `public Exception? OpenReadFailure { get; set; }` - _(no documentation)_
- `public int WriteOpenCount { get; private set; }` - _(no documentation)_
- `public string Name { get; }` - _(no documentation)_
- `public Task<Stream> OpenReadAsync()` - _(no documentation)_
- `public Task<Stream> OpenWriteAsync()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IPickedFile`
- Injected into `PressToShape.App.Tests.FakePickedFile.WriteStream`

## FakeRecoveryStore (class)

`internal sealed class FakeRecoveryStore : IRecoveryStore`

Source: `tests/PressToShape.App.Tests/FakeRecoveryStore.cs:9-18`

Recovery copies in memory.

**Members**

- `public List<FakeOrphan> Orphans { get; }` - _(no documentation)_
- `public FakeSlot Slot { get; }` - _(no documentation)_
- `public IRecoverySlot CreateSlot()` - _(no documentation)_
- `public IReadOnlyList<IOrphanedCopy> ClaimOrphans()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IRecoveryStore`

## FakeSettingsDialogs (class)

`internal sealed class FakeSettingsDialogs : ISettingsDialogs`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:286-327`

A settings window that stays open until the test closes it.

**Members**

- `public int ShowCount { get; private set; }` - _(no documentation)_
- `public SettingsViewModel? Shown { get; private set; }` - _(no documentation)_
- `public bool Throws { get; set; }` - Makes the next PressToShape.App.Tests.FakeSettingsDialogs.ShowAsync throw.
- `public Task ShowAsync(SettingsViewModel viewModel)` - _(no documentation)_
- `public void Close(bool ok)` - Closes the window the way OK or Cancel does: the view model says so, then the window goes away.
- `public void CloseWithoutChoice()` - Closes the window without any choice, like the close button of the window.

**Relationships**

- Implements `PressToShape.App.Services.ISettingsDialogs`

## FakeShutdown (class)

`internal sealed class FakeShutdown : IAppShutdown`

Source: `tests/PressToShape.App.Tests/FakeShutdown.cs:6-11`

Counts the requests to close the app.

**Members**

- `public int Calls { get; private set; }` - _(no documentation)_
- `public void Shutdown()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IAppShutdown`

## FakeSlot (class)

`internal sealed class FakeSlot : IRecoverySlot`

Source: `tests/PressToShape.App.Tests/FakeRecoveryStore.cs:20-44`

_(no documentation)_

**Members**

- `public byte[]? Copy { get; private set; }` - _(no documentation)_
- `public int WriteCount { get; private set; }` - _(no documentation)_
- `public bool Disposed { get; private set; }` - _(no documentation)_
- `public Exception? Failure { get; set; }` - _(no documentation)_
- `public void Write(byte[] bytes)` - _(no documentation)_
- `public void Delete()` - _(no documentation)_
- `public void Dispose()` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IRecoverySlot`

## FakeThumbnails (class)

`internal sealed class FakeThumbnails : IDocumentExporter`

Source: `tests/PressToShape.App.Tests/FakeThumbnails.cs:10-22`

Stands in for the renderer, which must only be used on the thread of the headless UI.

**Members**

- `public int Count { get; private set; }` - _(no documentation)_
- `public Task<byte[]> ExportAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_
- `public Task<ExportPreview> PreviewAsync(Document document, ExportOptions options, CancellationToken cancellation = default(CancellationToken))` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IDocumentExporter`

## FakeUriLauncher (class)

`internal sealed class FakeUriLauncher : IUriLauncher`

Source: `tests/PressToShape.App.Tests/LinkOpenerTests.cs:35-46`

Records the addresses instead of opening a browser.

**Members**

- `public bool Succeeds { get; init; }` - _(no documentation)_
- `public List<Uri> Opened { get; }` - _(no documentation)_
- `public Task<bool> OpenAsync(Uri uri)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Services.IUriLauncher`

## FileAssociationSettingsTests (class)

`public class FileAssociationSettingsTests`

Source: `tests/PressToShape.App.Tests/FileAssociationSettingsTests.cs:9-109`

_(no documentation)_

**Members**

- `public Task Settings_SwitchTurnedOn_RegistersOnlyAfterOk(bool accept, bool registered)` - _(no documentation)_
- `public Task Settings_RestoreDefaults_Unregisters()` - _(no documentation)_
- `public Task Settings_RegisteringFails_TellsIt()` - _(no documentation)_
- `public Task Settings_WithoutAssociation_DoesNotOfferTheSwitch()` - _(no documentation)_
- `public Task Start_RefreshesTheRegistration()` - _(no documentation)_

## GalleryImageImportTests (class)

`public class GalleryImageImportTests`

Source: `tests/PressToShape.App.Tests/GalleryImageImportTests.cs:13-66`

_(no documentation)_

**Members**

- `public GalleryImageImportTests()` - _(no documentation)_
- `public Task Import_Picture_MakesADrawingInItsSizeNamedAfterTheFile()` - _(no documentation)_
- `public Task Import_Mixed_EachBecomesADrawingAndFailuresAreNamed()` - _(no documentation)_

## GalleryViewModelTests (class)

`public class GalleryViewModelTests`

Source: `tests/PressToShape.App.Tests/GalleryViewModelTests.cs:15-342`

_(no documentation)_

**Members**

- `public GalleryViewModelTests()` - _(no documentation)_
- `public Task Refresh_ListsTheLastChangedFirstWithThumbnails()` - _(no documentation)_
- `public Task Refresh_NoDrawings_IsEmpty()` - _(no documentation)_
- `public Task Refresh_LostName_GetsTheNextUntitled()` - _(no documentation)_
- `public Task Refresh_BrokenDrawing_OffersDeleteOnly()` - _(no documentation)_
- `public Task Open_AndNew_AreLeftToTheShell()` - _(no documentation)_
- `public Task Rename_TakenName_GetsANumber()` - _(no documentation)_
- `public Task Duplicate_AddsACopyAsTheNewest()` - _(no documentation)_
- `public Task Delete_AsksFirst(int answer, int left)` - _(no documentation)_
- `public Task SaveCopy_WritesTheDrawingToThePickedFile()` - _(no documentation)_
- `public Task Import_AddsACopyNamedAfterTheFile()` - _(no documentation)_
- `public Task Import_BadFile_ShowsTheReasonAndAddsNothing()` - _(no documentation)_
- `public Task Refresh_StorageFails_ShowsAnErrorAndNothing()` - _(no documentation)_
- `public Task UnreadableCopy_IsATileWhoseDeleteRemovesTheCopy()` - _(no documentation)_
- `public Task Select_StartsWithNothingTickedAndDeleteOff()` - _(no documentation)_
- `public Task SelectAll_TicksEveryTileAndCancelLeavesThemAll()` - _(no documentation)_
- `public Task DeleteSelected_Confirmed_DeletesTheTickedAndLeavesTheMode()` - _(no documentation)_
- `public Task DeleteSelected_Refused_KeepsDrawingsAndTicks()` - _(no documentation)_
- `public Task Refresh_WhileSelecting_KeepsTheTicks()` - _(no documentation)_
- `public Task ClosingTheGallery_LeavesSelectMode()` - _(no documentation)_
- `public Task DeleteSelected_OneFails_DeletesTheOthersAndSaysSoOnce()` - _(no documentation)_
- `public Task DeleteSelected_AnUnreadableCopy_IsRemovedToo()` - _(no documentation)_

## GalleryViewTests (class)

`public class GalleryViewTests`

Source: `tests/PressToShape.App.Tests/GalleryViewTests.cs:18-158`

_(no documentation)_

**Members**

- `public void Tiles_AreShownWithTargetsLargeEnough()` - _(no documentation)_
- `public void NoDrawings_SaysSoAndOffersNewAndImport()` - _(no documentation)_
- `public void ManyDrawings_ScrollUnderNewAndImport()` - _(no documentation)_
- `public void Tile_ClickOpens_AndTheMoreButtonShowsTheMenu()` - _(no documentation)_
- `public void Tile_AfterTheMenuWasAskedFor_TheReleaseDoesNotOpen()` - _(no documentation)_
- `public void SelectMode_ATapTicksAndThereIsNoMenu()` - _(no documentation)_

## GeneratorBarPlacementTests (class)

`public class GeneratorBarPlacementTests`

Source: `tests/PressToShape.App.Tests/GeneratorBarPlacementTests.cs:8-51`

_(no documentation)_

**Members**

- `public void Of_RoomBelow_IsCenteredBelowTheStepper()` - _(no documentation)_
- `public void Of_NoRoomBelow_GoesAbove()` - _(no documentation)_
- `public void Of_NoRoomBelowOrAbove_StaysInsideAtTheBottom()` - _(no documentation)_
- `public void Of_StepperAtTheBottomEdge_DoesNotCoverIt()` - _(no documentation)_
- `public void Of_GeneratorAtTheSide_StaysInsideTheCanvas()` - _(no documentation)_

## GeneratorBarViewModelTests (class)

`public class GeneratorBarViewModelTests`

Source: `tests/PressToShape.App.Tests/GeneratorBarViewModelTests.cs:11-118`

_(no documentation)_

**Members**

- `public void Layout_Click_IsOneStepAndTheActiveOneRecordsNothing()` - _(no documentation)_
- `public void Looks_StackToggleOffAndReset()` - _(no documentation)_
- `public void Colors_UsePaletteAndClearAreOnlyEnabledWhenTheyDoSomething()` - _(no documentation)_
- `public void IsVisible_HiddenWhileDraggingEditingACopyOtherToolOrSwitchedOff()` - _(no documentation)_

## GeneratorBarViewTests (class)

`public class GeneratorBarViewTests`

Source: `tests/PressToShape.App.Tests/GeneratorBarViewTests.cs:19-55`

_(no documentation)_

**Members**

- `public void Bar_SitsBelowTheGeneratorAndAClickKeepsTheSelection()` - _(no documentation)_

## GeneratorColorsViewModelTests (class)

`public class GeneratorColorsViewModelTests`

Source: `tests/PressToShape.App.Tests/GeneratorColorsViewModelTests.cs:12-91`

_(no documentation)_

**Members**

- `public void AddMoveAndRemove_ChangeTheList()` - _(no documentation)_
- `public void Picker_PreviewsAndRecordsOneStep()` - _(no documentation)_
- `public void TargetAndMode_Chosen_ChangeTheSettings()` - _(no documentation)_
- `public void Add_FullList_Disabled()` - _(no documentation)_

## GeneratorCopyDragTests (class)

`public class GeneratorCopyDragTests`

Source: `tests/PressToShape.App.Tests/GeneratorCopyDragTests.cs:10-148`

_(no documentation)_

**Members**

- `public void Click_OnAMarker_OpensOnlyItsHandlesAndRecordsNothing()` - _(no documentation)_
- `public void Click_WhileACopyIsOpen(double x, double y, object expected)` - _(no documentation)_
- `public void Drag_OnAMarker_MovesTheGenerator()` - _(no documentation)_
- `public void Drag_ACopyHandle_IsOneStep(double x, double y, double toX, double toY)` - _(no documentation)_
- `public void Escape_CancelsTheDragThenClosesTheCopyThenDeselects()` - _(no documentation)_
- `public void Hover_NamesMarkersAndCopyHandlesAndADragShowsTheValue()` - _(no documentation)_

## GeneratorCopyHandlesTests (class)

`public class GeneratorCopyHandlesTests`

Source: `tests/PressToShape.App.Tests/GeneratorCopyHandlesTests.cs:10-129`

_(no documentation)_

**Members**

- `public void Handles_Square_HasEveryHandle()` - _(no documentation)_
- `public void Handles_Text_HasNoWidthAndHeight()` - _(no documentation)_
- `public void Drag_Size_ChangesOnlyThatEndAndTheCopyFollowsThePointer()` - _(no documentation)_
- `public void Drag_WidthAndHeight_ChangeOneSide()` - _(no documentation)_
- `public void Drag_Opacity_FollowsTheSliderAndStopsAtItsEnds()` - _(no documentation)_
- `public void Drag_Rotation_TurnsTheCopyWithThePointer(bool mirrored, double expected)` - _(no documentation)_
- `public void Drag_Rotation_OfACircleThatTurnsWithIt_AddsToTheTurn()` - _(no documentation)_
- `public void Drag_WithRandomness_MovesTheDrawnValueByAsMuch()` - _(no documentation)_
- `public void Drag_ByDistance_GivesThatCopyTheDraggedValue()` - _(no documentation)_

## GeneratorCopyMarkerTests (class)

`public class GeneratorCopyMarkerTests`

Source: `tests/PressToShape.App.Tests/GeneratorCopyMarkerTests.cs:10-78`

_(no documentation)_

**Members**

- `public void Markers_Grid_SitOnTheFirstAndLastCopy()` - _(no documentation)_
- `public void Markers_OnOneSpot_SitSideBySide()` - _(no documentation)_
- `public void Markers_OneCopy_HasOnlyTheFirst()` - _(no documentation)_
- `public void Markers_SmallOnTheScreenOrHiddenSources_AreNone()` - _(no documentation)_
- `public void EditedCopy_ClosesOnSelectionToolLayoutAndUndo()` - _(no documentation)_

## GeneratorDragTests (class)

`public class GeneratorDragTests`

Source: `tests/PressToShape.App.Tests/GeneratorDragTests.cs:10-138`

_(no documentation)_

**Members**

- `public void Drag_Handle_IsOneStep()` - _(no documentation)_
- `public void Press_WithoutMove_RecordsNothing()` - _(no documentation)_
- `public void Abort_PutsTheSettingsBack()` - _(no documentation)_
- `public void Press_LockedGenerator_StartsNoDrag()` - _(no documentation)_
- `public void Drag_ArcEnd_StopsWhereTheEndsMeet(double sweep, double turn, double expected)` - _(no documentation)_
- `public void Drag_ArcEnd_ClosedAndBack_OpensWhereThePointerComesBackToTheStart()` - _(no documentation)_
- `public void Drag_ArcStart_BackPastTheEnd_StaysClosed()` - _(no documentation)_

## GeneratorEditorTests (class)

`public class GeneratorEditorTests`

Source: `tests/PressToShape.App.Tests/GeneratorEditorTests.cs:13-159`

_(no documentation)_

**Members**

- `public void CanMake_WithoutSelection_False()` - _(no documentation)_
- `public Task MakeAsync_Selection_IsOneStepAndSelectsTheGenerator()` - _(no documentation)_
- `public Task MakeAsync_Selection_DoesNotOpenTheNewGenerator()` - _(no documentation)_
- `public Task Change_Setting_IsOneStep()` - _(no documentation)_
- `public Task Preview_ThenCommit_IsOneStep()` - _(no documentation)_
- `public Task Change_ValueNotAccepted_ChangesNothing()` - _(no documentation)_
- `public Task ShuffleExpandAndRelease_Work()` - _(no documentation)_
- `public Task RemoveAsync_InsideTheGenerator_LeavesItAndRemovesIt()` - _(no documentation)_
- `public Task RemoveAsync_SourceOfAGeneratorInsideAGroup_EntersThatGroup()` - _(no documentation)_

## GeneratorHandlesTests (class)

`public class GeneratorHandlesTests`

Source: `tests/PressToShape.App.Tests/GeneratorHandlesTests.cs:10-313`

_(no documentation)_

**Members**

- `public void Positions_TouchLayout_KeepsTheCircleHandlesAFingerApart(double sweep, double start, double end, double zoom)` - _(no documentation)_
- `public void Positions_TouchLayoutNoRoomForAll_HasOnlyTheRadiusHandleUntilZoomedIn()` - _(no documentation)_
- `public void Positions_TouchLayoutTinyCircle_HasNoSpiralKnob()` - _(no documentation)_
- `public void Drag_TouchLayoutSpreadHandle_PressWithoutMoveChangesNothing()` - _(no documentation)_
- `public void Positions_Grid_HasOnlyTheSpacingPills()` - _(no documentation)_
- `public void Positions_GridSmallOnTheScreen_HasNoPills()` - _(no documentation)_
- `public void Drag_SpacingPill_StaysUnderThePointerAndKeepsTheFirstCopy(double angle, bool mirrored)` - _(no documentation)_
- `public void Drag_SecondGap_KeepsThePressedPointUnderThePointer()` - _(no documentation)_
- `public void Hit_Grid_FindsTheGapsButNotTheCopies(double x, double y, object? expected)` - _(no documentation)_
- `public void Drag_Ring_ChangesBothRadiiAndStopsAtZero()` - _(no documentation)_
- `public void Drag_SpiralKnob_ChangesOnlyTheEndRadius()` - _(no documentation)_
- `public void Drag_ArcEnd_ChangesTheSweep(double sweep, double from, double to, double expected)` - _(no documentation)_
- `public void Drag_ArcStart_KeepsTheEnd()` - _(no documentation)_
- `public void Hit_Circle_FindsTheRingBetweenTheCopies()` - _(no documentation)_
- `public void Drag_Area_ChangesOneSideAroundTheCenter()` - _(no documentation)_
- `public void Positions_ArcKnobs_LieOnTheEndsOfTheTrack()` - _(no documentation)_
- `public void Positions_ArcKnobsAtTheSamePlace_MoveApart(double sweep, int side)` - _(no documentation)_
- `public void Track_SmallOnTheScreenOrNotACircle_IsEmpty()` - _(no documentation)_
- `public void Hit_OnlyNearAHandle()` - _(no documentation)_
- `public void Positions_Circle_HasTheRadiusHandleInTheGapAtTheBottomLeft()` - _(no documentation)_
- `public void Positions_Circle_RadiusAndSpiralKnobNeverShareAPlace(int count)` - _(no documentation)_
- `public void Drag_SpiralKnob_SnapsBackToACircle(double to, double expected)` - _(no documentation)_
- `public void Home_OnlyForASpiral_IsOnTheStartRadius()` - _(no documentation)_

## GeneratorLabelTests (class)

`public class GeneratorLabelTests`

Source: `tests/PressToShape.App.Tests/GeneratorLabelTests.cs:10-72`

_(no documentation)_

**Members**

- `public void Hover_OverAHandle_NamesItAndShowsItsDirection()` - _(no documentation)_
- `public void Release_AfterADrag_TellsTheCanvasThatTheValueIsGone()` - _(no documentation)_
- `public void Drag_OfASpacing_ShowsTheValueAndTheGap()` - _(no documentation)_

## GeneratorLayersTests (class)

`public class GeneratorLayersTests`

Source: `tests/PressToShape.App.Tests/GeneratorLayersTests.cs:11-30`

_(no documentation)_

**Members**

- `public void Row_Generator_HasItsOwnNameAndCannotBeUngrouped()` - _(no documentation)_

## GeneratorMenuTests (class)

`public class GeneratorMenuTests`

Source: `tests/PressToShape.App.Tests/GeneratorMenuTests.cs:8-38`

_(no documentation)_

**Members**

- `public void GeneratorMenu_HasAllCommands()` - _(no documentation)_
- `public void GeneratorMenu_EnablementFollowsTheSelection()` - _(no documentation)_

## GeneratorMenuToolTests (class)

`public class GeneratorMenuToolTests`

Source: `tests/PressToShape.App.Tests/GeneratorMenuToolTests.cs:8-29`

_(no documentation)_

**Members**

- `public void MakeGenerator_WithADrawingTool_SwitchesToSelect(string tool)` - _(no documentation)_

## GeneratorOverlayTests (class)

`public class GeneratorOverlayTests`

Source: `tests/PressToShape.App.Tests/GeneratorOverlayTests.cs:10-79`

_(no documentation)_

**Members**

- `public void Build_Grid_HasHandlesWithTheirDirectionAndNoOutline()` - _(no documentation)_
- `public void Build_CircleAndScatter_ShowWhatTheyCover(GeneratorLayoutType layout)` - _(no documentation)_
- `public void Build_WithAnOpenCopy_ShowsItsHandlesInPlaceOfTheOthers()` - _(no documentation)_
- `public void Build_Circle_HasATrack()` - _(no documentation)_
- `public void Build_SmallCircle_HasNoArcHandles()` - _(no documentation)_
- `public void Build_OtherToolOrLockedGenerator_HasNoHandles(object tool, bool locked)` - _(no documentation)_

## GeneratorPanelViewModelTests (class)

`public class GeneratorPanelViewModelTests`

Source: `tests/PressToShape.App.Tests/GeneratorPanelViewModelTests.cs:12-108`

_(no documentation)_

**Members**

- `public void Panel_ShowsTheSettingsOfTheSelectedGenerator()` - _(no documentation)_
- `public void Number_Typed_IsOneStep()` - _(no documentation)_
- `public void Count_TooLarge_IsLimitedAndTold()` - _(no documentation)_
- `public void Layout_Chosen_ChangesAndKeepsTheOtherSettings()` - _(no documentation)_
- `public void Variation_Typed_ChangesOnlyThatValue()` - _(no documentation)_
- `public void Shuffle_NewSeed()` - _(no documentation)_

## GeneratorSourceEditingTests (class)

`public class GeneratorSourceEditingTests`

Source: `tests/PressToShape.App.Tests/GeneratorSourceEditingTests.cs:9-50`

_(no documentation)_

**Members**

- `public void NodeTool_ClickOnACopy_EntersTheGeneratorSoTheSourceIsDrawn(bool nodeTool)` - _(no documentation)_
- `public void LeaveGroup_FromASource_SelectsTheGenerator()` - _(no documentation)_

## GeneratorTransformTests (class)

`public class GeneratorTransformTests`

Source: `tests/PressToShape.App.Tests/GeneratorTransformTests.cs:10-77`

_(no documentation)_

**Members**

- `public void Move_Generator_MovesTheCopies()` - _(no documentation)_
- `public void RotateQuarter_Generator_TurnsTheCopies()` - _(no documentation)_
- `internal void Flip_Generator_MirrorsTheCopies(FlipAxis axis)` - _(no documentation)_
- `public void Resize_GeneratorByOneSide_StaysProportional()` - _(no documentation)_
- `public void Move_Result_IsNotTheSameInstance()` - _(no documentation)_

## GettextCatalogTests (class)

`public class GettextCatalogTests`

Source: `tests/PressToShape.App.Tests/GettextCatalogTests.cs:8-77`

_(no documentation)_

**Members**

- `public void GermanCatalog_IsEmbedded_AndLoads()` - _(no documentation)_
- `public void KnownTexts_AreTranslated()` - _(no documentation)_
- `public void UnknownTexts_ReturnNull()` - _(no documentation)_
- `public void English_HasNoCatalog()` - _(no documentation)_
- `public void MissingOrInvalidLanguage_ReturnsNull(string code)` - _(no documentation)_
- `public void CorruptStream_Throws_ButTheSourceNeverDoes()` - _(no documentation)_
- `public void LocalizerWithTheEmbeddedSource_TranslatesGerman()` - _(no documentation)_

## GlyphOutlinesTests (class)

`public class GlyphOutlinesTests`

Source: `tests/PressToShape.App.Tests/GlyphOutlinesTests.cs:11-201`

_(no documentation)_

**Members**

- `public void FromPath_Square_IsOneClosedContourOfFourCornerNodes()` - _(no documentation)_
- `public void FromPath_Offset_MovesEveryPoint()` - _(no documentation)_
- `public void FromPath_LastPointEqualsFirst_IsOneNodeAndKeepsTheArrivingHandle()` - _(no documentation)_
- `public void FromPath_Quad_BecomesACubicWithHandlesAtTwoThirds()` - _(no documentation)_
- `public void FromPath_Conic_IsCutIntoTwoCurves()` - _(no documentation)_
- `public void FromPath_TwoContours_GiveTwoSubPathsInOrder()` - _(no documentation)_
- `public void FromPath_ContourWithOnePoint_IsLeftOut()` - _(no documentation)_
- `public void FromPath_EmptyPath_GivesNothing()` - _(no documentation)_
- `public void FromPath_InterGlyph_HasTheContoursOfItsShape(string letter, int expected)` - _(no documentation)_
- `public void Outline_BlankText_IsNull()` - _(no documentation)_
- `public void Outline_Text_GivesClosedContoursInsideTheMeasuredBoxAtTheTextPosition()` - _(no documentation)_
- `public void Outline_SecondLine_SitsBelowTheFirst()` - _(no documentation)_
- `public void Outline_Null_Throws()` - _(no documentation)_

## GlyphRunAdvanceTests (class)

`public class GlyphRunAdvanceTests`

Source: `tests/PressToShape.App.Tests/GlyphRunAdvanceTests.cs:12-62`

_(no documentation)_

**Members**

- `public void Of_GlyphsWithAdvances_IsTheirSum()` - _(no documentation)_
- `public void Of_AdvancesWithLetterSpacing_IncludesTheSpacing()` - _(no documentation)_
- `public void Of_GlyphOffsets_DoNotChangeTheAdvance()` - _(no documentation)_
- `public void Of_RunWithoutGlyphs_IsZero()` - _(no documentation)_
- `public void Of_ZeroAdvanceGlyphs_IsZero()` - _(no documentation)_

## GradientColorFieldTests (class)

`public class GradientColorFieldTests`

Source: `tests/PressToShape.App.Tests/GradientColorFieldTests.cs:7-36`

_(no documentation)_

**Members**

- `public void SetValue_Gradient_ShowsItAndItsFirstColor()` - _(no documentation)_
- `public void SetValue_Mixed_ShowsNoPaint()` - _(no documentation)_

## GradientEyedropperTests (class)

`public class GradientEyedropperTests`

Source: `tests/PressToShape.App.Tests/GradientEyedropperTests.cs:10-97`

_(no documentation)_

**Members**

- `public void Click_OnAGradient_TakesTheColorAtThePoint()` - _(no documentation)_
- `public void CtrlClick_TakesTheWholeGradient(bool shift)` - _(no documentation)_
- `public void Touch_PicksOnRelease_AndALongPressTakesTheWholeGradient()` - _(no documentation)_
- `public void StopPick_SetsTheSelectedStop_AlsoWithCtrl()` - _(no documentation)_

## GradientInteractionTests (class)

`public class GradientInteractionTests`

Source: `tests/PressToShape.App.Tests/GradientInteractionTests.cs:9-187`

_(no documentation)_

**Members**

- `public void Drag_WithSeveralShapes_SetsEveryOneRelativeToItsBox_AsOneStep()` - _(no documentation)_
- `public void Drag_NearBoxPoints_SnapsToThem()` - _(no documentation)_
- `public void Drag_WithShift_KeepsStepsOf45Degrees()` - _(no documentation)_
- `public void DragHandle_ChangesThatShapeOnly()` - _(no documentation)_
- `public void Click_OnTheLine_AddsAStop_ThatCanBeDraggedAndDeleted()` - _(no documentation)_
- `public void Abort_DuringADrag_PutsTheGradientBack()` - _(no documentation)_
- `public void Drag_WithNothingSelected_SelectsTheShapeAndSetsIt()` - _(no documentation)_
- `public void RadialHandles_MoveTurnAndSetTheFocalPoint()` - _(no documentation)_
- `public void Drag_FlatStroke_WithTheStrokeSlot_MakesAStrokeGradient()` - _(no documentation)_

## GradientOverlayTests (class)

`public class GradientOverlayTests`

Source: `tests/PressToShape.App.Tests/GradientOverlayTests.cs:9-64`

_(no documentation)_

**Members**

- `public void Linear_HasTheEndsAndTheInnerStops_AtScreenPositions()` - _(no documentation)_
- `public void RotatedShape_TurnsTheHandles()` - _(no documentation)_
- `public void OtherTools_HaveNoGradientHandles()` - _(no documentation)_
- `public void FlatFill_HasNoHandles()` - _(no documentation)_

## GradientStopBarTests (class)

`public class GradientStopBarTests`

Source: `tests/PressToShape.App.Tests/GradientStopBarTests.cs:16-82`

_(no documentation)_

**Members**

- `public void Press_BetweenStops_AddsOne_AndDraggingMovesIt()` - _(no documentation)_
- `public void Keys_MoveAndDeleteTheSelectedStop()` - _(no documentation)_
- `public void AddStop_AtTheLimit_DoesNothing()` - _(no documentation)_

## GradientToolTests (class)

`public class GradientToolTests`

Source: `tests/PressToShape.App.Tests/GradientToolTests.cs:8-24`

_(no documentation)_

**Members**

- `public void Overlay_WithTheGradientTool_HasOutlinesButNoSelectionHandles()` - _(no documentation)_

## GradientViewModelTests (class)

`public class GradientViewModelTests`

Source: `tests/PressToShape.App.Tests/GradientViewModelTests.cs:10-129`

_(no documentation)_

**Members**

- `public void SetType_Linear_FadesFromTheColorToTransparentOnEveryShape()` - _(no documentation)_
- `public void SetType_RadialAndBack_KeepsStops_AndFlatTakesTheFirstColor()` - _(no documentation)_
- `public void SetType_NothingSelected_SetsTheDefaultOnly()` - _(no documentation)_
- `public void AddMoveDeleteStop_KeepsTheOrderAndTheSelection()` - _(no documentation)_
- `public void Preview_ThenCommit_IsOneStep()` - _(no documentation)_
- `public void Angle_Typed_TurnsTheLineOfEachShape()` - _(no documentation)_
- `public void StopSlot_Stroke_LeavesTheFill()` - _(no documentation)_

## GridLinesTests (class)

`public sealed class GridLinesTests`

Source: `tests/PressToShape.App.Tests/GridLinesTests.cs:7-154`

_(no documentation)_

**Members**

- `public void Build_SpacingTenAtFullZoom_DrawsEveryLine()` - _(no documentation)_
- `public void DrawnStep_Zoom_ChoosesTheSmallestStepFarEnoughApart(double zoomPercent, double expected)` - _(no documentation)_
- `public void Build_LowZoom_ThinsTheLinesToAtLeastEightPixels()` - _(no documentation)_
- `public void Build_OnlyLinesInsideTheVisibleRange()` - _(no documentation)_
- `public void Build_LineExactlyOnTheRangeEdge_IsIncluded()` - _(no documentation)_
- `public void Build_AnyZoom_KeepsTheLineCountBelowTheVisibleSizeOverEight(double zoomPercent, double visibleScreenPixels)` - _(no documentation)_
- `public void Build_HugeRange_IsCapped()` - _(no documentation)_
- `public void Build_UnusableSpacingOrZoom_GivesNoLines(double spacing, double zoomPercent)` - _(no documentation)_
- `public void Build_EmptyOrNonFiniteRange_GivesNoLines()` - _(no documentation)_
- `public void BuildOnScreen_LinesStandAtTheScreenPositionsOfTheDocumentLines()` - _(no documentation)_
- `public void BuildOnScreen_AtHalfZoom_LinesAreThinnedAndScaled()` - _(no documentation)_
- `public void BuildOnScreen_OriginLeftOfTheCanvas_StillStartsAtTheFirstVisibleLine()` - _(no documentation)_
- `public void BuildOnScreen_UnusableInput_GivesNoLines(double zoom, double origin)` - _(no documentation)_
- `public void BuildInScreenRect_GivesOnlyTheLinesInsideTheRectangle()` - _(no documentation)_
- `public void BuildInScreenRect_UnusableInput_GivesNoLines()` - _(no documentation)_

## GridMathTests (class)

`public sealed class GridMathTests`

Source: `tests/PressToShape.App.Tests/GridMathTests.cs:6-103`

_(no documentation)_

**Members**

- `public void Nearest_Value_GivesTheClosestLine(double value, double spacing, double expected)` - _(no documentation)_
- `public void NextLine_Value_GivesTheLineStrictlyBeyond(double value, double spacing, int direction, double expected)` - _(no documentation)_
- `public void NextLine_ValueOnALineWithFloatingPointNoise_CountsAsOnTheLine()` - _(no documentation)_
- `public void NudgeDelta_Edge_MovesToALineAndFurtherForMoreSteps(double edge, double spacing, int direction, int steps, double expected)` - _(no documentation)_
- `public void NudgeDelta_ManyPresses_DoNotDrift()` - _(no documentation)_
- `public void Methods_UnusableInput_ChangeNothing(double value, double spacing)` - _(no documentation)_
- `public void NextLine_BadDirection_ChangesNothing(int direction)` - _(no documentation)_
- `public void NudgeDelta_BadDirectionOrSteps_MovesNothing(int direction, int steps)` - _(no documentation)_

## GridNudgeTests (class)

`public sealed class GridNudgeTests`

Source: `tests/PressToShape.App.Tests/GridNudgeTests.cs:7-50`

_(no documentation)_

**Members**

- `public void Delta_WithoutTheGrid_IsOneOrTenUnits(string key, bool shift, double dx, double dy)` - _(no documentation)_
- `public void Delta_WithTheGrid_MovesTheLeftEdgeToTheNextLine(string key, double left, double spacing, double dx, double dy)` - _(no documentation)_
- `public void Delta_WithTheGridAndShift_MovesTenSpacingsFurther()` - _(no documentation)_
- `public void Delta_UpAndDown_UseTheTopEdge()` - _(no documentation)_
- `public void Delta_OtherKey_IsZero()` - _(no documentation)_

## HeadProjectReferenceTests (class)

`public class HeadProjectReferenceTests`

Source: `tests/PressToShape.App.Tests/HeadProjectReferenceTests.cs:9-52`

_(no documentation)_

**Members**

- `public void App_ProjectReferences_OnlyCore()` - _(no documentation)_
- `public void Head_ProjectReferences_OnlyApp(string csprojPath)` - _(no documentation)_
- `public void Core_ProjectReferences_Nothing()` - _(no documentation)_

## HeadlessUi (class)

`internal static class HeadlessUi`

Source: `tests/PressToShape.App.Tests/HeadlessUi.cs:39-78`

Runs code on the one thread that owns the headless Avalonia platform. Avalonia must be used from a single thread, xUnit v2 uses many. The test classes that use it belong to the collection PressToShape.App.Tests.HeadlessUi.CollectionName, so they run one after the other: a test that lets the dispatcher run its jobs (to lay out a window) would otherwise also run the jobs of a test of another class, in the middle of its own steps.

**Members**

- `public string CollectionName` - The name of the xUnit collection of every test class that uses PressToShape.App.Tests.HeadlessUi.Run``1.
- `public T Run<T>(Func<T> action)` - _(no documentation)_
- `public void Run(Action action)` - _(no documentation)_

## HeadlessUiApp (class)

`internal sealed class HeadlessUiApp : Application`

Source: `tests/PressToShape.App.Tests/HeadlessUi.cs:18-32`

The application of the headless UI tests: the real theme and control styles, but not the real startup, which would read and write the user's settings file. Avalonia's xUnit integration needs xunit v3, so the tests use PressToShape.App.Tests.HeadlessUi.Run``1 instead.

**Members**

- `public void Initialize()` - _(no documentation)_

## HexColorBoxTests (class)

`public class HexColorBoxTests`

Source: `tests/PressToShape.App.Tests/HexColorBoxTests.cs:13-75`

_(no documentation)_

**Members**

- `public void TryParse_Color_ReadsTheChannels(string text, byte r, byte g, byte b, byte a)` - _(no documentation)_
- `public void TryParse_NoColor_IsFalse(string text)` - _(no documentation)_
- `public void Enter_TypedColor_SetsItAndReportsIt()` - _(no documentation)_
- `public void Key_InvalidOrCanceledEntry_ShowsTheColorAgain(PhysicalKey key, string typed)` - _(no documentation)_

## HistoryViewModelTests (class)

`public class HistoryViewModelTests`

Source: `tests/PressToShape.App.Tests/HistoryViewModelTests.cs:13-259`

_(no documentation)_

**Members**

- `public void Initially_OnlyTheStartRowExistsAndItIsCurrent()` - _(no documentation)_
- `public void Rows_AfterEdits_ListTheStepsOldestFirstWithNames()` - _(no documentation)_
- `public void EveryStepType_HasAnEnglishName()` - _(no documentation)_
- `public void Undo_MarksTheCurrentRowAndTheRedoableRowsInPlace()` - _(no documentation)_
- `public void Selecting_ARow_JumpsToItsState()` - _(no documentation)_
- `public void Selecting_TheCurrentRow_ChangesNothing()` - _(no documentation)_
- `public void Selecting_Null_IsIgnored()` - _(no documentation)_
- `public void Selecting_WhileADragIsInProgress_IsRefusedAndTheSelectionGoesBack()` - _(no documentation)_
- `public void AnEditAfterUndo_RebuildsWithoutTheDroppedSteps()` - _(no documentation)_
- `public void ReplaceDocument_NewOrOpen_LeavesOnlyTheStartRow()` - _(no documentation)_
- `public void MoreThanTheLimit_KeepsAtMostOneHundredOneRows()` - _(no documentation)_
- `public void Names_AreTranslatedAndFollowALanguageSwitch()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## IconGeometryTests (class)

`public partial sealed class IconGeometryTests`

Source: `tests/PressToShape.App.Tests/IconGeometryTests.cs:11-45`

_(no documentation)_

**Members**

- `public void OwnIcons_AllFigures_RunClockwise()` - _(no documentation)_

## ImageDropTests (class)

`public class ImageDropTests`

Source: `tests/PressToShape.App.Tests/ImageDropTests.cs:12-51`

_(no documentation)_

**Members**

- `public ImageDropTests()` - _(no documentation)_
- `public Task DropPictures_CentersTheImageOnTheDropPoint()` - _(no documentation)_
- `public Task DropPictures_FileThatIsNoPicture_IsNamed()` - _(no documentation)_

## ImageEditingTests (class)

`public class ImageEditingTests`

Source: `tests/PressToShape.App.Tests/ImageEditingTests.cs:12-120`

_(no documentation)_

**Members**

- `public TheoryData<IReadOnlyList<Shape>> WithImage { get; }` - _(no documentation)_
- `public void Resize_CornerOfSelectionWithImage_KeepsProportionsUnlessShift(IReadOnlyList<Shape> shapes)` - _(no documentation)_
- `public void Resize_SideOfSelectionWithImage_Stretches(IReadOnlyList<Shape> shapes)` - _(no documentation)_
- `public void KeepsProportions_WithoutImage_FollowsShift(bool shift, bool expected)` - _(no documentation)_
- `public void SetSize_SelectionWithImage_KeepsProportions(IReadOnlyList<Shape> shapes)` - _(no documentation)_
- `public void SelectionValues_ImageAndShape_TakeFillFromTheShapeOnly()` - _(no documentation)_
- `public void PasteAppearance_ImageThatLooksTheSame_AddsNoStep()` - _(no documentation)_
- `public void ShapeCommands_ForImages_AreUnavailable()` - _(no documentation)_

## ImageImportTests (class)

`public class ImageImportTests`

Source: `tests/PressToShape.App.Tests/ImageImportTests.cs:16-151`

_(no documentation)_

**Members**

- `public ImageImportTests()` - _(no documentation)_
- `internal byte[] Png(int width, int height, int filler = 1)` - _(no documentation)_
- `public Task ImportAsync_SmallPicture_IsCenteredAtItsSizeAndSelected()` - _(no documentation)_
- `public Task ImportAsync_PictureLargerThanTheArtboard_IsScaledToFit()` - _(no documentation)_
- `public Task ImportAsync_SeveralPictures_AreOffsetAndOneStep()` - _(no documentation)_
- `public Task ImportAsync_SomeFail_ImportsTheRestAndNamesThem()` - _(no documentation)_
- `public Task ImportAsync_NothingImportable_LeavesTheDocument()` - _(no documentation)_
- `public Task ImportAsync_PastTheFileLimit_RefusesThePicture()` - _(no documentation)_
- `public Task ImportAsync_LayerLockedOrHidden_DoesNothing(bool locked, bool hidden)` - _(no documentation)_
- `public Task ImportAsync_WhileReading_IsBusyAndCountsAsADrag()` - _(no documentation)_

## IncomingPicturesTests (class)

`public class IncomingPicturesTests`

Source: `tests/PressToShape.App.Tests/IncomingPicturesTests.cs:13-103`

_(no documentation)_

**Members**

- `public IncomingPicturesTests()` - _(no documentation)_
- `public Task Arrive_WithoutAName_TheFailureStillSaysWhat()` - _(no documentation)_
- `public Task Arrive_BeforeTheLayoutStarted_WaitAndThenMakeOneDrawing()` - _(no documentation)_
- `public Task Arrive_WithAnOpenDrawing_AreAddedToIt()` - _(no documentation)_
- `public Task Arrive_WhileADialogIsOpen_WaitUntilItCloses()` - _(no documentation)_
- `public Task Arrive_NothingReadable_NamesThemAndStaysInTheGallery()` - _(no documentation)_

## InspectorViewModelTests (class)

`public class InspectorViewModelTests`

Source: `tests/PressToShape.App.Tests/InspectorViewModelTests.cs:8-141`

_(no documentation)_

**Members**

- `public void DefaultTab_IsProperties()` - _(no documentation)_
- `public void ShowTab_ChangesSelectedTab_AndIndex()` - _(no documentation)_
- `public void SettingTheIndex_SelectsTheTab()` - _(no documentation)_
- `public void OutOfRangeIndex_IsIgnored(int index)` - _(no documentation)_
- `public void TabChange_RaisesIndexNotification()` - _(no documentation)_
- `public void History_ListsTheStartState()` - _(no documentation)_
- `public void History_FollowsTheEditorState()` - _(no documentation)_
- `public void Properties_Sections_HaveMockupDefaults()` - _(no documentation)_
- `public void Properties_SectionsCanBeToggled()` - _(no documentation)_
- `public void Properties_CommandSections_FollowTheSwitch(bool offered)` - _(no documentation)_
- `public void Properties_FollowSelectionState()` - _(no documentation)_

## JsonPaletteStoreTests (class)

`public sealed class JsonPaletteStoreTests : IDisposable`

Source: `tests/PressToShape.App.Tests/JsonPaletteStoreTests.cs:10-76`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void Load_NoFile_ReturnsEmptyAndUndamaged()` - _(no documentation)_
- `public void Save_ThenLoad_ReturnsTheSameData()` - _(no documentation)_
- `public void Load_DamagedContent_ReportsDamageAndKeepsTheFile(string content)` - _(no documentation)_
- `public void Load_TooLargeFile_ReportsDamage()` - _(no documentation)_
- `public void Save_PathIsAFolder_ThrowsIOException()` - _(no documentation)_

## KeyboardInsetTests (class)

`public class KeyboardInsetTests`

Source: `tests/PressToShape.App.Tests/KeyboardInsetTests.cs:6-48`

_(no documentation)_

**Members**

- `public void ClosedKeyboard_LeavesNoGap()` - _(no documentation)_
- `public void OpenKeyboard_LeavesTheCoveredPartOfTheView()` - _(no documentation)_
- `public void AKeyboardBelowTheView_LeavesNoGap()` - _(no documentation)_
- `public void AKeyboardThatStartsExactlyAtTheEndOfTheView_LeavesNoGap()` - _(no documentation)_
- `public void NonFiniteNumbers_LeaveNoGap(double viewBottom, double coveredTop)` - _(no documentation)_
- `public void AKeyboardAboveTheViewTop_CoversTheWholeView()` - _(no documentation)_

## LanguagePreferenceTests (class)

`public class LanguagePreferenceTests`

Source: `tests/PressToShape.App.Tests/LanguagePreferenceTests.cs:9-113`

_(no documentation)_

**Members**

- `public void ChooseStartLanguage_UsesTheSavedLanguage()` - _(no documentation)_
- `public void ChooseStartLanguage_WithoutSavedLanguage_UsesTheSystemLanguage()` - _(no documentation)_
- `public void ChooseStartLanguage_IgnoresAnUnsupportedSavedLanguage()` - _(no documentation)_
- `public void Attach_SavesTheLanguageWhenItChanges()` - _(no documentation)_
- `public void Attach_DoesNotSaveWhenNothingChanges()` - _(no documentation)_
- `public void Attach_KeepsUnknownSettings()` - _(no documentation)_
- `public void LocalizationHost_DefaultsToAnEnglishLocalizer_AndCanBeReplaced()` - _(no documentation)_

## LanguageSelectorTests (class)

`public class LanguageSelectorTests`

Source: `tests/PressToShape.App.Tests/LanguageSelectorTests.cs:7-53`

_(no documentation)_

**Members**

- `public void SavedChoice_WinsOverSystemLanguage(string saved, string system, string expected)` - _(no documentation)_
- `public void NoSavedChoice_GermanSystem_StartsInGerman(string system)` - _(no documentation)_
- `public void NoSavedChoice_OtherSystemLanguage_StartsInEnglish(string system)` - _(no documentation)_
- `public void UnsupportedSavedChoice_IsIgnored(string saved, string system, string expected)` - _(no documentation)_
- `public void InvariantCulture_FallsBackToEnglish()` - _(no documentation)_

## LayerEditorTests (class)

`public class LayerEditorTests`

Source: `tests/PressToShape.App.Tests/LayerEditorTests.cs:13-497`

_(no documentation)_

**Members**

- `public void Add_AboveActiveLayer_IsOneStepAndActivatesTheNewLayer()` - _(no documentation)_
- `public void Add_WithSelectionAndEnteredGroup_ClearsBoth()` - _(no documentation)_
- `public void Add_NameInUse_TakesTheLowestFreeNumber()` - _(no documentation)_
- `public void Add_InGerman_UsesTheTranslatedName()` - _(no documentation)_
- `public void Add_UndoAndRedo_RemoveAndRestoreTheLayer()` - _(no documentation)_
- `public void Delete_MiddleActiveLayer_RemovesItWithShapesAndActivatesTheLayerBelow()` - _(no documentation)_
- `public void Delete_LayerWithSelectedShape_DropsItFromTheSelection()` - _(no documentation)_
- `public void Delete_UndoRestoresLayerShapesAndPosition()` - _(no documentation)_
- `public void Delete_LastLayer_IsNotPossible()` - _(no documentation)_
- `public void Rename_NewName_IsOneStep()` - _(no documentation)_
- `public void Rename_EmptyBlankOrSameName_ChangesNothing(string name)` - _(no documentation)_
- `public void Rename_UnknownLayer_IsIgnored()` - _(no documentation)_
- `public void MoveUpAndDown_ActiveLayer_SwapWithNeighbourAndKeepActive()` - _(no documentation)_
- `public void MoveUpAndDown_AtTheEnds_AreDisabledAndRecordNothing()` - _(no documentation)_
- `public void MoveAbove_LayerOnTarget_IsOneStepAndKeepsSelection()` - _(no documentation)_
- `public void MoveAbove_SameOrUnknownIds_IsIgnored()` - _(no documentation)_
- `public void Duplicate_ActiveLayer_InsertsCopyAboveSelectsItAndClearsSelection()` - _(no documentation)_
- `public void Duplicate_InGerman_UsesTheTranslatedName()` - _(no documentation)_
- `public void Duplicate_Undo_RemovesTheCopyAndActivatesTheOriginal()` - _(no documentation)_
- `public Task MergeDown_ActiveLayer_MovesShapesToLowerLayerAndActivatesIt()` - _(no documentation)_
- `public Task MergeDown_Undo_RestoresBothLayers()` - _(no documentation)_
- `public void MergeDown_BottomLayer_IsDisabled()` - _(no documentation)_
- `public void MergeDown_LockedOrHiddenLayerOfTheTwo_IsDisabled(int layerIndex, bool locked)` - _(no documentation)_
- `public void MergeDown_OtherLayerLocked_StaysEnabled()` - _(no documentation)_
- `public void MoveSelectionToLayer_Shapes_GoToTopOfTargetAndStaySelected()` - _(no documentation)_
- `public void MoveSelectionToLayer_Undo_BringsTheShapeBack()` - _(no documentation)_
- `public void MoveSelectionToLayer_MemberOfEnteredGroup_LeavesGroupAndEnteredState()` - _(no documentation)_
- `public void MoveSelectionToLayer_AlreadyOnTop_RecordsNothing()` - _(no documentation)_
- `public void MoveSelectionToLayer_LockedOrHiddenTarget_IsRejected(bool locked)` - _(no documentation)_
- `public void MoveSelectionToLayer_NothingSelected_IsDisabled()` - _(no documentation)_
- `public void MoveSelectionUpAndDown_SelectionInOneLayer_MovesToTheNeighbourLayer()` - _(no documentation)_
- `public void MoveSelectionUpAndDown_SelectionInSeveralLayers_IsDisabled()` - _(no documentation)_
- `public void MoveSelectionUp_NeighbourLayerLocked_IsDisabled()` - _(no documentation)_

## LayerOpacityRenderTests (class)

`public class LayerOpacityRenderTests`

Source: `tests/PressToShape.App.Tests/LayerOpacityRenderTests.cs:15-48`

_(no documentation)_

**Members**

- `public void Render_FadedLayers_DoesNotThrow()` - _(no documentation)_
- `public void LayersView_SliderValueChange_WithoutADrag_ChangesNothing()` - _(no documentation)_

## LayerOpacityViewModelTests (class)

`public class LayerOpacityViewModelTests`

Source: `tests/PressToShape.App.Tests/LayerOpacityViewModelTests.cs:11-83`

_(no documentation)_

**Members**

- `public void TypedOpacity_FadesTheActiveLayerAsOneStep()` - _(no documentation)_
- `public void SliderDrag_RecordsOneStepWhenLetGo()` - _(no documentation)_
- `public void Undo_ShowsTheEarlierOpacity()` - _(no documentation)_
- `public void PreviewOpacity_WithoutADrag_ChangesNothing()` - _(no documentation)_
- `public void Build_FadedLayer_PutsItsShapesInOneLayer()` - _(no documentation)_

## LayersViewLayerTests (class)

`public class LayersViewLayerTests`

Source: `tests/PressToShape.App.Tests/LayersViewLayerTests.cs:20-159`

_(no documentation)_

**Members**

- `public void View_HasTheSixLayerButtons()` - _(no documentation)_
- `public void View_ButtonsFollowTheCommandsAndTheActiveLayer()` - _(no documentation)_
- `public void View_AddLayerButton_AddsARowAndMakesItActive()` - _(no documentation)_
- `public void View_RenamingALayerRow_ShowsTheNameField_AndTheNewNameAfterCommit()` - _(no documentation)_
- `public void View_DraggingAnObjectRowOntoAnotherLayerRow_MovesTheObject()` - _(no documentation)_
- `public void View_DraggingALayerRowOntoAnotherLayerRow_ReordersTheLayers()` - _(no documentation)_

## LayersViewModelLayerTests (class)

`public class LayersViewModelLayerTests`

Source: `tests/PressToShape.App.Tests/LayersViewModelLayerTests.cs:12-230`

_(no documentation)_

**Members**

- `public void Commands_InThreeLayerDocumentTopLayerActive_HaveTheExpectedCanExecute()` - _(no documentation)_
- `public void Commands_OneLayerDocument_CannotDeleteMoveOrMerge()` - _(no documentation)_
- `public void Commands_AfterSelectingTheBottomLayer_ChangeCanExecuteAndRaiseTheEvent()` - _(no documentation)_
- `public void MoveLayerUpCommand_Executed_ReordersTheLayerRows()` - _(no documentation)_
- `public void Undo_AfterLayerCommands_RowsFollowTheDocument()` - _(no documentation)_
- `public void DeleteLayerCommand_Executed_RemovesTheLayerRowAndItsObjects()` - _(no documentation)_
- `public void LayerRow_CanBeRenamedThroughTheRowCommands()` - _(no documentation)_
- `public void LayerRow_RenameWithEmptyOrSameName_KeepsTheName(string text)` - _(no documentation)_
- `public void LayerRow_RenameCancelled_KeepsTheName()` - _(no documentation)_
- `public void Reorder_LayerOnLayer_PutsItDirectlyAboveTheTarget()` - _(no documentation)_
- `public void Reorder_LayerOnItselfOrOnAnObject_IsRefused()` - _(no documentation)_
- `public void Reorder_ObjectOnLayerRow_MovesOnlyThatObjectWhenItIsNotSelected()` - _(no documentation)_
- `public void Reorder_ObjectOfTheSelectionOnLayerRow_MovesTheWholeSelection()` - _(no documentation)_
- `public void Reorder_ObjectOnLockedOrHiddenLayer_IsRefused(bool locked)` - _(no documentation)_
- `public void Reorder_LockedObjectOnLayerRow_IsRefused()` - _(no documentation)_

## LayersViewModelPathTests (class)

`public class LayersViewModelPathTests`

Source: `tests/PressToShape.App.Tests/LayersViewModelPathTests.cs:13-123`

_(no documentation)_

**Members**

- `public void Rows_Path_HasThePathTypeAndNoOtherShapeFlag()` - _(no documentation)_
- `public void Rows_PathWithoutAName_IsCalledPath()` - _(no documentation)_
- `public void Rows_PathWithAName_ShowsTheName()` - _(no documentation)_
- `public void Rows_PathName_IsTranslatedAndFollowsALanguageChange()` - _(no documentation)_
- `public void Rows_PathInsideAGroup_IsListedBelowTheGroup()` - _(no documentation)_
- `public void Rows_RectangleAndEllipse_AreNotMistakenForPaths()` - _(no documentation)_
- `public void Rows_ARectangleOrEllipseThatBecomesAPath_GetsThePathTypeAndIcon(bool ellipse)` - _(no documentation)_
- `public void Rows_APathThatIsUndoneToARectangle_GetsTheRectangleTypeAgain()` - _(no documentation)_

## LayersViewModelTests (class)

`public class LayersViewModelTests`

Source: `tests/PressToShape.App.Tests/LayersViewModelTests.cs:14-488`

_(no documentation)_

**Members**

- `public void Rows_LayerThenObjectsTopmostFirst()` - _(no documentation)_
- `public void Group_AfterGrouping_IsShownClosed()` - _(no documentation)_
- `public void Rows_Group_IsCollapsedAtFirstAndOpensToShowItsChildren()` - _(no documentation)_
- `public void Rows_CollapsingTheLayer_HidesEverythingBelow()` - _(no documentation)_
- `public void Rows_NoName_ShowTheDefaultNameOfTheType()` - _(no documentation)_
- `public void Rows_DefaultNames_AreTranslated_AndFollowALanguageChange()` - _(no documentation)_
- `public void Update_FlagsAndNames_KeepTheRowInstances()` - _(no documentation)_
- `public void Update_StructureChange_ReusesTheRowsOfTheSurvivingObjects()` - _(no documentation)_
- `public void ChildOfAHiddenOrLockedGroup_IsMarkedEffectivelyHiddenOrLocked_KeepingItsOwnFlags()` - _(no documentation)_
- `public void ExpandedState_SurvivesUndoAndRedoAsFarAsTheGroupExists()` - _(no documentation)_
- `public void Selection_OnTheCanvas_MarksRowsAndOpensTheGroupsAroundThem()` - _(no documentation)_
- `public void Select_RowOnTheTopLevel_SelectsTheObjectAndLeavesGroups()` - _(no documentation)_
- `public void Select_RowInsideAGroup_EntersTheGroup()` - _(no documentation)_
- `public void Select_WithExtend_AddsAndRemovesRowsOfTheSameParent_AndReplacesOtherwise()` - _(no documentation)_
- `public void Select_LockedRow_OnlyMarksItAsCurrentAndKeepsTheCanvasSelection()` - _(no documentation)_
- `public void Select_ThenTheCanvasSelectionChanges_ClearsTheCurrentMark()` - _(no documentation)_
- `public void Toggles_OnALockedHiddenRow_StillWork()` - _(no documentation)_
- `public void Toggles_VisibleRow_HidesAndLocksIt()` - _(no documentation)_
- `public void Rename_CommitsAsOneStep_EmptyNameFallsBackToTheDefault()` - _(no documentation)_
- `public void Rename_Cancelled_ChangesNothing()` - _(no documentation)_
- `public void Rename_LayerRow_IsPossible()` - _(no documentation)_
- `public void Reorder_WithinAParent_MovesTheObjectAboveTheTarget()` - _(no documentation)_
- `public void Reorder_AnotherParentOrALayerOnAnObject_IsIgnored()` - _(no documentation)_
- `public void Select_LayerRow_MakesTheLayerActive()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_
- `public void LayerRow_Toggles_HideAndLockTheLayerAsOneStepEach()` - _(no documentation)_
- `public void LayerToggle_ThenUndo_RestoresTheLayerAndTheRow()` - _(no documentation)_
- `public void ActiveLayer_IsMarked_AndFollowsTheState()` - _(no documentation)_
- `public void AddLayerCommand_Executed_AddsAnActiveLayerRow()` - _(no documentation)_

## LayersViewModelTextTests (class)

`public class LayersViewModelTextTests`

Source: `tests/PressToShape.App.Tests/LayersViewModelTextTests.cs:12-86`

_(no documentation)_

**Members**

- `public void Rows_TextWithoutAName_HasTheTextTypeAndIsCalledText()` - _(no documentation)_
- `public void Rows_NonTextShapes_AreNotMistakenForText()` - _(no documentation)_
- `public void Rows_TextWithAName_ShowsTheName()` - _(no documentation)_
- `public void Rows_TextName_IsTranslatedAndFollowsALanguageChange()` - _(no documentation)_
- `public void Rows_TextInsideAGroup_HasTheTextType()` - _(no documentation)_
- `public void Rows_OtherShapes_KeepTheirTypesAndNames()` - _(no documentation)_

## LayersViewTests (class)

`public class LayersViewTests`

Source: `tests/PressToShape.App.Tests/LayersViewTests.cs:22-163`

_(no documentation)_

**Members**

- `public void View_ShowsTheLayerAndTheObjectsTopmostFirst()` - _(no documentation)_
- `public void View_HideToggle_HidesTheObjectAndTheRowFollows()` - _(no documentation)_
- `public void View_RowsFollowTheDocument_AGroupShowsAfterGroupingAndOpens()` - _(no documentation)_
- `public void View_SelectingOnTheCanvas_MarksTheRowSelected()` - _(no documentation)_
- `public void View_WithTheTouchSizes_EveryButtonIsAtLeast48()` - _(no documentation)_
- `public void Inspector_ShowsTheLayersTabThroughTheViewLocator()` - _(no documentation)_
- `public void TabletPanel_ShowsTheLayersListForTheLayersTab()` - _(no documentation)_

## LinkOpenerTests (class)

`public class LinkOpenerTests`

Source: `tests/PressToShape.App.Tests/LinkOpenerTests.cs:9-32`

_(no documentation)_

**Members**

- `public Task OpenAsync_Succeeds_ShowsNoMessage()` - _(no documentation)_
- `public Task OpenAsync_Fails_ShowsTheAddress()` - _(no documentation)_

## LinuxFileAssociationTests (class)

`public class LinuxFileAssociationTests`

Source: `tests/PressToShape.App.Tests/LinuxFileAssociationTests.cs:11-185`

_(no documentation)_

**Members**

- `public Task Register_WritesTheLauncherTheTypeAndTheIcons()` - _(no documentation)_
- `public Task Register_PathWithSpecialCharacters_IsQuoted(string program, string expected)` - _(no documentation)_
- `public Task Register_Fails_LeavesNothingBehind(string? failingFile, string? missingTool)` - _(no documentation)_
- `public Task Unregister_RemovesEverything()` - _(no documentation)_
- `public Task Refresh_AnotherProgramPath_RegistersAgain()` - _(no documentation)_
- `public Task Refresh_SamePathOrNotRegistered_WritesNothing()` - _(no documentation)_
- `public void DataFolder_FollowsXdgDataHome(string? value, string expected)` - _(no documentation)_
- `public Task RegisterSvg_WritesAHiddenLauncherForSvgAndNoType()` - _(no documentation)_
- `public Task UnregisterOne_LeavesTheOtherWithItsIcon()` - _(no documentation)_

## LiveChildOutlinesTests (class)

`public class LiveChildOutlinesTests`

Source: `tests/PressToShape.App.Tests/LiveChildOutlinesTests.cs:11-120`

_(no documentation)_

**Members**

- `public void Build_NothingSelected_HasNoOutlinesForAShapeWithAResult()` - _(no documentation)_
- `public void Build_SelectedLiveShape_ListsEveryChildWithItsRole()` - _(no documentation)_
- `public void Build_EnteredLiveShape_ListsTheChildren()` - _(no documentation)_
- `public void Build_SelectedChild_ListsTheChildrenOfItsLiveShape()` - _(no documentation)_
- `public void Build_EmptyResult_ShowsTheOutlinesWithoutASelection()` - _(no documentation)_
- `public void Build_HiddenChild_IsLeftOutAndTheNextVisibleOneIsTheBottom()` - _(no documentation)_
- `public void Build_HiddenLiveShape_HasNoOutlines()` - _(no documentation)_
- `public void Build_OtherLiveShape_IsNotShown()` - _(no documentation)_
- `public void Build_LiveShapeInsideAGroup_IsFound()` - _(no documentation)_
- `public void Build_Outline_IsScreenGeometryWithoutFillOrStroke()` - _(no documentation)_

## LiveShapeCanvasTests (class)

`public class LiveShapeCanvasTests`

Source: `tests/PressToShape.App.Tests/LiveShapeCanvasTests.cs:20-105`

_(no documentation)_

**Members**

- `public void MakeLiveShape_WithTheMenuCommand_TheCanvasGetsItsResultAndTheOutlinesWhenSelected()` - _(no documentation)_
- `public void ChangingTheModeOfAChild_UndoAndRedo_TheCanvasFollows()` - _(no documentation)_

## LiveShapeEditorTests (class)

`public class LiveShapeEditorTests`

Source: `tests/PressToShape.App.Tests/LiveShapeEditorTests.cs:14-338`

_(no documentation)_

**Members**

- `public void CanMake_TwoRectangles_True()` - _(no documentation)_
- `public void CanMake_OneShapeNothingOrAGroup_False()` - _(no documentation)_
- `public void CanMake_ADragIsInProgress_False()` - _(no documentation)_
- `public Task Make_TwoShapes_IsOneStepAndSelectsTheLiveShape()` - _(no documentation)_
- `public Task Make_Undo_RestoresTheObjectsTheirOrderAndTheSelection()` - _(no documentation)_
- `public Task Release_Undo_RestoresTheLiveShapeAndItsSelection()` - _(no documentation)_
- `public Task Release_SelectedLiveShape_GivesTheChildrenAsSelection()` - _(no documentation)_
- `public Task Expand_SelectedLiveShape_BecomesAPathAndStaysSelected()` - _(no documentation)_
- `public Task Expand_EmptyResult_ChangesNothingAndShowsAMessage()` - _(no documentation)_
- `public Task Add_LiveShapeAndAShape_AddsItAsTopChildAndSelectsTheLiveShape()` - _(no documentation)_
- `public Task CanAdd_TwoLiveShapesSelected_False()` - _(no documentation)_
- `public Task Remove_SelectedChild_MovesItAboveTheLiveShapeAndKeepsItSelected()` - _(no documentation)_
- `public Task Remove_Undo_PutsTheChildBack()` - _(no documentation)_
- `public Task CanRemove_ALiveShapeOrAPlainShape_False()` - _(no documentation)_
- `public Task SetOperation_SelectedChild_ChangesItAsOneStepAndKeepsTheSelection()` - _(no documentation)_
- `public Task SetOperation_SameOperation_RecordsNoStep()` - _(no documentation)_
- `public Task CanSetOperation_LiveShapeItselfSelected_False()` - _(no documentation)_
- `public Task Commands_LockedLiveShape_CannotRun()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_
- `public Task RemoveAsync_ChildOfALiveShapeInsideAGroup_EntersThatGroup()` - _(no documentation)_

## LiveShapeLayersTests (class)

`public class LiveShapeLayersTests`

Source: `tests/PressToShape.App.Tests/LiveShapeLayersTests.cs:12-198`

_(no documentation)_

**Members**

- `public void Row_LiveShapeWithoutName_IsCalledLiveShapeAndHasItsOwnType()` - _(no documentation)_
- `public void Row_LiveShapeWithAName_KeepsIt()` - _(no documentation)_
- `public void Rows_LiveShapeOpened_ListsItsChildrenBelowIt()` - _(no documentation)_
- `public void CanReorder_PlainShapeOntoAChildOfALiveShape_IsRefused()` - _(no documentation)_
- `public void Reorder_ChildrenOfALiveShape_ChangesTheirOrder()` - _(no documentation)_
- `public void CanUngroup_LiveShape_IsFalse()` - _(no documentation)_
- `public void Ungroup_LiveShapeAndAGroupSelected_OnlyTheGroupIsUngrouped()` - _(no documentation)_
- `public void CanGroup_ChildrenOfALiveShape_IsFalse()` - _(no documentation)_
- `public void CanGroup_LiveShapeAndAPlainShape_IsTrueAndTheLiveShapeBecomesAMember()` - _(no documentation)_
- `public void MoveSelectionToAnotherLayer_ChildOfALiveShape_LeavesItAndTheLiveShapeKeepsTheRest()` - _(no documentation)_
- `public void Duplicate_ChildOfALiveShape_AddsTheCopyToTheLiveShape()` - _(no documentation)_
- `public void Duplicate_ChildOfAFullLiveShape_ChangesNothing()` - _(no documentation)_
- `public void Paste_WithALiveShapeEntered_GoesToTheActiveLayerNotIntoTheLiveShape()` - _(no documentation)_

## LiveShapeMenuTests (class)

`public class LiveShapeMenuTests`

Source: `tests/PressToShape.App.Tests/LiveShapeMenuTests.cs:10-89`

_(no documentation)_

**Members**

- `public void DesktopPathMenu_HasTheLiveShapeSubmenuWithAllCommands()` - _(no documentation)_
- `public void DesktopLiveShapeItems_NothingSelected_AreDisabledButShown()` - _(no documentation)_
- `public Task DesktopLiveShapeItems_TwoSquaresSelected_MakeIsEnabledAndMakesTheLiveShape()` - _(no documentation)_
- `public void TabletPanel_HasTheSameLiveShapeCommands()` - _(no documentation)_
- `public void MenusWithoutLiveShapeCommands_ShowDisabledItems()` - _(no documentation)_

## LiveShapeResultsTests (class)

`public class LiveShapeResultsTests`

Source: `tests/PressToShape.App.Tests/LiveShapeResultsTests.cs:11-304`

_(no documentation)_

**Members**

- `public void PathFor_SmallShape_GivesThePathAtOnceAndStartsNoRun()` - _(no documentation)_
- `public void PathFor_EmptyResult_IsNull()` - _(no documentation)_
- `public void PathFor_LargeShape_StartsOneRunAndIsBusyAndGivesNullWithoutAnEarlierResult()` - _(no documentation)_
- `public void PathFor_LargeShapeAfterTheRunEnds_GivesThePathAndRaisesChanged()` - _(no documentation)_
- `public void PathFor_NewerChangeWhileComputing_KeepsTheLastGoodPathAndCancelsTheOldRun()` - _(no documentation)_
- `public void PathFor_ThirdChangeWhileSecondRuns_CancelsTheSecondAndItsResultIsNotShown()` - _(no documentation)_
- `public void PathFor_RunsOfTwoShapes_AreIndependent()` - _(no documentation)_
- `public void PathFor_ShapeBecomesSmallWhileARunIsGoing_CancelsTheRun()` - _(no documentation)_
- `public void PathFor_ResultThatCannotBeComputed_KeepsTheLastGoodPathAndReportsOnce()` - _(no documentation)_
- `public void PathFor_ShapeWorksAgainAfterAFailure_ReportsAgainOnTheNextFailure()` - _(no documentation)_
- `public void PathFor_BadShapeWithoutAnEarlierResult_IsNullAndReported()` - _(no documentation)_
- `public void PathFor_EmptyResultAfterAGoodOne_DropsTheOldPath()` - _(no documentation)_
- `public void Run_ThatFails_IsReportedAndNotBusy()` - _(no documentation)_
- `public void Retain_ShapeThatIsGone_CancelsItsRunAndForgetsItsPath()` - _(no documentation)_
- `public void Retain_ShapeThatStays_KeepsItsRun()` - _(no documentation)_

## LiveShapeTurnsTests (class)

`public class LiveShapeTurnsTests`

Source: `tests/PressToShape.App.Tests/LiveShapeTurnsTests.cs:9-73`

_(no documentation)_

**Members**

- `public void RotateQuarter_LiveShape_TurnsTheGradient()` - _(no documentation)_
- `public void Flip_LiveShape_MirrorsTheGradient()` - _(no documentation)_
- `public void SetRotation_HalfTurn_TurnsTheGradient()` - _(no documentation)_

## LocalDrawingLibraryTests (class)

`public sealed class LocalDrawingLibraryTests : IDisposable`

Source: `tests/PressToShape.App.Tests/LocalDrawingLibraryTests.cs:8-127`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void Create_ThenList_GivesTheEntryAndItsBytes()` - _(no documentation)_
- `public void Write_Later_ReplacesBytesAndTimeAndOutdatesTheThumbnail()` - _(no documentation)_
- `public void SetName_KeepsTheTime()` - _(no documentation)_
- `public void Duplicate_ThenDelete_LeavesTheCopy()` - _(no documentation)_
- `public void WriteThumbnail_AfterDelete_DoesNotBringTheDrawingBack()` - _(no documentation)_
- `public void List_BrokenInfo_GivesAnEntryWithoutName()` - _(no documentation)_
- `public void List_MissingDrawing_IsUnreadable()` - _(no documentation)_
- `public void List_LeftoversOfACutOffWrite_AreIgnored()` - _(no documentation)_

## LocalFileStoreTests (class)

`public sealed class LocalFileStoreTests : IDisposable`

Source: `tests/PressToShape.App.Tests/LocalFileStoreTests.cs:10-208`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public Task Write_NewFileInNewFolder_CreatesBoth()` - _(no documentation)_
- `public Task Write_ExistingFile_IsReplaced()` - _(no documentation)_
- `public Task Write_Success_LeavesNoTemporaryFile()` - _(no documentation)_
- `public Task Write_TargetIsAnExistingDirectory_ThrowsAndLeavesNoTemporaryFile()` - _(no documentation)_
- `public Task Write_FolderIsAFile_Throws()` - _(no documentation)_
- `public Task Write_FolderIsReadOnly_ThrowsAndKeepsTheOldFile()` - _(no documentation)_
- `public Task Read_ExistingFile_ReturnsTheBytes()` - _(no documentation)_
- `public Task Read_EmptyFile_ReturnsNoBytes()` - _(no documentation)_
- `public Task Read_FileOverTheLimit_ThrowsInvalidDataException()` - _(no documentation)_
- `public Task Read_FileExactlyAtTheLimit_IsRead()` - _(no documentation)_
- `public Task Read_MissingFile_ThrowsFileNotFoundException()` - _(no documentation)_
- `public Task Read_MissingFolder_ThrowsDirectoryNotFoundException()` - _(no documentation)_
- `public Task CancelledToken_ThrowsBeforeTouchingTheFile()` - _(no documentation)_
- `public Task Arguments_EmptyPathOrNullBytes_Throw()` - _(no documentation)_

## LocalRecoveryStoreTests (class)

`public sealed class LocalRecoveryStoreTests : IDisposable`

Source: `tests/PressToShape.App.Tests/LocalRecoveryStoreTests.cs:8-83`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void ClaimOrphans_SlotStillHeld_DoesNotOfferIt()` - _(no documentation)_
- `public void ClaimOrphans_SlotReleased_OffersItToOneClaimerOnly()` - _(no documentation)_
- `public void Delete_ThenRelease_LeavesNothingBehind()` - _(no documentation)_
- `public void ClaimOrphans_LeftoverTemporaryAndLockFiles_AreRemoved()` - _(no documentation)_
- `public void Write_FolderCannotBeCreated_Throws()` - _(no documentation)_

## LocalizerTests (class)

`public class LocalizerTests`

Source: `tests/PressToShape.App.Tests/LocalizerTests.cs:8-178`

_(no documentation)_

**Members**

- `public void English_ReturnsTheSourceText()` - _(no documentation)_
- `public void English_DoesNotLoadACatalog()` - _(no documentation)_
- `public void German_TranslatesKnownTexts()` - _(no documentation)_
- `public void German_MissingTranslation_FallsBackToEnglish()` - _(no documentation)_
- `public void German_UsesTheContext()` - _(no documentation)_
- `public void CatalogWithoutEntries_FallsBackToEnglish()` - _(no documentation)_
- `public void SetLanguage_SwitchesAndRaisesTheEventOnce()` - _(no documentation)_
- `public void SetLanguage_BackToEnglish_ReturnsSourceText()` - _(no documentation)_
- `public void SetLanguage_ToTheCurrentLanguage_DoesNothing()` - _(no documentation)_
- `public void SetLanguage_UnknownCode_IsIgnored(string code)` - _(no documentation)_
- `public void UnknownInitialLanguage_StartsInEnglish()` - _(no documentation)_
- `public void LanguageCodes_AreCaseInsensitive()` - _(no documentation)_
- `public void Languages_ListEnglishAndGerman_WithOwnNames()` - _(no documentation)_
- `public void N_ReturnsItsArgument()` - _(no documentation)_
- `public void CultureUsedForFormatting_FollowsTheLanguage()` - _(no documentation)_

## LongPressTrackerTests (class)

`public class LongPressTrackerTests`

Source: `tests/PressToShape.App.Tests/LongPressTrackerTests.cs:6-122`

_(no documentation)_

**Members**

- `public void Tick_BeforeTheDelay_DoesNotFire()` - _(no documentation)_
- `public void Tick_AtTheDelay_FiresOnce()` - _(no documentation)_
- `public void Tick_AfterMovingBeyondTheSlop_DoesNotFire()` - _(no documentation)_
- `public void Tick_AfterMovingWithinTheSlop_StillFires()` - _(no documentation)_
- `public void Tick_AfterRelease_DoesNotFire()` - _(no documentation)_
- `public void Tick_AfterCancel_DoesNotFire()` - _(no documentation)_
- `public void Tick_WithoutPress_DoesNotFire()` - _(no documentation)_
- `public void ConsumeFired_AfterAFiredPress_IsTrueOnce()` - _(no documentation)_
- `public void ConsumeFired_AfterAShortPress_IsFalse()` - _(no documentation)_
- `public void Press_AfterAFiredPress_ResetsTheFiredFlag()` - _(no documentation)_
- `public void IsWatching_IsTrueOnlyWhileWaiting()` - _(no documentation)_

## MainWindowCloseTests (class)

`public class MainWindowCloseTests`

Source: `tests/PressToShape.App.Tests/MainWindowCloseTests.cs:13-63`

_(no documentation)_

**Members**

- `public void Close_TheUnsavedQuestionFails_KeepsTheWindowOpenAndShowsAnError()` - _(no documentation)_
- `public void Close_TheUserDiscards_ClosesTheWindow()` - _(no documentation)_

## ManualTimeProvider (class)

`internal sealed class ManualTimeProvider : TimeProvider`

Source: `tests/PressToShape.App.Tests/ManualTimeProvider.cs:6-17`

A clock that only moves when a test says so. One timestamp tick is one millisecond.

**Members**

- `public long TimestampFrequency { get; }` - _(no documentation)_
- `public long GetTimestamp()` - _(no documentation)_
- `public DateTimeOffset GetUtcNow()` - _(no documentation)_
- `public void Advance(long milliseconds)` - _(no documentation)_

**Relationships**

- Injected into `PressToShape.App.Tests.CanvasAreaViewModelDoubleTapTests.Fixture`
- Injected into `PressToShape.App.Tests.CanvasAreaViewModelNodeTests.Fixture`

## MaskEditingTests (class)

`public class MaskEditingTests`

Source: `tests/PressToShape.App.Tests/MaskEditingTests.cs:10-63`

_(no documentation)_

**Members**

- `public void WithDrawnShape_EnteredMask_AddsBelowMask()` - _(no documentation)_
- `public void Duplicate_Mask_PutsCopyBelowIt()` - _(no documentation)_
- `public void CanGroupAndUngroup_WithMask_AreFalse()` - _(no documentation)_

## MaskEditorTests (class)

`public class MaskEditorTests`

Source: `tests/PressToShape.App.Tests/MaskEditorTests.cs:13-109`

_(no documentation)_

**Members**

- `public MaskEditorTests()` - _(no documentation)_
- `public void CanMake_OneShape_IsFalse()` - _(no documentation)_
- `public Task MakeAsync_Selection_SelectsClosedGroupAsOneStep()` - _(no documentation)_
- `public Task RemoveAsync_TwoContentShapes_KeepsTheirOrderAboveTheGroup()` - _(no documentation)_
- `public Task CanRemove_Mask_IsFalse()` - _(no documentation)_
- `public Task Change_Settings_MakesOneStep()` - _(no documentation)_
- `public Task ReleaseAsync_MaskGroup_SelectsAllShapes()` - _(no documentation)_

## MaskLayersViewModelTests (class)

`public class MaskLayersViewModelTests`

Source: `tests/PressToShape.App.Tests/MaskLayersViewModelTests.cs:12-58`

_(no documentation)_

**Members**

- `public void Rows_MaskGroup_HasTypeNameAndMarkedMask(MaskType type, string name)` - _(no documentation)_
- `public void CanReorder_FromOrAboveTheMask_IsFalse()` - _(no documentation)_

## MaskMenuTests (class)

`public class MaskMenuTests`

Source: `tests/PressToShape.App.Tests/MaskMenuTests.cs:9-50`

_(no documentation)_

**Members**

- `public void MakeClippingMaskCommand_FollowsTheSelectionAndRuns()` - _(no documentation)_
- `public void ObjectMenu_HasTheMaskCommands()` - _(no documentation)_
- `public void TabletPanel_HasTheSameCommands()` - _(no documentation)_

## MaskOutlineTests (class)

`public class MaskOutlineTests`

Source: `tests/PressToShape.App.Tests/MaskOutlineTests.cs:10-50`

_(no documentation)_

**Members**

- `public void Build_MaskGroupNotSelected_HasNoOutline()` - _(no documentation)_
- `public void Build_MaskGroupSelectedOrEntered_OutlinesMask()` - _(no documentation)_
- `public void Build_GroupAsMask_OutlinesItsShapes()` - _(no documentation)_
- `public void Build_HiddenMask_HasNoOutline()` - _(no documentation)_

## MaskPanelViewModelTests (class)

`public class MaskPanelViewModelTests`

Source: `tests/PressToShape.App.Tests/MaskPanelViewModelTests.cs:11-59`

_(no documentation)_

**Members**

- `public Task Selection_MaskGroup_ShowsItsSettings()` - _(no documentation)_
- `public Task Setters_ChangeTheSettings()` - _(no documentation)_
- `public Task Selection_Cleared_HidesThePanel()` - _(no documentation)_

## MaskPixelsTests (class)

`public class MaskPixelsTests`

Source: `tests/PressToShape.App.Tests/MaskPixelsTests.cs:7-27`

_(no documentation)_

**Members**

- `public void ToAlpha_Pixel_GivesWhiteWithAlpha(MaskType type, bool invert, bool isRgba, int expected)` - _(no documentation)_

## MaskTransformTests (class)

`public class MaskTransformTests`

Source: `tests/PressToShape.App.Tests/MaskTransformTests.cs:11-66`

_(no documentation)_

**Members**

- `public void SelectedTransformLeaves_Linked_GivesContentAndMask()` - _(no documentation)_
- `public void SelectedTransformLeaves_Unlinked_GivesContentOnly()` - _(no documentation)_
- `public void SelectedTransformLeaves_UnlinkedInsideSelectedGroup_GivesAll()` - _(no documentation)_
- `public void Move_UnlinkedMaskGroup_LeavesMaskInPlace()` - _(no documentation)_

## MemorySettingsStore (class)

`internal sealed class MemorySettingsStore : ISettingsStore`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:242-256`

Settings kept in memory.

**Members**

- `public AppSettings Current { get; set; }` - _(no documentation)_
- `public int SaveCount { get; private set; }` - How many times PressToShape.App.Tests.MemorySettingsStore.Save was called.
- `public AppSettings Load()` - _(no documentation)_
- `public void Save(AppSettings settings)` - _(no documentation)_

**Relationships**

- Implements `PressToShape.App.Settings.ISettingsStore`
- Injected into `PressToShape.App.Tests.SettingsViewModelTests.Fixture`

## MenuBarSmartTests (class)

`public sealed class MenuBarSmartTests`

Source: `tests/PressToShape.App.Tests/MenuBarSmartTests.cs:8-125`

_(no documentation)_

**Members**

- `public void Item_IsEnabledAndCheckable(string header)` - _(no documentation)_
- `public void Item_CheckStateFollowsThePreferences_SmartGuidesOffShowGuidesOn()` - _(no documentation)_
- `public void Item_Execute_TogglesTheSetting_AndBack()` - _(no documentation)_
- `public void Item_ChangeFromTheStatusBar_UpdatesTheMenu_AndTheReverse()` - _(no documentation)_
- `public void ViewMenu_GeneratorBar_SwitchesTheBarAndShowsItsState()` - _(no documentation)_
- `public void StatusBar_PropertiesRaiseOnChangesFromElsewhere()` - _(no documentation)_
- `public void Toggling_DoesNotChangeTheDocumentOrTheHistory()` - _(no documentation)_
- `public void Items_HaveTheirAltKeyMnemonics()` - _(no documentation)_

## MenuBarSnapTests (class)

`public sealed class MenuBarSnapTests`

Source: `tests/PressToShape.App.Tests/MenuBarSnapTests.cs:8-109`

_(no documentation)_

**Members**

- `public void Item_IsEnabledAndCheckable(string header)` - _(no documentation)_
- `public void Item_CheckStateFollowsThePreferences()` - _(no documentation)_
- `public void Item_Execute_TogglesTheSetting()` - _(no documentation)_
- `public void Item_ExecuteTwice_TogglesBack()` - _(no documentation)_
- `public void Item_ChangeFromElsewhere_RaisesIsChecked()` - _(no documentation)_
- `public void Item_Toggling_DoesNotChangeTheDocumentOrTheHistory()` - _(no documentation)_
- `public void Item_KeepsItsGestureAndMnemonic()` - _(no documentation)_

## MenuBarViewModelTests (class)

`public class MenuBarViewModelTests`

Source: `tests/PressToShape.App.Tests/MenuBarViewModelTests.cs:12-776`

_(no documentation)_

**Members**

- `public void TopLevelMenus_AreInMockupOrder()` - _(no documentation)_
- `public void OnlyTheImplementedItems_AreEnabledLeafItems()` - _(no documentation)_
- `public void PathMenu_BooleanCombineAndBreakApartItems_FollowTheirCommands()` - _(no documentation)_
- `public void TextMenu_ConvertTextToPath_FollowsItsCommandAndRunsIt()` - _(no documentation)_
- `public void TextMenu_FontAndCharacterPanel_ShowTheHiddenPropertiesPanel(string header)` - _(no documentation)_
- `public void PathMenu_ConvertAndReverse_FollowTheirCommands_AndConvertShowsItsShortcut()` - _(no documentation)_
- `public void LayerMenu_HasTheLayerCommandsInOrder()` - _(no documentation)_
- `public void LayerMenu_InOneLayerDocument_OnlyAddAndDuplicateAreEnabled()` - _(no documentation)_
- `public void LayerMenu_AddLayer_RunsTheCommandAndEnablesTheOthers()` - _(no documentation)_
- `public void EnabledItems_HaveACommandOrAreSubmenus()` - _(no documentation)_
- `public void ItemsWithoutCommand_AreDisabled()` - _(no documentation)_
- `public void Separators_AreMarked_AndDisabled()` - _(no documentation)_
- `public void Submenus_AreEnabled_SoTheyCanBeOpened()` - _(no documentation)_
- `public void Quit_CallsShutdown()` - _(no documentation)_
- `public void ZoomItems_ChangeEditorState()` - _(no documentation)_
- `public void FitItem_InvokesFitCallback()` - _(no documentation)_
- `public void WindowItems_ShowTheMatchingInspectorTab()` - _(no documentation)_
- `public void WindowProperties_TogglesThePanelAndShowsItsStateAndShortcut()` - _(no documentation)_
- `public void ViewMenu_ZoomItems_ShowGestures()` - _(no documentation)_
- `public void Headers_ChangeWithTheLanguage()` - _(no documentation)_
- `public void UntranslatedHeaders_FallBackToEnglish()` - _(no documentation)_
- `public void LanguageChange_NotifiesAllProperties_SoBindingsRefresh()` - _(no documentation)_
- `public void Separators_StayUntranslated()` - _(no documentation)_
- `public void LanguageSubmenu_IsInTheViewMenu_WithBothLanguages()` - _(no documentation)_
- `public void LanguageItems_AreNeverTranslated()` - _(no documentation)_
- `public void CurrentLanguage_IsChecked()` - _(no documentation)_
- `public void SelectingGerman_SwitchesTheLanguage_AndMovesTheCheckMark()` - _(no documentation)_
- `public void SelectingTheActiveLanguage_ChangesNothing()` - _(no documentation)_
- `public void SettingIsChecked_DoesNotChangeTheState()` - _(no documentation)_
- `public void OtherItems_AreNotCheckable()` - _(no documentation)_
- `public void FileItems_ExecuteTheirCommands(string header, string expected)` - _(no documentation)_
- `public void FileItems_KeepTheirShortcutHints()` - _(no documentation)_
- `public void OpenRecent_WithoutFiles_ShowsOneDisabledTranslatedItem()` - _(no documentation)_
- `public void OpenRecent_AfterFilesWereUsed_ListsThemMostRecentFirstWithTheFolderAsToolTip()` - _(no documentation)_
- `public void OpenRecent_ChoosingAnEntry_RunsTheCommandWithTheFullPath()` - _(no documentation)_
- `public void OpenRecent_AfterTheLastEntryIsRemoved_ShowsTheEmptyItemAgain()` - _(no documentation)_
- `public void OpenRecent_AtMostTenEntries()` - _(no documentation)_
- `public void OpenRecent_LanguageSwitch_KeepsTheEntryNamesAndTranslatesTheEmptyItem()` - _(no documentation)_
- `public void MenuItem_FollowsTheCommandsCanExecute()` - _(no documentation)_
- `public void MenuItem_WithAnAlwaysExecutableCommand_StaysEnabled_AndSubmenusAndSeparatorsKeepTheirRules()` - _(no documentation)_
- `public void SubmenuWithACommandThatCannotExecute_StaysEnabled()` - _(no documentation)_
- `public void UndoAndRedoItems_FollowTheirCommands_AndKeepTheirShortcutHints()` - _(no documentation)_
- `public void EditItems_AreDisabledUntilTheirCommandCanRun_AndRunTheirCommand()` - _(no documentation)_
- `public void EditItems_KeepTheirGestureHints()` - _(no documentation)_
- `public void PreferencesItem_RunsTheCommand_AndHasNoGesture()` - _(no documentation)_
- `public void PreferencesItem_FollowsTheAvailabilityOfItsCommand()` - _(no documentation)_

## MenuBarViewModelTransformTests (class)

`public class MenuBarViewModelTransformTests`

Source: `tests/PressToShape.App.Tests/MenuBarViewModelTransformTests.cs:10-103`

_(no documentation)_

**Members**

- `public void ObjectMenu_TransformAndAlignItems_RunTheirCommandAndFollowItsState(string header, string command, string? gesture)` - _(no documentation)_
- `public void ObjectMenu_AlignSubmenu_HasTheSixAlignAndTheTwoDistributeItems()` - _(no documentation)_
- `public void ObjectMenu_AlignSubmenu_SitsRightAfterTransform()` - _(no documentation)_

## MenuCompletenessTests (class)

`public class MenuCompletenessTests`

Source: `tests/PressToShape.App.Tests/MenuCompletenessTests.cs:11-64`

_(no documentation)_

**Members**

- `public void DesktopMenuBar_EveryEntry_HasACommand()` - _(no documentation)_
- `public void TabletPanel_EveryButton_HasACommand()` - _(no documentation)_
- `public void DesktopMenuBar_HasNoStraySeparators()` - _(no documentation)_
- `public void TabletPanel_HasNoEmptyTabOrHeading()` - _(no documentation)_

## MenuItemViewModelTests (class)

`public class MenuItemViewModelTests`

Source: `tests/PressToShape.App.Tests/MenuItemViewModelTests.cs:7-74`

_(no documentation)_

**Members**

- `public void RemoveMnemonic_DropsTheMarker_AndKeepsDoubleUnderscoresAsOne(string text, string expected)` - _(no documentation)_
- `public void PlainHeader_OfATranslatedItem_HasNoMarker()` - _(no documentation)_
- `public void PlainHeader_FollowsTheLanguage_AndDropsTheMarkerOfTheTranslation()` - _(no documentation)_
- `public void PlainHeader_OfAFixedText_IsLeftAsItIs()` - _(no documentation)_
- `public void PlainHeader_OfASubmenu_HasNoMarker()` - _(no documentation)_
- `public void PlainHeader_OfASeparator_IsTheSeparatorHeader()` - _(no documentation)_

## MergeCommandsTests (class)

`public class MergeCommandsTests`

Source: `tests/PressToShape.App.Tests/MergeCommandsTests.cs:7-48`

_(no documentation)_

**Members**

- `public void PathMenu_Merge_IsEnabledByThePickAndMerges()` - _(no documentation)_
- `public void Properties_Merge_IsEnabledByThePickAndMerges()` - _(no documentation)_

## MergeVisibleEditorTests (class)

`public class MergeVisibleEditorTests`

Source: `tests/PressToShape.App.Tests/MergeVisibleEditorTests.cs:10-32`

_(no documentation)_

**Members**

- `public Task MergeVisible_ActiveLayerMergedAway_ActivatesTheLayerThatTookItsPlace_AsOneStep()` - _(no documentation)_
- `public void CanMergeVisible_OneLayer_IsFalse()` - _(no documentation)_

## MessageDialogHostTests (class)

`public class MessageDialogHostTests`

Source: `tests/PressToShape.App.Tests/MessageDialogHostTests.cs:12-170`

_(no documentation)_

**Members**

- `public void NewHost_ShowsNothing()` - _(no documentation)_
- `public Task ShowAsync_ShowsTheDialog_AndCompletesWithTheChosenResult()` - _(no documentation)_
- `public Task ShowAsync_AfterTheResult_ClosesTheDialogAndNotifies()` - _(no documentation)_
- `public Task SecondRequest_WaitsUntilTheFirstIsClosed()` - _(no documentation)_
- `public Task Dismiss_ClosesTheDialogWithoutAChoice()` - _(no documentation)_
- `public void Dismiss_WithoutADialog_DoesNothing()` - _(no documentation)_
- `public Task ADismissedDialog_CannotCompleteTheNextOne()` - _(no documentation)_
- `public Task AfterADialogIsClosed_TheNextRequestShowsImmediately()` - _(no documentation)_
- `public Task ShowAsync_NullDialog_Throws()` - _(no documentation)_

## MessageDialogViewModelTests (class)

`public class MessageDialogViewModelTests`

Source: `tests/PressToShape.App.Tests/MessageDialogViewModelTests.cs:10-159`

_(no documentation)_

**Members**

- `public void ForUnsavedChanges_HasSaveDontSaveAndCancelInThatOrder()` - _(no documentation)_
- `public void ForUnsavedChanges_SaveIsTheDefaultAndCancelIsTheEscapeButton()` - _(no documentation)_
- `public void ForPaletteImport_AddIsTheDefaultAndCancelClosesTheDialog(bool escapeCancels)` - _(no documentation)_
- `public void ForUnsavedChanges_MessageNamesTheDocument()` - _(no documentation)_
- `public void ForUnsavedChanges_UsesTheCurrentLanguage()` - _(no documentation)_
- `public void ChoosingAButton_RaisesCloseRequestedWithItsResult(int index)` - _(no documentation)_
- `public void ForError_HasASingleDefaultAndCancelOkButton()` - _(no documentation)_
- `public void ForError_ChoosingOk_RaisesCloseRequested()` - _(no documentation)_
- `public void ForPaletteName_EmptyText_CannotBeConfirmed()` - _(no documentation)_
- `public void ForPaletteClash_OffersReplaceOnlyWhenPossible(bool canReplace, int buttons)` - _(no documentation)_
- `public void Factories_NullArguments_Throw()` - _(no documentation)_

## MirrorCanvasRenderTests (class)

`public class MirrorCanvasRenderTests`

Source: `tests/PressToShape.App.Tests/MirrorCanvasRenderTests.cs:13-31`

_(no documentation)_

**Members**

- `public void Render_FadedMirror_DoesNotThrow()` - _(no documentation)_

## MirrorCenteredTests (class)

`public sealed class MirrorCenteredTests`

Source: `tests/PressToShape.App.Tests/MirrorCenteredTests.cs:9-26`

_(no documentation)_

**Members**

- `public Task MakeCenteredAsync_Selection_PutsTheAxisInTheMiddleOfTheArtboard()` - _(no documentation)_

## MirrorDrawingTests (class)

`public class MirrorDrawingTests`

Source: `tests/PressToShape.App.Tests/MirrorDrawingTests.cs:8-110`

_(no documentation)_

**Members**

- `public void Draw_InEnteredMirror_AddsASource(bool ellipse)` - _(no documentation)_
- `public void Draw_OutsideTheMirror_AddsToTheLayer()` - _(no documentation)_
- `public void Draw_NearTheAxis_EndsExactlyOnIt()` - _(no documentation)_
- `public void Move_SourceNearTheAxis_PutsItsEdgeOnIt()` - _(no documentation)_
- `public void Pen_InEnteredMirror_PreviewShowsTheReflection()` - _(no documentation)_
- `public void Pen_InEnteredMirror_AddsAPathSource()` - _(no documentation)_

## MirrorEditorTests (class)

`public class MirrorEditorTests`

Source: `tests/PressToShape.App.Tests/MirrorEditorTests.cs:10-147`

_(no documentation)_

**Members**

- `public Task MakeAsync_Selection_IsOneStepAndSelectsTheClosedMirror()` - _(no documentation)_
- `public Task AddAsync_MirrorAndShape_MovesTheShapeInside()` - _(no documentation)_
- `public Task RemoveAsync_SourceOfAMirrorInsideAGroup_EntersThatGroup()` - _(no documentation)_
- `public Task RemoveAsync_SourceOfATopLevelMirror_LeavesEveryGroup()` - _(no documentation)_
- `public Task ExpandAsync_Mirror_GivesAPlainGroup()` - _(no documentation)_
- `public Task ReleaseAsync_Mirror_GivesTheSourceBack()` - _(no documentation)_
- `public void SwapSide_FirstAxis_KeepsTheOtherSideAsOneStep()` - _(no documentation)_
- `public void Change_AxisThatNothingCrosses_TakesTheSideOfTheSources()` - _(no documentation)_
- `public void Change_SecondAxisOn_TakesTheSideOfTheSources()` - _(no documentation)_
- `public void Change_HiddenMirror_DoesNothing()` - _(no documentation)_

## MirrorFixture (class)

`internal sealed class MirrorFixture`

Source: `tests/PressToShape.App.Tests/MirrorFixture.cs:12-54`

A state with one mirror of a square from 10/10 to 30/20, whose vertical axis lies at x = 100.

**Members**

- `public RectangleShape Square` - _(no documentation)_
- `public MirrorFixture(MirrorSettings? settings = null, params Shape[] others)` - _(no documentation)_
- `public EditorState State { get; }` - _(no documentation)_
- `public FakeMessageDialogs Messages { get; }` - _(no documentation)_
- `public MirrorEditor Editor { get; }` - _(no documentation)_
- `public CanvasInteraction Canvas { get; }` - _(no documentation)_
- `public Guid Id { get; }` - _(no documentation)_
- `public IReadOnlyList<Shape> Shapes { get; }` - _(no documentation)_
- `public GroupShape Mirror { get; }` - _(no documentation)_
- `public MirrorSettings Settings { get; }` - _(no documentation)_
- `public Shape Source { get; }` - _(no documentation)_
- `public void Select()` - _(no documentation)_
- `public void Enter()` - _(no documentation)_

**Relationships**

- Depends on (constructor) `PressToShape.Core.Mirroring.MirrorSettings`

## MirrorHandlesTests (class)

`public class MirrorHandlesTests`

Source: `tests/PressToShape.App.Tests/MirrorHandlesTests.cs:9-95`

_(no documentation)_

**Members**

- `public void Positions_OneAxis_HasAMoveAndATurnHandleAtItsEnds()` - _(no documentation)_
- `public void Positions_TouchLayout_StayClearOfTheRotateHandle(double angle, bool secondAxis)` - _(no documentation)_
- `public void PressOnTheRotateHandle_TouchLayout_RotatesTheMirror()` - _(no documentation)_
- `public void Move_VerticalAxis_OnlyMovesAcross()` - _(no documentation)_
- `public void Turn_ToPointer_SnapsWhenClose(double x, double y, bool steps, double angle)` - _(no documentation)_
- `public void Drag_MoveHandle_IsOneStepAndEscapeRestores()` - _(no documentation)_

## MirrorLayersTests (class)

`public class MirrorLayersTests`

Source: `tests/PressToShape.App.Tests/MirrorLayersTests.cs:9-37`

_(no documentation)_

**Members**

- `public void Rows_Mirror_IsNamedAndHasChildren()` - _(no documentation)_
- `public void CanReorder_ShapeOntoASourceOfAMirror_False()` - _(no documentation)_

## MirrorMenuTests (class)

`public class MirrorMenuTests`

Source: `tests/PressToShape.App.Tests/MirrorMenuTests.cs:8-53`

_(no documentation)_

**Members**

- `public void MakeMirrorCommand_FollowsTheSelectionAndRuns()` - _(no documentation)_
- `public void MirrorMenu_HasAllCommands()` - _(no documentation)_
- `public void TabletPanel_HasTheSameCommands()` - _(no documentation)_

## MirrorOverlayTests (class)

`public class MirrorOverlayTests`

Source: `tests/PressToShape.App.Tests/MirrorOverlayTests.cs:8-53`

_(no documentation)_

**Members**

- `public void Build_NothingSelected_HasNoAxes()` - _(no documentation)_
- `public void Build_SelectedMirror_HasAxisAndHandles()` - _(no documentation)_
- `public void Build_EnteredMirrorWithDrawingTool_HasAxisWithoutHandles()` - _(no documentation)_
- `public void PointerHover_AxisHandle_NamesIt()` - _(no documentation)_

## MirrorPanelTests (class)

`public class MirrorPanelTests`

Source: `tests/PressToShape.App.Tests/MirrorPanelTests.cs:7-55`

_(no documentation)_

**Members**

- `public void Selection_Mirror_ShowsItsValues()` - _(no documentation)_
- `public void X_Committed_IsOneStep()` - _(no documentation)_
- `public void Switches_AndSwap_ChangeTheSettings()` - _(no documentation)_

## MirrorSceneTests (class)

`public class MirrorSceneTests`

Source: `tests/PressToShape.App.Tests/MirrorSceneTests.cs:9-56`

_(no documentation)_

**Members**

- `public void Build_Mirror_DrawsTheResult()` - _(no documentation)_
- `public void Build_EnteredMirror_IsNotDimmedAndOtherShapesAre()` - _(no documentation)_
- `public void Build_FadedMirror_PutsTheResultInOneLayer()` - _(no documentation)_
- `public void Outlines_EnteredMirror_ShowTheSources()` - _(no documentation)_

## MirrorSelectionTests (class)

`public class MirrorSelectionTests`

Source: `tests/PressToShape.App.Tests/MirrorSelectionTests.cs:7-49`

_(no documentation)_

**Members**

- `public void CanUngroup_Mirror_False()` - _(no documentation)_
- `public void SelectedLeaves_Mirror_IsTheMirrorItself()` - _(no documentation)_
- `public void Keeps_SelectedMirror_OnlyOutsideTheNodeTool(bool nodeTool)` - _(no documentation)_
- `public void SnapTargets_Mirror_UseTheDrawnResult()` - _(no documentation)_

## MirrorSelectionTransformTests (class)

`public class MirrorSelectionTransformTests`

Source: `tests/PressToShape.App.Tests/MirrorSelectionTransformTests.cs:8-48`

_(no documentation)_

**Members**

- `public void Move_Mirror_MovesAxisAndSource()` - _(no documentation)_
- `public void NeedsUniformScale_Mirror_True()` - _(no documentation)_
- `public void Flip_Mirror_MirrorsAxisAndSwapsSide()` - _(no documentation)_
- `public void Rotate_Mirror_TurnsTheAxis()` - _(no documentation)_

## MirrorSnappingTests (class)

`public class MirrorSnappingTests`

Source: `tests/PressToShape.App.Tests/MirrorSnappingTests.cs:7-23`

_(no documentation)_

**Members**

- `public void Point_NearBothAxes_IsTheCrossing()` - _(no documentation)_
- `public void Point_NearOneAxis_IsOnIt()` - _(no documentation)_
- `public void Point_FarFromTheAxes_IsNull()` - _(no documentation)_
- `public void Offset_SeveralPoints_TakesTheNearestPerAxis()` - _(no documentation)_

## MissingPictureTests (class)

`public class MissingPictureTests`

Source: `tests/PressToShape.App.Tests/MissingPictureTests.cs:9-26`

_(no documentation)_

**Members**

- `public void Crop_IsNotOffered()` - _(no documentation)_
- `public void Eyedropper_FindsNoColor()` - _(no documentation)_

## ModifierButtonsViewModelTests (class)

`public class ModifierButtonsViewModelTests`

Source: `tests/PressToShape.App.Tests/ModifierButtonsViewModelTests.cs:8-57`

_(no documentation)_

**Members**

- `public void IsVisible_FollowsPenOnlyAndTheGallery()` - _(no documentation)_
- `public void Press_WhileHidden_DoesNothing()` - _(no documentation)_
- `public void Hiding_WithALockedButton_TurnsItOff()` - _(no documentation)_

## ModifierButtonsViewsTests (class)

`public class ModifierButtonsViewsTests`

Source: `tests/PressToShape.App.Tests/ModifierButtonsViewsTests.cs:15-81`

_(no documentation)_

**Members**

- `public void Buttons_WithoutPenOnly_AreHidden()` - _(no documentation)_
- `public void ShiftButton_PressedAndReleased_HoldsThenLocks()` - _(no documentation)_
- `public void Buttons_AtTheBottomLeft_CoverNoOtherControl()` - _(no documentation)_

## ModifierCanvasTests (class)

`public class ModifierCanvasTests`

Source: `tests/PressToShape.App.Tests/ModifierCanvasTests.cs:9-103`

_(no documentation)_

**Members**

- `public ModifierCanvasTests()` - _(no documentation)_
- `public void Draw_WithLockedShift_MakesOneSquareAndUnlocks()` - _(no documentation)_
- `public void Draw_ShiftPressedAndReleasedDuringTheDrag_FollowsWithoutAMove()` - _(no documentation)_
- `public void Draw_WithAFinger_GetsNoModifierAndKeepsTheLock()` - _(no documentation)_
- `public void Draw_WithAHoldCutOffAsThePenLands_MakesASquare()` - _(no documentation)_
- `public void Pan_WithALockedButton_KeepsTheLock()` - _(no documentation)_

## ModifierStateTests (class)

`public class ModifierStateTests`

Source: `tests/PressToShape.App.Tests/ModifierStateTests.cs:7-137`

_(no documentation)_

**Members**

- `public void Press_WhileHeld_IsOnAndReleasedAfterALongHoldIsOff()` - _(no documentation)_
- `public void Release_AfterATap_LocksUntilTheNextAction()` - _(no documentation)_
- `public void Release_AfterASecondTap_Unlocks()` - _(no documentation)_
- `public void Release_AfterAnActionDuringTheHold_DoesNotLock()` - _(no documentation)_
- `public void Cancel_OfAHeldButton_TurnsItOffWithoutLocking()` - _(no documentation)_
- `public void Clear_WithBothOn_TurnsBothOffAndReportsOnce()` - _(no documentation)_
- `public void ActionStarted_AfterAHoldThatJustEnded_KeepsItForTheAction(int milliseconds, bool kept)` - _(no documentation)_
- `public void ActionCancelled_WithAKeptHold_EndsItAndKeepsALock()` - _(no documentation)_

## NewDocumentDialogHostTests (class)

`public sealed class NewDocumentDialogHostTests`

Source: `tests/PressToShape.App.Tests/NewDocumentDialogHostTests.cs:16-195`

_(no documentation)_

**Members**

- `public Task ShowAsync_Dialog_IsCurrentUntilItCloses()` - _(no documentation)_
- `public Task Dismiss_WhileOpen_ClosesWithoutAChoice()` - _(no documentation)_
- `public void Dismiss_NothingOpen_DoesNothing()` - _(no documentation)_
- `public Task ShowAsync_SecondRequest_WaitsForTheFirst()` - _(no documentation)_
- `public Task Back_WhileTheDialogIsOpen_ClosesOnlyTheDialog()` - _(no documentation)_
- `public Task Leave_WhileTheDialogIsOpen_ClosesOnlyTheDialog()` - _(no documentation)_
- `public Task StartDialog_ShownThroughTheShell_AppearsInTheHost()` - _(no documentation)_
- `public void TabletView_Builds_AndItsControlsHaveTouchSize()` - _(no documentation)_
- `public void TabletShellView_Loaded_ShowsTheGallery_AndNewShowsTheDialogOverIt()` - _(no documentation)_
- `public Task Back_WhileSelectingInTheGallery_LeavesTheModeAndStays()` - _(no documentation)_

## NewDocumentViewHeadlessTests (class)

`public sealed class NewDocumentViewHeadlessTests`

Source: `tests/PressToShape.App.Tests/NewDocumentViewHeadlessTests.cs:18-206`

_(no documentation)_

**Members**

- `public void View_Builds_ShowsOnlyThePaperListAndTheEmptyRecentText()` - _(no documentation)_
- `public void View_SelectingATab_ShowsTheListOfThatCategory()` - _(no documentation)_
- `public void View_SelectedPreset_StaysMarkedWhenItsTabIsShownAgain()` - _(no documentation)_
- `public void View_RecentFiles_AreListedWithoutTheEmptyText()` - _(no documentation)_
- `public void View_SelectingARow_FillsTheFieldsAndEnablesCreate()` - _(no documentation)_
- `public void View_DoubleTappingARow_CreatesTheDocument()` - _(no documentation)_
- `public void View_InvalidWidth_ShowsTheErrorAndDisablesCreate()` - _(no documentation)_
- `public void View_CancelButton_IsTheCancelButtonOfTheWindow()` - _(no documentation)_
- `public void View_PaperList_ScrollsAndTheTabsStayVisible()` - _(no documentation)_

## NewDocumentViewModelTests (class)

`public sealed class NewDocumentViewModelTests`

Source: `tests/PressToShape.App.Tests/NewDocumentViewModelTests.cs:10-440`

_(no documentation)_

**Members**

- `public void Constructor_Start_HasNoChoiceAndCannotCreate()` - _(no documentation)_
- `public void SelectPreset_Preset_FillsTheFieldsAndEnablesCreate()` - _(no documentation)_
- `public void SelectedGroup_AtStart_IsThePaperCategory()` - _(no documentation)_
- `public void SelectedGroup_Changed_KeepsThePresetAndTheFields()` - _(no documentation)_
- `public void CreateFromPreset_Preset_SelectsItAndCreates()` - _(no documentation)_
- `public void CreateFromPreset_NullPreset_DoesNothing()` - _(no documentation)_
- `public void CreateFromPreset_OtherPresetSelected_CreatesTheDoubleClickedOne()` - _(no documentation)_
- `public void SelectPreset_OtherPreset_MovesTheSelection()` - _(no documentation)_
- `public void WidthText_Edited_ClearsThePreset()` - _(no documentation)_
- `public void SelectedUnitIndex_ChangedWithCustomSize_KeepsTheSize()` - _(no documentation)_
- `public void SelectedUnitIndex_ChangedWithPreset_KeepsThePresetAndItsSize()` - _(no documentation)_
- `public void SelectedUnitIndex_ChangedWithInvalidText_LeavesTheText()` - _(no documentation)_
- `public void SetOrientation_Portrait_SwapsAndClearsThePreset()` - _(no documentation)_
- `public void SetOrientation_AlreadyThatOrientation_ChangesNothing()` - _(no documentation)_
- `public void SetOrientation_SquareOrInvalid_ChangesNothing()` - _(no documentation)_
- `public void WidthText_Invalid_ShowsAnErrorAndDisablesCreate(string text)` - _(no documentation)_
- `public void WidthText_LimitsInclusive_AreValid()` - _(no documentation)_
- `public void WidthText_LimitIsCheckedInPxAfterConversion()` - _(no documentation)_
- `public void WidthText_GermanComma_IsParsed()` - _(no documentation)_
- `public void SelectPreset_German_FormatsWithTheCulture()` - _(no documentation)_
- `public void Create_ValidSize_ClosesWithTheSizeInPx()` - _(no documentation)_
- `public void Create_InvalidSize_DoesNothing()` - _(no documentation)_
- `public void Cancel_Always_ClosesAsCancelledOnce()` - _(no documentation)_
- `public Task OpenFile_Loaded_ClosesAsOpened()` - _(no documentation)_
- `public Task OpenFile_NotLoaded_StaysOpen()` - _(no documentation)_
- `public void Constructor_RecentFiles_AreListedMostRecentFirstWithNames()` - _(no documentation)_
- `public void Constructor_NoRecentFiles_ShowsTheEmptyState()` - _(no documentation)_
- `public Task OpenRecent_Loaded_ClosesAsOpened()` - _(no documentation)_
- `public Task OpenRecent_Failed_RemovesTheEntryAndStaysOpen()` - _(no documentation)_
- `public Task OpenRecent_LastEntryFailed_ShowsTheEmptyState()` - _(no documentation)_

## NewDocumentWindowTests (class)

`public sealed class NewDocumentWindowTests`

Source: `tests/PressToShape.App.Tests/NewDocumentWindowTests.cs:12-83`

_(no documentation)_

**Members**

- `public void Window_ViewModelRequestsClose_ClosesTheWindow()` - _(no documentation)_
- `public void Window_ThePreviousViewModelRequestsClose_DoesNotCloseTheWindow()` - _(no documentation)_
- `public void Dialogs_WithoutAnOwner_ShowNothingAndLeaveItCancelled()` - _(no documentation)_
- `public void Dialogs_WithAnOwner_ShowTheWindowAndReturnWhenItCloses()` - _(no documentation)_

## NewDrawingPaletteTests (class)

`public class NewDrawingPaletteTests`

Source: `tests/PressToShape.App.Tests/NewDrawingPaletteTests.cs:12-62`

_(no documentation)_

**Members**

- `public void Start_DefaultPalette_IsInTheDrawingAndNothingIsUnsaved()` - _(no documentation)_
- `public void Start_NoStore_UsesTheBuiltInPalette()` - _(no documentation)_
- `public void New_ChangedDefault_UsesThePaletteOfNow()` - _(no documentation)_
- `public Task Open_FileWithoutSwatches_KeepsThePaletteEmpty()` - _(no documentation)_

## NodeEditorTests (class)

`public class NodeEditorTests`

Source: `tests/PressToShape.App.Tests/NodeEditorTests.cs:10-530`

_(no documentation)_

**Members**

- `public void SetType_SelectedNode_ChangesItAsOneStep()` - _(no documentation)_
- `public void SetType_KeepsTheNodeSelection()` - _(no documentation)_
- `public void SetType_OnARectangleCorner_ConvertsItToAPathInTheSameStep()` - _(no documentation)_
- `public void SetType_ThatChangesNothingOnARectangle_DoesNotConvertIt()` - _(no documentation)_
- `public void SetType_OnSeveralPaths_ChangesAllOfThemInOneStep()` - _(no documentation)_
- `public void SetType_RotatedPath_KeepsEveryAnchorOnTheScreen(double rotation)` - _(no documentation)_
- `public void SetType_ThenUndo_RestoresThePath()` - _(no documentation)_
- `public void CanChangeSegment_TwoNeighboringNodes_IsTrue()` - _(no documentation)_
- `public void CanChangeSegment_OneNodeNonNeighborsOrThreeNodes_IsFalse()` - _(no documentation)_
- `public void CanChangeSegment_FirstAndLastNodeOfAClosedPath_IsTrue()` - _(no documentation)_
- `public void StraightenSelectedSegment_RemovesItsHandlesAsOneStep()` - _(no documentation)_
- `public void CurveSelectedSegment_GivesAStraightSegmentHandlesAsOneStep()` - _(no documentation)_
- `public void SegmentCommands_WithoutASelectedSegment_DoNothing()` - _(no documentation)_
- `public void CurveSelectedSegment_OnAStraightRectangleSide_ConvertsAndCurvesInOneStep()` - _(no documentation)_
- `public void DeleteSelected_RemovesTheNodesAsOneStepAndClearsTheNodeSelection()` - _(no documentation)_
- `public void DeleteSelected_DownToOneNode_DeletesTheShape()` - _(no documentation)_
- `public void DeleteSelected_OnARectangleCorner_LeavesATrianglePath()` - _(no documentation)_
- `public void DeleteSelected_ThenUndo_BringsTheNodesBack()` - _(no documentation)_
- `public void Nudge_MovesTheSelectedNodesOnTheScreen()` - _(no documentation)_
- `public void Nudge_RotatedPath_MovesTheNodeByTheDistanceOnTheScreen(double rotation)` - _(no documentation)_
- `public void Nudge_Repeated_IsOneStep()` - _(no documentation)_
- `public void Nudge_AfterAnotherEdit_StartsANewStep()` - _(no documentation)_
- `public void Nudge_NothingSelectedOrNoDistance_DoesNothing()` - _(no documentation)_
- `public void Nudge_OnAnEllipse_ConvertsItAndMovesTheNode()` - _(no documentation)_
- `public void SetPosition_OneNode_MovesItToThePositionOnTheScreen()` - _(no documentation)_
- `public void SetPosition_OneCoordinateOnly_KeepsTheOther()` - _(no documentation)_
- `public void SetPosition_NoneOrSeveralNodes_DoesNothing()` - _(no documentation)_
- `public void LockedOrHiddenShapes_AreNotEdited()` - _(no documentation)_
- `public void Operations_WithoutSelectedNodes_DoNothing()` - _(no documentation)_
- `public void TypeOfSelection_SameMixedAndNone()` - _(no documentation)_
- `public void SingleNodeAndItsPosition_OnlyForExactlyOneNode()` - _(no documentation)_
- `public void SelectedNodeIndicesBeyondThePath_AreIgnored()` - _(no documentation)_

## NodeHitsTests (class)

`public class NodeHitsTests`

Source: `tests/PressToShape.App.Tests/NodeHitsTests.cs:11-334`

_(no documentation)_

**Members**

- `public void Find_NearANode_HitsTheNode()` - _(no documentation)_
- `public void Find_TooFarFromEverything_IsAMiss()` - _(no documentation)_
- `public void Find_HandleOfAnUnselectedNode_IsNotHit()` - _(no documentation)_
- `public void Find_HandleOfASelectedNode_IsHitWithItsSide()` - _(no documentation)_
- `public void Find_HandleOfANeighborTowardASelectedNode_IsHit()` - _(no documentation)_
- `public void Find_HandleOfANeighborAwayFromTheSelectedNode_IsNotHit()` - _(no documentation)_
- `public void Find_HandleOnTopOfANode_WinsOverTheNode()` - _(no documentation)_
- `public void Find_HandlesOutrankNodesEvenWhenTheNodeIsNearer()` - _(no documentation)_
- `public void Find_Segments_AreOnlyHitWhenAsked()` - _(no documentation)_
- `public void Find_SegmentHit_GivesTheCurveParameter()` - _(no documentation)_
- `public void Find_NodeBeatsASegmentNearIt()` - _(no documentation)_
- `public void Find_CurvedSegment_IsHitOnTheCurve()` - _(no documentation)_
- `public void Find_Tolerance_DecidesTheDistance(double distance, bool expected)` - _(no documentation)_
- `public void Find_ToleranceIsInDocumentUnits_SoAZoomedOutViewReachesFarther()` - _(no documentation)_
- `public void Find_FingerRadius_IsLargerThanTheMouseRadius()` - _(no documentation)_
- `public void Find_RotatedPathAsOnScreen_HitsWhereTheNodeIsOnTheScreen()` - _(no documentation)_
- `public void Find_SeveralPaths_TheTopmostWinsATie()` - _(no documentation)_
- `public void Find_SeveralPaths_TheNearestNodeWinsOverTheTopmost()` - _(no documentation)_
- `public void Find_SelectedNodesOfAnotherShape_ShowNoHandlesHere()` - _(no documentation)_
- `public void Find_RectangleAsEditablePath_HasFourCornerNodes()` - _(no documentation)_
- `public void Find_NothingGiven_IsAMiss()` - _(no documentation)_
- `public void VisibleHandles_OfASelectedNode_AreItsOwnAndTheNeighborsTowardIt()` - _(no documentation)_
- `public void VisibleHandles_OfTheFirstNodeOfAnOpenPath_HaveNoPreviousNeighbor()` - _(no documentation)_
- `public void VisibleHandles_OfAClosedPath_WrapAround()` - _(no documentation)_
- `public void VisibleHandles_NothingSelected_IsEmpty()` - _(no documentation)_
- `public void AsOnScreen_KeepsIdAndTypes_AndReturnsTheSamePathWithoutRotation()` - _(no documentation)_
- `public void EditablePath_For_PathRectangleEllipseAndOthers()` - _(no documentation)_

## NodeLongPressTests (class)

`public class NodeLongPressTests`

Source: `tests/PressToShape.App.Tests/NodeLongPressTests.cs:10-109`

_(no documentation)_

**Members**

- `public void Hold_OtherNodes_AddsThemInOrder()` - _(no documentation)_
- `public void Hold_WithPenOnly_AddsTheNode()` - _(no documentation)_
- `public void Hold_PickedNode_RemovesIt()` - _(no documentation)_
- `public void Drag_RightAway_StillMovesTheNode()` - _(no documentation)_
- `public void Press_WithTheMouse_IsNotWatched()` - _(no documentation)_

## NodeMergeTests (class)

`public class NodeMergeTests`

Source: `tests/PressToShape.App.Tests/NodeMergeTests.cs:10-93`

_(no documentation)_

**Members**

- `public void Merge_Neighbors_IsOneStepAndSelectsTheMergedNode()` - _(no documentation)_
- `public void Merge_EndsOfTwoObjects_TheUpperOneTakesUpTheLower()` - _(no documentation)_
- `public void CanMerge_EndsInTwoLayers_IsFalse()` - _(no documentation)_
- `public void CanMerge_LockedObject_IsFalse()` - _(no documentation)_
- `public void Merge_Rectangle_BecomesAPathInTheSameStep()` - _(no documentation)_

## NodeOverlayBuilderTests (class)

`public class NodeOverlayBuilderTests`

Source: `tests/PressToShape.App.Tests/NodeOverlayBuilderTests.cs:14-269`

_(no documentation)_

**Members**

- `public void Build_OtherTools_ReturnsNull(string toolName)` - _(no documentation)_
- `public void Build_NothingSelected_ReturnsNull()` - _(no documentation)_
- `public void Build_SelectedPath_ShowsEveryNodeAndNoHandlesWithoutSelectedNodes(string toolName)` - _(no documentation)_
- `public void Build_SelectedNode_IsMarkedAndShowsItsHandlesAndTheNeighborHandlesTowardIt()` - _(no documentation)_
- `public void Build_SelectedEndNode_ShowsOnlyTheHandlesOfItsSegment()` - _(no documentation)_
- `public void Build_RotatedPath_IsInScreenPixelsWhereItAppears()` - _(no documentation)_
- `public void Build_ZoomAndOrigin_ConvertDocumentUnitsToScreenPixels()` - _(no documentation)_
- `public void Build_Handles_FollowZoomAndOriginToo()` - _(no documentation)_
- `public void Build_Rectangle_HasFourCornerNodes()` - _(no documentation)_
- `public void Build_Ellipse_HasFourNodesAndShowsHandlesWhenSelected()` - _(no documentation)_
- `public void Build_SeveralSelectedShapes_ListsTheNodesShapeByShape()` - _(no documentation)_
- `public void Build_PathInsideASelectedGroup_IsShown()` - _(no documentation)_
- `public void Build_HiddenAndLockedShapes_ShowNothing()` - _(no documentation)_
- `public void Build_GroupWithOnlyARectangle_ShowsItsFourCorners()` - _(no documentation)_
- `public void Build_NodesOfAnotherShape_DoNotMarkTheseNodes()` - _(no documentation)_
- `public void NodeOverlay_NodeTool_ShowsTheNodes_AndOtherToolsNothing()` - _(no documentation)_
- `public void NodeOverlay_RaisesPropertyChanged_OnNodeSelectionToolDocumentAndZoom()` - _(no documentation)_
- `public void NodeOverlay_InScreenPixelsOfTheCanvas_UsesTheViewModelOrigin()` - _(no documentation)_

## NodePickOrderTests (class)

`public class NodePickOrderTests`

Source: `tests/PressToShape.App.Tests/NodePickOrderTests.cs:9-67`

_(no documentation)_

**Members**

- `public void ToggleNode_OneAfterTheOther_RanksRise()` - _(no documentation)_
- `public void ToggleNode_RemovedAndAddedAgain_IsPickedLast()` - _(no documentation)_
- `public void AddToNodeSelection_AfterAPick_SharesOneLaterRank()` - _(no documentation)_
- `public void SetNodeSelection_TheSameNodesTogether_ForgetsTheOrder()` - _(no documentation)_

## NodeSquareHitTests (class)

`public class NodeSquareHitTests`

Source: `tests/PressToShape.App.Tests/NodeSquareHitTests.cs:10-30`

_(no documentation)_

**Members**

- `public void Press_NearTheCornerOfANodeSquare_PicksTheNode(bool tablet, object tool, double offset, bool picks)` - _(no documentation)_

## NumberFieldViewModelTests (class)

`public class NumberFieldViewModelTests`

Source: `tests/PressToShape.App.Tests/NumberFieldViewModelTests.cs:9-246`

_(no documentation)_

**Members**

- `public void Commit_ValidText_IsApplied(string language, string text, double expected)` - _(no documentation)_
- `public void Commit_InvalidTextInEnglish_IsRefusedAndRevertsTheText(string text)` - _(no documentation)_
- `public void Commit_InvalidTextInGerman_IsRefused(string text)` - _(no documentation)_
- `public void Commit_OutsideTheRange_IsRefused_AndTheLimitsThemselvesAreAccepted()` - _(no documentation)_
- `public void Commit_EqualValue_DoesNotCallApply_AndNormalizesTheText()` - _(no documentation)_
- `public void Commit_AfterApply_ShowsWhatTheDocumentNowHas()` - _(no documentation)_
- `public void Commit_WhenTheDocumentIgnoresTheValue_ShowsTheUnchangedValueAgain()` - _(no documentation)_
- `public void Revert_RestoresTheShownValue()` - _(no documentation)_
- `public void SetValue_FormatsWithAtMostThreeDecimalsAndNoTrailingZeros(double value, string expected)` - _(no documentation)_
- `public void Format_UsesTheCultureOfTheLanguage_AndAChangeRefreshesTheText()` - _(no documentation)_
- `public void Mixed_ShowsAnEmptyText_AndAnyValidInputIsApplied()` - _(no documentation)_
- `public void Mixed_EmptyTextStaysEmptyAndNothingIsApplied()` - _(no documentation)_
- `public void NullValue_DisablesTheField_AndCommitDoesNothing()` - _(no documentation)_
- `public void WhileEditing_NewValuesDoNotReplaceTheTypedText_UntilRevertedOrCommitted()` - _(no documentation)_
- `public void Constructor_RejectsBadArguments()` - _(no documentation)_

## NumberParsingTests (class)

`public sealed class NumberParsingTests`

Source: `tests/PressToShape.App.Tests/NumberParsingTests.cs:7-52`

_(no documentation)_

**Members**

- `public void TryParse_ValidText_GivesTheNumber(string text, string culture, double expected)` - _(no documentation)_
- `public void TryParse_InvalidText_GivesFalseAndZero(string? text)` - _(no documentation)_
- `public void TryParse_ThousandsSeparatorInGerman_IsRefused()` - _(no documentation)_

## ObjectCommandsTests (class)

`public class ObjectCommandsTests`

Source: `tests/PressToShape.App.Tests/ObjectCommandsTests.cs:11-223`

_(no documentation)_

**Members**

- `public void Commands_NothingSelected_AreDisabled()` - _(no documentation)_
- `public void Group_TwoSelectedShapes_GroupsThemAsOneStepAndUngroupBringsThemBack()` - _(no documentation)_
- `public void Group_OneSelectedShape_IsDisabled()` - _(no documentation)_
- `public void Arrange_BottomShape_BringToFrontAndForwardAreEnabledSendBackwardIsNot()` - _(no documentation)_
- `public void Arrange_SelectionChange_RaisesCanExecuteChanged()` - _(no documentation)_
- `public void Lock_SelectedShape_LocksItAndEnablesUnlockAll()` - _(no documentation)_
- `public void Hide_SelectedShape_HidesItAndEnablesShowAll()` - _(no documentation)_
- `public void ObjectMenu_Item_IsBoundToItsCommandAndShowsTheShortcut(string header, string gesture)` - _(no documentation)_
- `public void ObjectMenu_ItemsFollowTheCommands()` - _(no documentation)_
- `public void UndoOfGroup_ReenablesGroupAndDisablesUngroup()` - _(no documentation)_
- `public void QuickActions_GroupAndUngroupButtons_FollowTheSelection()` - _(no documentation)_

## ObjectEditorTests (class)

`public class ObjectEditorTests`

Source: `tests/PressToShape.App.Tests/ObjectEditorTests.cs:11-390`

_(no documentation)_

**Members**

- `public void Group_TwoShapes_IsOneStepAndSelectsTheGroup()` - _(no documentation)_
- `public void Group_UndoAndRedo_RestoreDocumentAndSelection()` - _(no documentation)_
- `public void CanGroup_OneShapeNothingOrDifferentParents_IsFalse()` - _(no documentation)_
- `public void CanGroup_ShapesOfDifferentLayers_IsFalse()` - _(no documentation)_
- `public void Ungroup_Group_IsOneStepAndSelectsTheMembers()` - _(no documentation)_
- `public void Ungroup_GroupAndPlainShape_KeepsThePlainShapeSelected()` - _(no documentation)_
- `public void Ungroup_UndoRestoresTheGroupSelection()` - _(no documentation)_
- `public void CanUngroup_NoGroupSelected_IsFalseAndNothingHappens()` - _(no documentation)_
- `public void Arrange_BottomShape_IsOneStepWithTheRightTypeAndKeepsTheSelection(ArrangeType type, HistoryStepType step, string expected)` - _(no documentation)_
- `public void Arrange_TopShape_IsOneStepWithTheRightType(ArrangeType type, HistoryStepType step, string expected)` - _(no documentation)_
- `public void Arrange_NothingWouldMove_IsDisabledAndRecordsNoStep()` - _(no documentation)_
- `public void CanArrange_NothingSelected_IsFalse()` - _(no documentation)_
- `public void Arrange_InsideAnEnteredGroup_StaysInTheGroup()` - _(no documentation)_
- `public void LockSelection_LocksAndRemovesTheShapeFromTheSelection()` - _(no documentation)_
- `public void HideSelection_HidesAndRemovesTheShapeFromTheSelection()` - _(no documentation)_
- `public void LockAndHideSelection_NothingSelected_AreDisabled()` - _(no documentation)_
- `public void SetLockedAndSetHidden_ById_UnlockAndShowShapesThatCannotBeSelected()` - _(no documentation)_
- `public void SetLocked_UnknownIdOrNoChange_RecordsNothing()` - _(no documentation)_
- `public void ShowAllAndUnlockAll_ReachNestedObjects()` - _(no documentation)_
- `public void ShowAllAndUnlockAll_NothingToChange_RecordNoStep()` - _(no documentation)_
- `public void Rename_Shape_IsOneStep_EmptyNameClears()` - _(no documentation)_
- `public void Rename_UnknownIdOrSameName_RecordsNothing()` - _(no documentation)_
- `public void MoveAbove_SameParent_IsOneReorderStep()` - _(no documentation)_
- `public void MoveAbove_DifferentParentsOrSameShape_DoesNothing()` - _(no documentation)_
- `public void Constructor_NullState_Throws()` - _(no documentation)_

## OffArtboardDrawingTests (class)

`public sealed class OffArtboardDrawingTests`

Source: `tests/PressToShape.App.Tests/OffArtboardDrawingTests.cs:17-57`

_(no documentation)_

**Members**

- `public void Interaction_DragFullyOffTheArtboard_CreatesTheShape()` - _(no documentation)_
- `public void View_DragOffTheArtboard_CreatesTheShape(double x, double y)` - _(no documentation)_

## OldProjectFileTests (class)

`public class OldProjectFileTests`

Source: `tests/PressToShape.App.Tests/OldProjectFileTests.cs:10-50`

_(no documentation)_

**Members**

- `public Task Open_PlainDrawing_IsNotRewrittenBeforeAChange()` - _(no documentation)_
- `public Task Open_PictureInTheJson_IsRefusedAndKept()` - _(no documentation)_

## OpenSettingsCommandTests (class)

`public sealed class OpenSettingsCommandTests`

Source: `tests/PressToShape.App.Tests/OpenSettingsCommandTests.cs:10-117`

_(no documentation)_

**Members**

- `public Task OpenSettingsCommand_Ok_AppliesTheValues()` - _(no documentation)_
- `public Task OpenSettingsCommand_Cancel_AppliesNothing()` - _(no documentation)_
- `public Task OpenSettingsCommand_ClosedWithoutChoice_AppliesNothing()` - _(no documentation)_
- `public Task OpenSettingsCommand_AlreadyOpen_IgnoresASecondCall()` - _(no documentation)_
- `public Task OpenSettingsCommand_AfterClosing_CanOpenAgainWithTheCurrentValues()` - _(no documentation)_
- `public Task OpenSettingsCommand_DialogThrows_ResetsTheFlag()` - _(no documentation)_
- `public void OpenSettingsCommand_NoSettingsDialogs_CannotRun()` - _(no documentation)_

## OverflowToolbarTests (class)

`public sealed class OverflowToolbarTests`

Source: `tests/PressToShape.App.Tests/OverflowToolbarTests.cs:10-63`

_(no documentation)_

**Members**

- `public void Groups_WideEnough_StayInTheRow()` - _(no documentation)_
- `public void Groups_NarrowThenWide_MoveIntoTheFlyoutAndBackInOrder()` - _(no documentation)_

## OverlayMessageDialogsTests (class)

`public class OverlayMessageDialogsTests`

Source: `tests/PressToShape.App.Tests/OverlayMessageDialogsTests.cs:10-127`

_(no documentation)_

**Members**

- `public OverlayMessageDialogsTests()` - _(no documentation)_
- `public Task AskUnsavedChanges_GivesTheChoiceOfTheButton(int button, int expected)` - _(no documentation)_
- `public Task TheDialogsInsideTheLayout_AreNotCancelledByEscape_BecauseTheBackRequestDoesThat()` - _(no documentation)_
- `public void TheWindowDialogs_StillCancelOnEscape()` - _(no documentation)_
- `public Task AskUnsavedChanges_ShowsTheSameTextAsTheWindowDialog()` - _(no documentation)_
- `public Task AskUnsavedChanges_DismissedWithoutAChoice_CountsAsCancel()` - _(no documentation)_
- `public Task ShowError_ShowsTheMessage_AndCompletesWhenOkIsChosen()` - _(no documentation)_
- `public Task AQuestionAfterAnError_WaitsForTheError()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## PaletteCommandsTests (class)

`public class PaletteCommandsTests`

Source: `tests/PressToShape.App.Tests/PaletteCommandsTests.cs:9-34`

_(no documentation)_

**Members**

- `public void ExportPalette_FollowsThePalette(bool tablet)` - _(no documentation)_

## PaletteFileServiceTests (class)

`public class PaletteFileServiceTests`

Source: `tests/PressToShape.App.Tests/PaletteFileServiceTests.cs:16-255`

_(no documentation)_

**Members**

- `public Task ImportAsync_EmptyPalette_SetsColorsWithoutAsking()` - _(no documentation)_
- `public Task ImportAsync_PaletteNotEmpty_FollowsTheAnswer(int choice, string expected)` - _(no documentation)_
- `public Task ImportAsync_Replace_IsOneUndoStep()` - _(no documentation)_
- `public Task ImportAsync_NothingNew_RecordsNoStep()` - _(no documentation)_
- `public Task ImportAsync_BadFile_ShowsWhyAndChangesNothing(string content, string message)` - _(no documentation)_
- `public Task ImportAsync_TooManyColors_ShowsTheLimit()` - _(no documentation)_
- `public Task ImportAsync_TooLargeFile_ShowsWhy()` - _(no documentation)_
- `public Task ImportAsync_ReadFails_ShowsWhyAndReleases()` - _(no documentation)_
- `public Task ImportAsync_Cancelled_DoesNothing()` - _(no documentation)_
- `public Task ImportAsync_PickerThrows_ShowsAMessage()` - _(no documentation)_
- `public Task ExportAsync_Target_WritesTheMatchingFormat(string picked, PaletteFormat? chosen, string written, bool gpl)` - _(no documentation)_
- `public Task ExportAsync_Gpl_IsNamedAfterTheFile()` - _(no documentation)_
- `public Task ExportAsync_DoesNotChangeTheDrawing()` - _(no documentation)_
- `public Task ExportAsync_WriteFails_ShowsAMessage()` - _(no documentation)_
- `public Task ExportAsync_EmptyPalette_AsksForNoFile()` - _(no documentation)_

## PaletteLibraryTests (class)

`public class PaletteLibraryTests`

Source: `tests/PressToShape.App.Tests/PaletteLibraryTests.cs:10-133`

_(no documentation)_

**Members**

- `public void Default_NothingStored_IsTheBuiltIn()` - _(no documentation)_
- `public void BuiltIn_RenameEditDelete_AreRefused()` - _(no documentation)_
- `public void Duplicate_BuiltIn_AddsAnEditableCopyUnderAFreeName()` - _(no documentation)_
- `public void Add_TakenName_IsRefusedWithoutRegardToCase()` - _(no documentation)_
- `public void FreeName_LongName_StaysWithinTheLimit()` - _(no documentation)_
- `public void Rename_DefaultPalette_StaysTheDefault()` - _(no documentation)_
- `public void Delete_DefaultPalette_MakesTheBuiltInTheDefault()` - _(no documentation)_
- `public void Save_AfterChanges_WritesThemForTheNextUse()` - _(no documentation)_
- `public void Save_WithoutChanges_LeavesADamagedFileAlone()` - _(no documentation)_
- `public void Add_WithoutSave_DoesNotReachTheStore()` - _(no documentation)_

## PaletteViewModelTests (class)

`public class PaletteViewModelTests`

Source: `tests/PressToShape.App.Tests/PaletteViewModelTests.cs:12-222`

_(no documentation)_

**Members**

- `public void Swatches_NewDocument_IsEmpty()` - _(no documentation)_
- `public void AddSwatch_NewColor_AddsItAsOneAddSwatchStep()` - _(no documentation)_
- `public void AddSwatch_ColorAlreadyThere_RecordsNoStep()` - _(no documentation)_
- `public void RemoveSwatch_ValidIndex_RemovesItAsOneRemoveSwatchStep()` - _(no documentation)_
- `public void RemoveSwatch_IndexOutsideThePalette_DoesNothing(int index)` - _(no documentation)_
- `public void RemoveSwatch_ByColor_RemovesThatSwatchAndIgnoresUnknownColors()` - _(no documentation)_
- `public void AddSwatch_WhilePickerIsOpen_StaysWhenTheColorChangesAgain()` - _(no documentation)_
- `public void IsEmpty_FollowsThePalette()` - _(no documentation)_
- `public void Swatches_FollowUndoRedoAndANewDocument()` - _(no documentation)_
- `public void Swatches_RaisePropertyChangedOnlyWhenThePaletteChanges()` - _(no documentation)_
- `public void Apply_ToFill_ChangesTheFillOfTheSelectionAsOneStep()` - _(no documentation)_
- `public void Apply_ToStroke_ChangesTheStrokeOfTheSelection()` - _(no documentation)_
- `public void Apply_WithNothingSelected_ChangesTheDefaultsOnly()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## PalettesSettingsPageViewModelTests (class)

`public class PalettesSettingsPageViewModelTests`

Source: `tests/PressToShape.App.Tests/PalettesSettingsPageViewModelTests.cs:13-168`

_(no documentation)_

**Members**

- `public void BuiltIn_OnlyAllowsDuplicate()` - _(no documentation)_
- `public Task Changes_ReachTheStoreOnlyOnSave()` - _(no documentation)_
- `public Task Colors_CanBeAddedChangedAndRemoved()` - _(no documentation)_
- `public Task Rename_TakenName_SaysSo()` - _(no documentation)_
- `public void DuplicateAndDelete_ChangeTheList()` - _(no documentation)_
- `public Task Import_StoresUnderTheGplNameElseTheFileName(string content, string name)` - _(no documentation)_
- `public Task Import_BadFile_SaysWhyAndStoresNothing()` - _(no documentation)_
- `public void RestoreDefaults_OnlyResetsTheDefault()` - _(no documentation)_
- `public Task Settings_OkSavesAndCancelDrops(bool accept)` - _(no documentation)_

## PalettesSettingsPageViewTests (class)

`public class PalettesSettingsPageViewTests`

Source: `tests/PressToShape.App.Tests/PalettesSettingsPageViewTests.cs:15-65`

_(no documentation)_

**Members**

- `public void Page_AddsAndChangesColorsThroughTheSharedEditor(bool touch)` - _(no documentation)_

## PanelPreferencesTests (class)

`public sealed class PanelPreferencesTests`

Source: `tests/PressToShape.App.Tests/PanelPreferencesTests.cs:8-79`

_(no documentation)_

**Members**

- `public void Constructor_EmptyStore_ShowsThePanelAtTheDefaultWidth()` - _(no documentation)_
- `public void Constructor_StoredWidth_IsCheckedAndClamped(string stored, double expected)` - _(no documentation)_
- `public void Constructor_DamagedVisibility_ShowsThePanel(string stored)` - _(no documentation)_
- `public void Values_Changed_AreRestoredByANewInstanceAndKeepOtherSettings()` - _(no documentation)_
- `public void PropertiesWidth_NotANumberOrUnchanged_IsIgnored()` - _(no documentation)_

## PanelWidthsTests (class)

`public sealed class PanelWidthsTests`

Source: `tests/PressToShape.App.Tests/PanelWidthsTests.cs:6-22`

_(no documentation)_

**Members**

- `public void Fit_Widths_KeepTheCanvasWhileThePanelsCanGiveWay(double available, double left, double right, bool showLeft, double expectedLeft, double expectedRight)` - _(no documentation)_

## PasteImageTests (class)

`public class PasteImageTests`

Source: `tests/PressToShape.App.Tests/PasteImageTests.cs:14-155`

_(no documentation)_

**Members**

- `public PasteImageTests()` - _(no documentation)_
- `public void Copy_WritesAMarkerOfItsOwn()` - _(no documentation)_
- `public Task Paste_PictureCopiedAfterTheObjects_ImportsIt()` - _(no documentation)_
- `public Task Paste_ObjectsCopiedAfterThePicture_PastesThem()` - _(no documentation)_
- `public Task Paste_NothingCopiedButAPicture_IsEnabledAfterRefreshAndImports()` - _(no documentation)_
- `public Task Paste_SvgText_PutsItsObjectsOnTheActiveLayerInTheMiddle()` - _(no documentation)_
- `public Task Paste_OtherTextAfterCopiedObjects_PastesTheObjects()` - _(no documentation)_
- `public Task RefreshClipboard_SvgText_EnablesPaste()` - _(no documentation)_

## PathEditingFeaturesTests (class)

`public class PathEditingFeaturesTests`

Source: `tests/PressToShape.App.Tests/PathEditingFeaturesTests.cs:15-279`

_(no documentation)_

**Members**

- `public void SelectTool_ClickInsideThePath_SelectsIt()` - _(no documentation)_
- `public void SelectTool_ClickOutsideThePath_SelectsNothing()` - _(no documentation)_
- `public void SelectTool_RubberBandAroundThePath_SelectsIt()` - _(no documentation)_
- `public void SelectTool_DraggingThePath_MovesItAsOneStepAndKeepsItsShape()` - _(no documentation)_
- `public void SelectTool_DraggingAResizeHandle_ScalesThePath()` - _(no documentation)_
- `public void SetSizeAndSetRotation_OnAPath_ChangeTheBoxAndKeepTheNodes()` - _(no documentation)_
- `public void CopyAndPaste_APath_AddsACopyWithANewIdAndTheSameNodes()` - _(no documentation)_
- `public void Duplicate_APath_AddsACopy()` - _(no documentation)_
- `public void CutAndDelete_APath_RemoveIt()` - _(no documentation)_
- `public void Nudge_APath_MovesIt()` - _(no documentation)_
- `public void GroupAndUngroup_APathWithARectangle_KeepsThePath()` - _(no documentation)_
- `public void Arrange_BringToFrontAndSendToBack_ReorderAPath()` - _(no documentation)_
- `public void HideAndLock_APath_ChangeItsFlags()` - _(no documentation)_
- `public void Eyedropper_OnAPath_TakesItsFill()` - _(no documentation)_
- `public void PenToSaveAndExport_ADrawnPath_SurvivesTheFileAndShowsInTheSvg()` - _(no documentation)_
- `public void UndoAndRedo_OfEveryPenStep_RestoreThePath()` - _(no documentation)_

## PathEditorBackgroundTests (class)

`public class PathEditorBackgroundTests`

Source: `tests/PressToShape.App.Tests/PathEditorBackgroundTests.cs:15-206`

_(no documentation)_

**Members**

- `public Task BooleanAsync_AboveTheLimit_IsBusyUntilTheWorkEndsThenAppliesOnce()` - _(no documentation)_
- `public Task BooleanAsync_BelowTheLimit_RunsInlineWithoutBusyState()` - _(no documentation)_
- `public Task BooleanAsync_DocumentChangedWhileRunning_DropsTheResult()` - _(no documentation)_
- `public Task BooleanAsync_EmptyResultInTheBackground_ShowsTheMessageAndIsNoLongerBusy()` - _(no documentation)_
- `public Task BooleanAsync_RunnerThrows_IsNoLongerBusyAndTheExceptionReachesTheCaller()` - _(no documentation)_
- `public Task BooleanAsync_WithTheDefaultBackgroundRunner_ProducesTheSameResult()` - _(no documentation)_
- `public void CanBoolean_WhileADragIsInProgress_IsFalse()` - _(no documentation)_
- `public Task StatusBar_WhileAnOperationRuns_ShowsTheBusyTextAndRaisesChanges()` - _(no documentation)_
- `public void StatusBar_WithoutPathEditing_IsNeverBusy()` - _(no documentation)_

## PathEditorConvertReverseTests (class)

`public class PathEditorConvertReverseTests`

Source: `tests/PressToShape.App.Tests/PathEditorConvertReverseTests.cs:10-187`

_(no documentation)_

**Members**

- `public void CanConvert_RectangleSelected_IsTrue_AndNothingOrOnlyAPathIsFalse()` - _(no documentation)_
- `public void CanConvert_SelectedGroupWithAnEllipse_IsTrue_AndLockedOrHiddenShapesAreFalse()` - _(no documentation)_
- `public void CanConvertAndCanReverse_WhileADragIsInProgress_AreFalse()` - _(no documentation)_
- `public void CanReverse_PathSelected_IsTrue_AndRectangleOrNothingIsFalse()` - _(no documentation)_
- `public void ConvertToPath_IsOneNamedStep_KeepsTheSelection_AndUndoBringsTheRectangleBack()` - _(no documentation)_
- `public void ConvertToPath_WhenItCannotRun_RecordsNoStep()` - _(no documentation)_
- `public void ReverseDirection_IsOneNamedStep_KeepsTheSelection_AndUndoRestoresThePath()` - _(no documentation)_
- `public void ReverseDirection_WhenItCannotRun_RecordsNoStep()` - _(no documentation)_
- `public void Shell_TheMenuCommands_AreTheShellCommands_AndRunTheOperations()` - _(no documentation)_

## PathEditorTests (class)

`public class PathEditorTests`

Source: `tests/PressToShape.App.Tests/PathEditorTests.cs:14-297`

_(no documentation)_

**Members**

- `public Task StrokeToPathAsync_StrokedShape_ReplacesItInOneStepAndSelectsIt()` - _(no documentation)_
- `public void CanStrokeToPath_NoStrokeOrNothingSelected_IsFalse()` - _(no documentation)_
- `public void CanBoolean_TwoRectanglesSelected_IsTrue()` - _(no documentation)_
- `public void CanBoolean_NothingOrOneShapeSelected_IsFalseForEveryCommand()` - _(no documentation)_
- `public void CanBoolean_GroupInTheSelection_IsFalse()` - _(no documentation)_
- `public void CanBoolean_OpenPath_IsFalseButCombineIsTrue()` - _(no documentation)_
- `public void CanBoolean_HiddenOrLockedShape_IsFalse()` - _(no documentation)_
- `public void CanBreakApart_CompoundPathSelected_IsTrueAndSinglePathIsFalse()` - _(no documentation)_
- `public Task BooleanAsync_Success_IsOneStepWithTheMatchingNameAndSelectsTheResult(PathOperationType type, HistoryStepType step)` - _(no documentation)_
- `public Task BooleanAsync_ThenUndo_RestoresOperandsAndSelection()` - _(no documentation)_
- `public Task BooleanAsync_ThenUndoAndRedo_ReselectsTheResult()` - _(no documentation)_
- `public Task BooleanAsync_EmptyResult_ChangesNothingAndShowsTheMessage()` - _(no documentation)_
- `public Task BooleanAsync_WhenItCannotRun_DoesNothingAndShowsNoMessage()` - _(no documentation)_
- `public Task CombineAsync_TwoShapes_IsOneCombineStepAndSelectsTheResult()` - _(no documentation)_
- `public Task BreakApartAsync_CompoundPath_IsOneStepAndSelectsThePieces()` - _(no documentation)_
- `public Task BreakApartAsync_TwoCompoundPathsAndAPlainOne_SplitsOnlyTheCompoundOnes()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## PathEditorTextTests (class)

`public class PathEditorTextTests`

Source: `tests/PressToShape.App.Tests/PathEditorTextTests.cs:11-216`

_(no documentation)_

**Members**

- `public void CanConvertText_TextSelected_IsTrue_NothingRectangleOrEmptyTextIsFalse()` - _(no documentation)_
- `public void CanConvertText_LockedHiddenOrWithoutAnOutliner_IsFalse()` - _(no documentation)_
- `public void CanConvertText_TextInASelectedGroup_IsTrue()` - _(no documentation)_
- `public void CanConvert_TextSelected_IsTrue()` - _(no documentation)_
- `public void ConvertTextToPath_ReplacesTheTextByAPathAsOneStep_AndKeepsTheSelection()` - _(no documentation)_
- `public void ConvertTextToPath_Undo_BringsTheTextBack()` - _(no documentation)_
- `public void ConvertTextToPath_NothingToConvert_DoesNothing()` - _(no documentation)_
- `public void ConvertToPath_TextAndRectangle_ConvertsBothAsOneConvertToPathStep()` - _(no documentation)_
- `public void ConvertToPath_OnlyAText_IsAConvertTextToPathStep()` - _(no documentation)_
- `public void BooleanAndCombine_TextAmongTheSelection_AreDisabled()` - _(no documentation)_
- `public void BooleanAndCombine_TextInsideASelectedGroup_AreDisabled()` - _(no documentation)_
- `public void Shell_TheTextCommand_IsDisabledWithoutATextAndConvertsTheSelectedText()` - _(no documentation)_

## PathOutlineTests (class)

`public class PathOutlineTests`

Source: `tests/PressToShape.App.Tests/PathOutlineTests.cs:8-104`

_(no documentation)_

**Members**

- `public void Commands_OpenLines_MoveThenLinesAndNoClose()` - _(no documentation)_
- `public void Commands_ClosedLines_EndsWithCloseAndNoRedundantClosingLine()` - _(no documentation)_
- `public void Commands_SegmentWithHandles_IsACubicWithTheHandlePoints()` - _(no documentation)_
- `public void Commands_OnlyOneHandle_UsesTheAnchorForTheMissingOne()` - _(no documentation)_
- `public void Commands_ClosedPathWithACurvedClosingSegment_WritesTheCurveBeforeClose()` - _(no documentation)_
- `public void Commands_Origin_MovesEveryPoint()` - _(no documentation)_
- `public void Commands_NullPath_Throws()` - _(no documentation)_
- `public void ScreenPathNode_HasInAndHasOut_NeedBothNumbers()` - _(no documentation)_

## PathPointTargetsTests (class)

`public sealed class PathPointTargetsTests`

Source: `tests/PressToShape.App.Tests/PathPointTargetsTests.cs:12-240`

_(no documentation)_

**Members**

- `public void Middle_OfAStraightSegment()` - _(no documentation)_
- `public void Middle_OfACurve_IsThePointAtHalfTheParameter()` - _(no documentation)_
- `public void Middles_OfAllSegmentsOfAPolyline()` - _(no documentation)_
- `public void Crossing_OfTwoLines()` - _(no documentation)_
- `public void Crossing_OfALineAndACurve()` - _(no documentation)_
- `public void Crossing_OfTwoSegmentsOfTheSamePath()` - _(no documentation)_
- `public void NoCrossing_ForParallelTouchingAndNeighbouringSegments()` - _(no documentation)_
- `public void RadiusLimit_OnlyNearSegmentsGiveTargets()` - _(no documentation)_
- `public void Build_RecordsTheCenterAndRadius()` - _(no documentation)_
- `public void ExcludedPaths_HiddenPathsAndHiddenLayers_GiveNothing()` - _(no documentation)_
- `public void RectanglesAndEllipses_GiveNoTargets()` - _(no documentation)_
- `public void PathsInGroups_Count_UnlessTheGroupIsHidden()` - _(no documentation)_
- `public void RotatedPaths_UseTheirPositionsOnTheScreen()` - _(no documentation)_
- `public void Nearest_WithinTheToleranceOnBothAxes()` - _(no documentation)_
- `public void Nearest_ASegmentMiddleBeatsACrossingAtTheSameDistance()` - _(no documentation)_
- `public void Nearest_TheNearerOfTwo()` - _(no documentation)_
- `public void BadInput_GivesNothing()` - _(no documentation)_
- `public void ThreeHundredSegments_BuildQuickly()` - _(no documentation)_
- `public void MoreThanTheLimitOfSegments_StillGivesTheMiddlesButNoCrossings()` - _(no documentation)_

## PenDrawingTests (class)

`public class PenDrawingTests`

Source: `tests/PressToShape.App.Tests/PenDrawingTests.cs:8-462`

_(no documentation)_

**Members**

- `public void Press_OnEmptyPath_AddsACornerNode()` - _(no documentation)_
- `public void Click_SeveralTimes_AddsCornerNodesInOrder()` - _(no documentation)_
- `public void Drag_AfterPress_MakesASmoothNodeWithMirroredHandles()` - _(no documentation)_
- `public void Drag_ShorterThanTheThreshold_LeavesACorner()` - _(no documentation)_
- `public void Drag_BackToTheNode_RemovesTheHandlesAgain()` - _(no documentation)_
- `public void Drag_ZeroLengthWithZeroThreshold_LeavesACorner()` - _(no documentation)_
- `public void Drag_WithoutAPress_DoesNothing()` - _(no documentation)_
- `public void Drag_OnlyChangesTheNodeThatWasJustAdded()` - _(no documentation)_
- `public void PreviewShape_OneNodeAndNoPointer_IsNull()` - _(no documentation)_
- `public void PreviewShape_NodeAndPointerWithoutHandle_IsALine()` - _(no documentation)_
- `public void PreviewShape_LastNodeWithAnOutHandle_IsACurve()` - _(no documentation)_
- `public void PreviewShape_WhileTheButtonIsDown_ShowsOnlyTheNodes()` - _(no documentation)_
- `public void Press_OnTheFirstNodeOfThree_Closes()` - _(no documentation)_
- `public void Press_OnTheFirstNodeOfTwo_AddsANodeInstead()` - _(no documentation)_
- `public void Press_OnTheLastNode_FinishesWithoutAddingANode()` - _(no documentation)_
- `public void Press_OnTheOnlyNode_FinishesAndFinishGivesNothing()` - _(no documentation)_
- `public void Hover_NearTheFirstNodeOfThree_HighlightsIt()` - _(no documentation)_
- `public void Hover_NearTheFirstNodeOfTwo_DoesNotHighlight()` - _(no documentation)_
- `public void Finish_Open_ReturnsAPathWithTheNodes()` - _(no documentation)_
- `public void Finish_Closed_ReturnsAClosedPath()` - _(no documentation)_
- `public void Finish_KeepsTheHandlesOfSmoothNodes()` - _(no documentation)_
- `public void Discard_AfterDrawing_EmptiesEverything()` - _(no documentation)_
- `public void Begin_WithExistingNodes_ContinuesAfterTheLastOne()` - _(no documentation)_
- `public void Begin_PressOnItsLastNode_FinishesWithTheExistingNodes()` - _(no documentation)_
- `public void Begin_AfterEarlierDrawing_ReplacesTheOldNodes()` - _(no documentation)_
- `public void Overlay_AfterNodes_ListsThemWithTheirHandles()` - _(no documentation)_
- `public void AbortPress_AfterAPress_TakesBackTheNodeThatWasAdded()` - _(no documentation)_
- `public void AbortPress_WithoutAPress_DoesNothing()` - _(no documentation)_
- `public void PreviewShape_PointerExactlyOnTheLastNode_IsNull()` - _(no documentation)_
- `public void Press_AddsACornerNode()` - _(no documentation)_
- `public void Drag_BeyondTheThreshold_MakesASymmetricNode()` - _(no documentation)_
- `public void Drag_BackUnderTheThreshold_IsACornerAgain()` - _(no documentation)_
- `public void Finish_KeepsTheTypesOfTheNodes()` - _(no documentation)_
- `public void Begin_WithTypedNodes_KeepsTheirTypesThroughFinish()` - _(no documentation)_

## PenOnlySwitchTests (class)

`public class PenOnlySwitchTests`

Source: `tests/PressToShape.App.Tests/PenOnlySwitchTests.cs:9-51`

_(no documentation)_

**Members**

- `public void Apply_WithoutTouchingTheSwitch_DecidesNothing()` - _(no documentation)_
- `public void Apply_WithTheSwitchOn_StoresIt()` - _(no documentation)_
- `public void StatusBar_AndPreferences_ShowTheSameState()` - _(no documentation)_

## PenPreferencesTests (class)

`public class PenPreferencesTests`

Source: `tests/PressToShape.App.Tests/PenPreferencesTests.cs:8-55`

_(no documentation)_

**Members**

- `public void New_WithoutAStoredValue_IsOffAndUndecided()` - _(no documentation)_
- `public void New_WithADamagedValue_IsUndecided()` - _(no documentation)_
- `public void Decide_No_IsStoredThoughNothingVisiblyChanges()` - _(no documentation)_
- `public void PenOnly_SetToTheValueThatShows_DecidesNothing()` - _(no documentation)_

## PenQuestionTests (class)

`public class PenQuestionTests`

Source: `tests/PressToShape.App.Tests/PenQuestionTests.cs:9-53`

_(no documentation)_

**Members**

- `public Task TakesPenPress_Answered_StoresTheChoiceAndAsksNoMore(bool yes)` - _(no documentation)_
- `public Task TakesPenPress_Dismissed_AsksAgainOnlyInTheNextRun()` - _(no documentation)_
- `public void TakesPenPress_AfterTheSwitchWasUsed_DoesNotAsk()` - _(no documentation)_

## PictureImporterTests (class)

`public class PictureImporterTests`

Source: `tests/PressToShape.App.Tests/PictureImporterTests.cs:11-102`

_(no documentation)_

**Members**

- `public Task ImportAsync_SmallUprightPicture_KeepsItsBytes(SKEncodedImageFormat encoded, PictureFormat format)` - _(no documentation)_
- `public Task ImportAsync_TurnedPhoto_IsStoredUprightWithoutItsData(int orientation, int width, int height, bool right, bool bottom)` - _(no documentation)_
- `public Task ImportAsync_LargePicture_IsScaledDown(SKEncodedImageFormat format, int width, int height, int storedWidth, int storedHeight)` - _(no documentation)_
- `public Task ImportAsync_OtherOrDamagedContent_GivesTheReason()` - _(no documentation)_

## PlacementSessionTests (class)

`public class PlacementSessionTests`

Source: `tests/PressToShape.App.Tests/PlacementSessionTests.cs:10-172`

_(no documentation)_

**Members**

- `public PlacementSessionTests()` - _(no documentation)_
- `public void Lasso_LetsThePixelsFloat_WithoutChangingTheDocument()` - _(no documentation)_
- `public void Drag_Inside_MovesIt_AndEnterOfTheBarRecordsOneStep()` - _(no documentation)_
- `public void Drag_OnACorner_Resizes()` - _(no documentation)_
- `public void Placement_IsPlaced(string how)` - _(no documentation)_
- `public void Cancel_PutsThePixelsBack()` - _(no documentation)_
- `public void Undo_WhileFloating_OnlyDropsTheSelection()` - _(no documentation)_
- `public void CanUndo_WhileFloating_IsTrueWithoutAnyStep()` - _(no documentation)_
- `public void Confirm_WithoutAMove_RecordsNothing()` - _(no documentation)_
- `public void Delete_RemovesThePixels_AsOneStep()` - _(no documentation)_
- `public void Snapshot_WhileFloating_KeepsThePixels()` - _(no documentation)_

## PoEntry (record)

`internal sealed record PoEntry : IEquatable<PoEntry>`

Source: `tests/PressToShape.App.Tests/PoFile.cs:8-8`

One translation entry of a .po file.

**Members**

- `public PoEntry(string? Context, string Id, string Translation, bool IsFuzzy)` - One translation entry of a .po file.
- `public string? Context { get; init; }` - _(no documentation)_
- `public string Id { get; init; }` - _(no documentation)_
- `public bool IsFuzzy { get; init; }` - _(no documentation)_
- `public string Translation { get; init; }` - _(no documentation)_

## PoFile (class)

`internal static class PoFile`

Source: `tests/PressToShape.App.Tests/PoFile.cs:14-145`

A small reader for gettext .po files, so tests can check translations without the msgfmt tool. It supports message contexts, multi-line strings, escapes and the fuzzy flag. The header entry (empty id) is skipped.

**Members**

- `public IReadOnlyList<PoEntry> Read(string path)` - _(no documentation)_
- `public IReadOnlyList<PoEntry> Parse(string text)` - _(no documentation)_

## PoFileTests (class)

`public class PoFileTests`

Source: `tests/PressToShape.App.Tests/PoFileTests.cs:6-62`

_(no documentation)_

**Members**

- `public void Parse_ReadsEntries_WithContext_AndSkipsTheHeader()` - _(no documentation)_
- `public void Parse_JoinsMultiLineStrings_AndResolvesEscapes()` - _(no documentation)_
- `public void Parse_MarksFuzzyEntries()` - _(no documentation)_
- `public void Parse_IgnoresObsoleteEntries()` - _(no documentation)_
- `public void Parse_EntryWithoutTranslation_HasAnEmptyTranslation()` - _(no documentation)_

## PressPositionTests (class)

`public class PressPositionTests`

Source: `tests/PressToShape.App.Tests/PressPositionTests.cs:7-85`

_(no documentation)_

**Members**

- `public void IsWithin_MeasuresFromTheEdge(double x, double y, bool expected)` - _(no documentation)_
- `public void PressPosition_FollowsAPress_AndGoesOnRelease()` - _(no documentation)_
- `public void PressPosition_FollowsTheBrush_WhosePositionsArriveTogether()` - _(no documentation)_
- `public void PressPosition_AfterCancel_IsNone()` - _(no documentation)_
- `public void PressPosition_WhenASecondFingerStartsAGesture_IsNone()` - _(no documentation)_
- `public void PressPosition_WithoutAPress_IsNoneWhileThePointerMoves()` - _(no documentation)_

## PropertiesOpacitySliderTests (class)

`public class PropertiesOpacitySliderTests`

Source: `tests/PressToShape.App.Tests/PropertiesOpacitySliderTests.cs:9-93`

_(no documentation)_

**Members**

- `public void SliderValue_FollowsTheShapes()` - _(no documentation)_
- `public void ADragWithManyChanges_IsOneChangeOpacityStep_AndPreviewsLive()` - _(no documentation)_
- `public void ChangesWithoutADragStart_AreIgnored_AndAnUnchangedDragMakesNoStep()` - _(no documentation)_
- `public void ValuesAreClamped_AndNonFiniteValuesIgnored()` - _(no documentation)_
- `public void NothingSelected_NoDragStarts()` - _(no documentation)_

## PropertiesSectionsTests (class)

`public class PropertiesSectionsTests`

Source: `tests/PressToShape.App.Tests/PropertiesSectionsTests.cs:8-95`

_(no documentation)_

**Members**

- `public void For_SelectTool_ShowsTransformAppearanceAlignPathOperationsAndQuickActions()` - _(no documentation)_
- `public void For_DirectSelect_ShowsTheSelectionSectionsAndAlsoPathAndNode()` - _(no documentation)_
- `public void For_ShapeTools_ShowAppearanceOnly()` - _(no documentation)_
- `public void For_TextTool_ShowsAppearanceAndText()` - _(no documentation)_
- `public void For_Pen_ShowsAppearanceAndPath()` - _(no documentation)_
- `public void For_NodeTool_ShowsAppearancePathAndNode()` - _(no documentation)_
- `public void For_ToolWithoutProperties_ShowsNothing()` - _(no documentation)_
- `public void For_EveryTool_IsDefinedAndShowsPathForPenDirectSelectAndNode_AndNodeForDirectSelectAndNode()` - _(no documentation)_
- `public void For_EveryTool_ShowsTheCornersSectionOnlyForSelectAndDirectSelect()` - _(no documentation)_
- `public void For_EveryTool_ShowsThePathOperationsSectionOnlyForSelectAndDirectSelect()` - _(no documentation)_
- `public void For_UndefinedTool_Throws()` - _(no documentation)_

## PropertiesTextTests (class)

`public class PropertiesTextTests`

Source: `tests/PressToShape.App.Tests/PropertiesTextTests.cs:13-405`

_(no documentation)_

**Members**

- `public void ShowText_SelectToolWithoutATextSelected_IsHidden()` - _(no documentation)_
- `public void ShowText_SelectToolWithATextSelected_IsShown()` - _(no documentation)_
- `public void ShowText_SelectToolWithARectangleSelected_IsHidden()` - _(no documentation)_
- `public void ShowText_TextToolWithNothingSelected_IsShown()` - _(no documentation)_
- `public void ShowText_FollowsTheTool()` - _(no documentation)_
- `public void Values_SingleText_ShowItsFormat()` - _(no documentation)_
- `public void Values_TextsThatDiffer_AreMixed()` - _(no documentation)_
- `public void Values_TextsThatAgree_AreNotMixed()` - _(no documentation)_
- `public void FontSize_Typed_ChangesTheTextAsOneStepAndMeasuresAPointText()` - _(no documentation)_
- `public void FontSize_AreaText_KeepsItsBox()` - _(no documentation)_
- `public void FontSize_InvalidInput_ChangesNothingAndComesBack(string typed)` - _(no documentation)_
- `public void LineSpacingAndLetterSpacing_Typed_ChangeTheText()` - _(no documentation)_
- `public void LineSpacing_OutOfRange_IsRefused()` - _(no documentation)_
- `public void BoldAndItalic_Set_ChangeTheTextAndKeepTheOtherFlag()` - _(no documentation)_
- `public void Alignment_Command_ChangesTheTextAndTheToggles()` - _(no documentation)_
- `public void SelectedFont_Chosen_ChangesTheFontOfEverySelectedText()` - _(no documentation)_
- `public void SelectedFont_SetToNull_DoesNothing()` - _(no documentation)_
- `public void FontFamilies_FontNotInstalled_IsListedAndMarked()` - _(no documentation)_
- `public void FontFamilies_InstalledFont_HasNoExtraEntry()` - _(no documentation)_
- `public void TextTool_NothingSelected_ControlsShowAndSetTheDefaultsForTheNextText()` - _(no documentation)_
- `public void Change_LockedText_IsNotChanged()` - _(no documentation)_
- `public void Change_SameValue_MakesNoStep()` - _(no documentation)_
- `public void Change_UndoRestoresTheFormatAndTheControls()` - _(no documentation)_
- `public void FontsWithoutACatalog_GiveAnEmptyListButStillShowAMissingFont()` - _(no documentation)_
- `public void FontFamilies_IsTheSameCollectionAfterChanges_SoTheBoxCanFollowIt()` - _(no documentation)_

## PropertiesViewColorTests (class)

`public class PropertiesViewColorTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewColorTests.cs:20-168`

_(no documentation)_

**Members**

- `public void Swatches_HaveACheckerboardBehindTheColor()` - _(no documentation)_
- `public void NothingSelected_ColorControlsAndStrokeWidthAreEnabled_OpacityIsNot()` - _(no documentation)_
- `public void ShiftClickOnASwatch_AppliesItToTheStroke_AndAPlainClickToTheFill()` - _(no documentation)_
- `public void TheApp_IncludesTheColorPickerTheme()` - _(no documentation)_
- `public void TheColorPicker_WithTheAppsStyles_HasASize()` - _(no documentation)_
- `public void EnterInThePicker_OnAShapeWithoutStroke_AppliesTheShownColor()` - _(no documentation)_
- `public void TypedHexColor_IsAppliedAsOneStep_ByEnterOrByClosingThePicker(bool enter)` - _(no documentation)_

## PropertiesViewCornersTests (class)

`public class PropertiesViewCornersTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewCornersTests.cs:17-132`

_(no documentation)_

**Members**

- `public void CornersSection_OneRectangleSelected_ShowsTheFiveFieldsAndTheToggle()` - _(no documentation)_
- `public void CornersSection_AnEllipseSelected_IsHidden()` - _(no documentation)_
- `public void CornersSection_Fields_ShowTheRadiiAndTheLinkedFieldIsEmptyWhenTheyDiffer()` - _(no documentation)_
- `public void CornersSection_ViewModelChange_UpdatesTheText()` - _(no documentation)_
- `public void CornersSection_LinkToggle_IsBoundToTheSharedState()` - _(no documentation)_
- `public void CornersSection_OnTheTabletLayout_IsStillShown()` - _(no documentation)_

## PropertiesViewMaskButtonTests (class)

`public class PropertiesViewMaskButtonTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewMaskButtonTests.cs:12-42`

_(no documentation)_

**Members**

- `public void MaskButton_OpensTheMaskCommandsOfTheShell()` - _(no documentation)_

## PropertiesViewModelBrushTests (class)

`public sealed class PropertiesViewModelBrushTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelBrushTests.cs:9-57`

_(no documentation)_

**Members**

- `public void ShowBrush_FollowsTheTool(int tool, bool expected)` - _(no documentation)_
- `public void Fields_Edited_ChangeTheSettingsAndNotTheDocument()` - _(no documentation)_
- `public void StepBrushWidth_ChangesTheBrushWidthOnly()` - _(no documentation)_
- `public void StepBrushWidth_OtherTool_DoesNothing()` - _(no documentation)_

## PropertiesViewModelCornersTests (class)

`public class PropertiesViewModelCornersTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelCornersTests.cs:11-314`

_(no documentation)_

**Members**

- `public void ShowCorners_OneRectangleWithSelectAndDirectSelect_IsTrue()` - _(no documentation)_
- `public void ShowCorners_OtherTools_IsFalse()` - _(no documentation)_
- `public void ShowCorners_ChangingTheTool_UpdatesTheFlag()` - _(no documentation)_
- `public void ShowCorners_EllipsePathTwoShapesOrGroup_IsFalse()` - _(no documentation)_
- `public void ShowCorners_NothingSelected_IsFalse()` - _(no documentation)_
- `public void Fields_ShowTheEffectiveRadii()` - _(no documentation)_
- `public void LinkedField_AllRadiiEqual_ShowsTheValue()` - _(no documentation)_
- `public void LinkedField_RadiiDiffer_IsMixedAndEmpty()` - _(no documentation)_
- `public void LinkedField_Entry_SetsAllFourRadiiAsOneStep()` - _(no documentation)_
- `public void CornerField_WithTheToggleOn_SetsAllFour()` - _(no documentation)_
- `public void CornerField_WithTheToggleOff_SetsOnlyThatCorner()` - _(no documentation)_
- `public void LinkedField_WithTheToggleOff_StillSetsAllFour()` - _(no documentation)_
- `public void LinkCorners_SharesTheStateWithTheEditorState()` - _(no documentation)_
- `public void Entry_AboveTheLimit_IsLimitedAndTheFieldShowsTheLimitedValue()` - _(no documentation)_
- `public void Entry_AboveTheLimitWhenAlreadyAtTheLimit_ShowsTheLimitedValueAndMakesNoStep()` - _(no documentation)_
- `public void Entry_InvalidText_RevertsWithoutAStep(string text)` - _(no documentation)_
- `public void Entry_ThenUndo_PutsAllRadiiBack()` - _(no documentation)_
- `public void Fields_FollowAChangeOfTheDocumentLikeADrag()` - _(no documentation)_
- `public void Fields_AfterAResize_ShowTheLimitedRadius()` - _(no documentation)_
- `public void ShowCorners_RectangleThatGetsLocked_IsHiddenBecauseALockedShapeIsNotSelected()` - _(no documentation)_
- `public void CommitPendingEdits_TypedRadius_IsApplied()` - _(no documentation)_
- `public void ChangingTheRadius_DoesNotChangeThePositionOrSizeOrSelection()` - _(no documentation)_

## PropertiesViewModelDragTests (class)

`public sealed class PropertiesViewModelDragTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelDragTests.cs:10-101`

_(no documentation)_

**Members**

- `public void SliderDrag_StrokeWidthWithASelection_IsOneStep()` - _(no documentation)_
- `public void SliderDrag_StrokeWidthWithoutASelection_SetsTheDefault()` - _(no documentation)_
- `public void SliderDrag_BrushWidthWithASelectedLine_ChangesBothAsOneStep()` - _(no documentation)_
- `public void SliderDrag_BrushSettingsWithoutALine_ChangeOnlyTheBrush()` - _(no documentation)_
- `public void BrushColor_WithASelectedLine_ColorsTheLineAndTheNextStroke()` - _(no documentation)_

## PropertiesViewModelLiveShapeTests (class)

`public class PropertiesViewModelLiveShapeTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelLiveShapeTests.cs:14-194`

_(no documentation)_

**Members**

- `public void SelectedLiveShape_ShowsItsAppearanceAndNoMode()` - _(no documentation)_
- `public void SelectedChild_ShowsTheModeAndHidesTheAppearance()` - _(no documentation)_
- `public void SelectedBottomChild_ShowsTheModeDisabled()` - _(no documentation)_
- `public void FirstChildHidden_TheNextVisibleChildIsTheBottomOne()` - _(no documentation)_
- `public Task SetLiveModeCommand_ChangesTheChildAsOneStepAndKeepsTheSelection()` - _(no documentation)_
- `public void SelectedLiveShapeWithEmptyResult_ShowsTheHint()` - _(no documentation)_
- `public void SelectedLiveShapeWithAResult_ShowsNoHint()` - _(no documentation)_
- `public void HintFollowsAnEditThatMakesTheResultEmpty()` - _(no documentation)_
- `public void NothingSelected_ShowsNoLiveShapeSection()` - _(no documentation)_
- `public void PlainShape_ShowsNoLiveShapeSection()` - _(no documentation)_
- `public void ModeIsEnabledAgainWhenADragEnds()` - _(no documentation)_

## PropertiesViewModelNodeTests (class)

`public class PropertiesViewModelNodeTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelNodeTests.cs:14-313`

_(no documentation)_

**Members**

- `public void ShowNode_AndTheTypeTools_FollowTheTool(string tool, bool showNode, bool showTypeTools)` - _(no documentation)_
- `public void ShowNode_ChangingTheTool_RaisesPropertyChanged()` - _(no documentation)_
- `public void NodeFields_OneSelectedNode_ShowItsPosition()` - _(no documentation)_
- `public void NodeFields_NoneOrSeveralSelectedNodes_AreDisabled()` - _(no documentation)_
- `public void NodeX_Typed_MovesTheNodeAsOneStep()` - _(no documentation)_
- `public void NodeY_Typed_MovesTheNodeAndTheFieldShowsTheNewValue()` - _(no documentation)_
- `public void NodeFields_TwoTypedEdits_AreTwoSteps()` - _(no documentation)_
- `public void NodeFields_RotatedPath_ShowAndSetThePositionOnTheScreen()` - _(no documentation)_
- `public void TypeFlags_OneNode_MarkItsType()` - _(no documentation)_
- `public void TypeFlags_SeveralNodesOfTheSameType_MarkIt_AndMixedNodesMarkNone()` - _(no documentation)_
- `public void TypeCommands_EachChangesTheTypeAsOneStep()` - _(no documentation)_
- `public void TypeCommands_AreDisabledWithoutSelectedNodes()` - _(no documentation)_
- `public void SegmentCommands_AreEnabledOnlyForTwoNeighboringNodes()` - _(no documentation)_
- `public void SegmentCommands_ChangeTheSegmentAsOneStep()` - _(no documentation)_
- `public void Values_AfterUndo_FollowTheDocument()` - _(no documentation)_
- `public void Properties_RaisePropertyChanged_WhenTheNodeSelectionChanges()` - _(no documentation)_
- `public void CommitPendingEdits_AppliesATypedNodeValue()` - _(no documentation)_
- `public void TypeCommand_OnARectangleCorner_ConvertsItInOneStep()` - _(no documentation)_

## PropertiesViewModelPathOperationsTests (class)

`public class PropertiesViewModelPathOperationsTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelPathOperationsTests.cs:12-170`

_(no documentation)_

**Members**

- `public void ShowPathOperations_SelectTool_NeedsTwoOrMoreSelected(int selected, bool expected)` - _(no documentation)_
- `public void ShowPathOperations_TwoSelected_DependsOnTheTool(int tool, bool expected)` - _(no documentation)_
- `public void ShowPathOperations_WhenTheSelectionCountChanges_RaisesPropertyChanged()` - _(no documentation)_
- `public void ShowPathOperations_WhenTheToolChanges_RaisesPropertyChanged()` - _(no documentation)_
- `public void IsPathOperationsExpanded_Default_IsTrue()` - _(no documentation)_
- `public void PathOperations_WithoutCommands_CannotRun()` - _(no documentation)_
- `public void PathOperations_WithCommands_AreTheSameInstances()` - _(no documentation)_
- `public void Shell_PathOperationsAreTheShellCommands_AndOneRunIsOneUnionStep()` - _(no documentation)_
- `public void Shell_WithAGroupSelected_NoPathOperationCanRun()` - _(no documentation)_

## PropertiesViewModelPathTests (class)

`public class PropertiesViewModelPathTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelPathTests.cs:10-280`

_(no documentation)_

**Members**

- `public void SelectingAPath_ShowsThePathSectionEvenWithTheSelectTool()` - _(no documentation)_
- `public void SelectingARectangle_DoesNotShowThePathSection()` - _(no documentation)_
- `public void ThePenTool_ShowsThePathSectionWithoutASelection()` - _(no documentation)_
- `public void ToolsWithoutProperties_ShowNoPathSectionEvenForAPath()` - _(no documentation)_
- `public void ThePathInsideAGroup_CountsAsSelected()` - _(no documentation)_
- `public void Values_OfASinglePath_ShowItsState()` - _(no documentation)_
- `public void Values_OfMixedPaths_SetNeitherChoice()` - _(no documentation)_
- `public void ClosePath_OpenPath_ClosesItAsOneStep()` - _(no documentation)_
- `public void OpenPath_ClosedPath_OpensIt()` - _(no documentation)_
- `public void ClosePath_PathWithACurvedClosingSegment_GrowsTheBoxToTheCurve()` - _(no documentation)_
- `public void ClosePath_RotatedPath_KeepsTheNodesWhereTheyAre()` - _(no documentation)_
- `public void FillRuleCommands_ChangeTheRuleAsOneStep()` - _(no documentation)_
- `public void Commands_ThatChangeNothing_MakeNoStep()` - _(no documentation)_
- `public void Commands_OnAMixedSelection_ChangeThePathsOnly()` - _(no documentation)_
- `public void Commands_OnSeveralPaths_ApplyToAllInOneStep()` - _(no documentation)_
- `public void Commands_AreDisabledWithoutAPath()` - _(no documentation)_
- `public void Values_AfterUndo_FollowTheDocument()` - _(no documentation)_
- `public void PropertyChanged_WhenTheSelectionChanges_IsRaisedForThePathValues()` - _(no documentation)_

## PropertiesViewModelTests (class)

`public class PropertiesViewModelTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelTests.cs:13-1011`

_(no documentation)_

**Members**

- `public void SetStrokeDash_Selection_ChangesAllShapesInOneStep()` - _(no documentation)_
- `public void SetStrokeDash_Custom_StartsFromTheStyleOfEachShape_AndShowsMixedFields()` - _(no documentation)_
- `public void GapField_ChangesOnlyTheGapOfEachShape_InOneStep()` - _(no documentation)_
- `public void DashField_InvalidInput_KeepsThePreviousValue(string text)` - _(no documentation)_
- `public void SetStrokeDash_NothingSelected_SetsTheStyleOfTheNextShapes()` - _(no documentation)_
- `public void SetStrokeCap_Selection_ChangesAllShapesInOneStep()` - _(no documentation)_
- `public void StrokeJoin_ShapesDiffer_ShowsMixed()` - _(no documentation)_
- `public void SetStrokeJoin_NothingSelected_ChangesTheDefaultWithoutAStep()` - _(no documentation)_
- `public void CommitPendingEdits_AppliesOnlyTheFieldsBeingEdited_AsOneStepEach()` - _(no documentation)_
- `public void NothingSelected_DisablesEverything_AndShowsTheHeader()` - _(no documentation)_
- `public void NothingSelected_StrokeWidth_ShowsAndSetsThePresetWithoutAStep()` - _(no documentation)_
- `public void Selection_StrokeWidth_LeavesThePreset()` - _(no documentation)_
- `public void SwapColors_Selection_EachShapeSwapsItsOwnInOneStep()` - _(no documentation)_
- `public void ResetColors_Selection_RestoresTheStartColorsOnly()` - _(no documentation)_
- `public void SwapAndResetColors_NothingSelected_ChangeThePresetWithoutAStep()` - _(no documentation)_
- `public void ResetColors_AlreadyTheStartColors_MakesNoStep()` - _(no documentation)_
- `public void NothingSelected_ColorFieldsStayEnabled_AndShowTheDefaults()` - _(no documentation)_
- `public void NothingSelected_ColorEdit_ChangesTheDefaultsAndNotTheDocumentOrHistory()` - _(no documentation)_
- `public void NothingSelected_NoneAndSetColor_ChangeTheDefaults()` - _(no documentation)_
- `public void SelectedShapes_ColorEdit_LeavesTheDefaultsAlone()` - _(no documentation)_
- `public void ClearingTheSelection_ColorFieldsShowTheDefaultsAgain()` - _(no documentation)_
- `public void ColorEdit_ThatChangedTheColor_AddsItToTheRecentColorsOnce()` - _(no documentation)_
- `public void ColorEdit_WithoutChange_AndNone_AddNoRecentColor()` - _(no documentation)_
- `public void SetColor_AddsItToTheRecentColors_AndRaisesPropertyChanged()` - _(no documentation)_
- `public void OneShape_ShowsItsValues()` - _(no documentation)_
- `public void SeveralShapes_ShowTheirBox_RotationIsDisabled_AndDifferentValuesAreMixed()` - _(no documentation)_
- `public void MixedStrokeWidth_ShowsAnEmptyText()` - _(no documentation)_
- `public void Header_FollowsTheLanguage()` - _(no documentation)_
- `public void EditingPosition_MovesTheShape_AsOneChangePositionStep()` - _(no documentation)_
- `public void EditingPosition_OfSeveralShapes_MovesTheGroupBox()` - _(no documentation)_
- `public void EditingSize_ChangesTheShape_AsOneChangeSizeStep()` - _(no documentation)_
- `public void KeepProportions_ChangesTheOtherSideInTheSameRatio()` - _(no documentation)_
- `public void EditingRotation_SetsTheAngle_Normalized()` - _(no documentation)_
- `public void EditingStrokeWidthAndOpacity_AreOneStepEach_WithTheRightType()` - _(no documentation)_
- `public void EditingAMixedField_AppliesToAllShapes()` - _(no documentation)_
- `public void EqualValuesAndInvalidText_CreateNoStep_AndRevert()` - _(no documentation)_
- `public void FieldEdits_UndoAndRedo_RefreshTheFields()` - _(no documentation)_
- `public void GermanCulture_FormatsAndParsesWithAComma()` - _(no documentation)_
- `public void LanguageSwitch_ReformatsTheNumbers()` - _(no documentation)_
- `public void ADragPreview_RefreshesTheFields_InPlace()` - _(no documentation)_
- `public void AFieldBeingEdited_IsNotOverwrittenByARefresh()` - _(no documentation)_
- `public void ColorEdit_PreviewsLive_AndIsOneChangeFillStepWhenThePickerCloses()` - _(no documentation)_
- `public void Pick_WithASelection_SetsTheFieldAsOneStep_AndAddsARecentColor()` - _(no documentation)_
- `public void Pick_WithoutASelection_ChangesTheDefaultsOnly()` - _(no documentation)_
- `public void Pick_WithoutAColorOrCancelled_ChangesNothing()` - _(no documentation)_
- `public void Pick_OfTheColorAlreadySet_RecordsNoStep()` - _(no documentation)_
- `public void ColorPicker_ClosedWithoutAChange_RecordsNoStep()` - _(no documentation)_
- `public void MixedFill_OpeningAndClosingThePickerWithoutAPick_LeavesTheShapesAlone()` - _(no documentation)_
- `public void MixedFill_PickingAColor_SetsAllShapesAsOneStep()` - _(no documentation)_
- `public void MixedStroke_None_RemovesTheStrokeOfAllShapesAsOneStep()` - _(no documentation)_
- `public void StrokeColorEdit_IsAChangeStrokeStep_ForAllSelectedShapes()` - _(no documentation)_
- `public void ClosingThePickerWithoutAChange_MakesNoStep()` - _(no documentation)_
- `public void NoneAndColorOutsideThePicker_AreImmediateSteps()` - _(no documentation)_
- `public void ColorField_WithMixedFills_BecomesAColorOnTheFirstUpdate()` - _(no documentation)_
- `public void ResetTransform_IsOneStep_ClearsTheRotation_AndDisablesItself()` - _(no documentation)_
- `public void SelectionChanges_CreateNoSteps_AndSectionFlagsKeepWorking()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_
- `public void ActiveTool_Changes_RaisesPropertyChangedForEverySectionFlag()` - _(no documentation)_
- `public void Sections_SelectTool_ShowsAllButPath()` - _(no documentation)_
- `public void Sections_PenTool_ShowsAppearanceAndPathOnly()` - _(no documentation)_
- `public void Sections_ToolWithoutProperties_HidesEverythingAndShowsTheHint()` - _(no documentation)_
- `public void ActiveTool_Switched_KeepsExpansionAndFieldValues()` - _(no documentation)_

## PropertiesViewModelTransformTests (class)

`public class PropertiesViewModelTransformTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewModelTransformTests.cs:9-98`

_(no documentation)_

**Members**

- `public void AlignTargets_HaveTheSixEntriesInOrder()` - _(no documentation)_
- `public void AlignTargetChoice_FollowsThePreference()` - _(no documentation)_
- `public void AlignTargetChoice_Set_WritesThePreference()` - _(no documentation)_
- `public void AlignTargetChoice_PreferenceChanged_RaisesPropertyChanged()` - _(no documentation)_
- `public void AlignTargets_LanguageChanged_AreTranslated()` - _(no documentation)_
- `public void TransformCommands_Given_AreTheOnesOfTheShell()` - _(no documentation)_
- `public void TransformCommands_NotGiven_CannotRun()` - _(no documentation)_

## PropertiesViewNodeTests (class)

`public class PropertiesViewNodeTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewNodeTests.cs:16-207`

_(no documentation)_

**Members**

- `public void NodeSection_WithTheNodeTool_ShowsPositionTypeAndSegmentControls()` - _(no documentation)_
- `public void NodeSection_WithDirectSelect_ShowsThePositionButNotTheTypeAndSegmentButtons()` - _(no documentation)_
- `public void NodeSection_WithOtherTools_IsNotShown(string tool)` - _(no documentation)_
- `public void NodeSection_TheTypeButtonMarksTheTypeAndClickingSetsIt()` - _(no documentation)_
- `public void NodeSection_TheFieldsShowThePositionOfTheNode()` - _(no documentation)_
- `public void NodeSection_TheSegmentButtonsFollowTheSelectedNeighbors()` - _(no documentation)_
- `public void NodeSection_InTheTouchLayout_HasButtonsOfAtLeast48()` - _(no documentation)_
- `public void NodeSection_CanBeCollapsed()` - _(no documentation)_
- `public void NodeSection_InANarrowPanel_WrapsTheButtonsInsteadOfOverflowing()` - _(no documentation)_

## PropertiesViewPaletteMenuTests (class)

`public class PropertiesViewPaletteMenuTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewPaletteMenuTests.cs:13-51`

_(no documentation)_

**Members**

- `public void PaletteButton_OpensTheCommandsAndStoredPalettes(bool touch, double size)` - _(no documentation)_

## PropertiesViewPathOperationsTests (class)

`public class PropertiesViewPathOperationsTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewPathOperationsTests.cs:16-242`

_(no documentation)_

**Members**

- `public void TheSection_WithTwoSelected_SitsAfterAlignAndDistributeAndBeforeQuickActions()` - _(no documentation)_
- `public void TheSection_HasFiveButtonsInOrder_WithTooltipsThatMatchTheirNames()` - _(no documentation)_
- `public void TheSection_WithOneSelectedObject_IsHidden()` - _(no documentation)_
- `public void TheSection_WithThePenTool_IsHidden_AndAppearsAgainWithSelect()` - _(no documentation)_
- `public void TheButtons_WithTwoRectangles_AreEnabled_AndAUnionButtonRunsTheUnion()` - _(no documentation)_
- `public void TheButtons_WithTwoOpenPaths_BooleansAreDisabledAndCombineIsEnabled()` - _(no documentation)_
- `public void TheButtons_WithTheTouchSizes_AreAtLeast48()` - _(no documentation)_
- `public void QuickActions_AreIconButtonsWithTooltipsAndNames_InOrder()` - _(no documentation)_
- `public void QuickActions_GroupFollowsTheSelection_AndRunsTheGroupCommand()` - _(no documentation)_
- `public void QuickActions_WithTheTouchSizes_AreAtLeast48()` - _(no documentation)_

## PropertiesViewPathTests (class)

`public class PropertiesViewPathTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewPathTests.cs:16-121`

_(no documentation)_

**Members**

- `public void ThePathSection_WithoutAPath_ShowsTheHintAndNoChoices()` - _(no documentation)_
- `public void ThePathSection_WithASelectedPath_ShowsTheChoicesAndMarksTheOnesThatAreSet()` - _(no documentation)_
- `public void ThePathSection_ClickingAChoice_ChangesThePathAndMovesTheMark()` - _(no documentation)_
- `public void ThePathSection_InTheTouchLayout_HasButtonsOfAtLeast48()` - _(no documentation)_

## PropertiesViewTextTests (class)

`public class PropertiesViewTextTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewTextTests.cs:19-213`

_(no documentation)_

**Members**

- `public void TextSection_TextSelected_ShowsTheControls()` - _(no documentation)_
- `public void TextSection_NothingSelectedWithTheSelectTool_IsHidden()` - _(no documentation)_
- `public void TextSection_TextToolWithNothingSelected_IsShownWithTheDefaults()` - _(no documentation)_
- `public void FontSizeField_ShowsTheSizeAndCommitsAChange()` - _(no documentation)_
- `public void FontList_ShowsTheFontsAndTheOneOfTheText()` - _(no documentation)_
- `public void BoldToggle_Clicked_MakesTheTextBold()` - _(no documentation)_
- `public void AlignmentButton_Clicked_AlignsTheTextAndChecksOnlyThatButton()` - _(no documentation)_
- `public void TextSection_OnTheTabletLayout_UsesTouchSizes()` - _(no documentation)_
- `public void FontList_ChoosingAFontInTheBox_ChangesTheTextAndKeepsTheSelection()` - _(no documentation)_
- `public void FontList_ChoosingFontsOneAfterTheOther_DoesNotThrow()` - _(no documentation)_
- `public void FontList_LeavingAFontThatIsNotInstalled_ChangesTheTextAndDoesNotLoop()` - _(no documentation)_

## PropertiesViewTransformTests (class)

`public class PropertiesViewTransformTests`

Source: `tests/PressToShape.App.Tests/PropertiesViewTransformTests.cs:17-118`

_(no documentation)_

**Members**

- `public void Buttons_AreShownAndBoundToTheirCommand(string name, string command)` - _(no documentation)_
- `public void Buttons_OnTheTabletLayout_StayInsideThePanel()` - _(no documentation)_
- `public void AlignToDropdown_ShowsTheSixEntriesAndWritesThePreference()` - _(no documentation)_

## PropertiesWidthTests (class)

`public class PropertiesWidthTests`

Source: `tests/PressToShape.App.Tests/PropertiesWidthTests.cs:17-123`

_(no documentation)_

**Members**

- `public void ShowWidth_WithALine_FollowsTheTool(int tool, bool expected)` - _(no documentation)_
- `public void ShowWidth_NothingSelected_IsFalse()` - _(no documentation)_
- `public void Preset_SeveralShapes_ChangesThemInOneStep()` - _(no documentation)_
- `public void Preset_EvenOnARectangle_DoesNothing()` - _(no documentation)_
- `public void PointWidth_Typed_SetsTheFactorAsOneStep()` - _(no documentation)_
- `public void View_ShowsThePresetsAndThePointField(bool touch)` - _(no documentation)_

## RadiusHandlesTests (class)

`public class RadiusHandlesTests`

Source: `tests/PressToShape.App.Tests/RadiusHandlesTests.cs:9-291`

_(no documentation)_

**Members**

- `public void IsShown_ShorterSideOnTheScreen_NeedsAtLeastSixtyFourPixels(double zoom, double side, bool expected)` - _(no documentation)_
- `public void IsShown_TouchLayout_NeedsAtLeastOneHundredPixels(double zoom, double side, bool expected)` - _(no documentation)_
- `public void Hit_TouchLayoutNearTheCenter_HitsNoHandleAtAnyRadius(double side, double radius, double rotation)` - _(no documentation)_
- `public void Position_TouchLayoutLargestRadius_StopsBeforeTheMiddle()` - _(no documentation)_
- `public void RadiusAt_TouchLayout_PressedHandleKeepsItsRadiusAndReachesTheLargest()` - _(no documentation)_
- `public void IsShown_UsesTheShorterSideEvenIfItIsTheWidth()` - _(no documentation)_
- `public void Position_RadiusZero_IsTwentyFourPixelsInOnBothSides()` - _(no documentation)_
- `public void Position_RadiusZeroAtDoubleZoom_IsTwelveDocumentUnitsIn()` - _(no documentation)_
- `public void Position_LargestRadius_IsHalfTheShorterSideIn()` - _(no documentation)_
- `public void Position_RadiusInBetween_MovesInAStraightLine()` - _(no documentation)_
- `public void Position_UsesTheRadiusOfThatCornerOnly()` - _(no documentation)_
- `public void Position_RadiusAboveTheLimit_IsPlacedAtTheLimit()` - _(no documentation)_
- `public void Position_RotatedByNinetyDegrees_TurnsAboutTheCenter()` - _(no documentation)_
- `public void Hit_AtTheHandleCenter_FindsTheCorner()` - _(no documentation)_
- `public void Hit_InsideAndOutsideTheGrabArea_DependsOnTheGrabSize()` - _(no documentation)_
- `public void Hit_GrabAreaIsInScreenPixels_SoItShrinksInDocumentUnitsWhenZoomedIn()` - _(no documentation)_
- `public void Hit_NothingNear_IsNull()` - _(no documentation)_
- `public void Hit_TwoHandlesOverlap_TheCloserOneWins()` - _(no documentation)_
- `public void Hit_Rotated_UsesTheRotatedPositions()` - _(no documentation)_
- `public void RadiusAt_PointerAtTheHandle_GivesTheCurrentRadius()` - _(no documentation)_
- `public void RadiusAt_PressedAFewPixelsOffTheHandle_DoesNotJumpWithTheGrabOffset()` - _(no documentation)_
- `public void RadiusAt_DragInwardAndOutward_Follows()` - _(no documentation)_
- `public void RadiusAt_Limits_StayBetweenZeroAndHalfTheShorterSide()` - _(no documentation)_
- `public void RadiusAt_UsesTheMeanOfTheTwoInsets()` - _(no documentation)_
- `public void RadiusAt_EveryCornerWhenRotated_RoundTripsWithPosition(Corner corner)` - _(no documentation)_
- `public void RadiusAt_ZoomedIn_UsesTheMinimumInsetInDocumentUnits()` - _(no documentation)_

## RecentColorsTests (class)

`public class RecentColorsTests`

Source: `tests/PressToShape.App.Tests/RecentColorsTests.cs:9-66`

_(no documentation)_

**Members**

- `public void Add_NewColors_PutsMostRecentFirst()` - _(no documentation)_
- `public void Add_ColorAlreadyListed_MovesItToFrontWithoutDuplicate()` - _(no documentation)_
- `public void Add_MoreThanMaxCount_DropsTheOldest()` - _(no documentation)_
- `public void Add_SameRgbWithOtherAlpha_IsAnotherColor()` - _(no documentation)_
- `public void MessageId_SwatchSteps_HaveNames(HistoryStepType type, string expected)` - _(no documentation)_

## RecentFilesTests (class)

`public sealed class RecentFilesTests : IDisposable`

Source: `tests/PressToShape.App.Tests/RecentFilesTests.cs:12-302`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void WithoutPersisting_AddAndRemove_ChangeTheListInMemoryOnly()` - _(no documentation)_
- `public void WithoutPersisting_MoreThanTheLimit_KeepsTheNewestTen()` - _(no documentation)_
- `public void WithoutPersisting_AStoredList_IsIgnoredAndKept()` - _(no documentation)_
- `public void WithPersisting_IsTheDefault()` - _(no documentation)_
- `public void New_WithoutStoredList_IsEmpty()` - _(no documentation)_
- `public void Add_NewPaths_GoToTheTop()` - _(no documentation)_
- `public void Add_ExistingPath_MovesToTheTopWithoutDuplicate()` - _(no documentation)_
- `public void Add_PathsThatDifferOnlyInCase_AreDifferentEntries()` - _(no documentation)_
- `public void Add_MoreThanTheLimit_DropsTheOldest()` - _(no documentation)_
- `public void Add_BlankPath_IsIgnored(string path)` - _(no documentation)_
- `public void Remove_ExistingPath_RemovesIt()` - _(no documentation)_
- `public void Changed_IsRaisedOnlyForRealChanges()` - _(no documentation)_
- `public void Changes_ArePersistedAndReadByANewInstance()` - _(no documentation)_
- `public void Save_KeepsTheLanguageAndUnknownEntries()` - _(no documentation)_
- `public void New_DamagedStoredValue_GivesAnEmptyList(string json)` - _(no documentation)_
- `public void New_MixedStoredList_KeepsOnlyTheGoodPathsOnceAndAtMostTen()` - _(no documentation)_
- `public void RealSettingsFile_DamagedListDoesNotLoseTheLanguage_AndTheListSurvivesRestarts()` - _(no documentation)_
- `public void New_NullStore_Throws()` - _(no documentation)_
- `public void Paths_AreAReadOnlyViewOfTheCurrentList()` - _(no documentation)_

## RecoveryFileTests (class)

`public class RecoveryFileTests`

Source: `tests/PressToShape.App.Tests/RecoveryFileTests.cs:9-63`

_(no documentation)_

**Members**

- `public void Read_WrittenCopy_GivesHeaderAndDocument()` - _(no documentation)_
- `public void Write_PickedFileReference_LeavesThePathOut()` - _(no documentation)_
- `public void Read_DamagedHeader_IsUnreadableWithoutHeader(string text)` - _(no documentation)_
- `public void Read_DamagedProjectOrNewerVersion_KeepsTheHeader(int version, string project)` - _(no documentation)_

## RecoveryMigrationTests (class)

`public class RecoveryMigrationTests`

Source: `tests/PressToShape.App.Tests/RecoveryMigrationTests.cs:11-70`

_(no documentation)_

**Members**

- `public void Run_ReadableCopies_BecomeDrawingsAndAreRemoved()` - _(no documentation)_
- `public void Run_UnreadableOrTooLargeCopy_IsKeptAndReported(bool tooLarge)` - _(no documentation)_
- `public void Run_StoringFails_KeepsTheCopy()` - _(no documentation)_

## RecoveryViewModelTests (class)

`public class RecoveryViewModelTests`

Source: `tests/PressToShape.App.Tests/RecoveryViewModelTests.cs:10-73`

_(no documentation)_

**Members**

- `public void Entries_AreNewestFirstWithNameOrUntitled()` - _(no documentation)_
- `public void Restore_ChoosesThatCopyAndCloses()` - _(no documentation)_
- `public void Discard_EveryEntry_DeletesThemAndCloses()` - _(no documentation)_
- `public void CanClose_OnlyUnreadableLeft_IsTrue()` - _(no documentation)_

## RecoveryWindowTests (class)

`public sealed class RecoveryWindowTests`

Source: `tests/PressToShape.App.Tests/RecoveryWindowTests.cs:10-32`

_(no documentation)_

**Members**

- `public void Window_ClosedWithoutAChoice_StaysOpenUntilRestored()` - _(no documentation)_

## RepoPaths (class)

`internal static class RepoPaths`

Source: `tests/PressToShape.App.Tests/RepoPaths.cs:7-28`

Finds files in the repository, relative to the solution root, without hardcoded absolute paths.

**Members**

- `public string Root { get; }` - _(no documentation)_
- `public string Root { get; }` - _(no documentation)_
- `public string Combine(string relativePath)` - _(no documentation)_
- `public string Combine(string relativePath)` - _(no documentation)_

## ResumeStateTests (class)

`public class ResumeStateTests`

Source: `tests/PressToShape.App.Tests/ResumeStateTests.cs:12-111`

_(no documentation)_

**Members**

- `public void WriteAndRead_RoundTrip()` - _(no documentation)_
- `public void Read_BadText_IsNothing(string? text)` - _(no documentation)_
- `public Task Capture_DrawingOpen_GivesItsViewAndSavesIt()` - _(no documentation)_
- `public Task Capture_InTheGallery_IsNothing()` - _(no documentation)_
- `public Task Start_Resumes_TheDrawingWithItsView_AndClearsTheMarkerAfterATick()` - _(no documentation)_
- `public Task Start_CanvasNotSizedYet_AppliesTheViewWhenItIs()` - _(no documentation)_
- `public Task Start_LastReopenFailedOrDrawingGone_ShowsTheGallery(bool marker)` - _(no documentation)_

## RingGeometryTests (class)

`public class RingGeometryTests`

Source: `tests/PressToShape.App.Tests/RingGeometryTests.cs:7-148`

_(no documentation)_

**Members**

- `public void WedgeAngles_EvenCounts_AreCenteredAtTheTopAndClockwise(int count, int index, double start, double sweep)` - _(no documentation)_
- `public void WedgeAngles_SevenSlots_AllWedgesTogetherFillTheCircle()` - _(no documentation)_
- `public void WedgeAngles_NoSlots_IsEmpty()` - _(no documentation)_
- `public void HitTest_FourSlots_PointInsideAWedge_HitsIt(double dx, double dy, int expected)` - _(no documentation)_
- `public void HitTest_SevenSlots_EveryWedgeCenterHitsItsOwnWedge()` - _(no documentation)_
- `public void HitTest_OnTheLineBetweenTwoWedges_TakesTheNextOneClockwise()` - _(no documentation)_
- `public void HitTest_JustLeftOfTheTop_StillHitsTheFirstWedge()` - _(no documentation)_
- `public void HitTest_CloserThanTheInnerRadius_HitsTheCenter()` - _(no documentation)_
- `public void HitTest_ExactlyOnTheRadii_BelongsToTheWedge()` - _(no documentation)_
- `public void HitTest_FartherThanTheOuterRadius_IsOutside()` - _(no documentation)_
- `public void HitTest_NoSlots_HitsNothingExceptTheCenter()` - _(no documentation)_
- `public void HitTest_NotANumber_IsOutside()` - _(no documentation)_
- `public void SlotCenter_FirstSlot_IsAboveTheCenterAtTheMiddleRadius()` - _(no documentation)_
- `public void SlotCenter_SecondOfFour_IsRightOfTheCenter()` - _(no documentation)_
- `public void ClampCenter_InsideTheArea_IsUnchanged()` - _(no documentation)_
- `public void ClampCenter_NearAnEdge_MovesTheRingInside(double x, double y, double expectedX, double expectedY)` - _(no documentation)_
- `public void ClampCenter_AreaSmallerThanTheRing_CentersTheRing()` - _(no documentation)_

## RingMenuContentTests (class)

`public class RingMenuContentTests`

Source: `tests/PressToShape.App.Tests/RingMenuContentTests.cs:11-112`

_(no documentation)_

**Members**

- `public void Selection_HasTheEightSlotsInOrder()` - _(no documentation)_
- `public void Selection_Slots_RunTheCommandsOfTheMenus()` - _(no documentation)_
- `public void Selection_ArrangeSlot_IsASubmenuWithTheFourArrangeCommands()` - _(no documentation)_
- `public void EmptyCanvas_HasPasteAndSelectAll()` - _(no documentation)_
- `public void Slots_AreTheSameOnEveryCall()` - _(no documentation)_
- `public void EveryLevel_HasUniqueNonEmptyNamesAndDefinedIcons()` - _(no documentation)_
- `public void Create_WithoutCommands_Throws()` - _(no documentation)_

## RingMenuControlTests (class)

`public class RingMenuControlTests`

Source: `tests/PressToShape.App.Tests/RingMenuControlTests.cs:25-343`

_(no documentation)_

**Members**

- `public void RightClickOnAShape_ShowsTheEightWedgesOfASelection()` - _(no documentation)_
- `public void RightClickOnEmptyCanvas_ShowsTheTwoWedgesOfTheEmptyCanvas()` - _(no documentation)_
- `public void ClickOnAWedge_RunsItsCommandAndClosesTheRing()` - _(no documentation)_
- `public void ClickOnAnUnavailableWedge_DoesNothingAndKeepsTheRingOpen()` - _(no documentation)_
- `public void ArrangeWedge_SwapsToFourWedges_AndTheCenterGoesBack()` - _(no documentation)_
- `public void Escape_InASubmenuGoesBack_ThenCloses()` - _(no documentation)_
- `public void PressOutsideTheRing_ClosesItWithoutChangingTheDocument()` - _(no documentation)_
- `public void MenuKey_OpensTheRingAndTheArrowKeysAndEnterUseASlot()` - _(no documentation)_
- `public void Wedges_CarryTheirTranslatedNameAndTheirDisabledState()` - _(no documentation)_
- `public void LanguageChange_WhileOpen_RefreshesTheCenterText()` - _(no documentation)_
- `public void RingOpenedNearTheCorner_StaysInsideTheCanvasArea()` - _(no documentation)_
- `public void RingRadii_AreLargerInTheTabletLayout()` - _(no documentation)_
- `public void CanvasBelowTheRing_DoesNotReactToThePointerWhileItIsOpen()` - _(no documentation)_

## RingMenuViewModelTests (class)

`public class RingMenuViewModelTests`

Source: `tests/PressToShape.App.Tests/RingMenuViewModelTests.cs:12-384`

_(no documentation)_

**Members**

- `public RingMenuViewModelTests()` - _(no documentation)_
- `public void Open_WithContent_ShowsTheSlotsAtThePoint()` - _(no documentation)_
- `public void Open_EmptyCanvasMode_ShowsTheOtherSlots()` - _(no documentation)_
- `public void Open_WithoutContent_DoesNothing()` - _(no documentation)_
- `public void Open_ContentWithNoSlots_DoesNothing()` - _(no documentation)_
- `public void Close_ClearsTheSlots_AndTheNextOpeningStartsAtTheTop()` - _(no documentation)_
- `public void Close_WhenClosed_DoesNothing()` - _(no documentation)_
- `public void Activate_CommandSlot_ClosesFirstAndRunsOnce()` - _(no documentation)_
- `public void Activate_UnavailableSlot_DoesNothingAndStaysOpen()` - _(no documentation)_
- `public void Activate_SlotThatBecameUnavailable_DoesNothingAndStaysOpen()` - _(no documentation)_
- `public void Activate_SlotThatBecameUnavailableWithoutNotice_DoesNotRunTheCommand()` - _(no documentation)_
- `public void Activate_IndexOutsideTheSlots_DoesNothing()` - _(no documentation)_
- `public void Activate_WhenClosed_DoesNothing()` - _(no documentation)_
- `public void Activate_SubmenuSlot_ShowsTheChildrenAndCanGoBack()` - _(no documentation)_
- `public void Activate_SlotOfASubmenu_RunsItAndCloses()` - _(no documentation)_
- `public void ActivateCenter_InASubmenu_GoesBackOneLevel()` - _(no documentation)_
- `public void Back_AtTheTop_Closes()` - _(no documentation)_
- `public void Back_TwiceFromASubmenu_GoesBackThenCloses()` - _(no documentation)_
- `public void MoveFocus_FirstMove_LandsOnTheFirstOrTheLastSlot()` - _(no documentation)_
- `public void MoveFocus_AtTheEnds_Wraps()` - _(no documentation)_
- `public void MoveFocus_WhenClosed_DoesNothing()` - _(no documentation)_
- `public void ShowLevel_WithKeyboardFocus_FocusesTheFirstSlotOfTheSubmenu()` - _(no documentation)_
- `public void CenterText_HoverWinsOverFocus_AndIsEmptyOtherwise()` - _(no documentation)_
- `public void Hover_IndexOutsideTheSlots_CountsAsNone()` - _(no documentation)_
- `public void LanguageChange_WhileOpen_RefreshesTheNames()` - _(no documentation)_
- `public void Open_WhileOpen_ReplacesTheRing()` - _(no documentation)_
- `public void CenterActionName_IsCloseAtTheTopAndBackInASubmenu_AndFollowsTheLanguage()` - _(no documentation)_

## RingSlotViewModelTests (class)

`public class RingSlotViewModelTests`

Source: `tests/PressToShape.App.Tests/RingSlotViewModelTests.cs:11-153`

_(no documentation)_

**Members**

- `public void Name_AfterALanguageChangeAndRefresh_IsTranslated()` - _(no documentation)_
- `public void IsAvailable_FollowsCanExecuteChanged()` - _(no documentation)_
- `public void IsAvailable_OfASubmenu_IsTrueWhenOneChildCanRun()` - _(no documentation)_
- `public void Execute_AvailableCommand_RunsItOnce()` - _(no documentation)_
- `public void Execute_UnavailableCommand_DoesNotRun()` - _(no documentation)_
- `public void Execute_CommandThatBecameUnavailableWithoutNotice_DoesNotRun()` - _(no documentation)_
- `public void Execute_SubmenuSlot_RunsNothing()` - _(no documentation)_
- `public void Dispose_StopsListeningToTheCommand()` - _(no documentation)_
- `public void WithCommand_InvalidInput_IsRejected()` - _(no documentation)_
- `public void WithChildren_InvalidInput_IsRejected()` - _(no documentation)_
- `public void Commands_OfNestedSubmenus_ListsEveryCommand()` - _(no documentation)_

## RulerTicksTests (class)

`public class RulerTicksTests`

Source: `tests/PressToShape.App.Tests/RulerTicksTests.cs:7-113`

_(no documentation)_

**Members**

- `public void At100Percent_MajorTicksEvery100_MinorEvery10()` - _(no documentation)_
- `public void MajorTicks_AreAtLeast60PixelsApart(double zoom)` - _(no documentation)_
- `public void MajorStep_FollowsZoom(double zoom, double expectedStep)` - _(no documentation)_
- `public void Origin_ShiftsTicks_AndZeroIsLabeledAtOrigin()` - _(no documentation)_
- `public void Origin_InsideRuler_ShowsNegativeLabelsBeforeZero()` - _(no documentation)_
- `public void TickPositions_StayInsideTheRuler()` - _(no documentation)_
- `public void InvalidInput_ReturnsNoTicks(double zoom, double origin, double length)` - _(no documentation)_
- `public void HugeLength_IsCapped()` - _(no documentation)_
- `public void Output_IsDeterministic()` - _(no documentation)_

## SelectionAlignmentTests (class)

`public class SelectionAlignmentTests`

Source: `tests/PressToShape.App.Tests/SelectionAlignmentTests.cs:9-147`

_(no documentation)_

**Members**

- `public void SelectionBounds_Units_GivesTheBoxAroundAll()` - _(no documentation)_
- `public void SelectionBounds_NoUnits_GivesAnEmptyBox()` - _(no documentation)_
- `public void Align_ToTheSelection_HorizontalTypesMoveOnlyX()` - _(no documentation)_
- `public void Align_ToTheSelection_VerticalTypesMoveOnlyY()` - _(no documentation)_
- `public void Align_Middle_PutsTheCentersOnTheMiddleOfTheTarget()` - _(no documentation)_
- `public void Align_ToTheArtboard_UsesTheArtboardEdges()` - _(no documentation)_
- `public void Align_AlreadyAligned_GivesZeroOffsets()` - _(no documentation)_
- `public void Distribute_ThreeUnits_MakesTheGapsEqualAndKeepsTheOuterOnes()` - _(no documentation)_
- `public void Distribute_FiveUnitsVertically_SpacesThemEvenly()` - _(no documentation)_
- `public void Distribute_UnsortedInput_GivesOffsetsInInputOrder()` - _(no documentation)_
- `public void Distribute_OverlappingUnits_UsesANegativeGap()` - _(no documentation)_
- `public void Distribute_EvenlySpacedAlready_GivesZeroOffsets()` - _(no documentation)_
- `public void Distribute_FewerThanThreeUnits_GivesZeroOffsets()` - _(no documentation)_

## SelectionAndPropertiesIntegrationTests (class)

`public class SelectionAndPropertiesIntegrationTests`

Source: `tests/PressToShape.App.Tests/SelectionAndPropertiesIntegrationTests.cs:19-328`

Selection, handles, properties, clipboard and history working together through the shell, the way a user drives them.

**Members**

- `public void TheWholeFlow_IsOneUndoStepPerAction_AndEveryLayerOfTheAppFollows()` - _(no documentation)_
- `public void RedoAfterTheUndos_BringsEverythingBack()` - _(no documentation)_
- `public void LockingALayer_DeselectsItsShapes_AndTheOverlayAndFieldsFollow()` - _(no documentation)_
- `public Task New_ClearsTheSelection_ButTheClipboardStays()` - _(no documentation)_
- `public void RotationSurvivesAProjectFileRoundTrip_AndSvgExportHasTheTransform()` - _(no documentation)_
- `public void ShiftClick_AndSelectAll_AndEscape_WorkOnTheCanvas()` - _(no documentation)_
- `public void ThePropertiesFieldAndTheCanvasHandle_AgreeOnTheSameShape()` - _(no documentation)_
- `public void ThousandShapes_SelectAllAndAHandleDrag_StayResponsiveAndConsistent()` - _(no documentation)_

## SelectionBoxOverlayTests (class)

`public class SelectionBoxOverlayTests`

Source: `tests/PressToShape.App.Tests/SelectionBoxOverlayTests.cs:10-48`

_(no documentation)_

**Members**

- `public void Drag_OnEmptySpace_ShowsTheBoxUntilTheRelease(object tool)` - _(no documentation)_
- `public void Drag_WithASelectedShape_ShowsTheBox(object tool)` - _(no documentation)_

## SelectionEditorClipboardTests (class)

`public class SelectionEditorClipboardTests`

Source: `tests/PressToShape.App.Tests/SelectionEditorClipboardTests.cs:12-286`

_(no documentation)_

**Members**

- `public void SelectAll_SelectsEverythingSelectable_WithoutAStep()` - _(no documentation)_
- `public void Deselect_ClearsTheSelection()` - _(no documentation)_
- `public void Copy_FillsTheClipboardInDocumentOrder_AndKeepsTheDocument()` - _(no documentation)_
- `public void Copy_WithoutSelection_DoesNothing()` - _(no documentation)_
- `public void Cut_IsOneStep_RemovesTheShapes_AndFillsTheClipboard()` - _(no documentation)_
- `public void Paste_TwiceShiftsTenThenTwenty_WithNewIds_OnTopOfTheActiveLayer()` - _(no documentation)_
- `public void Paste_InPlace_KeepsThePosition_AndDoesNotAdvanceTheOffset()` - _(no documentation)_
- `public void Paste_KeepsRelativePositionsAndStackingOrder()` - _(no documentation)_
- `public void NewCopy_RestartsThePasteOffset()` - _(no documentation)_
- `public void Paste_IsDisabledForAnEmptyClipboardOrAHiddenOrLockedActiveLayer()` - _(no documentation)_
- `public void Duplicate_PutsCopiesOnTopOfTheirOwnLayers_ShiftedTen_AndSelectsThem()` - _(no documentation)_
- `public void Duplicate_DoesNotTouchTheClipboard()` - _(no documentation)_
- `public void EveryOperation_UndoesInOneStep()` - _(no documentation)_
- `public void Clipboard_RaisesChangedOnSetAndClear()` - _(no documentation)_
- `public void Constructor_NullState_Throws()` - _(no documentation)_

## SelectionEditorEditTests (class)

`public class SelectionEditorEditTests`

Source: `tests/PressToShape.App.Tests/SelectionEditorEditTests.cs:9-185`

_(no documentation)_

**Members**

- `public void Nudge_MovesAllSelectedShapes_AsOneStep()` - _(no documentation)_
- `public void Nudge_Repeated_MergesIntoOneStep_AndUndoRestoresTheStart()` - _(no documentation)_
- `public void Nudge_AfterAnotherEdit_StartsANewStep()` - _(no documentation)_
- `public void Nudge_WithAnotherSelection_StartsANewStep()` - _(no documentation)_
- `public void Nudge_AfterUndo_StartsANewStep()` - _(no documentation)_
- `public void Nudge_WithoutSelectionOrDistance_DoesNothing()` - _(no documentation)_
- `public void Nudge_CanLeaveTheArtboard()` - _(no documentation)_
- `public void Apply_ChangesAllSelectedShapes_AndKeepsTheSelection()` - _(no documentation)_
- `public void Apply_UnchangedResult_RecordsNoStep()` - _(no documentation)_
- `public void ApplyTransform_ReplacesShapesTogether_AndKeepsIds()` - _(no documentation)_
- `public void ApplyTransform_Unchanged_RecordsNoStep_AndWithoutSelectionDoesNothing()` - _(no documentation)_
- `public void ApplyTransform_WrongShapes_Throws()` - _(no documentation)_
- `public void NullDelegates_Throw()` - _(no documentation)_

## SelectionEditorGroupTests (class)

`public class SelectionEditorGroupTests`

Source: `tests/PressToShape.App.Tests/SelectionEditorGroupTests.cs:13-276`

_(no documentation)_

**Members**

- `public void Nudge_Group_MovesAllLeavesAsOneStep()` - _(no documentation)_
- `public void Apply_Group_ChangesTheShapesBelowAndNotTheGroup()` - _(no documentation)_
- `public void Apply_GroupAndPlainShape_ChangesAllLeaves()` - _(no documentation)_
- `public void ApplyTransformWithFrame_ResizeGroup_ScalesLeavesAndKeepsTheLayout()` - _(no documentation)_
- `public void ApplyTransformWithFrame_ResizeGroupWithTurnedLeaf_ScalesUniformly()` - _(no documentation)_
- `public void ApplyTransformWithFrame_RotateGroup_TurnsTheLeavesAndTheGroupStaysUpright()` - _(no documentation)_
- `public void ApplyTransform_ReturningOtherShapes_Throws()` - _(no documentation)_
- `public void FrameOf_GroupWithOneTurnedLeaf_IsUprightAndNotSingle()` - _(no documentation)_
- `public void FrameOf_SinglePlainTurnedShape_StaysSingle()` - _(no documentation)_
- `public void SelectionValues_Group_GivesFrameAndMixedAppearanceOfTheLeaves()` - _(no documentation)_
- `public void Paste_CopiedGroup_GetsNewIdsForTheWholeSubtree()` - _(no documentation)_
- `public void Paste_InPlace_KeepsPosition()` - _(no documentation)_
- `public void Duplicate_Group_AddsAMovedCopyWithNewIds()` - _(no documentation)_
- `public void Duplicate_MemberOfAnEnteredGroup_LandsInTheSameGroup()` - _(no documentation)_
- `public void Cut_GroupMembers_RemovesTheGroupWhenItBecomesEmpty()` - _(no documentation)_
- `public void Cut_Group_PutsTheWholeGroupOnTheClipboard()` - _(no documentation)_

## SelectionEditorTransformTests (class)

`public class SelectionEditorTransformTests`

Source: `tests/PressToShape.App.Tests/SelectionEditorTransformTests.cs:12-445`

_(no documentation)_

**Members**

- `public void RotateQuarter_Selection_IsOneStepAndKeepsTheSelection()` - _(no documentation)_
- `public void RotateQuarter_Undo_RestoresTheDocument()` - _(no documentation)_
- `public void RotateQuarter_NothingSelected_AddsNoStep()` - _(no documentation)_
- `public void RotateQuarter_Group_TurnsItsLeavesAroundTheGroupCenter()` - _(no documentation)_
- `public void Flip_Selection_IsOneStepWithItsName()` - _(no documentation)_
- `public void Flip_LiveShape_MirrorsItsChildren()` - _(no documentation)_
- `public void AlignSelection_SelectionTarget_MovesToTheCommonEdge()` - _(no documentation)_
- `public void AlignSelection_ArtboardTarget_AlignsASingleShape()` - _(no documentation)_
- `public void AlignSelection_RotatedShape_UsesItsVisibleBounds()` - _(no documentation)_
- `public void AlignSelection_AlreadyAligned_AddsNoStep()` - _(no documentation)_
- `public void AlignSelection_Group_MovesItsLeavesTogether()` - _(no documentation)_
- `public void AlignSelection_LiveShape_MovesThroughItsChildren()` - _(no documentation)_
- `public void AlignSelection_GroupAndItsMemberSelected_CountsAsOneObject()` - _(no documentation)_
- `public void AlignSelection_LockedShape_IsNeverTouched()` - _(no documentation)_
- `public void AlignSelection_Undo_RestoresTheDocument()` - _(no documentation)_
- `public void DistributeSelection_ThreeShapes_SpacesThemEvenly()` - _(no documentation)_
- `public void DistributeSelection_AlreadyEven_AddsNoStep()` - _(no documentation)_
- `public void CanAlignAndCanDistribute_SelectionTarget_FollowTheNumberOfObjects(int count, bool canAlign, bool canDistribute)` - _(no documentation)_
- `public void CanAlign_ArtboardTarget_NeedsOneObject(int count, bool canAlign)` - _(no documentation)_
- `public void CanAlign_TargetChanged_FollowsTheNewTarget()` - _(no documentation)_
- `public void CanDistribute_ArtboardTargetWithTwoShapes_IsFalse()` - _(no documentation)_
- `public void AlignSelection_FirstSelected_KeepsTheFirstClickedObjectInPlace()` - _(no documentation)_
- `public void AlignSelection_LastSelected_KeepsTheLastClickedObjectInPlace()` - _(no documentation)_
- `public void AlignSelection_LastSelected_FollowsAToggledSelection()` - _(no documentation)_
- `public void AlignSelection_Largest_AlignsToTheLargestObject()` - _(no documentation)_
- `public void AlignSelection_Smallest_AlignsToTheSmallestObject()` - _(no documentation)_
- `public void AlignSelection_EqualAreas_TheLowestInTheStackIsTheKeyObject(bool largest)` - _(no documentation)_
- `public void CanAlign_KeyObjectTargetsAndSelection_NeedTwoObjects(int value)` - _(no documentation)_
- `public void DistributeSelection_KeyObjectTarget_IsIgnored(int value)` - _(no documentation)_

## SelectionGeometryTests (class)

`public class SelectionGeometryTests`

Source: `tests/PressToShape.App.Tests/SelectionGeometryTests.cs:8-254`

_(no documentation)_

**Members**

- `public void HitHandle_TouchLayoutAtTheCenter_HitsNoHandleAtAnySize(double side)` - _(no documentation)_
- `public void HitHandle_TouchLayoutOnACorner_StillHitsIt(double side)` - _(no documentation)_
- `public void FrameOf_NoShapes_IsNull()` - _(no documentation)_
- `public void FrameOf_OneShape_IsItsOwnBoxAndRotation()` - _(no documentation)_
- `public void FrameOf_SeveralShapes_IsTheUprightUnionOfTheRotatedBounds()` - _(no documentation)_
- `public void HandlePosition_Upright_AtZoom100()` - _(no documentation)_
- `public void HandlePosition_RotateHandleDistanceIsConstantOnTheScreen()` - _(no documentation)_
- `public void HandlePosition_Rotated90_TurnsClockwise()` - _(no documentation)_
- `public void HandlePosition_Rotated30_StaysOnTheTurnedFrame()` - _(no documentation)_
- `public void HitHandle_UsesAGrabSizeThatIsConstantOnTheScreen(double zoom)` - _(no documentation)_
- `public void HitHandle_AFingerSizedGrabArea_ReachesFurtherThanTheDefault_ConstantOnTheScreen(double zoom)` - _(no documentation)_
- `public void HitHandle_AFingerSizedGrabArea_DoesNotCoverTheMiddleOfASmallShape()` - _(no documentation)_
- `public void HitHandle_AFingerSizedGrabArea_NeverShrinksBelowTheMouseGrabArea()` - _(no documentation)_
- `public void HitHandle_AnUnusableGrabSize_FallsBackToTheMouseSizeOrNothing_WithoutThrowing(double grabSize)` - _(no documentation)_
- `public void HitHandle_AwayFromAllHandles_IsNull()` - _(no documentation)_
- `public void HitHandle_RotateHandleIsOutsideTheFrame()` - _(no documentation)_
- `public void HitHandle_RotatedFrame_FollowsTheTurnedHandles()` - _(no documentation)_
- `public void HitHandle_EveryHandleIsReachableByItsOwnCenter_EvenOnATinyFrame()` - _(no documentation)_
- `public void HitHandle_EqualDistance_PrefersCornersOverEdges()` - _(no documentation)_
- `public void HandleDirectionDegrees_IsTheTurnedDirection()` - _(no documentation)_
- `public void NullArguments_Throw()` - _(no documentation)_

## SelectionOverlayGroupTests (class)

`public class SelectionOverlayGroupTests`

Source: `tests/PressToShape.App.Tests/SelectionOverlayGroupTests.cs:10-70`

_(no documentation)_

**Members**

- `public void SelectedGroup_HasOneUprightOutlineAndAnUprightFrameWithHandles()` - _(no documentation)_
- `public void HiddenSelectedGroup_IsNotPartOfTheOverlay()` - _(no documentation)_
- `public void EnteredGroup_HasAnOutlineEvenWithoutSelection()` - _(no documentation)_
- `public void EnteredGroup_IsPartOfTheOverlayForOtherToolsToo()` - _(no documentation)_
- `public void NoEnteredGroupOrUnknownId_HasNoEnteredOutline()` - _(no documentation)_

## SelectionOverlayRadiusTests (class)

`public class SelectionOverlayRadiusTests`

Source: `tests/PressToShape.App.Tests/SelectionOverlayRadiusTests.cs:10-154`

_(no documentation)_

**Members**

- `public void Build_TouchLayout_ShowsRadiusHandlesOnlyFromOneHundredPixels()` - _(no documentation)_
- `public void Build_OneRectangle_HasFourRadiusHandlesAtTheirPositions()` - _(no documentation)_
- `public void Build_RadiusHandles_FollowTheZoomAndTheOrigin()` - _(no documentation)_
- `public void Build_SelectKeepsItsResizeHandlesAndDirectSelectHasNoneOfThem()` - _(no documentation)_
- `public void Build_OtherTools_HaveNoRadiusHandles()` - _(no documentation)_
- `public void Build_TwoShapes_HaveNoRadiusHandles()` - _(no documentation)_
- `public void Build_EllipseAndPath_HaveNoRadiusHandles()` - _(no documentation)_
- `public void Build_GroupWithOneRectangle_HasNoRadiusHandles()` - _(no documentation)_
- `public void Build_LockedOrHiddenRectangle_HasNoRadiusHandles()` - _(no documentation)_
- `public void Build_SmallRectangleOnTheScreen_HasNoRadiusHandlesUntilItIsBigEnough()` - _(no documentation)_
- `public void Build_RoundedAndRotatedRectangle_PutsTheHandlesOnTheRotatedPositions()` - _(no documentation)_
- `public void Empty_HasNoRadiusHandles()` - _(no documentation)_

## SelectionOverlayTests (class)

`public class SelectionOverlayTests`

Source: `tests/PressToShape.App.Tests/SelectionOverlayTests.cs:10-173`

_(no documentation)_

**Members**

- `public void OneShape_HasAnOutline_ABoxAndNineHandles()` - _(no documentation)_
- `public void ZoomAndOrigin_MapTheOutline()` - _(no documentation)_
- `public void RotatedShape_HasATurnedOutline()` - _(no documentation)_
- `public void RotatedNonSquareShape_TurnsItsCorners()` - _(no documentation)_
- `public void SeveralShapes_HaveOneOutlineEachAndAnUprightBoxAroundAll()` - _(no documentation)_
- `public void HandleSizeStaysEightScreenPixelsAtEveryZoom()` - _(no documentation)_
- `public void HandlesSitOnTheBoxAndTheRotateHandleIs24ScreenPixelsAboveIt()` - _(no documentation)_
- `public void NoSelection_GivesNothing()` - _(no documentation)_
- `public void OtherTools_GiveOutlinesAndTheDraggedBoxOnly()` - _(no documentation)_
- `public void TheDraggedBox_IsMappedToScreenPixels_EvenWithoutASelection()` - _(no documentation)_
- `public void HiddenOrLockedShapes_AndUnknownIds_GiveNothing()` - _(no documentation)_
- `public void NullArguments_Throw()` - _(no documentation)_

## SelectionQueriesGroupTests (class)

`public class SelectionQueriesGroupTests`

Source: `tests/PressToShape.App.Tests/SelectionQueriesGroupTests.cs:10-201`

_(no documentation)_

**Members**

- `public void TargetFor_TopLevelHit_IsTheOutermostGroup()` - _(no documentation)_
- `public void TargetFor_PlainShape_IsTheShapeItself()` - _(no documentation)_
- `public void TargetFor_EnteredOuterGroup_IsTheDirectChild()` - _(no documentation)_
- `public void TargetFor_EnteredDirectParent_IsTheLeaf()` - _(no documentation)_
- `public void TargetFor_LeafOutsideTheEnteredGroup_IsNull()` - _(no documentation)_
- `public void Selectable_TopLevel_ListsGroupsNotTheirMembers()` - _(no documentation)_
- `public void Selectable_EnteredGroup_ListsOnlyItsChildren()` - _(no documentation)_
- `public void Selectable_HiddenAndLockedObjects_AreLeftOut()` - _(no documentation)_
- `public void Selectable_EnteredGroupThatIsHiddenOrLocked_IsEmpty()` - _(no documentation)_
- `public void ShapesTouching_Box_ReturnsGroupsAtTopLevelAndChildrenInside()` - _(no documentation)_
- `public void IsSelectable_ChildOfHiddenOrLockedGroup_IsFalse()` - _(no documentation)_
- `public void IsSelectable_GroupAndChildInPlainGroup_IsTrue()` - _(no documentation)_
- `public void SelectedLeaves_Group_ReturnsItsLeavesInOrder()` - _(no documentation)_
- `public void SelectedLeaves_GroupAndItsChild_ListsTheChildOnce()` - _(no documentation)_
- `public void SelectedShapes_NestedIds_AreFoundInDocumentOrder()` - _(no documentation)_
- `public void SelectableWithParents_ReportsTheClosestGroup()` - _(no documentation)_

## SelectionQueriesTests (class)

`public class SelectionQueriesTests`

Source: `tests/PressToShape.App.Tests/SelectionQueriesTests.cs:10-152`

_(no documentation)_

**Members**

- `public void IsSelectable_VisibleUnlockedLayer_IsTrue()` - _(no documentation)_
- `public void IsSelectable_HiddenLockedOrUnknown_IsFalse()` - _(no documentation)_
- `public void Selectable_ListsShapesInDocumentOrder_AndSkipsHiddenAndLockedLayers()` - _(no documentation)_
- `public void ShapesTouching_RectangleInsideAndOutside()` - _(no documentation)_
- `public void ShapesTouching_PartlyInside_Counts()` - _(no documentation)_
- `public void ShapesTouching_EdgeContact_Counts()` - _(no documentation)_
- `public void ShapesTouching_EverythingInsideAndTheBoxAroundAll()` - _(no documentation)_
- `public void ShapesTouching_NegativeWidthAndHeight_AreNormalized()` - _(no documentation)_
- `public void ShapesTouching_RotatedShape_UsesTheTurnedBounds()` - _(no documentation)_
- `public void ShapesTouching_ZeroSizeRectangle_StillFindsAShapeUnderThePoint()` - _(no documentation)_
- `public void ShapesTouching_SkipsHiddenAndLockedLayers()` - _(no documentation)_
- `public void SelectedShapes_AreInDocumentOrder_AndUnknownIdsAreIgnored()` - _(no documentation)_
- `public void EmptyDocumentAndEmptyInputs_GiveEmptyResults()` - _(no documentation)_
- `public void ThousandShapes_AreHandledInOnePass()` - _(no documentation)_
- `public void Arguments_Null_Throw()` - _(no documentation)_

## SelectionSummaryTextTests (class)

`public class SelectionSummaryTextTests`

Source: `tests/PressToShape.App.Tests/SelectionSummaryTextTests.cs:7-46`

_(no documentation)_

**Members**

- `public void Format_English_GivesTheCountText(int count, string expected)` - _(no documentation)_
- `public void Format_German_UsesTheTranslations()` - _(no documentation)_
- `public void Format_ChangesWithTheLanguageOfTheLocalizer()` - _(no documentation)_

## SelectionTransformsQuarterTests (class)

`public class SelectionTransformsQuarterTests`

Source: `tests/PressToShape.App.Tests/SelectionTransformsQuarterTests.cs:9-244`

_(no documentation)_

**Members**

- `public void RotateQuarter_SingleShape_TurnsInPlaceByNinetyDegrees()` - _(no documentation)_
- `public void RotateQuarter_Counterclockwise_SubtractsNinetyDegrees()` - _(no documentation)_
- `public void RotateQuarter_SeveralShapes_TurnAsOneUnitAroundTheFrameCenter()` - _(no documentation)_
- `public void RotateQuarter_FourTurns_AreTheIdentity()` - _(no documentation)_
- `public void RotateQuarter_ClockwiseThenCounterclockwise_IsTheIdentity()` - _(no documentation)_
- `public void Flip_RectangleWithRotation_MirrorsTheCorners(bool horizontal)` - _(no documentation)_
- `public void Flip_Path_MirrorsEveryNodeOnScreen(bool horizontal, double rotation)` - _(no documentation)_
- `public void Flip_Ellipse_MirrorsTheCenter()` - _(no documentation)_
- `public void Flip_Text_MovesTheBoxAndKeepsTheGlyphsReadable(bool horizontal)` - _(no documentation)_
- `public void Flip_TwiceOnTheSameAxis_IsTheIdentity(bool horizontal)` - _(no documentation)_
- `public void Flip_SingleShape_MirrorsInPlace()` - _(no documentation)_
- `public void Flip_HugeCoordinates_ReturnsTheInput()` - _(no documentation)_

## SelectionTransformsTests (class)

`public class SelectionTransformsTests`

Source: `tests/PressToShape.App.Tests/SelectionTransformsTests.cs:10-529`

_(no documentation)_

**Members**

- `public void Resize_Upright_EveryHandleKeepsTheOppositePointAndFollowsThePointer()` - _(no documentation)_
- `public void Resize_Rotated_OppositePointStaysFixedAndSizeFollowsThePointerInTheTurnedFrame(double rotation)` - _(no documentation)_
- `public void Resize_KeepProportions_CornerKeepsTheRatio()` - _(no documentation)_
- `public void Resize_KeepProportions_EdgeScalesTheOtherSideAroundItsCenter()` - _(no documentation)_
- `public void Resize_FromCenter_KeepsTheCenter()` - _(no documentation)_
- `public void Resize_PastTheOppositeEdge_Flips()` - _(no documentation)_
- `public void Resize_ToTheOppositeEdge_GivesZeroSize_NotNegative()` - _(no documentation)_
- `public void Resize_LeavesStrokeAndOpacityAlone()` - _(no documentation)_
- `public void Resize_RotateHandleOrNonFiniteInput_ReturnsTheSameList()` - _(no documentation)_
- `public void Resize_DoesNotChangeTheInput()` - _(no documentation)_
- `public void Resize_Group_ScalesPositionsAndSizesTogether_AndKeepsStrokes()` - _(no documentation)_
- `public void Resize_Group_FromCenter_StaysCentered()` - _(no documentation)_
- `public void Resize_Group_FlipsPastTheOppositeEdge()` - _(no documentation)_
- `public void Resize_GroupWithARotatedShape_ScalesUniformly()` - _(no documentation)_
- `public void Rotate_Single_TheHandleFollowsThePointer()` - _(no documentation)_
- `public void Rotate_Single_FromANonZeroStartAngle_AddsTheMovement()` - _(no documentation)_
- `public void Rotate_Single_SnapsToFifteenDegrees()` - _(no documentation)_
- `public void Rotate_Group_TurnsPositionsAroundTheFrameCenter_AndAddsToEachRotation()` - _(no documentation)_
- `public void Rotate_Group_SnapsTheMovement()` - _(no documentation)_
- `public void Rotate_PointerAtTheCenterOrNonFinite_ReturnsTheSameList()` - _(no documentation)_
- `public void Move_MovesEveryShape_AndIgnoresNonFiniteDistances()` - _(no documentation)_
- `public void SetPosition_Single_MovesTheUnturnedBoxToXY()` - _(no documentation)_
- `public void SetPosition_OnlyOneCoordinate_KeepsTheOther()` - _(no documentation)_
- `public void SetPosition_Group_MovesTheBoxAroundThemAndKeepsTheLayout()` - _(no documentation)_
- `public void SetSize_Single_KeepsTheTopLeftCorner()` - _(no documentation)_
- `public void SetSize_Single_Rotated_KeepsTheTopLeftCornerOfTheTurnedBox()` - _(no documentation)_
- `public void SetSize_KeepProportions_UsesTheRatioOfTheFrame()` - _(no documentation)_
- `public void SetSize_Group_ScalesAboutTheTopLeftOfTheFrame()` - _(no documentation)_
- `public void SetSize_ZeroNegativeAndNonFinite()` - _(no documentation)_
- `public void SetSize_FromZeroWidth_CanGrowASingleShape()` - _(no documentation)_
- `public void SetRotation_Single_SetsTheAngle_Normalized()` - _(no documentation)_
- `public void SetRotation_Group_TurnsTheGroupByTheAngle()` - _(no documentation)_
- `public void ResetRotation_ClearsEveryShapesRotationAroundItsOwnCenter()` - _(no documentation)_
- `public void RandomOperations_KeepEveryNumberFiniteAndSizesNotNegative()` - _(no documentation)_
- `public void NullArguments_Throw()` - _(no documentation)_

## SelectionTransformsTextTests (class)

`public class SelectionTransformsTextTests`

Source: `tests/PressToShape.App.Tests/SelectionTransformsTextTests.cs:9-201`

_(no documentation)_

**Members**

- `public void Resize_PointTextBottomRightCorner_ScalesTheFontAndTheBoxUniformly()` - _(no documentation)_
- `public void Resize_PointTextEdgeHandle_ScalesFromThatAxis()` - _(no documentation)_
- `public void Resize_PointTextMuchSmaller_StopsAtTheSmallestFontSize()` - _(no documentation)_
- `public void Resize_PointTextMuchBigger_StopsAtTheLargestFontSize()` - _(no documentation)_
- `public void Resize_AreaText_ChangesOnlyTheBox()` - _(no documentation)_
- `public void Resize_PointTextAndRectangle_ScaleUniformlyAndOnlyTheTextChangesItsFont()` - _(no documentation)_
- `public void Resize_AreaTextAndRectangle_AreNotForcedToScaleUniformly()` - _(no documentation)_
- `public void Resize_RotatedPointText_ScalesTheFontLikeAnUprightOne()` - _(no documentation)_
- `public void SetSize_SinglePointTextWidth_ScalesTheFontAndTheHeightFollows()` - _(no documentation)_
- `public void SetSize_PointTextHeight_ScalesTheFontAndTheWidthFollows()` - _(no documentation)_
- `public void SetSize_AreaText_KeepsItsFont()` - _(no documentation)_
- `public void HasPointText_OnlyForPointTexts()` - _(no documentation)_
- `public void Resize_RectangleOnly_IsStillFree()` - _(no documentation)_
- `public void Drag_ResizeHandleOfAPointText_ScalesItAndTheBoxFollowsTheMeasuredSize()` - _(no documentation)_

## SelectionValuesTests (class)

`public class SelectionValuesTests`

Source: `tests/PressToShape.App.Tests/SelectionValuesTests.cs:9-107`

_(no documentation)_

**Members**

- `public void From_EmptyList_IsNull()` - _(no documentation)_
- `public void From_OneShape_GivesItsBoxRotationAndAppearance()` - _(no documentation)_
- `public void From_RotatedShape_UsesTheUnturnedBox()` - _(no documentation)_
- `public void From_SeveralShapes_GivesTheBoxAroundThemAndRotationZero()` - _(no documentation)_
- `public void From_SeveralEqualShapes_IsNotMixed()` - _(no documentation)_
- `public void From_DifferentAppearances_AreMixedPerProperty()` - _(no documentation)_
- `public void From_NoFillOnAllShapes_IsNullAndNotMixed()` - _(no documentation)_
- `public void Mixed_Of_HandlesEmptyOneAndManyValues()` - _(no documentation)_
- `public void From_Null_Throws()` - _(no documentation)_

## SettingsBarViewModelTests (class)

`public sealed class SettingsBarViewModelTests`

Source: `tests/PressToShape.App.Tests/SettingsBarViewModelTests.cs:15-283`

_(no documentation)_

**Members**

- `public void Content_WithNothingSelected_FollowsTheTool(string tool, string content)` - _(no documentation)_
- `public void Content_WithASelection_IsItsSettings()` - _(no documentation)_
- `public void Content_WithPickedNodes_OffersTheNodeButtons(string tool)` - _(no documentation)_
- `public void IsVisible_WithAPanelOpenOrDuringADrag_Stays()` - _(no documentation)_
- `public void Content_WhileThePointerIsDown_HoldsAndCatchesUpOnRelease()` - _(no documentation)_
- `public void Content_DuringADrag_HoldsAndCatchesUpAfterwards()` - _(no documentation)_
- `public Task IsEnabled_WhileSimplifyingOrTheRingIsOpen_IsFalse()` - _(no documentation)_
- `public void IsEnabled_WhileCropping_IsFalse()` - _(no documentation)_
- `public void More_OpensThePanelAtTheSection(string tool, string section)` - _(no documentation)_
- `public void SliderValue_WhileDragging_ShowsTheDraggedValueAndKeepsItAfterwards()` - _(no documentation)_
- `public void ColorButtons_WithNothingSelected_FollowTheTool(string tool, bool fill, bool stroke, bool brush, bool sketch)` - _(no documentation)_
- `public void ColorButtons_WithASelection_FollowTheContent()` - _(no documentation)_
- `public void ColorButtons_OnASketchLayer_ShowTheSketchColorWithoutADrawingTool(string tool)` - _(no documentation)_
- `public void ColorButtons_DuringADrag_HoldStill()` - _(no documentation)_
- `public void IsVisible_WithASketchTool_NeedsASettingBesidesMore(string tool, bool visible)` - _(no documentation)_
- `public void KnifeGap_SliderAndMore_SetTheGapAndOpenTheKnifeSection()` - _(no documentation)_

## SettingsBarViewTests (class)

`public sealed class SettingsBarViewTests`

Source: `tests/PressToShape.App.Tests/SettingsBarViewTests.cs:23-320`

_(no documentation)_

**Members**

- `public void Bar_AppearingAndGoing_TakesHeightFromTheCanvasAndKeepsTheArtboardInPlace()` - _(no documentation)_
- `public void Bar_IsUnderTheAppBarAcrossTheWidth_WithItsSettingsFromTheLeft()` - _(no documentation)_
- `public void Bar_WithTheBrush_IsShown()` - _(no documentation)_
- `public void Focus_InTheBar_KeepsTheTextEditing()` - _(no documentation)_
- `public void More_OpensThePanelAndUsesUpTheSection()` - _(no documentation)_
- `public void Press_OnABarButton_KeepsTheTextEditingAndFormatsTheText()` - _(no documentation)_
- `public void Press_OutsideAnOpenBarPopup_KeepsTheTextEditing()` - _(no documentation)_
- `public void Press_OnAMergeChoice_MergesAndClosesThePopup()` - _(no documentation)_
- `public void Hold_OnAnIconButton_ShowsItsNameAndDoesNotRunIt(string name, bool greyedOut)` - _(no documentation)_
- `public void Press_OnTheNodeTypeButtons_ChangesTheTypeEachTime()` - _(no documentation)_
- `public void SketchColorButton_OpensThePickerForTheSketchColor()` - _(no documentation)_
- `public void Column_HasNoColorSetting()` - _(no documentation)_

## SettingsDialogHostTests (class)

`public sealed class SettingsDialogHostTests`

Source: `tests/PressToShape.App.Tests/SettingsDialogHostTests.cs:11-183`

_(no documentation)_

**Members**

- `public Task ShowAsync_ViewModelClosesWithOk_ReturnsAndHidesTheSettings()` - _(no documentation)_
- `public Task ShowAsync_ViewModelCancels_ReturnsAndHidesTheSettings()` - _(no documentation)_
- `public Task Dismiss_SettingsOpen_ClosesThemWithoutAChoice()` - _(no documentation)_
- `public void Dismiss_NothingOpen_DoesNothing()` - _(no documentation)_
- `public Task ShowAsync_SecondRequest_WaitsForTheFirst()` - _(no documentation)_
- `public Task Back_OnAPage_GoesToTheListAndKeepsTheSettingsOpen()` - _(no documentation)_
- `public Task RequestBackAsync_SettingsOnAPage_GoesToTheListAndDoesNotLeave()` - _(no documentation)_
- `public Task RequestBackAsync_SettingsOnTheList_CancelsWithoutApplying()` - _(no documentation)_
- `public Task RequestLeaveAsync_SettingsOpen_ClosesThemAndStays()` - _(no documentation)_
- `public Task OverlaySettingsDialogs_Ok_AppliesTheValuesThroughTheShell()` - _(no documentation)_

## SettingsStoreTests (class)

`public sealed class SettingsStoreTests : IDisposable`

Source: `tests/PressToShape.App.Tests/SettingsStoreTests.cs:9-170`

_(no documentation)_

**Members**

- `public void Dispose()` - _(no documentation)_
- `public void Load_WithoutFile_ReturnsDefaults()` - _(no documentation)_
- `public void SaveThenLoad_RoundTrips_AndCreatesTheFolder()` - _(no documentation)_
- `public void Load_CorruptFile_ReturnsDefaults(string content)` - _(no documentation)_
- `public void Load_FileWithComments_IsAccepted()` - _(no documentation)_
- `public void UnknownEntries_SurviveARoundTrip()` - _(no documentation)_
- `public void Save_ToAnImpossiblePath_DoesNotThrow()` - _(no documentation)_
- `public void FailedWrite_LeavesAnExistingFileUntouched()` - _(no documentation)_
- `public void Save_LeavesNoTemporaryFiles()` - _(no documentation)_
- `public void Save_WritesIndentedJsonWithoutAByteOrderMark()` - _(no documentation)_
- `public void DefaultPath_IsInsideTheApplicationDataFolder()` - _(no documentation)_
- `public void Constructor_RequiresAPath()` - _(no documentation)_

## SettingsViewHeadlessTests (class)

`public sealed class SettingsViewHeadlessTests`

Source: `tests/PressToShape.App.Tests/SettingsViewHeadlessTests.cs:20-182`

_(no documentation)_

**Members**

- `public void SettingsView_ShowsTheThreeCategoriesAndTheGeneralPage()` - _(no documentation)_
- `public void SettingsView_SelectingACategory_ShowsItsPageAndKeepsTheEnteredValues()` - _(no documentation)_
- `public void SettingsView_InvalidSpacing_ShowsTheErrorAndDisablesOk()` - _(no documentation)_
- `public void SettingsWindow_Cancel_ClosesTheWindow()` - _(no documentation)_
- `public void TabletSettingsView_ShowsTheListFirstThenThePageThenTheList()` - _(no documentation)_
- `public void TabletSettingsView_TappingACategory_OpensItsPage()` - _(no documentation)_
- `public void TabletSettingsView_Buttons_HaveTouchSize()` - _(no documentation)_

## SettingsViewModelNavigationTests (class)

`public sealed class SettingsViewModelNavigationTests`

Source: `tests/PressToShape.App.Tests/SettingsViewModelNavigationTests.cs:10-242`

_(no documentation)_

**Members**

- `public void Constructor_Categories_AreGeneralCanvasSnappingWithGeneralSelected()` - _(no documentation)_
- `public void Constructor_Pages_AreTheMatchingPageViewModelsOfTheSameSettings()` - _(no documentation)_
- `public void SelectedCategory_Changed_KeepsTheEnteredValues()` - _(no documentation)_
- `public void RestoreDefaults_Canvas_ResetsOnlyTheCanvasValues()` - _(no documentation)_
- `public void RestoreDefaults_Canvas_UsesTheRulerDefaultOfTheLayout()` - _(no documentation)_
- `public void RestoreDefaults_Snapping_ResetsOnlyTheSnappingValues()` - _(no documentation)_
- `public void RestoreDefaults_General_ChoosesTheLanguageOfTheSystem(string systemCulture, string expected)` - _(no documentation)_
- `public void RestoreDefaults_AnyCategory_AppliesNothing()` - _(no documentation)_
- `public void RestoreDefaults_Canvas_ClearsAnInvalidSpacing()` - _(no documentation)_
- `public void OkCommand_ValidValues_RaisesCloseRequestedWithTrue()` - _(no documentation)_
- `public void OkCommand_InvalidSpacing_CannotRunAndRaisesNothing()` - _(no documentation)_
- `public void CancelCommand_Always_RaisesCloseRequestedWithFalse()` - _(no documentation)_
- `public void GridSpacingText_Invalid_MarksTheCanvasCategory()` - _(no documentation)_
- `public void OpenCategoryCommand_Category_ShowsItsPage()` - _(no documentation)_
- `public void BackCommand_OnAPage_ShowsTheListAndKeepsTheValues()` - _(no documentation)_
- `public void BackCommand_OnTheList_Cancels()` - _(no documentation)_

## SettingsViewModelTests (class)

`public sealed class SettingsViewModelTests`

Source: `tests/PressToShape.App.Tests/SettingsViewModelTests.cs:13-212`

_(no documentation)_

**Members**

- `public void Apply_AutosaveSwitchedOff_IsStored()` - _(no documentation)_
- `public void Constructor_CurrentValues_AreCopied()` - _(no documentation)_
- `public void Constructor_GermanLanguage_ShowsSpacingWithTheLocalizerCulture()` - _(no documentation)_
- `public void Setters_ChangedValues_WriteNothingBeforeApply()` - _(no documentation)_
- `public void Apply_ChangedValues_AreWrittenAndSavedOncePerValue()` - _(no documentation)_
- `public void Apply_NothingChanged_DoesNotSave()` - _(no documentation)_
- `public void Apply_OtherLanguage_SwitchesTheLanguage()` - _(no documentation)_
- `public void Apply_UnknownSettings_AreKept()` - _(no documentation)_
- `public void GridSpacingText_Invalid_SetsTheErrorAndDisablesApply(string text)` - _(no documentation)_
- `public void GridSpacingText_Valid_ClearsTheError(string language, string text)` - _(no documentation)_
- `public void Apply_InvalidSpacing_KeepsTheOldSpacingAndStillAppliesTheRest()` - _(no documentation)_
- `public void GridSpacingText_Changed_RaisesPropertyChangedForTheErrorAndCanApply()` - _(no documentation)_

## ShortcutPageTests (class)

`public class ShortcutPageTests`

Source: `tests/PressToShape.App.Tests/ShortcutPageTests.cs:13-65`

_(no documentation)_

**Members**

- `public void MenuTable_HasExactlyTheMenuShortcuts()` - _(no documentation)_
- `public void ToolTable_HasExactlyTheToolKeys()` - _(no documentation)_

## SimplifyBarTests (class)

`public class SimplifyBarTests`

Source: `tests/PressToShape.App.Tests/SimplifyBarTests.cs:16-86`

_(no documentation)_

**Members**

- `public Task ViewModel_ShowsTheNodeCountAndThePreview()` - _(no documentation)_
- `public Task EscapeOnTheCanvas_ClosesTheBar()` - _(no documentation)_
- `public void View_ShowsOverTheCanvas_AndEscapeOnItClosesIt()` - _(no documentation)_

## SimplifySessionTests (class)

`public class SimplifySessionTests`

Source: `tests/PressToShape.App.Tests/SimplifySessionTests.cs:13-131`

_(no documentation)_

**Members**

- `public Task Start_ShowsTheResultWithoutChangingTheDocument()` - _(no documentation)_
- `public Task Apply_RecordsOneStepAndCloses()` - _(no documentation)_
- `public Task Apply_NothingRemoved_RecordsNoStep()` - _(no documentation)_
- `public Task CancelOrAChange_ClosesWithoutSimplifying(string change)` - _(no documentation)_
- `public Task SetStrength_LargePaths_OnlyTheLatestResultCounts()` - _(no documentation)_
- `public void CanStart_NoPathSelected_IsFalse()` - _(no documentation)_

## SketchExportTests (class)

`public class SketchExportTests`

Source: `tests/PressToShape.App.Tests/SketchExportTests.cs:9-48`

_(no documentation)_

**Members**

- `public void Options_ByDefault_LeaveSketchesOut()` - _(no documentation)_
- `public void Options_Ticked_IncludeSketchesInEveryFormat(int format)` - _(no documentation)_
- `public void Dialog_WithoutASketch_HidesTheOption()` - _(no documentation)_

## SketchFileTests (class)

`public class SketchFileTests`

Source: `tests/PressToShape.App.Tests/SketchFileTests.cs:16-95`

_(no documentation)_

**Members**

- `public Task SaveAs_DrawingOverTheLimit_WritesNothingAndSaysWhy()` - _(no documentation)_
- `public Task Open_DamagedSketch_OpensAndSaysSo()` - _(no documentation)_
- `public Task DrawingSaver_DrawingOverTheLimit_KeepsTheStoredOneAndSaysWhy()` - _(no documentation)_

## SketchFillTests (class)

`public class SketchFillTests`

Source: `tests/PressToShape.App.Tests/SketchFillTests.cs:9-94`

_(no documentation)_

**Members**

- `public SketchFillTests()` - _(no documentation)_
- `public void Tap_FillsTheAreaAndRecordsOneStep()` - _(no documentation)_
- `public void Undo_AfterAFill_EmptiesTheSketchAgain()` - _(no documentation)_
- `public void Tap_OutsideTheArtboard_DoesNothing()` - _(no documentation)_
- `public void Tap_OnALockedLayer_DoesNothing()` - _(no documentation)_
- `public void Abort_BeforeTheRelease_DoesNotFill()` - _(no documentation)_
- `public void Tap_OnAnArtboardTooLargeToFill_ReportsItAndChangesNothing()` - _(no documentation)_

## SketchImportTests (class)

`public class SketchImportTests`

Source: `tests/PressToShape.App.Tests/SketchImportTests.cs:14-133`

_(no documentation)_

**Members**

- `public SketchImportTests()` - _(no documentation)_
- `public Task Import_OnASketchLayer_FloatsInTheMiddle()` - _(no documentation)_
- `public Task Import_Confirmed_BecomesPixels()` - _(no documentation)_
- `public Task Import_Cancelled_LeavesTheSketch()` - _(no documentation)_
- `public Task Import_TwoPictures_ArePlacedOneAfterAnother()` - _(no documentation)_
- `public Task Snapshot_WhilePicturesWait_KeepsAllOfThem()` - _(no documentation)_
- `public Task Tap_Outside_WithThePencil_PlacesAndDrawsNothing()` - _(no documentation)_
- `public Task Import_OfAPictureThatCannotBeDecoded_SaysSo()` - _(no documentation)_

## SketchInteractionTests (class)

`public class SketchInteractionTests`

Source: `tests/PressToShape.App.Tests/SketchInteractionTests.cs:11-198`

_(no documentation)_

**Members**

- `public SketchInteractionTests()` - _(no documentation)_
- `public void Pencil_WithShift_IsOneLevelLine()` - _(no documentation)_
- `public void SketchEraser_WithShift_ErasesOnlyAlongTheStraightLine()` - _(no documentation)_
- `public void Stroke_ShiftReleasedBeforeThePenLifts_BringsTheFreehandStrokeBack()` - _(no documentation)_
- `public void Pencil_PressMoveRelease_RecordsOneStep()` - _(no documentation)_
- `public void Pencil_WhileDrawing_ShowsThePixelsWithoutChangingTheDocument()` - _(no documentation)_
- `public void Pencil_WithoutAPen_DrawsAtMediumPressure()` - _(no documentation)_
- `public void Eraser_OverALine_RemovesIt_AsOneStep()` - _(no documentation)_
- `public void Eraser_OnAnEmptySketch_RecordsNothing()` - _(no documentation)_
- `public void Pencil_OnAHiddenOrLockedLayer_DoesNothing(bool visible, bool locked)` - _(no documentation)_
- `public void Abort_DuringAStroke_LeavesNoTrace()` - _(no documentation)_

## SketchLayerTests (class)

`public class SketchLayerTests`

Source: `tests/PressToShape.App.Tests/SketchLayerTests.cs:11-91`

_(no documentation)_

**Members**

- `public SketchLayerTests()` - _(no documentation)_
- `public void AddSketch_PutsAnActiveSketchLayerAtTheBottom_AsOneStep()` - _(no documentation)_
- `public void CanDraw_SketchLayerActive_IsFalse()` - _(no documentation)_
- `public void Paste_OnASketchLayer_ChangesNothingAndSaysWhy()` - _(no documentation)_
- `public void MoveSelection_ToASketchLayer_ChangesNothingAndSaysWhy()` - _(no documentation)_
- `public void LayerRow_OfASketchLayer_IsMarked()` - _(no documentation)_

## SketchReferenceTests (class)

`public class SketchReferenceTests`

Source: `tests/PressToShape.App.Tests/SketchReferenceTests.cs:11-145`

_(no documentation)_

**Members**

- `public SketchReferenceTests()` - _(no documentation)_
- `public void Load_Confirmed_IsOneStepUnderTheLayer()` - _(no documentation)_
- `public void Load_Cancelled_AddsNothing()` - _(no documentation)_
- `public void Adjust_Moved_KeepsTheNewPlace()` - _(no documentation)_
- `public void Adjust_Unchanged_RecordsNothing()` - _(no documentation)_
- `public void FadeAndRemove_AreOneStepEach()` - _(no documentation)_
- `public void Load_AgainOverAFadedOne_KeepsTheFade()` - _(no documentation)_
- `public Task Merge_WithTwoReferences_Asks(bool visible)` - _(no documentation)_
- `public Task Merge_WithTwoReferences_Cancelled_MergesNothing()` - _(no documentation)_
- `public void Snapshot_WhilePlacing_KeepsTheReference()` - _(no documentation)_

## SketchRenderTests (class)

`public class SketchRenderTests`

Source: `tests/PressToShape.App.Tests/SketchRenderTests.cs:14-116`

_(no documentation)_

**Members**

- `public void Build_SketchLayer_LiesInItsPlaceAndFades()` - _(no documentation)_
- `public void Build_SketchParts_LeaveOutWhatIsNotAskedFor(int parts, int expected)` - _(no documentation)_
- `public void Build_HiddenSketchLayer_IsLeftOut()` - _(no documentation)_
- `public void Paint_Tiles_MeetWithoutASeamAndAreCutToTheArtboard()` - _(no documentation)_
- `public void Keep_TilesNoLongerShown_LosesTheirImages()` - _(no documentation)_
- `public void Paint_WithOpacity_Fades()` - _(no documentation)_

## SketchSettingsTests (class)

`public class SketchSettingsTests`

Source: `tests/PressToShape.App.Tests/SketchSettingsTests.cs:7-60`

_(no documentation)_

**Members**

- `public void SketchPreferences_AreKept()` - _(no documentation)_
- `public void SketchPreferences_WithoutStoredValues_AreGraphiteWithTheDefaultSizes()` - _(no documentation)_
- `public void SketchSize_OfPencilAndEraser_AreSeparate()` - _(no documentation)_
- `public void SketchColor_ChosenForSketching_LeavesTheShapeColors()` - _(no documentation)_

## SketchToolColumnTests (class)

`public class SketchToolColumnTests`

Source: `tests/PressToShape.App.Tests/SketchToolColumnTests.cs:11-105`

_(no documentation)_

**Members**

- `public SketchToolColumnTests()` - _(no documentation)_
- `public void VisibleTools_FollowTheActiveLayer()` - _(no documentation)_
- `public void ActiveTool_IsRestoredPerLayerType()` - _(no documentation)_
- `public void ActiveTool_UndoOfAddSketch_ReturnsTheShapeTool()` - _(no documentation)_
- `public void TrySelectByKey_SharedKey_SelectsTheToolOfTheLayer(char key, string onSketch, string onShapes)` - _(no documentation)_
- `public void TrySelectByKey_ToolOfTheOtherLayerType_DoesNothing()` - _(no documentation)_
- `public void Selection_WhileASketchLayerIsActive_StaysEmpty()` - _(no documentation)_

## SmartSnapSizeTests (class)

`public sealed class SmartSnapSizeTests`

Source: `tests/PressToShape.App.Tests/SmartSnapSizeTests.cs:12-131`

_(no documentation)_

**Members**

- `public void Width_SnapsToTheWidthOfAnotherBox_RightEdgeDragged()` - _(no documentation)_
- `public void Width_LeftEdgeDragged_TheOffsetPointsTheOtherWay()` - _(no documentation)_
- `public void Height_Snaps()` - _(no documentation)_
- `public void WidthAndHeightAtOnce_GiveTwoCandidates()` - _(no documentation)_
- `public void AxisWithoutAMovingEdge_IsSkipped()` - _(no documentation)_
- `public void OutsideTolerance_GivesNothing()` - _(no documentation)_
- `public void FromCenter_TheOffsetIsHalf()` - _(no documentation)_
- `public void Markers_BracketTheDraggedBoxAsItWillBe_AndTheMatchingBox()` - _(no documentation)_
- `public void Markers_LeftEdgeDragged_KeepTheRightEdgeFixed()` - _(no documentation)_
- `public void Markers_FromCenter_StayCentered()` - _(no documentation)_
- `public void TheNearestOfSeveralSizes_Wins()` - _(no documentation)_
- `public void ZeroNaNAndNegativeInput_GiveNothing()` - _(no documentation)_

## SmartSnapSpacingTests (class)

`public sealed class SmartSnapSpacingTests`

Source: `tests/PressToShape.App.Tests/SmartSnapSpacingTests.cs:12-138`

_(no documentation)_

**Members**

- `public void EqualToAnExistingGap_OnTheRightOfANeighbour()` - _(no documentation)_
- `public void EqualToAnExistingGap_OnTheLeftOfANeighbour()` - _(no documentation)_
- `public void CenteredBetweenTwoNeighbours()` - _(no documentation)_
- `public void CenteredBetweenTwoNeighbours_OutsideTolerance_GivesNothing()` - _(no documentation)_
- `public void Vertical_WorksLikeHorizontal()` - _(no documentation)_
- `public void OutsideTolerance_GivesNothing()` - _(no documentation)_
- `public void ToleranceDecidesWhetherItSnaps()` - _(no documentation)_
- `public void NoNeighbours_GivesNothing()` - _(no documentation)_
- `public void ABoxWithoutAnExistingEqualGapAndOneNeighbour_GivesNothing()` - _(no documentation)_
- `public void BadInput_GivesNothing()` - _(no documentation)_
- `public void MarkersMarkAtMostThreeExistingGaps()` - _(no documentation)_

## SmartTargetsTests (class)

`public sealed class SmartTargetsTests`

Source: `tests/PressToShape.App.Tests/SmartTargetsTests.cs:12-196`

_(no documentation)_

**Members**

- `public void Collect_EmptyDocument_HasNothing()` - _(no documentation)_
- `public void Collect_HiddenLockedAndExcluded()` - _(no documentation)_
- `public void Collect_HiddenLayer_AndHiddenGroupMembers_AreLeftOut()` - _(no documentation)_
- `public void Collect_GroupCountsByItsOwnBox_AndItsMembersToo()` - _(no documentation)_
- `public void Collect_ExcludedGroup_KeepsItsMembers()` - _(no documentation)_
- `public void Gaps_ARow_AreBetweenNeighboursOnly()` - _(no documentation)_
- `public void Gaps_AColumn_AreVertical()` - _(no documentation)_
- `public void Gaps_BoxesThatDoNotOverlapOnTheOtherAxis_HaveNoGap()` - _(no documentation)_
- `public void Gaps_TouchingOrOverlappingBoxes_HaveNoGap()` - _(no documentation)_
- `public void Gaps_PositionIsInTheMiddleOfTheOverlap()` - _(no documentation)_
- `public void Gaps_UseTheNearestNeighbourOfEachBox()` - _(no documentation)_
- `public void Boxes_AreTheBoundsOfTheTurnedOutline()` - _(no documentation)_
- `public void Sizes_AreSortedAndSkipZero()` - _(no documentation)_
- `public void FindGaps_ReturnsTheOnesWithinTheTolerance_NearestFirst()` - _(no documentation)_
- `public void FindGaps_BadInput_FindsNothing()` - _(no documentation)_
- `public void FindSize_NearestWithinTolerance_SmallerOnATie()` - _(no documentation)_
- `public void Collect_ThousandBoxes_IsFast()` - _(no documentation)_

## SnapPreferencesSmartTests (class)

`public sealed class SnapPreferencesSmartTests`

Source: `tests/PressToShape.App.Tests/SnapPreferencesSmartTests.cs:8-91`

_(no documentation)_

**Members**

- `public void Defaults_SmartGuidesOff_ShowGuidesOn()` - _(no documentation)_
- `public void Setters_AreRestoredByANewInstance()` - _(no documentation)_
- `public void DamagedValues_GiveTheDefaults(string stored)` - _(no documentation)_
- `public void Setters_OtherEntriesSurvive()` - _(no documentation)_
- `public void Setters_RaiseChangedOncePerRealChange()` - _(no documentation)_
- `public void Switches_DoNotChangeTheSnapSettings()` - _(no documentation)_

## SnapPreferencesTests (class)

`public sealed class SnapPreferencesTests`

Source: `tests/PressToShape.App.Tests/SnapPreferencesTests.cs:8-187`

_(no documentation)_

**Members**

- `public void Constructor_EmptyStore_UsesDefaults()` - _(no documentation)_
- `public void Constructor_EmptyStore_MatchesThePublicDefaults()` - _(no documentation)_
- `public void Constructor_EmptyStore_RulersFollowTheLayoutDefault(bool defaultShowRulers)` - _(no documentation)_
- `public void Setters_Changed_AreRestoredByANewInstance()` - _(no documentation)_
- `public void Constructor_InvalidStoredSpacing_UsesTheDefault(string stored)` - _(no documentation)_
- `public void Constructor_DamagedBooleans_UseTheDefaults()` - _(no documentation)_
- `public void GridSpacing_AtTheLimits_IsAccepted(double value)` - _(no documentation)_
- `public void GridSpacing_Invalid_KeepsTheOldValueAndSavesNothing(double value)` - _(no documentation)_
- `public void Setters_OtherSettingsEntries_AreKept()` - _(no documentation)_
- `public void Setters_RealChange_RaiseChangedOncePerChange()` - _(no documentation)_
- `public void Setters_NotPersisting_SaveNothingButStillChange()` - _(no documentation)_

## SnapTargetsTests (class)

`public sealed class SnapTargetsTests`

Source: `tests/PressToShape.App.Tests/SnapTargetsTests.cs:11-217`

_(no documentation)_

**Members**

- `public void Collect_EmptyDocument_GivesOnlyTheArtboard()` - _(no documentation)_
- `public void Collect_Shape_AddsEdgesAndCenterOfItsBox()` - _(no documentation)_
- `public void Collect_RotatedShape_UsesTheBoundsOfTheTurnedOutline()` - _(no documentation)_
- `public void Collect_HiddenAndLockedShapes_HiddenLeftOutLockedKept()` - _(no documentation)_
- `public void Collect_HiddenLayer_IsLeftOut()` - _(no documentation)_
- `public void Collect_ExcludedShape_GivesNothing()` - _(no documentation)_
- `public void Collect_Group_AddsItsOwnBoxAndTheBoxesOfItsMembers()` - _(no documentation)_
- `public void Collect_ExcludedGroup_KeepsItsOtherMembers()` - _(no documentation)_
- `public void Collect_HiddenGroup_LeavesOutItsMembers()` - _(no documentation)_
- `public void Collect_Path_AddsItsAnchorNodes()` - _(no documentation)_
- `public void Collect_RotatedPath_AddsTheNodesWhereTheyAreOnTheScreen()` - _(no documentation)_
- `public void WithNodes_AddsNodeTargetsOnBothAxes()` - _(no documentation)_
- `public void TryFindNearest_WithinTolerance_ReturnsTheNearest()` - _(no documentation)_
- `public void TryFindNearest_ToleranceIsInclusiveAndOutsideFindsNothing()` - _(no documentation)_
- `public void TryFindNearest_BeyondBothEndsAndNoTargets_Works()` - _(no documentation)_
- `public void TryFindNearest_NonFiniteInput_FindsNothing()` - _(no documentation)_
- `public void TryFindNearest_YAxis_UsesTheYTargets()` - _(no documentation)_
- `public void Collect_TargetsKeepTheExtentAlongTheOtherAxis()` - _(no documentation)_

## SnapperExtrasTests (class)

`public sealed class SnapperExtrasTests`

Source: `tests/PressToShape.App.Tests/SnapperExtrasTests.cs:10-217`

_(no documentation)_

**Members**

- `public void Extra_BeatsAFartherEdge_AndCarriesItsMarkers()` - _(no documentation)_
- `public void Edge_BeatsAFartherExtra()` - _(no documentation)_
- `public void Extra_BeatsAGridLine_EvenWhenTheGridLineIsNearer()` - _(no documentation)_
- `public void Extra_WorksWithSnapToObjectsOff()` - _(no documentation)_
- `public void Extra_ActsOnItsOwnAxisOnly_AndOutsideToleranceOrNaNIsIgnored()` - _(no documentation)_
- `public void Extra_TheSmallestOfSeveral_Wins()` - _(no documentation)_
- `public void Extra_ToleranceScalesWithZoom()` - _(no documentation)_
- `public void Extra_AxesAreIndependent()` - _(no documentation)_
- `public void Guide_IsATarget_ItsIdIsActive_AndItGetsNoGuideLine()` - _(no documentation)_
- `public void Guide_Horizontal_SnapsOnTheYAxis()` - _(no documentation)_
- `public void Guide_WinsATieAgainstAnObjectEdge()` - _(no documentation)_
- `public void Guide_NearerThanAnEdge_Wins_AndFartherLoses()` - _(no documentation)_
- `public void Guides_NotIncluded_AreNoTargets()` - _(no documentation)_
- `public void Guide_WithSnapToObjectsOff_DoesNotSnap()` - _(no documentation)_
- `public void Guide_BeatsAGridLine()` - _(no documentation)_
- `public void WithoutExtras_ResultsAreAsBefore()` - _(no documentation)_
- `public void Collect_GuidesGoToTheAxisOfTheirOrientation()` - _(no documentation)_
- `public void TryFindNearest_AGuideAtTheSameValueAsAnEdge_IsReturned()` - _(no documentation)_

## SnapperTests (class)

`public sealed class SnapperTests`

Source: `tests/PressToShape.App.Tests/SnapperTests.cs:10-219`

_(no documentation)_

**Members**

- `public void Snap_GridOn_PointNearALineMovesOntoIt()` - _(no documentation)_
- `public void Snap_GridOn_PointOutsideToleranceStays()` - _(no documentation)_
- `public void Snap_ToleranceIsEightScreenPixelsAtAnyZoom(double zoom, double distanceInDocumentUnits, bool snaps)` - _(no documentation)_
- `public void Snap_BothOff_ChangesNothing()` - _(no documentation)_
- `public void Snap_ObjectsOn_SnapsToEdgeAndShowsGuide()` - _(no documentation)_
- `public void Snap_ObjectTargetBeatsANearerGridLine()` - _(no documentation)_
- `public void Snap_ObjectsOnButNoneInRange_FallsBackToTheGrid()` - _(no documentation)_
- `public void Snap_AxesAreIndependent()` - _(no documentation)_
- `public void Snap_SeveralCandidates_TheSmallestDistanceDecides()` - _(no documentation)_
- `public void Snap_BoxAlignedWithATarget_ShowsAGuideForEveryAlignedCandidate()` - _(no documentation)_
- `public void Snap_GuideReachesFromTheTargetToTheDraggedBox()` - _(no documentation)_
- `public void Snap_GuideKeepsTheTargetExtentWithoutDraggedBounds()` - _(no documentation)_
- `public void Snap_ArtboardEdges_AreTargets()` - _(no documentation)_
- `public void Snap_NonFiniteCandidates_NeverGiveNaNOrInfinity(double bad)` - _(no documentation)_
- `public void Snap_UnusableZoom_GivesNoSnap(double zoom)` - _(no documentation)_
- `public void Snap_UnusableSpacing_SkipsTheGrid(double spacing)` - _(no documentation)_
- `public void Snap_ZeroSizeBox_Works()` - _(no documentation)_
- `public void Candidates_GiveEdgesAndCenter()` - _(no documentation)_
- `public void SnapSettingsFrom_ReadsThePreferences()` - _(no documentation)_

## SourceText (record)

`internal sealed record SourceText : IEquatable<SourceText>`

Source: `tests/PressToShape.App.Tests/SourceTexts.cs:10-10`

A translatable text found in the sources: its message id, optional context and where it was found.

**Members**

- `public SourceText(string? Context, string Text, string File)` - A translatable text found in the sources: its message id, optional context and where it was found.
- `public string? Context { get; init; }` - _(no documentation)_
- `public string File { get; init; }` - _(no documentation)_
- `public string Text { get; init; }` - _(no documentation)_

## SourceTexts (class)

`internal static class SourceTexts`

Source: `tests/PressToShape.App.Tests/SourceTexts.cs:16-63`

Finds the translatable texts in the App project, the way a gettext extraction would: T("..."), N("...") and TC("context", "...") in C#, and {loc:T '...'} in XAML.

**Members**

- `public IReadOnlyList<SourceText> FindAll()` - _(no documentation)_

## StartDialogTests (class)

`public sealed class StartDialogTests`

Source: `tests/PressToShape.App.Tests/StartDialogTests.cs:12-116`

_(no documentation)_

**Members**

- `public Task TryStart_Called_ShowsTheDialogOnlyOnce()` - _(no documentation)_
- `public Task TryStart_DialogClosedWithoutAChoice_KeepsTheBlankDefaultDocument()` - _(no documentation)_
- `public Task TryStart_SizeChosen_CreatesTheDocumentOfThatSize()` - _(no documentation)_
- `public Task TryStart_DialogFails_ReportsAndDoesNotThrow()` - _(no documentation)_
- `public Task NewCommand_Executed_ShowsTheDialogEachTime()` - _(no documentation)_
- `public void MainWindow_Opened_ShowsTheStartDialogOnce()` - _(no documentation)_

## StartRequestTests (class)

`public class StartRequestTests`

Source: `tests/PressToShape.App.Tests/StartRequestTests.cs:7-37`

_(no documentation)_

**Members**

- `public void FromArguments_RelativeAndFullPaths_GivesFullPathsInOrder()` - _(no documentation)_
- `public void FromArguments_OpenedByTheApp_DoesNotOfferRecovery()` - _(no documentation)_
- `public void FromArguments_None_OffersRecovery()` - _(no documentation)_

## StartWithFilesTests (class)

`public class StartWithFilesTests`

Source: `tests/PressToShape.App.Tests/StartWithFilesTests.cs:15-179`

_(no documentation)_

**Members**

- `public Task Start_WithOneFile_OpensItWithoutTheNewDocumentDialog()` - _(no documentation)_
- `public Task Start_WithSeveralFiles_OpensTheOthersInNewWindows()` - _(no documentation)_
- `public Task Start_FileMissing_TellsItAndShowsTheNewDocumentDialog()` - _(no documentation)_
- `public Task Start_CopyRestored_KeepsItAndOpensEveryFileInANewWindow()` - _(no documentation)_
- `public Task Start_OpenedByTheApp_DoesNotOfferRecovery()` - _(no documentation)_
- `public Task Start_NewWindowCannotBeStarted_TellsItAndGoesOn()` - _(no documentation)_
- `public void OpenInNewWindow_StartsTheProgramWithThePath(string? appImage, string running, string expected)` - _(no documentation)_
- `public void OpenInNewWindow_StartFails_ReturnsFalse()` - _(no documentation)_

## StatusBarSnapViewTests (class)

`public sealed class StatusBarSnapViewTests`

Source: `tests/PressToShape.App.Tests/StatusBarSnapViewTests.cs:16-121`

_(no documentation)_

**Members**

- `public void Toggles_ReflectTheStateAndChangeIt(bool tablet)` - _(no documentation)_
- `public void SpacingBox_ShowsTheSpacing_AndAppliesAValueOnEnter(bool tablet)` - _(no documentation)_
- `public void SpacingBox_InvalidValue_ComesBackToTheOldOne(bool tablet)` - _(no documentation)_
- `public void GuideToggles_ReflectTheStateAndChangeIt(bool tablet)` - _(no documentation)_

## StatusBarViewModelSnapTests (class)

`public sealed class StatusBarViewModelSnapTests`

Source: `tests/PressToShape.App.Tests/StatusBarViewModelSnapTests.cs:8-127`

_(no documentation)_

**Members**

- `public void Toggles_StartWithTheStateOfThePreferences()` - _(no documentation)_
- `public void Toggles_Set_ChangeThePreferences()` - _(no documentation)_
- `public void Toggles_ChangedElsewhere_RaisePropertyChanged()` - _(no documentation)_
- `public void Spacing_ValidText_IsApplied()` - _(no documentation)_
- `public void Spacing_AtTheLimitsAndDecimals_IsApplied(string text)` - _(no documentation)_
- `public void Spacing_InvalidText_IsRefusedAndTheOldValueComesBack(string text)` - _(no documentation)_
- `public void Spacing_ChangedElsewhere_UpdatesTheField()` - _(no documentation)_
- `public void Spacing_InGerman_ShowsAndAcceptsTheDecimalComma()` - _(no documentation)_

## StatusBarViewModelTests (class)

`public class StatusBarViewModelTests`

Source: `tests/PressToShape.App.Tests/StatusBarViewModelTests.cs:10-253`

_(no documentation)_

**Members**

- `public void Defaults_ShowNothingSelected_And100Percent()` - _(no documentation)_
- `public void FormatZoom_UsesInvariantCulture(double percent, string expected)` - _(no documentation)_
- `public void ZoomCommands_ChangeTheZoomText()` - _(no documentation)_
- `public void SetZoomCommand_AppliesAPreset()` - _(no documentation)_
- `public void ZoomChangedElsewhere_UpdatesTheText()` - _(no documentation)_
- `public void FitCommand_InvokesCallback()` - _(no documentation)_
- `public void HandButton_ActivatesHandTool()` - _(no documentation)_
- `public void Presets_AreTheZoomLevels()` - _(no documentation)_
- `public void PresetCommand_SetsTheZoom()` - _(no documentation)_
- `public void SelectionSummaryChange_RaisesNotification()` - _(no documentation)_
- `public void NothingSelected_IsTranslated_AndRefreshesOnLanguageChange()` - _(no documentation)_
- `public void WithASelection_TheSummaryShowsTheCount_AndGoesBackWhenCleared()` - _(no documentation)_
- `public void SeveralShapes_ShowTheTranslatedCount(int count, string expected)` - _(no documentation)_
- `public void SelectionTextFollowsTheSelectedCountOneByOne()` - _(no documentation)_
- `public void ZoomText_UsesTheDecimalSeparatorOfTheLanguage()` - _(no documentation)_
- `public void WholeNumberZoom_LooksTheSameInBothLanguages()` - _(no documentation)_
- `public void FormatZoom_GermanCulture_UsesAComma()` - _(no documentation)_
- `public void SelectedShapeWithoutDescription_ShowsOneSelected_AndTranslatesIt()` - _(no documentation)_

## StorageFileRegistryTests (class)

`public class StorageFileRegistryTests`

Source: `tests/PressToShape.App.Tests/StorageFileRegistryTests.cs:6-125`

_(no documentation)_

**Members**

- `public void Register_ReturnsAReferenceThatEndsWithTheFileName()` - _(no documentation)_
- `public void TryGet_ReturnsTheRegisteredFile()` - _(no documentation)_
- `public void Register_TheSameFileTwice_GivesTwoWorkingReferences()` - _(no documentation)_
- `public void TryGet_UnknownReference_ReturnsFalse(string reference)` - _(no documentation)_
- `public void Register_NameWithSeparatorsOrEmpty_StillEndsWithASingleName(string name, string expectedEnd)` - _(no documentation)_
- `public void IsReference_RecognizesOnlyTheRegistryPrefix(string path, bool expected)` - _(no documentation)_
- `public void IsReference_ForARegisteredFile_IsTrue()` - _(no documentation)_
- `public void Unregister_RegisteredReference_IsNoLongerFound()` - _(no documentation)_
- `public void Unregister_OneReference_KeepsTheOthers()` - _(no documentation)_
- `public void Unregister_UnknownOrNullReference_DoesNothing()` - _(no documentation)_

## StorageFileStoreTests (class)

`public class StorageFileStoreTests`

Source: `tests/PressToShape.App.Tests/StorageFileStoreTests.cs:11-184`

_(no documentation)_

**Members**

- `public StorageFileStoreTests()` - _(no documentation)_
- `public Task Read_PickedFile_ReturnsTheBytes()` - _(no documentation)_
- `public Task Read_EmptyFile_ReturnsNoBytes()` - _(no documentation)_
- `public Task Read_FileExactlyAtTheLimit_IsRead()` - _(no documentation)_
- `public Task Read_FileOverTheLimit_ThrowsInvalidDataException()` - _(no documentation)_
- `public Task Read_LargeFile_IsReadInSeveralChunks()` - _(no documentation)_
- `public Task Read_UnknownReference_ThrowsFileNotFoundException()` - _(no documentation)_
- `public Task Read_PlatformFailure_BecomesAnIOException()` - _(no documentation)_
- `public Task Write_ReplacesTheContent()` - _(no documentation)_
- `public Task Write_NewEmptyFile_WritesTheBytes()` - _(no documentation)_
- `public Task Write_FailingMidway_WhenTheRestoreFailsToo_StillThrowsTheOriginalError()` - _(no documentation)_
- `public Task Write_FailingMidway_WhenTheRestoreCanSucceed_LeavesTheOldContent()` - _(no documentation)_
- `public Task Write_WhenTheOldContentCannotBeRead_StillWrites()` - _(no documentation)_
- `public Task Write_CancelledBeforeStarting_DoesNotTouchTheFile()` - _(no documentation)_
- `public Task Write_UnknownReference_ThrowsFileNotFoundException()` - _(no documentation)_
- `public Task Write_NullBytes_Throws()` - _(no documentation)_
- `public void Constructor_NullRegistry_Throws()` - _(no documentation)_
- `public Task Release_PickedFile_MakesTheReferenceUnknown()` - _(no documentation)_
- `public Task Release_UnknownPath_DoesNothing()` - _(no documentation)_

## StoredPaletteCommandTests (class)

`public class StoredPaletteCommandTests`

Source: `tests/PressToShape.App.Tests/StoredPaletteCommandTests.cs:12-117`

_(no documentation)_

**Members**

- `public StoredPaletteCommandTests()` - _(no documentation)_
- `public Task Load_EmptyDrawing_CopiesTheColorsWithoutAQuestion()` - _(no documentation)_
- `public Task Load_DrawingWithSwatches_AsksFirst(string answer, int count)` - _(no documentation)_
- `public Task Save_NewName_StoresTheSwatches()` - _(no documentation)_
- `public Task Save_TakenName_AsksWhatToDo(string answer, string names, int changedOrAdded)` - _(no documentation)_
- `public Task Save_BuiltInName_DoesNotOfferReplace()` - _(no documentation)_
- `public Task Save_StoreFails_SaysSo()` - _(no documentation)_

## StraightStrokeTests (class)

`public sealed class StraightStrokeTests`

Source: `tests/PressToShape.App.Tests/StraightStrokeTests.cs:10-100`

_(no documentation)_

**Members**

- `public StraightStrokeTests()` - _(no documentation)_
- `public void Brush_WithShift_DrawsALevelLineOfTheSetWidth()` - _(no documentation)_
- `public void Brush_ShiftReleasedBeforeThePenLifts_BringsTheFreehandLineBack()` - _(no documentation)_
- `public void Brush_ShiftPressedDuringTheStroke_StraightensAllOfIt()` - _(no documentation)_
- `public void Brush_StraightFromTheEndOfALine_CarriesItOn()` - _(no documentation)_
- `public void Cut_WithShift_ShowsAStraightTrail(string tool)` - _(no documentation)_

## SvgGalleryImportTests (class)

`public sealed class SvgGalleryImportTests`

Source: `tests/PressToShape.App.Tests/SvgGalleryImportTests.cs:15-70`

_(no documentation)_

**Members**

- `public SvgGalleryImportTests()` - _(no documentation)_
- `public Task Import_Svg_MakesADrawingNamedAfterTheFile()` - _(no documentation)_
- `public Task AddSharedDrawing_SvgWithLeftOutParts_IsAddedAndTold()` - _(no documentation)_
- `public Task AddSharedDrawing_RefusedSvg_AddsNothing()` - _(no documentation)_

## SvgImportCommandTests (class)

`public sealed class SvgImportCommandTests`

Source: `tests/PressToShape.App.Tests/SvgImportCommandTests.cs:14-78`

_(no documentation)_

**Members**

- `public SvgImportCommandTests()` - _(no documentation)_
- `public Task Import_Svg_AddsItsLayersAboveTheActiveOneInOneStep()` - _(no documentation)_
- `public Task Import_SvgAndAFileThatIsNothing_ImportsTheOneAndNamesTheOther()` - _(no documentation)_
- `public Task Import_SvgWithLeftOutParts_TellsOnceForTheFile()` - _(no documentation)_
- `public Task Import_RefusedSvg_LeavesTheDrawing()` - _(no documentation)_

## SvgLoaderTests (class)

`public sealed class SvgLoaderTests`

Source: `tests/PressToShape.App.Tests/SvgLoaderTests.cs:13-56`

_(no documentation)_

**Members**

- `public void IsSvgText_Text_TellsWhetherItIsSvg(string? text, bool expected)` - _(no documentation)_
- `public Task ReadAsync_File_ReadsItsShapes()` - _(no documentation)_
- `public void MessageOf_NoNotes_IsNull()` - _(no documentation)_
- `public void MessageOf_Notes_IsOneMessageWithCountsAndNames()` - _(no documentation)_
- `public void MessageOf_PastedText_SaysSo()` - _(no documentation)_
- `public void ReasonOf_EveryError_HasItsOwnText()` - _(no documentation)_

## SvgOpenTests (class)

`public sealed class SvgOpenTests`

Source: `tests/PressToShape.App.Tests/SvgOpenTests.cs:13-92`

_(no documentation)_

**Members**

- `public SvgOpenTests()` - _(no documentation)_
- `public Task OpenStartFile_Svg_IsANewSavedDrawingWithoutAFile()` - _(no documentation)_
- `public Task SaveAs_AfterOpeningSvg_SuggestsItsNameAndLeavesItAlone()` - _(no documentation)_
- `public Task OpenStartFile_SvgWithLeftOutParts_TellsOnce()` - _(no documentation)_
- `public Task OpenStartFile_SvgOverALimit_ChangesNothing()` - _(no documentation)_

## SwatchesViewModelTests (class)

`public class SwatchesViewModelTests`

Source: `tests/PressToShape.App.Tests/SwatchesViewModelTests.cs:11-47`

_(no documentation)_

**Members**

- `public void Commands_NothingSelected_ChangeThePreset()` - _(no documentation)_
- `public void Commands_OnlyAnImageSelected_AreDisabled()` - _(no documentation)_

## SwatchesViewTests (class)

`public class SwatchesViewTests`

Source: `tests/PressToShape.App.Tests/SwatchesViewTests.cs:15-44`

_(no documentation)_

**Members**

- `public void NoneInThePickerOfASquare_RemovesTheFillInOneStep()` - _(no documentation)_

## SwitchableCommand (class)

`internal sealed class SwitchableCommand : ICommand`

Source: `tests/PressToShape.App.Tests/TestCommands.cs:7-26`

A command whose CanExecute can be switched by the test.

**Members**

- `public SwitchableCommand(bool canExecute)` - _(no documentation)_
- `public EventHandler? CanExecuteChanged` - _(no documentation)_
- `public int Executions { get; private set; }` - _(no documentation)_
- `public void Set(bool canExecute)` - _(no documentation)_
- `public bool CanExecute(object? parameter)` - _(no documentation)_
- `public void Execute(object? parameter)` - _(no documentation)_

## TabletPanelViewModelTests (class)

`public class TabletPanelViewModelTests`

Source: `tests/PressToShape.App.Tests/TabletPanelViewModelTests.cs:10-237`

_(no documentation)_

**Members**

- `public void New_IsClosedAndShowsNoTab()` - _(no documentation)_
- `public void Toggle_WhenClosed_OpensTheTab()` - _(no documentation)_
- `public void Toggle_TheOpenTab_ClosesThePanel()` - _(no documentation)_
- `public void Toggle_AnotherTab_SwitchesTheContentAndStaysOpen()` - _(no documentation)_
- `public void Open_WhenClosed_OpensTheTab()` - _(no documentation)_
- `public void Open_AnotherTab_Switches()` - _(no documentation)_
- `public void Open_TheOpenTab_KeepsItOpen()` - _(no documentation)_
- `public void Title_FollowsTheTabAndTheLanguage()` - _(no documentation)_
- `public void PropertyChanged_IsRaisedForOpenStateContentAndTitle()` - _(no documentation)_
- `public void Close_AppliesAFieldThatIsStillBeingTypedIn()` - _(no documentation)_
- `public void Close_WhenNothingIsBeingTypedIn_ChangesNothing()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_
- `public void Claims_WhileOpen_OnlyWithToolsThatAdd(string tool, bool claims)` - _(no documentation)_
- `public void Claims_WhileClosed_IsFalse()` - _(no documentation)_
- `public void Dismiss_ClosesThePanel()` - _(no documentation)_
- `public void RequestPrepare_BuildsOnlyOnce()` - _(no documentation)_
- `public void Open_WhilePreparing_EndsItAndShowsOnlyThatTab()` - _(no documentation)_

## TabletReceiveDrawingTests (class)

`public class TabletReceiveDrawingTests`

Source: `tests/PressToShape.App.Tests/TabletReceiveDrawingTests.cs:12-111`

_(no documentation)_

**Members**

- `public TabletReceiveDrawingTests()` - _(no documentation)_
- `public Task Arrive_AtTheGallery_CopiesAndOpensTheDrawing()` - _(no documentation)_
- `public Task Arrive_BeforeTheStart_WaitsForIt()` - _(no documentation)_
- `public Task Arrive_WithADrawingOpen_SavesItAndOpensTheNewOne()` - _(no documentation)_
- `public Task Arrive_Several_CopiesAllAndOpensTheFirst()` - _(no documentation)_
- `public Task Arrive_NotADrawing_TellsItAndAddsNothing(bool isTooLarge, bool isUnreadable)` - _(no documentation)_
- `public Task Arrive_WhileADialogIsOpen_WaitsUntilItCloses()` - _(no documentation)_

## TabletShellViewModelTests (class)

`public class TabletShellViewModelTests`

Source: `tests/PressToShape.App.Tests/TabletShellViewModelTests.cs:18-601`

_(no documentation)_

**Members**

- `public void Canvas_HandlesFollowTheLayout()` - _(no documentation)_
- `public void Shell_CreatesAllRegions()` - _(no documentation)_
- `public void ATool_ChosenFromAToolItem_IsTheActiveToolOfTheEditor()` - _(no documentation)_
- `public Task RequestBack_WithTheToolMenuOpen_OnlyClosesIt()` - _(no documentation)_
- `public void AnEdit_ShowsInTheToolbar_TheTitle_AndTheCanvas()` - _(no documentation)_
- `public void ASelection_ShowsInThePropertiesTab()` - _(no documentation)_
- `public void TheZoomOfTheStatusBar_IsTheZoomOfTheEditor()` - _(no documentation)_
- `public void TheToolbar_HasNoZoom_AndTheStatusBarIsMadeWithThePathEditor()` - _(no documentation)_
- `public Task Start_ShowsTheGallery_WithoutADialog()` - _(no documentation)_
- `public Task Start_OldCopies_BecomeDrawings()` - _(no documentation)_
- `public Task OpenATile_ShowsTheDrawingWithAFreshHistory()` - _(no documentation)_
- `public Task LeavingADrawing_SavesItAndShowsTheGallery(bool back)` - _(no documentation)_
- `public Task RequestBack_WithTheRingMenuOpen_ClosesOnlyTheRing()` - _(no documentation)_
- `public Task LeavingAnUnchangedNewDrawing_StoresNothing()` - _(no documentation)_
- `public Task Leaving_SaveFails_Asks(string answer, bool left)` - _(no documentation)_
- `public Task New_SavesTheOpenDrawingAndStartsTheNext()` - _(no documentation)_
- `public Task New_Cancelled_StaysInTheGallery()` - _(no documentation)_
- `public Task SaveACopy_WritesAFileWithoutConnectingIt()` - _(no documentation)_
- `public Task Preferences_HaveTheAutosaveSwitchOnTheDesktopOnly(bool desktop)` - _(no documentation)_
- `public Task Flush_WritesTheOpenDrawing()` - _(no documentation)_
- `public Task Leave_InTheGallery_EndsTheApp()` - _(no documentation)_
- `public Task Leave_WhileADialogIsOpen_ClosesItAsCancel_AndTheAppStays()` - _(no documentation)_
- `public Task Back_WhileADialogIsOpen_ClosesOnlyTheDialog()` - _(no documentation)_
- `public Task TryBack_WhileThePanelIsOpen_ClosesThePanelWithoutAMessage()` - _(no documentation)_
- `public Task TryBack_InTheGallery_LeavesTheApp()` - _(no documentation)_
- `public Task Back_WhileTheRenameDialogIsOpen_ClosesOnlyIt()` - _(no documentation)_
- `public Task Back_WhileSimplifyIsOpen_ClosesOnlyTheBar()` - _(no documentation)_
- `public Task Back_WhileThePanelIsOpen_ClosesOnlyThePanel_EvenWithUnsavedChanges()` - _(no documentation)_
- `public Task Back_WhileTheActionsPanelIsOpen_ClosesOnlyThePanel()` - _(no documentation)_
- `public Task Back_PressedRepeatedly_ClosesThePanelThenTheDrawing()` - _(no documentation)_
- `public Task NewDocument_WhileTheLayersPanelIsOpen_KeepsThePanelAndShowsTheNewDocument()` - _(no documentation)_
- `public Task RecentFiles_AreKept_ByDefault()` - _(no documentation)_
- `public Task RecentFiles_AreNotKept_WhenTheServicesSayNo()` - _(no documentation)_
- `public void TheActionsPanel_HasNoRecentFilesList()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## TabletStatusBarViewTests (class)

`public class TabletStatusBarViewTests`

Source: `tests/PressToShape.App.Tests/TabletStatusBarViewTests.cs:25-237`

_(no documentation)_

**Members**

- `public void Shell_TheStatusBar_IsUnderTheCanvas_RightOfTheLauncher()` - _(no documentation)_
- `public void Bar_ShowsTheSelectionSummaryAndTheZoom_AndTheZoomControlsWork()` - _(no documentation)_
- `public void Bar_TheControlsHaveAccessibleNames()` - _(no documentation)_
- `public void Bar_WithTheTouchSizes_EveryControlIsAtLeast48()` - _(no documentation)_
- `public void Bar_AfterALanguageChange_ShowsTheGermanTexts()` - _(no documentation)_
- `public void Bar_TheZoomList_IsClosedByTryCloseMenu_AndSaysSo()` - _(no documentation)_
- `public void Bar_WhileAnOperationRuns_ShowsWorkingOnTheTabletAndOnTheDesktop()` - _(no documentation)_

## TabletToolMenuViewsTests (class)

`public class TabletToolMenuViewsTests`

Source: `tests/PressToShape.App.Tests/TabletToolMenuViewsTests.cs:18-202`

_(no documentation)_

**Members**

- `public void ToolsButton_OpensTheMenuAboveTheStatusBar_AndASecondTapClosesIt()` - _(no documentation)_
- `public void Menu_APressOnTheCanvas_OnlyClosesIt()` - _(no documentation)_
- `public void Menu_Escape_ClosesIt()` - _(no documentation)_
- `public void Favorites_ATapSelectsTheTool()` - _(no documentation)_
- `public void Favorites_StandInTheMiddleBetweenTheTopAndTheStatusBar()` - _(no documentation)_
- `public void Favorites_StayPut_WhileTheSettingsBarComesAndGoes()` - _(no documentation)_
- `public void Favorites_FadeNearAStroke_AndReturnAfterIt()` - _(no documentation)_
- `public void Portrait_CoversEverything_AndLandscapeBringsItBack()` - _(no documentation)_

## TabletToolbarViewModelTests (class)

`public class TabletToolbarViewModelTests`

Source: `tests/PressToShape.App.Tests/TabletToolbarViewModelTests.cs:10-226`

_(no documentation)_

**Members**

- `public void NewDocument_IsShownAsUntitled_WithoutAStar()` - _(no documentation)_
- `public void AnEdit_PutsNoStarInFront()` - _(no documentation)_
- `public Task AfterSaveAs_TheTitleIsTheFileName_WithoutAStar()` - _(no documentation)_
- `public void TheTitle_FollowsTheLanguage()` - _(no documentation)_
- `public void UndoAndRedoButtons_AreNamed_AndDisabledWithoutHistory()` - _(no documentation)_
- `public void UndoAndRedoButtons_FollowTheHistory_AndChangeTheDocument()` - _(no documentation)_
- `public void UndoButtonChangesNotify_WhenTheHistoryChanges()` - _(no documentation)_
- `public void TheActionsPanel_IsTheOneThatWasGiven()` - _(no documentation)_
- `public void DuplicateAndDelete_AreDisabledWithoutSelection_AndNamed()` - _(no documentation)_
- `public void Duplicate_WithASelection_AddsACopyAndSelectsIt()` - _(no documentation)_
- `public void Delete_WithASelection_RemovesItAsOneUndoStep()` - _(no documentation)_
- `public void PanelButtons_AreProperties_Layers_History_InThatOrder()` - _(no documentation)_
- `public void PanelButton_Toggle_OpensThePanel_AndMarksOnlyItActive()` - _(no documentation)_
- `public void PanelButton_IsActive_NotifiesWhenThePanelChanges()` - _(no documentation)_
- `public void ButtonNames_FollowTheLanguage()` - _(no documentation)_
- `public void Constructor_NullArguments_Throw()` - _(no documentation)_

## TabletViewsTests (class)

`public class TabletViewsTests`

Source: `tests/PressToShape.App.Tests/TabletViewsTests.cs:21-774`

_(no documentation)_

**Members**

- `public void Toolbar_BuildsAndShowsTheTitle_AndHasNoZoom()` - _(no documentation)_
- `public void Toolbar_FollowsTheDocument_NameAndUndo()` - _(no documentation)_
- `public void Toolbar_TheButtonsHaveAccessibleNames()` - _(no documentation)_
- `public void Toolbar_WithTheTouchSizes_EveryControlIsAtLeast48()` - _(no documentation)_
- `public void Toolbar_TheMoreButton_OpensAndClosesThePanel_AndShowsThatItIsOpen()` - _(no documentation)_
- `public void Shell_APressOutsideTheActionsPanel_ClosesIt_AndDoesNotReachWhatIsBelow()` - _(no documentation)_
- `public void Shell_APressOnAnUnavailableAction_KeepsThePanelOpen()` - _(no documentation)_
- `public void Shell_Escape_ClosesTheActionsPanel()` - _(no documentation)_
- `public void Toolbar_HasThePanelIconsInOrder_AndTheOpenOneIsChecked()` - _(no documentation)_
- `public void Toolbar_DuplicateAndDelete_AreDisabledWithoutASelection_AndActOnIt()` - _(no documentation)_
- `public void Toolbar_FitsInOneRow_AtTheTabletWidths(int width)` - _(no documentation)_
- `public void TouchButton_IsTallerThanItsLabel_AndCentersIt(bool toggle)` - _(no documentation)_
- `public void Panel_WhileClosed_IsHiddenAndShowsNoContent()` - _(no documentation)_
- `public void Panel_ClosedAndOpenedAgain_KeepsTheViewAndItsScrollPosition()` - _(no documentation)_
- `public void Panel_AfterADrawingOpened_HasThePropertiesViewBuiltButNotShown()` - _(no documentation)_
- `public void Panel_ClosedWithAFocusedField_DropsTheFocus()` - _(no documentation)_
- `public void Panel_Open_ShowsTheTitleAndTheContentOfTheTab()` - _(no documentation)_
- `public void Panel_SwitchingTheTab_ShowsTheOtherContent()` - _(no documentation)_
- `public void Panel_ShowsTheSameInspectorAsTheShell()` - _(no documentation)_
- `public void Panel_HasTheWidthOfTheTheme()` - _(no documentation)_
- `public void Panel_WithTheTouchSizes_TheContentIsTouchSized()` - _(no documentation)_
- `public void Shell_ShowsEveryRegion_WithItsViewModel()` - _(no documentation)_
- `public void Shell_HasNoRulers_NoMenuBar_AndNoDesktopStatusBar()` - _(no documentation)_
- `public void Shell_IsTouchSized_WithoutAnyHelp()` - _(no documentation)_
- `public void Shell_Layout_ToolbarOnTop_CanvasAcrossTheWholeWidth_StatusBarBelow()` - _(no documentation)_
- `public void Shell_OpeningAndClosingThePanel_DoesNotChangeTheCanvas()` - _(no documentation)_
- `public void Shell_APressOnTheCanvas_WithADrawingTool_OnlyClosesThePanel_AndTheNextOneDraws()` - _(no documentation)_
- `public void Shell_APressOnTheCanvas_WithTheSelectTool_KeepsThePanelOpen()` - _(no documentation)_
- `public void Shell_APressOnAToolOrTheToolbar_KeepsThePanelOpen()` - _(no documentation)_
- `public void Shell_TheDialogOverlay_IsHidden_UntilADialogIsOpen_AndShowsItsTitleAndMessage()` - _(no documentation)_
- `public void Shell_TheDialogButtons_AreTouchSized()` - _(no documentation)_
- `public void Toolbar_ThePanelIcon_FollowsThePanelAlsoWhenThePanelClosesByItself()` - _(no documentation)_
- `public void Launcher_HasNoSwapOrResetButton_AndAFillAndAStrokeButtonOfAtLeast48()` - _(no documentation)_
- `public void ColorButtons_ShowTheirColor_AndFollowChanges()` - _(no documentation)_
- `public void ColorButton_ATap_OpensItsPickerAndNotThePropertiesPanel()` - _(no documentation)_

## TestFileServices (class)

`internal static class TestFileServices`

Source: `tests/PressToShape.App.Tests/FileServiceFakes.cs:259-283`

Creates the file services of the shell from fakes.

**Members**

- `public FileServices Create(FakeFileStore? files = null, FakeFileDialogs? dialogs = null, FakeMessageDialogs? messages = null, ISettingsStore? settings = null, ISettingsDialogs? settingsDialogs = null, IRecoveryStore? recovery = null, IRecoveryDialogs? recoveryDialogs = null, IExportDialogs? exportDialogs = null, IPaletteStore? palettes = null)` - _(no documentation)_

## TestSelection (class)

`internal static class TestSelection`

Source: `tests/PressToShape.App.Tests/TestSelection.cs:10-31`

Helpers that put shapes into the editor state and select them, the way tools would.

**Members**

- `public Guid[] AddAndSelect(EditorState state, int count = 1)` - Adds rectangles to the active layer (one history step) and selects all of them. Returns their ids.

## TestShell (class)

`internal sealed class TestShell : EditorShellViewModel`

Source: `tests/PressToShape.App.Tests/TestShell.cs:9-59`

The smallest shell: only what the base class gives every layout, with fake files, dialogs and settings. For testing the parts of a layout.

**Members**

- `public TestShell(ILocalizer? localizer = null)` - _(no documentation)_
- `public ILocalizer LocalizerForTests { get; }` - The localizer the shell was made with.
- `public FileMenuCommands FileCommandsForTests { get; }` - The commands behind the file items of a menu, which the base class keeps protected.
- `public EditMenuCommands EditCommandsForTests { get; }` - The commands behind the edit items of a menu, which the base class keeps protected.
- `public ObjectMenuCommands ObjectCommandsForTests { get; }` - _(no documentation)_
- `public PathMenuCommands PathCommandsForTests { get; }` - _(no documentation)_
- `public FakeFileStore Files { get; }` - _(no documentation)_
- `public FakeFileDialogs Dialogs { get; }` - _(no documentation)_
- `public FakeMessageDialogs Messages { get; }` - _(no documentation)_
- `public RectangleShape AddRectangle(double x = 100, double y = 100, double width = 200, double height = 100)` - Draws a rectangle on the active layer as one history step, without selecting it.
- `public RectangleShape AddAndSelectRectangle(double x = 100, double y = 100, double width = 200, double height = 100)` - Draws a rectangle and selects it.

**Relationships**

- Depends on (constructor) `PressToShape.App.Localization.ILocalizer`
- Depends on (constructor) `PressToShape.App.Tests.FakeFileDialogs`
- Depends on (constructor) `PressToShape.App.Tests.FakeFileStore`
- Depends on (constructor) `PressToShape.App.Tests.FakeMessageDialogs`
- Inherits `PressToShape.App.ViewModels.Editor.EditorShellViewModel`

## TextDefaultsTests (class)

`public class TextDefaultsTests`

Source: `tests/PressToShape.App.Tests/TextDefaultsTests.cs:7-70`

_(no documentation)_

**Members**

- `public void EditorState_NewState_HasTheInitialTextFormat()` - _(no documentation)_
- `public void RememberTextFormat_SetValues_AreKeptAndTheOthersStay()` - _(no documentation)_
- `public void RememberTextFormat_ChangesNotifyTheProperty()` - _(no documentation)_
- `public void RememberTextFormat_NewDocument_KeepsTheFormat()` - _(no documentation)_
- `public void NewText_UsesTheFormatAndTheGivenValues()` - _(no documentation)_

## TextEditFormatTests (class)

`public sealed class TextEditFormatTests`

Source: `tests/PressToShape.App.Tests/TextEditFormatTests.cs:8-125`

_(no documentation)_

**Members**

- `public void Settings_WhileATextIsEdited_ChangeTheDraftAndShowIt(bool isNew)` - _(no documentation)_
- `public void CommitTextEdit_AfterRestyling_RecordsOneStepWithTheSettings(bool isNew)` - _(no documentation)_
- `public void Outcome_WithTheFormatChangedAndChangedBack_IsNone()` - _(no documentation)_
- `public void FontSize_OnAPointText_MeasuresTheDraftAgain()` - _(no documentation)_
- `public void Snapshot_DuringARestyledEdit_HasTheSettings()` - _(no documentation)_

## TextEditResultTests (class)

`public class TextEditResultTests`

Source: `tests/PressToShape.App.Tests/TextEditResultTests.cs:10-78`

_(no documentation)_

**Members**

- `public void Snapshot_DuringDrag_LeavesThePreviewOut()` - _(no documentation)_
- `public void Snapshot_NewTextTyped_ContainsItWithoutAStep()` - _(no documentation)_
- `public void Snapshot_ExistingTextChanged_HasTheNewContent()` - _(no documentation)_
- `public void Snapshot_ExistingTextEmptied_RemovesIt()` - _(no documentation)_
- `public void Snapshot_UnchangedText_IsTheRecordedDocument()` - _(no documentation)_

## TextEditSessionTests (class)

`public class TextEditSessionTests`

Source: `tests/PressToShape.App.Tests/TextEditSessionTests.cs:7-101`

_(no documentation)_

**Members**

- `public void Outcome_NewTextWithContent_IsCreate()` - _(no documentation)_
- `public void Outcome_NewTextThatStaysEmpty_IsNone()` - _(no documentation)_
- `public void Outcome_NewTextTypedAndThenErased_IsNone()` - _(no documentation)_
- `public void Outcome_ExistingTextUnchanged_IsNone()` - _(no documentation)_
- `public void Outcome_ExistingTextChangedAndChangedBack_IsNone()` - _(no documentation)_
- `public void Outcome_ExistingTextWithOtherContent_IsUpdate()` - _(no documentation)_
- `public void Outcome_ExistingTextErased_IsDelete()` - _(no documentation)_
- `public void Outcome_WhiteSpaceOnly_CountsAsContent()` - _(no documentation)_
- `public void SetBox_KeepsTheContentAndTheId()` - _(no documentation)_

## TextEditorControlTests (class)

`public class TextEditorControlTests`

Source: `tests/PressToShape.App.Tests/TextEditorControlTests.cs:14-233`

_(no documentation)_

**Members**

- `public void Shape_Null_ShowsNothing()` - _(no documentation)_
- `public void Shape_Set_ShowsTheBoxAtTheTextWithItsFontAndContent()` - _(no documentation)_
- `public void Shape_AreaText_WrapsAtTheBoxWidthAndIsAtLeastAsHighAsTheBox()` - _(no documentation)_
- `public void Shape_AtZoomAndRotation_ScalesTheFontAndTurnsTheBox()` - _(no documentation)_
- `public void Typing_WritesTheContentBackToEditedText()` - _(no documentation)_
- `public void EditedText_ChangedFromOutside_UpdatesTheBoxWithoutEchoing()` - _(no documentation)_
- `public void Shape_StartsEditing_TheBoxGetsTheFocusWithTheCaretAtTheEnd()` - _(no documentation)_
- `public void Escape_RunsTheCommitCommandAndStopsTheKey()` - _(no documentation)_
- `public void OtherKeys_AreNotMarkedAsHandled_SoTheTextInputStillComes(Key key)` - _(no documentation)_
- `public void LosingTheFocusToAnotherControl_RunsTheCommitCommand()` - _(no documentation)_
- `public void LosingTheFocusWhileNotEditing_DoesNotRunTheCommitCommand()` - _(no documentation)_
- `public void LineHeight_IsGivenToTheBox()` - _(no documentation)_
- `public void Shape_SetBackToNull_HidesTheBoxAgain()` - _(no documentation)_

## ThemeResourceTests (class)

`public class ThemeResourceTests`

Source: `tests/PressToShape.App.Tests/ThemeResourceTests.cs:9-73`

_(no documentation)_

**Members**

- `public void ThemeFile_Exists()` - _(no documentation)_
- `public void LightAndDark_DefineTheSameResourceKeys()` - _(no documentation)_
- `public void SelectionBrushes_ExistInLightAndDark()` - _(no documentation)_
- `public void NoHexColors_OutsideThemeFile()` - _(no documentation)_

## ToolDefinitionsTests (class)

`public class ToolDefinitionsTests`

Source: `tests/PressToShape.App.Tests/ToolDefinitionsTests.cs:7-73`

_(no documentation)_

**Members**

- `public void All_ListsEveryTool_InMockupOrder()` - _(no documentation)_
- `public void All_CoversEveryEnumValue()` - _(no documentation)_
- `public void ShortcutKeys_AreUniqueAmongTheToolsOfALayerType(bool sketch)` - _(no documentation)_
- `public void FindByShortcut_KnownKey_ReturnsTool(char key, string expectedTool)` - _(no documentation)_
- `public void FindByShortcut_UnknownKey_ReturnsNull(char key)` - _(no documentation)_
- `public void ToolTip_ShowsShortcutWhenPresent()` - _(no documentation)_

## ToolFavoritesTests (class)

`public sealed class ToolFavoritesTests`

Source: `tests/PressToShape.App.Tests/ToolFavoritesTests.cs:9-109`

_(no documentation)_

**Members**

- `public void Constructor_EmptyStore_GivesTheDefaultsOfBothSets()` - _(no documentation)_
- `public void Constructor_NotAList_GivesTheDefaults(string stored)` - _(no documentation)_
- `public void Constructor_EmptyList_StaysEmpty()` - _(no documentation)_
- `public void Constructor_BadEntries_AreSkipped()` - _(no documentation)_
- `public void Constructor_MoreThanSix_AreCut()` - _(no documentation)_
- `public void TryToggle_PinsAtTheEndAndUnpins_AndIsRemembered()` - _(no documentation)_
- `public void TryToggle_SeventhTool_ChangesNothing()` - _(no documentation)_
- `public void TryToggle_ToolOfTheOtherLayerType_IsRefused()` - _(no documentation)_
- `public void MenuGroups_HoldEachToolOfTheLayerTypeOnce(bool sketch)` - _(no documentation)_

## ToolMenuViewModelTests (class)

`public class ToolMenuViewModelTests`

Source: `tests/PressToShape.App.Tests/ToolMenuViewModelTests.cs:9-118`

_(no documentation)_

**Members**

- `public void Groups_AtFirst_AreTheFiveGroupsWithTheFavoritesMarked()` - _(no documentation)_
- `public void SearchText_KeepsOnlyMatchingNames_IgnoringCase()` - _(no documentation)_
- `public void SearchText_WithoutAMatch_SaysSo()` - _(no documentation)_
- `public void Pick_OutsideEditMode_SelectsTheToolAndCloses()` - _(no documentation)_
- `public void Pick_InEditMode_PinsWithoutSelectingOrClosing()` - _(no documentation)_
- `public void Pick_ASeventhFavorite_SaysThatSixIsTheMost_UntilTheMenuCloses()` - _(no documentation)_
- `public void SketchLayer_ShowsItsGroupsAndItsFavorites()` - _(no documentation)_

## ToolbarOverflowTests (class)

`public sealed class ToolbarOverflowTests`

Source: `tests/PressToShape.App.Tests/ToolbarOverflowTests.cs:6-26`

_(no documentation)_

**Members**

- `public void CountFitting_Width_KeepsTheFirstGroups(double available, int expected)` - _(no documentation)_
- `public void CountFitting_NoGroups_IsZero()` - _(no documentation)_

## ToolbarViewModelTests (class)

`public class ToolbarViewModelTests`

Source: `tests/PressToShape.App.Tests/ToolbarViewModelTests.cs:10-199`

_(no documentation)_

**Members**

- `public void Groups_ContainTheMockupButtons_InOrder()` - _(no documentation)_
- `public void AllButtons_AreDisabledForNow()` - _(no documentation)_
- `public void FileAndExportButtons_RunTheFileCommands()` - _(no documentation)_
- `public void ToolToggles_FollowTheActiveTool()` - _(no documentation)_
- `public void CheckingAToggle_ChangesTheActiveTool()` - _(no documentation)_
- `public void UncheckingTheActiveToggle_KeepsItChecked()` - _(no documentation)_
- `public void ToolToggleChange_RaisesNotifications()` - _(no documentation)_
- `public void Toolbar_HasNoPositionOrSizeFields_TheyLiveInTheProperties()` - _(no documentation)_
- `public void ToolbarButtonNames_AreTranslated_AndRefreshOnLanguageChange()` - _(no documentation)_
- `public void Button_FollowsTheCommandsCanExecute()` - _(no documentation)_
- `public void Button_WithoutACommand_IsDisabled()` - _(no documentation)_
- `public void UndoAndRedoButtons_UseTheGivenCommands()` - _(no documentation)_

## ToolbarViewModelTransformTests (class)

`public class ToolbarViewModelTransformTests`

Source: `tests/PressToShape.App.Tests/ToolbarViewModelTransformTests.cs:9-104`

_(no documentation)_

**Members**

- `public void Buttons_RunTheirCommandAndAreEnabledLikeIt(string name, string command)` - _(no documentation)_
- `public void OtherActions_HaveBothDistributeButtonsBeforeExport()` - _(no documentation)_
- `public void PathAndGroupButtons_RunTheirCommandAndAreEnabledLikeIt(string name)` - _(no documentation)_
- `public void Export_StillHasNoCommand()` - _(no documentation)_

## ToolbarViewTests (class)

`public sealed class ToolbarViewTests`

Source: `tests/PressToShape.App.Tests/ToolbarViewTests.cs:14-46`

_(no documentation)_

**Members**

- `public void Toolbar_MinimumWindowWidth_ReachesEveryControlThroughTheFlyout()` - _(no documentation)_

## ToolboxViewModelTests (class)

`public class ToolboxViewModelTests`

Source: `tests/PressToShape.App.Tests/ToolboxViewModelTests.cs:9-114`

_(no documentation)_

**Members**

- `public void Tools_AreListedInMockupOrder()` - _(no documentation)_
- `public void Select_IsActiveByDefault_AndOnlyOneToolIsActive()` - _(no documentation)_
- `public void SelectToolCommand_ChangesActiveTool_AndHighlight()` - _(no documentation)_
- `public void ToolChangedElsewhere_IsReflected()` - _(no documentation)_
- `public void TrySelectByKey_KnownKey_SelectsTool(char key, string expectedTool)` - _(no documentation)_
- `public void TrySelectByKey_UnknownKey_ReturnsFalse_AndKeepsTool(char key)` - _(no documentation)_
- `public void ToolbarItem_ToolTip_ContainsNameAndShortcut()` - _(no documentation)_
- `public void ToolNamesAndTooltips_AreTranslated_AndRefreshOnLanguageChange()` - _(no documentation)_

## TouchGestureTrackerTests (class)

`public class TouchGestureTrackerTests`

Source: `tests/PressToShape.App.Tests/TouchGestureTrackerTests.cs:6-352`

_(no documentation)_

**Members**

- `public void FirstTouch_IsPassedOnAsAPress()` - _(no documentation)_
- `public void OneFinger_MoveAndRelease_ArePassedOn()` - _(no documentation)_
- `public void AfterARelease_TheNextTouchIsAFirstTouchAgain_EvenWithAnotherId()` - _(no documentation)_
- `public void SecondTouch_CancelsTheRunningAction_AndStartsAGesture()` - _(no documentation)_
- `public void WhileTwoFingersAreDown_NothingIsPassedToTheTool()` - _(no documentation)_
- `public void Pinch_MovingApart_DoublesTheZoom()` - _(no documentation)_
- `public void Pinch_MovingTogether_HalvesTheZoom()` - _(no documentation)_
- `public void Pinch_StartsFromTheZoomThatWasGivenWhenTheSecondFingerArrived()` - _(no documentation)_
- `public void Pinch_TheTargetZoomIsRelativeToTheStart_NotToThePreviousMove()` - _(no documentation)_
- `public void Pinch_IsClampedToTheZoomRange()` - _(no documentation)_
- `public void BothFingersMovingTogether_PansWithoutZooming()` - _(no documentation)_
- `public void Gesture_ReportsTheMidpointBeforeAndAfter()` - _(no documentation)_
- `public void FingersAtTheSameSpot_DoNotDivideByZero()` - _(no documentation)_
- `public void OneFingerLifting_EndsTheGesture_AndTheRestIsIgnored()` - _(no documentation)_
- `public void AfterAllFingersAreUp_TheNextTouchActsAgain()` - _(no documentation)_
- `public void ANewFingerWhileTheHandIsLifting_IsIgnored_UntilEveryFingerIsUp()` - _(no documentation)_
- `public void AThirdFinger_IsIgnored_AndDoesNotDisturbTheGesture()` - _(no documentation)_
- `public void MouseAndPen_AreNotTracked_AndDoNotChangeTheState(int deviceType)` - _(no documentation)_
- `public void Cancel_DuringOneFinger_AsksToCancelTheAction_AndForgetsTheFinger()` - _(no documentation)_
- `public void Cancel_DuringAGesture_ResetsWithoutAnotherCancel()` - _(no documentation)_
- `public void Cancel_WhenIdle_DoesNothing()` - _(no documentation)_
- `public void UnknownIds_AreIgnored()` - _(no documentation)_
- `public void ADuplicatePress_IsIgnored()` - _(no documentation)_
- `public void NonFinitePositions_AreIgnored(double x, double y)` - _(no documentation)_
- `public void NonFiniteZoomWhenTheSecondFingerArrives_IsIgnored()` - _(no documentation)_
- `public void TheSecondFingersIdMayDifferFromEveryEarlierId()` - _(no documentation)_

## TouchSizesTests (class)

`public class TouchSizesTests`

Source: `tests/PressToShape.App.Tests/TouchSizesTests.cs:23-388`

_(no documentation)_

**Members**

- `public void EveryTouchKey_HasADesktopValueOfTheSameType()` - _(no documentation)_
- `public void TouchTargets_AreAtLeast48(string key)` - _(no documentation)_
- `public void ApplyTo_CanBeUsedForSeveralRoots()` - _(no documentation)_
- `public void Desktop_ToolColumn_KeepsOneColumnOf36()` - _(no documentation)_
- `public void Desktop_TappingTheActiveToolAgain_KeepsItHighlighted()` - _(no documentation)_
- `public void WithTheTouchSizes_ToolButtonsAre48_InOneColumn()` - _(no documentation)_
- `public void Desktop_PropertiesPanel_KeepsItsSizes()` - _(no documentation)_
- `public void WithTheTouchSizes_EveryControlOfThePropertiesPanel_IsAtLeast48High()` - _(no documentation)_
- `public void WithTheTouchSizes_ButtonsOfThePropertiesPanel_AreAtLeast48Wide()` - _(no documentation)_
- `public void Desktop_LayerRows_KeepTheirSize()` - _(no documentation)_
- `public void Desktop_HistoryRows_KeepTheirSize()` - _(no documentation)_
- `public void WithTheTouchSizes_LayerRowsAndTheirButtons_AreAtLeast48()` - _(no documentation)_
- `public void WithTheTouchSizes_HistoryRows_AreAtLeast48High()` - _(no documentation)_
- `public void Canvas_ShowsItsRulers_ByDefault()` - _(no documentation)_
- `public void Desktop_SelectionHandles_AreDrawnWith8()` - _(no documentation)_
- `public void WithTheTouchSizes_SelectionHandles_AreDrawnLarger()` - _(no documentation)_
- `public void TheTouchGrabSize_ComesFromTheTheme()` - _(no documentation)_
- `public void TheGrabAreaForAFinger_IsLargerThanTheDrawnHandle()` - _(no documentation)_

## TranslationConsistencyTests (class)

`public class TranslationConsistencyTests`

Source: `tests/PressToShape.App.Tests/TranslationConsistencyTests.cs:13-157`

Guards the German catalog against the texts in the code. These tests read de.po directly and do not need msgfmt.

**Members**

- `public void SourcesContainTranslatableTexts()` - _(no documentation)_
- `public void EveryTextInTheCode_HasAGermanTranslation()` - _(no documentation)_
- `public void EveryGermanEntry_IsUsedInTheCode()` - _(no documentation)_
- `public void GermanCatalog_HasNoDuplicateEntries()` - _(no documentation)_
- `public void GermanCatalog_HasNoFuzzyOrEmptyEntries()` - _(no documentation)_
- `public void KeyHints_AndPlaceholders_AreKeptInTheTranslation()` - _(no documentation)_
- `public void Ellipses_AreKeptInTheTranslation()` - _(no documentation)_
- `public void AltMnemonics_ArePresentInBothLanguages_WhenTheEnglishTextHasOne()` - _(no documentation)_
- `public void MenuMnemonics_AreUniquePerMenuLevel(string language)` - _(no documentation)_

## UnitFieldTests (class)

`public sealed class UnitFieldTests`

Source: `tests/PressToShape.App.Tests/UnitFieldTests.cs:7-26`

_(no documentation)_

**Members**

- `public void PxClass_TwoFields_EachShowsItsOwnLabel()` - _(no documentation)_

## ViewGeometryTests (class)

`public class ViewGeometryTests`

Source: `tests/PressToShape.App.Tests/ViewGeometryTests.cs:7-215`

_(no documentation)_

**Members**

- `public void Origin_CentersTheArtboardThenAppliesTheOffset(double viewport, double artboard, double pan, double expected)` - _(no documentation)_
- `public void PanLimit_KeepsTheMinimumVisible(double viewport, double artboard, double expected)` - _(no documentation)_
- `public void PanLimit_AtTheLimit_LeavesExactlyTheMinimumVisible()` - _(no documentation)_
- `public void PanLimit_SmallArtboard_KeepsItsWholeSizeVisible()` - _(no documentation)_
- `public void PanLimit_UnknownViewport_HasNoLimit(double viewport)` - _(no documentation)_
- `public void PanLimit_ViewportSmallerThanTheMargin_IsNeverNegative()` - _(no documentation)_
- `public void ClampPan_LimitsTheOffset(double pan, double expected)` - _(no documentation)_
- `public void ClampPan_NonFiniteOffset_BecomesZero(double pan)` - _(no documentation)_
- `public TheoryData<double, double> ZoomPairs()` - _(no documentation)_
- `public void PanAfterZoom_KeepsTheDocumentPointUnderTheAnchor(double oldZoom, double newZoom)` - _(no documentation)_
- `public void PanAfterZoom_ZoomingAtTheCenterOfACenteredArtboard_StaysCentered()` - _(no documentation)_
- `public void PanAfterZoom_InvalidInput_IsFinite(double oldZoom, double newZoom, double anchor)` - _(no documentation)_
- `public void WheelZoom_UsesTheFactorPerNotch(double zoom, double delta, double expected)` - _(no documentation)_
- `public void WheelZoom_FractionalDelta_ScalesTheFactorInProportion()` - _(no documentation)_
- `public void WheelZoom_StopsAtTheZoomLimits(double zoom, double delta, double expected)` - _(no documentation)_
- `public void WheelZoom_NonFiniteDelta_LeavesTheZoomUnchanged(double delta)` - _(no documentation)_
- `public void RandomZoomPanAndResizeSteps_KeepTheArtboardVisibleAndEverythingFinite()` - _(no documentation)_

## WidthPointOverlayTests (class)

`public class WidthPointOverlayTests`

Source: `tests/PressToShape.App.Tests/WidthPointOverlayTests.cs:15-88`

_(no documentation)_

**Members**

- `public void WidthPoints_ShowTheHandlesAcrossTheTurnedLine()` - _(no documentation)_
- `public void WidthPoints_MarkTheSelectedOneAndNotifyTheView()` - _(no documentation)_
- `public void WidthPoints_OtherTool_IsEmpty()` - _(no documentation)_
- `public void Render_WidthPoints_DoesNotThrow()` - _(no documentation)_

## WindowPlacementTests (class)

`public class WindowPlacementTests`

Source: `tests/PressToShape.App.Tests/WindowPlacementTests.cs:11-93`

_(no documentation)_

**Members**

- `public void Fit_OnAConnectedScreen_StaysWhereItWas()` - _(no documentation)_
- `public void Fit_NotReachable_IsCenteredOnTheMainScreen(int x, int y)` - _(no documentation)_
- `public void Fit_LargerThanTheMainScreen_IsShrunkToIt()` - _(no documentation)_
- `public void Fit_ScaledScreen_UsesItsScaling()` - _(no documentation)_
- `public void Fit_WithoutAScreen_IsNull()` - _(no documentation)_
- `public void OnScreen_MaximizedOnAnotherScreen_MovesTheNormalPlaceThere()` - _(no documentation)_
- `public void Read_DamagedValue_IsNull(string json)` - _(no documentation)_
- `public void Window_OpensWhereItWasClosed()` - _(no documentation)_

## ZoomLevelsTests (class)

`public class ZoomLevelsTests`

Source: `tests/PressToShape.App.Tests/ZoomLevelsTests.cs:7-89`

_(no documentation)_

**Members**

- `public void Clamp_KeepsValueInsideAllowedRange(double input, double expected)` - _(no documentation)_
- `public void NextIn_ReturnsNextPresetAbove(double current, double expected)` - _(no documentation)_
- `public void NextOut_ReturnsNextPresetBelow(double current, double expected)` - _(no documentation)_
- `public void Presets_AreAscending_AndWithinLimits()` - _(no documentation)_
- `public void FitToViewport_FitsArtboardWithMargin()` - _(no documentation)_
- `public void FitToViewport_ClampsToMaximum()` - _(no documentation)_
- `public void FitToViewport_NonPositiveSize_ReturnsNull(double vw, double vh, double aw, double ah)` - _(no documentation)_
- `public void FitToViewport_ViewportSmallerThanMargin_ClampsToMinimum()` - _(no documentation)_

## ZoomViewModelTests (class)

`public class ZoomViewModelTests`

Source: `tests/PressToShape.App.Tests/ZoomViewModelTests.cs:10-119`

_(no documentation)_

**Members**

- `public void Defaults_Show100Percent()` - _(no documentation)_
- `public void ZoomInAndOutCommands_StepThroughThePresets()` - _(no documentation)_
- `public void SetZoomCommand_AppliesAValue()` - _(no documentation)_
- `public void FitCommand_InvokesTheCallbackOnce()` - _(no documentation)_
- `public void Presets_AreTheZoomLevels_AndTheirCommandsSetTheZoom()` - _(no documentation)_
- `public void ZoomChangedElsewhere_RaisesNotificationsForTheValueAndTheText()` - _(no documentation)_
- `public void ZoomText_FollowsTheDecimalSeparatorOfTheLanguage()` - _(no documentation)_
- `public void WholeNumberPresets_LookTheSameInEveryLanguage()` - _(no documentation)_
- `public void FormatZoom_UsesTheGivenCulture(double percent, string expected)` - _(no documentation)_
