# Stage 1.5 — New Run, Abandon Run, and Item Levels

Approved 2026-12-28; all rules below are final. Plan only; no code/assets. Detailed plan:
`../feedback-plan-detailed.md`.

**Order:** Stage 1 → 1.5 → 2 → 3+. If Stage 2 lands first, convert its bare
`Smithing.InSlot` run-item calls to `Equipment.Effective` when 1.5 lands.

**Mobile aspect set (A):** 16:9 (720×1280 / 1080×1920), 18:9, 19.5:9, 20:9, 21:9, including
notches/rounded corners.

## 1.5.1 Run-ending + shared confirmation

One path, `RunRules.AbandonRun(SaveData save)`, serves main-menu New Run and in-run Abandon Run.

- End/clear the run immediately: never set `keepPending`, never call `Equipment.Keep`, never show
  the soulbound screen. Reset `save.run = new RunData()` (or clear all run fields): position/lap,
  hero, skills/levels/offers, gold, shop stock/pending flags, pending event, reward item, boosted
  spaces, loot, keepPending.
- Preserve `MetaData` exactly: earned/banked essence, upgrades, owned gear, `soulbound`, `carried`,
  smithing stones/slot levels, loadouts, best lap, settings. Existing soulbound items remain; never
  select a new one.
- Save immediately. After abandon+relaunch: main menu, no active run. After New Run: fresh run.
- Reusable confirmation modal (`ConfirmPopup` helper or `ConfirmPopup.cs`), using the existing
  full-screen shade + centered panel:
  - Shade absorbs taps; shade or `Cancel` closes only the modal with no state change.
  - Fits mobile portrait (~900×620 or shorter): short title, wrapped sentence-case warning, two
    large Title Case buttons.
  - While open: pause run animation (`Time.timeScale = 0`) and block auto-roll (`confirmPopup` in
    `TickAutoRoll` readiness, or hide/disable Roll). `ApplySettings()` restores time on cancel.
  - Confirm: close modal, clear open run popups/overlays, stop run coroutines, reset
    `Time.timeScale`, then act.

## 1.5.2 Main-menu New Run

- No active run: keep single immediate `Start Run` button.
- `save.run.active`: keep `Continue Run`; add clearly separate `New Run` below (e.g. Continue
  y=-100, 600×200; New Run y=-330, 600×150, darker red/warning, inside safe area). Label:
  `New Run`.
- Tap `New Run` → shared confirmation: title `New Run`; body:
  `Starting a new run ends your current run immediately. You will not choose a soulbound item from it.`
  (wrapped, sentence case); buttons `Cancel`, `New Run`.
- Confirm: `RunRules.AbandonRun(save)` → `RunRules.StartRun(save, newSeed)` (normal seed, lap 1) →
  save → show run. Clear old pending shop/event/reward/boost; never show keep/soulbound.
- No active run has no overwrite warning; `Start Run` stays one tap.

## 1.5.3 Top bar, hamburger menu, Settings, Abandon Run

### Top bar (`GameController.BuildScreen`)

- HP bar horizontally centered at top of safe-area root with a permanently reserved 76×76
  shield-icon lane + 12px gap immediately left of it (Stage 3): 720×76 at full safe width (e.g.
  1080 → HP x≈180..900, lane x≈92..168), never shifting when shield toggles. XP bar directly
  below aligned to the HP bar's left edge, 240×36 at y≈-100.
- Hamburger button top-right same row, inside safe area: anchor/pivot top-right, ~20 margin,
  ~88×76 (matches HP height, comfortable touch target). Draw three clearly visible horizontal bars
  (UI boxes, or glyph fallback) on dark rounded background. Keep a clear gap from HP bar's right
  edge; on narrow safe widths shrink HP bar while preserving the reserved icon lane instead of
  colliding (`hpWidth = min(720, safeWidth - 248)`).
- Keep HUD text below top row; no overlap with HP/XP/menu across A.
- Button visible only while `save.run.active` (hidden on main menu, defeat/keep screen, after
  abandoning). Put it in a persistent topmost run overlay so it stays visible/tappable over the
  shop modal and run popups; re-raise as last sibling when popups/panels open;
  confirmation/settings/dropdown open above it.

### Dropdown

- Right-aligned panel directly beneath button, inside safe area, width ~360–400, three stacked
  rows ~92–100 px each, dark rounded background. Outside tap closes with no action.
- While open: pause run (`Time.timeScale = 0`; restore via `ApplySettings()` on close), block
  auto-roll and Roll input.
