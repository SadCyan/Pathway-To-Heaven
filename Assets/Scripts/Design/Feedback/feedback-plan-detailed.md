# Feedback — Detailed Stage Plan

Companion to `feedback-plan.md`. This turns every first-feedback stage into concrete design
decisions, file changes, data/API shapes, UI layouts, edge cases, and verification checks. Stage
1.5 adds the selected high-priority items from `second_feedback.txt`. It is still a plan; no code
is changed by this file. Finalized stages are moved into `stages/` as their own documents; this
file keeps the locked decisions; all planned stages live in `stages/`.

## Locked defaults (from Stage 0, updated through Stage 7)

These are the approved answers. Later stages must follow them.

1. **Board vs. effect terminology:** the board tile keeps the short label `Chance`; logs and docs call
   them **Chance Space**. Triggered skill effects use **Skill Trigger** / **Skill Trigger Chance**
   (`Proc` remains an internal/code-only term).
2. **Standard gear:** rename the old "generic" wording to **Standard** throughout current docs and
   player-facing copy; the pool is `Affinity.None`, all rarities (not Common-only).
3. **Paladin:** replaces the `class_3` Strength placeholder. Juggernaut/Ironclad remain planned
   designs.
4. **Healing numbers:** floating green `+N` numbers show actual HP restored for **in-battle** heals
   only, including enemy heals. Out-of-battle heals (Rest, Chance Space healer, potion) show no
   popup and use accurate actual-heal logs.
5. **Overlay:** day/night and zone are shown by a compact top-HUD indicator **and** by the
   `LandscapeView` scenery/day-night palette.
6. **Night first turn:** enemies act before the hero in round 1 only, like an ambush; rounds 2+
   keep speed ordering.
7. **Purchase confirmation:** three-column compare dialog for gear offers only; the price appears
   only on its `Confirm` button. Potion and training stay one-tap but show exact effect text.
   Unaffordable cards remain disabled.
8. **Loaded Dice:** compact picker inside the empty centre of the board ring, with cyan highlights
   on every unique first-stop destination for the offered rolls (computed with the real `Advance`
   Shop/Start pause rules); only Loaded Dice uses this compact layout.
9. **Title Case:** short UI labels, buttons, headings, stat names and item stat lines use Title
   Case (first letter of every word). Long descriptive sentences, tooltips and log sentences stay
   in sentence case.
10. **Caps in displays:** never show a number above a stat's cap. When a value is at its cap, show
    the capped total in yellow to communicate it cannot go higher. This applies to the stats page
    and to ability trigger-chance tooltips.
11. **Stats page scope:** the stats page lists character stats only — no skills, abilities, ranks
    or skill descriptions. Remove the existing `SKILL CHANCES` and `SKILL BONUSES` sections.
12. **Shop duplicate rolls:** a fresh shop roll matching a worn upgradeable item (not soulbound,
    fewer than 3 stars) converts that offer slot into a Star Up offer for the worn item at 50% off
    its normal Star Up price. It counts toward the shop's maximum of two discounted offers; the
    lucky-stop discount fills only remaining slots and never stacks. Non-upgradeable or
    already-targeted duplicate rolls reroll. Shop cards never mention worn equipment; comparisons
    and warnings live in the confirmation dialog.
13. **Item tile badges:** fallback slot/type tiles show one large icon with no duplicate corner
    badge; item-specific art (`Items/<id>.png`) keeps the typed top-right slot badge.
14. **Discount display:** original price including coin icon with a drawn strikethrough, followed
    to the right by the discounted price with its coin icon. In the confirmation dialog, price
    shows only on the `Confirm` button.
15. **Potion button:** potion icon on the left, `Restores X% Max HP` / `[coin] Y` on the right, no
    `Potion` word; sold state is a dimmed icon + `Sold`.
16. **Gold icon scope:** coin icon everywhere gold appears as a UI amount/control (shop, HUD,
    chance-event buttons, reward sell button); narrative log lines and descriptive sentences keep
    the word `gold`. `Essence` and `Stones` stay as words for now (future Essence icon swap remains
    as planned in Stage 1).
