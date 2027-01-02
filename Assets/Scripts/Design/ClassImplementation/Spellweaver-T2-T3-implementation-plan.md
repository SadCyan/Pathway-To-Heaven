# Spellweaver Tier 2 / Tier 3 Implementation Plan
## Handoff for a fresh Unity implementation session

## Objective

Implement the Spellweaver's complete Tier 2 and Tier 3 combat abilities in the Unity Mobile Game project, using the current Checkpoint 1 skill definitions and the Spellweaver design document as the source of truth.

**Scope:** 20 Tier 2 skills and 11 Tier 3 skills (31 total), each with R1/R2 behavior. Do not reimplement the already-completed Checkpoint 1 unlock/data work unless inspection shows it is missing or incorrect.

The implementation should follow the same general architecture used for the completed Shadowblade Part B work, but must not copy Shadowblade-specific mechanics or state.

## Important source limitation

The current handoff context includes `classes.md`, the implementation guide, and the Checkpoint 1 archive containing `Skills.cs`. It does **not** include the authoritative `spellweaver-tier-2-3.md` design document. The skill descriptions and numeric rank values below are transcribed from the Checkpoint 1 `Skills.cs` definitions and are useful as an implementation inventory, but they do not replace the design document.

**Before coding, locate and read `Assets/Scripts/Design/third-wave-stages/spellweaver-tier-2-3.md` completely.** If it is not present in the new session's files, ask the user for it. Do not invent missing durations, stacking rules, edge cases, targeting rules, or interactions. Resolve any differences between the design document and the current `Skills.cs` descriptions in favor of the design document, then update definitions only if the design document requires it.

Also read:
- `Assets/Scripts/Design/classes.md`
- `T2-T3-implementation-guide.txt` / the original implementation prompt, if available

## 1. Establish the actual starting state

Do not assume the current working copy matches the prior session.

1. Inspect the complete `Assets` tree and locate all `Battle` partial classes and Spellweaver-related files.
2. Inspect these files in full:
   - `Assets/Scripts/RogueBoard/Skills.cs`
   - `Assets/Scripts/RogueBoard/Combat.cs`
   - `Assets/Scripts/RogueBoard/SpellweaverBattle.cs`
   - `Assets/Scripts/RogueBoard/HeroPower.cs`
   - `Assets/Scripts/RogueBoard/EffectsRegistry.cs`
   - `Assets/Scripts/RogueBoard/SkillTreeScreen.cs`
   - Any other partial `Battle` class that owns round, damage, shield, control, DoT, healing, or death logic.
3. Verify the Checkpoint 1 definitions exist for all 31 Spellweaver skills below, including IDs, tier, class, rank arrays, prerequisites, and exclusions.
4. Verify the latest Shadowblade Part B changes are present in `Combat.cs` and `EffectsRegistry.cs`. The prior session delivered:
   - `Combat.cs`
   - `EffectsRegistry.cs`
   - `ShadowbladeTier23.cs`
   Do not overwrite or regress those changes.
5. Check for pre-existing Spellweaver Tier 2/3 hooks or partial implementations. Avoid duplicate fields, methods, status keys, and event hooks.
6. Record the actual baseline and any compile errors before editing.

## 2. Spellweaver skill inventory

The following list reflects the Checkpoint 1 `Skills.cs` descriptions and rank arguments. Confirm every item against the authoritative Spellweaver design document before implementation.

### Tier 2 — 20 skills

