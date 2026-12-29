# Second Feedback Plan

Review of the remaining items in `second_feedback.txt` against the current `RogueBoard` code. This is
a planning document only; it does not change code or assets. Approved Stages 8 and 9 are extracted to
`stages/`; each remaining stage is presented for approval before extraction.

Items already covered by approved Stage 1.5 are skipped here with no duplicate work:

- Item levels statically assigned at the acquisition lap with soulbound dynamic leveling.
- Surrender/forfeit in a run and main-menu New Run overwriting the current run without soulbound
  selection.

## Review snapshot

- **Shield:** `Combat.EnemyHit` currently lets the shield absorb 100% of post-mitigation damage until
  depleted. There is one shared shield pool (`BattleShield.cs`), also used by Paladin and future
  Summoner effects. Approved Stage 8 adds the 75% shield / 25% health split.
- **Boss rewards:** `RunRules.BossFight` has placeholder gold/essence/XP rewards and no reward
  choice popup. Skill offers/learning already exist (`Skills.RollOffers`, `Skills.Learn`), and
  rarity-filtered class-appropriate gear pools exist (`Equipment.Pool(rarity, classId)`). Approved
  Stage 9 adds the boss reward choice.
- **77-lap checkpoints:** no checkpoint data, unlock rule, or start-point chooser exists yet.
  `RunRules.StartLap(meta)` returns 1; `StartRun(save, seed, startLap)`, `NewHero(meta, startLap)`,
  and `Equipment.Apply(meta, run, startLap)` already accept an arbitrary start lap.
- **Summoner:** no Summoner class, skills, summons, or battle entity system exists. `Combat` is
  hero-versus-enemies with battle-local skill partials (`PaladinBattle.cs`,
  `SpellweaverBattle.cs`); `BattleStage` and `TurnLog` render/replay combat.

## Proposed stages

- **Stage 10 — 77-lap permanent checkpoints.** Unlock a start point at every completed 77 laps,
  persist in `MetaData`, add a start-point chooser to Start Run / New Run, and start fresh runs at
  the selected lap.
- **Stage 11 — Summoner (Intellect) class.** Add the Summoner to the class roster with totems,
  minions, automatic Summon Phases, and a full 10-base-skill + modifier kit.

Stage 10 is independent of Stage 11 and can be reordered. Stage 11 will integrate with the
extracted Stage 9 boss skill offers once Summoner skills exist.

## Finalized stages

Approved stages live in their own files:

- [Stage 8 — Shield 75/25 Rework](stages/stage-8-shield-rework.md)
- [Stage 9 — Boss Reward Choice](stages/stage-9-boss-reward-choice.md)

## Stage 0 — Approved decisions (2026-12-28)

1. **Shield 75/25 split and rounding — approved.** Final incoming hit after all pre-shield
   mitigation; `shieldShare = damage * 75 / 100` (floor), health takes `damage - shieldShare`;
   shield absorbs up to `shieldShare`, and any unabsorbed share also hits health. Every positive hit
   damages health by at least 1; all shield sources share the rule; cap stays 2× max HP; HUD stays
   `HP current/max + X`.
2. **Boss reward structure — approved.** Every boss victory keeps the current gold/essence/XP and
   adds one choice: either a class skill (1 of up to 3 class-specific offers; disabled if none are
   eligible) or 1 random class-appropriate Epic/Legendary item at the boss lap's item level (85%
   Epic / 15% Legendary default), using the existing Equip / Sell flow. Skill or gear, not both.
3. **77-lap checkpoints and start state — approved with equipped-item rule.** Completed-lap
   milestones 77..770 unlock a start at the next lap (77 cleared → Lap 78). Starting at a chosen
   start lap uses a fresh hero/run (meta upgrades, 50 gold, no carried skills/boosts, opening skill
   choice), and **all currently equipped items are set to the chosen starting lap number** (every
   usable loadout slot plus the carried soulbound item; no under-leveled gear at a high start lap).
   The soulbound item then levels dynamically from there; unequipped stash items keep their stored
   levels. `StartLap(meta)` returns the highest unlocked start lap for menu essence pulls.
