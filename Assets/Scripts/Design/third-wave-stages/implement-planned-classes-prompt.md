# Implementation Prompt — Blade Charmer, Duelist, and Summoner

You are a senior Unity/C# engineer working in this repository. Implement the complete
planned **Blade Charmer**, **Duelist**, and **Summoner** classes, including every Tier 1
base skill, Tier 1 modifier, Tier 2 skill, and Tier 3 skill described in their organized
class documents. Add all three as playable classes and add **three additional class slots
to the class selection screen**, bringing the roster from 3 classes to **6 classes**.

Match the existing `RogueBoard` architecture and conventions. Inspect the actual current
files before editing; do not assume an earlier session's state. Preserve all existing
Shadowblade, Spellweaver, and Paladin behavior, skills, offers, and saved runs.

---

## 1. Required reading (source of truth)

Read these files completely before writing code. They are the authoritative specification
for names, rank values, prerequisites, exclusions, triggers, durations, and mechanics:

1. `Assets/Scripts/Design/ClassDesign/BladeCharmer.md`
2. `Assets/Scripts/Design/ClassDesign/Duelist.md`
3. `Assets/Scripts/Design/ClassDesign/Summoner.md`

Also read for context and existing conventions:

- `Assets/Scripts/Design/classes.md` — shared rules, earning rules, implemented class index
- `Assets/Scripts/Design/ClassDesign/Shadowblade.md`
- `Assets/Scripts/Design/ClassDesign/Spellweaver.md`
- `Assets/Scripts/Design/ClassDesign/PaladinClass.md`
- `Assets/Scripts/Design/planned-classes.md` — legacy Tier 1 Duelist notes; the organized
  `ClassDesign/Duelist.md` is canonical where they differ
- `Assets/Scripts/Design/third-wave-stages/blade-charmer-tier-2-3.md`
- `Assets/Scripts/Design/third-wave-stages/duelist-tier-2-3.md`
- `Assets/Scripts/Design/third-wave-stages/summoner-tier-2-3.md`
- `Assets/Scripts/Design/second-feedback-plan-detailed.md` (Stage 11 Summoner details)
- Existing implementation references:
  - `Assets/Scripts/Design/third-wave-stages/implement-tier-2-3-skills-prompt.md`
  - `Assets/Scripts/Design/third-wave-stages/T2-T3-implementation-guide.txt`
  - `Assets/Scripts/Design/Paladin-T2-T3-implementation-plan.txt`

The three `ClassDesign/` documents are canonical. Do not infer missing mechanics from skill
names. The numbers are design placeholders for simulation and tuning, but they are the
exact values to implement now. If a detail seems ambiguous, re-read the corresponding class
document and report any unresolved ambiguity rather than silently inventing a rule.

## 2. Current project files to inspect

Read the relevant existing files before editing:

- `Assets/Scripts/RogueBoard/Classes.cs` — `ClassDef`, `Classes.All`, class ID normalization
- `Assets/Scripts/RogueBoard/Skills.cs` — skill constants, definitions, helpers, modifiers,
  prerequisites, choice exclusions, offer generation
- `Assets/Scripts/RogueBoard/ClassScreen.cs` — scrolling class selection grid
- `Assets/Scripts/RogueBoard/Combat.cs` — `Battle` turn flow, attacks, damage, healing,
  shields, DoTs, statuses, lethal hooks, counters, end of round/battle
- `Assets/Scripts/RogueBoard/BattleShield.cs` — shared shield absorption and caps
- `Assets/Scripts/RogueBoard/HeroPower.cs` — stat caps, crit/dodge/shield/extra-attack stats
- `Assets/Scripts/RogueBoard/EffectsRegistry.cs` — effect definitions and combat snapshots
- `Assets/Scripts/RogueBoard/SkillTreeScreen.cs` — class skill tree rendering
- `Assets/Scripts/RogueBoard/Equipment.cs` — `CanUse`, gear pools, loadout/run gear apply
- `Assets/Scripts/RogueBoard/EquipmentScreen.cs` — loadout and inventory UI
- `Assets/Scripts/RogueBoard/LoadoutView.cs` — equipment slot display
- `Assets/Scripts/RogueBoard/RunRules.cs` — starting gear, reward pools, ShieldPower stats
- `Assets/Scripts/RogueBoard/SaveSystem.cs` / `GameData.cs` — saved class IDs and run data
- `Assets/Scripts/RogueBoard/GameController.cs` — menu class selection integration
- Existing class partials: `ShadowbladeTier23.cs`, `SpellweaverBattle.cs`,
  `SpellweaverTier23.cs`, `PaladinBattle.cs`, `PaladinTier23.cs`

