# Planned Strength Concept — Juggernaut

This is a retained, unimplemented concept. Paladin is now the implemented Strength class.
Juggernaut and Ironclad remain planned concepts; this file is design reference only.

> Juggernaut is not implemented and does not replace Paladin.

- **id:** `juggernaut`
- **name:** Juggernaut (Strength)
- **affinity:** Strength
- **description:** Builds Fury from every clash, staggers foes, and turns defense and pain into crushing blows.

The class is built around three linked ideas:

1. **Fury** — a battle resource that rewards standing in the fight.
2. **Stagger** — enemies lose their next attack; staggered enemies take extra damage.
3. **Defense & pain** — armor and low HP are converted into offense instead of being purely passive.

---

## Core mechanics

### Fury
- Maximum **12** (some effects can check for 6+ or max Fury). Starts at **0** every battle and resets after each battle.
- **Baseline:** whenever an enemy hit deals damage to you, gain **1 Fury** per hit taken.
- Fury has no innate effect unless a skill uses it (Battle Fury adds damage per Fury, Iron Skin upgrades add defense, Berserk spends it, etc.).
- Spending Fury through **Berserk** is the main burst window. Holding Fury is also valuable (Colossus, Adamantine, Boiling Blood), so there is a real tradeoff between hoarding and spending.

### Stagger
- Staggered enemies skip their next attack for 1 turn. Bosses follow the normal boss rule (`CanStop`: they ignore stagger while immune, frozen or already silenced).
- Staggered enemies count as staggered until the turn they skip is resolved.
- Applies through `silenced` in the current combat code. This is a lost-attack effect, not a slow (items.md: "no slows").

### Rarity
Uses the five rarities from `design.md` / the `Rarity` enum in code:
**Common, Uncommon, Rare, Epic, Legendary**.
Rarity controls when a skill enters the new-skill offer pool and how often it is weighted.
Upgrade skills inherit their base skill's rarity and are only offered once the base skill is owned
(the existing `requires` / `modifies` rules in `Skills.cs`; see `ClassDesign/` for the
implemented class docs). The same filtered pool should be
used by level-up offers, lap upgrade offers, and Forgotten Tome draws.

| Rarity | Base skills | First eligible lap | Offer weight |
|---|---|---|---|
| Common | Battle Fury, Iron Skin, Cleave, Bloodhunt | 1 | 100 |
| Uncommon | Crushing Blow, Counterstrike | 2 | 70 |
| Rare | Pain's Edge, Unstoppable | 3 | 45 |
| Epic | Berserk | 5 | 25 |
| Legendary | Titan's Wrath | 7 | 10 |

Suggested offer rules:
- Filter unlearned skills by `lap >= first eligible lap`.
- Weighted pick without duplicates for the 3 choices.
- At most one Legendary offer in a single choice set.
- If fewer than 3 eligible new skills exist, fill with upgrades as the current `RollOffers` already does.
- Optional: UI border color can reuse the item rarity colors (`ItemViews.RarityColor`).

---

## Base skills and upgrades

Format is `R1 / R2 / R3 / R4`. Values separate by `/` where a rank row changes.

### 1. Battle Fury — Common (3 ranks) · `battle_fury`
> Your main attack grants 1 Fury and each hit you take grants 1 Fury (max 12). Each Fury: **+3% / +4% / +5%** damage.

The core engine: turns both offense and incoming damage into a scaling damage buff.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Boiling Blood** · `boiling_blood` | 1 | Each Fury also grants **+1%** damage reduction (up to +12%). |
| **Frenzied Strikes** · `frenzied_strikes` | 2 | Main attacks have **20% / 35%** chance to grant an extra Fury; at max Fury your attacks deal **+15% / +25%** damage. |

### 2. Iron Skin — Common (3 ranks) · `iron_skin`
> Take **10% / 14% / 18%** less damage from all sources.

Reliable defense that makes trading hits and Counterstrike safe.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Adamantine** · `adamantine` | 1 | Every 3 Fury grants **+3%** damage reduction (up to +12% at 12 Fury). |
| **Impenetrable** · `impenetrable` | 2 | Enemy crits against you become normal hits; **+8% / +15%** max HP during battle. |

### 3. Cleave — Common (3 ranks) · `cleave`
> Main attacks splash **25% / 35% / 45%** of the damage dealt to all other enemies.

Area pressure that rewards big single-target hits and lets Bloodhunt/Titan's Wrath scale into packs.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Wide Arc** · `wide_arc` | 2 | Cleave splash deals **+25% / +50%** damage; enemies killed by Cleave trigger Bloodhunt. |
| **Shockwave** · `shockwave` | 1 | Cleave splash has a **30%** chance to stagger each enemy hit for 1 turn. |

