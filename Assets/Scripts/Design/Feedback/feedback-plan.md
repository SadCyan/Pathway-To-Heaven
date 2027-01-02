# First Feedback Plan (2026-12-28)

Review of `first_feedback.txt` against the current `RogueBoard` code, turned into a staged set of
design decisions. No code changes are implied yet; each stage lists the decisions to settle, a
recommended default, the code areas affected, and a "done when" check.

The stages are ordered so shared vocabulary and shared UI/combat plumbing land before features
that depend on them. Stages 2, 4 and 6 are mostly UI and can be reordered if a quick win is wanted.

## Review snapshot

- **Terminology:** player-facing strings and docs still use "Pull Gear", "Generic gear", "Pull
  again", "Skill Proc", and "proc".
- **Shop:** `ShopPopup.Build` draws text-only cards and buys immediately on tap. There are slot icons
  in `Resources/Icons/` but no coin icon or staff icon. Potion heals 50% of max HP plus the healing
  bonus but shows no percentage.
- **Loaded Dice:** `EventPopups.ShowEventPopup` uses the shared centered `EventPanel`, which covers
  the board, including the spaces the player is trying to count.
- **Run stats:** the run's STATS button opens `StatSheet`, a plain full-screen list. The equipment UI
  around the hero and six slots already exists in `EquipmentScreen` but is bound to `MetaData`, not
  the run's gear.
- **Strength class:** `Classes.All` still has `class_3`, a Strength placeholder. `StrengthClass.md`
  designs Juggernaut for that slot; `planned-classes.md` also has Ironclad for Strength. No Paladin
  design exists yet.
- **Healing / shields:** `Battle.Heal` and enemy regeneration only write log text. Shields exist only
  inside `SpellweaverBattle` (`shield`, `AddShield`); the HP bar has no shield display and
  `TurnLog` does not snapshot shield values.
- **Day/night:** the world is only `run.lap`. There are no zones, phase rules, night enemy roster,
  secondary-stat run boosts, or night turn-order rule.

## Stage 0 — Decisions to confirm before building

These are the choices that affect more than one stage. Defaults below are what the later stages
assume; each can be changed without redoing the plan.

1. **"Chance-based event" collision.** The board already has `SpaceType.Chance` / `ChanceEvents`.
   Default: reserve **Chance space** (and "Chance space event") for board tiles; use
   **chance-based event** only for triggered skill/gear effects. Rename the board log prefix and
   tile wording to "Chance space" where it would otherwise collide.
2. **"Standard gear" definition.** Default: standard gear = the generic `Affinity.None` pool,
   across all rarities (not "Common-tier gear").
3. **Paladin's place in Strength.** Default: Paladin replaces the `class_3` placeholder now;
   Juggernaut and Ironclad remain planned designs. Confirm whether Paladin is instead an additional
   Strength class or replaces Juggernaut outright.
4. **"Healing numbers" meaning.** Default: floating green `+N` numbers for healing, matching the
   existing floating damage/miss popups. Confirm if the request instead means showing heal amounts
   in text/logs only.
5. **"Overlay" for day/night.** Default: both a compact zone/day-night indicator in the top HUD
   overlay and a day/night look on the `LandscapeView` scenery. Confirm if only one is wanted.
6. **Night "first turn".** Default: enemies act before the hero in **round 1 only** (same effect as
   an ambush), preserving the existing speed order from round 2. Confirm if every round should be
   enemy-first at night.
7. **Potion / training confirmation.** Default: the three-column confirmation popup is for gear
   offers; potion and training remain one-tap but show clear effect text (potion percentage) and
   price. Confirm if all purchases should confirm.

---

## Stage 1 — Terminology pass (feedback 1, 2)

**Goal:** one vocabulary across player-facing strings, class docs, and data descriptions.

### 1a. Replace "pull" language

Decide exact strings (recommended values):

| Current | Proposed |
|---|---|
| `Pull Gear` button | `Obtain Gear` |
| `PULL GEAR` banner title | `OBTAIN RANDOM GEAR` |
| `Pull Generic gear` | `Obtain random standard gear` |
| `Pull Strength gear` | `Obtain random Strength gear` |
| `Pull again (...)` | `Obtain another (...)` |
| "quests/pulled gear" in copy/docs | "obtained gear" |