4. **Summoner — approved with revised limits/rules.** Append fourth class `Summoner (Intellect)`,
   Intellect + Standard gear. Max **3** active summons, oldest replaced when a new one is added at
   the cap. The Summoner **does not attack directly**: its normal attack action is replaced by
   summoning, and all damage/actions come from summons. Summon effects scale off a **percentage of
   the Summoner's attack stat**. Upgrade skills let summons perform additional attacks or actions.
   Full revised kit and rotation are in Stage 11.

## Stage 9 — Boss reward choice

- On boss victory generate and persist `bossSkillOffers` (class-specific, up to 3, including
  upgrades and prerequisite rules), set `bossRewardPending`, keep existing gold/essence/XP.
- Show a boss reward popup before the lap boost: choose Class Skill (then pick one offer) or
  Epic+ Gear (deterministic random class-appropriate Epic/Legendary item at boss-lap level, then
  existing Equip/Sell reward popup). Include `bossRewardPending` in `Waiting`; clear/normalize on
  defeat/abandon; priority order in `ShowPending` keeps reward and gear from being lost behind the
  boost. No reroll by closing/reloading. Files: `GameData.cs`, `RunRules.cs`, `Skills.cs`,
  `Shop.cs`, `EventPopups.cs`/`GameController.cs`, docs.

## Stage 10 — 77-lap permanent checkpoints

- `MetaData.checkpoints` (sorted unique completed-lap milestones 77..770), normalized from old
  saves and backfilled up to `bestLap`; unlock when lap 77/154/... is completed (boss victory +
  lap completion), log announcement, save immediately.
- Start-point chooser for Start Run (inactive) and New Run (active, with overwrite warning and no
  soulbound selection); list Lap 1 plus unlocked checkpoint starts (default lap 78 for 77 cleared),
  scrollable and safe-area-fit. Invalid/stale start values fall back to lap 1.
- `RunRules.StartRun(save, seed, startLap)` validates chosen start, starts fresh hero/run at that
  lap (meta upgrades, 50g, no old run skills, opening skill offers). Every equipped item (all
  usable loadout slots + carried soulbound) is set to the chosen start lap, so a high-lap start
  never begins in level-1 gear; soulbound keeps leveling dynamically from that lap. `StartLap(meta)`
  = highest unlocked start for essence pulls; stage/world/boss rules derive from `run.lap`
  automatically. Files: `GameData.cs`, `RunRules.cs`, `Equipment.cs`/`GameController.cs`,
  `GearPulls.cs` (already calls helper), `RunMenu.cs`, new start-point popup or existing popup
  infrastructure, docs.

## Stage 11 — Summoner (Intellect) class

- Add fourth class card `summoner` (Intellect), no new items/assets required. Battle-local summons:
  minions (Spirit Wolf, Spark Wisp) and totems (Healing Totem, Stone Totem, Avatar of the Wild),
  max **3** active with oldest replaced/fading. The Summoner never attacks directly: each round
  its action summons the next available summon from a deterministic rotation, and summoned units
  perform attacks/actions in the Summon Phase; untargetable, durations in rounds, deterministic
  and replay-safe through `TurnLog` snapshots.
- Summon damage, healing, and shielding scale off a percentage of the Summoner's attack stat.
  Upgrade skills grant extra attacks/actions (multi-strike, extra pulses/heals/shield actions,
  immediate actions on summon, extra action triggers). 10 base skills + 18 modifier skills in
  `Skills.cs`; new `SummonerBattle.cs`; hooks in `Combat.cs`, `TurnLog.cs`, `BattleStage.cs`,
  `GameController.cs`; docs `SummonerClass.md`, `classes.md`, `design.md`, `planned-classes.md`.
- Full revised kit and architecture details are in `second-feedback-plan-detailed.md`; numbers are
  initial/tunable after playtest.