| ID | Skill | Checkpoint 1 R1 / R2 values | Required behavior represented in definition |
|---|---|---|---|
| `conflagration` | Conflagration | `first: 10/12`, `second: 18/20` | Burning enemies take +10/12% damage from the player. When a Burning enemy dies, it explodes for 18/20% of its max HP to all other enemies and ignites them for 1 turn. Requires maxed Fireball; excludes Icicle. |
| `icicle` | Icicle | `first: 3/2`, `second: 70/100` | Every 3/2 landed attacks, hurl an icicle at the target for 70/100% attack and Chill it for 2 turns. Requires maxed Frost Nova; excludes Conflagration. |
| `flashpoint` | Flashpoint | `first: 40/70`, `second: 1/2` | When Fireball hits a Burning enemy, consume remaining Burn and deal all remaining Burn damage instantly plus 40/70% attack as Fire damage. On kill, spread Burn to 1/2 other enemies for 2 turns. Requires maxed Fireball; excludes Hypothermia. |
| `hypothermia` | Hypothermia | `first: 25/35` | Enemies that were Frozen, Stunned, or Pushed deal 25/35% less damage for 2 turns after control ends. Requires maxed Frost Nova; excludes Flashpoint. |
| `arcane_ritual` | Arcane Ritual | `first: 3/2`, `second: 50/75` | At round start every 3/2 rounds, cast learned Fireball and Chain Lightning at 50/75% power, regardless of trigger rolls. Requires maxed Arcane Buildup; excludes Simulacrum. |
| `simulacrum` | Simulacrum | `first: 50/75` | The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at 50/75% power. Requires maxed Arcane Buildup; excludes Arcane Ritual. |
| `mana_burn` | Mana Burn | `first: 2/3`, `second: 10/15`, `third: 10/15` | Overcharged attacks apply Mana Burn for 2/3 turns: target takes +10/15% spell damage and deals 10/15% less damage. Requires maxed Overcharge; excludes Focused Casting. |
| `focused_casting` | Focused Casting | `first: 20/30` | If the player took no health damage from enemies last round, attacks and spells deal +20/30% this round. Requires maxed Mana Siphon; excludes Mana Burn. |
| `event_horizon` | Event Horizon | `first: 15/25`, `second: 60/100`, `third: 1/2` | Frozen, Stunned, or Pushed enemies take +15/25% damage from the player. When control ends, deal 60/100% attack to the enemy and gain 1/2 Arcane stacks. Requires maxed Telekinesis; excludes Spellbreak. |
| `spellbreak` | Spellbreak | `first: 4/3`, `second: 10/15` | Every 4/3 landed attacks Silence the target for 1 turn; Silenced enemies take +10/15% spell damage. Requires maxed Telekinesis; excludes Event Horizon. |
| `spell_echo` | Spell Echo | `first: 6/9`, `second: 18/27` | Each successful skill-trigger roll grants 1 Arcane stack and +6/9% damage this round, up to 3 triggers (+18/27%). Requires maxed Arcane Buildup. |
| `stormwell` | Stormwell | `first: 2/3` | Chain Lightning grants a shield equal to 2/3% max HP per enemy struck and 1 Arcane stack per enemy struck, once per trigger. Requires maxed Chain Lightning. |
| `reactive_ward` | Reactive Ward | `first: 25/40` | When the player's shield absorbs damage from a hit, gain 1 Arcane stack and deal 25/40% attack to the attacker. Requires maxed Arcane Shield. |
| `explosive_rune` | Explosive Rune | `first: 70/100`, `second: 1/2` | Fireball brands its target for 2 turns. On brand expiration or target death, detonate for 70/100% attack to all other enemies and Burn them for 1/2 turns. Requires maxed Fireball. |
| `prismatic_infusion` | Prismatic Infusion | `first: 3/2`, `second: 2/3` | Every 3/2 landed attacks apply a random Elemental Mark for 2/3 turns: Fire (Burning), Frost (Chilled), or Lightning (Shocked). Requires maxed Elemental Surge. |
| `elemental_attunement` | Elemental Attunement | `first: 30/50` | First spell cast each round deals +30/50% damage and applies its matching mark for 2 turns: Fireball → Burning, Chain Lightning → Shocked, Frost Nova/Icicle → Chilled. Requires maxed Arcane Buildup. |
| `glacial_aegis` | Glacial Aegis | `first: 20/30`, `second: 10/15` | When shield absorbs a hit, Chill attacker for 2 turns (3 at R2). Chilled enemies deal 20/30% less damage and take +10/15% from Frost effects. Requires maxed Arcane Shield. |
| `blood_of_the_arcane` | Blood of the Arcane | `first: 3/2`, `second: 2/3` | First spell cast each round costs 3/2% max HP (cannot reduce player below 1 HP) and grants 2/3 Arcane stacks. Requires maxed Arcane Buildup. |
| `aetherflow` | Aetherflow | `first: 1/2`, `second: 40/60`, `third: 5/8` | Healing received grants 1/2 Arcane stacks once per round; overheal becomes a shield equal to 40/60% of excess, capped at 5/8% max HP per round. Requires maxed Mana Siphon. |
| `time_slip` | Time Slip | `first: 3/2`, `second: 1/2` | Every 3/2 rounds, at round start gain one extra attack this round and 1/2 Arcane stacks. Requires maxed Overcharge. |

