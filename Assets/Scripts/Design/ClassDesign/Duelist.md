# Duelist (Agility) — Planned Class

**Affinity:** Agility  
**Status:** Implemented — Tier 1, modifiers, Tier 2, Tier 3, combat hooks, and class icon assets are present in the project  
**Source:** `PlannedClasses/planned-classes.md` (Tier 1), `Feedback/third-wave-stages/duelist-tier-2-3.md` (Tier 2/3)  
**Description:** A precision duelist who parries incoming blows, chains crits into extra strikes, builds Focus, and cashes it for a Perfect Strike.

This document records the implemented Duelist kit (Tier 1 foundation plus the Tier 2 and
Tier 3 slate) in the same organization as the other class docs. Skill IDs and tuning values
are implemented in `Skills.cs`; this document remains the design reference for balance review.

**Planned skills:** 10 base skills, 20 modifiers, 20 Tier 2 skills, 11 Tier 3 skills (61 total).

## Shared rules

- **Earning skills:** a run starts with a choice of 1 of 3 skills. Winning battles grants XP; each level-up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade). Completing a lap offers a stat boost or a choice of 3 upgradable owned skills. A boss victory offers a new class skill first (filling with upgrades only when fewer than 3 new skills remain) or a random Epic/Legendary class-appropriate gear reward. Modifiers are only offered once the base skill is owned.
- **Tier gates:** Tier 2 skills require their anchor Tier 1 skill at max rank with all of its modifiers owned (rank 1+). Anchored Tier 3 skills require their named Tier 2 skill at max rank; generic Tier 3 skills require any maxed Tier 2 skill with all its upgrades.
- **Choice nodes:** mutually exclusive pairs are enforced in offers; choosing one removes the other from future offers.
- **Shields:** every class shield absorbs up to 75% of each landed incoming hit (rounded down). The remaining 25%, including the rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health. Shields also use Shield Power and the 2× max HP cap.

## Class mechanics

- **Class fantasy:** A single slender sword, an empty off-hand, and absolute confidence. The Duelist reads the enemy, parries blows, answers with ripostes, turns crits into tempo, and cashes Focus into a Perfect Strike.
- **Unique playstyle:** **Focus** + **Parry/Riposte** + multi-hit Blade Dance/Flurry chains. Everything triggers automatically from attacks, crits, parries, staggers, blinds, and turn starts.
- **Focus:** maximum **6** (increased by upgrades). Starts at **0** each battle and resets after battle. Landing a crit grants **1 Focus** (Focused Strike makes parries grant Focus too). Focus has no innate effect unless a skill uses it; Focused Strike makes each stack boost crits, and Duelist's Pledge spends it automatically.
- **Off-hand restriction:** the Duelist cannot equip any off-hand item — no shield, off-hand weapon, or parrying dagger. Their parry is innate, and the empty off-hand is part of the class identity and balance budget.
- **Control and defenses:** no speed changes; control is stagger (skip next attack) and blind (50% miss). Lower HP than average, with high crit/parry utility.

## Base skills (Tier 1)