Also update `design.md`, `items.md`, `GearPulls.cs` comments, and any `first_feedback`-related docs.
Internal identifiers such as `GearPulls` and `PullResult` can stay to avoid churn; if renamed, do it
separately from copy changes.

### 1b. Replace "proc" language

Player-facing occurrences found: `Equipment.Describe` ("Skill Proc"), `StatSheet` ("Skill proc
bonus", "SKILL CHANCES (with proc bonus)"), `Skills.cs` text (Mana Siphon "whenever a skill procs",
Elemental Mastery "all proc skills"), plus design docs and comments (`Combat.cs`,
`SpellweaverBattle.cs`, `StrengthClass.md`).

Recommended wording:

- Item line: `+5% Chance-Based Event` (or `+5% chance-based event bonus` if width allows).
- Stats row: `Chance-based event bonus`.
- Section heading: `SKILL CHANCES (with chance-based event bonus)`.
- Effect text: "whenever a chance-based event triggers"; "Chance-based events have +10% chance";
  "Rampage cannot trigger Rampage again".
- Rename local helper/comments from `Proc` to a clear name if it does not obscure the rules; the
  important requirement is zero "proc" in player-facing text and docs.

**Done when:** no player-facing string or current design doc contains "pull gear"/"generic gear" or
"proc"; screenshots/text review show the new phrases fit the smallest button/card sizes.

**Affected:** `EquipmentScreen.cs`, `Equipment.cs`, `StatSheet.cs`, `Skills.cs`, design docs.

---

## Stage 2 — Icons, shop layout, and purchase confirmation (feedback 3)

**Goal:** the shop reads visually and never spends gold on a single mis-tap.

### 2a. Icon system

- Add `Resources/Icons/Gold.png` (coin icon) and `Resources/Icons/Staff.png` (staff silhouette).
  Existing slot icons: `Icons/Helmet.png`, `Body.png`, `MainHand.png`, `OffHand.png`,
  `Jewelry.png`, `Trinket.png`.
- Decide icon source for offers: default = **slot icon**, with a variant rule for weapon types:
  Intellect MainHand items use `Staff.png`; generic MainHand keeps the sword; optionally add
  Axe/Hammer and Dagger variants later. Put the rule in one helper (e.g. `ItemIcons.SlotIcon(item)`)
  so shop, stash and worn tiles agree.
- Add a placeholder fallback if an icon PNG is missing (existing `Picture` behavior hides missing
  art; for offers we need a visible fallback shape).

### 2b. Shop redesign

- Offer card layout: rarity-colored card, large **slot icon** (staff for Intellect weapons), item
  name + rarity, slot name, stat summary from `ItemIcons`/`Smithing.InSlot` (including stars and
  smithing level bonuses), price using **coin icon + number** instead of `gold`/`g` text. Keep sold,
  stale, "replaces soulbound" and unaffordable-darkened states readable.
- Header: replace `SHOP\nGold: {run.gold}` with a coin icon + amount.
- Scope decision: use the coin icon for shop header, offer prices, potion and training prices, and
  the confirmation popup; leave run logs and the HUD text as words unless a global icon pass is
  chosen.

### 2c. Purchase confirmation popup

Decide and wire the flow after tapping an affordable, unsold, non-stale offer:

- **Layout (portrait):** modal dim layer over the shop; three columns:
  - **Left — buying:** item icon tile, name/rarity/slot, full stat block (HP/ATK/DEF + secondaries,
    after slot levels/stars), price (with discount / old price), replacement warnings (soulbound,
    upgrade from star N).
  - **Middle — actions:** `Confirm` and `Cancel` stacked vertically, with the price near Confirm.
  - **Right — equipped:** currently worn item in that slot with icon and stat block, or a dimmed
    slot icon + "Nothing equipped". For upgrade offers, right shows the current version and left
    the upgraded version. For a soulbound slot, mark it and explain that it returns to the
    collection.
- **Behavior:** tap outside / Cancel closes without spending; Confirm calls the existing `Shop.Buy`
  path and redraws with new gold/stock; no purchase occurs on the first tap.
