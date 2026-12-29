# Second Feedback — Detailed Stage Plan (draft, pending approval)

Companion to `second-feedback-plan.md`. This turns the remaining `second_feedback.txt` items into
concrete design decisions, file/API shapes, UI, edge cases, and verification checks. It is still a
plan; no code or assets are changed by this file. Finalized stages live in their own files under
`stages/` after approval, matching the first-feedback workflow.

Source items and coverage:

1. Item levels statically assigned at acquisition lap + soulbound dynamic leveling — already
   covered by approved Stage 1.5; skipped here (no duplicate work).
2. Summoner class (totems, minions, Intellect) — Stage 11.
3. Class-specific skill choice after bosses or random Epic+ gear — Stage 9
   (approved; extracted to `stages/stage-9-boss-reward-choice.md`).
4. Permanent checkpoint every 77 laps as a future run start point — Stage 10.
5. Surrender/forfeit on a run + main-menu New Run overwriting without soulbound selection —
   already covered by approved Stage 1.5; skipped here (no duplicate work).
6. Shield takes 75% of damage dealt to the player, 25% still hits health — Stage 8
   (approved; extracted to `stages/stage-8-shield-rework.md`).

**Default conventions:** existing locked defaults 1–26 from `feedback-plan-detailed.md` remain in
force. UI labels use Title Case per locked default 9; mobile layouts must fit the safe area on
16:9, 18:9, 19.5:9, 20:9 and 21:9 with notches/rounded corners.

---

## Stage 10 — 77-lap checkpoints and start-point selection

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

### 10.2 Start-point chooser UI and RunMenu flow

- Main menu Main tab: unchanged primary `Continue Run` / `Start Run`; active run also shows
  `New Run` warning button. Extend `RunMenu`/`GameController`:
  - **Inactive `Start Run`:** if `UnlockedStartLaps(meta).Count == 1`, start directly at lap 1
    (current behavior). Otherwise open a `StartPointPopup` (new helper/class, built from
    `UIFactory`, no new art):
    - title `START RUN`; body `Choose a starting lap`;
    - scrollable list of large rows: `Lap 1` + one row per checkpoint, e.g.
      `Lap 78` / secondary `77 laps cleared`, `Lap 155` / `154 laps cleared`, ...; selected row
      highlighted; default selection = highest unlocked start lap (Lap 1 always one tap away);
    - primary `Start Run` (starts selected lap); `Cancel`/outside closes unchanged.
  - **Active `New Run`:** if no checkpoints, keep existing `AskNewRun` confirm -> abandon + start
    lap 1. If checkpoints exist, open the same `StartPointPopup` titled `NEW RUN` with warning text
    `Starting a new run ends your current run immediately. You will not choose a soulbound item
    from it.` and destructive warning-colored primary `New Run`; selecting a row + confirming
    abandons (no soulbound selection) and starts the chosen lap. Cancel/outside leaves the current
    run and its pending popups intact. This replaces the separate confirmation step while keeping
    the required confirmation.
  - On confirm: close any open menu/popups, `RunRules.AbandonRun(save)` if active,
    `RunRules.StartRun(save, Environment.TickCount, chosenStartLap)`, save, destroy menu, reset
    dice/log/roll UI, `ShowRun()`; fresh run's opening skill popup appears via `ShowPending` as
    usual.
- Layout: rows sized for touch; list scrolls if up to 11 rows (Lap 1 + 10 checkpoints); panel fits
  safe area across 16:9, 18:9, 19.5:9, 20:9, 21:9 incl. notches/rounded corners; no new assets.
- Main menu could show unlocked start count/secondary line under `Most laps completed` but not
  required; keep `Most laps completed` and list checkpoints only in the chooser popup.

### 10.3 Files / verification

Files: `GameData.cs` (`MetaData.checkpoints`), `RunRules.cs` (`CheckpointEvery`,
normalization/unlock, `StartLap`, `UnlockedStartLaps`, `StartRun` validation/unlock path),
`Equipment.cs` (if normalization hook lives there), `GameController.cs` (startup normalize, start
popup triggers, `StartRun` selected lap), `RunMenu.cs` (New Run/Start Run flow), new
`StartPointPopup` helper or methods in `RunMenu`/`EventPopups`, docs (`design.md`, `items.md`).

Verification:

