# Tasks Document: Tablet chapter of the manual

- [x] 1. Tablet shots in the screenshot tool
  - Files: tools/PressToShape.Screenshots/Shot.cs, ScreenshotRenderer.cs, SampleLibrary.cs (new), ShotRenderer.cs, tests/PressToShape.Screenshots.Tests/ShotTests.cs
  - Split `Shot` into desktop and tablet shots, add the in-memory library and `RenderTablet`
  - _Requirements: R2.1, R2.3, R2.5_
  - _Prompt: Implement the task for spec tablet-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: .NET developer | Task: tablet rendering as in the design | Restrictions: no change to the app, no user files or settings read, no new packages | _Leverage: ScreenshotRenderer, ShotRenderer, AppLayout.CreateTabletShell | Success: a tablet shot renders twice with the same bytes. Set the task to [-] in tasks.md before starting, log with log-implementation, then mark [x]_

- [x] 2. The pictures
  - Files: tools/PressToShape.Screenshots/Shots.cs, docs/manual/images/
  - Add the seven tablet shots and render all pictures again
  - _Requirements: R2.2, R2.4_
  - _Prompt: Implement the task for spec tablet-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: .NET developer | Task: the shots of the design's table, then generate | Restrictions: sample drawings only; a new sample only if a picture needs it | _Leverage: Shots.cs | Success: every picture has been looked at and shows what its name says. Set the task to [-] before starting, log, then mark [x]_

- [x] 3. The pages
  - Files: docs/manual/tablet-getting-started.md, tablet-screen.md, tablet-pen.md (new), mkdocs.yml, index.md, limitations.md, drawing.md, .claude/rules/user-manual.md
  - Write the tablet chapter, link it, and extend the project rule
  - _Requirements: R1, R3.1_
  - _Prompt: Implement the task for spec tablet-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: technical writer | Task: the pages of the design | Restrictions: every statement checked against the code, the app's English texts, nothing that does not work, no repetition of desktop pages | _Leverage: existing manual pages, specs of the tablet features | Success: all tablet pictures are used and all links resolve. Set the task to [-] before starting, log, then mark [x]_

- [x] 4. Final checks
  - Files: docs/index/
  - Build, all tests, format check, code index, strict manual build if it can be installed
  - _Requirements: R1.6, R2.5_
  - _Prompt: Implement the task for spec tablet-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: QA engineer | Task: run all checks and report what could not be run | Restrictions: no commit without being asked | _Leverage: project commands | Success: tests pass, format clean, index up to date. Set the task to [-] before starting, log, then mark [x]_
