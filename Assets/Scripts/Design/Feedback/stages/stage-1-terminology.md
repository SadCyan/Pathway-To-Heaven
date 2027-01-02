# Stage 1 — Terminology, Chance Space Scaling, and Trigger-Chance Tooltips

**Status:** Approved (2026-12-28)
**Part of:** First Feedback stage plan (`../feedback-plan-detailed.md`). Planning only; no code is
changed by this document.

**Goal:** align player-facing copy and current docs with feedback items 1 and 2, make Chance Space
events scale with max HP, and give trigger-chance tooltips the base + bonus breakdown. No change
to internal identifiers or save data.

## 1.1 Gear-obtaining language

| Location | Current | Approved |
|---|---|---|
| `EquipmentScreen.BuildBar` | `Pull Gear` | `Obtain Gear` |
| `EquipmentScreen.ShowBanners` heading | `PULL GEAR\nEssence: ...` | `Obtain Random Gear` |
| Standard banner button | `Pull Generic gear\n20 essence` | `Obtain Random Standard Gear\n20 Essence` |
| Affinity banner button | `Pull Strength gear\n20 essence` | `Obtain Random Strength Gear\n20 Essence` (affinity formatted) |
| `EquipmentScreen.ShowPull` repeat button | `Pull again (..., you have N)` | `Obtain Another (20 Essence)` |

- **Essence infobox:** top-right of the banner popup. Small rounded rectangle darker than the
  popup background; `Essence` label on the left and current amount on the right (the label becomes
  an icon later). No current-essence text in buttons.
- **Button cost:** show the cost as `20 Essence` for now; when the Essence icon is added, it
  replaces the word `Essence` in both the buttons and the infobox label. Keep a shared helper so
  that swap is one place.
- **Docs:** rename "generic" to "standard" throughout current docs (`design.md`, `items.md`,
  `classes.md`, `StrengthClass.md`, `planned-classes.md`, `chance-events.md`) and update
  "gear pulls"/"pulled gear"/"pull pool"/"Pull Gear button" to obtaining language. Keep internal
  identifiers (`GearPulls`, `PullResult`, `PullGear`, `PullButton`, `ShowPull`) unchanged.
- Leave Telekinesis's unrelated "pulled in" wording only if it remains in Gravity Well's flavor;
  Gravity Well is reworded below to use Telekinesis directly.

## 1.2 Skill trigger terminology

| Location | Approved copy |
|---|---|
| Item stat line (`Equipment.Describe(SkillProc)`) | `+5% Skill Trigger Chance` |
| Stats page row | `Bonus Skill Trigger Chance` |
| `Skills.ManaSiphon` | `Heal {0}% of max HP whenever a skill triggers` |
| `Skills.ElementalMastery` | `Skill triggers have +{0}% chance` |
| `classes.md` / `items.md` / `design.md` | "skill procs" → "skill triggers"; "Skill Proc Chance" → "Skill Trigger Chance"; "proc bonus" → "trigger chance bonus" |

- Centralise stat display naming in `Equipment` (e.g. `Equipment.StatName(Stat)`) so item lines,
  stats rows and future logs share wording. Only the `SkillProc` label changes now.
- Internal names (`Stat.SkillProc`, `HeroPower.SkillProc`, `MaxSkillProc`,
  `SpellweaverBattle.Proc()`, `SkillRoll`) stay unchanged; code comments may stay.
- Stats page removals: delete the `SKILL CHANCES` and `SKILL BONUSES` sections from `StatSheet`.

## 1.3 Chance Space events

- Every `ChanceEvents.cs` log line uses the prefix `Chance Space: ...`; docs use "Chance Space".
  Tile label stays `Chance`.
- **Trap:** uniform random 5%–15% of max HP (`rng.Next(5, 16)`), floored, capped at 50% of
  current HP (`Math.Min(maxHp * pct / 100, hp / 2)`). Ignores defense (existing behavior). Uses
  the seeded event RNG. When the capped damage is 0 (at 1 HP), log:
  `Chance Space: On the brink of death, you narrowly avoid the trap that would have ended your run.`
  Otherwise log the actual HP lost. Put both numbers in tunable constants.
