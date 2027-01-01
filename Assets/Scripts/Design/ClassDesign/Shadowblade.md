# Shadowblade (Rogue) — Implemented Class

**ID:** `shadowblade`  
**Affinity:** Agility  
**Implemented in:** `Skills.cs`, `ShadowbladeTier23.cs`, `Combat.cs`  
**Description:** Dodges, counters, bleeds, poisons and backstabs.

This document lists every currently implemented Shadowblade skill and modifier with its code-defined rank values.

**Implemented skills:** 10 base skills, 16 modifiers, 20 Tier 2 skills, 10 Tier 3 skills (56 total).

## Shared rules

- **Earning skills:** a run starts with a choice of 1 of 3 skills. Winning battles grants XP; each level-up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade). Completing a lap offers a stat boost or a choice of 3 upgradable owned skills. A boss victory offers a new class skill first (filling with upgrades only when fewer than 3 new skills remain) or a random Epic/Legendary class-appropriate gear reward. Modifiers are only offered once the base skill is owned.
- **Tier gates:** Tier 2 skills require their anchor Tier 1 skill at max rank with all of its modifiers owned (rank 1+). Anchored Tier 3 skills require their named Tier 2 skill at max rank; generic Tier 3 skills require any maxed Tier 2 skill with all its upgrades.
- **Choice nodes:** mutually exclusive pairs are enforced in offers; choosing one removes the other from future offers.
- **Shields:** every class shield absorbs up to 75% of each landed incoming hit (rounded down). The remaining 25%, including the rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health. Shields also use Shield Power and the 2× max HP cap.

## Base skills (Tier 1)

| Skill | ID | Max | Prerequisite | Effect per rank |
|---|---|---|---|---|
| Afterimage | `afterimage` | 2 | — | **R1:** 28% to dodge, then counter for 120% damage<br>**R2:** 38% to dodge, then counter for 140% damage |
| Opportunity Strike | `opportunity` | 5 | — | **R1:** 30% to Bleed: 4% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack<br>**R2:** 35% to Bleed: 5% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack<br>**R3:** 40% to Bleed: 6% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack<br>**R4:** 45% to Bleed: 7% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack<br>**R5:** 50% to Bleed: 8% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack |
| Backstab | `backstab` | 3 | — | **R1:** First attack each turn: 80% to crit for 275% damage<br>**R2:** First attack each turn: 90% to crit for 275% damage<br>**R3:** First attack each turn: 100% to crit for 275% damage |
| Vanish | `vanish` | 2 | — | **R1:** Below 60% HP: dodge the next 2 attacks, once per battle<br>**R2:** Below 60% HP: dodge the next 3 attacks, once per battle |
| Shadow Step | `shadow_step` | 4 | Afterimage or Vanish (owned) | **R1:** After a dodge, next attack deals +35%<br>**R2:** After a dodge, next attack deals +50%<br>**R3:** After a dodge, next attack deals +70%<br>**R4:** After a dodge, next attack deals +90% |
| Poison Blade | `poison_blade` | 4 | — | **R1:** 30% to poison: 2% of max HP plus 5% of attack per stack, per turn, 2 turns<br>**R2:** 35% to poison: 2% of max HP plus 10% of attack per stack, per turn, 3 turns<br>**R3:** 40% to poison: 2% of max HP plus 15% of attack per stack, per turn, 3 turns<br>**R4:** 50% to poison: 3% of max HP plus 20% of attack per stack, per turn, 3 turns |
| Assassin's Instinct | `instinct` | 3 | — | **R1:** Enemies below 60% HP take 40% more damage<br>**R2:** Enemies below 60% HP take 55% more damage<br>**R3:** Enemies below 60% HP take 75% more damage |
| Smoke Bomb | `smoke_bomb` | 3 | — | **R1:** 20% to blind all enemies (50% miss) for 1 turn<br>**R2:** 28% to blind all enemies (50% miss) for 1 turn<br>**R3:** 35% to blind all enemies (50% miss) for 1 turn |
| Evasion Mastery | `evasion` | 3 | Afterimage or Vanish (owned) | **R1:** Each dodge: +4% dodge for the fight, max +15%<br>**R2:** Each dodge: +5% dodge for the fight, max +18%<br>**R3:** Each dodge: +7% dodge for the fight, max +22% |
| Death Mark | `death_mark` | 2 | — | **R1:** Kills splash 125% of attack to another enemy, up to the killing blow<br>**R2:** Kills splash 175% of attack to another enemy, up to the killing blow |

