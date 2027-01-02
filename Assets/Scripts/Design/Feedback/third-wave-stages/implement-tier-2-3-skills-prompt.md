# Implementation Prompt — Tier 2 & 3 Class Skills

You are a senior Unity/C# engineer working in this repository. Implement the complete Tier 2 and Tier 3 skill slates for Shadowblade, Spellweaver, and Paladin.

## Required reading (source of truth)

Read these design files completely before writing code:
- `Assets/Scripts/Design/third-wave-stages/shadowblade-tier-2-3.md`
- `Assets/Scripts/Design/third-wave-stages/spellweaver-tier-2-3.md`
- `Assets/Scripts/Design/third-wave-stages/paladin-tier-2-3.md`

Read these implementation files to match existing architecture and conventions:
- `Assets/Scripts/RogueBoard/Skills.cs` — skill definitions, tier gating, offers, modifiers
- `Assets/Scripts/RogueBoard/Combat.cs` — turn flow, attacks, DoT, dodge/counter, shields, hooks
- `Assets/Scripts/RogueBoard/SpellweaverBattle.cs` — Arcane stacks, shields, spells, Telekinesis
- `Assets/Scripts/RogueBoard/PaladinBattle.cs` — barriers, heals, Consecration, Retribution
- `Assets/Scripts/RogueBoard/HeroPower.cs` — caps, crit/dodge/shield stats, SkillProc
- `Assets/Scripts/RogueBoard/EffectsRegistry.cs` — combat icon/status registry and snapshots
- `Assets/Scripts/RogueBoard/SkillTreeScreen.cs` — tier/prerequisite display
- `Assets/Scripts/Design/classes.md` and `ClassDesign/Paladin.md` — existing Tier 1 behavior

Do not edit the design documents. Design docs win for new behavior; preserve existing Tier 1 behavior unless a new hook requires a compatible extension.

## Scope

Add **92 new skills**:
- **Tier 2:** 60 total — 20 per class, with 10 choice-node skills in 5 mutually exclusive pairs per class and 10 normal skills per class.
- **Tier 3:** 32 total — Shadowblade 10, Spellweaver 11, Paladin 11.
- All new skills have **2 ranks (R1/R2)** unless a design doc says otherwise.
- Do **not** add modifiers/upgrades to Tier 2 or Tier 3 skills.
- Keep existing Tier 1 skills, modifiers, offers, and saved runs working. New skills are referenced by new IDs; no save-schema migration should be needed.

## 1. Skill definitions (`Skills.cs`)

For every new skill:
- Add a stable snake_case ID constant and a `SkillDef` in `Skills.All`.
- Set `name`, `classId` (`shadowblade` / `spellweaver` / `paladin`), `tier` (`2` or `3`), and `first`/`second` arrays with the exact R1/R2 values from the class doc.
- Keep `modifies == null`; new skills are not modifiers. Ensure `IsModifier` remains false.
- Use the existing `Describe` formatting contract: `{0}`, `{1}`, `{2}` must match the numbers array. Set `trigger` only when the skill has a real trigger-chance number; leave deterministic/round-based skills at `-1` so tooltips do not show a fake proc chance.
- Tier 2 gate: set `requiresMaxed = new[] { anchorId }` for the named Tier 1 anchor in the doc.
- Anchored Tier 3 gate: set `requiresMaxed = new[] { namedTier2Id }` exactly as listed in the class doc's **Tier 3 gating summary** (6 Shadowblade, 4 Spellweaver, 5 Paladin).
- Generic Tier 3 gate: leave `requiresMaxed` null/empty so the existing Tier 3 fallback requires any maxed Tier 2 skill plus all its upgrades.
- Do not invent extra anchors or add any new Tier 2/Tier 3 modifiers.

## 2. Choice-node mutual exclusion

Extend `SkillDef` with a partner/exclusion field (e.g. `excludes`) for the 5 pairs per class.

Required behavior:
- `CanLearn` returns false if any excluded partner is owned at rank 1+.
- `LockReason` reports `Excluded by [chosen skill]` for excluded nodes.
- Pending/rolled offers must never contain an excluded partner. Enforce in `IsOfferEligible` and all offer paths (`RollOffers`, `RollBossOffers`, `RefillOffers`). When a choice node is learned, remove newly ineligible partners from pending offers and refill slots using existing offer rules.
- Anchored Tier 3 skills follow their chosen branch: if the player owns a choice-node partner that excludes the anchor, the T3 is locked as well. The docs call out these cases in the implementation checklists.
- `SkillTreeScreen` should display tier, lock reason, and choice exclusion without crashing.

## 3. Combat implementation

Implement all effects/triggers exactly as written in the three class docs. Put state on the existing `Battle` partial classes; never use static mutable combat state.

