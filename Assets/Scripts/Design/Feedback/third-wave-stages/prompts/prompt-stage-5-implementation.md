# Stage 5 Implementation: Perk System & Milestone Unlocks

Implement these changes on the existing Unity C# turn-based roguelite. This stage adds a persistent perk system with four opt-in automation perks (Auto-roll, Auto-skill-select, Auto-shop, Auto-events), lap-milestone unlocks, and the configuration UI.

Read the existing files before changing anything. Match existing patterns: rules in `RogueBoard` static partial classes with no `UnityEngine` dependency, runtime UI through `UIFactory`, scrollable overlays like `SkillTreeScreen`/`StatsScreen`, shared shade/confirm helpers, `SaveSystem.Save` after state mutations, and cleanup in `RunMenu.CloseRunScreen`.

Current state to be aware of:
- Stage 1–3 are implemented (`SkillTreeScreen`, Stage 3.2 item comparison rewards, Stage 3.4 level-up celebration).
- Stage 4 (new classes Duelist/Sword Charmer) is **not** implemented; do not assume new classes exist. Keep perk/skill/shop code data-driven for future classes.
- Stage 10 (77-lap checkpoints) is **not** implemented; use existing `MetaData.bestLap` for perk milestones, independent of future checkpoint storage.
- Existing `MetaData.autoRoll` / `TickAutoRoll` is **turn/dice** auto-roll, not level-up skill rolling. Stage 5.1 gates that existing feature; do not invent a new level-up roll/reroll mechanic.
- No new art assets are required. Use procedural `UIFactory` boxes/labels/buttons and existing text patterns.

## Key Files

| Purpose | Path |
|---|---|
| Saved data (`MetaData`, `RunData`), serialization | `Assets/Scripts/RogueBoard/GameData.cs` |
| Save/load | `Assets/Scripts/RogueBoard/SaveSystem.cs` |
| Turn/lap flow, `Advance`, `FinishLap`, `OfferSkills`, `ChooseSkill`, `ChooseLapUpgrade`, `TakeBossSkill` | `Assets/Scripts/RogueBoard/RunRules.cs` |
| Chance events, `Waiting`, `AnswerEvent` | `Assets/Scripts/RogueBoard/ChanceEvents.cs` |
| Skill definitions, offers, `Learn`, `MaxLevel`, `OrderByTier`, `IsOfferEligible` | `Assets/Scripts/RogueBoard/Skills.cs` |
| Shop stock/pricing/purchase rules | `Assets/Scripts/RogueBoard/Shop.cs` |
| Shop popup / item comparison | `Assets/Scripts/RogueBoard/ShopPopup.cs`, `ItemComparePopup.cs` |
| Event/boss/reward popups, `ShowPending` | `Assets/Scripts/RogueBoard/EventPopups.cs` |
| Main controller: `TickAutoRoll`, `ShowSkillPopup`, `ChooseSkill`, `ShowShop`, `LeaveShop`, `ShowPending`, `ShowMenu`, `BuildTabs`, startup | `Assets/Scripts/RogueBoard/GameController.cs` |
| Run dropdown, Settings, `Paused`/`Frozen`, `CloseRunScreen`, cleanup | `Assets/Scripts/RogueBoard/RunMenu.cs` |
| Combat log rendering (`logEntries`, `RenderLog`, `LogLine`) | `Assets/Scripts/RogueBoard/CombatLog.cs` |
| Item stats/effective gear/loot | `Assets/Scripts/RogueBoard/Equipment.cs`, `ItemLevels.cs`, `ItemData.cs` |
| UI helpers / existing scrollable screen patterns | `Assets/Scripts/RogueBoard/UIFactory.cs`, `SkillTreeScreen.cs`, `StatsScreen.cs`, `ConfirmPopup.cs` |

New files are allowed, e.g. `Assets/Scripts/RogueBoard/PerkSystem.cs` (pure data/rules, no `UnityEngine`) and `Assets/Scripts/RogueBoard/PerksScreen.cs` (UI). Auto-shop purchase logic can live in `Shop.cs` or `PerkSystem.cs` as long as it stays pure/deterministic where it mutates saves.

