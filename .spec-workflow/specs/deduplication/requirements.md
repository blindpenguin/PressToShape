# Requirements Document

## Introduction

A code check on 2026-12-25 (building on `docs/dry-review-2026-11-22.md`) found the same logic maintained in several places. In one place the copies have drifted into a bug: removing a source from a mirror that sits inside a group leaves the user at the top level, while generators and live shapes return to that group. This spec fixes the bug and gives each duplicated rule one home.

Apart from R1 and R5, the user sees no change.

## Alignment with Product Vision

`product.md` asks for a codebase clean enough to grow feature by feature. Every new container object or canvas handle currently copies more of this code.

## Requirements

### R1: Removing from a mirror keeps the parent group

**User Story:** As a user, I want to stay in the group I was working in after I take a source out of a mirror, so that mirrors behave like generators and live shapes.

#### Acceptance Criteria

1. WHEN the user removes sources from an entered mirror that is inside a group THEN the system SHALL leave the mirror and keep that group entered.
2. WHEN the mirror is not inside a group THEN the system SHALL leave the mirror and have no group entered.
3. WHEN sources are removed from a generator or a live shape THEN the system SHALL behave as before.

### R2: Editor commands share one result handling

**User Story:** As a developer, I want the path, live shape, generator and mirror commands to handle their results in one way, so that a change is made once.

#### Acceptance Criteria

1. Applying a successful result, and telling the user about a failed one, SHALL be written in exactly one place for all four command groups.
2. Running an operation in the background, the busy state and the handling of a throwing operation SHALL be written in exactly one place.
3. Logic that the generator and mirror commands have in common (removing several sources, leaving the entered object, finding the object to add to) SHALL be written in exactly one place.
4. History step names, messages, resulting selection and entered group SHALL stay the same, except as R1 states.

### R3: Generators and mirrors share their document operations

**User Story:** As a developer, I want the rules that generators and mirrors have in common written once, so that they cannot drift apart.

#### Acceptance Criteria

1. The common rules of add, remove, change settings, expand and release SHALL be written once. Differences (which sources are allowed, how the copies are built) SHALL stay with the generator or the mirror.
2. Changing all shapes below a container when it is transformed (the recursive mapping) SHALL be written in exactly one place.
3. For the same input, every generator and mirror operation SHALL give the same document and the same failure as before.

### R4: One place for point rotation and distance

**User Story:** As a developer, I want one rotation and one distance function, so that I do not write them again.

#### Acceptance Criteria

1. Rotating a point by an angle in degrees SHALL be written in exactly one place.
2. The distance between two points SHALL be written in exactly one place. This covers private helpers and inline square-root calculations in `src/`.
3. Calculations that are not a point-to-point distance (distance to a line, segment or curve, signed distance to an axis) are not affected, but they SHALL use R4.2 where they contain a point-to-point distance.
4. Results SHALL be equal to the old ones within floating-point rounding.

### R5: One atomic file write

**User Story:** As a user, I want my settings saved as safely as my drawings, so that a crash does not leave them empty or old.

#### Acceptance Criteria

1. Documents, recovery copies and settings SHALL be written by the same atomic write.
2. WHEN settings are saved THEN the system SHALL flush them to disk before it replaces the old file.
3. IF saving the settings fails THEN the system SHALL keep the old file, remove the temporary file, log a warning and continue, as now.
4. The settings file content SHALL stay the same (same JSON text, readable by the current version).

### R6: Shared tablet dialog hosting and node handle drawing

**User Story:** As a developer, I want the two tablet dialog hosts and the two node overlays to share their common parts.

#### Acceptance Criteria

1. Showing one dialog at a time inside the tablet layout SHALL be written in exactly one place. Back and dismiss SHALL behave as before for both dialogs.
2. Drawing node handle lines and dots SHALL be written in exactly one place. The node and pen overlays SHALL look as before.

### R7: One definition of the unit field

**User Story:** As a developer, I want the number field with a unit label defined once.

#### Acceptance Criteria

1. The "px" label inside a number field SHALL be defined in exactly one place for all views.
2. Appearance, layout on desktop and tablet, input behavior and accessible names SHALL stay the same.

### R8: Shared test support

**User Story:** As a developer, I want test fakes written once, so that new tests do not copy them again.

#### Acceptance Criteria

1. The fake shutdown of the App tests SHALL exist once.
2. The fake compilation source of the CodeIndex tests (now named `FakeSource` or `FakeProjects`) SHALL exist once.
3. `RepoPaths` SHALL exist as one source file used by both test projects that need it.
4. All existing tests SHALL still run and pass.

## Non-goals

- Findings D2 (command and shortcut lists), D3 (boolean settings), D4 (shape type switch), D6 (tolerances and limits) and D8 (tool helpers) of the DRY review.
- The atomic write copies in `tools/`.
- Sharing controls between the desktop and tablet status bars, and the settings page layouts.
- New features, file format changes, new packages.

## Non-Functional Requirements

### Code Architecture and Modularity
- Dependencies keep pointing one way (`Desktop/Android -> App -> Core`). Core stays free of Avalonia and file system code.

### Performance
- No measurable slowdown on canvas drawing, hit testing or snapping.

### Reliability
- R1 starts with a failing test. Behavior that must stay the same and has no test yet gets one before it is moved.
- `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` pass, and the code index is regenerated.

### Usability
- No new or changed user-visible text.