### Tier 3 — 11 skills

| ID | Skill | Checkpoint 1 R1 / R2 values | Required behavior represented in definition |
|---|---|---|---|
| `arcane_singularity` | Arcane Singularity | `first: 3/2`, `second: 20/30` | Every 3/2 rounds, when max Arcane stacks are reached, next landed attack discharges all stacks. Create a pool of 20/30% attack per stack, split evenly across all living enemies, then regain half the stacks rounded down. |
| `cinderstorm` | Cinderstorm | `first: 40/60`, `second: 1/2`, `third: 25/40` | Fireball also hits all other enemies for 40/60% of its damage and ignites them for 1/2 turns; all Burn damage dealt is increased by 25/40%. Requires maxed Conflagration. |
| `absolute_zero` | Absolute Zero | `first: 3/5`, `second: 40/60` | Freeze/Stun/Push last +1 turn (boss immunity still applies). Controlling at least one enemy grants a 3/5% max HP shield once per round. Controlled enemies that die shatter for 40/60% attack to all other enemies. |
| `frostbound_heart` | Frostbound Heart | `first: 3/2`, `second: 25/40`, `third: 30/50` | At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every 3/2 rounds). Frozen enemies take +25/40% damage from player and shatter for 30/50% of max HP on death to all other enemies. |
| `meteor_fall` | Meteor Fall | `first: 4/3`, `second: 80/120`, `third: 50/75` | Every 4/3 rounds, meteor hits all enemies for 80/120% attack and Burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at 50/75% power. Requires maxed Flashpoint. |
| `mana_font` | Mana Font | `first: 5/8`, `second: 2/3` | Arcane stack cap +5/8; gain 2 Arcane stacks at round start; when stacks are spent, keep 2/3 stacks. |
| `living_spellbook` | Living Spellbook | `first: 3/2`, `second: 50/75` | Summon an arcane familiar at battle start. It casts learned Fireball or Chain Lightning every 3/2 rounds at 50/75% power. |
| `elemental_harmony` | Elemental Harmony | `first: 40/60`, `second: 3/4`, `third: 5/8` | While at least one living enemy is Burning, one Chilled/Frozen, and one Shocked, spells repeat at 40/60% power. Each spell cast grants 1 Harmony stack, max 3/4 for the fight; each stack gives +5/8% spell damage. Requires maxed Prismatic Infusion. |
| `phoenix_rebirth` | Phoenix Rebirth | `first: 20/30`, `second: 5/8`, `third: 50/75`, `fourth: 80/120` | Once per battle, survive lethal damage at 20/30% max HP, clear Bleed/Poison/Burn on self, gain 5/8 Arcane stacks, then trigger Fireball on all enemies at 50/75% power if owned; otherwise deal 80/120% attack Fire damage to all enemies. |
| `time_stop` | Time Stop | `first: 35/45`, `second: 2/3`, `third: 25/40` | First time a round starts below 35/45% max HP, all living enemies skip their next action and next 2/3 landed attacks deal +25/40% damage. Once per battle. |
| `mimicry` | Mimicry | `first: 8/12`, `second: 1/2`, `third: 35/50`, `fourth: 1/2`, `fifth: 15/25`, `sixth: 10/15` | At battle start copy one trait from strongest enemy. Boss: +8/12% damage vs bosses and gain 1/2 Arcane stacks. Multi-hit: first spell repeats at 35/50% power. Regeneration: heal 1/2% max HP at round start. Pierce: spells ignore 15/25% defense. Default: +10/15% crit chance. Requires maxed Simulacrum. |

## 3. Choice pairs and prerequisite checks

The five Tier 2 mutual-exclusion pairs in Checkpoint 1 are:

1. Conflagration ↔ Icicle
2. Flashpoint ↔ Hypothermia
3. Arcane Ritual ↔ Simulacrum
4. Mana Burn ↔ Focused Casting
5. Event Horizon ↔ Spellbreak

The current definitions indicate these Tier 3 anchors:
- Cinderstorm requires Conflagration.
- Meteor Fall requires Flashpoint.
- Elemental Harmony requires Prismatic Infusion.
- Mimicry requires Simulacrum.

