# Tasks Document

- [x] 1. Add the fixed addresses and the URI launcher
  - Files: src/PressToShape.App/Services/AppLinks.cs, src/PressToShape.App/Services/IUriLauncher.cs, src/PressToShape.App/Services/AvaloniaUriLauncher.cs
  - _Leverage: AvaloniaSettingsDialogs (owner window func)_
  - _Requirements: R5.2, R5.3, R6.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add AppLinks (manual, shortcuts, repository, third-party notices), IUriLauncher.OpenAsync(Uri) and AvaloniaUriLauncher using the owner window's Launcher, returning false without a window or on an exception (requirements R5.2, R5.3, R6.2) | Restrictions: Only fixed addresses. No view model changes. Do not commit unless asked | _Leverage: AvaloniaSettingsDialogs (owner window func) | _Requirements: R5.2, R5.3, R6.2 | Success: The project builds without warnings and the launcher never throws. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 2. Add LinkOpener and make dialog messages selectable
  - Files: src/PressToShape.App/Services/LinkOpener.cs, src/PressToShape.App/Views/MessageDialogView.axaml, tests/PressToShape.App.Tests/LinkOpenerTests.cs, src/PressToShape.App/Translations/de.po
  - _Leverage: IMessageDialogs.ShowErrorAsync_
  - _Requirements: R5.4, R5.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add LinkOpener, which opens through IUriLauncher and on failure shows a translated error containing the address. Change the dialog message to SelectableTextBlock. Test success and failure with fakes (requirements R5.4, R5.5) | Restrictions: Do not change the dialog's layout or colors. Do not commit unless asked | _Leverage: IMessageDialogs.ShowErrorAsync | _Requirements: R5.4, R5.5 | Success: Tests pass, including TranslationConsistencyTests. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 3. Add the version text
  - Files: src/PressToShape.App/Services/AppVersion.cs, src/PressToShape.App/PressToShape.App.csproj, tests/PressToShape.App.Tests/AppVersionTests.cs, src/PressToShape.App/Translations/de.po
  - _Leverage: ILocalizer_
  - _Requirements: R6.3, R6.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# and MSBuild developer | Task: Add AssemblyMetadata NightlyTag only when the NightlyTag property is set, and AppVersion giving the tag or the translated 'development build'. Test with and without a tag (requirements R6.3, R6.4) | Restrictions: Do not use InformationalVersion. Do not commit unless asked | _Leverage: ILocalizer | _Requirements: R6.3, R6.4 | Success: A build with -p:NightlyTag=x shows x, a plain build shows 'development build'. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 4. Add the About view model and dialog interface
  - Files: src/PressToShape.App/ViewModels/Desktop/AboutViewModel.cs, src/PressToShape.App/Services/IAboutDialogs.cs, tests/PressToShape.App.Tests/AboutViewModelTests.cs, src/PressToShape.App/Translations/de.po
  - _Leverage: LocalizedViewModel, LinkOpener, AppVersion, AppLinks_
  - _Requirements: R6.1, R6.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Add AboutViewModel (name, version, GPL-3.0 notice, commands for repository, manual and notices) and IAboutDialogs.ShowAsync (requirements R6.1, R6.2) | Restrictions: No Avalonia control types. The product name is not translated. Do not commit unless asked | _Leverage: LocalizedViewModel, LinkOpener, AppVersion, AppLinks | _Requirements: R6.1, R6.2 | Success: Tests show each command opens its fixed address. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 5. Add the About window
  - Files: src/PressToShape.App/Views/Desktop/AboutWindow.axaml, src/PressToShape.App/Views/Desktop/AboutWindow.axaml.cs, src/PressToShape.App/Services/AvaloniaAboutDialogs.cs, src/PressToShape.App/PressToShape.App.csproj, tests/PressToShape.App.Tests/AboutWindowTests.cs, src/PressToShape.App/Translations/de.po
  - _Leverage: SettingsWindow, AvaloniaSettingsDialogs, packaging/presstoshape.png_
  - _Requirements: R6.1, R6.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add the window and AvaloniaAboutDialogs. Link packaging/presstoshape.png as an AvaloniaResource. Add a headless test that the window loads (requirements R6.1, R6.2) | Restrictions: Colors and sizes only from Theme.axaml. Headless tests use the HeadlessUi collection. Do not commit unless asked | _Leverage: SettingsWindow, AvaloniaSettingsDialogs, packaging/presstoshape.png | _Requirements: R6.1, R6.2 | Success: The window loads with icon, version, notice and three links, closable with Escape. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 6. Give the Help menu its commands
  - Files: src/PressToShape.App/ViewModels/Editor/HelpMenuCommands.cs, src/PressToShape.App/ViewModels/Desktop/MenuBarViewModel.cs, tests/PressToShape.App.Tests/MenuBarHelpTests.cs, src/PressToShape.App/Translations/de.po
  - _Leverage: FileMenuCommands, MaskMenuCommands.Disabled_
  - _Requirements: R5.1, R5.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Add HelpMenuCommands and an optional MenuBarViewModel parameter. Add 'User Manual' with gesture F1 above Keyboard Shortcuts and About (requirements R5.1, R5.5) | Restrictions: Without the parameter the items stay disabled. Keep mnemonics unique. Do not commit unless asked | _Leverage: FileMenuCommands, MaskMenuCommands.Disabled | _Requirements: R5.1, R5.5 | Success: Tests cover enabled and disabled states and the F1 gesture. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 7. Wire the help commands into the desktop shell
  - Files: src/PressToShape.App/Services/HelpServices.cs, src/PressToShape.App/ViewModels/Desktop/DesktopShellViewModel.cs, src/PressToShape.App/AppLayout.cs, tests/PressToShape.App.Tests/DesktopShellHelpTests.cs
  - _Leverage: LinkOpener, AboutViewModel_
  - _Requirements: R5.2, R5.3, R5.4, R6.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: MVVM developer | Task: Add HelpServices(IUriLauncher, IAboutDialogs) as an optional shell argument, build the commands and supply the services in AppLayout (requirements R5.2, R5.3, R5.4, R6.2) | Restrictions: Tablet shell unchanged. Do not commit unless asked | _Leverage: LinkOpener, AboutViewModel | _Requirements: R5.2, R5.3, R5.4, R6.2 | Success: Each menu command opens the right page or the dialog, verified with fakes. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 8. Bind F1
  - Files: src/PressToShape.App/Views/Desktop/DesktopShellView.axaml, tests/PressToShape.App.Tests/DesktopShellHelpKeyTests.cs
  - _Leverage: Existing KeyBindings_
  - _Requirements: R5.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Bind F1 to the User Manual command and add a headless test (requirements R5.2) | Restrictions: No other key changes. Do not commit unless asked | _Leverage: Existing KeyBindings | _Requirements: R5.2 | Success: F1 runs the command. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 9. Set up the site
  - Files: mkdocs.yml, docs/requirements-manual.txt, docs/manual/index.md, .gitignore
  - _Leverage: Zensical documentation_
  - _Requirements: R2.1, R2.2, R2.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Documentation engineer | Task: Add mkdocs.yml (docs_dir docs/manual, strict, search, light and dark switch), pin zensical==0.1.8, add a start page and ignore site/. Check the current Zensical documentation for setting names (requirements R2.1, R2.2, R2.5) | Restrictions: Install Zensical only in a virtual environment outside the repository. Do not commit unless asked | _Leverage: Zensical documentation | _Requirements: R2.1, R2.2, R2.5 | Success: zensical build --strict succeeds and the site has search and the theme switch. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 10. Add the missing-image check
  - Files: scripts/check-manual.py
  - _Leverage: mkdocs.yml_
  - _Requirements: R2.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Python developer | Task: Fail with file and line when a Markdown page references a local image that does not exist (requirements R2.4) | Restrictions: Standard library only. Do not commit unless asked | _Leverage: mkdocs.yml | _Requirements: R2.4 | Success: A missing image gives a non-zero exit, a clean tree gives zero; both tried once. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 11. Add the manual workflow
  - Files: .github/workflows/manual.yml
  - _Leverage: .github/workflows/ci.yml_
  - _Requirements: R2.3, R2.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: CI engineer | Task: On push and pull request for the manual's paths: check and strict build. On workflow_call with inputs ref and deploy: build, upload-pages-artifact, deploy-pages (requirements R2.3, R2.4) | Restrictions: Verify current action versions. Least permissions. Do not commit unless asked | _Leverage: .github/workflows/ci.yml | _Requirements: R2.3, R2.4 | Success: The YAML is valid and deploy runs only when deploy is true. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 12. Publish from the nightly and stamp the version
  - Files: .github/workflows/nightly.yml
  - _Leverage: manual.yml_
  - _Requirements: R2.3, R6.3_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: CI engineer | Task: Pass -p:NightlyTag to the desktop publish, output the built commit, and add a manual job after release that calls manual.yml with it and deploy true (requirements R2.3, R6.3) | Restrictions: A failed manual job must not stop the release. contents read, pages write, id-token write only. Do not commit unless asked | _Leverage: manual.yml | _Requirements: R2.3, R6.3 | Success: The release job is unchanged apart from the tag and the output. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 13. Create the screenshot tool
  - Files: tools/PressToShape.Screenshots/PressToShape.Screenshots.csproj, tools/PressToShape.Screenshots/Program.cs, tools/PressToShape.Screenshots/ScreenshotRenderer.cs, src/PressToShape.App/PressToShapeApp.axaml.cs, src/PressToShape.App/PressToShape.App.csproj
  - _Leverage: HeadlessUi, tools/PressToShape.CursorImages_
  - _Requirements: R3.1, R3.2, R3.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Avalonia developer | Task: Add an internal PressToShapeApp constructor taking ISettingsStore, InternalsVisibleTo, and a headless Skia renderer of the real desktop shell (dark, English, Inter, 1440x900, scale 1, no autosave). Render one window to prove it works, and add the project to the solution (requirements R3.1, R3.2, R3.5) | Restrictions: Only packages already in Directory.Packages.props. Never read or write the user's settings. Do not start an emulator. Do not commit unless asked | _Leverage: HeadlessUi, tools/PressToShape.CursorImages | _Requirements: R3.1, R3.2, R3.5 | Success: A PNG of the full shell is written and looks right when opened; if headless capture cannot do this, stop and tell the user. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 14. Add shots and the generate command
  - Files: tools/PressToShape.Screenshots/Shot.cs, tools/PressToShape.Screenshots/Shots.cs, tools/PressToShape.Screenshots/Program.cs, docs/manual/samples/getting-started.p2s
  - _Leverage: ProjectFile.Read, EditorState.ReplaceDocument and SetSelection, docs/screenshots/landscape.p2s_
  - _Requirements: R3.1, R3.3, R3.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Add Shot(name, sample, setup, crop), the shot list and 'generate', which writes docs/manual/images and removes unused images. A bad sample names the file, exits 1 and changes nothing (requirements R3.1, R3.3, R3.4) | Restrictions: Create samples with the Core document model. Do not commit unless asked | _Leverage: ProjectFile.Read, EditorState.ReplaceDocument and SetSelection, docs/screenshots/landscape.p2s | _Requirements: R3.1, R3.3, R3.4 | Success: Running generate twice gives identical files. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 15. Test the screenshot tool
  - Files: tests/PressToShape.Screenshots.Tests/PressToShape.Screenshots.Tests.csproj, tests/PressToShape.Screenshots.Tests/ShotTests.cs, .github/workflows/ci.yml, PressToShape.sln
  - _Leverage: PressToShape.CursorImages.Tests_
  - _Requirements: R3.4, R2.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Test engineer | Task: Test that pages and shots match both ways and that one shot renders to identical bytes twice. Add the tests and the tool's format check to ci.yml (requirements R3.4, R2.4) | Restrictions: No test writes into the repository. Do not commit unless asked | _Leverage: PressToShape.CursorImages.Tests | _Requirements: R3.4, R2.4 | Success: Tests pass locally. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 16. Write Getting started and Files
  - Files: docs/manual/getting-started.md, docs/manual/files.md, tools/PressToShape.Screenshots/Shots.cs, mkdocs.yml
  - _Leverage: DocumentFileService, autosave spec_
  - _Requirements: R1.1, R1.2, R1.3, R1.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Write both pages, add them to the navigation and render their images (requirements R1.1, R1.2, R1.3, R1.4) | Restrictions: Verify every statement in the running code or app; use the English UI texts; describe nothing that is disabled. Add the shots the page needs and only those. Do not commit unless asked | _Leverage: DocumentFileService, autosave spec | _Requirements: R1.1, R1.2, R1.3, R1.4 | Success: A new user can go from a new document to an SVG export by following the page. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 17. Write Drawing and Appearance
  - Files: docs/manual/drawing.md, docs/manual/appearance.md, tools/PressToShape.Screenshots/Shots.cs, mkdocs.yml
  - _Leverage: text-tool, path-and-pen-tool, gradients specs_
  - _Requirements: R1.1, R1.3, R1.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Write both pages, navigation and images, with samples where needed (requirements R1.1, R1.3, R1.4) | Restrictions: Verify every statement in the running code or app; use the English UI texts; describe nothing that is disabled. Add the shots the page needs and only those. Do not commit unless asked | _Leverage: text-tool, path-and-pen-tool, gradients specs | _Requirements: R1.1, R1.3, R1.4 | Success: Strict build and image check pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 18. Write Organizing and Boolean operations
  - Files: docs/manual/organizing.md, docs/manual/booleans.md, tools/PressToShape.Screenshots/Shots.cs, mkdocs.yml
  - _Leverage: groups-and-arrange, snapping-and-grid, live-shapes specs_
  - _Requirements: R1.1, R1.3, R1.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Write both pages, navigation and images (requirements R1.1, R1.3, R1.4) | Restrictions: Verify every statement in the running code or app; use the English UI texts; describe nothing that is disabled. Add the shots the page needs and only those. Do not commit unless asked | _Leverage: groups-and-arrange, snapping-and-grid, live-shapes specs | _Requirements: R1.1, R1.3, R1.4 | Success: Strict build and image check pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 19. Write Masks, Mirrors and Generators
  - Files: docs/manual/masks.md, docs/manual/mirrors.md, docs/manual/generators.md, tools/PressToShape.Screenshots/Shots.cs, mkdocs.yml
  - _Leverage: masks, mirror, generators, clip-group specs_
  - _Requirements: R1.1, R1.3, R1.4_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Write the three pages, navigation and images (requirements R1.1, R1.3, R1.4) | Restrictions: Verify every statement in the running code or app; use the English UI texts; describe nothing that is disabled. Add the shots the page needs and only those. Do not commit unless asked | _Leverage: masks, mirror, generators, clip-group specs | _Requirements: R1.1, R1.3, R1.4 | Success: Strict build and image check pass. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 20. Write the shortcut page and its test
  - Files: docs/manual/shortcuts.md, tests/PressToShape.App.Tests/ShortcutPageTests.cs, mkdocs.yml
  - _Leverage: MenuBarViewModel.Menus, ToolDefinitions.All, RepoPaths_
  - _Requirements: R4.1, R4.2, R4.3, R4.4, R4.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer and technical writer | Task: Write the test first: menu gestures and tool keys must equal the rows between the markers in shortcuts.md. Then write the page, including a hand-written section of canvas keys and mouse actions taken from the code (requirements R4.1, R4.2, R4.3, R4.4, R4.5) | Restrictions: Do not change any shortcut. Do not commit unless asked | _Leverage: MenuBarViewModel.Menus, ToolDefinitions.All, RepoPaths | _Requirements: R4.1, R4.2, R4.3, R4.4, R4.5 | Success: The test fails on a missing, wrong or extra row and passes on the finished page. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 21. Write the limitations page
  - Files: docs/manual/limitations.md, mkdocs.yml
  - _Leverage: docs/feature-gap.md_
  - _Requirements: R1.1, R1.3_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Technical writer | Task: Write what a desktop user might expect and will not find, checked against the code (requirements R1.1, R1.3) | Restrictions: No promises about future features. Do not commit unless asked | _Leverage: docs/feature-gap.md | _Requirements: R1.1, R1.3 | Success: Strict build passes. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 22. Add the rule and the README section
  - Files: .claude/rules/user-manual.md, README.md
  - _Leverage: Existing rule files_
  - _Requirements: R7.1, R7.2_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Documentation engineer | Task: Add the rule (user-visible desktop changes update the page and screenshots) and README text: link, local build, rendering screenshots (requirements R7.1, R7.2) | Restrictions: Keep it short. Do not commit unless asked | _Leverage: Existing rule files | _Requirements: R7.1, R7.2 | Success: Commands in the README work as written. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [-] 23. Update the steering documents
  - Files: .spec-workflow/steering/tech.md, .spec-workflow/steering/structure.md
  - _Leverage: design.md_
  - _Requirements: R2.1, R3.5_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Maintainer | Task: Add Zensical, publishing, the new folders and projects, then request approval of each through the approvals tool with category steering (requirements R2.1, R3.5) | Restrictions: Add only what this spec introduced. Do not commit unless asked | _Leverage: design.md | _Requirements: R2.1, R3.5 | Success: Both approvals are granted and deleted. Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._

- [x] 24. Regenerate the code index and verify everything
  - Files: docs/index/
  - _Leverage: tools/PressToShape.CodeIndex_
  - _Requirements: R1.3, R5.1, R6.1_
  - _Prompt: Implement the task for spec user-manual, first run spec-workflow-guide to get the workflow guide then implement the task: Role: Maintainer | Task: Regenerate the index, run build, tests, format check, manual build and image check. Try F1, Keyboard Shortcuts and About in the running app (requirements R1.3, R5.1, R6.1) | Restrictions: Do not commit unless asked. Do not commit unless asked | _Leverage: tools/PressToShape.CodeIndex | _Requirements: R1.3, R5.1, R6.1 | Success: All pass with no new warnings; report what could not be checked (Windows, live Pages site). Set the task to [-] in tasks.md before starting, record it with log-implementation (with artifacts) when done, then set it to [x]._
