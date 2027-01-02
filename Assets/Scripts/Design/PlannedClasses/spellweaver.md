# Spellweaver (from the user, 2026-12-27)

> Historical design notes. Current implemented skills and rank values are documented in
> [`ClassDesign/Spellweaver.md`](ClassDesign/Spellweaver.md).

Implemented in Skills.cs and SpellweaverBattle.cs, not yet compiled in Unity. Each skill lists max rank, effect per rank, then its modifiers.

## Decided by the user
- Arcane stacks reset each battle.
- Telekinesis stuns: the enemy skips its next attack (formerly called "push back").
- Mana Surge (2 ranks): each stack +1% crit; rank 2: +2%, and stacks persist 1 turn after being consumed (e.g. by Elemental Surge).
- Elemental Mastery: +10% chance on all skill triggers.

## Claude's readings (open to change)
- Stacks: 1 per attack; Arcane Mastery makes it 2, plus 1 each turn start. Stack damage applies to all damage.
- Elemental Surge consumes all stacks when it fires.
- Shield forms once per battle. Fireball and Chain Lightning are extra hits after the main attack.
- "On trigger" (Mana Siphon) means any skill trigger. Frost Nova rank 1 is 100%.
- Ordinary crit 150% (stand-in). Critical Overload adds 50 points to crits and overcharged hits.
- Gravity Well: others take 25% of attack (stand-in).
- Arcane Intelligence and Elemental Surge require Buildup plus Overcharge / Chain Lightning.

| Skill | Ranks | Effect | Modifiers |
|---|---|---|---|
| Arcane Buildup | 2 | R1: each stack +8% dmg (max 12). R2: +10% (max 15) | Mana Surge (effect not given); Arcane Mastery: +1 stack per attack, +1 stack per turn start |
| Chain Lightning | 4 | 35% hit all for 80% / 40% 90% / 45% 100% / 55% 110% | Electrocute: 25% to stun first target 1 turn; Lightning Storm: +1 bounce |
| Frost Nova | 3 | R1: kill freezes all 1 turn. R2: 80%, 2 turns. R3: guaranteed, 2 turns | Permafrost: frozen take +10% dmg |
| Overcharge | 4 | 20/24/28/33% double damage | Surge: overcharged attacks grant +1 Arcane Buildup; Critical Overload: +50% crit dmg |
| Arcane Shield | 3 | At 4 stacks shield 15% max HP / 3 stacks 18% / 2 stacks 22% | Reinforced Shield: +5% max HP shield |
| Fireball | 4 | 30% for extra 150% to target / 35% 160% / 40% 175% / 50% 190% | Burning Inferno: 2-turn burn, 5% max HP per tick; Flame Mastery: 200% dmg |
| Mana Siphon | 4 | Heal 5/7/10/14% max HP on a skill trigger | Vampiric Touch: +3% max HP heal on any damage dealt |
| Arcane Intelligence | 3 | Every 5 stacks +10% Overcharge (max +25%) / every 4, +30% / every 3, +35% | Arcane Resonance: +5% max HP per stack (max +15%) |
| Telekinesis | 3 | Hit of 10%+ gives 40% to stun / 8%+ 50% / 5%+ 60% (lowered from 80/85/95). An enemy it stunned can't be stunned by it again until it has attacked | Gravity Well: Telekinesis drags other enemies in; Force Field: Telekinesis gives a shield of 10% max HP |
| Elemental Surge | 2 | R1: at 8 stacks Chain Lightning hits all twice. R2: at 6 stacks, twice and +50% | Elemental Mastery (effect not given); Prismatic Surge: bounces +25% dmg |

**Shared shield rule:** Arcane Shield, Reinforced Shield, Force Field, and all other shields absorb up to 75% of each landed incoming hit (rounded down); 25% plus any unabsorbed shield share still damages health.
