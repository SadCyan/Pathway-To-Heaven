# Stage 10 — 77-Lap Checkpoints and Start-Point Selection

Approved 2026-12-29; final plan only (no code/assets). Builds on the approved Stage 0 checkpoint
decisions and Stage 1.5 item-level rules.

### 10.1 Thresholds, storage, unlock

- Constant `CheckpointEvery = 77`; max lap/level cap is `Equipment.MaxItemLevel = 777`. Valid
  completed-lap milestones are `77, 154, 231, 308, 385, 462, 539, 616, 693, 770` (multiples of 77
  up to max; 777 is not a multiple).
- `MetaData` gains `public List<int> checkpoints = new List<int>();` storing **completed-lap
  milestones** in ascending unique order. A milestone `c` represents start point `c + 1`
  (e.g. completing 77 unlocks start at lap 78). Helpers:
  - `RunRules.CheckpointStartLap(int clearedLap) => clearedLap + 1`;
  - `RunRules.UnlockedStartLaps(MetaData meta)` → `[1]` plus `checkpoints.Select(c => c + 1)`;
  - `RunRules.StartLap(MetaData meta)` → highest unlocked start lap (`1` if none), replacing the
    current `=> 1` placeholder.
- **Unlock point:** when a lap is completed (boss victory for boss laps; reaching Start and
  finishing lap reward): in `RunRules.Advance` at the point where `bestLap` is updated / lap
  completion is credited, after boss victory and before `boostPending` is presented, if
  `run.lap % 77 == 0 && run.lap <= 770` and not already stored:
  - add milestone, keep sorted/unique;
  - append log line `Checkpoint unlocked: start at Lap {run.lap + 1} ({run.lap} laps cleared).`;
  - `SaveSystem.Save` happens on the turn result as usual (`GameController.Roll` saves after
    `TakeTurn`); persist immediately on the boost choice path too because `FinishLap` already saves
    in the UI handler. Checkpoint remains even if the player later abandons/New Run before claiming
    the lap boost (lap/boss already completed). Ensure defeat before boss victory never unlocks.
- **Normalization/migration:** on load/start (`GameController.Start` alongside
  `Equipment.Prepare(save.meta)`), initialize null list, remove invalid/duplicate/out-of-range
  entries, sort ascending. Backfill milestones `<= save.meta.bestLap` from existing saves (e.g. a
  save with `bestLap >= 77` gains checkpoint 77) so progress is not lost; do not lower `bestLap`.
  Save normalized data.
- **Start state:** keep the existing fresh-run-at-`startLap` model (`RunRules.StartRun(save, seed,
  startLap)` / `NewHero(meta, startLap)` / `Equipment.Apply(meta, run, startLap)`):
  - `run.lap = startLap`, `position = 0`, fresh `RunData` (gold 50, level 1, xp 0, no learned
    skills/boosts from the checkpoint run, full HP from meta upgrades, no old loot/pending state);
  - **every currently equipped item is set to the chosen `startLap` number** — all usable loadout
    slots and the carried soulbound item are stamped at `startLap`, overwriting their previous
    item levels (so starting at lap 78 never begins with level-1 gear); `StartRun` also updates the
    permanent worn `OwnedGear.level` for non-soulbound items as today; unequipped stash keeps its
    stored levels; soulbound dynamic leveling continues from `startLap` each later lap;
  - normal opening `levelsPending = 1` first skill choice with deterministic seed;
  - day/night phase and zone derive from `run.lap` via Stage 7 world rules (e.g. lap 78 is in the
    correct cycle/zone); next boss is the next multiple of 7 (`84` if starting at 78); board layout
    uses the start lap's seeds. No extra phase/zone save fields.
  - No catch-up snapshot (gold/levels/skills/stat boosts) is carried; balance at high laps is a
    playtest tuning item, not hidden in checkpoint logic.
- **`StartLap(meta)` integration:** `GearPulls.Pull` continues calling `RunRules.StartLap(meta)` so
  new essence-pulled stash gear gets the highest unlocked start lap's level (default 1 before any
  checkpoint; capped by item-level clamp). When a run chooses a lower checkpoint, `Equipment.Apply`
  stamps worn gear to that run's start lap as usual; unequipped stash stays as stored. Validate
  `StartRun` requested lap is `1` or in `UnlockedStartLaps(meta)` (fallback to 1 for invalid/save-
  edited values).

### 10.2 Start-point selector UI and RunMenu flow

- Main menu Main tab keeps the primary `Continue Run` / `Start Run` button (active runs also keep
  the `New Run` warning button). Add a compact **checkpoint start-point selector directly above
  the primary button** on the Main tab, built entirely from `UIFactory` (no new art/assets).
- Selector layout:
  - One horizontal row: left arrow button (`<`), centered lap readout, right arrow button (`>`);
    arrow buttons are large touch targets on either side of the readout.
  - Center readout: prominent `Lap N` line and a smaller secondary line. Unlocked candidate shows
    normal text (`Lap 78` / `77 laps cleared` or `Start Of Run` for lap 1); locked candidate shows
    the lap number in muted grey (`Lap 155` / `Locked — 154 laps cleared required`). Arrows stay
    usable while locked.
  - Sits above the primary button (same position whether inactive `Start Run` or active `Continue
    Run`); does not overlap the Main Menu title/status text above or the primary/`New Run` buttons
    below. Fits safe areas across 16:9, 18:9, 19.5:9, 20:9 and 21:9 with notches/rounded corners.
