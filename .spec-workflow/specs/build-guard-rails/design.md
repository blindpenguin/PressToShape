# Design Document

## Overview

Build settings move to the root `Directory.Build.props`, style rules go into a new root `.editorconfig`, the findings are fixed,
and CI gets two more checks. No new package.

## Steering Document Alignment

- `tech.md`: uses the SDK analyzers and `dotnet format`; keeps the build warning-free.
- `structure.md`: build settings stay in the root props file. No folder changes.

## Current state

| Item | Today |
|---|---|
| `TreatWarningsAsErrors` | Core, `tests/Directory.Build.props` and three test projects; off for App, Desktop, Android, tools |
| `.editorconfig`, analyzer level | none |
| Trial run with the new rules | about 90 findings in `src/`, 40 in `tools/`, 320 in `tests/` (not counting underscores in test names); 8 broken doc references; none of their own in Android |

## Components

### `Directory.Build.props` (R1, R2)

| Property | Value | Why |
|---|---|---|
| `TreatWarningsAsErrors` | `true` | R1 |
| `AnalysisLevel` | `latest-recommended` | R2 |
| `EnforceCodeStyleInBuild` | `true` | style rules run in the build, not only in the IDE |
| `GenerateDocumentationFile` | `true` | the compiler only reports unused usings (IDE0005) with this on |
| `NoWarn` | adds `CS1591;CS1573` | missing comments and partly documented parameters stay allowed; broken references stay errors |
| `PublishDocumentationFile`, `PublishReferencesDocumentationFiles` | `false` | keeps the XML files out of published releases |

The `TreatWarningsAsErrors` copies are removed from the project files, and `tests/Directory.Build.props`, which then holds
nothing else, is deleted.

### `.editorconfig` (R3)

Only C# rules that are enforced; no whitespace settings, so existing files are not reformatted.

| Rule in `csharp.md` | Setting |
|---|---|
| File-scoped namespaces | `csharp_style_namespace_declarations` (IDE0161) |
| Namespaces match folders | IDE0130 |
| `PascalCase` types and members, `I` for interfaces | naming rules |
| `_camelCase` private fields; `const` and `static readonly` in `PascalCase` | naming rules (the second is what the code does today) |
| `var` when the type is apparent | `csharp_style_var_when_type_is_apparent` (IDE0007) |
| No unused usings or private members, `readonly` fields | IDE0005, IDE0051, IDE0052, IDE0044 |

`[tests/**/*.cs]` switches off CA1707 (underscores), the only general exception (R3.3).

Not enforced, and said so in `csharp.md` (R3.4): the `Async` suffix (a naming rule would also hit `async void` event handlers
and every async test name), dead or commented-out code, and the async, dispose and exception rules beyond what the recommended
analyzers check.

### Fixes (R4)

| Rule | Where, about | Fix |
|---|---|---|
| IDE0005 | 220 | remove the using |
| CA1861 | 100, tests | `static readonly` field |
| IDE0130 | 30, tests | change the namespace to the folder's; files are not moved |
| CA1859, CA1822, CA1826 and other performance hints | 70 | apply; keep a public or shared interface type where the concrete one would leak, with a reason |
| CA2208, CA2201, CA1305, CA1310 | 35 | correct parameter names, specific exception types, `CultureInfo.InvariantCulture` |
| CA1001 | 8 | make the class disposable where something owns its end of life; otherwise suppress with a reason |
| CS0419, CS1572, CS1574 | 8 | correct the doc reference |

Suppressions use `[SuppressMessage]` with a `Justification`, at the member or type (R4.2).

### CI (R5): `.github/workflows/ci.yml`

1. Set up JDK 21 and `dotnet workload install android`, as `nightly.yml` does.
2. Build `tests/PressToShape.Benchmarks` with the other projects and add it to the format loop.
3. After the build, run `dotnet run --project tools/PressToShape.CodeIndex -c Release -- check`. The Android project is only
   read, not built.
4. Change the comment that says CI needs no Android workload.

A failed Android load only warns in the tool, so without step 1 the check would report a false difference.

### Docs

`csharp.md`, its copy in `.spec-workflow/user-templates/csharp.md`, and the CI step in `README.md` if it describes it.
The code index is regenerated, since sources change.

## Order of work

Findings are fixed first, folder by folder, each checked by a build with the new properties passed on the command line. The
settings are switched on last, so every commit builds.

## Error Handling

1. **A fix changes behavior** (culture, exception type): cover it with a test; an existing test that expects the old exception
   type is a question for the owner.
2. **A generated project inherits the strict settings**: BenchmarkDotNet generates one below the repository when it runs. If it
   fails, the Benchmarks folder gets the settings that stop the inheritance, and nothing else.
3. **The index check differs between machines** (for example Android reads differently on the runner): stop and report; do not
   switch the check off silently.

## Testing Strategy

- `dotnet build` (whole solution, Android included), `dotnet test`, `dotnet format --verify-no-changes`.
- A temporary unused using makes the build fail (R3.2), then is removed.
- One short benchmark run (`--job short`, one filter).
- The desktop publish output holds no `.xml` documentation files.
- CI itself can only be checked after a push, which happens when the owner asks.
