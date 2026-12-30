# Second Feedback Plan

Review of the remaining items in `second_feedback.txt` against the current `RogueBoard` code. This is
a planning document only; it does not change code or assets. Approved Stages 8, 9 and 10 are
extracted to `stages/`; each remaining stage is presented for approval before extraction.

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
- **77-lap checkpoints:** `RunRules.StartLap(meta)` was fixed at 1, though `StartRun(save, seed,
  startLap)`, `NewHero(meta, startLap)`, and `Equipment.Apply(meta, run, startLap)` already accepted
  an arbitrary start lap. Approved Stage 10 adds checkpoint storage/unlocking, the inline main-menu
  start-point selector, and explicit start-lap starts.
- **Summoner:** no Summoner class, skills, summons, or battle entity system exists. `Combat` is
  hero-versus-enemies with battle-local skill partials (`PaladinBattle.cs`,
  `SpellweaverBattle.cs`); `BattleStage` and `TurnLog` render/replay combat.

## Proposed stages

- **Stage 11 — Summoner (Intellect) class.** Add the Summoner to the class roster with totems,
  minions, automatic Summon Phases, and a full 10-base-skill + modifier kit.

Stage 11 will integrate with the extracted Stage 9 boss skill offers once Summoner skills exist.

## Finalized stages

Approved stages live in their own files:

- [Stage 8 — Shield 75/25 Rework](stages/stage-8-shield-rework.md)
- [Stage 9 — Boss Reward Choice](stages/stage-9-boss-reward-choice.md)
- [Stage 10 — 77-Lap Checkpoints and Start-Point Selection](stages/stage-10-checkpoints.md)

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