## Tier 1 modifiers

Modifiers are only offered once their base skill is owned. The base skill must be maxed, with all of its modifiers owned, to unlock that base skill's Tier 2 skills.

| Base skill | Modifier | ID | Ranks | Effect per rank |
|---|---|---|---|---|
| Afterimage | Phantom Form | `phantom_form` | 2 | **R1:** +8% dodge while below 50% HP<br>**R2:** +12% dodge while below 50% HP |
| Afterimage | Mirror Strike | `mirror_strike` | 1 | **R1:** Counter damage also applies to your next attack |
| Opportunity Strike | Venomous Edge | `venomous_edge` | 1 | **R1:** Bleeding enemies heal 30% less |
| Opportunity Strike | Hemorrhage | `hemorrhage` | 2 | **R1:** Bleed deals +50% to poisoned enemies<br>**R2:** Bleed deals +75% to poisoned enemies |
| Backstab | Assassin's Precision | `precision` | 1 | **R1:** Backstab ignores enemy defense |
| Backstab | Shadow Piercer | `shadow_piercer` | 2 | **R1:** Backstab crits deal 325% damage<br>**R2:** Backstab crits deal 375% damage |
| Vanish | Evasion Burst | `evasion_burst` | 1 | **R1:** +25% damage while Vanish dodges remain |
| Vanish | Ghost Step | `ghost_step` | 2 | **R1:** Each Vanish dodge: +3% dodge for the fight<br>**R2:** Each Vanish dodge: +5% dodge for the fight |
| Shadow Step | Silent Strike | `silent_strike` | 1 | **R1:** Shadow Step hit: the target's next attack has +35% chance to miss |
| Poison Blade | Toxic Mastery | `toxic_mastery` | 1 | **R1:** Poison now stacks |
| Poison Blade | Corrosive Venom | `corrosive_venom` | 2 | **R1:** Poisoned enemies take +10% damage<br>**R2:** Poisoned enemies take +15% damage |
| Assassin's Instinct | Target Weakness | `target_weakness` | 1 | **R1:** +10% crit chance against weakened enemies |
| Smoke Bomb | Smoke Mastery | `smoke_mastery` | 1 | **R1:** Blinded enemies take +15% damage |
| Evasion Mastery | Perfect Dodge | `perfect_dodge` | 1 | **R1:** At max bonus: a sure dodge and 200% counter, once a fight |
| Death Mark | Chain Assassination | `chain_assassination` | 1 | **R1:** Death Mark splash also causes Bleed |
| Death Mark | Cascading Death | `cascading_death` | 2 | **R1:** Splash chains to a third enemy at 50%<br>**R2:** Splash chains to a third enemy at 75% |

## Tier 2 skills

| Choice-node pairs (mutually exclusive) | Normal Tier 2 skills |
|---|---|
| Exsanguinate ↔ Withering Miasma | Umbral Echo |
| Twin Fang ↔ Acrobatic Assault | Marked for Death |
| Blindspot ↔ Reaper's Due | Toxic Bloom |
| Blood Oath ↔ Vanishing Act | Sanguine Tonic |
| Momentum ↔ Graceful Lethality | Caltrops |
|  | Lacerating Strikes |
|  | Toxic Reflex |
|  | Cruel Intent |
|  | Miasmic Veil |
|  | Fan of Knives |

All Tier 2 skills require their anchor base skill at max rank with all of that base skill's modifiers owned (rank 1+).

