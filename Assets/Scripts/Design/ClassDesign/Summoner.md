# Summoner (Intellect) — Planned Class

**Affinity:** Intellect  
**Status:** Planned / design-only — not yet implemented in `Classes.cs` or `Skills.cs`  
**Source:** `second-feedback-plan-detailed.md` (Stage 11 Tier 1), `third-wave-stages/summoner-tier-2-3.md` (Tier 2/3)  
**Description:** Commands totems and minions that fight and support; never attacks directly and grows stronger with every spirit at their side.

This document consolidates the planned Summoner kit (Stage 11 Tier 1 baseline plus the Tier 2
and Tier 3 slate) into the same organization as the implemented class docs. Numbers are
placeholders for simulation and tuning; skill IDs are not assigned until implementation.

**Planned skills:** 10 base skills, 18 modifiers, 20 Tier 2 skills, 10 Tier 3 skills (58 total).

## Shared rules

- **Earning skills:** a run starts with a choice of 1 of 3 skills. Winning battles grants XP; each level-up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade). Completing a lap offers a stat boost or a choice of 3 upgradable owned skills. A boss victory offers a new class skill first (filling with upgrades only when fewer than 3 new skills remain) or a random Epic/Legendary class-appropriate gear reward. Modifiers are only offered once the base skill is owned.
- **Tier gates:** Tier 2 skills require their anchor Tier 1 skill at max rank with all of its modifiers owned (rank 1+). Anchored Tier 3 skills require their named Tier 2 skill at max rank; generic Tier 3 skills require any maxed Tier 2 skill with all its upgrades.
- **Choice nodes:** mutually exclusive pairs are enforced in offers; choosing one removes the other from future offers.
- **Shields:** every class shield absorbs up to 75% of each landed incoming hit (rounded down). The remaining 25%, including the rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health. Shields also use Shield Power and the 2× max HP cap.

## Class mechanics

- **Class fantasy:** You never swing a weapon. You call spirits and raise totems; the battlefield is a living camp around you, and every ally on the field is another action, another shield, another voice.
- **Unique playstyle:** deterministic **summon rotation** instead of a direct hero attack; max **3** active summons; the oldest summon fades when a 4th is called. Every learned summon-producing skill joins the rotation in this fixed order: **Call Spirit Wolf → Spark Wisp → Healing Totem → Stone Totem → Avatar of the Wild**. Skills not learned are skipped. If the Summoner has no summon-producing skill yet, the Summon action summons an innate fallback Spirit Wolf (35% attack, 3 rounds); learning Call Spirit Wolf replaces that fallback with the ranked wolf. The rotation index starts at the first learned entry each battle and is battle-local.
- **Summons:** untargetable autonomous allies with no HP. Enemies still target only the hero; summons cannot be hit or killed and do not change enemy turn order. Adding a summon at 3 active fades the oldest first, then appends the new summon. The newly summoned unit can act in that round's Summon Phase. Expiry at 0 duration also fades/removes a summon.
- **No direct attack:** the Summoner never makes a direct hero basic attack, weapon strike, FollowUps, or direct Counter. At the hero's attack step each round the Summoner performs a Summon action; all damage and summon effects come from summoned units. Generic direct-attack-only gear/skill effects do not fire for the Summoner (summons scale from the Attack stat and explicit Summoner skills). The hero still has HP, defense, and speed, and is targeted by enemies normally.
- **Summon Phase:** once per round, after the hero's Summon action and before slower enemies (speed ≤ hero speed) and before damage-over-time/regeneration; skip if dead. Active summons act in creation order, each performing its normal action once plus any extra actions granted by skills; targets are re-evaluated as enemies die and the phase stops if no enemies remain. After acting, each summon loses 1 round of duration and fades at 0. Multiple extra actions repeat the summon's normal action independently.
- **Scaling:** all summon percentages are percentages of the Summoner's attack stat. Offensive summon damage is `max(1, round(max(1, attack - target.defense) * percent / 100))`, with AoE effects multiplied by the existing Area multiplier. Support heal/shield is `max(1, round(attack * percent / 100))` with no defense subtraction. Feral Bond / Totem Mastery multiply the relevant category before rounding. Summon damage goes through `Battle.Damage` as `Tick`: it cannot miss or crit, does not trigger hero on-attack weapon procs or lifesteal, and still receives target vulnerability multipliers. No defense-ignoring unless a skill says so.
- **Categories and triggers:** minions = Spirit Wolf (including Rite of the Hunt wolves) and Spark Wisp; totems = Healing Totem, Stone Totem, and Avatar of the Wild. Feral Bond / Pack Leader affect minions; Totem Mastery affects totems; Spirit Link checks active totems; Ancestral Guard checks any active summon.
- **Rite of the Hunt:** counts Summon actions (not landed hero attacks). Every 4 / 3 / 2 Summon actions, the Summon action also summons a Rite Spirit Wolf (same add/cap/fade rules; does not advance the normal rotation). Count resets each battle; Hunter's Rhythm reduces the requirement (minimum 1).
- **Fade effects:** on every fade (expiry or replacement), resolve in deterministic order: Spirit Feast heals the hero (percent of attack; log/popup only when restored > 0); Spirit Burst deals 50% attack to all enemies (Area applies, through Damage); then fade-triggered action upgrades (Spirit Aegis etc.). Ancestral Guard reduction is applied after gear Damage Reduction and before the shared shield split, capped at 40%.
- **Durations:** base durations are Call Spirit Wolf 4 rounds, Spark Wisp 3, Healing Totem 4, Stone Totem 4, Rite wolf 3, and Avatar of the Wild 5 rounds.