| Skill | Rarity | Max | Prerequisite | Effect per rank |
|---|---|---|---|---|
| Precision | Common | 3 | — | **R1:** Attacks have +8% crit chance and crits deal +20% damage<br>**R2:** Attacks have +12% crit chance and crits deal +35% damage<br>**R3:** Attacks have +16% crit chance and crits deal +50% damage |
| Parry | Common | 3 | — | **R1:** When hit, 15% chance to parry: negate the hit and riposte for 120% attack. Ripostes are attacks: they can crit and trigger on-attack effects<br>**R2:** When hit, 20% chance to parry: negate the hit and riposte for 150% attack. Ripostes are attacks: they can crit and trigger on-attack effects<br>**R3:** When hit, 25% chance to parry: negate the hit and riposte for 180% attack. Ripostes are attacks: they can crit and trigger on-attack effects |
| Focused Strike | Common | 3 | — | **R1:** Parries also grant 1 Focus (crits already grant 1). Each Focus grants +3% crit chance and +3% crit damage<br>**R2:** Parries also grant 1 Focus (crits already grant 1). Each Focus grants +4% crit chance and +4% crit damage<br>**R3:** Parries also grant 1 Focus (crits already grant 1). Each Focus grants +5% crit chance and +5% crit damage |
| Blade Dance | Common | 3 | — | **R1:** Every attack has 25% chance to strike an extra time for 60% damage<br>**R2:** Every attack has 35% chance to strike an extra time for 70% damage<br>**R3:** Every attack has 45% chance to strike an extra time for 80% damage; can trigger a third hit |
| Flurry | Uncommon | 3 | — | **R1:** Crits have 35% chance to trigger an extra attack for 60% damage. Max 3 extra attacks per turn; Flurry attacks can crit and trigger Flurry<br>**R2:** Crits have 45% chance to trigger an extra attack for 70% damage. Max 3 extra attacks per turn; Flurry attacks can crit and trigger Flurry<br>**R3:** Crits have 55% chance to trigger an extra attack for 80% damage. Max 3 extra attacks per turn; Flurry attacks can crit and trigger Flurry |
| Disarm | Uncommon | 3 | — | **R1:** Attacks have 18% chance to stagger the target for 1 turn (it skips its next attack). Staggered enemies take extra damage from Ruthless Disarm<br>**R2:** Attacks have 25% chance to stagger the target for 1 turn (it skips its next attack). Staggered enemies take extra damage from Ruthless Disarm<br>**R3:** Attacks have 32% chance to stagger the target for 1 turn (it skips its next attack). Staggered enemies take extra damage from Ruthless Disarm |
| Feint | Rare | 3 | — | **R1:** Attacks have 18% chance to blind the target for 1 turn (50% miss). Attacks against blinded enemies have +12% crit chance<br>**R2:** Attacks have 25% chance to blind the target for 1 turn (50% miss). Attacks against blinded enemies have +18% crit chance<br>**R3:** Attacks have 32% chance to blind the target for 1 turn (50% miss). Attacks against blinded enemies have +24% crit chance |
| Vital Point | Rare | 3 | — | **R1:** Against enemies below 60% HP, crit chance +20% and crits heal 5% max HP<br>**R2:** Against enemies below 60% HP, crit chance +30% and crits heal 7% max HP<br>**R3:** Against enemies below 60% HP, crit chance +40% and crits heal 9% max HP |
| Last Stand | Epic | 2 | — | **R1:** Once per battle, when you would fall below 1 HP, drop to 25% HP, gain 3 Focus, and your next attack is a guaranteed crit dealing +100% damage<br>**R2:** Once per battle, when you would fall below 1 HP, drop to 40% HP, gain 4 Focus, and your next attack is a guaranteed crit dealing +150% damage |
| Duelist's Pledge | Legendary | 2 | — | **R1:** At the start of your turn with 4+ Focus, your next attack becomes a Perfect Strike: it consumes all Focus, is a guaranteed crit, and deals +12% damage per Focus spent. A Perfect Strike counts as a crit for Flurry<br>**R2:** At the start of your turn with 3+ Focus, your next attack becomes a Perfect Strike: it consumes all Focus, is a guaranteed crit, and deals +16% damage per Focus spent. A Perfect Strike counts as a crit for Flurry |

## Tier 1 modifiers

Modifiers are only offered once their base skill is owned. The base skill must be maxed, with all of its modifiers owned, to unlock that base skill's Tier 2 skills.