| Skill | ID | Max | Requires | Excludes | Effect per rank |
|---|---|---|---|---|---|
| Exsanguinate | `exsanguinate` | 2 | Opportunity Strike | Withering Miasma | **R1:** Whenever you would add a Bleed stack to a target already at max Bleed stacks, rupture the oldest stack for 80% attack before adding the new stack.<br>**R2:** Whenever you would add a Bleed stack to a target already at max Bleed stacks, rupture the oldest stack for 120% attack before adding the new stack. |
| Withering Miasma | `withering_miasma` | 2 | Poison Blade | Exsanguinate | **R1:** Poisoned enemies deal 2% less damage per Poison stack, up to 12%.<br>**R2:** Poisoned enemies deal 3% less damage per Poison stack, up to 20%. |
| Twin Fang | `twin_fang` | 2 | Backstab | Acrobatic Assault | **R1:** Off-hand second hits and extra attacks can trigger Backstab at -25 percentage points Backstab chance.<br>**R2:** Off-hand second hits and extra attacks can trigger Backstab at full Backstab chance. |
| Acrobatic Assault | `acrobatic_assault` | 2 | Afterimage | Twin Fang | **R1:** Counterattacks also deal 35% of their damage to all other enemies.<br>**R2:** Counterattacks also deal 50% of their damage to all other enemies. |
| Blindspot | `blindspot` | 2 | Smoke Bomb | Reaper's Due | **R1:** Attacks against Blinded enemies are guaranteed critical hits.<br>**R2:** Attacks against Blinded enemies are guaranteed critical hits and deal +25% critical damage. |
| Reaper's Due | `reapers_due` | 2 | Assassin's Instinct | Blindspot | **R1:** Once per battle, the first enemy to fall below 25% HP is marked. Your next landed hit executes a non-boss enemy; against a boss it deals +60% bonus damage instead.<br>**R2:** Once per battle, the first enemy to fall below 35% HP is marked. Your next landed hit executes a non-boss enemy; against a boss it deals +100% bonus damage instead. |
| Blood Oath | `blood_oath` | 2 | Vanish | Vanishing Act | **R1:** At battle start, lose 12% max HP (cannot drop below 1 HP) to gain +25% Extra Attack chance and +8% lifesteal for the fight.<br>**R2:** At battle start, lose 8% max HP (cannot drop below 1 HP) to gain +35% Extra Attack chance and +12% lifesteal for the fight. |
| Vanishing Act | `vanishing_act` | 2 | Vanish | Blood Oath | **R1:** When Vanish triggers, all enemies are Blinded for their next attack and you gain +15% crit chance while any Vanish dodge remains.<br>**R2:** When Vanish triggers, all enemies are Blinded for their next attack and you gain +25% crit chance while any Vanish dodge remains. |
| Momentum | `momentum` | 2 | Afterimage | Graceful Lethality | **R1:** Each dodge grants 1 Momentum stack (max 3): +5% attack and +2% crit chance per stack. Stacks last 3 turns and refresh on dodge.<br>**R2:** Each dodge grants 1 Momentum stack (max 5): +6% attack and +3% crit chance per stack. Stacks last 4 turns and refresh on dodge. |
| Graceful Lethality | `graceful_lethality` | 2 | Evasion Mastery | Momentum | **R1:** Dodge chance above 75% converts 1:1 into bonus crit chance, up to +15% at 90% dodge.<br>**R2:** Dodge chance above 65% converts 1:1 into bonus crit chance, up to +25% at 90% dodge. |
| Umbral Echo | `umbral_echo` | 2 | Afterimage | — | **R1:** Each dodge stores an echo (max 3). Your next main attack releases all stored echoes as hits for 45% attack each.<br>**R2:** Each dodge stores an echo (max 4). Your next main attack releases all stored echoes as hits for 65% attack each. |
| Marked for Death | `marked_for_death` | 2 | Death Mark | — | **R1:** Mark the healthiest enemy at battle start; it takes +12% damage from you. On its death, the mark passes to the healthiest remaining enemy.<br>**R2:** Mark the healthiest enemy at battle start; it takes +20% damage from you. On its death, the mark passes to the healthiest remaining enemy. |
| Toxic Bloom | `toxic_bloom` | 2 | Poison Blade | — | **R1:** When a poisoned enemy dies, its Poison stacks spread to all other enemies, capped at 2 stacks each.<br>**R2:** When a poisoned enemy dies, its Poison stacks spread to all other enemies, capped at 4 stacks each. |
| Sanguine Tonic | `sanguine_tonic` | 2 | Poison Blade | — | **R1:** 15% of Bleed and Poison damage you deal heals you.<br>**R2:** 25% of Bleed and Poison damage you deal heals you. |
| Caltrops | `caltrops` | 2 | Smoke Bomb | — | **R1:** When an enemy misses you or you dodge its attack, it takes 40% attack and is Blinded for its next attack.<br>**R2:** When an enemy misses you or you dodge its attack, it takes 70% attack and is Blinded for its next attack. |
| Lacerating Strikes | `lacerating_strikes` | 2 | Opportunity Strike | — | **R1:** Each Bleed stack on an enemy reduces its defense by 2%, up to 10%.<br>**R2:** Each Bleed stack on an enemy reduces its defense by 3%, up to 15%. |
| Toxic Reflex | `toxic_reflex` | 2 | Poison Blade | — | **R1:** Dodging an attack applies 1 Poison stack to the attacker for 2 turns.<br>**R2:** Dodging an attack applies 2 Poison stacks to the attacker for 3 turns. |
| Cruel Intent | `cruel_intent` | 2 | Assassin's Instinct | — | **R1:** Your Bleed and Poison damage deal +25% against enemies below 50% HP.<br>**R2:** Your Bleed and Poison damage deal +40% against enemies below 50% HP. |
| Miasmic Veil | `miasmic_veil` | 2 | Smoke Bomb | — | **R1:** When Smoke Bomb blinds enemies, also apply 1 Bleed stack and 1 Poison stack to each enemy affected.<br>**R2:** When Smoke Bomb blinds enemies, also apply 2 Bleed stacks and 2 Poison stacks to each enemy affected. |
| Fan of Knives | `fan_of_knives` | 2 | Opportunity Strike | — | **R1:** Every 3 landed turn attacks throw knives at all other enemies for 50% attack, applying 1 Bleed stack and 1 Poison stack to each.<br>**R2:** Every 2 landed turn attacks throw knives at all other enemies for 70% attack, applying 1 Bleed stack and 1 Poison stack to each. |

