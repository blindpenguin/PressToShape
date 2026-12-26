# Measurements

## Before (2026-12-26, owner's tablet, Release build, one curved stroke with the real pen)

- The pen sends about 300 positions a second, about 7 in each pointer event.
- 5.7 s of drawing took 12.8 s to handle. Android reported that the app stopped responding.
- One event took 8 ms at the start, 28 ms after 1.1 s, 288 ms after 2 s and 3.9 s at the end. While the app is busy, the next
  event carries more positions (up to 281), so the delay snowballs.
- Per position: smoothing about 1-2 ms; updating the draft and everything bound to it 1 ms rising to 10-50 ms (most of the
  time). This includes the outline of the whole stroke (`Draft` builds it on every read).
- Recording the draft in `Render` took up to 5 ms at 3,284 outline pieces. Rasterizing on the render thread was not timed.

Temporary timing lines were used and removed again.

## After (2026-12-26, same tablet, Release build, strokes drawn by the owner with the pen)

The owner: the line keeps up.

- 9,680 positions in 2,377 events (at most 55 positions in one).
- Handling one event: median 0.4 ms, 99th percentile 1.3 ms, worst 29 ms.
- Recording the stroke in `Render`: median 0.8 ms, 99th percentile 4.8 ms, worst 35 ms, with up to 96 frozen pieces.
- Lifting the pen: 37 ms for 3,759 positions, 60 ms for 4,225 (R3.2 asks for under 500 ms).
- Release of 9,000 positions on the desktop PC: 0.26 s.

## Not checked on the device

- A drawing with 200 brush strokes (R1.5): the check had only a few.
- A mirror (R1.4), and a mouse on the desktop (R1.6).
