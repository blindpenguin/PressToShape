# User manual

The user manual of the desktop app is in `docs/manual/` (site settings: `mkdocs.yml`).

- A change of user-visible desktop behavior updates the affected manual page in the same change. Describe only what works.
- Menu shortcuts and tool keys are listed in `docs/manual/shortcuts.md`; a test fails when the page and the code differ.
- After a change of the desktop UI, render the screenshots again and commit them: `dotnet run --project tools/PressToShape.Screenshots -- generate`. New pictures are added in `Shots.cs`, with a sample in `docs/manual/samples/`.