## Resolved Decisions

- **5.1 Auto-roll:** Gate the existing turn/dice auto-roll behind the Lap-77 perk. There is no new level-up skill-roll step; `RunRules.OfferSkills` already rolls offers automatically. Existing `MetaData.autoRoll` remains the stored preference for the turn auto-roll, but it has no effect while locked.
- **Milestone thresholds (completed laps, derived from `MetaData.bestLap`):**
  - Auto-roll: `bestLap >= 77`
  - Auto-skill-select: `bestLap >= 154`
  - Auto-shop: `bestLap >= 231`
  - Auto-events: `bestLap >= 308`
  - "Completed lap 77" means `MetaData.bestLap` has reached 77 via the existing completion point in `RunRules.Advance` (boss victory first on boss laps). Perks are available from the next lap/run after completion.
  - Do **not** add an explicit unlocked-perk save list. Derive unlock state from `bestLap`; existing saves with high `bestLap` unlock retroactively.
- **Persistence:** All perk enabled toggles and configuration are global, stored in `MetaData` (persist across runs/reboots, like existing `autoRoll`). Every perk's effective enabled state requires `unlocked && toggle == true`. Newly unlocked perks default **OFF** (do not auto-enable on reaching a milestone). Existing saves must remain loadable; missing fields normalize to defaults.
- **5.2 Auto-skill-select:** Player-configured **skill priority list**, not an automatic scoring heuristic.
  - List capacity: **3 slots at unlock (`bestLap >= 154`), then +2 slots for every additional 77 completed laps**: `slots = 3 + 2 * (bestLap / 77 - 1)` using integer division for `bestLap >= 154` (at 154 = 3; 231 = 5; 308 = 7; … 770+ = 21). Before 154, no slots/perk locked.
  - Only skills that have reached `MaxLevel` in **any** run (stored in a new `MetaData` mastered-skills list) may be added to the list. Record mastery immediately when a skill reaches `MaxLevel` via level-up, lap upgrade, or boss skill pick. Existing saves have no per-skill history; do **not** invent retroactive mastery backfill.
  - Priority list order matters. When auto-selecting, pick the highest-priority listed skill among eligible offered skills (offers can be new or upgrades). If no offered/eligible skill is listed, fall back to the normal manual picker.
  - Scope: **level-up skill pickers only**, including the initial new-run picker (`ShowSkillPopup`). Auto-pick immediately and skip the skill popup; write the chosen skill to the combat log. Lap reward "Upgrade a skill" menu and boss reward skill/gear choices stay manual. Do not auto-decide lap stat-vs-upgrade or boss skill-vs-gear.
  - Preserve Stage 3.4 celebration rules: a real level-up still plays the celebration once before any first level-up skill selection; auto-picked level-ups must not skip/break the celebration. Initial new-run picker still has no celebration.
- **5.3 Auto-shop:** Implement the full feedback filterable auto-shop with gradual feature tiers:
  - Tier 1 at `bestLap >= 231` (Auto-shop unlock): enable auto-shop, **1** priority stat slot, minimum-rarity filter.
  - Tier 2 at `bestLap >= 308`: **2nd** priority stat slot.
  - Tier 3 at `bestLap >= 385`: affinity filter (Any / Class-affinity gear / Generic gear), **Only upgrades** toggle, **Only Star Ups / same gear** toggle.
  - Tier 4 at `bestLap >= 462`: **auto-buy potion** toggle (only when not full HP), **auto-buy training** toggle (buy until out of stock or out of gold).
  - Spending/scope: no gold reserve/budget cap; include black markets; purchase order **gear offers in index order → training → potion**; log every purchase. When enabled and a shop visit opens, resolve purchases and **immediately leave the shop** through the normal leave-shop flow (do not show the shop popup); the combat log is the review.