### 4. Bloodhunt — Common (3 ranks) · `bloodhunt`
> Kills heal you for **6% / 9% / 12%** of your max HP.

Sustain that rewards finishing enemies and enables overheal/shield loops.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Sanguine Feast** · `sanguine_feast` | 2 | Overhealing from Bloodhunt becomes a shield, up to **15% / 25%** max HP; kills also grant **1 / 2** Fury. |

### 5. Crushing Blow — Uncommon (3 ranks) · `crushing_blow`
> Every **4th / 3rd / 2nd** attack you make deals **+60% / +80% / +100%** damage and staggers the target for 1 turn.

Counts main attacks, counterstrikes, Berserk extra hits, Strength-gear extra attacks, and other attack procs. The backbone of stagger control.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Skullcrusher** · `skullcrusher` | 2 | Crushing Blow deals **+20% / +40%** more damage and grants **1 / 2** Fury when it lands. |
| **Shattering Blows** · `shattering_blows` | 1 | Staggered enemies take **+25%** damage from all your damage. |

### 6. Counterstrike — Uncommon (3 ranks) · `counterstrike`
> When hit, **35% / 45% / 55%** chance to counter for **70% / 90% / 110%** of your attack.

Counters are attacks: they count toward Crushing Blow and Titan's Wrath. Scales naturally with Iron Skin and all the on-hit-taken effects.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Punishing Counter** · `punishing_counter` | 2 | Counterstrikes deal **+20% / +35%** damage and have a **15% / 30%** chance to stagger the attacker for 1 turn. |

### 7. Pain's Edge — Rare (3 ranks) · `pains_edge`
> While below **60%** HP, deal **+40% / +55% / +75%** damage.

A deliberate low-HP damage window that pairs with Unstoppable, Reckless Vitality and Berserk.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Desperate Strength** · `desperate_strength` | 2 | Pain's Edge threshold **+10% / +20%** and damage bonus **+10% / +25%**. |
| **Reckless Vitality** · `reckless_vitality` | 1 | While below Pain's Edge's threshold, the first hit you take each turn grants **1** Fury and heals **3%** max HP. |

### 8. Unstoppable — Rare (2 ranks) · `unstoppable`
> Once per battle, when you would fall below 1 HP, survive at **20% / 30%** HP and gain **3 / 5** Fury.

A safety net that also leaves you inside Pain's Edge range and feeds Berserk.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Second Chance** · `second_chance` | 1 | Unstoppable triggers **2** times per battle. |

### 9. Berserk — Epic (2 ranks) · `berserk`
> At the start of your turn with **8+ / 6+** Fury, spend all Fury and go Berserk for **2 / 3** turns: +**4% / 5%** damage per Fury spent, and your attacks splash 50% to other enemies. Cannot retrigger while Berserk is active.

The Fury spender and burst window. Splash stacks with Cleave's splash.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Bloodrage** · `bloodrage` | 2 | While Berserk, main attacks heal **4% / 8%** max HP; Berserk deals **+10% / +20%** damage. |
| **Rampage** · `rampage` | 2 | While Berserk, attacks have a **25% / 40%** chance to hit again for 75% damage (cannot proc Rampage again). |

### 10. Titan's Wrath — Legendary (2 ranks) · `titans_wrath`
> Your attacks deal bonus damage equal to **75% / 100%** of your defense. Every **4th / 3rd** attack, unleash a shockwave that hits all enemies for **100% / 150%** of your attack plus that defense bonus.

Turns defense (gear and lap boosts) into offense and gives the class a reliable late-game AoE payoff.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Avatar of War** · `avatar_of_war` | 2 | Titan's Wrath's shockwave staggers all enemies for 1 turn and grants **1 / 2** Fury; shockwave damage **+25% / +50%**. |
| **Colossus** · `colossus` | 1 | While at 6+ Fury, Titan's Wrath's defense bonus is doubled; your attacks ignore **30%** of enemy defense. |

---

## Synergy map

### Stagger Engine (control + amplification)
**Crushing Blow + Cleave (Shockwave) + Counterstrike (Punishing Counter) + Shattering Blows**
- Every attack advances Crushing Blow; counters and Berserk extra hits advance it faster.
- Cleave splash and Punishing Counter spread stagger across the pack.
- Shattering Blows makes every staggered enemy take +25% damage from all sources, including shockwaves and splash.
- Add **Rampage** to generate more attacks and keep multiple enemies locked down.

