# Tasks Document

Every task: set it to `[-]` first, search the implementation logs, add tests in `tests/PressToShape.App.Tests` with the code, log with `log-implementation`, then set `[x]`.

- [x] 1. Handle layout and radius handles
  - Files: `src/PressToShape.App/Workspace/HandleLayout.cs` (new), `Workspace/RadiusHandles.cs`
  - Add `enum HandleLayout { Desktop, Touch }`; `IsShown` and `Position` take it (default `Desktop`); touch: shown from 100 px, drawn inset up to half side minus 26 px; `GrabOffset` and `RadiusAt` unchanged
  - _Leverage: `RadiusHandlesTests.cs`_
  - _Requirements: 1.1, 1.3, 2.1, 2.2, 2.3, 5.1_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add HandleLayout and the touch rules of the radius handles as in design.md | Restrictions: Desktop results stay identical; pure functions only; do not change GrabOffset or RadiusAt | Success: Tests show visibility at 99/100 px, a center that no handle hits at any radius and rotation, and existing tests pass unchanged_

- [x] 2. Free center on tiny shapes
  - File: `src/PressToShape.App/Workspace/SelectionGeometry.cs`
  - `HitHandle` takes the layout; in touch a handle is ignored when the point is nearer to the frame center than to the handle
  - _Leverage: `SelectionGeometryTests.cs`_
  - _Requirements: 1.2, 5.1_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Keep the frame center free of resize handles in the touch layout as in design.md | Restrictions: Desktop unchanged; no change for frames of normal size | Success: Tests show the center of frames from 1 px to 500 px hits no handle in touch, corners still hit_

- [x] 3. Spread the radial generator handles
  - File: `src/PressToShape.App/Workspace/GeneratorHandles.cs`
  - `Positions`, `Hit` and `Home` take the layout; touch: arc knobs, spiral knob and ring handle at least 36 px apart, else only the ring handle
  - _Leverage: `GeneratorHandlesTests.cs`, existing `ArcKnobs`, `SpiralKnobAngle`, `RadiusKnob`_
  - _Requirements: 3.1, 3.2, 3.3, 3.4, 5.1_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer with 2D geometry skills | Task: Separate the circle layout handles in the touch layout as in design.md | Restrictions: Desktop, grid and scatter unchanged; Drag unchanged | Success: Tests show pairwise distance of at least 36 px for a full circle, an empty arc and a spiral at several zooms, only the ring handle on a small circle, and no value change for a press without a move_

- [x] 4. Longer mirror axis
  - File: `src/PressToShape.App/Workspace/MirrorHandles.cs`
  - `Line`, `Positions` and `Hit` take the layout; touch overhang 60 px
  - _Leverage: `MirrorHandlesTests.cs`_
  - _Requirements: 4.1, 5.1_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Use the longer overhang in the touch layout as in design.md | Restrictions: Desktop unchanged | Success: Tests show every axis handle at least 36 px from the rotate handle at several axis angles, with one and two axes_

- [x] 5. Draw with the layout
  - File: `src/PressToShape.App/Workspace/SelectionOverlay.cs`
  - `Build` takes the layout and passes it to the radius, generator and mirror positions
  - _Leverage: `SelectionOverlayRadiusTests.cs`, `GeneratorOverlayTests.cs`, `MirrorOverlayTests.cs`_
  - _Requirements: 1.1, 3.1, 4.1, 5.1_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Pass the handle layout through SelectionOverlay.Build | Restrictions: Optional parameter with default Desktop | Success: Overlay tests show the touch positions and unchanged desktop ones_

- [x] 6. Hit with the layout
  - Files: `src/PressToShape.App/Workspace/CanvasInteraction.cs` and its partials `.Radius.cs`, `.Generator.cs`, `.Mirror.cs`, `.ContextMenu.cs`
  - A `HandleLayout` property; presses, hover and context menu pass it
  - _Leverage: `CanvasInteractionRadiusTests.cs`, `CanvasInteractionTests.cs`_
  - _Requirements: 1.2, 2.1, 4.2, 5.2_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Use the handle layout in every hit test of selection, radius, generator and mirror handles | Restrictions: The input type must not select the layout; default Desktop | Success: Tests show a small and a fully rounded rectangle move from the center in touch, and a press on the rotate handle of a mirror rotates_

- [x] 7. Wire the tablet layout
  - Files: `src/PressToShape.App/ViewModels/Editor/EditorShellViewModel.cs`, `ViewModels/Editor/CanvasAreaViewModel.cs`, `ViewModels/Tablet/TabletShellViewModel.cs`
  - The tablet shell passes `HandleLayout.Touch`; the view model hands it to interaction and overlay
  - _Leverage: the `showRulersByDefault` argument, `CanvasAreaViewModelTouchTests.cs`_
  - _Requirements: 5.1, 5.2_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia MVVM developer | Task: Wire the handle layout from the shells to the canvas | Restrictions: No view or theme code; the desktop shell passes nothing new | Success: Tests show the tablet shell's canvas uses Touch and the desktop's Desktop_

- [x] 8. Checks and device run
  - Files: `docs/index/` (regenerated), `.spec-workflow/specs/touch-handles/device-report.md` (new)
  - Build, tests, format, code index check; install on the owner's tablet and check R1 to R4 over `adb`
  - _Leverage: earlier `device-report.md` files_
  - _Requirements: 1, 2, 3, 4_
  - _Prompt: Implement the task for spec touch-handles, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: Verify the spec and report | Restrictions: Never use an emulator; report what could not be checked; remove test files from the tablet; no screenshots of the owner's files | Success: All checks pass without new warnings and the report lists passed, not checked and owner items_