- Completing laps 76→77→78: no unlock at 76; unlock at boss/lap completion 77, log line, remains
  after abandoning before/within boost, persists across save/reload; next unlock at 154 (not 78–153);
  cap at 770 / never 848.
- Old save with `bestLap = 0/76/77/100` yields no/77/77/77 milestones respectively; invalid entries
  cleaned; `StartLap(meta)` returns 1 then 78/155 etc.
- Start Run inactive: no checkpoints starts directly; with checkpoints opens chooser, default
  highest, Lap 1 selectable, cancel does nothing, start creates fresh run at selected lap (title,
  HUD `Lap N`, board from that lap, correct day/night/zone, next boss alignment).
- New Run active: warning confirmation; cancel keeps active run/pending state; confirm abandons old
  run with no soulbound/keep screen and starts selected lap; permanent meta/essence/gear/
  checkpoints/settings preserved.
- Starting at lap 78 sets every currently equipped item (all usable loadout slots + carried
  soulbound) to item level 78, including gear that was previously level 1 or a different level;
  soulbound continues to 79 after completing that lap; stash unequipped items unchanged; essence
  pull at menu uses highest unlocked start lap; invalid save-edited start falls back to lap 1.
- Popup safe-area layout across 16:9–21:9 with scroll and large touch targets.

---

## Stage 11 — Summoner (Intellect) class

### 11.1 Roster and docs

- Append a fourth card (keep existing three classes/indices untouched so old saves stay valid):
  - `id = "summoner"`, `name = "Summoner (Intellect)"`, `affinity = Affinity.Intellect`,
    description `"Commands totems and minions that fight and support; never attacks directly and
    grows stronger with every spirit at their side."`
  - Uses Intellect + Standard gear (`Equipment.CanUse` handles it automatically); no new item
    data or required sprites/assets (optional future `Resources/Characters/<SummonName>.png`).
- New `SummonerClass.md` documenting base skills/modifiers/mechanics; update `classes.md`,
  `design.md` (class list), `planned-classes.md` (Summoner implemented). Class card list scrolls;
  four cards fit the existing `ClassScreen` grid and safe areas.
- Old saves with `activeClass`/`run.classId` missing or existing class IDs unaffected; normalize
  unknown IDs to default as today. Summoner run skills get offers through existing `Skills` pool
  filters (`classId == "summoner"`), Stage 9 boss rewards, and level-up/lap flows automatically.

### 11.2 Core summon mechanics

- **Battle-local entities:** add `SummonerBattle.cs` partial `Battle` with:
  - `class Summon` (name/display, kind minion/totem, kind id, `int turnsLeft`, `int power`,
    base/extra action counters); list `List<Summon> summons` starts empty; max active
    `SummonerMaxSummons = 3`; cleared at `EndBattle`, never persisted in `RunData`.
  - Summons are **untargetable autonomous allies**; enemies still target only the hero. They
    have no HP, cannot be hit/killed, and do not change enemy turn order.
- **No direct attack:** the Summoner never makes a direct hero basic attack, weapon strike,
  FollowUps, or direct Counter. Instead, at the hero's attack step each round the Summoner
  performs a **Summon action**; all damage and summon effects come from summoned units.
  Generic direct-attack-only gear/skill effects do not fire for the Summoner (summons scale from
  the Attack stat and explicit Summoner skills). The hero still has HP, defense, speed, and is
  targeted by enemies normally.
- **Deterministic summon rotation:** summon-producing base skills are ordered
  `Call Spirit Wolf → Spark Wisp → Healing Totem → Stone Totem → Avatar of the Wild`. Each
  Summon action cycles to the next learned summon type in that fixed list (wrapping after the
  last) and summons it. Skills not learned are skipped. If the Summoner has no summon-producing
  skill yet, the Summon action summons an innate basic Spirit Wolf (35% attack, 3 rounds) so
  the class always has an attack; learning Call Spirit Wolf replaces that fallback with the
  ranked wolf. The rotation index starts at the first learned entry each battle and is battle-local.
- **Adding summons / cap:** adding a summon when 3 are active removes the oldest summon first
  (fading it and triggering fade effects), then appends the new summon. The newly summoned unit
  can act in that round's Summon Phase. Expiry at 0 duration also fades/removes a summon.
