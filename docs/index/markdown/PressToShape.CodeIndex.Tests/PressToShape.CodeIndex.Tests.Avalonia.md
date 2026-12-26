# PressToShape.CodeIndex.Tests.Avalonia

Project: PressToShape.CodeIndex.Tests

## ApplicationFactsTests (class)

`public class ApplicationFactsTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/ApplicationFactsTests.cs:11-178`

_(no documentation)_

**Members**

- `public void Extract_Converters_ListBothInterfacesAndIgnoreLookAlikes()` - _(no documentation)_
- `public void Extract_Application_HasTheClassAndItsLifecycleOverridesOnly()` - _(no documentation)_
- `public void Extract_Initialize_ListsCreatedSolutionTypesAndIgnoresFrameworkTypes()` - _(no documentation)_
- `public void Extract_LifetimeBranches_HaveTheirOwnCreations()` - _(no documentation)_
- `public void Extract_CreationOutsideAnyBranch_IsInTheMethodListAndNotInTheBranches()` - _(no documentation)_
- `public void Extract_BranchAndMethodLines_AreTheLinesOfTheCode()` - _(no documentation)_
- `public void Extract_NonOverrideMethodsAndOtherClasses_AreIgnored()` - _(no documentation)_
- `public void Extract_NoApplicationOrConverters_GivesEmptyLists()` - _(no documentation)_
- `public void Extract_OverrideWithoutCreations_IsStillListed()` - _(no documentation)_
- `public void Extract_TwoRuns_GiveTheSameFacts()` - _(no documentation)_

## AvaloniaModelTests (class)

`public class AvaloniaModelTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/AvaloniaModelTests.cs:10-88`

_(no documentation)_

**Members**

- `public void RelationshipType_ExecutesMethod_IsAppendedLast()` - _(no documentation)_
- `public void IndexSchema_Version_IsThree()` - _(no documentation)_
- `public void IndexData_WithoutFacts_HasNullAvalonia()` - _(no documentation)_
- `public void IndexData_WithFacts_KeepsThem()` - _(no documentation)_
- `public void AvaloniaFacts_Empty_HasNoItems()` - _(no documentation)_
- `public void Facts_AreWritableAsPlainDataAndReadBack()` - _(no documentation)_
- `public void Writer_DoesNotWriteFactsAsFiles()` - _(no documentation)_

## AvaloniaPagesPartTwoTests (class)

`public class AvaloniaPagesPartTwoTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/AvaloniaPagesPartTwoTests.cs:11-165`

_(no documentation)_

**Members**

- `public void Styles_ListFilesWithCountsAndVariants()` - _(no documentation)_
- `public void Styles_ListKeysThatAreMissingOrUnused()` - _(no documentation)_
- `public void Styles_GraphStartsAtTheApplicationFile()` - _(no documentation)_
- `public void Services_ListInterfacesWithImplementationsUsersAndCreationSites()` - _(no documentation)_
- `public void Services_WithoutRegistrations_NameTheMembersThatCreateServices()` - _(no documentation)_
- `public Task Services_WithARegistrationAndAnInterfaceWithoutImplementation_ListThem()` - _(no documentation)_
- `public void Application_ListsTheClassItsLifetimeBranchesAndTheConvention()` - _(no documentation)_
- `public void Application_ConventionListsOnlyViewLocatorReasons()` - _(no documentation)_
- `public void Application_ListsContentHostsAsInferredAndClaimsNoNavigation()` - _(no documentation)_
- `public void Application_WithoutAnApplicationClass_SaysNoneFound()` - _(no documentation)_
- `public void Pages_AreDeterministicAndFreeOfAbsolutePathsAndTheWordKind(string name)` - _(no documentation)_
- `public void Readme_LinksAllSixPages()` - _(no documentation)_

## AvaloniaPagesTests (class)

`public class AvaloniaPagesTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/AvaloniaPagesTests.cs:12-122`

_(no documentation)_

**Members**

- `public void Views_ListsViewsWithViewModelsEvidenceAndCounts()` - _(no documentation)_
- `public void Views_MarksInferredLinksWithTheirReason()` - _(no documentation)_
- `public Task Views_DoNotListTheApplicationClass()` - _(no documentation)_
- `public void Views_ListsViewModelsWithoutAViewAndSaysNoneForViewsWithoutAViewModel()` - _(no documentation)_
- `public void Controls_ListsPropertiesAndSaysNoneFoundForEvents()` - _(no documentation)_
- `public void Converters_ShowUsesAndMarkAnUnusedConverter()` - _(no documentation)_
- `public void Readme_LinksTheAvaloniaPages()` - _(no documentation)_
- `public void Pages_AreDeterministicAndFreeOfAbsolutePathsAndTheWordKind(string name)` - _(no documentation)_
- `public void Pages_WithoutFacts_SayNoneFound()` - _(no documentation)_