- **Edge cases:** unaffordable offers stay darkened/disabled (or open read-only with disabled
  Confirm — recommended disabled); sold offers do nothing; stale upgrade offers cannot confirm.
- **Potion:** change label to show percentage of max HP actually healed, including
  `HealingReceived` and the 50%-of-max-HP formula, e.g. `Potion — restores 55% of max HP (66 HP)`
  with coin price. Decide whether a potion tap uses the same confirm layout (default: one-tap, no
  divider/equipped columns). Also decide whether buying at full HP is allowed (currently yes).

**Done when:** offers show slot/staff icons and coin prices; tapping any gear offer opens the
compare dialog with correct left/right stats; Cancel spends nothing; Confirm matches the old
purchase result; potion percentage matches the actual heal formula.

**Affected:** `ShopPopup.cs`, `Shop.cs`, `ItemIcons.cs`, `ItemViews.cs`, `Resources/Icons/`, docs.

---

## Stage 3 — Combat feedback: healing numbers and shield overlay (feedback 7, 8)

These belong together because both need the same replay-safe combat event data.

### 3a. Replay-safe event data

- Extend `TurnLog` snapshots with current shield, and add heal events (or a unified combat event
  record) so `GameController.PlayMove` can show a popup at the exact log line. Current `Strike`
  already carries damage/miss/dodge; heal events need target (hero or enemy index), amount, and
  snapshots.
- Decide: floating numbers show **actual HP restored** (after max-HP cap), not raw requested heal.
  No popup for a 0 heal unless overheal becomes shield, which should be shown as a shield change.
- Keep deterministic turn results unchanged; log playback must still match at all game speeds.

### 3b. Healing numbers

- Battle: green `+N` popup over the healed actor (hero left, enemy right), matching damage popup
  style with a black outline; enemy Troll regeneration also shows green `+N`. Show on all heal
  sources: lifesteal, Mana Siphon, Vampiric Touch, Paladin heals, Troll regen, future overheal.
- Hoisting rule: when one event produces both damage and healing (e.g. lifesteal), show both
  without overlap (offset/alternate sides) and at the same impact moment.
- Out-of-battle: decide whether Rest, chance healer, and potion also show a green `+N` (over hero /
  HUD) or log-only. Recommended: log actual restored amount and optionally pulse the HP bar; if
  floating popup is wanted, reuse the same widget. Update existing logs that print fixed 30%/25
  values to print what actually happened.
- Mention tint/icon: green distinguishes healing from red damage.

### 3c. Shield overlay on the HP bar

- Share the shield state in the core battle code (currently declared in `SpellweaverBattle` partial),
  keeping the 2x max-HP cap and `ShieldPower` formula. It stays battle-local or becomes persistent
  only if a later class design decides so; existing behavior resets each battle.
- Extend `HealthBar` with an optional shield value (XP bar passes none). Visual design decision:
  overlay a translucent cyan/white fill on the HP bar, anchored left, width = `shield / maxHp`
  clamped to 100%, with a distinct edge when shield exceeds max HP (since max is 2x); show the
  remaining amount numerically (e.g. `HP 45/100` plus shield icon/`30`, or in the label) so amounts
  above 100% are still readable. Animate with the existing `Tick`/`Snap` smoothing.
- Wire `TurnLog` shield snapshots through `SetHud`/`PlayMove` so the overlay grows on "A shield
  forms (N)" and shrinks on absorbed hits; hide at 0 and after battle.
- Add a shield icon asset if the numeric badge uses one (coordinate with Stage 2 icon pass).

**Done when:** every heal in a fight displays the correct actual amount in the right place; shield
overlay appears/grows/shrinks/hides in sync with log lines; replay from saved run still shows the
same numbers at 1x and 4x speed.

**Affected:** `Combat.cs`, `SpellweaverBattle.cs`, `TurnLog.cs`, `GameController.cs`,
`HealthBar.cs`, `BattleStage.cs`, plus any heal helpers in `RunRules.cs`.

---

## Stage 4 — Run stats as an equipment-layout screen (feedback 5)

**Goal:** the mid-run STATS screen uses the equipment menu's hero + six worn slots as the frame,
with the stash region replaced by the stats list.