- **Summon Phase:** once per round, after the hero's Summon action and before slower enemies
  (`speed <= hero.speed`) and before `DamageOverTime`/`Regenerate`; skip if dead. Active summons
  act in creation order, each performing its normal action once plus any extra actions granted
  by upgrade skills; targets are re-evaluated as enemies die and the phase stops if no enemies
  remain. After acting, decrement `turnsLeft`; remove/fade at 0. Expiry and oldest-replacement
  both count as fading.
- **Scaling off the Summoner's attack stat:**
  - Offensive summon action (direct or AoE): per target
    `max(1, round(max(1, summoner.attack - target.defense) * percent / 100))`, with AoE pulses
    multiplied by the existing `Area` multiplier.
  - Support summon action (heal/shield): `max(1, round(summoner.attack * percent / 100))`, no
    defense subtraction; healing goes through `Heal`, shields through `AddShield` (ShieldPower,
    2× max HP cap, shared Stage 8 75/25 enemy-hit split).
  - All summon percentages below are percentages of the Summoner's attack stat; Feral Bond /
    Totem Mastery multiply the relevant category before rounding. Summon damage goes through
    `Battle.Damage` as `StrikeKind.Tick` (cannot miss/crit, no hero on-attack weapon procs,
    no lifesteal, still receives target vulnerability multipliers). No defense-ignoring unless a
    skill says so.
- **Categories and triggers:** minions = Spirit Wolf (including Rite of the Hunt wolves), Spark
  Wisp; totems = Healing Totem, Stone Totem, Avatar of the Wild. Feral Bond/Pack Leader affect
  minions; Totem Mastery affects totems; Spirit Link checks active totems; Ancestral Guard checks
  any active summon.
- **Rite of the Hunt:** count Summon actions (not landed hero attacks); every 4 / 3 / 2 Summon
  actions the Summon action additionally summons a Rite Spirit Wolf (same add/cap/fade rules;
  does not advance the normal rotation). Count resets each battle; Hunter's Rhythm reduces the
  requirement (minimum 1).
- **Modifier stacking:** rank/modifier extra actions are additive. At summon, immediate extra
  actions resolve first; then in each Summon Phase the summon performs its normal action plus
  extra actions from per-phase modifiers; lingering triggers resolve after; fade effects resolve
  on removal. Multiple extra attacks repeat the summon's normal action independently.
- **Fade effects:** on every fade (expiry or replacement), in deterministic order:
  1. `Spirit Feast` heals the hero (percent of attack; log/popup only when restored > 0);
  2. `Spirit Burst` deals 50% attack to all enemies (Area applies, through `Damage`);
  3. fade-triggered action upgrades (Spirit Aegis etc.).
- **Durations (initial):** Call Spirit Wolf 4, Spark Wisp 3, Healing Totem 4, Stone Totem 4,
  Rite wolf 3, Avatar 5 rounds; duration modifiers below. All numbers are initial/tunable.
- **Battle hooks:** `Battle.Run` initializes Summoner state at battle start (`SummonerReset`);
  during the hero attack step, for Summoner only, replace direct hero attack + FollowUps with
  the Summon action + Summon Phase ordering above; `Combat.EnemyHit` applies Ancestral Guard/
  Elder Ward reduction after gear Damage Reduction and before the Stage 8 shield split;
  `EndBattle` calls `SummonerReset`/clears summons. No behavior changes for other classes.

### 11.3 Base skills (initial numbers; tune after playtest)

| Base skill | Rarity / ranks | Effect per rank / notes |
|---|---|---|
| **Call Spirit Wolf** | Common, 3 | Adds Spirit Wolf to the Summon rotation (4 rounds). Each Summon Phase it strikes the first living enemy for 55% / 70% / 85% attack. Innate fallback wolf without this skill is 35% attack, 3 rounds. |
| **Spark Wisp** | Common, 3 | Adds Spark Wisp (3 rounds). Each Summon Phase it deals 35% / 45% / 55% attack to all enemies. |
| **Healing Totem** | Common, 3 | Adds Healing Totem (4 rounds). Each Summon Phase it heals you for 25% / 35% / 45% attack. |
| **Stone Totem** | Common, 3 | Adds Stone Totem (4 rounds). Each Summon Phase it grants a shield equal to 30% / 40% / 50% attack (shared shield rules/cap). |
| **Feral Bond** | Uncommon, 3 | Your minions deal +15% / +22% / +30% damage (scales their summon percentages). |
| **Totem Mastery** | Uncommon, 3 | Your totem effects are +15% / +22% / +30% stronger (heal, shield, Avatar damage/shield percentages). |
| **Spirit Feast** | Uncommon, 3 | When one of your summons fades, heal 20% / 30% / 40% attack. |
| **Rite of the Hunt** | Rare, 3 | Every 4 / 3 / 2 Summon actions, also summon a Spirit Wolf for 3 rounds that strikes for 50% / 65% / 80% attack each Summon Phase. |
| **Ancestral Guard** | Rare, 3 | While you have at least one active summon, take 6% / 9% / 12% less damage (pre-shield, combined cap 40%). |
| **Avatar of the Wild** | Legendary, 2 | Adds Avatar of the Wild totem (5 rounds). Each Summon Phase it deals 90% / 120% attack to all enemies and grants a shield equal to 40% / 55% attack. |