Verify all gating details against the design document and Checkpoint 1 implementation. Do not invent prerequisites for the other Tier 3 skills.

## 4. Architecture and implementation approach

### Preferred file organization

Primary implementation location should be a new `Assets/Scripts/RogueBoard/SpellweaverTier23.cs` partial `Battle` class, provided the existing `Battle` declaration is partial and the project compiles it automatically. Otherwise extend `SpellweaverBattle.cs` using the project's established pattern.

Keep existing Tier 1 Spellweaver behavior in `SpellweaverBattle.cs` intact. Avoid placing all class-specific logic directly into `Combat.cs` unless a shared lifecycle hook is genuinely required.

Use per-battle state on the `Battle` instance, and per-enemy state on `Enemy` only when an effect belongs to a specific enemy. Do not use static mutable state.

### First extract the mechanic matrix

Before writing code, make a private checklist for every skill with these columns:

- Skill ID and rank.
- Trigger event and exact timing.
- Required Tier 1 skill ownership (where applicable).
- Battle-level state.
- Per-enemy state.
- Duration and expiration phase.
- Stack cap and refresh/stack behavior.
- Target selection and fallback when target is dead.
- Damage/heal/shield/control payload.
- Whether it is a spell, attack, DoT, control, or secondary effect.
- Whether it may trigger other skills.
- Whether it is once per round, once per battle, or periodic.
- Combat log and status display requirements.

Implement against that matrix rather than scattering interpretations through code.

### Core systems to inspect and reuse

Inspect the real signatures and semantics before calling them. Reuse existing systems wherever possible:

- `Damage` / `OverTime` for damage and DoT.
- `Heal` for healing.
- `AddShield` / `AddShieldAmount` for shield gain.
- Existing shield absorption path for Reactive Ward and Glacial Aegis.
- Existing Arcane stack helpers (`GainStacks` / `SpendStacks`) if present.
- Existing `Proc` / `SkillRoll` for explicit chance triggers only.
- Existing spell trigger paths for Fireball, Chain Lightning, and Frost Nova.
- Existing control application, duration, and immunity methods (`CanStop`, `LostTurn`, or their actual current equivalents).
- Existing round-start, end-round, battle-start, enemy-death, and lethal-damage hooks.

Do not duplicate damage, healing, shield, control, or stack systems.

## 5. Spell classification and trigger safety

The Spellweaver design document defines what counts as a spell. Preserve that exact classification. Do not treat every attack, DoT tick, explosion, or secondary effect as a spell merely because it deals elemental damage.

Create or reuse a clear internal spell-cast context, such as:
- spell identity (`Fireball`, `Chain Lightning`, `Frost Nova`, and any other spell explicitly defined),
- source/trigger reason,
- power multiplier,
- primary target / target set,
- flags controlling whether the cast can trigger spell-related passives.

The exact shape should fit the existing code; do not add a new abstraction if the existing spell methods already provide a reliable equivalent.

### Recursion guard requirements

Free casts, echoes, repeats, Chain Lightning bounces, Conflagration explosions, Explosive Rune detonations, shatters, Meteor Fall, Arcane Ritual, Living Spellbook, Simulacrum, Elemental Harmony, and Mimicry must not recursively re-trigger themselves unless the design explicitly says they do.

Use explicit context flags or scoped suppression counters rather than broad global booleans where nested calls are possible. Restore suppression state safely even if a call exits early.

In particular:
- Simulacrum repeats only the first qualifying successful spell trigger per round.
- Elemental Harmony's repeat must not create an infinite repeat chain.
- Arcane Ritual casts must not recursively schedule another Ritual.
- Living Spellbook casts must not trigger itself.
- Secondary splash hits must not be counted as fresh player attacks unless the design says so.
- DoT ticks and detonations must not count as ordinary spell casts unless explicitly specified.
- Chain Lightning's multi-target hit should be treated as one spell trigger for once-per-trigger effects such as Stormwell, unless the design states otherwise.

## 6. Mechanic implementation workstreams

### A. Arcane stack economy

Implement and verify:
- Arcane Buildup stack generation and cap.
- Mana Font's increased cap and round-start stack gain.
- Mana Font's stack retention after spending.
- Arcane Singularity's periodic eligibility and discharge timing.
- Spell Echo stack gain on successful trigger rolls.
- Arcane stacks from Event Horizon, Stormwell, Blood of the Arcane, Aetherflow, Time Slip, Mimicry, and Phoenix Rebirth.
- Any existing Tier 1 Arcane Intelligence and Arcane Shield interactions.