## Base skills (Tier 1)

| Skill | Rarity | Max | Prerequisite | Effect per rank |
|---|---|---|---|---|
| Call Spirit Wolf | Common | 3 | — | **R1:** Adds Spirit Wolf to the rotation (4 rounds). Each Summon Phase it strikes the first living enemy for 55% attack. Fallback wolf without this skill: 35% attack, 3 rounds<br>**R2:** Adds Spirit Wolf to the rotation (4 rounds). Each Summon Phase it strikes the first living enemy for 70% attack. Fallback wolf without this skill: 35% attack, 3 rounds<br>**R3:** Adds Spirit Wolf to the rotation (4 rounds). Each Summon Phase it strikes the first living enemy for 85% attack. Fallback wolf without this skill: 35% attack, 3 rounds |
| Spark Wisp | Common | 3 | — | **R1:** Adds Spark Wisp to the rotation (3 rounds). Each Summon Phase it deals 35% attack to all enemies<br>**R2:** Adds Spark Wisp to the rotation (3 rounds). Each Summon Phase it deals 45% attack to all enemies<br>**R3:** Adds Spark Wisp to the rotation (3 rounds). Each Summon Phase it deals 55% attack to all enemies |
| Healing Totem | Common | 3 | — | **R1:** Adds Healing Totem to the rotation (4 rounds). Each Summon Phase it heals you for 25% attack<br>**R2:** Adds Healing Totem to the rotation (4 rounds). Each Summon Phase it heals you for 35% attack<br>**R3:** Adds Healing Totem to the rotation (4 rounds). Each Summon Phase it heals you for 45% attack |
| Stone Totem | Common | 3 | — | **R1:** Adds Stone Totem to the rotation (4 rounds). Each Summon Phase it grants a shield equal to 30% attack (shared shield rules/cap)<br>**R2:** Adds Stone Totem to the rotation (4 rounds). Each Summon Phase it grants a shield equal to 40% attack (shared shield rules/cap)<br>**R3:** Adds Stone Totem to the rotation (4 rounds). Each Summon Phase it grants a shield equal to 50% attack (shared shield rules/cap) |
| Feral Bond | Uncommon | 3 | — | **R1:** Your minions deal +15% damage (scales their summon percentages)<br>**R2:** Your minions deal +22% damage (scales their summon percentages)<br>**R3:** Your minions deal +30% damage (scales their summon percentages) |
| Totem Mastery | Uncommon | 3 | — | **R1:** Your totem effects are +15% stronger (heal, shield, Avatar damage/shield percentages)<br>**R2:** Your totem effects are +22% stronger (heal, shield, Avatar damage/shield percentages)<br>**R3:** Your totem effects are +30% stronger (heal, shield, Avatar damage/shield percentages) |
| Spirit Feast | Uncommon | 3 | — | **R1:** When one of your summons fades, heal 20% attack<br>**R2:** When one of your summons fades, heal 30% attack<br>**R3:** When one of your summons fades, heal 40% attack |
| Rite of the Hunt | Rare | 3 | — | **R1:** Every 4 Summon actions, also summon a Rite Spirit Wolf for 3 rounds that strikes for 50% attack each Summon Phase<br>**R2:** Every 3 Summon actions, also summon a Rite Spirit Wolf for 3 rounds that strikes for 65% attack each Summon Phase<br>**R3:** Every 2 Summon actions, also summon a Rite Spirit Wolf for 3 rounds that strikes for 80% attack each Summon Phase |
| Ancestral Guard | Rare | 3 | — | **R1:** While you have at least one active summon, take 6% less damage (pre-shield, combined cap 40%)<br>**R2:** While you have at least one active summon, take 9% less damage (pre-shield, combined cap 40%)<br>**R3:** While you have at least one active summon, take 12% less damage (pre-shield, combined cap 40%) |
| Avatar of the Wild | Legendary | 2 | — | **R1:** Adds Avatar of the Wild totem to the rotation (5 rounds). Each Summon Phase it deals 90% attack to all enemies and grants a shield equal to 40% attack<br>**R2:** Adds Avatar of the Wild totem to the rotation (5 rounds). Each Summon Phase it deals 120% attack to all enemies and grants a shield equal to 55% attack |