## Tier 3 skills

Anchored Tier 3 skills require the named Tier 2 skill at max rank. Generic Tier 3 skills require any maxed Tier 2 skill; Tier 2 skills have no modifiers of their own.

| Skill | ID | Max | Requires | Effect per rank |
|---|---|---|---|---|
| Crimson Tide | `crimson_tide` | 2 | Any maxed Tier 2 | **R1:** Bleed tick damage also splashes 35% to all other enemies. When a bleeding enemy dies, its remaining Bleed stacks transfer to the nearest living enemy; when Exsanguinate ruptures a stack, copy 1 Bleed stack to the nearest other enemy.<br>**R2:** Bleed tick damage also splashes 50% to all other enemies. When a bleeding enemy dies, its remaining Bleed stacks transfer to the nearest living enemy; when Exsanguinate ruptures a stack, copy 1 Bleed stack to the nearest other enemy. |
| Court of Shadows | `court_of_shadows` | 2 | Umbral Echo | **R1:** Every 2 dodges summons a shadow (max 2 shadows). At end of round, each shadow strikes the lowest-HP living enemy for 35% attack.<br>**R2:** Every 2 dodges summons a shadow (max 3 shadows). At end of round, each shadow strikes the lowest-HP living enemy for 50% attack. |
| Death Incarnate | `death_incarnate` | 2 | Any maxed Tier 2 | **R1:** Executions grant one extra attack this turn and +8% crit chance for the fight (max 3 stacks). Against bosses, the bonus triggers every 4 landed attacks instead.<br>**R2:** Executions grant one extra attack this turn and +12% crit chance for the fight (max 5 stacks). Against bosses, the bonus triggers every 3 landed attacks instead. |
| Nightfall | `nightfall` | 2 | Caltrops | **R1:** If you dodged at least once last round, all enemies are Blinded at round start. Blinded enemies that miss you take 100% attack.<br>**R2:** If you dodged at least once last round, all enemies are Blinded at round start. Blinded enemies that miss you take 150% attack. |
| Death's Encore | `deaths_encore` | 2 | Twin Fang | **R1:** Critical kills grant one extra attack this turn and reset Backstab for your next attack. Critical hits on bosses below 15% HP deal +200% bonus damage instead of executing.<br>**R2:** Critical kills grant one extra attack this turn and reset Backstab for your next attack. Critical hits on bosses below 15% HP deal +300% bonus damage instead of executing. |
| Plaguefather | `plaguefather` | 2 | Any maxed Tier 2 | **R1:** Once per round, enemies suffering both Bleed and Poison take an extra tick of each at 50% power. When a poisoned enemy dies, spread 2 Poison stacks and 1 Bleed stack to all other enemies.<br>**R2:** Once per round, enemies suffering both Bleed and Poison take an extra tick of each at 75% power. When a poisoned enemy dies, spread 3 Poison stacks and 2 Bleed stacks to all other enemies. |
| Shatterpoint | `shatterpoint` | 2 | Any maxed Tier 2 | **R1:** Counterattacks and Backstabs reduce the target's defense by 4% for the fight, up to 30%. Counterattacks can now crit.<br>**R2:** Counterattacks and Backstabs reduce the target's defense by 6% for the fight, up to 45%. Counterattacks can now crit. |
| Shadow Twin | `shadow_twin` | 2 | Fan of Knives | **R1:** Every 3 landed turn attacks, your shadow strikes the same target for 110% attack. If the target is Bleeding, the strike spreads up to 1 Bleed stack to each other enemy.<br>**R2:** Every 2 landed turn attacks, your shadow strikes the same target for 160% attack. If the target is Bleeding, the strike spreads up to 2 Bleed stacks to each other enemy. |
| Assassin's Contract | `assassins_contract` | 2 | Vanishing Act | **R1:** At battle start, mark the highest-max-HP enemy as your Contract. Killing it resets Vanish's once-per-battle use (and Perfect Dodge if owned) and grants an extra attack; at R2 it also grants +20% crit chance for 3 turns. Against a boss, the Contract completes when the boss first falls below 30% HP instead.<br>**R2:** At battle start, mark the highest-max-HP enemy as your Contract. Killing it resets Vanish's once-per-battle use (and Perfect Dodge if owned) and grants an extra attack; at R2 it also grants +20% crit chance for 3 turns. Against a boss, the Contract completes when the boss first falls below 40% HP instead. |
| Perfect Form | `perfect_form` | 2 | Momentum | **R1:** Momentum stacks no longer expire and the cap becomes 6. At max stacks, attacks against enemies below 50% HP deal +20% damage, and critical hits refresh your Bleed and Poison on the target by 1 turn.<br>**R2:** Momentum stacks no longer expire and the cap becomes 8. At max stacks, attacks against enemies below 50% HP deal +30% damage, and critical hits refresh your Bleed and Poison on the target by 2 turns. |

## Combat notes

- Bleed stacks last 3 turns and ignore defense. The current stack cap is `max(2, Opportunity Strike rank + 1)` (2 at rank 1 through 6 at rank 5); adding a stack at the cap replaces the oldest unless Exsanguinate ruptures it. Bled enemies lose 10% defense per Bleed stack, plus Lacerating Strikes.
- Poison deals max-HP damage plus attack damage per stack each turn and refreshes its duration; it only stacks with Toxic Mastery.
- Vanish can trigger once per battle; Perfect Dodge can trigger once per battle.
- Blindness gives the affected enemy's next attack a 50% miss chance, then is consumed.
- Shadow Step, Evasion Mastery, and the dodge package work off Afterimage / Vanish dodges and gear dodges; counters use the normal attack path.
- Tier 2/3 state (Momentum, echoes, shadows, marks, defense shred, Contract, etc.) is scoped to one battle and resets at battle end.