Inspect any other partial `Battle` class or UI file that hooks into class behavior, skills,
equipment, shields, offers, effects, or turn flow. Follow existing patterns rather than
duplicating systems.

---

## 3. Scope and exact skill counts

Implement **180 new skill definitions** in total:

| Class | `classId` | Affinity | Base | Modifiers | Tier 2 | Tier 3 | Total | Tier 2 structure | Tier 3 structure |
|---|---|---:|---:|---:|---:|---:|---:|---|---|
| Blade Charmer | `blade_charmer` | Intellect | 10 | 20 | 20 | 11 | 61 | 5 pairs + 10 normal | 8 anchored + 3 generic |
| Duelist | `duelist` | Agility | 10 | 20 | 20 | 11 | 61 | 5 pairs + 10 normal | 7 anchored + 4 generic |
| Summoner | `summoner` | Intellect | 10 | 18 | 20 | 10 | 58 | 5 pairs + 10 normal | 6 anchored + 4 generic |
| **Total** | | | **30** | **58** | **60** | **32** | **180** | **15 pairs + 30 normal** | **21 anchored + 11 generic** |

- All Tier 2 and Tier 3 skills have **2 ranks (R1/R2)**.
- Base skills and modifiers have the rank counts listed in their class document (2 or 3
  ranks for bases; 1 or 2 ranks for modifiers, as specified).
- Do **not** add modifiers or upgrades to Tier 2 or Tier 3 skills.
- Keep all existing Tier 1–3 skills and modifiers for the implemented classes unchanged.

## 4. Class roster and class selection screen (6 slots)

Add three more class slots to the existing three-card class selection screen.

In `Classes.cs`:

- Append three `ClassDef` entries to `Classes.All`, in this order:
  1. `id = "blade_charmer"`, `name = "Blade Charmer"`, `affinity = Affinity.Intellect`
  2. `id = "duelist"`, `name = "Duelist"`, `affinity = Affinity.Agility`
  3. `id = "summoner"`, `name = "Summoner"`, `affinity = Affinity.Intellect`
- Give each a short, accurate description in the existing style.
- Set `canShield = true` for all three: each kit can generate shields, and shields use
  Shield Power / the shared shield rules. (Duelist still cannot equip off-hand items; see
  below.)
- Preserve `NormalizeId` and existing save compatibility. Keep the `class_3` → `paladin`
  migration. Do not rename existing class IDs or remove existing entries.

Class selection UI:

- Verify `ClassScreen.Build` renders all entries in `Classes.All`; it currently loops the
  roster dynamically in a scrolling grid. Ensure the screen now shows **6 class cards**
  (Shadowblade, Spellweaver, Paladin, Blade Charmer, Duelist, Summoner) with the selected
  state, descriptions, and scroll position working.
- Adjust card/grid/scroll sizing if needed so six cards fit the mobile safe area and remain
  scrollable; do not hardcode only three slots.
- Verify selecting each new class updates `meta.activeClass`, saves, persists across reload,
  and causes a new run to receive the correct `run.classId`.
- If any other UI uses the active class name, affinity, or class list, verify it handles the
  new classes without hardcoded three-class assumptions.

## 5. Duelist off-hand restriction

The Duelist cannot equip **any** off-hand item (no shield, off-hand weapon, or parrying
dagger). This is a class rule, not merely a description.

Implement and verify it across the equipment system:

- `Equipment.CanUse` / gear eligibility must reject `Slot.OffHand` items for the Duelist
  while still allowing other slots of matching affinity and all normal gear for the other
  classes.
