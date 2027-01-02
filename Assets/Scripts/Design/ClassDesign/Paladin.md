# Paladin (Strength) — Implemented Class

**ID:** `paladin`  
**Affinity:** Strength  
**Implemented in:** `Skills.cs`, `PaladinBattle.cs`, `PaladinTier23.cs`, `Combat.cs`  
**Description:** Shields, holy fire and self-healing; turns defense and blocked blows into damage.

Uses Strength + Standard gear. This document lists every currently implemented Paladin skill and modifier with its code-defined rank values.

**Implemented skills:** 10 base skills, 18 modifiers, 20 Tier 2 skills, 11 Tier 3 skills (59 total).

## Shared rules

- **Earning skills:** a run starts with a choice of 1 of 3 skills. Winning battles grants XP; each level-up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade). Completing a lap offers a stat boost or a choice of 3 upgradable owned skills. A boss victory offers a new class skill first (filling with upgrades only when fewer than 3 new skills remain) or a random Epic/Legendary class-appropriate gear reward. Modifiers are only offered once the base skill is owned.
- **Tier gates:** Tier 2 skills require their anchor Tier 1 skill at max rank with all of its modifiers owned (rank 1+). Anchored Tier 3 skills require their named Tier 2 skill at max rank; generic Tier 3 skills require any maxed Tier 2 skill with all its upgrades.
- **Choice nodes:** mutually exclusive pairs are enforced in offers; choosing one removes the other from future offers.
- **Shields:** every class shield absorbs up to 75% of each landed incoming hit (rounded down). The remaining 25%, including the rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health. Shields also use Shield Power and the 2× max HP cap.

## Base skills (Tier 1)

| Skill | ID | Max | Prerequisite | Effect per rank |
|---|---|---|---|---|
| Sacred Barrier | `sacred_shield` | 3 | — | **R1:** At battle start, gain a barrier equal to 10% of max HP; it absorbs 75% of incoming damage and 25% still hits health<br>**R2:** At battle start, gain a barrier equal to 14% of max HP; it absorbs 75% of incoming damage and 25% still hits health<br>**R3:** At battle start, gain a barrier equal to 18% of max HP; it absorbs 75% of incoming damage and 25% still hits health |
| Lay on Hands | `lay_on_hands` | 3 | — | **R1:** Once per battle below 50% HP, heal 12% of max HP<br>**R2:** Once per battle below 50% HP, heal 16% of max HP<br>**R3:** Once per battle below 50% HP, heal 20% of max HP |
| Crusader's Smite | `crusaders_smite` | 3 | — | **R1:** Attacks have a 20% chance to deal +30% damage and grant a barrier equal to 3% of max HP; barriers absorb 75% of incoming damage and 25% still hits health<br>**R2:** Attacks have a 25% chance to deal +40% damage and grant a barrier equal to 4% of max HP; barriers absorb 75% of incoming damage and 25% still hits health<br>**R3:** Attacks have a 30% chance to deal +50% damage and grant a barrier equal to 5% of max HP; barriers absorb 75% of incoming damage and 25% still hits health |
| Consecration | `consecration` | 3 | — | **R1:** At round start while your barrier is active, deal 40% attack plus 150% defense, split across enemies<br>**R2:** At round start while your barrier is active, deal 55% attack plus 150% defense, split across enemies<br>**R3:** At round start while your barrier is active, deal 70% attack plus 150% defense, split across enemies |
| Aegis of Faith | `aegis_of_faith` | 3 | — | **R1:** While your barrier is active, take 8% less damage<br>**R2:** While your barrier is active, take 12% less damage<br>**R3:** While your barrier is active, take 16% less damage |
| Retribution | `retribution` | 3 | — | **R1:** When your barrier absorbs damage, deal 35% attack to the attacker<br>**R2:** When your barrier absorbs damage, deal 50% attack to the attacker<br>**R3:** When your barrier absorbs damage, deal 65% attack to the attacker |
| Devout Strike | `devout_strike` | 3 | — | **R1:** Every 4 landed attacks, heal 4% of max HP<br>**R2:** Every 3 landed attacks, heal 5% of max HP<br>**R3:** Every 2 landed attacks, heal 6% of max HP |
| Radiant Ward | `radiant_ward` | 3 | — | **R1:** In battle, healing also grants a barrier equal to 25% of the HP restored; barriers absorb 75% of incoming damage and 25% still hits health<br>**R2:** In battle, healing also grants a barrier equal to 35% of the HP restored; barriers absorb 75% of incoming damage and 25% still hits health<br>**R3:** In battle, healing also grants a barrier equal to 45% of the HP restored; barriers absorb 75% of incoming damage and 25% still hits health |
| Judgment | `judgment` | 2 | — | **R1:** Every 5 landed attacks deal +60% damage and make the target take 20% more damage for 1 round<br>**R2:** Every 4 landed attacks deal +90% damage and make the target take 20% more damage for 1 round |
| Avatar of Light | `avatar_of_light` | 2 | — | **R1:** While your barrier is active, attacks deal +20% damage; it absorbs 75% of incoming damage and 25% still hits health; once per battle when it breaks, heal 10% and gain a new barrier equal to 15% of max HP<br>**R2:** While your barrier is active, attacks deal +30% damage; it absorbs 75% of incoming damage and 25% still hits health; once per battle when it breaks, heal 15% and gain a new barrier equal to 20% of max HP |

