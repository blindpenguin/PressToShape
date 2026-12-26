# Requirements Document

## Introduction

On the owner's tablet a brush stroke keeps up for about 2 cm, then slows to a standstill. The finished line appears only after the
pen is lifted (seen on a Release build, 2026-12-26). This spec makes the Brush keep up with the pen at any stroke length.

## Alignment with Product Vision

product.md asks for comfortable drawing with a stylus and for drawing that stays responsive. It leaves concrete targets to a spec.
`freehand-brush` already requires a stroke "without visible lag", which is not met.

## Requirements

### R1: The line keeps up with the pen

**User Story:** As a user, I want the line to stay under my pen however long I draw, so that I can see what I am drawing.

#### Acceptance Criteria

1. WHILE a brush stroke is drawn THEN the shown line SHALL follow the pen without visible delay on the owner's tablet with a Release build.
2. The time the app needs for one pen movement SHALL NOT grow with the length of the stroke, tested with strokes of up to 30 seconds of drawing.
3. Criteria 1 and 2 SHALL hold with and without pen pressure, with and without "Taper ends", at every smoothing value, and for curved strokes.
4. Criteria 1 and 2 SHALL hold in a mirror, where the reflections are drawn too.
5. Criteria 1 and 2 SHALL hold in a drawing that already has many brush strokes (tested with 200).
6. The same SHALL apply on the desktop.

### R2: The preview may differ slightly

**User Story:** As a user, I accept a slightly rougher line while drawing, if it stays fast.

#### Acceptance Criteria

1. WHILE a stroke is drawn THEN its smoothing and width MAY differ slightly from the finished line.
2. A part of the line that is already drawn SHALL NOT visibly move while the stroke goes on, except near the pen and near a tapered end.
3. The shown line SHALL reach the pen: no part of the movement SHALL be left out.

### R3: The finished line stays as it is

**User Story:** As a user, I want the same result as today, only faster.

#### Acceptance Criteria

1. The object added on release SHALL be the same as today for the same pen movement.
2. WHEN the pen is lifted THEN the finished line SHALL appear within half a second for a stroke of 30 seconds.
3. Undo, cancelling a stroke, the dot for a tap and the closing of a line SHALL behave as today.

## Non-Goals

- Speeding up other drags (moving, node editing, the Width tool).
- Continuing an existing path and short strokes (a later spec).
- Changes to smoothing, fitting or the look of finished strokes.

## Non-Functional Requirements

### Code Architecture and Modularity
- Stroke processing stays in Core without Avalonia and is unit-tested. No new NuGet packages.

### Performance
- The cause is measured on the tablet before and after, and both numbers are written into the spec folder.

### Reliability
- Any movement SHALL give a valid line or none, never an error.

### Usability
- No new settings and no new texts.