17. **New Run / Abandon Run:** a main-menu New Run button on an active run overwrites it after
    confirmation and ends it without soulbound selection; in-run Abandon Run is in the hamburger
    dropdown (red) and confirms before ending; Main Menu preserves the active run and pending
    state. Both bypass defeat/keep flow.
18. **Top bar and hamburger menu:** HP bar horizontally centered at top with a permanently reserved
    shield-icon lane on its left (so the bar never moves when shield toggles), XP aligned beneath
    the HP bar's left edge, and a hamburger button at top-right available over the shop modal.
    Dropdown contains Settings, red Abandon Run, and Main Menu. Game Speed and Auto-roll controls
    live only in the Settings modal.
19. **Item levels:** per-item level equals acquisition lap; starting equipped gear is set to the
    run's start lap (default 1). +2% HP/ATK/DEF and +0.3% secondary stats per level above 1,
    rounded to the nearest tenth; capped at 777; separate from Smithing slot levels. Essence-pulled
    stash gear starts at the run start-lap level (default 1). Carried soulbound items level
    dynamically with the current run lap and refresh hero stats at lap transitions.
20. **Item level visibility:** item levels/stats appear only during runs (shop, confirmation,
    reward, run slot/stats views). Main-menu Equipment/stash/pull/preview show no item levels or
    item-level bonuses, and slot smithing is labeled `Smithing Lv.N`. Item stat blocks keep
    tenths; existing integer hero/combat endpoints round at the final step.
21. **Shield HUD:** when shielded, show the existing `Icons/OffHand` shield asset in the reserved
    lane left of the HP bar, tint the HP border light blue, overlay a translucent light-blue shield
    fill on the HP bar (HP visible underneath), and change text to `HP current/max + X` where `X`
    is shield amount capped at `2× max HP`. Shield is battle-local; reserve the icon lane at all
    times so the HP bar never shifts.
22. **World cycle and zones:** 7-lap cycle (laps 1-4 day, 5-7 night), 3 cycles per zone = 21 laps
    per zone; zone 1 Forest, zone 2 Rocky Outcrop from lap 22. Phase/zone derive from `run.lap`
    only; no saved phase/zone fields. Bosses remain every 7th lap (laps 7/14/21 and aligned night
    laps). Zone changes alter scenery, night roster, and phase rules only; no stat/gear/gold reset.
23. **Night rules and rewards:** night enemies act before the hero in round 1 only (merged with
    ambush, one enemy phase). Night roster: Dire Wolf, Ghoul, Banshee, Spider, Bat; Spider poison
    deals 3% max HP per round and -10% defense, Bat bleed deals 5% max HP per round and -25%
    in-battle healing, both battle-local, non-stacking, and cleared after every combat. Battle XP
    +33%; all positive gold gains +20%; training-dummy XP, costs, and losses unaffected.
24. **HUD and scenery:** top HUD shows only the current zone name (no phase/cycle detail); day/night
    is shown by the Forest/Rocky layered scenery, night palettes, and transition log. Rocky layers
    are generated in the same procedural style as Forest; later zones reuse Rocky.
25. **Night boosts:** night Boost spaces have a 20% chance to add one random eligible secondary
    stat on top of the normal primary boost: +1.5% Second Strike, +1% all other eligible stats
    (`ShieldPower` excluded for Shadowblade). Bonuses stack indefinitely in RunData, apply before
    existing rounding/caps through `HeroPower`, and appear automatically in StatSheet.
26. **Black market:** 5% chance on a night Chance space before normal chance events. Three fresh
    class-appropriate Rare-or-better gear offers, no upgrades/training/potion/discounts, one
    shop-wide 30-80% markup per visit; stock and markup persist across save/reload.

---

## Finalized stages

Approved stages live in their own files:

- [Stage 1 — Terminology, Chance Space Scaling, and Trigger-Chance Tooltips](stages/stage-1-terminology.md)
- [Stage 1.5 — New Run, Abandon Run, and Item Levels](stages/stage-1.5-run-controls-and-item-levels.md)
- [Stage 2 — Icons, Shop Layout, Confirmation Dialog, and Potion Percentage](stages/stage-2-shop.md)
- [Stage 3 — Battle Healing Numbers and Shield HUD](stages/stage-3-battle-healing-and-shield.md)
- [Stage 4 — Run Stats as Equipment-Layout Screen](stages/stage-4-equipment-layout-stats.md)
- [Stage 5 — Paladin Class for Strength](stages/stage-5-paladin.md)
- [Stage 6 — Board-safe Loaded Dice Picker and Destination Highlights](stages/stage-6-loaded-dice.md)
- [Stage 7 — Day/night cycle, zones, and night rules](stages/stage-7-day-night-zones.md)

## File change index

| Stage | Files (new or changed) |
|---|---|
| 1 | `EquipmentScreen.cs`, `Equipment.cs`, `StatSheet.cs`, `Skills.cs`, `ChanceEvents.cs`, design docs (`design.md`, `items.md`, `classes.md`, `StrengthClass.md`, `planned-classes.md`, `chance-events.md`) |
| 1.5 | `GameData.cs`, `RunRules.cs`, `Equipment.cs`, `Smithing.cs`, `GearPulls.cs`, `Shop.cs`, `ShopPopup.cs`, `EquipmentScreen.cs`, `ItemViews.cs`, `ItemIcons.cs`, `EventPopups.cs`, `ChanceEvents.cs`, `GameController.cs`, optional `ConfirmPopup.cs`/`ItemLevels.cs`, docs (`design.md`, `items.md`) |
| 2 | `Resources/Icons/Gold.png`, `Resources/Icons/Staff.png`, `Resources/Icons/Potion.png`; `ItemIcons.cs`, `ItemViews.cs`, `ShopPopup.cs`, `Shop.cs`, `TurnLog.cs`, `GameController.cs`, `EventPopups.cs` (no `Shield.png`; Stage 3 uses existing `OffHand.png`) |
| 3 | `TurnLog.cs`, `Combat.cs`, `SpellweaverBattle.cs`, new `BattleShield.cs` (or Combat partial), `BattleStage.cs`, `HealthBar.cs`, `RunMenu.cs`, `GameController.cs`, `RunRules.cs`, `ChanceEvents.cs` |
| 4 | new `LoadoutView.cs`/`RunStatsScreen.cs`, `EquipmentScreen.cs`, `StatSheet.cs`, `GameController.cs`, `Skills.cs` (chance metadata) |
| 5 | `Classes.cs`, `Skills.cs`, new `PaladinBattle.cs`, `ClassDesign/Paladin.md`, `Combat.cs` hooks, `SpellweaverBattle.cs`/`EndBattle`, docs |
| 6 | `EventPopups.cs`, `GameController.cs`, `RunRules.cs` (`PreviewStop`, center widget visibility, highlights) |
| 7 | new `WorldRules.cs`; `GameData.cs`, `ItemLevels.cs`, `RunRules.cs`, `ChanceEvents.cs`, `EventPopups.cs`, `Shop.cs`, `ShopPopup.cs`, `HeroPower.cs`, `Equipment.cs`, `Classes.cs`, `Combat.cs`, `BattleStage.cs`, `TurnLog.cs`, `LandscapeView.cs`, `RogueBoardSceneBaker.cs`, `GameController.cs`, `RunMenu.cs`; generated `Resources/UI/Rocky0..2.png`; optional `Resources/Characters/DireWolf.png`/`Ghoul.png`/`Banshee.png`/`Spider.png`/`Bat.png` |

## Suggested implementation order

1. Stage 1 vocabulary.
2. Stage 1.5 run controls + item-level model (provides the effective-item helper).
3. Stage 2 icons/shop using the Stage 1.5 effective stats/level badges.
4. Stage 3 combat feedback (TurnLog/shield/heal hooks) and Stage 4 loadout/run stats (using `run.gearLevels`/`Equipment.Worn`).
5. Stage 5 Paladin (design can run earlier; implementation after shared shield/heal and chance-row metadata).
6. Stage 6 Loaded Dice picker (independent UI; can slot in with Stages 1-2).
7. Stage 7a world rules/overlay/scenery/rewards → 7b night roster/turn order/debuffs → 7c night boosts → 7d black market → balance pass.
