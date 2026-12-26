# PressToShape.CodeIndex.Tests.Chain

Project: PressToShape.CodeIndex.Tests

## ChainViewModelTests (class)

`public class ChainViewModelTests`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/ChainViewModelTests.cs:15-152`

_(no documentation)_

**Members**

- `public void Build_ViewModel_ListsTheViewsThatUseItWithEvidence()` - _(no documentation)_
- `public void Build_ViewModelWithAVerifiedAndAnInferredLink_ListsBoth()` - _(no documentation)_
- `public void Build_ViewModel_ListsCommandsWithHandlersAndTheXamlPlacesThatBindThem()` - _(no documentation)_
- `public void Build_ViewModel_HasServicesModelsAndTests()` - _(no documentation)_
- `public void Build_GeneratedCommand_ShowsHandlerBindingsAndNoTests()` - _(no documentation)_
- `public void Build_MethodGroupCommandAndParameterCommand_ShowTheirHandlers()` - _(no documentation)_
- `public Task Build_CommandBoundByAButtonAndAKeyBinding_ListsBothPlaces()` - _(no documentation)_
- `public void Build_SymbolsThatAreNotViewsViewModelsOrCommands_AreNotSupported()` - _(no documentation)_
- `public void Build_NotSupportedMessage_NamesTheSymbolType()` - _(no documentation)_

## ChainViewTests (class)

`public class ChainViewTests`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/ChainViewTests.cs:17-244`

_(no documentation)_

**Members**

- `internal ChainBuilder Sample()` - _(no documentation)_
- `internal IEnumerable<ChainNode> All(ChainNode node)` - _(no documentation)_
- `internal ChainNode Find(ChainNode root, string labelStart)` - _(no documentation)_
- `public void Build_View_HasTheViewItsXamlFileAndItsViewModelWithEvidence()` - _(no documentation)_
- `public void Build_View_ListsBindingsWithHandlersOfCommands()` - _(no documentation)_
- `public void Build_View_MethodGroupHandlerAndUnknownHandler()` - _(no documentation)_
- `public void Build_View_ListsServicesWithImplementationsAndCreationSites()` - _(no documentation)_
- `public void Build_View_ListsModelsOfProjectsWithoutViews()` - _(no documentation)_
- `public void Build_View_ListsChildViewsWithVerifiedAndInferredLinks()` - _(no documentation)_
- `public void Build_View_ListsResourcesConvertersAndUnresolvedThemeKeys()` - _(no documentation)_
- `public void Build_View_ListsTestsOfTheViewModelAndSaysNoneForTheView()` - _(no documentation)_
- `public void Build_ViewWithTwoLinksToTheSameViewModel_UsesTheVerifiedOneAndNotesTheOther()` - _(no documentation)_
- `public void Build_ByXamlFileId_GivesTheSameChain()` - _(no documentation)_
- `public void Build_XamlFileWithoutAClass_IsNotSupported()` - _(no documentation)_
- `public void Build_UnknownAndAmbiguousNames_BehaveLikeShow()` - _(no documentation)_
- `public void Build_DepthOne_DoesNotExpandChildViewsAndDepthTwoDoes()` - _(no documentation)_
- `public void Build_DepthIsLimited()` - _(no documentation)_
- `public Task Build_ViewsThatHostEachOther_StopAtTheSecondVisit()` - _(no documentation)_
- `public void Build_Twice_GivesTheSameTreeAndTheViewHasNoChildViewsWhenItHostsNone()` - _(no documentation)_

## CliChainTests (class)