### Decisions

- **Shared frame:** extract the hero figure, six-slot layout, labels, and item level from
  `EquipmentScreen` into a reusable loadout view that takes a slot-entry source. Two sources:
  - main menu equipment = `MetaData` (`EquipmentScreen.Collect` current logic);
  - in-run stats = `RunData.gear`, `run.slotLevels`, `run.soulboundId` and `Equipment.Find`
    (never meta loadout, since shop purchases/level snapshots happen in-run).
- **Stats region:** move the `StatSheet.Fill` rows into a reusable provider; place them in the area
  currently used by `BuildStash` (below the worn slots), scrolled, with the "STASH" heading and
  sort/pull bar hidden or replaced by a "STATS" heading. Keep Close/back control that restores time
  scale and returns to the run.
- **Slot taps:** make run slots read-only (optional detail popup with item name/rarity/stats/stars/
  soulbound), because upgrades and take-off are main-menu operations and slot levels are frozen in
  the run.
- **Content:** keep all current sections (primary, offense, defense, healing, skill chances, skill
  bonuses) and use the Stage 1 terms ("chance-based event"); generalize the hard-coded skill chance
  list so Paladin skills and future classes appear automatically. Add rows later for night boost
  secondary stats (Stage 7) without relayout.
- **Pre-run Equipment tab:** decide whether its existing STATS button also uses the combined layout
  for consistency; recommended yes if the shared frame makes it cheap, otherwise leave as-is.
- **Pause behavior:** existing `ShowRunStats` stops time and restores on close; retain that, including
  auto-roll wait behavior.

**Done when:** tapping STATS in a run shows hero + all six currently worn items in the equipment
layout (correct icons, stars, smithing levels), with the lower area showing live run stats; scrolling
works; Close resumes; main-menu equipment management is unchanged.

**Affected:** `EquipmentScreen.cs`, `StatSheet.cs`, `GameController.cs`, `ItemIcons.cs`.

---

## Stage 5 — Paladin class for Strength (feedback 6)

This stage has a design phase and a build phase; start design early, build after Stage 3 core
shield/heal hooks and Stage 4 stats list are in place.

### Design choices

- **Roster placement:** decide whether Paladin replaces `class_3` (recommended), is added beside a
  future Juggernaut, or supersedes Juggernaut. Update `Classes.cs`, `classes.md`, `StrengthClass.md`/
  `planned-classes.md`, `items.md` Strength pool notes accordingly.
- **Identity:** a Strength holy warrior built around **shields + self-healing + defense-scaling
  smites**, avoiding Juggernaut's Fury/stagger and Ironclad's planned kit unless those are retired.
  All effects passive/triggered (no manual buttons), consistent with existing classes.
- **Kit shape:** 10 base skills + modifiers per class pattern, with at least one Common shield and
  one heal skill so Stages 3c/3b are exercised from early laps. Decide whether to implement rarity/
  lap-gating at the same time (current `Skills.cs` has no rarity field; existing classes offer all
  base skills from lap 1). Suggested themes to name and number:
  - shield generation and shield cap/ShieldPower scaling;
  - self-heal/overheal-to-shield and regeneration;
  - smite/extra holy damage (can use chance-based events);
  - damage reduction/Deflect/counter retaliation while shielded;
  - AoE consecration and a shield-based finisher/legendary;
  - modifiers that upgrade those bases.
- **Shield rules:** confirm whether Paladin shields reset every battle (recommended, matches current
  battle-local behavior and avoids pre-stacking) and share the `AddShield`/cap helper with
  Spellweaver.
- **Items/icons:** Paladin uses the existing Strength item pool; no new gear required. Check class
  screen card and hero display; no unique sprite required unless desired.

### Build choices

- Add class definition (`id: paladin`, name/description/affinity Strength) replacing the placeholder.
- Add Paladin skills to `Skills.cs` with `classId = "paladin"` and a `PaladinBattle.cs` partial for
  battle state/hooks. Ensure heal/shield actions produce Stage 3 healing numbers and shield overlay
  updates. Validate skill rolls use the chance-based-event bonus naming.
