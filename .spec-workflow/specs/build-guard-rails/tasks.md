# Tasks Document

Fix tasks are split by folder and rule, not by 1 to 3 files: the changes are mechanical and spread over many files.
Until task 7, check findings with: `dotnet build <project> -p:AnalysisLevel=latest-recommended -p:EnforceCodeStyleInBuild=true
-p:GenerateDocumentationFile=true -p:NoWarn=CS1591%3BCS1573 -p:TreatWarningsAsErrors=false --no-incremental`.

- [x] 1. Add .editorconfig with the enforced C# rules
  - File: .editorconfig (new)
  - Rules and tests exception as in the design table, severity warning, no whitespace settings
  - _Leverage: design.md_
  - _Requirements: R3_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# build engineer | Task: Create the root .editorconfig exactly as the design's table says, with a [tests/**/*.cs] section that only switches off CA1707 (requirements R3) | Restrictions: No whitespace or layout settings; no rule that is not in the design | Success: rules are reported by a build with the command line properties. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 2. Fix the findings in src/
  - File: src/**
  - Unused usings, performance hints, exception parameters and types, disposable types, doc references
  - _Leverage: design.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Fix every finding in src/ (Core, App, Desktop, Android) (requirements R4) | Restrictions: Behavior stays the same; test first where behavior could change; suppress only with a Justification | Success: no findings in src/ and all tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 3. Fix the findings in tools/
  - File: tools/**
  - Culture, unused usings, performance hints, others
  - _Leverage: design.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Fix every finding in tools/ (requirements R4) | Restrictions: Generated output (index, images, screenshots) must not change because of a fix | Success: no findings in tools/ and tool tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 4. Fix unused usings and namespaces in tests/
  - File: tests/**
  - IDE0005 and IDE0130; change namespaces, do not move files
  - _Leverage: design.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Fix IDE0005 and IDE0130 in tests/ (requirements R4) | Restrictions: Do not move files; keep test names and collections | Success: no IDE0005 or IDE0130 findings and the same number of tests passes. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 5. Replace constant array arguments in tests/
  - File: tests/**
  - CA1861: static readonly fields
  - _Leverage: design.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Fix CA1861 in tests/ (requirements R4) | Restrictions: A test that changes the array must keep its own copy | Success: no CA1861 findings and all tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 6. Fix the remaining findings in tests/
  - File: tests/**
  - Performance hints, disposable types, names, culture
  - _Leverage: design.md_
  - _Requirements: R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Fix all remaining findings in tests/, Benchmarks included (requirements R4) | Restrictions: Assertions stay as strong as before; suppress only with a Justification | Success: no findings in tests/ and all tests pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 7. Switch the strict settings on
  - File: Directory.Build.props, project files with TreatWarningsAsErrors, tests/Directory.Build.props (delete)
  - Properties from the design; remove the copies
  - _Leverage: design.md_
  - _Requirements: R1, R2, R3_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# build engineer | Task: Set the properties of the design in Directory.Build.props and remove every TreatWarningsAsErrors copy (requirements R1, R2, R3) | Restrictions: No new package; if a BenchmarkDotNet run fails, only the Benchmarks folder is exempted | Success: dotnet build of the whole solution has 0 warnings, a temporary unused using fails it, the publish output has no XML docs, and one short benchmark runs. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 8. Extend CI
  - File: .github/workflows/ci.yml
  - JDK 21 and Android workload, Benchmarks build and format, CodeIndex check
  - _Leverage: design.md_
  - _Requirements: R5_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: CI engineer | Task: Change ci.yml as the design says, taking the setup steps from nightly.yml (requirements R5) | Restrictions: Do not build the Android project; do not change other workflows | Success: the commands of the workflow pass locally; CI itself is checked after a push. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

- [x] 9. Update the rule documents and the code index
  - File: .claude/rules/csharp.md, .spec-workflow/user-templates/csharp.md, docs/index/ (and README.md if it describes CI)
  - Say which rules the build enforces; regenerate the index; final checks
  - _Leverage: design.md_
  - _Requirements: R3, R4_
  - _Prompt: Implement the task for spec build-guard-rails, first run spec-workflow-guide to get the workflow guide then implement the task: Role: C# developer | Task: Document the enforced rules, regenerate docs/index and run build, test, format check and CodeIndex check (requirements R3, R4) | Restrictions: Do not edit docs/index by hand; do not commit | Success: all four checks pass. Set the task to [-] in tasks.md before starting, log it with log-implementation afterwards, then mark it [x]._