- Rows top→bottom, Title Case:
  1. `Settings` — opens Settings modal; run unchanged.
  2. `Abandon Run` — red background (same destructive warning red); closes dropdown, opens shared
     confirmation. Never ends run on first tap. Confirm: title `Abandon Run`; body
     `Abandon this run? It ends immediately and you will not choose a soulbound item from it.`;
     buttons `Cancel`, `Abandon Run` (red).
  3. `Main Menu` — close dropdown, save, close run popups without clearing pending state
     (shop/event/boost/skill/reward stay in `save.run`), stop running move coroutines, reset
     time scale, call `ShowMenu()` on Main tab. Run stays active/resumable: `Continue Run` restores
     board/HUD; `ShowPending()` reopens the waiting dialog. Never abandons or keeps soulbound.
- Confirm `Abandon Run`: `RunRules.AbandonRun(save)`, save, close confirmation + all run popups,
  stop coroutines, reset dice/log/roll state and time scale, call `ShowMenu()` on Main tab. Works
  from shop modal; bypasses defeat/keep entirely. Reload must not revisit abandoned run or show
  keep UI.

### Settings modal (moved run controls)

- Remove speed text, `-`/`+`, and Auto-roll from always-visible run bottom bar
  (`GameController.BuildScreen`). They live only in Settings; bottom bar keeps Roll and Stats
  (reposition for clean mobile layout).
- Open from dropdown: full-screen dim shade + centered panel ~820×650, title `Settings`, `Close`;
  works over shop modal. Rows:
  - `Game Speed`: `-` / current (`1.0x`–`4.0x`, 0.5 steps) / `+` (`ChangeSpeed`).
  - `Auto-roll`: `ON`/`OFF` toggle (`ToggleAutoRoll`).
- Opening pauses (`Time.timeScale = 0`, including from paused dropdown). Changing speed/auto-roll
  updates stored `MetaData`, saves, refreshes Settings labels without unpausing. Close calls
  `ApplySettings()` restoring `Time.timeScale = save.meta.gameSpeed`.
- `ApplySettings()` no longer depends on always-visible run controls; it updates time scale and
  any open Settings labels. `TickAutoRoll` keeps obeying saved `save.meta.autoRoll` while Settings
  is closed. No new settings behavior; future rows can be added to this modal.

## 1.5.4 Item level model

Interpret `second_feedback.txt` "laptop" as "lap".

### Scaling (decided)

- Every item instance has integer Item Level 1..777. Level 1 = current star-scaled base, no level
  bonus.
- After stars, multiply base stats:
  - HP/ATK/DEF: +2% per level above 1:
    `stat * (100 + (level - 1) * 2) / 100`.
  - Secondary stats: +0.3% per level above 1:
    `value * (1000 + (level - 1) * 3) / 1000`.
  - Missing/0 level → 1; clamp all levels to `1..777`.
- `MaxItemLevel = 777` matches planned max laps. No max-lap/checkpoint system exists yet; keep one
  shared constant for future lap cap reuse.
- Rounding: apply full multiplier to star-scaled base, round final to nearest 0.1,
  away-from-zero midpoint (`Round(..., 1, MidpointRounding.AwayFromZero)`). Zero stays 0; nonzero
  minimum 0.1. Store integer tenths internally for stable display/sums/save-load. Examples: 5%
  secondary at 777 → `16.6%`; 20 attack → `330.4`.
- In-run stat lines show ≤1 decimal, drop trailing `.0` (`+12.3 HP`, `+5.1% Crit`, `+12 ATK`).
  Integer combat endpoints:
  - `Equipment.Wear` applies each equipped item's effective primary HP/ATK/DEF rounded to nearest
    integer to `HeroStats`.
  - `Equipment.Total` sums secondary tenths, rounds final total to nearest integer before existing
    integer caps in `HeroPower`.
  - Item stat blocks retain tenths; combat stays deterministic.
- Separate from Smithing slot levels: larger level values, own +2%/+0.3% growth; never reuse
  Smithing's +10%/+4%. Smithing keeps its rounding after its own bonus, then converts to tenth
  effective display.
- Helpers (in `Equipment` or new `ItemLevels.cs`):
  - `ItemDef AtLevel(ItemDef item, int level)`: scaled `ItemDef`/view recording `level`, tenth
    stats (base `ItemData` ints stay ints); level 1 returns base with no bonus.
  - `ItemDef Effective(ItemDef item, int level, int[] slotLevels)`: `AtLevel` then existing
    `Smithing.InSlot`, keeping tenths. Single pipeline stars → item level → slot smithing
    everywhere.
  - `int WornLevel(RunData run, Slot slot)`; `ItemDef Worn(RunData run, Slot slot)` reads
    `run.gear`, `run.gearLevels`, `run.slotLevels`.
  - `void Wear(RunData run, ItemDef item, int level)`: update `run.gear`/`run.gearLevels` and apply
    primary-stat delta using old/new effective items (existing `Wear` behavior); optional overload.
