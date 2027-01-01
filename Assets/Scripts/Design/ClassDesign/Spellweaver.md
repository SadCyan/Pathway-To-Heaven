# Spellweaver (Intellect) — Implemented Class

**ID:** `spellweaver`  
**Affinity:** Intellect  
**Implemented in:** `Skills.cs`, `SpellweaverBattle.cs`, `SpellweaverTier23.cs`, `Combat.cs`  
**Description:** Builds arcane stacks and unleashes lightning, fire and frost.

This document lists every currently implemented Spellweaver skill and modifier with its code-defined rank values.

**Implemented skills:** 10 base skills, 16 modifiers, 20 Tier 2 skills, 11 Tier 3 skills (57 total).

## Shared rules

- **Earning skills:** a run starts with a choice of 1 of 3 skills. Winning battles grants XP; each level-up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade). Completing a lap offers a stat boost or a choice of 3 upgradable owned skills. A boss victory offers a new class skill first (filling with upgrades only when fewer than 3 new skills remain) or a random Epic/Legendary class-appropriate gear reward. Modifiers are only offered once the base skill is owned.
- **Tier gates:** Tier 2 skills require their anchor Tier 1 skill at max rank with all of its modifiers owned (rank 1+). Anchored Tier 3 skills require their named Tier 2 skill at max rank; generic Tier 3 skills require any maxed Tier 2 skill with all its upgrades.
- **Choice nodes:** mutually exclusive pairs are enforced in offers; choosing one removes the other from future offers.
- **Shields:** every class shield absorbs up to 75% of each landed incoming hit (rounded down). The remaining 25%, including the rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health. Shields also use Shield Power and the 2× max HP cap.

## Base skills (Tier 1)

| Skill | ID | Max | Prerequisite | Effect per rank |
|---|---|---|---|---|
| Arcane Buildup | `buildup` | 2 | — | **R1:** Each attack adds a stack: +8% damage each, max 12<br>**R2:** Each attack adds a stack: +10% damage each, max 15 |
| Chain Lightning | `chain_lightning` | 4 | — | **R1:** 15% per attack: lightning jumps to 1 more enemy, each jump deals 80% of the last hit<br>**R2:** 20% per attack: lightning jumps to 2 more enemies, each jump deals 90% of the last hit<br>**R3:** 25% per attack: lightning jumps to 2 more enemies, each jump deals 100% of the last hit<br>**R4:** 30% per attack: lightning jumps to 3 more enemies, each jump deals 110% of the last hit |
| Frost Nova | `frost_nova` | 3 | — | **R1:** On a kill, 100% to give all enemies Frostbite for 1 round: 40% of attack each round, and +20% chance to miss<br>**R2:** On a kill, 80% to give all enemies Frostbite for 2 rounds: 40% of attack each round, and +20% chance to miss<br>**R3:** On a kill, 100% to give all enemies Frostbite for 2 rounds: 40% of attack each round, and +20% chance to miss |
| Overcharge | `overcharge` | 4 | — | **R1:** 20% for an attack to deal double damage<br>**R2:** 24% for an attack to deal double damage<br>**R3:** 28% for an attack to deal double damage<br>**R4:** 33% for an attack to deal double damage |
| Arcane Shield | `arcane_shield` | 3 | Arcane Buildup (owned) | **R1:** At 4 stacks, gain a shield equal to 15% of max HP; shields absorb 75% of incoming damage and 25% still hits health<br>**R2:** At 3 stacks, gain a shield equal to 18% of max HP; shields absorb 75% of incoming damage and 25% still hits health<br>**R3:** At 2 stacks, gain a shield equal to 22% of max HP; shields absorb 75% of incoming damage and 25% still hits health |
| Fireball | `fireball` | 4 | — | **R1:** 30% to hit the target again for 150%<br>**R2:** 35% to hit the target again for 160%<br>**R3:** 40% to hit the target again for 175%<br>**R4:** 50% to hit the target again for 190% |
| Mana Siphon | `mana_siphon` | 4 | — | **R1:** Heal 2% of max HP whenever a skill triggers<br>**R2:** Heal 4% of max HP whenever a skill triggers<br>**R3:** Heal 6% of max HP whenever a skill triggers<br>**R4:** Heal 8% of max HP whenever a skill triggers |
| Arcane Intelligence | `intelligence` | 3 | Arcane Buildup and Overcharge (owned) | **R1:** Every 5 stacks: +10% Overcharge, max +25%<br>**R2:** Every 4 stacks: +10% Overcharge, max +30%<br>**R3:** Every 3 stacks: +10% Overcharge, max +35% |
| Telekinesis | `telekinesis` | 3 | — | **R1:** 20% when your attack lands to throw a rock: 150% attack as damage, and the enemy deals 35% less damage for 2 rounds<br>**R2:** 20% when your attack lands to throw a rock: 150% attack as damage, and the enemy deals 35% less damage for 2 rounds<br>**R3:** 20% when your attack lands to throw a rock: 150% attack as damage, and the enemy deals 35% less damage for 2 rounds |
| Elemental Surge | `elemental_surge` | 2 | Arcane Buildup and Chain Lightning (owned) | **R1:** At 8 stacks, lightning hits twice (+0% damage)<br>**R2:** At 6 stacks, lightning hits twice (+50% damage) |