## Tier 1 modifiers

Modifiers are only offered once their base skill is owned. The base skill must be maxed, with all of its modifiers owned, to unlock that base skill's Tier 2 skills.

| Base skill | Modifier | ID | Ranks | Effect per rank |
|---|---|---|---|---|
| Sacred Barrier | Sanctuary | `sanctuary` | 2 | **R1:** Sacred Barrier grants +3% max HP more barrier<br>**R2:** Sacred Barrier grants +5% max HP more barrier |
| Sacred Barrier | Faithful Aegis | `faithful_aegis` | 2 | **R1:** While your barrier is active, take 3% less damage<br>**R2:** While your barrier is active, take 5% less damage |
| Lay on Hands | Divine Grace | `divine_grace` | 1 | **R1:** Lay on Hands threshold becomes 60% HP |
| Lay on Hands | Tender Mercy | `tender_mercy` | 2 | **R1:** Lay on Hands heals +4% max HP<br>**R2:** Lay on Hands heals +6% max HP |
| Crusader's Smite | Zealotry | `zealotry` | 2 | **R1:** Crusader's Smite chance +8%<br>**R2:** Crusader's Smite chance +12% |
| Crusader's Smite | Radiant Edge | `radiant_edge` | 2 | **R1:** Smite bonus damage +15%<br>**R2:** Smite bonus damage +25% |
| Consecration | Hallowed Ground | `hallowed_ground` | 2 | **R1:** Consecration damage +25%<br>**R2:** Consecration damage +40% |
| Consecration | Sacred Renewal | `sacred_renewal` | 1 | **R1:** Consecration heals 1% max HP per enemy hit, once per cast |
| Aegis of Faith | Steadfast | `steadfast` | 2 | **R1:** Aegis reduction +4%<br>**R2:** Aegis reduction +6% |
| Retribution | Vengeful Light | `vengeful_light` | 2 | **R1:** Retribution damage +15%<br>**R2:** Retribution damage +25% |
| Retribution | Wrathful Barrier | `wrathful_shield` | 1 | **R1:** Retribution also deals 25% damage to other enemies |
| Devout Strike | Fervor | `fervor` | 2 | **R1:** Devout Strike requires 1 fewer attack<br>**R2:** Devout Strike requires 2 fewer attacks |
| Devout Strike | Blessed Vigor | `blessed_vigor` | 2 | **R1:** Devout Strike heal +2% max HP<br>**R2:** Devout Strike heal +3% max HP |
| Radiant Ward | Brilliant Ward | `brilliant_ward` | 2 | **R1:** Radiant Ward conversion +10%<br>**R2:** Radiant Ward conversion +15% |
| Judgment | Final Verdict | `final_verdict` | 2 | **R1:** Judgment requires 1 fewer attack<br>**R2:** Judgment requires 2 fewer attacks |
| Judgment | Weight of Law | `weight_of_law` | 1 | **R1:** Judgment bonus damage +30% |
| Avatar of Light | Dawnbringer | `dawnbringer` | 2 | **R1:** Avatar damage bonus while your barrier is active +10%<br>**R2:** Avatar damage bonus while your barrier is active +15% |
| Avatar of Light | Second Dawn | `second_dawn` | 1 | **R1:** Avatar barrier-break trigger can happen twice per battle |