- Add Paladin chance skills to the stats list provider and test a full run through day/night,
  shop, and stat screen.

**Done when:** Paladin appears in Classes, is active/new-run selectable, receives Strength gear and
Paladin-only skill offers, and its heals/shields display via the new feedback; docs match the
implemented numbers.

---

## Stage 6 — Board-safe Loaded Dice picker (feedback 4)

**Goal:** choosing a loaded roll never hides board spaces, so the player can count destinations.

### Design choices

- **Placement:** recommended compact picker centered in the empty middle of the board ring (inner
  area is ~850x850 at 1080x1920), no full-screen dim over the board. Example: title + one short
  instruction line + a 2x2 grid of buttons (three die options, `Roll normally`), all within
  ~760x360. Hide/quiet the center log/dice while choosing. Alternative: a bottom sheet above the
  roll button if safe-area tests show the center is too tight on some screens; either way no tile
  may be covered.
- **Keep board visible:** board tiles and token remain unshaded and at full contrast; only the
  picker itself overlays the central non-tile area. Confirm behavior on wide/short phone ratios
  with `CanvasScaler` expand mode and safe area.
- **Manual counting vs preview:** default keep manual counting (no automatic destination badges),
  since the feedback asks to let players count. Optional later enhancement: pressing/holding an
  option highlights its destination; if added, compute stops using the real `Advance` rules
  (pauses at Shop, pauses at Start with lap change/board reshuffle) rather than naive
  `(position + value) % 40`.
- **Scope:** only Loaded Dice uses this compact picker; other chance-event popups remain centered
  modals because they do not require reading board distances. Keep "Roll normally" as the decline
  option and keep auto-roll paused while the choice is open.

**Done when:** all Loaded Dice options are usable with every board tile and the token visible; no
button/panel overlap on target aspect ratios; choosing updates the next roll exactly as before.

**Affected:** `EventPopups.cs`, `GameController.cs` (hide/show center widgets), maybe `UIFactory`.

---

## Stage 7 — Day/night cycle, zones, and night rules (feedback 9)

Break into four sub-stages so the world model and overlay land before combat/balance changes.

### 7a. Cycle and zone model + overlay

- **Math to confirm:** 7-lap cycle = laps 1-4 day, 5-7 night; 3 cycles per zone = 21 laps per zone.
  Zone 1 (Forest) = laps 1-21; zone 2 (Rocky Outcrop) starts at lap 22 day. Boss every 7th lap
  aligns with the last night of each cycle (laps 7, 14, 21). Derive phase/zone from `run.lap` in a
  pure rules helper (`WorldRules`/`WorldCycle`) so existing saves work without new fields; lap
  increment in `FinishLap` is the transition point.
- **Overlay:** add a compact HUD/overlay indicator with zone name, day/night icon/label, and
  optional cycle progress (e.g., "Forest — Day 2/4"). Announce transitions when a lap changes
  ("Night falls", "Entering Rocky Outcrop") and make clear that night changes rules. Confirm
  whether this lives in the top HUD line, the landscape frame, or both.
- **Zone scenery:** make `LandscapeView` zone/phase aware: Forest = existing green procedural layers;
  Rocky Outcrop = new gray/brown rock layers; day palettes/sun vs night palettes/moon + stars/light
  tint. Plan for the first two zones fully and a generic data-driven fallback for later zones; add
  PNG/procedural assets or bake new layer textures. Keep the same scene-baking pipeline working.
- **Zone transition rules:** define what changes at lap 22+ beyond scenery and night roster
  (difficulty still scales with lap; board reshuffles each lap as today; no stat/gear reset
  recommended unless specified).

### 7b. Night enemies and first-turn rule

- **New enemies:** design the night-only roster (names, stats relative to same-lap day enemies,
  mechanics, unlock from first night lap 5 and/or zone-specific night variants; 2-3 initial kinds
  recommended). Decide whether night pools add these to existing enemies or select exclusively from
  a night pool; recommended: they are added and weighted so night visibly introduces scarier
  enemies. Give fallback colors/heights in `BattleStage` and optional `Characters/<Name>.png`
  sprites.