| Base skill | Modifier | Max | Effect per rank |
|---|---|---|---|
| Precision | Lethal Precision | 2 | **R1:** Precision crit chance +4%; crits ignore 25% of enemy defense<br>**R2:** Precision crit chance +8%; crits ignore 40% of enemy defense |
| Precision | Critical Mastery | 1 | **R1:** Each crit grants +3% damage for the fight (max +30%) |
| Parry | Riposte Mastery | 2 | **R1:** Ripostes deal +20% damage and have +15% crit chance<br>**R2:** Ripostes deal +35% damage and have +25% crit chance |
| Parry | Defensive Riposte | 1 | **R1:** Each parry grants 1 Focus and a shield for 8% max HP |
| Focused Strike | Concentration | 2 | **R1:** Focus cap +1; each Focus also grants +1% damage<br>**R2:** Focus cap +2; each Focus also grants +2% damage |
| Focused Strike | Focused Mind | 1 | **R1:** Each time you gain Focus, heal 2% max HP (at most once per hit) |
| Blade Dance | Whirling Blade | 2 | **R1:** Blade Dance extra hits deal +20% damage and each extra hit grants 1 Focus<br>**R2:** Blade Dance extra hits deal +35% damage and each extra hit grants 1 Focus |
| Blade Dance | Blade Dance Mastery | 1 | **R1:** Blade Dance chance +10%; extra hits can trigger Blade Dance again (max 3 extra hits per turn) |
| Flurry | Blade Storm | 2 | **R1:** Flurry extra attacks deal +15% damage and gain +10% crit chance<br>**R2:** Flurry extra attacks deal +30% damage and gain +20% crit chance |
| Flurry | Endless Blades | 1 | **R1:** Flurry's per-turn limit rises from 3 to 5 extra attacks; each Flurry attack grants 1 Focus |
| Disarm | Silencing Flourish | 1 | **R1:** When Disarm triggers, gain 1 Focus and your next attack has +25% crit chance |
| Disarm | Ruthless Disarm | 2 | **R1:** Disarm chance +5%; staggered enemies take +10% damage from you<br>**R2:** Disarm chance +10%; staggered enemies take +18% damage from you |
| Feint | Misdirection | 1 | **R1:** Attacks against blinded enemies cannot miss and deal +12% damage |
| Feint | Feint Mastery | 2 | **R1:** Feint chance +6%; blinded enemies take +8% damage from crits<br>**R2:** Feint chance +12%; blinded enemies take +15% damage from crits |
| Vital Point | Executioner | 1 | **R1:** Vital Point applies below 75% HP and grants +10% damage against enemies below the threshold |
| Vital Point | Vital Mastery | 2 | **R1:** Vital Point crit bonus +10%; crits against enemies below the threshold heal an extra 3% max HP<br>**R2:** Vital Point crit bonus +15%; crits against enemies below the threshold heal an extra 5% max HP |
| Last Stand | Last Breath | 1 | **R1:** When Last Stand triggers, deal 100% of your attack to all enemies and gain 1 extra Focus |
| Last Stand | Undying Edge | 2 | **R1:** When Last Stand triggers, gain 20% damage reduction for 2 turns and heal 5% max HP each turn for 2 turns<br>**R2:** When Last Stand triggers, gain 30% damage reduction for 2 turns and heal 8% max HP each turn for 2 turns |
| Duelist's Pledge | Duelist's Honor | 2 | **R1:** Perfect Strike also strikes an extra time for 50% damage and grants a shield for 10% max HP<br>**R2:** Perfect Strike also strikes an extra time for 70% damage and grants a shield for 15% max HP |
| Duelist's Pledge | Pledge Mastery | 1 | **R1:** Perfect Strike consumes only half your Focus (rounded down) and deals +15% damage per Focus spent |

## Tier 2 skills

| Choice-node pairs (mutually exclusive) | Normal Tier 2 skills |
|---|---|
| Flowing Steel ↔ Focused Duelist | Reflexive Control |
| Riposte Cascade ↔ Relentless Advance | Blinding Dance |
| Sundering Blades ↔ Perfect Riposte | Relentless Pursuit |
| Coup de Grace ↔ Cornered Beast | Opening Gambit |
| Blade Cyclone ↔ Piercing Thrust | Vital Flow |
|  | Gathering Steel |
|  | Perfect Clarity |
|  | Duelist's Poise |
|  | Lone Duel |
|  | Staggering Blow |

All Tier 2 skills require their anchor base skill at max rank with all of that base skill's modifiers owned (rank 1+).