Skill IDs (`Skills.cs` constants): `spirit_wolf`, `spark_wisp`, `healing_totem`, `stone_totem`,
`feral_bond`, `totem_mastery`, `spirit_feast`, `rite_of_the_hunt`, `ancestral_guard`, `avatar_of_the_wild`.

Implementation notes for `Skills.cs`:

- Add helper `Summoner(id, name, text, first, second=null, third=null)` setting
  `classId = "summoner"` and `SummonerMod(...)` setting `requires` base ID and `modifies` base
  display name, matching Paladin/Spellweaver helpers. All base skills have `trigger = -1`.
- Data mapping: Call Spirit Wolf `first = {55,70,85}`; Spark Wisp `{35,45,55}`; Healing Totem
  `{25,35,45}`; Stone Totem `{30,40,50}`; Feral Bond `{15,22,30}`; Totem Mastery `{15,22,30}`;
  Spirit Feast `{20,30,40}`; Rite of the Hunt `first = {4,3,2}` (Summon actions required),
  `second = {50,65,80}` (wolf attack percent); Ancestral Guard `{6,9,12}`; Avatar of the Wild
  `first = {90,120}` (damage), `second = {40,55}` (shield percent). Durations/base constants live
  in text/constants as noted.

### 11.4 Upgrade skills — extra attacks and actions (initial numbers)

Every modifier grants additional attacks/actions to summons rather than flat stat padding.

| Base | Modifier | Ranks | Effect |
|---|---|---:|---|
| Call Spirit Wolf | **Alpha Wolf** | 2 | Spirit Wolf performs 1 / 2 additional attacks each Summon Phase. |
| Call Spirit Wolf | **Twin Howl** | 1 | Spirit Wolf performs 1 additional attack each Summon Phase (stacks with Alpha Wolf). |
| Spark Wisp | **Blazing Wisp** | 2 | Spark Wisp performs 1 / 2 additional pulses each Summon Phase. |
| Spark Wisp | **Echoing Spark** | 2 | When summoned, Spark Wisp immediately performs 1 / 2 additional pulses. |
| Healing Totem | **Soothing Totem** | 2 | Healing Totem performs 1 / 2 additional heals each Summon Phase. |
| Healing Totem | **Renewing Totem** | 1 | When summoned, Healing Totem immediately performs an additional heal and grants a shield equal to 30% of the actual HP restored. |
| Stone Totem | **Reinforced Stone** | 2 | Stone Totem performs 1 / 2 additional shield actions each Summon Phase. |
| Stone Totem | **Sturdy Totem** | 1 | When summoned, Stone Totem immediately performs an additional shield action. |
| Feral Bond | **Pack Leader** | 1 | Minions perform 1 additional attack each Summon Phase against an enemy below 50% HP if one exists. |
| Totem Mastery | **Spirit Link** | 1 | When a totem is summoned, every other active totem immediately performs 1 additional action. |
| Spirit Feast | **Endless Hunger** | 2 | Whenever you summon a unit, it immediately performs 1 / 2 additional actions before its normal Summon Phase actions. |
| Spirit Feast | **Spirit Burst** | 1 | When a summon fades, it performs a final attack dealing 50% attack to all enemies (Area applies). |
| Rite of the Hunt | **Hunter's Rhythm** | 2 | Rite of the Hunt requires 1 / 2 fewer Summon actions (minimum 1). |
| Rite of the Hunt | **Feral Hunt** | 2 | The Rite Spirit Wolf performs 1 / 2 additional attacks each Summon Phase. |
| Ancestral Guard | **Elder Ward** | 1 | When Ancestral Guard reduces an incoming hit, all active summons perform 1 additional action on the next Summon Phase (stacks per hit). |
| Ancestral Guard | **Spirit Aegis** | 1 | When a summon fades, the oldest remaining summon immediately performs 1 additional action. |
| Avatar of the Wild | **Primal Fury** | 2 | Avatar of the Wild performs 1 / 2 additional attacks each Summon Phase. |
| Avatar of the Wild | **Enduring Wilds** | 1 | When summoned, Avatar of the Wild immediately performs an additional attack-and-shield action before its regular actions. |