## Tier 2 skills

| Choice-node pairs (mutually exclusive) | Normal Tier 2 skills |
|---|---|
| Martyr's Vow ↔ Unburdened Faith | Chains of Light |
| Sword of Faith ↔ Sanctified Strikes | Penitent's Fury |
| Verdict of the Just ↔ Righteous Fury | Standard of Dawn |
| Sanctified Flame ↔ Dawnfire Brand | Wrathful Reckoning |
| Charged Faith ↔ Battle Trance | Vengeful Mark |
|  | Aegis Pulse |
|  | Stalwart Heart |
|  | Holy Charge |
|  | Shield Bash |
|  | Relic of the Dawn |

All Tier 2 skills require their anchor base skill at max rank with all of that base skill's modifiers owned (rank 1+).

| Skill | ID | Max | Requires | Excludes | Effect per rank |
|---|---|---|---|---|---|
| Martyr's Vow | `martyrs_vow` | 2 | Sacred Barrier | Unburdened Faith | **R1:** Barrier absorption stores 35% of absorbed damage as Zeal (cap 10% max HP). Consecration consumes all Zeal and adds 100% of the stored amount to its total damage (split normally). If your barrier breaks, stored Zeal is released as damage to all enemies equal to the stored amount, then Zeal resets.<br>**R2:** Barrier absorption stores 50% of absorbed damage as Zeal (cap 16% max HP). Consecration consumes all Zeal and adds 100% of the stored amount to its total damage (split normally). If your barrier breaks, stored Zeal is released as damage to all enemies equal to the stored amount, then Zeal resets. |
| Unburdened Faith | `unburdened_faith` | 2 | Aegis of Faith | Martyr's Vow | **R1:** You cannot gain a barrier. Any attempted barrier gain instead heals you for 50% of that amount (overheal is lost) and does not count as a barrier gain for Aegis Pulse or Radiance. While you have no barrier, take 6% less damage; if Retribution is owned, it triggers on every enemy hit even when no barrier absorbs damage.<br>**R2:** You cannot gain a barrier. Any attempted barrier gain instead heals you for 75% of that amount (overheal is lost) and does not count as a barrier gain for Aegis Pulse or Radiance. While you have no barrier, take 10% less damage; if Retribution is owned, it triggers on every enemy hit even when no barrier absorbs damage. |
| Sword of Faith | `sword_of_faith` | 2 | Crusader's Smite | Sanctified Strikes | **R1:** Your attacks add bonus damage equal to 30% of your defense.<br>**R2:** Your attacks add bonus damage equal to 50% of your defense. |
| Sanctified Strikes | `sanctified_strikes` | 2 | Consecration | Sword of Faith | **R1:** Every 3 landed turn attacks while your barrier is active casts a focused Consecration on the target at 45% of normal Consecration damage.<br>**R2:** Every 2 landed turn attacks while your barrier is active casts a focused Consecration on the target at 65% of normal Consecration damage. |
| Verdict of the Just | `verdict_of_the_just` | 2 | Judgment | Righteous Fury | **R1:** When Judgment's stun is blocked by boss immunity, instead deal +50% attack bonus damage and grant a barrier equal to 4% max HP. Stunned enemies take +15% damage from you.<br>**R2:** When Judgment's stun is blocked by boss immunity, instead deal +80% attack bonus damage and grant a barrier equal to 6% max HP. Stunned enemies take +25% damage from you. |
| Righteous Fury | `righteous_fury` | 2 | Judgment | Verdict of the Just | **R1:** Each critical hit counts as 1 extra landed attack toward your next Judgment and grants a barrier equal to 2% max HP.<br>**R2:** Each critical hit counts as 2 extra landed attacks toward your next Judgment and grants a barrier equal to 3% max HP. |
| Sanctified Flame | `sanctified_flame` | 2 | Radiant Ward | Dawnfire Brand | **R1:** Battle healing deals 60% of actual HP restored as damage split across all enemies. Once per round, overheal becomes a barrier equal to 25% of the excess.<br>**R2:** Battle healing deals 90% of actual HP restored as damage split across all enemies. Once per round, overheal becomes a barrier equal to 40% of the excess. |
| Dawnfire Brand | `dawnfire_brand` | 2 | Consecration | Sanctified Flame | **R1:** The first landed attack each round while your barrier is active applies Dawnburn to the target for 2 turns (3% max HP per turn). Enemies burning from Dawnburn take +10% damage from Smite and Consecration.<br>**R2:** The first landed attack each round while your barrier is active applies Dawnburn to the target for 2 turns (5% max HP per turn). Enemies burning from Dawnburn take +15% damage from Smite and Consecration. |
| Charged Faith | `charged_faith` | 2 | Consecration | Battle Trance | **R1:** Gaining a barrier or being healed grants 1 Charge (max 3; once per barrier gain/heal event). At max Charges, your next Consecration triggers twice; the second cast deals 75% power, then Charges reset.<br>**R2:** Gaining a barrier or being healed grants 1 Charge (max 2; once per barrier gain/heal event). At max Charges, your next Consecration triggers twice; the second cast deals 100% power, then Charges reset. |
| Battle Trance | `battle_trance` | 2 | Devout Strike | Charged Faith | **R1:** Each landed turn attack grants 1 Trance stack (max 4): +4% attack per stack for the fight; at max stacks also gain +10% crit chance.<br>**R2:** Each landed turn attack grants 1 Trance stack (max 6): +6% attack per stack for the fight; at max stacks also gain +15% crit chance. |
| Chains of Light | `chains_of_light` | 2 | Judgment | — | **R1:** When Judgment triggers, its stun also chains to one other enemy for 1 turn if stoppable. Stunned enemies take +10% damage from Consecration.<br>**R2:** When Judgment triggers, its stun also chains to one other enemy for 1 turn if stoppable. Stunned enemies take +15% damage from Consecration. |
| Penitent's Fury | `penitents_fury` | 2 | Retribution | — | **R1:** Taking health damage grants 1 Penance stack (max 5): +4% attack and +2% damage reduction per stack for the fight.<br>**R2:** Taking health damage grants 1 Penance stack (max 7): +6% attack and +3% damage reduction per stack for the fight. |
| Standard of Dawn | `standard_of_dawn` | 2 | Consecration | — | **R1:** At battle start, plant a banner for 4 rounds: Consecration, Retribution, and Smite deal +20% damage. When the banner expires, heal 5% max HP.<br>**R2:** At battle start, plant a banner for 5 rounds: Consecration, Retribution, and Smite deal +30% damage. When the banner expires, heal 8% max HP. |
| Wrathful Reckoning | `wrathful_reckoning` | 2 | Radiant Ward | — | **R1:** When your barrier breaks, your next 2 attacks deal +30% damage and cannot miss.<br>**R2:** When your barrier breaks, your next 3 attacks deal +50% damage and cannot miss. |
| Vengeful Mark | `vengeful_mark` | 2 | Retribution | — | **R1:** An enemy that hits you becomes Vengeful for 2 turns. Your next attack against a Vengeful enemy cannot miss and deals +30% damage, consuming the mark.<br>**R2:** An enemy that hits you becomes Vengeful for 2 turns. Your next attack against a Vengeful enemy cannot miss and deals +50% damage, consuming the mark. |
| Aegis Pulse | `aegis_pulse` | 2 | Sacred Barrier | — | **R1:** Gaining a barrier deals 25% attack + 25% defense to all enemies, once per round.<br>**R2:** Gaining a barrier deals 40% attack + 40% defense to all enemies, once per round. |
| Stalwart Heart | `stalwart_heart` | 2 | Lay on Hands | — | **R1:** Once per battle when you fall below 40% HP, take 20% less damage for 2 rounds and heal 5% max HP at the start of each of those 2 rounds.<br>**R2:** Once per battle when you fall below 40% HP, take 30% less damage for 2 rounds and heal 8% max HP at the start of each of those 2 rounds. |
| Holy Charge | `holy_charge` | 2 | Crusader's Smite | — | **R1:** Your first attack each battle deals +50% damage, cannot miss, and grants a barrier equal to 5% max HP. If it kills, gain an extra attack.<br>**R2:** Your first attack each battle deals +80% damage, cannot miss, and grants a barrier equal to 8% max HP. If it kills, gain an extra attack. |
| Shield Bash | `shield_bash` | 2 | Aegis of Faith | — | **R1:** Every 3 barrier absorptions stun the attacker for 1 turn and deal 40% attack + 80% defense damage to it.<br>**R2:** Every 2 barrier absorptions stun the attacker for 1 turn and deal 60% attack + 120% defense damage to it. |
| Relic of the Dawn | `relic_of_the_dawn` | 2 | Sacred Barrier | — | **R1:** At battle start, gain one random Dawn Blessing: Blade +15% attack; Wall +15% defense; Mending +20% healing received; Ward +15% barrier strength.<br>**R2:** At battle start, gain one random Dawn Blessing: Blade +25% attack; Wall +25% defense; Mending +30% healing received; Ward +25% barrier strength. |

