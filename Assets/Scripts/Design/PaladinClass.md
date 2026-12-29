# Paladin (Strength) — Implemented Class

Implemented in `Skills.cs` and `PaladinBattle.cs`. Uses Strength + Standard gear.

**ID:** `paladin`  
**Name:** Paladin (Strength)  
**Affinity:** Strength  
**Description:** Damage-absorbing barriers, holy fire and self-healing; turns defense and blocked blows into damage.

The class has 10 base skills and 18 modifiers. Values below are per rank; modifier requirements are enforced by the normal skill-offer system.

## Base skills

| Skill | Ranks | Effect |
|---|---:|---|
| Sacred Barrier | 3 | Battle start: gain a damage-absorbing barrier equal to 10% / 14% / 18% max HP |
| Lay on Hands | 3 | Once per battle below 50% HP, heal 12% / 16% / 20% max HP |
| Crusader's Smite | 3 | 20% / 25% / 30% chance; +30% / +40% / +50% damage and barrier equal to 3% / 4% / 5% max HP |
| Consecration | 3 | Round start while your barrier is active: 40% / 55% / 70% attack plus 150% defense, split across enemies |
| Aegis of Faith | 3 | While your barrier is active, take 8% / 12% / 16% less damage |
| Retribution | 3 | Barrier absorption deals 35% / 50% / 65% attack to attacker |
| Devout Strike | 3 | Every 4th / 3rd / 2nd landed attack heals 4% / 5% / 6% max HP |
| Radiant Ward | 3 | Battle healing grants a damage-absorbing barrier equal to 25% / 35% / 45% of actual HP restored |
| Judgment | 2 | Every 5th / 4th landed attack deals +60% / +90% damage and stuns if stoppable |
| Avatar of Light | 2 | While your barrier is active, attacks deal +20% / +30%; barrier break once per battle heals 10% / 15% and grants 15% / 20% max HP barrier |

## Modifiers

| Base | Modifier | Ranks / effect |
|---|---|---|
| Sacred Barrier | Sanctuary | 2: +3% / +5% max HP barrier |
| Sacred Barrier | Faithful Aegis | 2: 3% / 5% less damage while your barrier is active |
| Lay on Hands | Divine Grace | 1: threshold becomes 60% HP |
| Lay on Hands | Tender Mercy | 2: heal +4% / +6% max HP |
| Crusader's Smite | Zealotry | 2: chance +8% / +12% |
| Crusader's Smite | Radiant Edge | 2: bonus damage +15% / +25% |
| Consecration | Hallowed Ground | 2: damage +25% / +40% |
| Consecration | Sacred Renewal | 1: heal 1% max HP per enemy hit, once per cast |
| Aegis of Faith | Steadfast | 2: reduction +4% / +6% |
| Retribution | Vengeful Light | 2: damage +15% / +25% |
| Retribution | Wrathful Barrier | 1: 25% splash to other enemies, benefits from AoE |
| Devout Strike | Fervor | 2: attacks required reduced by 1 / 2, minimum 1 |
| Devout Strike | Blessed Vigor | 2: heal +2% / +3% max HP |
| Radiant Ward | Brilliant Ward | 2: conversion +10% / +15% |
| Judgment | Final Verdict | 2: attacks required reduced by 1 / 2, minimum 1 |
| Judgment | Weight of Law | 1: bonus damage +30% |
| Avatar of Light | Dawnbringer | 2: attack bonus while your barrier is active +10% / +15% |
| Avatar of Light | Second Dawn | 1: second barrier-break trigger per battle |

## Combat notes

- Radiant Ward hooks only `Battle.Heal`; out-of-battle healing never grants a barrier.
- Shared barrier math applies Shield Power and the existing 2× max-HP cap.
- Consecration and Retribution damage use the common `Damage` path.
- Barriers and Paladin battle counters reset at battle end.

**Shared barrier rule:** Every landed incoming hit is split after mitigation: the barrier absorbs up to 75% (rounded down), and at least 25% plus any unabsorbed share damages health. This applies to Sacred Barrier, Crusader's Smite, Radiant Ward, Avatar of Light, and all other shields.