### Shared rules to preserve
- Use existing shared paths: `Damage`, `OverTime`, `Heal`, `AddShield`, `AddShieldAmount`, `GainStacks`/`SpendStacks`, `Proc`/`SkillRoll`, `CanStop`, `Area`, crit calculations, and defense mitigation.
- Shield rule: barrier absorbs at most 75% of each landed incoming hit; at least 25% always reaches health. Respect Shield Power and the 2× max-HP shield cap.
- Skill-proc chance remains capped at +50%. Only explicit trigger-chance rolls use `Proc`/`SkillRoll`; deterministic “every Nth attack/round” triggers must not secretly gain Skill Proc or double-trigger from repeats.
- Bosses ignore execution/instant kills and follow existing stun/freeze/push immunity (`CanStop`/`LostTurn`). Do not bypass boss immunity unless a skill explicitly says so.
- Avoid recursive loops: repeats, echoes, shadows, splash, explosions, free casts, and extra attacks cannot recursively retrigger the same effect unless the doc explicitly allows it. Track once-per-round/per-battle flags where specified.
- Reset all new battle state at battle end/start (`EndBattle`, `PaladinReset`, and existing battle initialization).

### Class-specific files
- Put Shadowblade new state and hooks in `Combat.cs` or a new `ShadowbladeBattle.cs` partial if cleaner. Add per-enemy state to `Enemy` where needed (marks, defense shred, stacks, etc.).
- Put Spellweaver additions in `SpellweaverBattle.cs` or a new `SpellweaverTier23.cs` partial.
- Put Paladin additions in `PaladinBattle.cs` or a new `PaladinTier23.cs` partial.
- Add hooks in the correct turn phase: battle start, round start, hero attack/swing, landed hit, miss/dodge/counter, crit, spell cast/trigger, shield gain/absorb/break, heal/overheal, health damage, control apply/end, DoT tick, enemy death, lethal damage, end of round. Match wording in the docs (for example “turn attack” excludes counters; “spell” means Fireball/Chain Lightning/Frost Nova per Spellweaver doc).
- Respect documented caps, durations, refresh-vs-stack rules, and “for the fight” persistence.
- Add concise log lines and `Strike`/popup data where existing systems expect them.

## 4. Status display

Extend `EffectsRegistry` with entries and snapshots for all new visible statuses/tokens (for example Chilled, Shocked, Mana Burn, Elemental Marks/Harmony/Mimicry, Bleed/Poison marks already exist, Guilty, Dawnburn, Vengeful, Zeal, Penance, Radiance, Charge, Trance, Crusade, Momentum, Echoes, Contract). Follow existing placeholder-color/glyph style. Update `ForEnemy` and `SnapshotHero` so active effects appear on bars/log replay. Do not add icons to saved data.

## Implementation order

1. Data model: add all 92 definitions, choice partners, tier gates; update `CanLearn`, `LockReason`, offer filtering.
2. Shadowblade: state, hooks, all 20 T2 + 10 T3, combos sanity.
3. Spellweaver: state, hooks, all 20 T2 + 11 T3, Arcane/shield/spell interactions.
4. Paladin: state, hooks, all 20 T2 + 11 T3, barrier/heal/Dawnburn/Zeal/Radiance interactions.
5. EffectsRegistry/log/UI integration and cleanup.
6. Compile and verify.

## Verification checklist

Before finishing, verify:
- Counts are exact: 60 Tier 2 (5 choice pairs + 10 normal per class) and 32 Tier 3 (10/11/11).
- All IDs are unique; all 92 definitions have classId, tier, 2 ranks, correct values/text.
- Tier 2 cannot be offered until its anchor is max rank and all anchor modifiers are owned at rank 1+.
- Generic Tier 3 unlocks from any maxed Tier 2 + all upgrades; anchored Tier 3 requires its exact named T2 and is locked if its choice-node anchor is excluded.
- Choice nodes: owning one excludes and removes the partner from all offers and lock reasons; pending offers are cleaned up.
- Every documented combo can be assembled without owning both halves of any choice pair; anchored T3 requirements are satisfied by the listed combos.
- Shields obey 75/25; healing/overheal paths use `Battle.Heal`; SkillProc cap unchanged; no infinite trigger/extra-attack loops; boss immunity/execution rules respected.
- All new statuses show in logs/effect snapshots; no null references when a T2/T3 is picked alone without its thematic base skills (generic T3 docs specify fallbacks where needed).
- Project compiles with no new errors/warnings introduced; existing Tier 1 behavior and saves still work.

When done, report changed files, build/verification results, and any design ambiguity you had to resolve. Do not modify the three design docs.