## Tier 1 modifiers

Modifiers are only offered once their base skill is owned. The base skill must be maxed, with all of its modifiers owned, to unlock that base skill's Tier 2 skills.

| Base skill | Modifier | ID | Ranks | Effect per rank |
|---|---|---|---|---|
| Arcane Buildup | Mana Surge | `mana_surge` | 2 | **R1:** Each stack: +1% crit. Rank 2 keeps spent stacks a turn<br>**R2:** Each stack: +2% crit. Rank 2 keeps spent stacks a turn |
| Arcane Buildup | Arcane Mastery | `arcane_mastery` | 1 | **R1:** +1 stack per attack and +1 each turn |
| Chain Lightning | Electrocute | `electrocute` | 1 | **R1:** 25% to stun the first target for 1 turn |
| Chain Lightning | Lightning Storm | `lightning_storm` | 1 | **R1:** Lightning bounces 1 more time |
| Frost Nova | Permafrost | `permafrost` | 1 | **R1:** Frozen enemies take +10% damage |
| Overcharge | Surge | `surge` | 1 | **R1:** Overcharged attacks add a stack |
| Overcharge | Critical Overload | `critical_overload` | 1 | **R1:** Crits and overcharged hits deal +50% damage |
| Arcane Shield | Reinforced Shield | `reinforced_shield` | 1 | **R1:** Arcane Shield gains +5% of max HP; shields absorb 75% of incoming damage and 25% still hits health |
| Fireball | Burning Inferno | `inferno` | 1 | **R1:** Fireball burns: 5% max HP for 2 turns |
| Fireball | Flame Mastery | `flame_mastery` | 1 | **R1:** Fireball deals 200% |
| Mana Siphon | Vampiric Touch | `vampiric_touch` | 1 | **R1:** All damage you deal heals 3% of max HP |
| Arcane Intelligence | Arcane Resonance | `resonance` | 1 | **R1:** Each stack: +5% max HP, up to +15% |
| Telekinesis | Gravity Well | `gravity_well` | 1 | **R1:** Telekinesis drags other enemies in for 25% of attack |
| Telekinesis | Force Field | `force_field` | 1 | **R1:** Telekinesis grants a shield equal to 10% of max HP; shields absorb 75% of incoming damage and 25% still hits health |
| Elemental Surge | Elemental Mastery | `elemental_mastery` | 1 | **R1:** Skill triggers have +10% chance |
| Elemental Surge | Prismatic Surge | `prismatic` | 1 | **R1:** Lightning bounces deal +25% damage |

## Tier 2 skills

| Choice-node pairs (mutually exclusive) | Normal Tier 2 skills |
|---|---|
| Conflagration ↔ Icicle | Spell Echo |
| Flashpoint ↔ Hypothermia | Stormwell |
| Arcane Ritual ↔ Simulacrum | Reactive Ward |
| Mana Burn ↔ Focused Casting | Explosive Rune |
| Event Horizon ↔ Spellbreak | Prismatic Infusion |
|  | Elemental Attunement |
|  | Glacial Aegis |
|  | Blood of the Arcane |
|  | Aetherflow |
|  | Time Slip |

All Tier 2 skills require their anchor base skill at max rank with all of that base skill's modifiers owned (rank 1+).