## Tier 1 modifiers

Modifiers are only offered once their base skill is owned. The base skill must be maxed, with all of its modifiers owned, to unlock that base skill's Tier 2 skills.

| Base skill | Modifier | Max | Effect per rank |
|---|---|---|---|
| Call Spirit Wolf | Alpha Wolf | 2 | **R1:** Spirit Wolf performs 1 additional attack each Summon Phase<br>**R2:** Spirit Wolf performs 2 additional attacks each Summon Phase |
| Call Spirit Wolf | Twin Howl | 1 | **R1:** Spirit Wolf performs 1 additional attack each Summon Phase (stacks with Alpha Wolf) |
| Spark Wisp | Blazing Wisp | 2 | **R1:** Spark Wisp performs 1 additional pulse each Summon Phase<br>**R2:** Spark Wisp performs 2 additional pulses each Summon Phase |
| Spark Wisp | Echoing Spark | 2 | **R1:** When summoned, Spark Wisp immediately performs 1 additional pulse<br>**R2:** When summoned, Spark Wisp immediately performs 2 additional pulses |
| Healing Totem | Soothing Totem | 2 | **R1:** Healing Totem performs 1 additional heal each Summon Phase<br>**R2:** Healing Totem performs 2 additional heals each Summon Phase |
| Healing Totem | Renewing Totem | 1 | **R1:** When summoned, Healing Totem immediately performs an additional heal and grants a shield equal to 30% of the actual HP restored |
| Stone Totem | Reinforced Stone | 2 | **R1:** Stone Totem performs 1 additional shield action each Summon Phase<br>**R2:** Stone Totem performs 2 additional shield actions each Summon Phase |
| Stone Totem | Sturdy Totem | 1 | **R1:** When summoned, Stone Totem immediately performs an additional shield action |
| Feral Bond | Pack Leader | 1 | **R1:** Minions perform 1 additional attack each Summon Phase against an enemy below 50% HP if one exists |
| Totem Mastery | Spirit Link | 1 | **R1:** When a totem is summoned, every other active totem immediately performs 1 additional action |
| Spirit Feast | Endless Hunger | 2 | **R1:** Whenever you summon a unit, it immediately performs 1 additional action before its normal Summon Phase actions<br>**R2:** Whenever you summon a unit, it immediately performs 2 additional actions before its normal Summon Phase actions |
| Spirit Feast | Spirit Burst | 1 | **R1:** When a summon fades, it performs a final attack dealing 50% attack to all enemies (Area applies) |
| Rite of the Hunt | Hunter's Rhythm | 2 | **R1:** Rite of the Hunt requires 1 fewer Summon action (minimum 1)<br>**R2:** Rite of the Hunt requires 2 fewer Summon actions (minimum 1) |
| Rite of the Hunt | Feral Hunt | 2 | **R1:** The Rite Spirit Wolf performs 1 additional attack each Summon Phase<br>**R2:** The Rite Spirit Wolf performs 2 additional attacks each Summon Phase |
| Ancestral Guard | Elder Ward | 1 | **R1:** When Ancestral Guard reduces an incoming hit, all active summons perform 1 additional action on the next Summon Phase (stacks per hit) |
| Ancestral Guard | Spirit Aegis | 1 | **R1:** When a summon fades, the oldest remaining summon immediately performs 1 additional action |
| Avatar of the Wild | Primal Fury | 2 | **R1:** Avatar of the Wild performs 1 additional attack each Summon Phase<br>**R2:** Avatar of the Wild performs 2 additional attacks each Summon Phase |
| Avatar of the Wild | Enduring Wilds | 1 | **R1:** When summoned, Avatar of the Wild immediately performs an additional attack-and-shield action before its regular actions |

