# Requirements Document

## Introduction

The C# conventions in `.claude/rules/csharp.md` are checked by review only, and warnings fail the build in some projects but
not in others. This spec makes the build and CI enforce them, and fixes what is found today. Users of the app see no change.

## Alignment with Product Vision

`product.md` asks to keep the codebase clean enough to grow feature by feature. `tech.md` asks for compiler analyzers and a
warning-free build.

## Requirements

### R1: Warnings are errors everywhere

**User Story:** As the owner, I want every warning to fail the build, so that none can pile up.

#### Acceptance Criteria

1. WHEN any project of the solution (`src/`, `tools/`, `tests/`, including Android and Benchmarks) is built with a compiler or
   analyzer warning THEN the build SHALL fail.
2. The setting SHALL be defined in one place for all projects, with no repeated copies in project files.

### R2: Analyzers

**User Story:** As a developer, I want the .NET analyzers to run on every build, so that likely mistakes are found early.

#### Acceptance Criteria

1. WHEN a project is built THEN the recommended analyzer set of the .NET SDK SHALL run (not all rules).
2. No new NuGet package SHALL be added.

### R3: Style rules

**User Story:** As a developer, I want the C# conventions enforced by the build, so that the code reads the same everywhere.

#### Acceptance Criteria

1. The repository SHALL have an `.editorconfig` that encodes the rules of `csharp.md` that the SDK can check: file-scoped
   namespaces, namespaces that match folders, naming (types and members, `_camelCase` private fields, `I` for interfaces),
   `var` when the type is apparent, no unused usings, no unused private members.
2. WHEN code breaks one of these rules THEN the build SHALL fail.
3. The rules SHALL apply to tests and tools as to product code. The only general exception for tests SHALL be underscores in
   names (`Method_Scenario_Expected`).
4. `csharp.md` SHALL say which rules the build enforces.

### R4: Existing findings

**User Story:** As the owner, I want today's findings fixed, so that the new rules start from a clean build.

#### Acceptance Criteria

1. All findings SHALL be fixed, including the constant-array hint in tests.
2. IF a finding is a false alarm or the fix would only add useless code THEN it MAY be suppressed at that spot with a written
   reason. A rule that is wrong for the whole project MAY be switched off in `.editorconfig` with a comment.
3. The app SHALL behave as before, and all existing tests SHALL pass.

### R5: CI

**User Story:** As the owner, I want CI to catch what a local build can miss, so that `master` stays consistent.

#### Acceptance Criteria

1. WHEN CI runs THEN it SHALL fail if `docs/index/` is out of date (`CodeIndex check`).
2. WHEN CI runs THEN it SHALL build the Benchmarks project and check its format, so that R1 to R3 hold for it too.

## Non-Goals

- A line length limit (the SDK tools cannot enforce one), and reformatting long lines.
- The full analyzer set (`AnalysisMode=All`).
- Splitting large classes, the crash log (own spec), package updates and release pipeline changes.
- Building Android in the normal CI run. Android stays covered by the local build and the nightly run.

## Non-Functional Requirements

- **Reliability:** fixes are mechanical where possible. A fix that could change behavior gets a test.
- **Performance:** no change to the running app is intended.
