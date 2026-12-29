# Stage 6 — Board-safe Loaded Dice Picker and Destination Highlights

Approved 2026-12-28; final plan only (no code/assets). Only Loaded Dice uses this compact picker;
other chance events keep the `EventPanel` modal.

### 6.1 Picker (`EventPopups.cs`)

- `ShowEventPopup` branches `pendingEvent == RunRules.LoadedDice` to `ShowLoadedDicePicker`; close
  any tooltip, store the panel in `eventPopup` (so `Answer`/`CloseRunScreen` destroy it), and
  explicitly hide `rollButton`. Keep `RunRules.AnswerEvent`/`nextRoll` semantics; `Roll normally`
  is the decline path.
- Build the panel on `root` at `(0,0)`: plain `760×430` opaque box `(0.13,0.11,0.24)` matching
  existing popups (no outline or full-screen shade). It fits inside the 849×849 empty board
  interior (tile inner edges ±424.5), keeping all 40 tiles and the token visible.
- Title `LOADED DICE` (`font 44`, top `y=-24`, size `700×68`); subtitle
  `Choose your next roll.` (`font 28`, top `y=-96`, size `700×44`).
- 2×2 grid: buttons `320×98`, font `32`, `x=±180`, top row `y=-200`, bottom row `y=-315` (bottom
  edge `-413`). In reading order: the three sorted `run.diceOptions` at top-left, top-right, and
  bottom-left as `Roll a {value}`; `Roll normally` at bottom-right. Options keep the default blue
  button; normal is neutral `(0.25,0.23,0.35)`. Call `Answer(true, value)` / `Answer(false)`; keep
  option order stable.
- While open: call `ShowDice(false)` (clears `rollTotal`) and `SetBoardCenterVisible(false)` to hide
  `logText` and `skillList`; leave the board, token, landscape, and tiles untouched. `rollButton`
  is hidden by the picker; auto-roll waits via `RunRules.Waiting`.
- Restore `SetBoardCenterVisible(true)` in `Answer` before `PlayMove`, in `CloseRunScreen`, and on
  `ShowRun`/`StartRun`. Dice and `rollTotal` return via `ShowDice`/`RollDice`; `RefreshHud` fills
  `skillList`.

### 6.2 Destination highlights (`RunRules.cs`, `GameController.cs`)

- Add pure `RunRules.PreviewStop(RunData run, int steps)` mirroring `Advance`'s first stop without
  mutating the run: if the Shop is within `1..steps`, return `BoardGenerator.ShopIndex`; else if
  `steps >= BoardGenerator.Size - run.position`, return `0` (Start); else return
  `run.position + steps`.
- Add a reusable pool of up to three cyan halos `(0.25,0.85,1,0.35)`, using the same two-layer
  132/110 halo geometry as `glow`, created before the token (above tiles, below token) and pulsed
  in `Update` like `glow`.
- When the picker opens, compute `PreviewStop` for each offered `diceOptions` value, deduplicate
  indices, and show one cyan halo per unique destination. `Roll normally` has no highlight. Hide
  the halos in `Answer`/`CloseRunScreen`/`ShowRun`/`StartRun`; never alter or repurpose the gold
  movement `glow`.

### 6.3 Verification

- At 16:9, 18:9, 19.5:9, 20:9, and 21:9 (including notches/rounded safe areas), all 40 tiles and
  the token stay fully visible and never under the picker; the picker stays inside the safe area.
- The 2×2 order is stable; options set `nextRoll` and caption `ROLL (N)`; `Roll normally` rolls
  randomly.
- Every unique offered destination has one cyan highlight; Shop/Start pauses follow `Advance`,
  never naive modulo; duplicates share one halo; highlights clear on answer/close/show-run and do
  not interfere with the gold movement glow.
- Dice, roll total, log, and skill chips are hidden while choosing and return after answering or
  leaving; auto-roll waits for a choice.
- Other chance-event modals remain unchanged.
