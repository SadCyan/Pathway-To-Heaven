# Stage 9 — Boss Reward Choice

Approved 2026-12-29; final plan only (no code/assets). Builds on Stage 1.5 item-level rules and the
existing skill, reward, and boss flows.

### 9.1 Trigger, timing, and ordering

- Trigger after **every** boss victory (lap divisible by 7, `Combat.IsBossLap`), inside/after
  `RunRules.BossFight` when `Combat.Fight` returns true. Keep existing rewards: lap-scaled gold
  (100 base), +5 essence, boss XP (50 + 10 per extra enemy); existing log line remains. Defeat
  returns before setting any pending reward.
- Generate the boss reward state immediately on victory and mark it pending before lap completion
  boost is shown. Existing `Advance` then sets `boostPending` and logs lap completion; both may be
  pending simultaneously. Resolve boss reward **before** the lap reward boost.
- `RunRules.Waiting` includes the boss pending flag so rolling/auto-roll is blocked and saves cannot
  skip the choice. Closing the app/reloading while pending must reopen the same state (offers are
  persisted, no reroll).
- `ShowPending` priority (after shop): boss reward → pending item reward (`rewardItem`) → lap
  boost → pending event → level-up skill offers → normal buttons. (Placing `rewardItem` before
  boost ensures gear chosen at the boss is handled before the lap reward; existing single-pending
  flows are unaffected.)
- Level-up offers generated from boss XP (`GainXp` → `OfferSkills`) remain in `run.skillOffers` and
  are handled after boss reward + boost; picking a boss skill never consumes `levelsPending`. If
  the boss pick also appears in `run.skillOffers` and is now at MaxLevel, that ineligible offer is
  pruned/refilled without changing the number of level-up choices owed.

### 9.2 Data and rules

Add to `RunData` (serialized, normalized on load):

```csharp
public bool bossRewardPending;                    // waiting for skill-or-gear branch
public List<string> bossSkillOffers = new List<string>(); // generated once at boss victory
```

- **Class-specific skill offer generation:** add `Skills.RollBossOffers(RunData run, Random rng)`
  using level-up eligibility but a **new-skills-first** rule, separate from the level-up
  `RollOffers` mix (which is unchanged):
  - fresh pool: unowned class skills with `requires`/`needs` satisfied;
  - upgrade pool: owned class skills below `MaxLevel`;
  - fill up to 3 distinct offers from the fresh pool first; only when fewer than 3 unlearned
    skills remain, fill the remaining slots from the upgrade pool. No upgrade is offered while 3
    fresh skills are available.
  - only `classId == run.class`; persist exactly the generated list.
  - If no skill is eligible (all mastered / nothing available), the skill branch is disabled with
    a readable caption (`All Skills Mastered`), gear remains available.
- **Choosing a skill:** `RunRules.TakeBossSkill(SaveData save, string skillId)` validates
  `bossRewardPending` and membership in `bossSkillOffers`, calls `Skills.Learn(run, skillId)`
  (rank 1 or +1 rank, respecting MaxLevel), clears pending + offers, logs e.g.
  `Boss reward: {skill name} learned/upgraded.` (optional log; do not add duplicate popup), then
  saves and `ShowPending`. Does not consume `run.levelsPending` and does not clear unrelated
  level-up offers. If the picked skill also appears in `run.skillOffers` (from boss XP) and is
  now at MaxLevel, prune that now-ineligible offer and refill the level-up offer set if empty so
  no level-up choice is wasted.