| Skill | Max | Requires | Excludes | Effect per rank |
|---|---|---|---|---|
| Flowing Steel | 2 | Flurry | Focused Duelist | **R1:** Each extra attack or extra hit grants 1 Flow stack (max 5) for the fight: +2% crit chance and +1% crit damage per stack. Triggers off extra attacks (Flurry, gear, Blade Dance) and extra hits (Blade Dance, Duelist's Honor); excludes ripostes/counters<br>**R2:** Each extra attack or extra hit grants 1 Flow stack (max 7) for the fight: +3% crit chance and +2% crit damage per stack. Triggers off extra attacks (Flurry, gear, Blade Dance) and extra hits (Blade Dance, Duelist's Honor); excludes ripostes/counters |
| Focused Duelist | 2 | Focused Strike | Flowing Steel | **R1:** Each Focus also grants +1% damage reduction (up to +6%). While you have 4+ Focus, your attacks deal +10% damage and cannot miss. When you spend Focus, gain a shield equal to 4% max HP per Focus spent (once per spend)<br>**R2:** Each Focus also grants +2% damage reduction (up to +12%). While you have 3+ Focus, your attacks deal +15% damage and cannot miss. When you spend Focus, gain a shield equal to 6% max HP per Focus spent (once per spend) |
| Riposte Cascade | 2 | Parry | Relentless Advance | **R1:** When Parry triggers, perform a second riposte at 55% power. If either riposte crits, gain 1 additional Focus and your next attack has +10% crit chance<br>**R2:** When Parry triggers, perform a second riposte at 75% power. If either riposte crits, gain 1 additional Focus and your next attack has +15% crit chance |
| Relentless Advance | 2 | Disarm | Riposte Cascade | **R1:** Attacks against staggered or blinded enemies gain +15% crit chance and ignore 10% defense. When you apply stagger or blind to an enemy, gain 1 Focus (once per action)<br>**R2:** Attacks against staggered or blinded enemies gain +25% crit chance and ignore 18% defense. When you apply stagger or blind to an enemy, gain 1 Focus (once per action) |
| Sundering Blades | 2 | Blade Dance | Perfect Riposte | **R1:** Each extra hit or extra attack reduces the target's defense by 2% for the fight, up to 18%. Against staggered enemies this reduction is doubled<br>**R2:** Each extra hit or extra attack reduces the target's defense by 3% for the fight, up to 28%. Against staggered enemies this reduction is doubled |
| Perfect Riposte | 2 | Parry | Sundering Blades | **R1:** Ripostes against blinded or staggered enemies are guaranteed critical hits and deal +20% critical damage. If a riposte kills its target, your next attack is a guaranteed critical hit<br>**R2:** Ripostes against blinded or staggered enemies are guaranteed critical hits and deal +35% critical damage. If a riposte kills its target, your next attack is a guaranteed critical hit |
| Coup de Grace | 2 | Vital Point | Cornered Beast | **R1:** Critical hits against enemies below 40% HP deal +20% damage and heal 3% max HP<br>**R2:** Critical hits against enemies below 50% HP deal +35% damage and heal 5% max HP |
| Cornered Beast | 2 | Last Stand | Coup de Grace | **R1:** While below 50% HP, gain +10% parry chance and +12% damage. Each parry below the threshold heals 2% max HP and grants 1 Focus<br>**R2:** While below 60% HP, gain +16% parry chance and +20% damage. Each parry below the threshold heals 3% max HP and grants 1 Focus |
| Blade Cyclone | 2 | Blade Dance | Piercing Thrust | **R1:** Every 3rd extra hit also strikes all other enemies for 45% attack. If no other enemies exist, it instead hits the primary target again for 25% attack<br>**R2:** Every 2nd extra hit also strikes all other enemies for 65% attack. If no other enemies exist, it instead hits the primary target again for 40% attack |
| Piercing Thrust | 2 | Precision | Blade Cyclone | **R1:** Your attacks ignore 15% of enemy defense. When only one enemy remains, your attacks deal +10% more damage and critical hits ignore an additional 10% defense<br>**R2:** Your attacks ignore 25% of enemy defense. When only one enemy remains, your attacks deal +15% more damage and critical hits ignore an additional 10% defense |
| Reflexive Control | 2 | Parry | — | **R1:** Your ripostes roll Disarm and Feint at 50% of their normal chance. A riposte that staggers or blinds grants 1 Focus<br>**R2:** Your ripostes roll Disarm and Feint at 75% of their normal chance. A riposte that staggers or blinds grants 1 Focus |
| Blinding Dance | 2 | Feint | — | **R1:** When a blinded enemy misses you, gain 1 Focus and your next attack against that enemy has +15% crit chance (once per enemy turn; stacks up to 2)<br>**R2:** When a blinded enemy misses you, gain 1 Focus and your next attack against that enemy has +25% crit chance (once per enemy turn; stacks up to 3) |
| Relentless Pursuit | 2 | Disarm | — | **R1:** Staggered enemies take +8% damage from you. When a stagger expires, your next attack against that enemy has +15% crit chance<br>**R2:** Staggered enemies take +12% damage from you. When a stagger expires, your next attack against that enemy has +25% crit chance |
| Opening Gambit | 2 | Precision | — | **R1:** The first attack of each battle is a guaranteed critical hit dealing +40% damage. Every 3rd turn, your first attack also has +15% crit chance<br>**R2:** The first attack of each battle is a guaranteed critical hit dealing +60% damage. Every 2nd turn, your first attack also has +20% crit chance |
| Vital Flow | 2 | Vital Point | — | **R1:** The first critical hit each turn heals 2% max HP even when the target is above Vital Point's threshold<br>**R2:** The first critical hit each turn heals 3% max HP even when the target is above Vital Point's threshold |
| Gathering Steel | 2 | Blade Dance | — | **R1:** Every 3rd extra hit grants 1 Focus and increases your next main attack's damage by 10% (stacks up to 2; consumed on main attack)<br>**R2:** Every 2nd extra hit grants 1 Focus and increases your next main attack's damage by 15% (stacks up to 3; consumed on main attack) |
| Perfect Clarity | 2 | Focused Strike | — | **R1:** When you would gain Focus while at cap, instead gain +8% crit damage for your next attack (stacks up to 2)<br>**R2:** When you would gain Focus while at cap, instead gain +12% crit damage for your next attack (stacks up to 3) |
| Duelist's Poise | 2 | Parry | — | **R1:** While you have 3+ Focus, gain +5% parry chance and you cannot be staggered or blinded<br>**R2:** While you have 2+ Focus, gain +8% parry chance and you cannot be staggered or blinded |
| Lone Duel | 2 | Precision | — | **R1:** While only one enemy remains, gain +8% parry chance and +10% critical damage<br>**R2:** While only one enemy remains, gain +14% parry chance and +16% critical damage |
| Staggering Blow | 2 | Disarm | — | **R1:** Every 3rd landed attack against a staggered enemy triggers a free riposte for 80% attack (counts as a riposte; can crit; cannot trigger itself)<br>**R2:** Every 2nd landed attack against a staggered enemy triggers a free riposte for 120% attack (counts as a riposte; can crit; cannot trigger itself) |