- Candidate sequence and stepping:
  - Fixed start-point candidates: `Lap 1`, then each 77-lap checkpoint start:
    `78, 155, 232, 309, 386, 463, 540, 617, 694, 771` (11 entries total, `1 + 77×k` for
    `k = 0..10`).
  - Left arrow steps one candidate down (minimum `Lap 1`, left arrow disabled at `Lap 1`);
    right arrow steps one candidate up, including past the highest unlocked checkpoint into future
    locked starts (maximum `Lap 771`, right arrow disabled at `Lap 771`). No wrapping.
  - Default selection when the app/menu starts = highest unlocked start lap
    (`RunRules.StartLap(meta)`); the chosen index is kept in `GameController` across Main-tab
    switches and menu rebuilds during the session (not persisted to save). A selection that is
    locked stays selected (grey) until the player arrows back to an unlocked start; if that
    checkpoint later unlocks, the same selection becomes enabled automatically.
- Locked/unlocked behavior and buttons:
  - A candidate is unlocked iff it is `1` or equals `cleared + 1` for a stored checkpoint in
    `MetaData.checkpoints` (`UnlockedStartLaps(meta)`).
  - **Inactive run:** `Start Run` is enabled only while the selected candidate is unlocked. While
    locked, grey the lap text and disable/grey the `Start Run` button (`interactable = false`, no
    click/confirm) until the player moves with the arrows to an unlocked start.
  - **Active run:** `Continue Run` stays enabled regardless of the selector because it resumes the
    current run. `New Run` is enabled only while the selected candidate is unlocked; while locked,
    grey the lap text and disable/grey the `New Run` button, so it cannot open the overwrite
    confirmation. Tapping enabled `New Run` keeps the existing warning confirmation
    (`Starting a new run ends your current run immediately. You will not choose a soulbound item
    from it.` / `New Run`); Cancel keeps the current run, its pending popups, and the selected lap.
  - Arrow taps update the readout, locked/unlocked styling, and button enabled states in place
    (no menu rebuild/flicker). Disabled styling must be explicit on the button image/caption
    (including the warning-red `New Run`), restoring normal colors when unlocked.
- Confirm/start behavior:
  - Inactive `Start Run`: directly starts the selected unlocked lap (no extra chooser popup).
  - Active `New Run`: after warning confirmation, calls `RunRules.AbandonRun(save)` (no soulbound
    selection), then starts the selected unlocked lap.
  - Starting always calls `RunRules.StartRun(save, Environment.TickCount, selectedStartLap)` with
    the explicit lap (including Lap 1), saves, closes the menu, resets dice/log/roll UI, and calls
    `ShowRun()`; opening skill offers appear via `ShowPending` as usual. `StartRun` still validates
    the lap and falls back to 1 for invalid/save-edited state.

### 10.3 Files / verification

Files: `GameData.cs` (`MetaData.checkpoints`), `RunRules.cs` (`CheckpointEvery`,
normalization/unlock, `StartLap`, `UnlockedStartLaps`, `StartRun` validation/unlock path),
`Equipment.cs` (if normalization hook lives there), `GameController.cs` (startup normalize,
selector state/build, `StartRun` selected lap), `RunMenu.cs` (Main-tab selector row, arrow
handlers, Start Run/New Run flow), docs (`design.md`, `items.md`). No new popup class/file needed.

Verification:

- Completing laps 76→77→78: no unlock at 76; unlock at boss/lap completion 77, log line, remains
  after abandoning before/within boost, persists across save/reload; next unlock at 154 (not 78–153);
  cap at 770 / never 848.
- Old save with `bestLap = 0/76/77/100` yields no/77/77/77 milestones respectively; invalid entries
  cleaned; `StartLap(meta)` returns 1 then 78/155 etc.
- Selector row sits directly above `Start Run`/`Continue Run`, arrows step through
  `1 → 78 → 155 → ... → 771` and back down to `1`; left disabled at 1, right disabled at 771; default
  selection is highest unlocked start.
- At a locked selection (e.g. unlocked 1/78, navigated to 155): `Lap 155` is grey; `Start Run`
  (inactive) or `New Run` (active) is disabled and cannot be tapped/confirmed; active `Continue Run`
  remains usable; arrowing back to 1 or 78 restores normal lap text and enables the action button.
  Locked selections are allowed in both directions and before any checkpoint is unlocked.
- Inactive Start Run at unlocked selection creates a fresh run at exactly that lap (title, HUD
  `Lap N`, board from that lap, correct day/night/zone, next boss alignment), including explicitly
  choosing Lap 1 after checkpoints exist.
- New Run active: warning confirmation; cancel keeps active run/pending state and selected lap;
  confirm abandons old run with no soulbound/keep screen and starts selected unlocked lap; permanent
  meta/essence/gear/checkpoints/settings preserved.
- Starting at lap 78 sets every currently equipped item (all usable loadout slots + carried
  soulbound) to item level 78, including gear that was previously level 1 or a different level;
  soulbound continues to 79 after completing that lap; stash unequipped items unchanged; essence
  pull at menu uses highest unlocked start lap; invalid save-edited start falls back to lap 1.
- Selector row, text wrapping, and controls fit safe areas and remain tappable across 16:9–21:9
  with notches/rounded corners.