| Skill | ID | Max | Requires | Excludes | Effect per rank |
|---|---|---|---|---|---|
| Conflagration | `conflagration` | 2 | Fireball | Icicle | **R1:** Burning enemies take +10% damage from you. When a Burning enemy dies, it explodes for 12% of its max HP to all other enemies and ignites them for 1 turn.<br>**R2:** Burning enemies take +18% damage from you. When a Burning enemy dies, it explodes for 20% of its max HP to all other enemies and ignites them for 1 turn. |
| Icicle | `icicle` | 2 | Frost Nova | Conflagration | **R1:** Every 3 landed attacks hurl an icicle at the target for 70% attack and Chills it for 2 turns.<br>**R2:** Every 2 landed attacks hurl an icicle at the target for 100% attack and Chills it for 2 turns. |
| Flashpoint | `flashpoint` | 2 | Fireball | Hypothermia | **R1:** When Fireball hits a Burning enemy, consume its remaining Burn and deal all remaining Burn damage instantly plus 40% attack as Fire damage. If this kills, spread Burn to 1 other enemy for 2 turns.<br>**R2:** When Fireball hits a Burning enemy, consume its remaining Burn and deal all remaining Burn damage instantly plus 70% attack as Fire damage. If this kills, spread Burn to 2 other enemies for 2 turns. |
| Hypothermia | `hypothermia` | 2 | Frost Nova | Flashpoint | **R1:** Enemies that were Frozen, Stunned, or Pushed deal 25% less damage for 2 turns after that control ends.<br>**R2:** Enemies that were Frozen, Stunned, or Pushed deal 35% less damage for 2 turns after that control ends. |
| Arcane Ritual | `arcane_ritual` | 2 | Arcane Buildup | Simulacrum | **R1:** At round start every 3 rounds, cast your learned Fireball and Chain Lightning at 50% power, regardless of trigger rolls.<br>**R2:** At round start every 2 rounds, cast your learned Fireball and Chain Lightning at 75% power, regardless of trigger rolls. |
| Simulacrum | `simulacrum` | 2 | Arcane Buildup | Arcane Ritual | **R1:** The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at 50% power.<br>**R2:** The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at 75% power. |
| Mana Burn | `mana_burn` | 2 | Overcharge | Focused Casting | **R1:** Overcharged attacks apply Mana Burn for 2 turns: the target takes +10% spell damage and deals 10% less damage.<br>**R2:** Overcharged attacks apply Mana Burn for 3 turns: the target takes +15% spell damage and deals 15% less damage. |
| Focused Casting | `focused_casting` | 2 | Mana Siphon | Mana Burn | **R1:** If you took no health damage from enemies last round, your attacks and spells deal +20% this round.<br>**R2:** If you took no health damage from enemies last round, your attacks and spells deal +30% this round. |
| Event Horizon | `event_horizon` | 2 | Telekinesis | Spellbreak | **R1:** Frozen, Stunned, or Pushed enemies take +15% damage from you. When that control ends, deal 60% attack to the enemy and gain 1 Arcane stack.<br>**R2:** Frozen, Stunned, or Pushed enemies take +25% damage from you. When that control ends, deal 100% attack to the enemy and gain 2 Arcane stacks. |
| Spellbreak | `spellbreak` | 2 | Telekinesis | Event Horizon | **R1:** Every 4 landed attacks Silence the target for 1 turn; Silenced enemies take +10% spell damage.<br>**R2:** Every 3 landed attacks Silence the target for 1 turn; Silenced enemies take +15% spell damage. |
| Spell Echo | `spell_echo` | 2 | Arcane Buildup | — | **R1:** Each successful skill trigger roll grants 1 Arcane stack and +6% damage this round (max 3 triggers: +18%).<br>**R2:** Each successful skill trigger roll grants 1 Arcane stack and +9% damage this round (max 3 triggers: +27%). |
| Stormwell | `stormwell` | 2 | Chain Lightning | — | **R1:** Chain Lightning grants a shield equal to 2% max HP per enemy struck and 1 Arcane stack per enemy struck, once per trigger.<br>**R2:** Chain Lightning grants a shield equal to 3% max HP per enemy struck and 1 Arcane stack per enemy struck, once per trigger. |
| Reactive Ward | `reactive_ward` | 2 | Arcane Shield | — | **R1:** When your shield absorbs damage from a hit, gain 1 Arcane stack and deal 25% attack to the attacker.<br>**R2:** When your shield absorbs damage from a hit, gain 1 Arcane stack and deal 40% attack to the attacker. |
| Explosive Rune | `explosive_rune` | 2 | Fireball | — | **R1:** Fireball brands its target with Explosive Rune for 2 turns. When the brand expires or the target dies, it detonates for 70% attack to all other enemies and burns them for 1 turn.<br>**R2:** Fireball brands its target with Explosive Rune for 2 turns. When the brand expires or the target dies, it detonates for 100% attack to all other enemies and burns them for 2 turns. |
| Prismatic Infusion | `prismatic_infusion` | 2 | Elemental Surge | — | **R1:** Every 3 landed attacks apply a random Elemental Mark to the target for 2 turns: Fire (Burning), Frost (Chilled), or Lightning (Shocked).<br>**R2:** Every 2 landed attacks apply a random Elemental Mark to the target for 3 turns: Fire (Burning), Frost (Chilled), or Lightning (Shocked). |
| Elemental Attunement | `elemental_attunement` | 2 | Arcane Buildup | — | **R1:** The first spell you cast each round deals +30% damage and applies its matching Elemental Mark for 2 turns (Fireball → Burning, Chain Lightning → Shocked, Frost Nova/Icicle → Chilled).<br>**R2:** The first spell you cast each round deals +50% damage and applies its matching Elemental Mark for 2 turns (Fireball → Burning, Chain Lightning → Shocked, Frost Nova/Icicle → Chilled). |
| Glacial Aegis | `glacial_aegis` | 2 | Arcane Shield | — | **R1:** When your shield absorbs damage from a hit, Chill the attacker for 2 turns; at R2 the Chill lasts 3 turns. Chilled enemies deal 20% less damage and take +10% from Frost effects.<br>**R2:** When your shield absorbs damage from a hit, Chill the attacker for 2 turns; at R2 the Chill lasts 3 turns. Chilled enemies deal 30% less damage and take +15% from Frost effects. |
| Blood of the Arcane | `blood_of_the_arcane` | 2 | Arcane Buildup | — | **R1:** The first spell you cast each round costs 3% max HP (cannot drop below 1 HP) and grants 2 Arcane stacks.<br>**R2:** The first spell you cast each round costs 2% max HP (cannot drop below 1 HP) and grants 3 Arcane stacks. |
| Aetherflow | `aetherflow` | 2 | Mana Siphon | — | **R1:** Healing you receive grants 1 Arcane stack (once per round), and overheal becomes a shield equal to 40% of the excess, capped at 5% max HP per round.<br>**R2:** Healing you receive grants 2 Arcane stacks (once per round), and overheal becomes a shield equal to 60% of the excess, capped at 8% max HP per round. |
| Time Slip | `time_slip` | 2 | Overcharge | — | **R1:** Every 3 rounds, at round start gain one extra attack this round and 1 Arcane stack.<br>**R2:** Every 2 rounds, at round start gain one extra attack this round and 2 Arcane stacks. |

