# Requirements Document

## Introduction

When an unexpected error ends PressToShape today, nothing is left behind. This spec writes a local crash report and tells the
user at the next start, so that a bug can be reported with useful facts. Autosave recovery stays as it is.

## Alignment with Product Vision

`product.md`: no lost work, and no network or telemetry (`tech.md`). Reports stay on the device until the user shares them.

## Requirements

### R1: Write a report

**User Story:** As a user, I want a crash to leave a report, so that I can tell what happened.

#### Acceptance Criteria

1. WHEN an unexpected error ends the app on Linux, Windows or Android THEN the app SHALL write a report to its local data
   folder before it ends, and SHALL then end as it does today.
2. A report SHALL hold the app version, the operating system and its version, the .NET version, the date and time, and the
   error types, messages and stack traces, including inner errors.
3. The build SHALL be named in every report and in the About dialog: the nightly tag, or for a local build the git commit.
4. IF writing the report fails THEN the app SHALL end without a second error.
5. The app SHALL NOT send a report anywhere by itself.

### R2: Errors that do not end the app

**User Story:** As a developer, I want errors in background tasks recorded, so that they are not lost.

#### Acceptance Criteria

1. WHEN an error in a background task goes unhandled and the app keeps running THEN it SHALL be written to a report.
2. Such a report SHALL NOT cause a message at the next start.

### R3: No personal data in reports

**User Story:** As a user, I want to paste a report into a public issue without giving away my name or files.

#### Acceptance Criteria

1. The user's home folder SHALL be replaced wherever it appears.
2. File names and paths of the user's files in error messages SHALL be replaced.
3. A report SHALL NOT hold drawing content, settings or the recent-files list.
4. Names of the app's own source files, types and methods SHALL stay.

### R4: Keep few reports

#### Acceptance Criteria

1. The app SHALL keep the 5 newest reports and delete older ones.
2. WHEN several errors happen at almost the same time THEN no report SHALL be damaged.

### R5: Message at the next start

**User Story:** As a user, I want to be told that the app crashed, so that I can report it.

#### Acceptance Criteria

1. WHEN the app starts and a crash report has not been shown yet THEN it SHALL show a message that PressToShape ended
   unexpectedly.
2. The message SHALL come after the recovery of unsaved work (on the tablet: after the recovered drawings are in the gallery)
   and before the normal start.
3. Each crash SHALL be announced once. IF several are waiting THEN one message SHALL cover them and act on the newest.
4. "Copy report" SHALL put the report text on the clipboard (desktop and tablet).
5. On the desktop, "Open log folder" SHALL open the folder of the reports in the file manager.
6. On the tablet, "Share" SHALL open the Android share sheet with the report text.
7. IF an action fails THEN the app SHALL say so and keep running.
8. The message SHALL be in English and German.

## Non-Goals

- Sending reports, telemetry, or a link that files an issue.
- General activity logging.
- Catching errors to keep the app running.
- Crashes in native code and the system ending the app (no error reaches the app then).
- Release pipeline changes.

## Non-Functional Requirements

- **Reliability:** reporting must work when the app is in a bad state, so it does as little as possible while crashing. A
  damaged or unreadable report must not stop the app from starting.
- **Testability:** writing, cleaning and keeping reports are tested without a real crash.
- **No new packages.** The user manual describes the message and where reports are.
