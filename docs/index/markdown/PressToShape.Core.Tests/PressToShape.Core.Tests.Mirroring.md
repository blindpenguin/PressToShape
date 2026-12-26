# PressToShape.Core.Tests.Mirroring

Project: PressToShape.Core.Tests

## AxisJoinTests (class)

`public class AxisJoinTests`

Source: `tests/PressToShape.Core.Tests/Mirroring/AxisJoinTests.cs:9-152`

_(no documentation)_

**Members**

- `public void Join_OpenWithOneEndOnAxis_GivesOneOpenPathWithoutDuplicate()` - _(no documentation)_
- `public void Join_OpenWithBothEndsOnAxis_GivesClosedPath()` - _(no documentation)_
- `public void Join_CrossingSquare_KeepsOneSide(MirrorSide keep, double halfWidth)` - _(no documentation)_
- `public void Join_ShapeTouchingFromOneSide_IgnoresKeptSide(MirrorSide keep)` - _(no documentation)_
- `public void Join_RingCrossingAxis_KeepsTheHole()` - _(no documentation)_
- `public void Join_TouchingInOnePoint_GivesTwoLoops()` - _(no documentation)_
- `public void Join_NotTouching_ReturnsNull()` - _(no documentation)_
- `public void Join_Ellipse_KeepsCurvesExactly()` - _(no documentation)_
- `public void Join_CurveCrossingAxis_SplitsOnTheAxis()` - _(no documentation)_
- `public void Join_AngledAxisAndRotatedShape_IsSymmetric()` - _(no documentation)_
- `public void Measure_CrossingSquare_ReportsBothSides()` - _(no documentation)_

## MirrorDocumentTests (class)

`public class MirrorDocumentTests`

Source: `tests/PressToShape.Core.Tests/Mirroring/MirrorDocumentTests.cs:12-204`

_(no documentation)_

**Members**

- `public void Of_CopyWithTwoAxes_GivesFourShapesAndTheBoxAroundThem()` - _(no documentation)_
- `public void Of_JoinNotTouching_CopiesAndKeepsTheType()` - _(no documentation)_
- `public void Of_JoinTwoShapes_JoinsEachWithItself()` - _(no documentation)_
- `public void Of_HiddenSource_IsLeftOut()` - _(no documentation)_
- `public void Make_Selection_PutsTheAxisOnTheRightEdge()` - _(no documentation)_
- `public void Make_MirrorAsSource_Fails()` - _(no documentation)_
- `public void Remove_LastSource_RemovesTheMirror()` - _(no documentation)_
- `public void Expand_Mirror_GivesPlainShapesWithTheOpacity()` - _(no documentation)_
- `public void AddAndRelease_MoveSources()` - _(no documentation)_
- `public void Commands_OnAShapeThatIsNoUsableMirror_FailAsInvalid()` - _(no documentation)_
- `public void SetSettings_SameSettings_GivesTheSameDocument()` - _(no documentation)_
- `public void Transform_NestedMirror_TurnsTheInnerAxisToo()` - _(no documentation)_
- `public void Transform_Mirror_TransformsTheResult(string transform)` - _(no documentation)_
- `public void Generator_WithMirrorSource_CopiesItsResult()` - _(no documentation)_

## MirrorFileTests (class)

`public class MirrorFileTests`

Source: `tests/PressToShape.Core.Tests/Mirroring/MirrorFileTests.cs:11-61`

_(no documentation)_

**Members**

- `public void Read_WrittenMirror_IsTheSame()` - _(no documentation)_
- `public void Read_CorruptMirror_Fails(string from, string to)` - _(no documentation)_
- `public void ToUtf8_Mirror_WritesAGroupWithTheResult()` - _(no documentation)_

## MirrorReflectionTests (class)

`public class MirrorReflectionTests`

Source: `tests/PressToShape.Core.Tests/Mirroring/MirrorReflectionTests.cs:7-55`

_(no documentation)_

**Members**

- `public void Reflect_PointAtAngle_IsMirrored(double angle, double x, double y)` - _(no documentation)_
- `public void Project_Point_LandsOnAxis()` - _(no documentation)_
- `public void Reflect_RotatedRectangle_SwapsRadiiAndTurnsBack()` - _(no documentation)_
- `public void Reflect_Text_StaysUpright(double angle, double rotation, double expected)` - _(no documentation)_