Define exact order of operations for reaching max stacks, spending, retaining, and restoring stacks. Avoid duplicate gains when a multi-target spell hits multiple enemies.

### B. Spell trigger integration

Integrate Tier 2/Tier 3 effects at the actual Fireball, Chain Lightning, and Frost Nova trigger points.

Cover:
- Arcane Ritual periodic casts.
- Simulacrum first-successful-spell repeat.
- Focused Casting damage bonus.
- Elemental Attunement first spell per round.
- Blood of the Arcane HP cost and stack reward.
- Elemental Harmony spell repeat and Harmony stacks.
- Meteor Fall Fireball fallback.
- Living Spellbook familiar casts.
- Mimicry's copied multi-hit trait.
- Cinderstorm's Fireball splash and Burn bonus.

Distinguish:
1. A spell trigger roll.
2. A successful spell trigger.
3. The spell's damage application.
4. Each target hit by the spell.
5. Secondary damage generated by the spell.

This distinction is essential to avoid multi-target spells awarding stacks, repeating, or triggering once-per-cast effects once per enemy.

### C. Fire and Burning

Implement:
- Conflagration damage bonus against Burning enemies.
- Conflagration death explosion and 1-turn ignition.
- Flashpoint's Burn consumption and immediate remaining Burn damage.
- Flashpoint kill spread to the specified number of enemies.
- Explosive Rune mark application, timer, detonation on expiry/death, AoE damage, and Burn.
- Cinderstorm Fireball splash and Burn damage bonus.
- Meteor Fall Burn if Fireball is not owned.
- Phoenix Rebirth Fireball-or-Fire-damage fallback.

Check whether existing Burn is a DoT, status, or both. Avoid applying a second independent Burn timer if the current DoT system already models it.

### D. Frost and control

Implement:
- Icicle's deterministic landed-attack counter and Chill.
- Hypothermia's post-control damage reduction for Frozen, Stunned, and Pushed targets.
- Event Horizon's controlled-target damage bonus and control-end hit/stack reward.
- Absolute Zero control duration extension and once-per-round shield.
- Frostbound Heart's round-start freeze target selection, boss cooldown, damage bonus, and death shatter.
- Glacial Aegis Chill on shield absorption and Chilled target modifiers.
- Elemental Attunement's Frost Nova/Icicle mark mapping.
- Prismatic Infusion random elemental mark.

Respect boss immunity. Do not force Freeze/Stun/Push through existing boss protection. For Frostbound Heart's “fastest enemy,” use the actual initiative/speed model; do not approximate by list order if speed data exists.

### E. Lightning, Silence, and Mana Burn

Implement:
- Mana Burn application from Overcharged attacks, duration, spell damage taken bonus, and enemy outgoing damage reduction.
- Spellbreak landed-attack counter, Silence, and increased spell damage against Silenced enemies.
- Prismatic Infusion Shocked mark.
- Elemental Attunement Chain Lightning → Shocked.
- Stormwell once-per-trigger shield and stack reward based on the number of enemies struck.

Use the existing control/status framework for Silence if one exists; otherwise add the smallest compatible status path and make it visible in `EffectsRegistry`.

### F. Shields, healing, and survival

Implement:
- Reactive Ward when shield actually absorbs damage, not merely when a shield exists.
- Glacial Aegis on the same real absorption event.
- Stormwell shield through the shared shield gain path.
- Aetherflow healing stack reward and overheal-to-shield conversion, once-per-round cap.
- Blood of the Arcane HP cost, never reducing player below 1 HP.
- Phoenix Rebirth lethal-damage interception, once per battle, cleanse, stack gain, and retaliation.
- Absolute Zero control shield once per round.

Preserve the shared shield rule documented in `classes.md`: a shield absorbs at most 75% of each landed hit (rounded down); at least 25% of the hit reaches health, including rounding remainder; shield shortfall also reaches health. Preserve Shield Power and the existing 2× max-HP shield cap. Never directly subtract shield or health to bypass shared logic unless the design explicitly requires a distinct cost.

Ensure Phoenix Rebirth intercepts lethal damage before the normal death transition and cannot trigger repeatedly in one hit or recursively from its own effects.