- Smithing slot upgrades remain separate permanent bonus. No double-counting: `Equipment.Total`,
  `Equipment.Wear`, shop stats, rewards, all UIs use `Effective`/`Worn`, never bare
  `Smithing.InSlot` on run items. Labels: `Lv.N` = item level; `Smithing Lv.N` = slot level.

### Storage + assignment

- `OwnedGear` gains `int level` (default 1). Essence-pulled gear starts at shared run start-lap
  level (currently 1); stash item keeps that level until equipped at run start.
  `Equipment.Find(id)` still parses only `+N` stars; level passed separately.
- `RunData`:
  - `int[] gearLevels = new int[6]` parallel to `gear`.
  - Parallel loot levels (`List<int> lootLevels` or small serializable loot record) + add/remove
    helpers so loot/levels cannot drift. Star Up replacing old item in `loot` removes old entry
    and adds new at `offer.itemLevel` (same level for existing third slot; new roll level for
    duplicate conversion).
  - `int rewardLevel = 1`.
- `ShopOffer` gains `int itemLevel` (+ source level if needed for Star Up). New stock generated on
  `run.lap` gets level `run.lap`; normal purchase equips at `offer.itemLevel`. Existing third-slot
  Star Up uses worn source's current level and preserves it. Stage 2 duplicate-converted Star Up
  uses the new roll's level (`run.lap`) and purchase updates the worn item to `offer.itemLevel`.
  Buying never rerolls level. Prices stay rarity/star based (no level price change).
- New reward/bounty items get level `Math.Max(1, run.lap)` (`run.rewardLevel`); equip uses it; sell
  keeps existing price rule.
- Shared start lap: `RunRules.StartLap(MetaData)` currently returns 1 (placeholder future
  checkpoint selector). Refactor:
  - `Equipment.Apply(MetaData, RunData, int startLap)`
  - `RunRules.NewHero(MetaData, int startLap)`
  - `RunRules.StartRun(SaveData, int seed, int startLap)` (default/overload from helper).
  - `StartRun` stores `run.lap = Math.Max(1, startLap)` and calls `Apply` with it.
  - Every start-equipped item (loadout + carried soulbound) gets level `startLap`; set each
    equipped `OwnedGear.level = startLap` and copy into `run.gearLevels`. Unequipped stash
    untouched.
  - Essence pulls call same `StartLap` helper for new stash level (level 1 now, agrees with future
    checkpoint starts). No checkpoint storage added.
- Soulbound dynamic leveling: carried soulbound level tracks current run lap
  (`Math.Max(1, run.lap)`). Set to `startLap` on Apply; on every lap increment (`FinishLap` after
  `run.lap++`), refresh worn soulbound `run.gearLevels` to new lap and update hero primary stats
  for level delta (same max-HP/current-HP delta rule as equipping; clamp safely). Secondary stats
  update automatically via `Equipment.Total`. Keep soulbound id/stars; change only level/stats.
  Outside active run no level displayed anywhere; next run start resets to that run's start lap.
  Clamp all sources to `MaxItemLevel` (777). No new level-up log; refresh stats/HUD at lap
  transition.
- Display scope, runs only: show `Lv.N` + item-level-scaled stats only in shop cards, purchase
  confirmation, reward popup, run slot details, Stage 4 in-run stats/loadout. Never show item level
  (`Lv.N`, tag, or item-level bonus) in main-menu Equipment, worn-slot popups, stash
  tiles/cards/details, essence pull result, or main-menu Stats preview. Main-menu views show stars
  + Smithing-only effective stats (item level treated as no bonus/level 1 for display);
  `OwnedGear.level` stays internal and never rendered in menu.
- Menu Smithing labels: slot upgrades remain visible/upgradable in main menu, labeled
  `Smithing Lv.N` (never plain `Lv.N`). Rename old main-menu `Item Level: X` overview (sum of slot
  levels) to `Smithing Level: X`. In-run shows item `Lv.N` and, only if relevant, separate
  `Smithing Lv.N`.
