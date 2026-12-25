# PressToShape.Core.Tests.Generators

Project: PressToShape.Core.Tests

## GeneratorCopiesTests (class)

`public class GeneratorCopiesTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorCopiesTests.cs:8-104`

_(no documentation)_

**Members**

- `public void Of_Rectangle_PlacesAndScalesIt()` - _(no documentation)_
- `public void Of_Text_IgnoresStretch()` - _(no documentation)_
- `public void Of_Group_PlacesShapesAboutItsCenter()` - _(no documentation)_
- `public void Of_GroupWithTurnedShape_IsNotStretched()` - _(no documentation)_
- `public void Of_LiveShape_CopiesItsResult()` - _(no documentation)_
- `public void Of_ColorsAndStroke_ReplaceOnlyWhatIsThere()` - _(no documentation)_
- `public void Box_FollowsTheCopies_InEitherInitializerOrder()` - _(no documentation)_
- `public void Box_WithoutVisibleSource_IsThatOfTheSources()` - _(no documentation)_
- `public void Init_LiveAndGenerator_Throws()` - _(no documentation)_

## GeneratorEndCopyTests (class)

`public class GeneratorEndCopyTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorEndCopyTests.cs:8-68`

_(no documentation)_

**Members**

- `public void Of_ByCopyNumber_ReportsTheFirstAndTheLastCopy()` - _(no documentation)_
- `public void Of_ByDistance_ReportsTheInnermostAndAnOutermostCopy()` - _(no documentation)_
- `public void Of_ByDistance_WithEveryCopyEquallyFar_StillReportsTwoCopies()` - _(no documentation)_
- `public void Of_OneCopy_HasOnlyAFirstOne()` - _(no documentation)_
- `public void Of_WithoutAVisibleSource_HasNeither()` - _(no documentation)_
- `public void Of_AtTheCopyLimit_ReportsTheLastCopyThatIsDrawn()` - _(no documentation)_

## GeneratorLayoutTests (class)

`public class GeneratorLayoutTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorLayoutTests.cs:8-103`

_(no documentation)_

**Members**

- `public void Place_Grid_IsCenteredAndRowByRow()` - _(no documentation)_
- `public void Place_FullCircle_DoesNotRepeatTheFirstPlace()` - _(no documentation)_
- `public void Place_ArcWithTwoRadii_EndsAtTheEndAngleAndRadius()` - _(no documentation)_
- `public void Place_Scatter_StaysInTheArea(ScatterAreaType area)` - _(no documentation)_
- `public void Place_AngleAndMirrored_TurnTheLayout()` - _(no documentation)_
- `public void Place_TooManyCopies_IsLimited()` - _(no documentation)_
- `public void Place_TooManyShapes_IsLimited()` - _(no documentation)_
- `public void Place_NoSource_GivesNoCopies()` - _(no documentation)_
- `public void Place_SourcesInOrder_Cycle()` - _(no documentation)_

## GeneratorLooksTests (class)

`public class GeneratorLooksTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorLooksTests.cs:8-71`

_(no documentation)_

**Members**

- `public void Apply_ThenRemove_GoesBackToTheStart(GeneratorLookType look)` - _(no documentation)_
- `public void Apply_AllLooks_StackAndResetRemovesThem()` - _(no documentation)_
- `public void Apply_Jumble_OnACircle_UsesTheArcBetweenTwoCopies()` - _(no documentation)_
- `public void Apply_Jumble_OnAScatter_SetsNoJitterAndIsActive()` - _(no documentation)_
- `public void IsActive_AfterTheValueWasChanged_IsFalse()` - _(no documentation)_

## GeneratorOperationsTests (class)

`public class GeneratorOperationsTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorOperationsTests.cs:11-135`

_(no documentation)_

**Members**

- `public void Make_Shapes_GivesAPlainGridAroundThem()` - _(no documentation)_
- `public void Make_LockedOrGeneratorOrNothing_Fails()` - _(no documentation)_
- `public void AddAndRemove_MoveSources()` - _(no documentation)_
- `public void Commands_OnAShapeThatIsNoUsableGenerator_FailAsInvalid()` - _(no documentation)_
- `public void SetSettings_SameSettings_GivesTheSameDocument()` - _(no documentation)_
- `public void Shuffle_ChangesOnlyTheSeed()` - _(no documentation)_
- `public void Expand_GivesAGroupThatLooksLikeTheCopies()` - _(no documentation)_
- `public void Release_GivesTheSourcesBack()` - _(no documentation)_

## GeneratorSettingsTests (class)

`public class GeneratorSettingsTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorSettingsTests.cs:10-61`

_(no documentation)_

**Members**

- `public void Constructor_Default_IsAPlainGrid()` - _(no documentation)_
- `public void Init_ValueOutsideRange_Throws()` - _(no documentation)_
- `public void Value_SameInput_IsAlwaysTheSameNumber()` - _(no documentation)_
- `public void Value_DifferentSeedCopyOrChannel_Differs()` - _(no documentation)_

## GeneratorTreeTests (class)

`public class GeneratorTreeTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorTreeTests.cs:10-64`

_(no documentation)_

**Members**

- `public void HitTest_OnACopy_HitsTheSource()` - _(no documentation)_
- `public void HitTest_Entered_HitsTheSourcesWhereTheyAre()` - _(no documentation)_
- `public void Leaves_IsTheGeneratorItself()` - _(no documentation)_
- `public void MovedCopy_MovesTheLayoutToo()` - _(no documentation)_
- `public void Validate_GeneratorInAGenerator_Throws()` - _(no documentation)_

## GeneratorVariationTests (class)

`public class GeneratorVariationTests`

Source: `tests/PressToShape.Core.Tests/Generators/GeneratorVariationTests.cs:8-60`

_(no documentation)_

**Members**

- `public void Place_StartAndEnd_SpreadOverTheCopies()` - _(no documentation)_
- `public void Place_ProgressByDistance_IsSameForSameDistance()` - _(no documentation)_
- `public void Place_ChangeOneRandomAmount_LeavesTheOthers()` - _(no documentation)_
- `public void Place_Colors_FollowTheMode()` - _(no documentation)_

## ProjectFileGeneratorTests (class)

`public class ProjectFileGeneratorTests`

Source: `tests/PressToShape.Core.Tests/Generators/ProjectFileGeneratorTests.cs:12-74`

_(no documentation)_

**Members**

- `public void Read_WrittenGenerator_IsTheSame()` - _(no documentation)_
- `public void Read_CorruptSetting_Fails(string find, string replacement)` - _(no documentation)_
- `public void Write_DefaultEntries_AreLeftOut()` - _(no documentation)_

## SvgExportGeneratorTests (class)

`public class SvgExportGeneratorTests`

Source: `tests/PressToShape.Core.Tests/Generators/SvgExportGeneratorTests.cs:12-32`

_(no documentation)_

**Members**

- `public void ToUtf8_Generator_WritesEveryCopyAndNoSource()` - _(no documentation)_