Skill IDs: `alpha_wolf`, `twin_howl`, `blazing_wisp`, `echoing_spark`, `soothing_totem`,
`renewing_totem`, `reinforced_stone`, `sturdy_totem`, `pack_leader`, `spirit_link`,
`endless_hunger`, `spirit_burst`, `hunters_rhythm`, `feral_hunt`, `elder_ward`, `spirit_aegis`,
`primal_fury`, `enduring_wilds`.

Scaling/rounding details:

- Base percent = rank value from the base skill; Feral Bond (minions) or Totem Mastery (totems)
  multiplies the final percentage before rounding: `max(1, round(basePercent * (100 + mastery) /
  100))`. For AoE, apply the existing `Area` multiplier as spells do. Extra actions repeat the
  same effect with the same scaling; no extra flat bonuses.
- Summon attack damage uses `max(1, round(max(1, summoner.attack - target.defense) * percent /
  100))` (then Area for AoE); support heals/shields use `max(1, round(summoner.attack * percent /
  100))`.
- Required Summon actions for Rite = `max(1, rankValue - Hunter's Rhythm)`; Rite wolf attack
  percent = rank value. Counter resets each battle and does not advance on Rite's extra wolf.
- Ancestral Guard reduction in `EnemyHit`: applied after gear Damage Reduction and before the
  Stage 8 shield split when `summons.Count > 0`; `taken = max(1, taken * (100 - guard) / 100)`,
  guard capped at 40; Elder Ward stacks extra actions for the next Summon Phase per triggering hit.
- Durations: base rounds only (no duration-boost modifiers in the revised kit).

### 11.5 Combat/replay architecture and logs

- `SummonerBattle.cs` owns `Summon`, the active list (max 3), rotation index, creation helpers
  (`SummonWolf`, `SummonWisp`, `SummonTotem`, `SummonAvatar`, `AddSummon` with oldest fade),
  immediate/extra-action dispatch, fade helper, `SummonerStartBattle`/`SummonerReset`,
  `SummonerSummonAction` (replaces direct hero attack for Summoner), `SummonerPhase`,
  `SummonerReduction`, Rite counter.
- Hook points:
  - `Combat.cs`: in `Run`, reset Summoner state; in the hero attack step, if Summoner, perform
    Summon action then `SummonerPhase()` (skip direct hero attack, FollowUps, and Counter);
    non-Summoner path unchanged. In `EnemyHit` apply Summoner reduction at the pre-shield stage.
    In `EndBattle` clear summons/rotation/counters. All summon damage goes through `Damage` as
    Tick; heal/shield use shared helpers.
  - `TurnLog.cs`: add `public int summon = -1;` to `Strike` (active summon index for summon
    actions, -1 for hero/enemy), `public readonly List<List<string>> summons` parallel to lines,
    and `SummonSource` snapshot hook like shield. Snapshot after every add/remove and before each
    log line, so extra actions and fades replay accurately.
  - `BattleStage.cs`: compact summon strip of up to 3 chips (name/initial colored fallback,
    optional `Resources/Characters/<SummonName>.png`) anchored in the top-left/top of the
    landscape frame, clear of actors/popups/notches; `SetSummons(List<string>)` updates chips;
    `ClearSummons()` on Clear/new fight. Summon action lines use `StrikeKind.Tick` with
    `summon >= 0` so no hero leap occurs; normal target flinch/popup/HP/defeat handling still
    works.
  - `GameController.PlayMove`: on every revealed line call `stage.SetSummons(log.summons[i])`
    with HUD updates; `RefreshHud`/`ShowPending` leave no stale summons outside battle; existing
    HealFx/Stage 3 shield snapshots cover summon heals/shields.