## Tier 3 skills

Anchored Tier 3 skills require the named Tier 2 skill at max rank. Generic Tier 3 skills require any maxed Tier 2 skill; Tier 2 skills have no modifiers of their own.

| Skill | ID | Max | Requires | Effect per rank |
|---|---|---|---|---|
| Arcane Singularity | `arcane_singularity` | 2 | Any maxed Tier 2 | **R1:** Every 3 rounds, when you reach max Arcane stacks, your next landed attack discharges all stacks: the discharge creates a pool of 20% attack per stack, split evenly across all living enemies, then you regain half the stacks (rounded down).<br>**R2:** Every 2 rounds, when you reach max Arcane stacks, your next landed attack discharges all stacks: the discharge creates a pool of 30% attack per stack, split evenly across all living enemies, then you regain half the stacks (rounded down). |
| Cinderstorm | `cinderstorm` | 2 | Conflagration | **R1:** Fireball also hits all other enemies for 40% of its damage and ignites them for 1 turn; all Burn damage you deal is increased by +25%.<br>**R2:** Fireball also hits all other enemies for 60% of its damage and ignites them for 2 turns; all Burn damage you deal is increased by +40%. |
| Absolute Zero | `absolute_zero` | 2 | Any maxed Tier 2 | **R1:** Control effects (Freeze, Stun, Push) last +1 turn (boss immunity still applies). Controlling at least one enemy grants a 3% max HP shield once per round. Controlled enemies that die shatter for 40% attack to all other enemies.<br>**R2:** Control effects (Freeze, Stun, Push) last +1 turn (boss immunity still applies). Controlling at least one enemy grants a 5% max HP shield once per round. Controlled enemies that die shatter for 60% attack to all other enemies. |
| Frostbound Heart | `frostbound_heart` | 2 | Any maxed Tier 2 | **R1:** At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every 3 rounds). Frozen enemies take +25% damage from you and shatter for 30% of max HP on death to all other enemies.<br>**R2:** At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every 2 rounds). Frozen enemies take +40% damage from you and shatter for 50% of max HP on death to all other enemies. |
| Meteor Fall | `meteor_fall` | 2 | Flashpoint | **R1:** Every 4 rounds, a meteor hits all enemies for 80% attack and burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at 50% power.<br>**R2:** Every 3 rounds, a meteor hits all enemies for 120% attack and burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at 75% power. |
| Mana Font | `mana_font` | 2 | Any maxed Tier 2 | **R1:** Arcane stack cap +5; gain 2 Arcane stacks at round start; when stacks are spent, keep 2 stacks.<br>**R2:** Arcane stack cap +8; gain 2 Arcane stacks at round start; when stacks are spent, keep 3 stacks. |
| Living Spellbook | `living_spellbook` | 2 | Any maxed Tier 2 | **R1:** Summon an arcane familiar at battle start. It casts a learned Fireball or Chain Lightning every 3 rounds at 50% power.<br>**R2:** Summon an arcane familiar at battle start. It casts a learned Fireball or Chain Lightning every 2 rounds at 75% power. |
| Elemental Harmony | `elemental_harmony` | 2 | Prismatic Infusion | **R1:** While at least one living enemy is Burning, one is Chilled or Frozen, and one is Shocked, your spells repeat at 40% power and each spell cast grants 1 Harmony stack (max 3) for the fight: +5% spell damage per stack.<br>**R2:** While at least one living enemy is Burning, one is Chilled or Frozen, and one is Shocked, your spells repeat at 60% power and each spell cast grants 1 Harmony stack (max 4) for the fight: +8% spell damage per stack. |
| Phoenix Rebirth | `phoenix_rebirth` | 2 | Any maxed Tier 2 | **R1:** Once per battle, when lethal damage would kill you, survive at 20% max HP, clear Bleed/Poison/Burn on yourself, gain 5 Arcane stacks, and trigger Fireball on all enemies at 50% power if Fireball is owned (otherwise deal 80% attack Fire damage to all enemies).<br>**R2:** Once per battle, when lethal damage would kill you, survive at 30% max HP, clear Bleed/Poison/Burn on yourself, gain 8 Arcane stacks, and trigger Fireball on all enemies at 75% power if Fireball is owned (otherwise deal 120% attack Fire damage to all enemies). |
| Time Stop | `time_stop` | 2 | Any maxed Tier 2 | **R1:** The first time you start a round below 35% max HP, all living enemies skip their next action and your next 2 landed attacks deal +25% damage. Once per battle.<br>**R2:** The first time you start a round below 45% max HP, all living enemies skip their next action and your next 3 landed attacks deal +40% damage. Once per battle. |
| Mimicry | `mimicry` | 2 | Simulacrum | **R1:** At battle start, copy one trait from the strongest enemy. Boss: +8% damage vs bosses and gain 1 Arcane stack; Multi-hit: first spell repeats at 35% power; Regeneration: heal 1% max HP at round start; Pierce: spells ignore 15% defense; Default: +10% crit chance.<br>**R2:** At battle start, copy one trait from the strongest enemy. Boss: +12% damage vs bosses and gain 2 Arcane stacks; Multi-hit: first spell repeats at 50% power; Regeneration: heal 2% max HP at round start; Pierce: spells ignore 25% defense; Default: +15% crit chance. |

## Combat notes

- Arcane stacks reset each battle. Each attack adds a stack while Arcane Buildup is owned; the cap is Buildup's cap plus Mana Font's bonus. Stack damage applies to all damage dealt.
- Fireball, Chain Lightning, and Frost Nova are spells and trigger from successful skill rolls after a turn attack; Telekinesis triggers when the attack lands. Overcharge rolls on attacks.
- Frost Nova applies Frostbite on a kill: each round it deals 40% of attack and gives the enemy +20% miss chance.
- Arcane Shield forms once per battle when the stack threshold is reached.
- Burning deals 5% max HP per turn for its duration (see Burning Inferno, Conflagration, Cinderstorm, etc.). Chilled reduces the enemy's damage (base 20%, 30% with upgraded Frost sources/Glacial Aegis) and increases Frost damage taken (base +10%, +15% with upgraded sources/Glacial Aegis). Shocked adds +10% spell damage taken (+15% with upgraded sources).
- Elemental Surge consumes all Arcane stacks when it triggers; Mana Surge rank 2 keeps spent stacks for one more turn, and Mana Font retains stacks after spending.
- Tier 2/3 state (Chilled/Shocked/Mana Burn marks, brands, Harmony, Mimicry trait, round counters, etc.) resets at battle end.