- Stage 2/4 integration: Stage 2 shop cards/confirmation (always in-run) show `Lv.N` and use
  `Equipment.Effective` for Buy and Equipped blocks; duplicate-converted Star Up updates item
  level to new roll level (`run.lap`). Stage 4
  run stats/loadout read `run.gearLevels` + `Equipment.Worn` (not
  `Smithing.InSlot(item, run.slotLevels)`) and show in-run item levels. Main-menu
  equipment/stash/pull never show levels; pass level 1/no bonus to previews. `StatSheet` /
  `HeroPower` still read `Equipment.Total` (includes item levels during runs).
- Save compatibility: normalize via shared prepare on load/start:
  - missing `OwnedGear.level` → 1.
  - missing/mismatched `run.gearLevels` → worn soulbound slot `Math.Max(1, run.lap)`, other worn
    slots 1 (old runs began at lap 1).
  - missing `ShopOffer.itemLevel` → `run.lap` for normal/duplicate offers; worn source level for
    existing third-slot upgrade.
  - missing loot levels → `run.lap`; missing `rewardLevel` → `run.lap`.
  - Clamp every level to `1..777`. Old saves load without errors and retain all existing fields.

## 1.5.5 Files

`GameData.cs`, `RunRules.cs`, `Equipment.cs`, `Smithing.cs` (carry item level through `InSlot`;
relabel slot upgrades), `GearPulls.cs`, `Shop.cs`, `ShopPopup.cs`, `EquipmentScreen.cs`,
`ItemViews.cs`, `ItemIcons.cs`, `EventPopups.cs`, `ChanceEvents.cs` (reward level),
`GameController.cs`; optional new `ConfirmPopup.cs`,
`HamburgerMenu.cs`, `SettingsPopup.cs`, `ItemLevels.cs`; docs `design.md`, `items.md`.
No new image assets (hamburger bars can be UI boxes). Stage 3 owns `HealthBar.cs` shield HUD and
the centered/reserved-lane top-bar geometry.

## 1.5.6 Verification (mobile-first)

- Main menu active run: `Continue Run` + `New Run` fit safe area across A; large tap targets.
- New Run confirm: repeated cancel does nothing; confirm clears old run (incl pending
  shop/event/reward/boost after reload), starts fresh lap-1 run, no keep/soulbound screen;
  preserves permanent meta essence/gear/soulbound/upgrades/settings.
- Top bar/menu: HP centered with reserved shield lane, XP below aligned to HP left edge;
  hamburger top-right with clear gap and large touch target across A; HUD no overlap; hidden
  outside active runs; tappable over
  shop modal; opens right-aligned dropdown that pauses time and blocks auto-roll.
- Dropdown/settings: outside tap closes unchanged; run bar has no speed/auto-roll controls;
  `Settings` opens paused panel; `-`/`+` changes speed 1.0x–4.0x, Auto-roll toggles ON/OFF;
  persists save/reload, updates labels, stays paused until Close; closing resumes at chosen speed
  and auto-roll obeys saved setting. `Abandon Run` row red, opens confirm; cancel resumes original
  speed/auto-roll. Confirm from run or shop stops animations/coroutines, clears popups, shows main
  menu, no keep screen; relaunch no active run. `Main Menu` preserves active run + pending
  shop/event/boost/skill/reward; `Continue Run` reopens pending dialog. Repeat at 1x–4x and during
  move animation.
- Level scaling: level 1 = current stats; level N uses +2% HP/ATK/DEF and +0.3% other stats per
  level above 1; rounds to nearest 0.1 away from zero; shows one decimal where fractional; level
  777 max, higher requested/loaded clamps to 777; existing third-slot Star Up preserves worn level;
  duplicate-converted Star Up updates item level to new roll level (`run.lap`); shop
  stock/bounty/reward display/apply acquired level; prices unchanged; integer hero/combat
  endpoints match documented rounding.
- Starting equipment + pulls: `StartRun(..., startLap)` at 1 and simulated later lap (e.g. 78)
  gives every equipped loadout item + carried soulbound that exact level; unequipped stash keeps
  stored level internally; new essence pull uses shared start-lap helper (currently 1; matches
  `StartRun` if helper changes).
- Soulbound: starts at start lap; increases every lap transition; hero HP/ATK/DEF and secondary
  stats update immediately; current HP never <1/invalid; save/reload mid-run restores level/stats.
- Display scope: run shop cards/confirmation, reward popup, run slot details, Stage 4 frame show
  `Lv.N` + tenth-precision effective stats; main-menu Equipment/stash/pull result/Stats preview
  show no item-level tag or bonus; only Smithing levels as `Smithing Lv.N`; old saves normalize
  fields with no menu level leaks.