### Fury Fortress (defense → offense)
**Iron Skin + Adamantine + Boiling Blood + Counterstrike**
- Taking hits grants Fury; Fury grants damage (Battle Fury) and damage reduction (Boiling Blood, Adamantine).
- Counterstrike converts incoming hits into extra damage and Crushing Blow progress.
- **Impenetrable** removes enemy crit spikes and raises the HP pool.
- At 8+ Fury, **Berserk** cashes the fortress in for a burst window.

### Blood for Blood (low-HP gambit)
**Pain's Edge + Reckless Vitality + Unstoppable + Second Chance + Bloodhunt (Sanguine Feast)**
- Staying below the Pain's Edge threshold boosts damage; taking a hit heals and grants Fury via Reckless Vitality.
- Unstoppable saves a lethal hit and drops 3–5 Fury, often immediately enabling Berserk; Second Chance repeats it.
- Bloodhunt kills top you back up (and become shields with Sanguine Feast), letting you re-enter the low-HP zone safely.

### Colossus (defense scaling)
**Iron Skin + Titan's Wrath + Colossus + Cleave + Crushing Blow**
- Defense from gear, lap boosts and Impenetrable feeds Titan's Wrath's bonus damage on every attack.
- Colossus doubles that bonus at 6+ Fury and ignores 30% enemy defense, handling armored enemies.
- Shockwave every 3rd attack plus Cleave clears packs; Avatar of War turns each shockwave into a full-team stagger and Fury refund.

### Berserk Tempo (spender loop)
**Battle Fury + Berserk + Rampage + Crushing Blow (Skullcrusher) + Bloodhunt (Sanguine Feast)**
- Main attacks and hits taken fill Fury quickly; Berserk spends it for a large per-Fury damage boost and splash.
- Rampage extra hits and Skullcrusher Fury refunds shorten the time to the next Berserk.
- Bloodrage heals through the Berserk window, and Sanguine Feast keeps Fury coming from kills.

### Tension worth planning around
- **Berserk vs. Colossus/Adamantine:** Berserk spends the Fury that Colossus and Adamantine want you to hold, and resets Battle Fury's per-stack bonus. It is a burst window, not a permanent state.
- **Pain's Edge vs. Impenetrable/Bloodhunt:** more HP and healing make the low-HP window safer to reach but harder to stay in; Unstoppable turns that tension into value.
- **Cleave upgrades:** Wide Arc adds Bloodhunt sustain through splash kills, while Shockwave adds crowd control; picking both is strong but takes two upgrade slots.

---

## Code mapping notes (when ported to `Skills.cs`)

Add a `rarity` field to `SkillDef` (using the existing `Rarity` enum), a `Mod`-style helper for
each upgrade with `requires = baseId` and `modifies = baseName`, and a new `Style`/helper setting
`classId = "juggernaut"`.

Suggested ids:
- Base: `battle_fury`, `iron_skin`, `cleave`, `bloodhunt`, `crushing_blow`, `counterstrike`,
  `pains_edge`, `unstoppable`, `berserk`, `titans_wrath`
- Upgrades: `boiling_blood`, `frenzied_strikes`, `adamantine`, `impenetrable`, `wide_arc`,
  `shockwave`, `sanguine_feast`, `skullcrusher`, `shattering_blows`, `punishing_counter`,
  `desperate_strength`, `reckless_vitality`, `second_chance`, `bloodrage`, `rampage`,
  `avatar_of_war`, `colossus`

Battle state for a new `partial class Battle` (e.g. `StrengthBattle.cs`): `fury`,
`berserkTurns`, `crushingCount`, `unstoppableCharges`, `titanAttackCount`, plus helper
`GainFury(int)` capped at 12. Hook points in `Combat.cs`:
- `Attack` (main attack): Battle Fury gain, Cleave splash, Crushing Blow, Titan's Wrath, Pain's Edge,
  Berserk per-Fury damage and splash, Bloodhunt on kills.
- `EnemyHit`: Fury on hit taken, Reckless Vitality, Unstoppable lethal check, Counterstrike.
- `Run` / turn start: Berserk trigger and duration, Battle Fury damage per stack, Adamantine/Boiling Blood DR.
- `Damage` / `Target` effects: staggered damage bonus (Shattering Blows), Bloodhunt on any kill, shield from Sanguine Feast.
- Keep all battle-only stats (Fury, Berserk, Impenetrable max HP) reset in `EndBattle()` like `SpellweaverBattle` does with stacks/shield.
- Strength gear hooks: `Stat.ExtraAttack` attacks count toward Crushing Blow/Titan's Wrath and can trigger Cleave splash on main attacks; `Stat.Lifesteal` stacks with Bloodhunt/Bloodrage; `Stat.Deflect` and `Stat.DamageReduction` work alongside Iron Skin (watch the existing 40% gear cap convention).