- Starting/carried gear, permanent loadout application, soulbound gear, shop offers, boss
  gear rewards, chance-event gear, and any other gear pool must not give or apply an
  off-hand item to a Duelist run. Because those paths should use `Equipment.CanUse`/`Pool`,
  fix the shared eligibility logic rather than only patching one screen.
- `EquipmentScreen`, `LoadoutView`, and run equipment display must make the off-hand
  unavailable to the Duelist and prevent equipping an off-hand item there.
- Do not delete owned off-hand gear from the player's collection; it remains available to
  other classes. Unequip/ignore it for the active Duelist loadout/run.
- Existing saves with a Duelist run or loadout containing an off-hand item must be handled
  safely on load/apply.

## 6. Skill data and unlock rules (`Skills.cs`)

For every new skill:

- Add a stable snake_case ID constant. IDs must be unique across the entire `Skills` table
  and match the class document's skill name.
- Add its `SkillDef` to `Skills.All` with the exact `name`, `classId`, and `tier`.
- Match rank values and text to the class document exactly. Use `first`/`second`/`third`/
  `fourth` arrays as needed and `rankText` where qualitative rank differences are clearer.
  Ensure `Describe` produces correct, readable tooltips with no unreplaced placeholders.
- Set `trigger` only when the skill has a real trigger-chance percentage to highlight.
  Leave deterministic/round-based/attack-count triggers at `-1`.
- For Tier 1 modifiers, follow the existing modifier conventions (`requires` = base skill
  ID, `modifies` = base display name, base icon/tree placement). A modifier must not be
  offered until its base skill is owned.
- Tier 2 skills:
  - Must require the named Tier 1 anchor at max rank **and** all of that anchor's
    modifiers owned at rank 1+, using the existing `requiresMaxed` gate.
  - Choice-pair partners must set `excludes` (and matching reciprocal exclusion) exactly as
    listed in the class document.
  - Non-choice Tier 2 skills have no choice exclusion.
  - Tier 2 skills have no modifiers.
- Anchored Tier 3 skills:
  - Set `requiresMaxed` to the exact named Tier 2 skill from the class document.
  - Ensure choosing the prerequisite's mutually exclusive Tier 2 partner locks the
    anchored Tier 3 skill.
  - Tier 3 skills have no modifiers.
- Generic Tier 3 skills:
  - Leave `requiresMaxed` null/empty and use the existing generic Tier 3 fallback (any
    maxed Tier 2 skill with its required upgrades owned).
  - Do not invent extra anchors.

Choice-pair and prerequisite behavior must be verified end to end:

- `CanLearn` rejects an excluded partner.
- `LockReason` reports the owning skill that caused the exclusion.
- `IsOfferEligible`, `RollOffers`, `RollBossOffers`, `RefillOffers`, and any other offer path
  filter excluded skills.
- When one choice is learned while its partner is in pending offers, remove the ineligible
  partner and refill the offer slot using existing rules.
- An excluded skill never appears in future offers.
- Anchored Tier 3 skills are correctly locked/unlocked through the chosen Tier 2 branch.
- Existing implemented classes' choice pairs, prerequisites, and offers continue to work.

## 7. General combat implementation rules

Put new class behavior in new partial `Battle` files following the existing pattern, e.g.:

- `Assets/Scripts/RogueBoard/BladeCharmerBattle.cs` (and `BladeCharmerTier23.cs` if useful)
- `Assets/Scripts/RogueBoard/DuelistBattle.cs` (and `DuelistTier23.cs` if useful)
- `Assets/Scripts/RogueBoard/SummonerBattle.cs` (and `SummonerTier23.cs` if useful)

Keep shared changes in the existing shared files (`Combat.cs`, `BattleShield.cs`,
`HeroPower.cs`, `EffectsRegistry.cs`, `Skills.cs`, etc.) rather than moving unrelated
mechanics into the new class files. Avoid duplicate hooks, fields, or definitions. If you
add new C# files, ensure Unity `.meta` sidecars exist and the project compiles.

General requirements:

- Reuse existing shared paths for damage, healing, shields, effects, crits, defense,
  triggers, boss immunity, and logging. Do not bypass the shared shield rules.
- **Shields** always absorb at most 75% of each landed incoming hit (rounded down); the
  remaining 25% and any shortfall damage health. Respect Shield Power and the 2× max-HP
  shield cap. Check `BattleShield.cs` and use its shared add/absorb paths.