## Tier 3 skills

Anchored Tier 3 skills require the named Tier 2 skill at max rank. Generic Tier 3 skills require any maxed Tier 2 skill; Tier 2 skills have no modifiers of their own.

| Skill | ID | Max | Requires | Effect per rank |
|---|---|---|---|---|
| Unbroken Oath | `unbroken_oath` | 2 | Martyr's Vow | **R1:** Once per battle, lethal damage instead leaves you at 1 HP. Your barrier bursts, dealing stored Zeal + 80% defense damage to all enemies, and you heal 10% max HP.<br>**R2:** Once per battle, lethal damage instead leaves you at 1 HP. Your barrier bursts, dealing stored Zeal + 120% defense damage to all enemies, and you heal 15% max HP. |
| Radiant Paragon | `radiant_paragon` | 2 | Any maxed Tier 2 | **R1:** Healing, barrier absorption, and stunning each grant 1 Radiance (max 6; barrier absorption max once per enemy turn). At max Radiance, your next landed attack is a guaranteed Judgment critical hit and heals 6% max HP, then Radiance resets.<br>**R2:** Healing, barrier absorption, and stunning each grant 1 Radiance (max 5; barrier absorption max once per enemy turn). At max Radiance, your next landed attack is a guaranteed Judgment critical hit and heals 8% max HP, then Radiance resets. |
| Eternal Sanctum | `eternal_sanctum` | 2 | Any maxed Tier 2 | **R1:** Consecration also triggers at round start without an active barrier at 50% power (if barrier is active, only the normal full Consecration triggers). Each heal grants 1 Sanctum stack (max 3): your next Consecration deals +10% damage per stack, then stacks reset.<br>**R2:** Consecration also triggers at round start without an active barrier at 75% power (if barrier is active, only the normal full Consecration triggers). Each heal grants 1 Sanctum stack (max 3): your next Consecration deals +15% damage per stack, then stacks reset. |
| Crusader's Ascension | `crusaders_ascension` | 2 | Any maxed Tier 2 | **R1:** Smite and Judgment each grant 1 Crusade stack (max 6): +4% attack and +2% defense per stack for the fight. At max stacks, every 3rd landed attack triggers both Smite and Judgment together.<br>**R2:** Smite and Judgment each grant 1 Crusade stack (max 4): +6% attack and +3% defense per stack for the fight. At max stacks, every 3rd landed attack triggers both Smite and Judgment together. |
| Host of Light | `host_of_light` | 2 | Relic of the Dawn | **R1:** Every 3rd round, a Spirit Paladin fights for 2 rounds. It attacks for 50% attack + defense and casts Consecration at 50% power.<br>**R2:** Every 3rd round, a Spirit Paladin fights for 2 rounds. It attacks for 75% attack + defense and casts Consecration at 50% power. |
| Everlasting Sanctuary | `everlasting_sanctuary` | 2 | Any maxed Tier 2 | **R1:** At round start, if your barrier is below 4% max HP, restore it to that amount.<br>**R2:** At round start, if your barrier is below 6% max HP, restore it to that amount. |
| Guilty Verdict | `guilty_verdict` | 2 | Chains of Light | **R1:** Enemies stunned or hit by Judgment become Guilty for 2 turns: they take +20% damage from you and cannot regenerate. On death, Guilt spreads to the nearest living enemy with refreshed duration.<br>**R2:** Enemies stunned or hit by Judgment become Guilty for 3 turns: they take +30% damage from you and cannot regenerate. On death, Guilt spreads to the nearest living enemy with refreshed duration. |
| Final Judgment | `final_judgment` | 2 | Chains of Light | **R1:** Judgment counts each landed attack twice toward its trigger, doubling its trigger rate. Judgment bonus damage ignores 50% of target defense and gains +25% bonus damage.<br>**R2:** Judgment counts each landed attack twice toward its trigger, doubling its trigger rate. Judgment bonus damage ignores 75% of target defense and gains +40% bonus damage. |
| Sunforged Avatar | `sunforged_avatar` | 2 | Any maxed Tier 2 | **R1:** While your barrier is active, attacks and Consecration gain bonus damage equal to 35% defense. Once per round when your barrier breaks, deal 80% defense damage to all enemies and gain a barrier equal to 8% max HP.<br>**R2:** While your barrier is active, attacks and Consecration gain bonus damage equal to 50% defense. Once per round when your barrier breaks, deal 120% defense damage to all enemies and gain a barrier equal to 12% max HP. |
| Choir of Dawn | `choir_of_dawn` | 2 | Sanctified Flame | **R1:** Every heal triggers a free Consecration at 40% power even without a barrier (once per round), and healing you receive is increased by +15%.<br>**R2:** Every heal triggers a free Consecration at 60% power even without a barrier (once per round), and healing you receive is increased by +25%. |
| Avatar of Retribution | `avatar_of_retribution` | 2 | Any maxed Tier 2 | **R1:** Retribution triggers once on every enemy hit, whether or not your barrier absorbed damage, and gains bonus damage equal to 100% defense; each Retribution splashes 40% of its damage to all other enemies.<br>**R2:** Retribution triggers once on every enemy hit, whether or not your barrier absorbed damage, and gains bonus damage equal to 150% defense; each Retribution splashes 60% of its damage to all other enemies. |

## Combat notes

- Radiant Ward hooks only `Battle.Heal`; out-of-battle healing never grants a barrier.
- All barrier gains go through the shared barrier logic, applying Shield Power and the 2× max HP cap.
- Healing (including Lay on Hands, Devout Strike, Sacred Renewal, Banner expiry, Stalwart Heart, and capstone heals) goes through `Battle.Heal` and can trigger Radiant Ward, Sanctified Flame, Choir of Dawn, and other heal listeners.
- Consecration and Retribution damage use the common `Damage` path.
- Judgment does not stun the primary target: it deals its bonus damage and marks the target Exposed (+20% damage taken for 1 round). Chains of Light stuns one other stoppable enemy for 1 turn whenever Judgment triggers. Verdict of the Just triggers when Judgment hits a boss immune to control, adding bonus damage and a barrier; its rank text still refers to this as Judgment's stun being blocked.
- Dawnburn deals 3%/5% max HP per turn for 2 turns, refreshes, and does not stack.
- Barriers, Zeal, Penance, Radiance, Charge, Trance, Crusade, and other Paladin battle counters reset at battle end.