## Tier 3 skills

Anchored Tier 3 skills require the named Tier 2 skill at max rank; if that Tier 2 skill belongs to a choice-node pair, its partner is mutually exclusive. Generic Tier 3 skills require any maxed Tier 2 skill; Tier 2 skills have no modifiers of their own.

| Skill | Max | Requires | Effect per rank |
|---|---|---|---|
| Endless Tempest | 2 | Flowing Steel | **R1:** Flow stacks no longer expire (already for the fight) and the cap rises to 9. At 6+ Flow, your extra attacks and extra hits cannot miss and deal +25% damage; every 5th extra hit triggers one free Blade Dance hit<br>**R2:** Flow stacks no longer expire (already for the fight) and the cap rises to 12. At 8+ Flow, your extra attacks and extra hits cannot miss and deal +40% damage; every 4th extra hit triggers one free Blade Dance hit |
| Perfect Duelist | 2 | Focused Duelist | **R1:** While you have 4+ Focus, your attacks deal +20% damage, critical hits grant +1 additional Focus (once per turn), and shields from spending Focus are 50% stronger. At 6+ Focus, your next attack also cannot miss<br>**R2:** While you have 3+ Focus, your attacks deal +30% damage, critical hits grant +1 additional Focus (once per turn), and shields from spending Focus are 75% stronger. At 5+ Focus, your next attack also cannot miss |
| Mirror of Steel | 2 | Riposte Cascade | **R1:** Riposte Cascade's second riposte deals 100% power, and if it crits it triggers a third riposte at 50% power (max once per parry). Each parry heals 3% max HP<br>**R2:** Riposte Cascade's second riposte deals 125% power, and if it crits it triggers a third riposte at 70% power (max once per parry). Each parry heals 5% max HP |
| Duelist's Verdict | 2 | Coup de Grace | **R1:** The first time each battle a critical hit drops a non-boss enemy below 25% HP, execute it; against bosses instead deal +80% bonus damage. Executions grant 1 extra attack this turn and 1 Focus<br>**R2:** The first time each battle a critical hit drops a non-boss enemy below 35% HP, execute it; against bosses instead deal +120% bonus damage. Executions grant 1 extra attack this turn and 1 Focus |
| Last Argument | 2 | Cornered Beast | **R1:** While below 50% HP, your parries grant +2 Focus instead of 1 and each critical hit heals 4% max HP. The first time each battle you would fall below 1 HP while below the threshold, spend 4 Focus if you have it to survive at 1 HP and gain a shield for 20% max HP<br>**R2:** While below 60% HP, your parries grant +2 Focus instead of 1 and each critical hit heals 6% max HP. The first time each battle you would fall below 1 HP while below the threshold, spend 4 Focus if you have it to survive at 1 HP and gain a shield for 30% max HP |
| Heartseeker | 2 | Piercing Thrust | **R1:** Piercing Thrust ignores 40% defense total. While only one enemy remains, critical hits deal +30% critical damage and reduce that enemy's damage dealt by 15% for 1 turn<br>**R2:** Piercing Thrust ignores 60% defense total. While only one enemy remains, critical hits deal +50% critical damage and reduce that enemy's damage dealt by 25% for 1 turn |
| Thousand-Blade Hurricane | 2 | Blade Cyclone | **R1:** Blade Cyclone triggers every 2nd extra hit and its other-enemy damage rises to 65%. With one enemy, its repeat strike is 40%; cyclone hits can trigger Blade Dance's chance but cannot trigger another cyclone<br>**R2:** Blade Cyclone triggers every 1st extra hit and its other-enemy damage rises to 90%. With one enemy, its repeat strike is 60%; cyclone hits can trigger Blade Dance's chance but cannot trigger another cyclone |
| Grandmaster's Poise | 2 | Any maxed Tier 2 | **R1:** Your first attack each turn cannot miss and gains +10% crit chance. Each critical hit grants +4% crit damage for the fight (max 5 stacks)<br>**R2:** Your first attack each turn cannot miss and gains +15% crit chance. Each critical hit grants +6% crit damage for the fight (max 8 stacks) |
| Flawless Guard | 2 | Any maxed Tier 2 | **R1:** Gain +5% parry chance. Each parry grants a shield equal to 6% max HP and makes your next attack deal +15% damage<br>**R2:** Gain +8% parry chance. Each parry grants a shield equal to 9% max HP and makes your next attack deal +25% damage |
| Duelist's Crown | 2 | Any maxed Tier 2 | **R1:** At battle start gain 2 Focus, and your first attack each battle is a guaranteed critical hit dealing +50% damage. Whenever you spend Focus, gain +3% crit damage for the fight (max 5 stacks)<br>**R2:** At battle start gain 3 Focus, and your first attack each battle is a guaranteed critical hit dealing +80% damage. Whenever you spend Focus, gain +5% crit damage for the fight (max 8 stacks) |
| Piercing Crescendo | 2 | Any maxed Tier 2 | **R1:** Every 3rd consecutive landed attack against the same enemy ignores all defense and grants 1 Focus. Critical hits against that enemy deal +15% damage<br>**R2:** Every 2nd consecutive landed attack against the same enemy ignores all defense and grants 1 Focus. Critical hits against that enemy deal +25% damage |

## Design notes

- **Focus rules:** Focus starts at 0 each battle and resets at battle end. A Perfect Strike consumes Focus, counts as a crit for Flurry, and can be modified by Duelist's Honor and Pledge Mastery.
- **Off-hand restriction:** the Duelist cannot equip any off-hand item; Parry is the class's innate defensive layer. Lower HP is balanced by high crit, parry, and multi-hit utility.
- **Choice-pair legality:** Flowing Steel ↔ Focused Duelist; Riposte Cascade ↔ Relentless Advance; Sundering Blades ↔ Perfect Riposte; Coup de Grace ↔ Cornered Beast; Blade Cyclone ↔ Piercing Thrust. Anchored Tier 3 skills are locked if their Tier 2 prerequisite's partner was chosen.
- **Anti-recursion and caps:** extra hits do not recursively trigger themselves, riposte chains are capped per parry, once-per-turn Focus triggers are explicit, and Flow stacks cap at 5/7 (or 9/12 with Endless Tempest). Battle-local state resets at battle end.