- **Healer:** random 10%–25% of max HP, weighted higher as current HP% drops. Proposed approved
  formula: `u = rng.NextDouble(); missing = 1 - hp/maxHp; t = 1 - (1-u)^(1 + 2*missing);
  pct = 10 + t*15`; heal = floor of `maxHp * pct / 100`, then passed through `Equipment.Healing`,
  capped by missing HP. Log actual restored amount. Uses the seeded event RNG.
- Both scale indefinitely through max HP (unlike the old flat 15 damage / 25 healing).

## 1.4 Trigger-chance tooltips and capped stats

- Add per-skill metadata to `SkillDef` in Stage 1 (e.g. which placeholder value is the trigger
  chance, default none) and tag all current trigger skills (Opportunity Strike, Poison Blade,
  Smoke Bomb, Chain Lightning, Frost Nova, Overcharge, Fireball, Telekinesis's second value,
  Electrocute). Future Paladin skills use the same field.
- Ability tooltip rendering (`SkillList.Tooltip`, offer captions in `GameController.SkillCaption`,
  future skill descriptions; **not** the stats page):
  - bonus = `HeroPower.SkillProc(run)` (gear + Elemental Mastery).
  - if bonus is 0: show `base%` only (yellow if base itself is at the 100% cap).
  - if bonus > 0: total = `Math.Min(100, base + bonus)`, rendered as `total% (base% + bonus%)`.
  - base% text color `#B8B8C4` (slightly darker than normal); bonus% `#FFE45C` (bright yellow);
    total and punctuation normal white unless capped.
  - when the total is at the cap, show the capped total in yellow and never display a number
    above the cap; keep the `(base% + bonus%)` breakdown, e.g. `100% (95% + 12%)` with `100%`
    yellow.
  - dynamic conditional modifiers (e.g. Overcharge's Arcane Intelligence stack bonus) remain
    outside the static `(base + bonus)` split.
- Yellow-at-cap applies to all capped stats on the stats page too: display each value clamped to
  its cap and show the capped total in yellow (replacing the old `(max)` suffix).
- Rich text via Unity `Text` `<color=#RRGGBB>`; centralise the two trigger colors.

## 1.5 Telekinesis wording

- Telekinesis: `Deals {0}% enemy HP as damage: {1}% to stun for 1 turn` (with trigger-chance
  breakdown on `{1}`).
- Gravity Well: `Telekinesis drags other enemies in for {0}% of attack`.
- Force Field: `Telekinesis shields {0}% of max HP`.
- Combat log `{name} is pushed back.` → `{name} is stunned.`
- Behavior unchanged: one skipped enemy turn, boss immunity/`CanStop`, `braced` guard; internal
  `silenced`/`braced` names stay.

## 1.6 Files affected

`EquipmentScreen.cs`, `Equipment.cs`, `StatSheet.cs`, `Skills.cs`, `SkillList.cs`,
`GameController.cs`, `ChanceEvents.cs`, current design docs. No save/behavior changes except the
Chance Space percentage scaling.

## 1.7 Verification (mobile-first)

- Search player-facing strings and current docs for `pull gear`, `generic gear`, `proc`, `procs`;
  only internal identifiers, code comments and historical feedback/plan artifacts may match.
- Mobile portrait checks with `CanvasScaler` reference 1080×1920 (Expand) and safe-area root:
  16:9 (720×1280 / 1080×1920), 18:9, 19.5:9, 20:9, 21:9, including notched/rounded safe areas.
  Verify fit and touch targets for banner buttons, `Obtain Another (20 Essence)`, the Essence
  infobox, title-case labels, and `Chance Space:` log lines.
- Tooltips: with 0 bonus, only base; with bonus, `47% (35% + 12%)` with correct colors; at cap,
  yellow capped total and no overflow; breakdown retained; wrapping still fits mobile widths.
- Stats page has no skill sections; capped stats are yellow and clamped; `Bonus Skill Trigger
  Chance` appears as a stat row.
- Trap/healer: deterministic per seed; trap caps at 50% current HP and shows the special 1-HP
  message; healer skews higher at low HP and logs actual restored HP.
- Telekinesis display says stun for 1 turn, modifiers/logs updated.