- **Encounter integration:** pass phase/zone into `Combat.RandomEnemies`, `Elite`/bounty,
  `BossFight` minions and `Ambush`; decide whether boss/minions and special fights follow the same
  night roster (recommended yes for all night battles). Decide night rewards (recommended no extra
  reward initially; tune balance after playtest).
- **Turn order:** implement the chosen rule from Stage 0 — recommended enemy-first in round 1 at
  night (same branch as `ambush && round == 1`, merged as `enemiesFirst = ambush || night`), with a
  log line explaining it. Confirm interactions: speeds still order enemies/hero after round 1,
  bosses included, night + ambush does not double-turn, daytime speed behavior unchanged.
- **Balance:** playtest night cycles vs day cycles across laps 5-7, 12-14, 19-21 and zone 2; tune
  night enemy stats/counts and first-turn impact.

### 7c. Night boost tiles → secondary stats

- **Data model:** add run-level secondary stat bonuses to `RunData` (e.g., an int array sized to
  `Stat` enum values, initialized for old saves). Make `HeroPower` read gear + these run bonuses
  before applying caps; surface them in the stats screen (Stage 4 list). This is a new persistent
  run power source; primary boosts stay on `HeroStats`.
- **Roll rules:** at night, a boost tile has a chance to award a secondary stat instead of a primary
  stat (recommended default: 50/50 primary vs secondary; day unchanged). Decide eligible stats
  (all `Stat` values vs curated pool), amounts per boost (recommended small percentage points,
  e.g. +2-3%, tuned against gear ranges and caps), whether duplicate boosts stack (recommended yes,
  caps still apply), and whether `ShieldPower`/`HealingReceived` are included so Paladin benefits.
- **Presentation:** log the exact boost ("Boost: +2% Dodge.") and show it in stats; update `RunRules.Boost`
  to take the run/phase instead of only `HeroStats`. Verify existing `boosted` spaces from Shifting
  Ground and stat boosts from lap/shop are unaffected.

**Done when:** phase/zone labels and scenery match lap math across 1-22+ and old saves; night
enemies appear only at night and use the right sprites/fallbacks; special fights respect night
turn order and roster; night boost tiles can grant secondary stats, stack in `HeroPower`, display in
stats, and persist through save/load; day remains unchanged; manual balance pass passes agreed
targets.

**Affected:** new `WorldRules`/`WorldCycle.cs`, `GameController.cs`, `LandscapeView.cs`,
`RunData`, `HeroPower.cs`, `RunRules.cs`, `Combat.cs`, `BattleStage.cs`, `TurnLog.cs`, `StatSheet.cs`,
`Resources/`.

---

## Suggested milestones

1. **M1 — Vocabulary + shop:** Stage 0 decisions (1-3), Stage 1, Stage 2.
2. **M2 — Combat readability + stats frame:** Stage 3, Stage 4.
3. **M3 — Paladin:** Stage 5 (design can start during M1).
4. **M4 — Loaded Dice picker:** Stage 6 (could be done alongside M1/M2).
5. **M5 — World cycle:** Stage 7a → 7b → 7c, then balance.

## Open decisions summary (need answers before or during the named stage)

- Stage 1: exact "chance-based event" wording, whether board Chance spaces are relabeled "Chance
  spaces" everywhere, and whether code identifiers/docs rename too.
- Stage 2: confirm icon style for all weapon types or just Intellect staff; coin icon scope; whether
  potion/training confirm; unaffordable tap behavior.
- Stage 3: floating numbers vs text-only heals; actual heal vs requested heal; out-of-battle heal
  display; shield overlay graphic for >100% max HP and numeric badge.
- Stage 4: read-only slot taps; whether pre-run Equipment STATS button also adopts the combined
  layout.
- Stage 5: Paladin vs Juggernaut/placeholder; Paladin mechanics and skill table; shield persistence
  rule; rarity gating approach.
- Stage 6: center picker vs bottom sheet; whether to add destination preview markers; board
  "chance" naming.
- Stage 7: cycle boundaries confirmed; what counts as "overlay"; night first-turn all-rounds vs
  round-1; night enemy roster and rewards; eligible secondary boost stats/amounts/probability; zone
  3+ names and whether to author them now; zone transition resets (if any).