## Tier 2 skills

| Choice-node pairs (mutually exclusive) | Normal Tier 2 skills |
|---|---|
| Hunting Pack ↔ Harmonic Circle | First Howl |
| Funeral Rites ↔ Eternal Vigil | Smoldering Spark |
| Sparkweave ↔ Primal Vessel | Shatter Ward |
| Living Bulwark ↔ Bloodroot Bloom | Soothing Aura |
| Ancestral Vengeance ↔ Guiding Spirits | Feral Chorus |
|  | Totem Conduit |
|  | Blood Rite |
|  | Spirit Legacy |
|  | Worldheart |
|  | Deathwatch |

All Tier 2 skills require their anchor base skill at max rank with all of that base skill's modifiers owned (rank 1+).

| Skill | Max | Requires | Excludes | Effect per rank |
|---|---|---|---|---|
| Hunting Pack | 2 | Rite of the Hunt | Harmonic Circle | **R1:** Spirit Wolves and Rite Wolves last +1 round. When a wolf kills an enemy, it immediately performs 1 extra attack on the nearest enemy (once per round); extra attacks count as part of that Summon Phase and use the current wolf attack percentage<br>**R2:** Spirit Wolves and Rite Wolves last +1 round. When a wolf kills an enemy, it immediately performs 2 extra attacks on the nearest enemy (once per round); extra attacks count as part of that Summon Phase and use the current wolf attack percentage |
| Harmonic Circle | 2 | Totem Mastery | Hunting Pack | **R1:** Totem actions echo at 30% power (same effect on a valid target; echoes cannot trigger further echoes or other totem actions)<br>**R2:** Totem actions echo at 50% power (same effect on a valid target; echoes cannot trigger further echoes or other totem actions) |
| Funeral Rites | 2 | Spirit Feast | Eternal Vigil | **R1:** Your summons' durations are reduced by 1 round (minimum 1). Whenever a summon fades, your next summon is conjured with +20% power and performs 1 extra immediate action. Power multiplies percentages before rounding; the extra action follows Endless Hunger ordering<br>**R2:** Your summons' durations are reduced by 2 rounds (minimum 1). Whenever a summon fades, your next summon is conjured with +35% power and performs 1 extra immediate action. Power multiplies percentages before rounding; the extra action follows Endless Hunger ordering |
| Eternal Vigil | 2 | Ancestral Guard | Funeral Rites | **R1:** While you have at least 2 active summons, take 5% less damage (adds with Ancestral Guard). While you have 3 active summons, your summons perform their actions at +12% power<br>**R2:** While you have at least 2 active summons, take 8% less damage (adds with Ancestral Guard). While you have 3 active summons, your summons perform their actions at +18% power |
| Sparkweave | 2 | Spark Wisp | Primal Vessel | **R1:** Spark Wisp pulses mark every enemy hit with Spark Mark for 2 turns; marked enemies take +6% damage from all your summons. A marked enemy's death spreads the mark to one other enemy for 2 turns<br>**R2:** Spark Wisp pulses mark every enemy hit with Spark Mark for 2 turns; marked enemies take +10% damage from all your summons. A marked enemy's death spreads the mark to one other enemy for 2 turns |
| Primal Vessel | 2 | Avatar of the Wild | Sparkweave | **R1:** While Avatar of the Wild is active, other summons act at -25% power, but Avatar deals +30% more damage and grants +15% stronger shields (additive with Totem Mastery). Whenever a non-Avatar summon fades or is replaced, Avatar immediately performs 1 extra attack-and-shield action<br>**R2:** While Avatar of the Wild is active, other summons act at -25% power, but Avatar deals +50% more damage and grants +25% stronger shields (additive with Totem Mastery). Whenever a non-Avatar summon fades or is replaced, Avatar immediately performs 1 extra attack-and-shield action |
| Living Bulwark | 2 | Stone Totem | Bloodroot Bloom | **R1:** When a Stone Totem shield absorbs part of an enemy hit, the attacker takes damage equal to 25% of the absorbed amount (once per enemy turn per attacker)<br>**R2:** When a Stone Totem shield absorbs part of an enemy hit, the attacker takes damage equal to 40% of the absorbed amount (once per enemy turn per attacker) |
| Bloodroot Bloom | 2 | Healing Totem | Living Bulwark | **R1:** Once per round when Healing Totem heals you, your oldest active summon immediately performs 1 extra action and you gain a shield equal to 20% of the actual HP restored. Overheal becomes a shield equal to 50% of the excess (once per round)<br>**R2:** Once per round when Healing Totem heals you, your oldest active summon immediately performs 1 extra action and you gain a shield equal to 30% of the actual HP restored. Overheal becomes a shield equal to 75% of the excess (once per round) |
| Ancestral Vengeance | 2 | Ancestral Guard | Guiding Spirits | **R1:** When you take a landed hit, your oldest active summon immediately retaliates against the attacker for 40% of its normal action power (max 1 retaliation per round)<br>**R2:** When you take a landed hit, your oldest active summon immediately retaliates against the attacker for 60% of its normal action power (max 2 retaliations per round) |
| Guiding Spirits | 2 | Spirit Feast | Ancestral Vengeance | **R1:** When an enemy dies, all active summons perform 1 extra action at 40% power (once per round) and your next summon lasts +1 round<br>**R2:** When an enemy dies, all active summons perform 1 extra action at 60% power (once per round) and your next summon lasts +1 round |
| First Howl | 2 | Call Spirit Wolf | — | **R1:** At battle start, summon a Spirit Wolf for 2 rounds (does not advance rotation, Rite counter, or Rite of the Hunt). It performs 1 immediate attack on arrival<br>**R2:** At battle start, summon a Spirit Wolf for 3 rounds (does not advance rotation, Rite counter, or Rite of the Hunt). It performs 2 immediate attacks on arrival |
| Smoldering Spark | 2 | Spark Wisp | — | **R1:** Enemies hit by Spark Wisp deal 6% less damage for 2 turns (refreshes; stacks once from Spark Wisp)<br>**R2:** Enemies hit by Spark Wisp deal 10% less damage for 2 turns (refreshes; stacks once from Spark Wisp) |
| Shatter Ward | 2 | Stone Totem | — | **R1:** When your Stone Totem shield breaks, all enemies take 45% attack (once per shield break)<br>**R2:** When your Stone Totem shield breaks, all enemies take 70% attack (once per shield break) |
| Soothing Aura | 2 | Healing Totem | — | **R1:** After Healing Totem heals you, you take 6% less damage until your next Summon Phase<br>**R2:** After Healing Totem heals you, you take 10% less damage until your next Summon Phase |
| Feral Chorus | 2 | Feral Bond | — | **R1:** Every 3rd Summon Phase, minions (Spirit Wolves and Rite Wolves) repeat their normal attacks at 55% power<br>**R2:** Every 2nd Summon Phase, minions (Spirit Wolves and Rite Wolves) repeat their normal attacks at 75% power |
| Totem Conduit | 2 | Totem Mastery | — | **R1:** Every 3rd totem action, the next totem in your rotation immediately performs 1 extra action at 50% power (does not advance rotation or Rite)<br>**R2:** Every 2nd totem action, the next totem in your rotation immediately performs 1 extra action at 70% power (does not advance rotation or Rite) |
| Blood Rite | 2 | Rite of the Hunt | — | **R1:** Rite Spirit Wolves heal you for 15% of damage they deal<br>**R2:** Rite Spirit Wolves heal you for 25% of damage they deal |
| Spirit Legacy | 2 | Spirit Feast | — | **R1:** When a summon fades, your next summon is conjured with +1 extra round of duration and +8% power (stacks once; consumed on summon)<br>**R2:** When a summon fades, your next summon is conjured with +2 extra rounds of duration and +14% power (stacks once; consumed on summon) |
| Worldheart | 2 | Avatar of the Wild | — | **R1:** While Avatar of the Wild is active, you take 6% less damage and other active summons act at +10% power<br>**R2:** While Avatar of the Wild is active, you take 10% less damage and other active summons act at +15% power |
| Deathwatch | 2 | Feral Bond | — | **R1:** When an enemy dies, your oldest active summon gains +1 round duration (up to its base duration +2) and performs 1 extra action at 50% power (once per round)<br>**R2:** When an enemy dies, your oldest active summon gains +1 round duration (up to its base duration +2) and performs 1 extra action at 75% power (once per round) |