- **Choosing gear:** `RunRules.TakeBossGear(SaveData save)` rolls one random class-appropriate
  item of **Epic or Legendary**:
  - rarity roll: 85% Epic / 15% Legendary by default (centralized tunable constants); pool is
    `Equipment.Pool(rarity, run.classId)` (Standard + matching affinity), excluding nothing for
    ownership/stars; if a pool is empty fall back to the other allowed rarity, then to any allowed
    rarity with a class-appropriate item.
  - item level: `Equipment.ClampLevel(run.lap)` (boss lap; do not use `Position`/next lap). Store
    into existing `run.rewardItem` / `run.rewardLevel`; clear `bossRewardPending` and
    `bossSkillOffers`; save before showing. The existing reward popup handles `Equip` (wear + add
    to loot at that level; soulbound replacement rules apply) or `Sell For` (lap-scaled sell price).
  - Roll deterministically from run state (e.g. a helper `BossGearRandom(run)` seeded from
    `run.seed`, `run.turn`, `run.lap` plus a fixed salt) so closing the app before resolving did
    not create offers, and closing after branch selection cannot reroll the same item. No reroll
    button. Item is only generated when the player picks the Gear branch.
- **Defeat/abandon cleanup:** clear `bossRewardPending = false` and `bossSkillOffers.Clear()` in
  `CheckDefeat`; new/abandoned run uses fresh `RunData`. Normalize null lists on load
  (`GameController.Start`).
- **No boss rewards on non-boss fights** including bounties/ambushes/night battles.

### 9.3 UI (portrait, mobile-safe)

- New boss reward popup (reuse `GameController.Popup`/`PopupButton` styling, no new art):
  - Title `BOSS DEFEATED` / subtitle `Choose a reward` (fits 16:9–21:9 safe areas; scroll only if
    needed).
  - Two large stacked choice buttons:
    1. `Class Skill` with subline showing class name / "Choose 1 of up to 3" (disabled + `All Skills
       Mastered` when no offers).
    2. `Epic+ Gear` with subline `Random Epic or Legendary <class> item`.
  - Tapping `Class Skill` opens a skill-offer popup listing the up to 3 offers using the existing
    `SkillCaption` format (name, `[NEW]`/`Rank N`/`modifies ...`, description with trigger chance
    formatting) plus a `Back` button returning to the two-choice boss popup (no reroll; offers stay
    the same). Choosing one resolves the reward and calls `ShowPending`.
  - Tapping `Epic+ Gear` rolls the item and immediately opens the existing reward popup
    (`Equip` / `Sell For`); after resolution `ShowPending` shows the lap boost.
  - Title/description text wraps/fits; popup height stays within the safe area on 16:9; scrollable
    if a narrow aspect/small screen needs it. All buttons large touch targets.
- Popups close cleanly on `Main Menu` (active run + pending state preserved) and reopen identically
  from `Continue Run` via `ShowPending`.

### 9.4 Files / verification

Files: `GameData.cs`, `RunRules.cs` (`BossFight`, `CheckDefeat`, new methods, `ShowPending`
priority in `EventPopups.cs`/`GameController.cs`), `ChanceEvents.cs` (`RunRules.Waiting` partial is
in this file), `Skills.cs` (`RollBossOffers`, offer pruning/refill helper), `Shop.cs` (rarity roll
helper if needed), `EventPopups.cs`, `GameController.cs` (startup normalization, boss popup +
handlers), docs (`design.md`, `classes.md` if boss reward flow documented).

Verification:

- Every boss victory on lap 7, 14, 77 etc. shows the two-branch choice; no boss reward for normal
  fights; defeat/abandon never leaves a pending reward.
- Skill branch offers only current class skills, respects prerequisites/needs and max ranks, shows
  up to 3; all eligible unlearned skills are offered before any upgrades; upgrades appear only to
  fill slots when fewer than 3 unlearned skills remain; selecting learns/upgrades exactly once;
  all-mastered disables branch cleanly; level-up offers from boss XP remain after boss
  reward/boost and are not consumed.
- Gear branch produces only Epic/Legendary, class-appropriate, at boss-lap level; existing reward
  popup Equip/Sell works including soulbound replacement/loot tracking; selecting gear before boost
  shows gear then boost (priority verified); reloading before/after each choice preserves offers
  and the rolled item (no reroll).
- Popup fits 16:9–21:9 safe areas; no overlap with notches/rounded corners; Main Menu/Continue
  closes and reopens the same pending choice.
- Works for all current classes and Summoner once Stage 11 is present.
