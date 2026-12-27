# Tasks Document

- [x] 1. Merge rules: stretches of one object
  - File: src/PressToShape.Core/Shapes/PathMerge.cs, MergeTargetType.cs (new)
  - File: tests/PressToShape.Core.Tests/PathMergeTests.cs (new)
  - _Leverage: PathBuffer, WidthRemap.Removed, NodeTypes_
  - _Requirements: R1.1, R1.4, R1.5, R2.3, R2.5, R2.6, R3.1-R3.3_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Collapse stretches of picked neighbors by rank and position, as in the design. Inputs are flat node indices with pick ranks. | Restrictions: No UI. Returns new paths, changes nothing in place. | Success: Tests: open and closed lines, stretch over the start, several stretches, each position by rank and by line order, handles and type, widths, one-node result unavailable. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 2. Merge rules: close and join lines
  - File: src/PressToShape.Core/Shapes/PathMerge.Ends.cs (new)
  - File: src/PressToShape.Core/Brush/PathExtension.Combine.cs
  - File: tests/PressToShape.Core.Tests/PathMergeEndsTests.cs (new)
  - _Leverage: PathExtension.Reversed, Append, ToLocal_
  - _Requirements: R1.2-R1.4, R2.4, R2.7, R3.1-R3.3_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Close one line or join two, in one object or two, with widths following the position, as in the design. | Restrictions: Brush behavior stays unchanged. | Success: Tests: close, join in every direction, two objects with rotation and different stroke widths, other sub-paths move over, widths, unavailable cases. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 3. Pick order of nodes
  - File: src/PressToShape.App/Workspace/EditorState.Nodes.cs, CanvasInteraction.Nodes.cs
  - File: tests/PressToShape.App.Tests/NodePickOrderTests.cs (new)
  - _Leverage: SetNodeSelection, ToggleNode_
  - _Requirements: R2.2, R2.3_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Keep a rank per selected node as in the design's table. | Restrictions: SelectedNodes stays a set; existing users do not change. | Success: Tests: click, Shift-click, frame, segment click, frame then Shift, pruning. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 4. Merge as an editor action
  - File: src/PressToShape.App/Workspace/NodeEditor.cs, HistoryStepNames.cs
  - File: src/PressToShape.Core/History/HistoryStepType.cs
  - File: tests/PressToShape.App.Tests/NodeMergeTests.cs (new)
  - _Leverage: NodeEditor.Targets, sibling rule of CanvasInteraction.BrushExtend_
  - _Requirements: R1.3, R1.6, R3.4-R3.6_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add CanMerge and Merge with one history step and select the merged nodes. | Restrictions: Same layer and group for two objects; hidden and locked stay. | Success: Tests: one undo step, merged nodes selected, shape converted, sibling rule, locked. de.po has the step name. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 5. Buttons, popup and menu
  - File: ViewModels/Editor/PropertiesViewModel.Node.cs, PathMenuCommands.cs and its users, ViewModels/Desktop/MenuBarViewModel.cs
  - File: ViewModels/Tablet/FloatingBarViewModel.cs, Views/Editor/PropertiesView.axaml, Views/Tablet/FloatingBarView.axaml
  - File: Translations/de.po, tests/PressToShape.App.Tests/MergeCommandsTests.cs (new)
  - _Leverage: Existing node commands, BarNumberView popup, PathMenuCommands_
  - _Requirements: R4.1-R4.5_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Offer At first, In the middle and At last in the Node section, a Merge popup in the floating bar and a Path submenu. | Restrictions: Colors and sizes only from Theme.axaml. | Success: Tests: enabled state and effect from each place, translation tests pass. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 6. Long press picks a node
  - File: src/PressToShape.App/ViewModels/Editor/CanvasAreaViewModel.LongPress.cs, Workspace/CanvasInteraction.Nodes.cs
  - File: tests/PressToShape.App.Tests/NodeLongPressTests.cs (new)
  - _Leverage: LongPressTracker, fake TimeProvider of existing long press tests_
  - _Requirements: R5.1, R5.2_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Toggle a node on long press with finger or pen, restoring the earlier pick. | Restrictions: The Select tool's ring menu stays as it is. | Success: Tests: adds, removes, no movement, a drag still moves, mouse ignored. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 7. Manual, screenshot and feature gap
  - File: docs/manual/drawing.md, docs/manual/images
  - File: docs/feature-gap.md, docs/index
  - _Leverage: tools/PressToShape.Screenshots_
  - _Requirements: R4.5_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Describe Merge and picking by holding, render screenshots, update the gap list and code index. | Restrictions: Describe only what works. | Success: check-manual, all tests and format check pass. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._

- [x] 8. Desktop and tablet check
  - File: .spec-workflow/specs/merge-nodes/device-report.md (new)
  - _Leverage: docs of earlier device reports_
  - _Requirements: R1-R5_
  - _Prompt: Implement the task for spec merge-nodes, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Check on a private desktop display and on the owner's tablet. | Restrictions: Leave the owner's drawings alone; delete only own ones. No emulator. | Success: Report lists what was checked and what was not. First set the task to [-] in tasks.md; after it, log it with log-implementation (with artifacts) and set it to [x]._