## Tier 3 skills

Anchored Tier 3 skills require the named Tier 2 skill at max rank; if that Tier 2 skill belongs to a choice-node pair, its partner is mutually exclusive. Generic Tier 3 skills require any maxed Tier 2 skill; Tier 2 skills have no modifiers of their own.

| Skill | Max | Requires | Effect per rank |
|---|---|---|---|
| Apex Predator | 2 | Hunting Pack | **R1:** Spirit Wolves and Rite Wolves gain +5% damage for the fight whenever they kill an enemy (max 4 stacks each). At max stacks, each wolf performs 1 extra attack each Summon Phase<br>**R2:** Spirit Wolves and Rite Wolves gain +8% damage for the fight whenever they kill an enemy (max 6 stacks each). At max stacks, each wolf performs 1 extra attack each Summon Phase |
| Grand Chorus | 2 | Harmonic Circle | **R1:** Totem echoes repeat at 55% power instead of 30%/50%. Once per round, a totem echo that kills an enemy makes every other active totem perform 1 extra action at 50% power<br>**R2:** Totem echoes repeat at 75% power instead of 30%/50%. Once per round, a totem echo that kills an enemy makes every other active totem perform 1 extra action at 75% power |
| Eternal Wake | 2 | Funeral Rites | **R1:** Whenever a summon fades, gain a shield equal to 8% max HP and add 1 extra immediate action to your next summon (max 3 stored). Stored actions resolve after Endless Hunger actions<br>**R2:** Whenever a summon fades, gain a shield equal to 12% max HP and add 1 extra immediate action to your next summon (max 4 stored). Stored actions resolve after Endless Hunger actions |
| Unbroken Circle | 2 | Eternal Vigil | **R1:** While you have 3 active summons, you take 8% less damage and when you are hit the oldest summon retaliates for 50% attack. If a summon fades while you had 3 active, the oldest remaining summon acts and you heal 2% max HP<br>**R2:** While you have 3 active summons, you take 12% less damage and when you are hit the oldest summon retaliates for 75% attack. If a summon fades while you had 3 active, the oldest remaining summon acts and you heal 3% max HP |
| World Titan | 2 | Primal Vessel | **R1:** Primal Vessel's Avatar damage bonus rises to +60%, and Avatar of the Wild lasts +1 round. The first time Avatar fades each battle, it is immediately resummoned for 3 rounds with its normal actions<br>**R2:** Primal Vessel's Avatar damage bonus rises to +85%, and Avatar of the Wild lasts +2 rounds. The first time Avatar fades each battle, it is immediately resummoned for 3 rounds with its normal actions |
| Verdant Overgrowth | 2 | Bloodroot Bloom | **R1:** Healing Totem's heal extends the duration of all active summons by 1 round (max once per round) and Bloodroot Bloom's extra-action trigger can occur twice per round. Overheal shields increase to 75% of the excess<br>**R2:** Healing Totem's heal extends the duration of all active summons by 1 round (max once per round) and Bloodroot Bloom's extra-action trigger can occur twice per round. Overheal shields increase to 100% of the excess |
| Spirit Sovereign | 2 | Any maxed Tier 2 | **R1:** Your summons last +1 round (once per summon). At the start of each round, the active summon with the most remaining rounds performs 1 extra action at 60% power<br>**R2:** Your summons last +1 round (once per summon). At the start of each round, the active summon with the most remaining rounds performs 1 extra action at 85% power |
| Call of the Ancients | 2 | Any maxed Tier 2 | **R1:** Once per battle, when lethal damage would kill you while at least one summon is active, your oldest summon fades instead, you heal 20% max HP, gain a shield for 10% max HP, and summon a Rite Spirit Wolf for 3 rounds<br>**R2:** Once per battle, when lethal damage would kill you while at least one summon is active, your oldest summon fades instead, you heal 30% max HP, gain a shield for 15% max HP, and summon a Rite Spirit Wolf for 3 rounds |
| Primal Convergence | 2 | Any maxed Tier 2 | **R1:** Every 6th Summon action becomes a Convergence: all active summons immediately perform their normal actions an extra 1 time at 65% power. The next summon in rotation is then conjured with +1 round duration<br>**R2:** Every 5th Summon action becomes a Convergence: all active summons immediately perform their normal actions an extra 2 times at 90% power. The next summon in rotation is then conjured with +1 round duration |
| Reaping Tide | 2 | Any maxed Tier 2 | **R1:** Enemies below 35% HP take +20% damage from your summons. When a summon kills an enemy, you heal 3% max HP and the oldest active summon gains +1 round duration (once per round)<br>**R2:** Enemies below 45% HP take +35% damage from your summons. When a summon kills an enemy, you heal 5% max HP and the oldest active summon gains +1 round duration (once per round) |