### G. Round, battle, and enemy-death timing

Implement/reset:
- Round-start periodic effects: Arcane Ritual, Mana Font, Time Slip, Frostbound Heart, Living Spellbook schedule, Mimicry regeneration trait, Time Stop condition, Focused Casting state.
- Once-per-round flags: Simulacrum, Elemental Attunement, Blood of the Arcane, Aetherflow, Absolute Zero shield, and other design-specified caps.
- Periodic effects: Arcane Singularity and Meteor Fall.
- Battle-start effects: Living Spellbook familiar and Mimicry trait copy.
- Enemy death effects: Conflagration explosion, Explosive Rune detonation, Absolute Zero shatter, Frostbound Heart shatter.
- Control expiration effects: Hypothermia and Event Horizon.
- Battle-end reset of all new battle-level and per-enemy state.

Ensure each effect executes at the phase specified by the design doc. Avoid ticking a duration both before and after an action.

### H. Tier 3 specifics

Give special attention to:
- **Arcane Singularity:** periodic eligibility, max-stack detection, next landed hit discharge, damage split among living enemies, half-stack restoration.
- **Cinderstorm:** Fireball splash, Burn duration, Burn damage multiplier.
- **Absolute Zero:** control duration +1, boss immunity preserved, once-per-round shield, controlled-death shatter.
- **Frostbound Heart:** freeze fastest eligible enemy if none frozen, boss interval, damage bonus, max-HP-based shatter.
- **Meteor Fall:** periodic meteor; Fireball-owned alternative must trigger the existing Fireball behavior at reduced power without recursively invoking Meteor Fall.
- **Mana Font:** stack cap, round-start stacks, retention after spending; coordinate with all other stack effects.
- **Living Spellbook:** battle-start summon state and periodic learned spell cast; fallback when neither eligible spell is learned must be defined by design.
- **Elemental Harmony:** require all three elemental conditions on living enemies, repeat spells once at reduced power, cap Harmony stacks for the fight.
- **Phoenix Rebirth:** lethal interception and fallback behavior without Fireball.
- **Time Stop:** first qualifying low-HP round only, enemies skip next action through normal control/action scheduling, limited number of empowered landed attacks.
- **Mimicry:** identify the strongest enemy and copy exactly one supported trait; define deterministic tie-breaking and safe fallback from the design doc.

## 7. State ownership and reset

Use `Battle` fields for player-wide state, for example counters, per-round flags, periodic cooldowns, Harmony stacks, copied Mimicry trait, familiar scheduling, and Phoenix Rebirth use. Names and exact types should follow local conventions.

Use `Enemy` fields for enemy-specific state, such as:
- Burn / elemental mark timers if not already represented,
- Mana Burn,
- Silence,
- post-control damage reduction,
- Explosive Rune timer/brand,
- any per-enemy control-end or death-shatter marker.

Do not duplicate existing status fields. Prefer existing status/DoT/control representations where they already support the mechanic.

Reset all state at battle start/end. Reset per-round flags at the start of the correct round, not at arbitrary points. Per-battle effects must not be cleared at round end. Ensure no state leaks into the next battle.

## 8. Status UI, logs, and feedback

Update `EffectsRegistry.cs` only for genuinely new visible statuses or tokens. Reuse existing Burn, Freeze, Chill, Shock, shield, and control entries where possible.

Likely status coverage to verify:
- Mana Burn
- Silence
- Chilled / Shocked / Burning if not already visible
- Explosive Rune
- Harmony
- Arcane stacks / Mana Font / Arcane Singularity if intended to be visible
- Mimicry trait if intended to be visible
- Any new enemy damage-reduction or control-aftereffect status

Update the correct enemy and hero snapshot builders. Do not add icon data to saved run data. Follow existing glyph and placeholder-color conventions.

Add concise combat logs and existing popup/Strike data for important events:
- spell repeats and periodic casts,
- stack gains/spending/discharge,
- shield gain/absorption,
- Burn consumption/detonation,
- control application/expiration,
- enemy shatters,
- Phoenix Rebirth,
- Time Stop,
- Mimicry trait copied.

Do not add noisy logs for every internal stack operation unless the existing game convention calls for it.

## 9. Suggested implementation order