- Preserve the Skill Proc cap and the distinction between chance rolls and deterministic
  triggers. Only explicit trigger-chance mechanics get Skill Proc; attack/round counters and
  “every Nth” triggers must not secretly gain Skill Proc or double-trigger.
- Bosses respect existing immunity/execution rules. Do not invent boss exceptions unless
  the class document specifies them.
- Enforce all documented caps, durations, refresh-vs-stack rules, once-per-round/per-battle
  limits, target ordering, and “for the fight” persistence.
- Prevent recursive loops. Extra hits, extra attacks, ripostes, echoes, repeats, splash,
  summon actions, and free actions cannot recursively retrigger themselves unless the class
  document explicitly allows it.
- All mutable combat state must be battle-local (no static mutable state), initialized at
  battle start, and reset at battle end. Add/reset state in the appropriate start/reset/end
  hooks.
- Add clear, concise log lines and `Strike`/popup data consistent with existing classes
  where effects are visible.
- Preserve existing behavior for Shadowblade, Spellweaver, and Paladin.

---

## 8. Blade Charmer implementation notes

Implement the full Blade Charmer kit from `ClassDesign/BladeCharmer.md`.

Key mechanics:

- **Blade Cadence:** the normal main-hand attack alternates **Dagger Hail** → **Greataxe**
  → repeat. Extra attacks, second hits, and repeats use the current form and do **not**
  advance Cadence.
- **Dagger Hail:** native form conjures 3 daggers, each 35% attack. The first hits the
  primary target; remaining daggers hit other living enemies when possible, otherwise the
  primary again. `Dagger Fan` adds extra daggers.
- **Greataxe:** base 140% attack to the primary target; `Conjure Greataxe` replaces the
  percentage and adds defense ignore at each rank. Apply the documented interactions with
  `Titan's Swing`, `Cadence Mastery`, `Momentum Swing`, etc.
- **Orbiting Blades:** battle-local resource, base max **4** (increased by indicated
  modifiers/skills). Track generation, shatters/consumption, end-of-round orbit strikes
  when `Whirling Blades` is owned, `Blade Command` launches, overflow launches when
  `Grand Armory` is owned, and resets at battle end.
- Implement all Blade Ward interception/damage-reduction behavior, crit-to-blade generation,
  Hail of Knives, Mirror Ward lethal survival/shields, and all class skill interactions
  exactly as written. Respect caps on per-turn/per-round blade generation and launch
  recursion.
- Apply Blade Charmer modifiers and choice-pair legality, anchored Tier 3 gating, and
  generic Tier 3 fallback from the class document.

## 9. Duelist implementation notes

Implement the full Duelist kit from `ClassDesign/Duelist.md`.

Key mechanics:

- **Focus:** starts at 0 each battle, base max **6** (or modified cap), resets at battle
  end. Critical hits grant 1 Focus; specified skills make parries grant Focus or modify
  Focus gains/spending. `Duelist's Pledge` spends Focus for a Perfect Strike at its
  documented threshold; Perfect Strike is a guaranteed crit and counts as a crit for
  Flurry.
- **Parry / Riposte:** incoming-hit chance to negate the hit and make a riposte for the
  documented attack percentage. Ripostes are attacks: they can crit, trigger on-attack
  effects, and interact with the documented skills/choice branches. Ensure parry works with
  the existing incoming-hit pipeline and shield/defense handling without bypassing shared
  rules.
- **Blade Dance / Flurry / extra hits and attacks:** implement exact probabilities,
  damage percentages, per-turn caps, rank differences, recursion rules, and interactions
  (including Focus gain, crit triggers, defense shred, and multi-hit splash/repeat rules).