## Design notes

- **No direct-action class:** the Summoner replaces the hero's attack step with a Summon action and Summon Phase; it has no direct basic attack, FollowUps, or Counter, and direct-attack-only gear/skill effects do not fire.
- **Rotation and caps:** max 3 active summons; the 4th fades the oldest first. Summon-producing T2/T3 effects do not advance the normal rotation unless stated; Rite of the Hunt counts Summon actions and does not advance on its own extra wolf.
- **Scaling and shared shields:** all summon percentages scale from the Summoner's attack stat; Feral Bond and Totem Mastery multiply their category before rounding. Support shields obey the shared 75%/25% shield rule, Shield Power, and the 2× max HP cap. Ancestral Guard/Eternal Vigil reductions apply pre-shield.
- **Choice-pair legality:** Hunting Pack ↔ Harmonic Circle; Funeral Rites ↔ Eternal Vigil; Sparkweave ↔ Primal Vessel; Living Bulwark ↔ Bloodroot Bloom; Ancestral Vengeance ↔ Guiding Spirits. Anchored Tier 3 skills are locked if their Tier 2 prerequisite's partner was chosen.
- **Battle-local state:** active summons, rotation index, Rite counter, stored extra actions, marks (Spark Mark, etc.), and other summon battle state reset at battle end.