1. **Baseline audit and design extraction.** Read the authoritative design doc and build the per-skill mechanic matrix.
2. **Spell event model.** Identify the true Fireball/Chain Lightning/Frost Nova trigger points and implement recursion-safe context if needed.
3. **Arcane stack economy.** Implement stack caps, retention, all stack sources, and Arcane Singularity.
4. **Core spell triggers and repeats.** Implement Arcane Ritual, Simulacrum, Elemental Attunement, Blood of the Arcane, Elemental Harmony, Living Spellbook, Meteor Fall, and Mimicry spell trait.
5. **Fire/Burn workstream.** Implement Conflagration, Flashpoint, Explosive Rune, Cinderstorm.
6. **Frost/control workstream.** Implement Icicle, Hypothermia, Event Horizon, Absolute Zero, Frostbound Heart, Glacial Aegis.
7. **Lightning/debuff workstream.** Implement Mana Burn, Spellbreak, Prismatic Infusion, Stormwell.
8. **Shield/heal/survival workstream.** Implement Reactive Ward, Aetherflow, Phoenix Rebirth and related hooks.
9. **Round/battle timing.** Implement Time Slip, Time Stop, periodic schedules and reset logic.
10. **Status and combat feedback.** Add only required registry entries, snapshots, logs, and popups.
11. **Static verification.** Check all 31 IDs are referenced by implementation and all hooks resolve.
12. **Unity compile and gameplay verification.** Fix compiler errors first, then test each skill in isolation and test cross-skill interactions.

The implementation may use a few smaller commits/passes, but do not stop after implementing only the obvious spell procs. Every one of the 31 skills needs both ranks fully implemented.

## 10. Verification checklist

### Definitions and prerequisites
- [ ] Exactly 20 Spellweaver Tier 2 and 11 Spellweaver Tier 3 definitions.
- [ ] All IDs unique and referenced by combat implementation.
- [ ] Every skill has correct class and tier.
- [ ] All R1/R2 values and descriptions match the authoritative design document.
- [ ] All five choice pairs are mutually exclusive.
- [ ] Tier 3 anchors match the design document exactly.
- [ ] No T2/T3 modifiers were added.

### Combat behavior
- [ ] Every skill's R1 and R2 behavior works.
- [ ] Trigger timing is exact.
- [ ] Stack caps, stack retention, and spending order are correct.
- [ ] Durations and refresh/stack behavior are correct.
- [ ] Round and battle counters reset correctly.
- [ ] All spell-triggered effects distinguish casts from target hits.
- [ ] Echoes/repeats/free casts cannot recurse unintentionally.
- [ ] Burn consumption and detonation do not double-count damage.
- [ ] Control end effects trigger exactly once.
- [ ] Boss control immunity remains intact.
- [ ] Shield absorption preserves the 75/25 rule and 2× max-HP cap.
- [ ] Phoenix Rebirth triggers once and prevents the lethal transition correctly.
- [ ] No new state leaks between battles.
- [ ] Tier 1 Spellweaver and Shadowblade behavior remains unchanged.

### UI and feedback
- [ ] New statuses display on the correct entity.
- [ ] Status durations and stacks update correctly.
- [ ] Logs/popups communicate important events without duplicate spam.
- [ ] No null-reference errors occur when optional Tier 1 skills are absent.

### Build and delivery
- [ ] Unity compiles without new errors.
- [ ] Existing saved runs still load.
- [ ] No duplicate status registrations or duplicate hooks.
- [ ] Gameplay tests cover individual skills and key interactions.
- [ ] Report clearly which checks were static, which were compiled, and which were tested in Unity.

## 11. Final deliverables

Provide only the individual changed or newly created files under `Assets/`. Do not package the entire `Assets` folder.

Likely changed/new files:
- `Assets/Scripts/RogueBoard/SpellweaverTier23.cs` (new, preferred)
- `Assets/Scripts/RogueBoard/SpellweaverBattle.cs` (only if existing methods need hooks)
- `Assets/Scripts/RogueBoard/Combat.cs` (only for shared lifecycle/damage/shield/control/death hooks)
- `Assets/Scripts/RogueBoard/EffectsRegistry.cs` (only for new visible statuses/snapshots)
- Any other file actually changed by the implementation

Do not include unchanged files. List all changed/new files and state whether Unity compilation and gameplay testing were actually performed. Include unresolved design ambiguities rather than silently guessing.
