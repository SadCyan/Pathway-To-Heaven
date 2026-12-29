# Classes and abilities

Implemented in `Skills.cs` and `Combat.cs` (Spellweaver also has `SpellweaverBattle.cs`).
This file records the current implemented charts. Shadowblade and Spellweaver each have
10 base skills plus 16 upgrade skills. Juggernaut (Strength) is designed in
`StrengthClass.md` and is not implemented yet; it is the Strength class design.

## How skills are earned (decided)
- Run start: choose 1 of 3 skills.
- Winning battles gives XP. A level up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade).
- Lap complete: a stat boost, or a button that opens a choice of 1 of 3 random upgradable owned skills.
- Boss victory: choose a new class skill first (up to 3 eligible offers, filling with upgrades only when fewer than 3 new skills remain), or take a random Epic/Legendary class-appropriate gear reward. This choice resolves before the lap reward and does not consume level-up choices earned from boss XP.
- Modifiers are only offered once the base skill is owned. A few also need another skill (noted below).

## Paladin (Strength)

See [`PaladinClass.md`](PaladinClass.md) for all 10 base skills, 18 modifiers, ranks and combat rules.

## Shadowblade (Rogue)
| Skill | Max | Scaling |
|---|---|---|
| Afterimage | 2 | Rank 1: 28% dodge, dodged attacks counter for 120% damage (R2 38% dodge, 140% counter) |
| Opportunity Strike | 4 | 30/35/40/45% per attack to bleed for 10/12/14/16% per turn, 3 turns |
| Backstab | 3 | First attack each turn: 80/90/100% crit chance, 275% damage |
| Vanish | 2 | Below 60% HP, dodge next 2 attacks (rank 2: 3) |
| Shadow Step | 4 | After dodging, next attack +35/50/70/90% |
| Poison Blade | 4 | 30/35/40/50% per attack to poison for 12/14/16/18% per turn, 2/3/3/3 turns |
| Assassin's Instinct | 3 | Enemies below 60% HP take 40/55/75% more damage |
| Smoke Bomb | 3 | 20/28/35% per attack to blind all enemies 1 turn |
| Evasion Mastery | 3 | Each dodge +4/5/7% dodge for the fight, max +15/18/22% |
| Death Mark | 2 | Killing an enemy splashes 125% of attack to another (R2 175%) |

Notes: Shadow Step and Evasion Mastery are only offered after Afterimage or Vanish. Bleed
stacks max 2/3/4/5 by Opportunity Strike rank. Poison refreshes, and only stacks with Toxic
Mastery. Vanish works once per battle.

## Spellweaver (Intellect)
| Skill | Max | Scaling |
|---|---|---|
| Arcane Buildup | 2 | Each attack adds a stack: +8/10% damage each, max 12/15 stacks |
| Chain Lightning | 4 | 35/40/45/55% per attack to hit all enemies for 80/90/100/110% |
| Frost Nova | 3 | On a kill, 100/80/100% to freeze enemies for 1/2/2 turns |
| Overcharge | 4 | 20/24/28/33% chance for an attack to deal double damage |
| Arcane Shield | 3 | At 4/3/2 stacks, shield 15/18/22% of max HP (once per battle) |
| Fireball | 4 | 30/35/40/50% per attack to hit the target again for 150/160/175/190% |
| Mana Siphon | 4 | Heal 5/7/10/14% of max HP whenever a skill procs |
| Arcane Intelligence | 3 | Every 5/4/3 stacks: +10% Overcharge chance, max +25/30/35% |
| Telekinesis | 3 | Hits of 10/8/5%+ enemy HP: 40/50/60% chance to push back (skips its next attack) |
| Elemental Surge | 2 | At 8/6 stacks, Chain Lightning hits twice (+0/50% damage) |

Notes: Arcane Shield needs Arcane Buildup. Arcane Intelligence needs Arcane Buildup and
Overcharge. Elemental Surge needs Arcane Buildup and Chain Lightning.

## Modifiers

### Shadowblade
| Base | Modifier | Effect |
|---|---|---|
| Afterimage | Phantom Form (2) | +8/12% dodge while below 50% HP |
| Afterimage | Mirror Strike | Next attack after the counter also uses counter damage |
| Opportunity Strike | Venomous Edge | Bleeding enemies heal 30% less (works against Trolls) |
| Opportunity Strike | Hemorrhage (2) | Bleed +50/75% on poisoned enemies |
| Backstab | Assassin's Precision | Backstab ignores enemy defense |
| Backstab | Shadow Piercer (2) | Backstab crit damage 325/375% |
| Vanish | Evasion Burst | +25% damage while Vanish dodges remain |
| Vanish | Ghost Step (2) | +3/5% dodge for the fight per Vanish dodge |
| Shadow Step | Silent Strike | Target loses its next attack |
| Poison Blade | Toxic Mastery | Poison stacks |
| Poison Blade | Corrosive Venom (2) | Poisoned enemies take +10/15% damage |
| Assassin's Instinct | Target Weakness | +10% crit against weakened enemies |
| Smoke Bomb | Smoke Mastery | Blinded enemies take +15% damage |
| Evasion Mastery | Perfect Dodge | At max bonus, one sure dodge with 200% counter, once per fight |
| Death Mark | Chain Assassination | Splash also causes Bleed |
| Death Mark | Cascading Death (2) | Chains to a third enemy at 50/75% |

### Spellweaver
| Base | Modifier | Effect |
|---|---|---|
| Arcane Buildup | Mana Surge (2) | Each stack +1% crit; rank 2 keeps spent stacks for 1 turn |
| Arcane Buildup | Arcane Mastery | +1 stack per attack and +1 at turn start |
| Chain Lightning | Electrocute | 25% chance to stun the first target for 1 turn |
| Chain Lightning | Lightning Storm | Lightning bounces 1 more time |
| Frost Nova | Permafrost | Frozen enemies take +10% damage |
| Overcharge | Surge | Overcharged attacks add a stack |
| Overcharge | Critical Overload | Crits and overcharged hits deal +50% damage |
| Arcane Shield | Reinforced Shield | Arcane Shield gains +5% max HP |
| Fireball | Burning Inferno | Fireball burns for 5% max HP for 2 turns |
| Fireball | Flame Mastery | Fireball deals 200% |
| Mana Siphon | Vampiric Touch | All damage dealt heals 3% max HP |
| Arcane Intelligence | Arcane Resonance | Each stack +5% max HP, up to +15% |
| Telekinesis | Gravity Well | A push drags other enemies in for 25% of attack |
| Telekinesis | Force Field | A push shields 10% max HP |
| Elemental Surge | Elemental Mastery | +10% chance on all proc skills |
| Elemental Surge | Prismatic Surge | Lightning bounces deal +25% damage |

## Planned class concepts
Juggernaut (`StrengthClass.md`), Ironclad, Duelist and Chronomancer remain unimplemented
concepts. Paladin is the implemented Strength class; see `PaladinClass.md`.

**Shared shield rule:** All class shields absorb up to 75% of each landed incoming hit (rounded down). The remaining 25%, including rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health.