- **Control and defense:** implement stagger (skip next attack), blind (50% miss and the
  Duelist's documented crit bonuses), Vital Point low-HP crit/heal effects, Last Stand
  lethal trigger, and all choice-pair/Tier 3 mechanics.
- Enforce the **no off-hand item** restriction from section 5, including all gear/UI paths.
- Apply choice-pair exclusions and anchored/generic Tier 3 gates exactly.

## 10. Summoner implementation notes

Implement the full Summoner kit from `ClassDesign/Summoner.md`. This class requires
turn-flow changes because it has **no direct hero attack**.

Key mechanics:

- At the hero's attack step each round, the Summoner performs a **Summon action** instead
  of a normal basic attack. It never makes a direct hero basic attack, FollowUps, direct
  Counter, or direct-attack weapon procs. The hero still has HP, defense, speed, and is
  targeted by enemies normally.
- **Summon Phase:** once per round, after the hero's Summon action and before slower enemies
  (speed ≤ hero speed) and before DoT/regeneration; skip if dead. Active summons act in
  creation order, each performing one normal action plus documented extra actions. Stop the
  phase if no enemies remain. Extra actions repeat the summon's normal action independently.
- **Rotation:** fixed order `Call Spirit Wolf → Spark Wisp → Healing Totem → Stone Totem →
  Avatar of the Wild`, skipping unlearned entries. If no summon-producing skill is learned,
  the Summon action summons the innate fallback Spirit Wolf (35% attack, 3 rounds); learning
  Call Spirit Wolf replaces the fallback. Rotation index starts at the first learned entry
  each battle and is battle-local.
- **Active summons:** max **3**; adding a 4th fades the oldest first, then appends the new
  summon. Summons are untargetable autonomous allies with no HP, do not change enemy target
  selection or turn order, and fade/are removed at 0 duration. A newly summoned unit may
  act in that round's Summon Phase. After acting, each summon loses 1 round of duration and
  fades at 0. Base durations are in the doc.
- **Scaling:** follow the exact formulas in the class document. Offensive summon damage is
  `max(1, round(max(1, attack - target.defense) * percent / 100))`, with AoE multiplied by
  the existing Area multiplier. Support heal/shield is
  `max(1, round(attack * percent / 100))` with no defense subtraction. Apply `Feral Bond`
  and `Totem Mastery` category multipliers before rounding. Summon damage goes through
  `Battle.Damage` as `Tick`: cannot miss or crit, does not trigger hero on-attack weapon
  procs or lifesteal, still receives target vulnerability multipliers. No defense-ignore
  unless a skill explicitly says so.
- **Categories/triggers:** implement minions vs totems, Rite of the Hunt Summon-action
  counting (not landed attacks), Rite wolf add/cap/fade rules, Hunter's Rhythm, fade order
  (`Spirit Feast` heal with log/popup only when restored > 0; `Spirit Burst` 50% attack AoE
  through Damage; then fade-triggered action upgrades), `Ancestral Guard` reduction timing
  after gear Damage Reduction and before the shared shield split, capped at 40%, and all
  documented once-per-round/turn/battle limits.
- Implement extra action ordering (e.g., `Endless Hunger` and stored actions), marks such as
  Spark Mark, choice branches, and anchored/generic Tier 3 behavior exactly.
- Reset active summons, rotation index, Rite counter, stored actions, marks, and all other
  summon state at battle end/start.

---

## 11. Status display, UI, and logging

- Extend `EffectsRegistry` with effect definitions entries and `ForEnemy`/hero snapshot
  support for every new visible resource, buff, debuff, mark, and summon state needed by
  the three classes. Follow the existing placeholder color/glyph style.
- Use unique effect IDs where meanings differ from existing statuses; do not collide with
  existing effect IDs or confuse saved data. Combat effects should be replayed from
  snapshots in logs.
- Update `SkillTreeScreen` if needed so all 6 classes display correctly: 10 bases, their
  modifiers, Tier 2 skills, and Tier 3 skills, including tier labels, lock reasons, and
  choice exclusions, with no null-reference errors when skills are locked, excluded, or
  missing optional info. Ensure horizontal/vertical scrolling handles 10 base columns.
- Verify `ClassScreen` shows all 6 class cards and the off-hand slot is visibly/functionally
  restricted for Duelist in equipment UI.
- Update `EffectsRegistry`/log snapshots and any status-clearing paths so new battle-local
  effects do not leak between fights.

## 12. Implementation order

1. Read the authoritative docs and inspect current code/state.
2. Add class roster entries and verify six-card class selection; add Duelist off-hand
   restriction in shared gear eligibility/UI.
3. Add all 180 skill definitions, IDs, modifiers, tier gates, choice exclusions, and
   tooltip text; verify offer behavior.
4. Implement Blade Charmer state, hooks, attacks/cadence/orbit mechanics, and all skills.
5. Implement Duelist Focus/parry/riposte/extra-hit/control mechanics and all skills.
6. Implement Summoner Summon action, Summon Phase/rotation/summons/fade mechanics and all
   skills, including the no-direct-attack turn-flow branch.
7. Add EffectsRegistry/snapshot/log/UI support and reset logic.
8. Update documentation status after implementation is verified (see section 14).
9. Compile and run the verification checklist.

---

## 13. Verification checklist

Before finishing, verify:

- **Roster/UI:** `Classes.All` contains all 6 classes in order; class selection screen shows
  6 cards; selection persists; starting a run uses each new class ID; existing saves and
  `class_3` → `paladin` migration still work; no hardcoded 3-class behavior remains.
- **Duelist off-hand:** no off-hand item can be equipped, offered, rewarded, carried, or
  applied to a Duelist run from any path; owned off-hand items remain intact for other
  classes; UI reflects the restriction.
- **Skill counts:** 10 base + 20/20/18 modifiers + 20 Tier 2 + 11/11/10 Tier 3 for the three
  classes, totaling 180 new definitions; all IDs unique; all values/descriptions match the
  class docs.
- **Gating:** every Tier 2 skill requires its named maxed Tier 1 anchor plus all anchor
  modifiers; every anchored Tier 3 requires its exact named maxed Tier 2 and is blocked by
  the mutually exclusive partner; generic Tier 3 uses the existing any-maxed-Tier-2
  fallback; no T2/T3 modifiers exist.
- **Choice pairs:** all 5 pairs per class enforce reciprocal exclusion in learning, lock
  reasons, offer eligibility, all offer generation paths, and pending-offer cleanup.
- **Class mechanics:** Blade Cadence/forms/orbit/overflow/window/caps match; Duelist
  Focus/parry/riposte/Perfect Strike/extra-hit/control mechanics match; Summoner rotation,
  max-3 fade, Summon Phase ordering, no direct attack/FollowUps/Counter, scaling formulas,
  fade resolution order, Rite counting, and durations match.
- **Shared rules:** shields obey 75/25 rounding, Shield Power, and 2× max-HP cap; healing
  and overheal use shared paths; Skill Proc cap unchanged; deterministic triggers do not
  gain proc chance; boss immunity/execution rules respected; no infinite recursion; all
  battle state resets at battle end; no static mutable state.
- **Display:** all new visible statuses/resources/marks/summons appear in
  `EffectsRegistry`/snapshots/logs; SkillTreeScreen renders all new skills for all classes
  without exceptions; logs are clear.
- **Build:** project compiles with no new errors/warnings. Run the available compile check
  (Unity batch mode or `dotnet build Assembly-CSharp.csproj`) and report the result. If a
  compile check cannot run, state that clearly.

## 14. Documentation update after verification

Only after the code is implemented and verified, update the design documentation status
without changing the designed skill numbers:

- In `ClassDesign/BladeCharmer.md`, `Duelist.md`, and `Summoner.md`, change the status
  metadata/heading from planned/design-only to implemented and reference the new class code
  files. Keep the tables and mechanics intact.
- Update `Assets/Scripts/Design/classes.md` to list the three classes and their class docs
  under implemented classes (and remove them from planned docs), reflecting the 6-class
  roster.
- Update `Assets/Scripts/Design/planned-classes.md` and the source planning-doc banners so
  they no longer describe these three as unimplemented; leave Juggernaut, Ironclad,
  Chronomancer, and other unrelated planned concepts untouched.
- Preserve existing `.meta` files and parent folder conventions for any new Markdown/C#
  files.

## 15. Final report

When done, report:

1. Summary of the implementation for each class.
2. Changed/created files.
3. Exact skill counts validated.
4. Class-selection and Duelist off-hand verification.
5. Compile/build and any manual verification results.
6. Any design ambiguity or discrepancy you encountered and how you resolved it.
