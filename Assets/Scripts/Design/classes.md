# Classes and abilities

Implemented in `Skills.cs` and the combat class files (`Combat.cs` with `ShadowbladeTier23.cs`,
`SpellweaverBattle.cs` / `SpellweaverTier23.cs`, and `PaladinBattle.cs` / `PaladinTier23.cs`).

## Implemented class design docs

- [`ClassDesign/Shadowblade.md`](ClassDesign/Shadowblade.md) — Shadowblade (Rogue): 10 base skills,
  16 modifiers, 20 Tier 2 skills and 10 Tier 3 skills.
- [`ClassDesign/Spellweaver.md`](ClassDesign/Spellweaver.md) — Spellweaver (Intellect): 10 base
  skills, 16 modifiers, 20 Tier 2 skills and 11 Tier 3 skills.
- [`ClassDesign/PaladinClass.md`](ClassDesign/PaladinClass.md) — Paladin (Strength): 10 base
  skills, 18 modifiers, 20 Tier 2 skills and 11 Tier 3 skills.

Each class doc lists every currently implemented skill with its code-defined rank values,
prerequisites and modifier/choice-node relationships.

## Planned class design docs

These use the same skill-table organization but are design-only; none of the three classes
is yet implemented in `Classes.cs` or `Skills.cs`.

- [`ClassDesign/BladeCharmer.md`](ClassDesign/BladeCharmer.md) — Blade Charmer (Intellect; alias
  Sword Charmer): 10 base skills, 20 modifiers, 20 Tier 2 skills and 11 Tier 3 skills.
- [`ClassDesign/Duelist.md`](ClassDesign/Duelist.md) — Duelist (Agility): 10 base skills,
  20 modifiers, 20 Tier 2 skills and 11 Tier 3 skills.
- [`ClassDesign/Summoner.md`](ClassDesign/Summoner.md) — Summoner (Intellect): 10 base skills,
  18 modifiers, 20 Tier 2 skills and 10 Tier 3 skills.

## How skills are earned (decided)
- Run start: choose 1 of 3 skills.
- Winning battles gives XP. A level up gives a small boost to all stats and a choice of 3 skills (one may be an upgrade).
- Lap complete: a stat boost, or a button that opens a choice of 1 of 3 random upgradable owned skills.
- Boss victory: choose a new class skill first (up to 3 eligible offers, filling with upgrades only when fewer than 3 new skills remain), or take a random Epic/Legendary class-appropriate gear reward. This choice resolves before the lap reward and does not consume level-up choices earned from boss XP.
- Modifiers are only offered once the base skill is owned. Some base skills also require another skill to be owned (noted in the class docs).

## Planned class concepts
Juggernaut (`StrengthClass.md`), Ironclad and Chronomancer remain unimplemented concepts
without dedicated `ClassDesign/` docs yet. Paladin is the implemented Strength class; see
[`ClassDesign/PaladinClass.md`](ClassDesign/PaladinClass.md).

**Shared shield rule:** All class shields absorb up to 75% of each landed incoming hit (rounded down). The remaining 25%, including rounding remainder, always damages health; if the shield is insufficient, the shortfall also damages health.