- Log lines: `You summon a Spirit Wolf.`, `You summon a Spark Wisp.`, `You place a Healing
  Totem.`, `You place a Stone Totem.`, `The Avatar of the Wild answers.`, `{name} fades.`,
  `Spirit Wolf strikes {enemy} for {n}.`, `Spark Wisp scorches {enemy} for {n}.`, `Avatar of the
  Wild hits {enemy} for {n}.`, `Healing Totem heals you for {n}.`, `Renewing Totem shields
  you.`, `Spirit Feast heals you for {n}.`, `Spirit Burst hits {enemy} for {n}.`; shield gains use
  shared `A shield forms ({shield}).`; 0 heals silent.
- Skill tooltips/docs use existing `SkillDef.Describe`; no new stat/proc metadata beyond
  `trigger = -1`.

### 11.6 Files / verification

Files: new `SummonerBattle.cs`, `SummonerClass.md`; `Classes.cs`, `Skills.cs` (constants + defs +
helpers), `Combat.cs` (hooks/summon actions/rotation/reduction), `TurnLog.cs`, `BattleStage.cs`,
`GameController.cs` (replay snapshot calls), docs (`classes.md`, `design.md`, `planned-classes.md`,
`second-feedback-plan*.md` updates after approval). No new item data/assets required.

Verification (mobile-first where UI involved):

- Summoner appears as fourth class card, selectable/persisted, Intellect+Standard gear usable,
  only Summoner skills offered, no existing class behavior changed.
- No direct hero attack/FollowUps/Counter/weapon procs occur; every round performs the Summon
  action; fallback basic wolf works with no summon skill learned; rotation is deterministic,
  skips unlearned skills, wraps around, and resets each battle.
- Max 3 active summons: adding at cap fades/replaces the oldest and triggers fade effects;
  durations decrement after actions; newly summoned units act in the same round; expiry fades and
  removes; summons untargetable and never persisted across reload/`EndBattle`.
- Summon scaling verified off the attack stat: offensive formula with defense/Area, support
  formula without defense, minimum 1/rounding, Feral Bond/Totem Mastery multipliers, skill
  percentages, all effects scale when attack changes.
- All upgrade skill extra actions stack correctly and resolve in order: per-phase extras,
  immediate-on-summon extras, fade final attacks, Rite wolf extras, Spirit Link/Pack Leader/Elder
  Ward/Spirit Aegis triggers; Rite counts Summon actions only; durations/action counts reset.
- Stage 8 shield rule and shared shield cap apply to totem shields; Heal/shield logs, popups and
  HUD snapshots correct; replay at 1x–4x matches; summon strip max 3 chips no overlap across
  16:9–21:9 incl. notches/rounded corners.
- Save compatibility: old saves load with no new required fields; Summoner runs save/load mid-run
  and mid-boss; Stage 9 boss rewards offer Summoner skills correctly.

---

## Finalized stages

Approved stages live in their own files:

- [Stage 8 — Shield 75/25 Rework](stages/stage-8-shield-rework.md)
- [Stage 9 — Boss Reward Choice](stages/stage-9-boss-reward-choice.md)

## File change index (proposed)

| Stage | Files (new or changed) |
|---|---|
| 8 | `Combat.cs`, `BattleShield.cs`, `PaladinBattle.cs` (comments/signatures if needed), `Skills.cs`, docs |
| 9 | `GameData.cs`, `RunRules.cs`, `Skills.cs`, `Shop.cs` (rarity helper), `EventPopups.cs`, `GameController.cs`, docs |
| 10 | `GameData.cs`, `RunRules.cs`, `Equipment.cs` (normalization if placed there), `GearPulls.cs` (uses helper), `GameController.cs`, `RunMenu.cs`, new `StartPointPopup` helper (or methods in `EventPopups.cs`/`RunMenu.cs`), docs |
| 11 | new `SummonerBattle.cs`, new `SummonerClass.md`; `Classes.cs`, `Skills.cs`, `Combat.cs`, `TurnLog.cs`, `BattleStage.cs`, `GameController.cs`, docs |

## Suggested implementation order

1. Stage 8 shield rework — approved and extracted to `stages/stage-8-shield-rework.md`.
2. Stage 10 checkpoints (independent UI/data using already-prepared `startLap` helpers).
3. Stage 9 boss rewards — approved and extracted to `stages/stage-9-boss-reward-choice.md`.
4. Stage 11 Summoner (largest; class, skills, battle entities, rendering/replay, balance).