## AvaloniaPagesWriterAccess (class)

`internal static class AvaloniaPagesWriterAccess`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/AvaloniaPagesTests.cs:124-128`

_(no documentation)_

**Members**

- `public void Write(IndexData data, IIndexFileSink sink)` - _(no documentation)_

## ControlFactsTests (class)

`public class ControlFactsTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/ControlFactsTests.cs:11-172`

_(no documentation)_

**Members**

- `public void Extract_CustomControl_HasIdBaseTypeSummaryFileAndLine()` - _(no documentation)_
- `public void Extract_ClassesThatAreNotControlsOrAreViews_AreSkipped()` - _(no documentation)_
- `public void Extract_StyledProperty_HasNameTypeDefaultAndWrapper()` - _(no documentation)_
- `public void Extract_StyledPropertyWithoutDefaultAndWrapper_SaysSo()` - _(no documentation)_
- `public void Extract_AttachedProperty_UsesTheStaticGetterAsWrapper()` - _(no documentation)_
- `public void Extract_DirectProperty_UsesTheValueTypeArgument()` - _(no documentation)_
- `public void Extract_NonConstantRegistrationName_FallsBackToTheFieldNameWithoutProperty()` - _(no documentation)_
- `public void Extract_Properties_AreSortedByName()` - _(no documentation)_
- `public void Extract_RoutedEvents_HaveNameArgumentTypeAndRoutingAsWritten()` - _(no documentation)_
- `public void Extract_ControlWithoutPropertiesOrEvents_HasEmptyLists()` - _(no documentation)_
- `public void Extract_ProjectWithoutControls_IsEmptyAndTheOutputIsDeterministic()` - _(no documentation)_

## IndexGeneratorFactsTests (class)

`public class IndexGeneratorFactsTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/IndexGeneratorFactsTests.cs:12-130`

_(no documentation)_

**Members**

- `public Task GenerateAsync_MergesFactsOfAllProjectsSorted()` - _(no documentation)_
- `public Task GenerateAsync_ViewWithAXamlFile_IsNotACustomControl()` - _(no documentation)_
- `public Task GenerateAsync_GeneratedCommandAndMethodGroupCommand_GetExecutesMethodEdgesInTheOwningProject()` - _(no documentation)_
- `public Task GenerateAsync_ProjectWithoutAvaloniaTypes_HasEmptyFacts()` - _(no documentation)_
- `public Task GenerateAsync_ShuffledProjects_GiveTheSameFactsAndEdges()` - _(no documentation)_
- `public Task GenerateAsync_FactsAreNotWrittenAsJson()` - _(no documentation)_

## MvvmSampleData (class)

`internal static class MvvmSampleData`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/MvvmSampleData.cs:14-268`

A small MVVM solution for the chain and page tests: a model project, an app project (views, view models, services, a control, converters, the application class) and a test project. It is built through the real generator, with in-memory XAML.

**Members**

- `public string ToolkitStubs` - _(no documentation)_
- `public string CoreSource` - _(no documentation)_
- `public string AppSource` - _(no documentation)_
- `public string TestSource` - _(no documentation)_
- `public InMemoryXamlFileSource Files()` - _(no documentation)_
- `public ProjectCompilation[] Projects()` - _(no documentation)_
- `public GenerateResult Generate(bool reverse = false)` - _(no documentation)_
- `public IndexData Data(bool reverse = false)` - _(no documentation)_
- `public InMemoryFileSink Index(bool reverse = false)` - _(no documentation)_

## SampleSolutionTests (class)

`public class SampleSolutionTests`

Source: `tests/PressToShape.CodeIndex.Tests/Avalonia/SampleSolutionTests.cs:7-69`

_(no documentation)_

**Members**

- `public void Generate_Sample_HasNoErrorsAndThreeProjects()` - _(no documentation)_
- `public void Generate_Sample_HasTheAvaloniaFactsThePagesNeed()` - _(no documentation)_
- `public void Generate_Sample_HasHandlerEdgesForGeneratedAndMethodGroupCommandsOnly()` - _(no documentation)_
- `public void Generate_Sample_HasVerifiedAndInferredViewModelLinks()` - _(no documentation)_
- `public void Generate_Sample_HasTestClassesThatReferenceTheViewModelAndTheService()` - _(no documentation)_
- `public void Generate_Sample_IsDeterministicForShuffledProjects()` - _(no documentation)_