`public class CliChainTests`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/CliChainTests.cs:12-217`

_(no documentation)_

**Members**

- `public Task Chain_View_PrintsAnIndentedTreeWithConfidenceAndLocations()` - _(no documentation)_
- `public Task Chain_View_ShowsInferredLinksWithTheirReason()` - _(no documentation)_
- `public Task Chain_ViewModelAndCommand_PrintTheirTrees()` - _(no documentation)_
- `public Task Chain_Json_IsAValidTreeWithTheSameSections()` - _(no documentation)_
- `public Task Chain_AmbiguousUnknownAndNotSupported_ExitWithOne()` - _(no documentation)_
- `public Task Chain_JsonForAProblem_IsValidJsonWithTheStatus()` - _(no documentation)_
- `public Task Chain_BadDepth_IsAUsageError(params string[] depth)` - _(no documentation)_
- `public Task Chain_Depth_ExpandsChildViews()` - _(no documentation)_
- `public Task Chain_WithoutAnArgument_IsAUsageError()` - _(no documentation)_
- `public Task Chain_WithoutAnIndex_SaysHowToCreateIt()` - _(no documentation)_
- `public Task Help_ListsChainAndTheDepthOption()` - _(no documentation)_
- `public Task Chain_DoesNotCompileTheSolution()` - _(no documentation)_

## IndexAnalysisTests (class)

`public class IndexAnalysisTests`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/IndexAnalysisTests.cs:16-232`

_(no documentation)_

**Members**

- `public void ViewModelsOf_View_GivesEvidenceAndConfidence()` - _(no documentation)_
- `public void ViewsOf_ViewModel_GivesTheViewsAndNoneForAnOrphan()` - _(no documentation)_
- `public void Services_ListInterfacesWithImplementationsAndCreationSitesWithoutTests()` - _(no documentation)_
- `public void Services_InterfaceWithoutImplementation_HasNoImplementationsAndAClassDependencyListsItsCreationSites()` - _(no documentation)_
- `public void Models_AreReferencedTypesOfProjectsWithoutViewsAndNotTheServices()` - _(no documentation)_
- `public void Models_TypeOfTheSameProjectIsNotAModel()` - _(no documentation)_
- `public void Commands_ListGeneratedMethodGroupAndBoundCommandsWithTheirHandlers()` - _(no documentation)_
- `public void Commands_AreBoundAtTheXamlPlaces()` - _(no documentation)_
- `public void IsCommand_IsTrueForCommandsAndFalseForOtherMembers()` - _(no documentation)_
- `public void HandlerOf_UnknownId_IsNotStaticallyKnown()` - _(no documentation)_
- `public void TestsFor_GroupsPerTestClassAndIgnoresClassesWithoutTestMethods()` - _(no documentation)_
- `public void Services_IgnoreFakesAndHelpersOfTestProjects()` - _(no documentation)_
- `public void CreationSites_ExcludeTestsAndCoverImplicitAndExplicitConstructors()` - _(no documentation)_
- `public void NameOf_UsesTheSymbolNameOrDescribesXamlIds()` - _(no documentation)_

## IndexViewTests (class)

`public class IndexViewTests`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/IndexViewTests.cs:13-154`

_(no documentation)_

**Members**

- `public void Parity_Projects_AreTheSame()` - _(no documentation)_
- `public void Parity_Relationships_AreTheSameSet()` - _(no documentation)_
- `public void Parity_EverySymbolExceptNamespaces_IsFoundWithTheSameRecord()` - _(no documentation)_
- `public void Parity_MembersOfEveryType_AreTheSame()` - _(no documentation)_
- `public void Parity_XamlFiles_AreTheSame()` - _(no documentation)_
- `public void ReaderView_ConstructorSymbol_IsFoundThroughItsType()` - _(no documentation)_
- `public void Views_UnknownIds_GiveNullOrEmpty()` - _(no documentation)_
- `public void ReaderView_ReadsOnlyWhatItNeeds()` - _(no documentation)_
- `public void ReaderView_SingleXamlFile_DoesNotReadTheOthers()` - _(no documentation)_
- `public void ModelView_Output_IsDeterministicForShuffledProjects()` - _(no documentation)_

## MemoryIndexFolder (class)

`internal sealed class MemoryIndexFolder : IIndexFolder`

Source: `tests/PressToShape.CodeIndex.Tests/Chain/MemoryIndexFolder.cs:9-30`

An index folder in memory, with the stale-file removal of the real one, for command line tests.

**Members**

- `public void Write(string relativePath, byte[] content)` - _(no documentation)_
- `public byte[]? Read(string relativePath)` - _(no documentation)_
- `public IReadOnlyList<string> ListFiles()` - _(no documentation)_
- `public IReadOnlyList<string> RemoveStale()` - _(no documentation)_