- **5.4 Auto-events:** Safe deterministic defaults, no per-event config UI:
  - Loaded Dice: pick the highest offered roll value in `run.diceOptions` (decline if none).
  - Blood Altar: accept only if HP after paying `RunRules.AltarCost(run)` stays **above 50% of max HP**; otherwise decline.
  - Gambler: decline.
  - Cursed Idol: decline.
  - Bounty: decline.
  - Unknown/unrecognized pending event: decline safely.
  - Resolve immediately without showing the event popup; include normal event result log lines.
- **Perk UI:** A dedicated **Perks** panel reachable from both the main/pre-run menu and the in-run menu dropdown. Show locked/unlocked status, lap requirements/progress, descriptions, and ON/OFF toggles. Move the old Auto-roll control out of Settings into Perks (remove the Auto-roll row from Settings). Perk/config changes save immediately.
- **Unlock/UI semantics:** Locked perks/controls show their lap requirement or progress. Enabled toggles persist globally. Perk overlays pause gameplay like Settings/Skill Tree and clean up on Main Menu/CloseRunScreen.

---

## Perk Infrastructure (`PerkSystem.cs`, `GameData.cs`, `GameController.cs`)

### Perk definitions and helpers

Add `PerkSystem` (pure static C# in namespace `RogueBoard`, no `UnityEngine`) with constant IDs/definitions for the four perks:
- IDs: `auto_roll`, `auto_skill_select`, `auto_shop`, `auto_events`.
- Each def: id, display name, description, unlock lap (`77/154/231/308`).
- Helpers such as `All`, `Find(id)`, `IsUnlocked(MetaData meta, string id)` (`meta != null && meta.bestLap >= def.unlockLap`), `IsEnabled(MetaData meta, string id)` (`IsUnlocked && stored preference true`), `SetEnabled(MetaData meta, string id, bool on)` (only when unlocked), plus constants for laps/feature tiers.
- `PrioritySlots(MetaData meta)` and `AutoShopTier(MetaData meta)` / feature-availability helpers.
- Auto-event choice helper (pure, returning accept/value) and auto-shop filter/eligibility helpers as needed.
- Normalization helper `PerkSystem.Prepare(MetaData meta)` called once on startup alongside `Equipment.Prepare(save.meta)` in `GameController.Start` (before the initial `SaveSystem.Save(save)`): initialize null lists, drop invalid/duplicate skill ids, clamp filter values, keep priority list entries valid and within mastered/current class rules, and ensure locked/legacy preferences do not accidentally auto-enable. Preserve save compatibility: adding public fields to `MetaData` must not break old JSON saves.

### New `MetaData` fields (in `GameData.cs`)

Keep existing fields unchanged (especially `autoRoll`, `bestLap`). Add public serializable fields with sensible defaults:
- `bool autoSkillSelect;`, `bool autoShop;`, `bool autoEvents;` (global toggles; `autoRoll` remains existing turn auto-roll toggle, gated by unlock).
- `List<string> maxedSkills = new List<string>();` — every skill id that has reached MaxLevel in any run.
- `List<string> skillPriority = new List<string>();` — ordered priority skill ids (per-class capacity enforced in helpers/UI; filter/ignore other-class ids when using).
- Auto-shop config, e.g.:
  - `List<int> autoShopStats = new List<int>();` (ordered selected priority stats, max length by tier; define a `ShopStat` enum/helper covering HP, Attack, Defense and the existing secondary `Stat` values).
  - `int autoShopRarity = 0;` (minimum rarity: 0 Common … 4 Legendary; default no restriction).
  - `int autoShopAffinity = 0;` (0 Any, 1 Class affinity only, 2 Generic only).
  - `bool autoShopOnlyUpgrades;`, `bool autoShopOnlyStarUps;`
  - `bool autoShopPotion;`, `bool autoShopTraining;`
Use names that match existing style; document any helper mapping in `PerkSystem`/`Shop`. No explicit perk-unlock list. No new saved `RunData` fields are required (prefer idempotent auto-resolution; if you add an ephemeral/UI flag keep it out of save schema unless truly needed).

---

## 5.1 Auto-roll Perk

### Requirements

- Add `PerkSystem.IsEnabled(save.meta, "auto_roll")` gating to `GameController.TickAutoRoll` instead of just `save.meta.autoRoll`. Keep existing 0.8s game-time delay, `menu == null && tooltip == null && !Frozen`, roll-button active/interactable, and pause/menu behavior.
- Existing `MetaData.autoRoll` remains the toggle value; toggling via Perks updates/saves it. While the perk is locked, auto-roll must never run and the UI shows locked/disabled (do not allow toggling). If an existing save has legacy `autoRoll = true` but `bestLap < 77`, normalize/ignore it so unlocking does not unexpectedly auto-enable; a newly unlocked Auto-roll starts OFF.
- Remove the Auto-roll row/toggle from the Settings popup (`RunMenu.OpenSettings`/`ApplySettings`/`ToggleAutoRoll` cleanup as appropriate). Keep `Settings` focused on Game Speed/Close; remove now-unused `autoButton` references without breaking UI layout or baked-scene cleanup (`ApplyRunLayout` old controls cleanup).
- No new level-up skill-rolling or reroll mechanic.

---

## 5.2 Auto-skill-select Perk

### Data and rules

- Add a pure helper to choose from pending level-up offers:
  - Only consider offers in `run.skillOffers` that are currently eligible (`Skills.IsOfferEligible(run, id)` / `PrepareSkillOffers` already prunes).
  - Walk `meta.skillPriority` in order (filtering/ignoring invalid or other-class ids); pick the first id present in the eligible current offers.
  - Respect slot capacity/limits in the configuration UI; `skillPriority` should only contain ids in `maxedSkills` for the active/current class.
  - Return chosen id or null/empty; when null, fall back to manual popup.
- Mastery recording: centralize learning where needed (e.g. a `RunRules` helper used by `ChooseSkill`, `ChooseLapUpgrade`, `TakeBossSkill`) so when `Skills.Learn` raises a skill to `MaxLevel`, the save's `MetaData.maxedSkills` gains that id (dedupe). It must be saved on the same save flow as the skill change. Existing saves start with an empty list; do not backfill from current run/gear.
- Priority slots formula: `PerkSystem.PrioritySlots(meta)` = 3 at `bestLap >= 154`, plus 2 per additional completed 77 laps (`3 + 2 * (bestLap / 77 - 1)` using integer division; e.g. 154→3, 231→5, 308→7, 385→9, … 770+→21). No slots before 154.
- Config normalization: if bestLap is non-multiple (e.g. 155, 250, 769), floor-division semantics apply; UI displays current slots and next unlock (+2 at next multiple of 77).

### Flow / UI integration

- Trigger in `ShowSkillPopup` **after** the existing Stage 3.4 celebration gate:
  1. If `levelCelebrationPending && !celebrationRunning`, keep current behavior: consume flag, hide roll button, start `CelebrateLevelUp`, return. `CelebrateLevelUp` then calls `ShowSkillPopup` again.
  2. Before building the skill popup, if auto-skill-select is unlocked+enabled and the pure picker returns a listed eligible skill:
     - Apply the choice through the normal rules (`RunRules.ChooseSkill(save, id)`), save, update log/refresh HUD, then call `ShowPending()` to continue (next pending level/offer/reward/roll).
     - Do not show the skill selection popup. Ensure GameController handles a null `skillPopup` safely when refreshing/closing.
     - Add a combat-log line for the auto-picked skill (e.g. using a new `CombatLog` helper that appends to `logEntries`/`RenderLog`, capped at 300). Keep rich/system color readable.
  3. If no listed skill matches (or perk disabled/locked), build the existing manual skill popup unchanged.
- This applies to the initial new-run picker (`StartRun` sets `levelsPending = 1` and offers; `ShowRun` → `ShowPending` → `ShowSkillPopup`) when unlocked/enabled. There is no celebration for the first-run picker.
- Level-up flow interactions:
  - Multi-level batch/consecutive pending picks: celebration plays once before the first level-up popup as Stage 3.4 requires; auto-selection happens after that celebration, and does not replay celebration between consecutive auto picks.
  - Boss XP level-up: ShowPending priority still resolves boss reward/boost etc. before level-up; auto-selection happens when the level-up picker would open (not inside `GainXp`/`OfferSkills`), so boss offers/order semantics remain unchanged.
  - Reload/Continue with pending `skillOffers` and perk enabled: on `ShowPending`/`ShowSkillPopup`, auto-pick using saved offers if priority matches; if disabled/locked, manual popup as before.
  - If all skills mastered / no offers, do nothing.
- Do **not** apply auto-select to `ShowUpgradeMenu` (lap reward skill upgrade) or `ShowBossRewardPopup`/`ShowBossSkillPopup`; leave those manual and preserve their existing behavior.
- Priority list UI: in the Perks panel (or a sub-panel opened from it), show ordered priority slots for the active class. Only skills in `maxedSkills` of the current class are offerable. Allow assigning/replacing/removing and reordering (order matters), with clear empty-slot and locked-slot states. Show locked capacity/next slot unlock lap. Scrollable/large-touch-target/safe-area compliant; persist changes to `MetaData` immediately.

---

## 5.3 Auto-shop Perk

### Feature tiers and configuration

Implement tier gates from `bestLap` (monotonic; `PerkSystem.AutoShopTier`):
- `< 231`: locked (no tier).
- Tier 1 `>= 231`: auto-shop toggle; 1 priority-stat selector slot; minimum-rarity selector.
- Tier 2 `>= 308`: second priority-stat selector slot (allow up to 2 selected priority stats).
- Tier 3 `>= 385`: affinity filter (Any / Class affinity only / Generic only); "Only upgrades" toggle; "Only Star Up / same gear" toggle.
- Tier 4 `>= 462`: auto-buy potion toggle; auto-buy training toggle.
Locked controls appear in the config UI disabled/greyed with their lap requirement; changing settings saves immediately. All settings in `MetaData` per above.

Priority stats include primary HP/Attack/Defense and secondary `Stat` values (use `LeveledItem` values in tenths for exact comparisons; `Equipment.Effective(item, offer.itemLevel, run.slotLevels)` vs `Equipment.Worn(run, item.slot)`). Define clear helpers and display names. If no priority stat is selected, do not auto-buy gear (potion/training toggles at Tier 4 may still act if enabled). Priority stat order matters for evaluation.

### Filter/evaluation rules

Add a pure auto-shop evaluator/purchaser (in `Shop.cs` or `PerkSystem.cs`) that, when unlocked + enabled and a shop visit is pending:
1. **Gear:** iterate `run.shopOffers` in index order. Skip null/item-missing/sold/stale offers, items not usable, or unaffordable (`!Shop.CanBuy(save, index)` / price/gold checks). Apply:
   - Minimum rarity: item rarity index >= `autoShopRarity`.
   - Affinity (Tier 3 only): if `autoShopAffinity == 1`, require `item.affinity == Classes.OrDefault(run.classId).affinity`; if `2`, require `Affinity.None`; `0` allows any usable item.
   - Only Star Ups (Tier 3, when on): require `!string.IsNullOrEmpty(offer.upgradeFrom)` (Star Up/same-gear upgrade offers; `Shop.Open` creates these via `upgradeFrom`). 
   - Only upgrades (Tier 3, when on): require candidate effective stats not worse than worn item in primary stats (health/attack/defense) and improving where applicable; Star Ups should qualify naturally.
   - Priority stat improvement: compare `Effective(item, offer.itemLevel, run.slotLevels)` against `Equipment.Worn(run, item.slot)` for selected priority stats. Use ordered priority: find the first selected stat that differs; require candidate value strictly greater than worn (missing worn = 0). If all selected stats equal, not an improvement. A Star Up that improves selected/primary stats should pass. No purchase if no selected priority stats.
   - When eligible, call `Shop.Buy(save, index)` (preserves normal wear/loot/Star Up `upgradeFrom` handling/remove loot/pricing), and append a log line like `Auto-shop: bought {item.Title} for {offer.price} gold.`
2. **Training (Tier 4 + toggle):** while `run.shopBoosts < Shop.MaxBoosts` and affordable (`run.gold >= Shop.BoostPrice(run)`), call `Shop.BuyBoost(run)`; log label/price/purchase. Black market sets `shopBoosts = MaxBoosts`, so naturally skipped.
3. **Potion (Tier 4 + toggle):** if `!run.potionSold`, `run.hero.hp < run.hero.maxHp`, and `Shop.CanBuyPotion(run)`, capture cost, call `Shop.BuyPotion(run)`, log cost/heal. Black market sets `potionSold = true`, so naturally skipped.
4. **No reserve:** buy every eligible purchase until out of gold/stock. Include black markets (same rules; black-market prices/markup apply).

### Resolution/leave flow and logging

- In `ShowPending` / shop-open path: when `run.shopPending` and auto-shop is unlocked+enabled, run the pure auto-shop purchases **before** showing `ShopPopup.Build`, append purchase log lines to the combat log (use a new `CombatLog` helper; do not lose existing entries), save, then immediately perform the normal leave-shop flow (similar to `GameController.LeaveShop` → `RunRules.LeaveShop(save)` → save → `PlayMove(result)` for remaining `stepsLeft`) without opening the shop popup. Handle `stepsLeft == 0` (ends turn, stays on shop tile) and `stepsLeft > 0` (continue movement/battle/event as normal).
- Make `LeaveShop`/cleanup null-safe if `shopPopup` was never built; close any stale shop popup handling consistently. Do not trigger duplicate buys on redraw/reload: state mutations (sold offers, upgraded gear/loot, `potionSold`, `shopBoosts`, gold) make repeated passes idempotent; save before leaving so reload resumes correctly. Disabled/locked auto-shop leaves existing shop popup/behavior completely unchanged.
- Normal shop RNG, stock generation, prices, discounts, stale rules, and `Shop.Buy` behavior must remain unchanged; auto-shop is only a consumer of existing shop rules.
- The combat log purchase lines + normal leave line are the player's post-shop review (no shop popup/confirmation in auto mode). Keep lines concise and readable; ensure `RefreshHud`/board shows updated gold/stats after resolution.

---

## 5.4 Auto-events Perk

### Rules

Add a pure decision helper for `RunRules.AnswerEvent` choices:
- `LoadedDice`: choose the largest value in `run.diceOptions` (options are sorted ascending); if empty, decline (`accept=false, value=0`).
- `BloodAltar`: compute `cost = RunRules.AltarCost(run)`; accept only if `run.hero.hp - cost > run.hero.maxHp / 2` (stays above 50% max HP; use consistent integer arithmetic), else decline.
- `Gambler`: decline.
- `CursedIdol`: decline.
- `Bounty`: decline.
- Unknown/other: decline.

Do not change `RunRules.AnswerEvent` mechanics/RNG/outcomes; the helper only picks `accept`/`value`. Preserve `Waiting` and existing event popup behavior when perk is locked/disabled. Instant chance events/black-market rolls are not prompts and remain unchanged.

### Flow / UI integration

- In `ShowPending`, when `run.active && !string.IsNullOrEmpty(run.pendingEvent)` and auto-events is unlocked+enabled, resolve automatically instead of calling `ShowEventPopup`:
  - Compute decision, call `RunRules.AnswerEvent(save, accept, value)`, save, then play the resulting `TurnResult` through the normal `PlayMove` path so event result log lines/HUD/combat animation appear.
  - Reuse/refactor `EventPopups.Answer` so auto path performs the same cleanup as manual answer: destroy/hide popup if any, `HideDestinationHighlights`, `SetBoardCenterVisible(true)`, `RefreshRollCaption()` (important for Loaded Dice `nextRoll` caption), roll button handling, `StartCoroutine(PlayMove(result))`.
  - Do not show the event popup for auto-resolved events. If the event leads to defeat/reward item/etc., existing `ShowPending` priority handles next state.
  - Reload/Continue with a saved `pendingEvent` and perk enabled resolves once; if disabled/locked, manual event popup appears unchanged.
- No auto-event config UI; safe defaults are fixed. Perk description should explain the behavior.

---

## 5.5 Milestone Unlocks & Perks UI

### Unlock table / helpers

Single source of truth in `PerkSystem`:
- Auto-roll: `bestLap >= 77`.
- Auto-skill-select: `bestLap >= 154`; priority slots = `3 + 2 * (bestLap / 77 - 1)` (integer division) for `bestLap >= 154`.
- Auto-shop: `bestLap >= 231`; tiers: >=231 Tier 1, >=308 Tier 2, >=385 Tier 3, >=462 Tier 4.
- Auto-events: `bestLap >= 308`.
Unlock state is derived only from `MetaData.bestLap`; do not add an unlock list. Existing saves with a high `bestLap` immediately show unlocked perks; new unlocks start OFF.

### Dedicated Perks panel

Add a `PerksScreen` UI (new file, following `SkillTreeScreen` scroll/panel conventions) with:
- List of the four perks: name, description, status/unlock requirement (`Locked — Complete Lap N`, optionally progress `Lap X / N`), and ON/OFF toggle button. Unlocked toggles show ON/OFF and persist immediately (save + return/refresh). Locked toggles are disabled/greyed and cannot be changed.
- Auto-skill-select config section (when unlocked, or locked preview showing requirement): priority slots capacity readout (`3 slots at Lap 154`, `+2 every 77 laps` / next lap), ordered list of selected skills with add/replace/remove/reorder controls, only eligible mastered current-class skills selectable. Show a hint if no skills mastered yet.
- Auto-shop config section (when unlocked, or locked preview): tier-gated controls as specified above (priority stat selectors, minimum rarity, affinity mode, only upgrades, only Star Ups, potion, training), with locked feature controls greyed with their required lap. Changes save immediately. Show current tier/next tier hint.
- Scrollable (`ScrollRect` + `RectMask2D`, content `VerticalLayoutGroup`/`ContentSizeFitter` or equivalent) so long content fits portrait 16:9–21:9 safe areas with large touch targets; Back/Close control.
- Reachable from:
  1. **Main/pre-run menu:** add a dedicated Perks entry (`MenuTab.Perks` or a visible `PERKS` tab/button) in `GameController.ShowMenu`/`BuildTabs`. If adding a 5th tab, adjust tab widths/positions so all fit the 1080 reference width/safe areas; keep existing tabs working. Build the Perks content in the menu panel and refresh/save on changes.
  2. **In-run menu dropdown:** add a `Perks` row in `RunMenu.OpenDropdown` (adjust dropdown panel height for the extra row, keep rows within safe areas), opening the panel over the run screen. Add a tracked `perksPopup` field; include it in `Paused`/`Frozen` (so time stops/auto-roll pauses), call `ApplySettings` when opening/closing/refreshing, and destroy/null it in `CloseRunScreen` cleanup alongside other popups. Ensure `Main Menu`/`Abandon Run`/`CloseRunScreen` cleanly close it.
- Remove the old Auto-roll row from Settings (`RunMenu.OpenSettings`); Settings remains Game Speed + Close (adjust panel height/layout) and must not throw if old references/baked objects exist.

---

## Order

1. **Infrastructure:** `MetaData` fields, `PerkSystem` defs/helpers/normalization, startup `Prepare`, per-panel/perk UI skeleton wired into main menu + run dropdown cleanup/pause.
2. **5.1 Auto-roll:** gate `TickAutoRoll`, move toggle to Perks, remove Settings auto-roll row; verify legacy save handling.
3. **5.2 Auto-skill-select:** mastery tracking, priority slot formula/config UI, alternate `ShowSkillPopup` auto-pick flow with celebration/reload/multi-level handling.
4. **5.3 Auto-shop:** pure filter/purchase logic + tier gating, auto-resolve/leave flow, logging, config UI.
5. **5.4 Auto-events:** pure safe-decision helper, `ShowPending` auto-answer/refactor `Answer`, verify result animation/caption/reload.
6. **Polish/verification:** locked-state UI/progress text, safe areas/scrolling, regression pass.

## Verification Checklist

- **Perk infrastructure:** Old saves load with missing new fields normalized (lists non-null, invalid ids dropped, values clamped); save/reload preserves toggles/config/mastery; no explicit unlock list; unlock state derived from `bestLap`. Fresh save at `bestLap < 77`: all four locked; reaching `bestLap = 77/154/231/308` unlocks Auto-roll/Auto-skill-select/Auto-shop/Auto-events respectively; old save with `bestLap = 400` unlocks all retroactively. Boss lap unlock only after boss victory; defeat before completion never raises `bestLap`/unlocks. Newly unlocked perks default OFF; locked toggles cannot be enabled.
- **5.1:** Locked Auto-roll never runs `TickAutoRoll` (even with legacy `autoRoll = true`); unlocked toggle starts OFF, persists, and auto-rolls turns with existing delay/pause/menu/tooltip/roll-button/frozen behavior; Settings has no Auto-roll row; no new level-up roll behavior; pause/dropdown/Perks popup stops auto-roll.
- **5.2:** Priority slots: 0 before 154; 3 at 154; 5 at 231; 7 at 308; 9 at 385; 21 at 770; non-multiples (155, 250, 769) floor correctly. Only mastered skills (MaxLevel reached via level-up, lap upgrade, or boss skill) can be added; no retroactive backfill from old saves; changes save/reload. Auto-pick chooses highest-priority eligible offered skill (new or upgrade), skips popup, logs choice, updates HUD/save, and continues pending flow (`ShowPending`). Fallback manual popup when no listed skill offered; disabled/locked uses existing picker unchanged. Applies to initial new-run picker + level-up pickers; does not touch lap upgrade menu or boss reward/skill popups. Stage 3.4 celebration still plays once before first real level-up pick, never for initial picker, never between consecutive auto/manual picks; multi-level and reload pending offers behave consistently; if auto-pick leads to no more level picks, roll button returns enabled as normal.
- **5.3:** Feature tiers lock/unlock controls at 231/308/385/462 with visible lap requirements; settings persist. When enabled+unlocked, normal shop and black market auto-buy matching gear in offer index order, then training while affordable (max 2), then potion if not full HP/not sold, then leave immediately without opening shop popup (both `stepsLeft = 0` and `stepsLeft > 0` work; remaining movement/battle continues). Purchase log lines appear and HUD/board refresh; no double purchases or gold/stat corruption on reload/re-entry. Filters verified individually: rarity minimum, affinity Any/Class/Generic, only upgrades, only Star Ups, ordered primary+secondary priority stats, no priority stats → no gear purchase. Star Up purchases preserve `upgradeFrom`/remove-loot/wear rules; potion/training skip black market due to its existing flags; no changes to shop stock/prices/discounts/RNG. Disabled/locked leaves shop popup/behavior unchanged and null-safe LeaveShop/cleanup works.
- **5.4:** Enabled auto-events resolves `LoadedDice` (highest option), `BloodAltar` (only when post-cost HP > 50% max HP), and declines `Gambler`, `CursedIdol`, `Bounty`, unknown events, without showing popup; `AnswerEvent` RNG/outcomes unchanged; resulting TurnResult plays through normal log/HUD; Loaded Dice updates roll caption (`ROLL (N)`) and highlights cleanup; pending event saves/clears correctly and reload resolves once if enabled or shows popup if disabled/locked; no auto-handling of instant chance effects/black market/ambush prompts.
- **UI/cleanup:** Perks panel opens from main menu entry and in-run dropdown; locked/unlocked status, lap requirements/progress, descriptions, ON/OFF toggles, priority-list and auto-shop config all usable and save immediately; scrollable content fits 16:9–21:9 portrait safe areas with tappable controls. Perks overlay pauses/Freezes gameplay and timeScale via `Paused`/`ApplySettings`; `CloseRunScreen`/Main Menu/Abandon cleanly destroy all perk/shop/skill/event popups and stop coroutines; no missing-reference/leaked popup errors; Unity compiles with no new errors or warnings.
- **Regression:** Existing formulas, enemy/item/skill numbers, offer RNG/deterministic seeds, save schema compatibility, Stage 1–3 UI/behaviors, shop modal/rewards, skill tree, celebration, and Settings speed controls remain intact; no new art assets required; rules code stays free of `UnityEngine`.
