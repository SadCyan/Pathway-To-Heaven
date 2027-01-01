# Planned classes (not yet implemented)

Unbuilt class designs. See `ClassDesign/` for the organized class charts: implemented
Shadowblade, Spellweaver and Paladin (`Shadowblade.md`, `Spellweaver.md`, `PaladinClass.md`)
plus planned Blade Charmer (`BladeCharmer.md`), Duelist (`Duelist.md`) and Summoner
(`Summoner.md`). `StrengthClass.md` holds Juggernaut; `items.md` holds gear.

- Strength: Juggernaut (`StrengthClass.md`), Ironclad (below); these remain planned concepts, not the implemented Strength class (Paladin).
- Agility: Shadowblade (implemented), Duelist (planned; `ClassDesign/Duelist.md`, original T1 summary below)
- Intellect: Spellweaver (implemented), Blade Charmer (planned; `ClassDesign/BladeCharmer.md`), Summoner (planned; `ClassDesign/Summoner.md`), Chronomancer (below)

## Auto-battle rules for every design here
Combat is a turn-based auto-battler: the hero attacks automatically once per turn (plus gear
extra attacks), and enemies act automatically on their turns.

- Every skill is passive or triggered automatically: on attack, extra hit, crit, parry/avoid,
  hit taken, kill, Echo/Rift trigger, turn start, or battle start.
- No skill needs manual activation or a button press.
- No speed-ups, slows, turn-order changes, or speed-stat changes. Control means skip-next-attack
  (stagger/stun), freeze (skip turns), blind (50% miss), damage-reduction debuffs (Weaken), or
  marks like Rift.
- Skills are offered through the normal run-start, level-up, lap, and Forgotten Tome flows.
  Rarities use the same five tiers as Juggernaut (Common, Uncommon, Rare, Epic, Legendary).

---

## IRONCLAD (Strength)

### Iron Skin (2 ranks)
- R1: Take 35% less damage
- R2: Take 45% less damage

**Modifier — Adamantine:** Iron Skin also grants +5% damage reduction per adjacent enemy (max +15%).

**Modifier — Impenetrable (2 ranks):**
- MR1: Iron Skin damage reduction increased to 40% / 50%.
- MR2: Iron Skin damage reduction increased to 45% / 55% and you take no critical damage.

### Counterstrike (4 ranks)
- When hit: R1: 40% counter 85% / R2: 45% counter 95% / R3: 50% counter 110% / R4: 55% counter 130% of your attack.

**Modifier — Reactive Strikes:** Counterstrike triggers on all hits, but damage reduced by 20%.

**Modifier — Punishing Counter (2 ranks):**
- MR1: Counterstrike damage increased to 140%.
- MR2: Counterstrike damage increased to 160% and counters have a 25% chance to stagger for 1 turn.

### Fortify (3 ranks)
- Every attack: R1: +15% shield (max 40% max HP) / R2: +18% (max 45%) / R3: +22% (max 55%).

**Modifier — Shield Mastery:** Fortify shields also grant +5% damage reduction while active.

**Modifier — Aegis (2 ranks):**
- MR1: Fortify shield max increased by +10%.
- MR2: Fortify shield max increased by +15% and shields persist for 1 extra turn.

### Retaliation (3 ranks)
- Shield break: R1: Deal 60% / R2: Deal 80% / R3: Deal 100% of shield value to all enemies.

**Modifier — Shatter Blast:** Retaliation also applies a 2-turn Weaken (30% damage reduction) to all enemies hit.

**Modifier — Annihilate (2 ranks):**
- MR1: Retaliation damage increased to 120% of shield value.
- MR2: Retaliation damage increased to 150% of shield value and can trigger on partial shield breaks (50%+ damage absorbed).

### Unyielding (2 ranks)
- R1: You cannot be pushed back; enemies take +10% damage from you
- R2: You cannot be pushed back; enemies take +18% damage from you

**Modifier — Immovable:** +5% max HP for each enemy that attacks you (max +20%).

### Thunderous Blow (4 ranks)
- Every attack: R1: 25% chance for 130% main hit + 45% AoE / R2: 30% for 145% + 50% / R3: 35% for 160% + 60% / R4: 40% for 175% + 70%.

**Modifier — Seismic Impact:** Thunderous Blow's shockwave staggers enemies for 1 turn.

**Modifier — Thunder Mastery (2 ranks):**
- MR1: Thunderous Blow main damage increased to 180%.
- MR2: Thunderous Blow main damage increased to 200% and shockwave damage increased by +20%.

### Second Wind (4 ranks)
- Above 45% HP, when hit: R1: Heal 10%/turn for 3 turns / R2: 12% / R3: 15% / R4: 18% max HP.

**Modifier — Regeneration:** Second Wind triggers at any HP threshold, but heals 5% less for each 10% above the base threshold.

**Modifier — Vitality (2 ranks):**
- MR1: Second Wind heal increased by +5% max HP.
- MR2: Second Wind heal increased by +8% max HP and also grants a 10% max HP shield.

### Bulwark (3 ranks)
- R1: After 2 hits → -30% damage for 3 turns / R2: After 1 hit → -40% / R3: After 1 hit → -50%.

**Modifier — Fortified Bulwark:** +10% max HP while active.

**Modifier — Bulwark Mastery (2 ranks):**
- MR1: Bulwark damage reduction increased to -55% / -60%.
- MR2: Bulwark damage reduction increased to -60% / -65% and duration increased by 1 turn.

### War Cry (3 ranks)
- Battle start: R1: 40% attack to all + 28% shield / R2: 50% + 33% / R3: 60% + 38%.

**Modifier — Intimidating War Cry:** War Cry also applies a 2-turn Weaken (30% damage reduction) to all enemies.

**Modifier — Battle Cry (2 ranks):**
- MR1: War Cry damage increased to 65% of attack.
- MR2: War Cry damage increased to 75% of attack and also grants +10% max HP for 5 turns.

### Shatter Guard (3 ranks)
- When hit for a large share of max HP, reduce that hit: R1: 15%+ of max HP → -65% damage / R2: 12%+ → -75% / R3: 8%+ → -85%. Triggers automatically once every 3 / 2 / 1 turns.

**Modifier — Guardian's Reflex:** Shatter Guard also grants a counterattack for 80% of your attack when triggered.

**Modifier — Absolute Guard (2 ranks):**
- MR1: Shatter Guard damage reduction increased to 80% / 88%.
- MR2: Shatter Guard damage reduction increased to 85% / 90% and triggers on any hit above 3% of max HP.

---

## DUELIST (Agility)

> The organized full kit (Tier 1–3) is in
> [`ClassDesign/Duelist.md`](ClassDesign/Duelist.md). This section retains the original
> Tier 1 plan reference.

A precision duelist who parries incoming blows, chains crits into extra strikes, builds
**Focus**, and cashes it for a Perfect Strike. Shadowblade avoids and poisons; Duelist stands
ground, parries, and turns a single duel target into a crit engine. Everything triggers
automatically from attacks, crits, parries and start-of-turn checks; nothing is manually activated.

### Class mechanic: Focus
- Maximum **6** (increased by upgrades). Starts at **0** each battle and resets after battle.
- **Baseline:** landing a crit grants **1 Focus**.
- Focus has no innate effect unless a skill uses it. Focused Strike makes each stack boost
  crits; Duelist's Pledge spends it automatically.

### Rarity table
- Common: Precision, Parry, Focused Strike, Blade Dance
- Uncommon: Flurry, Disarm
- Rare: Feint, Vital Point
- Epic: Last Stand
- Legendary: Duelist's Pledge

### 1. Precision — Common (3 ranks)
> Attacks have +**8% / 12% / 16%** crit chance and crits deal +**20% / 35% / 50%** damage.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Lethal Precision** | 2 | Precision crit chance +**4% / 8%**; crits ignore **25% / 40%** of enemy defense. |
| **Critical Mastery** | 1 | Each crit grants +**3%** damage for the fight (max +**30%**). |

### 2. Parry — Common (3 ranks)
> When hit, **15% / 20% / 25%** chance to parry: negate the hit and riposte for **120% / 150% / 180%** of your attack. Ripostes are attacks: they can crit and trigger on-attack effects.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Riposte Mastery** | 2 | Ripostes deal +**20% / 35%** damage and have +**15% / 25%** crit chance. |
| **Defensive Riposte** | 1 | Each parry grants **1** Focus and a shield for **8%** max HP. |

### 3. Focused Strike — Common (3 ranks)
> Parries also grant 1 Focus (crits already grant 1). Each Focus grants +**3% / 4% / 5%** crit chance and +**3% / 4% / 5%** crit damage.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Concentration** | 2 | Focus cap +**1 / 2**; each Focus also grants +**1% / 2%** damage. |
| **Focused Mind** | 1 | Each time you gain Focus, heal **2%** max HP (at most once per hit). |

### 4. Blade Dance — Common (3 ranks)
> Every attack has a **25% / 35% / 45%** chance to strike an extra time for **60% / 70% / 80%** damage. At rank 3 it can trigger a third hit.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Whirling Blade** | 2 | Blade Dance extra hits deal +**20% / 35%** damage and each extra hit grants **1** Focus. |
| **Blade Dance Mastery** | 1 | Blade Dance chance +**10%**; extra hits can trigger Blade Dance again (max **3** extra hits per turn). |

### 5. Flurry — Uncommon (3 ranks)
> Crits have a **35% / 45% / 55%** chance to trigger an extra attack for **60% / 70% / 80%** damage. Max **3** extra attacks per turn; Flurry attacks can crit and trigger Flurry.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Blade Storm** | 2 | Flurry extra attacks deal +**15% / 30%** damage and gain +**10% / 20%** crit chance. |
| **Endless Blades** | 1 | Flurry's per-turn limit rises from 3 to **5** extra attacks; each Flurry attack grants **1** Focus. |

### 6. Disarm — Uncommon (3 ranks)
> Attacks have an **18% / 25% / 32%** chance to stagger the target for 1 turn (it skips its next attack). Staggered enemies take extra damage from Ruthless Disarm.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Silencing Flourish** | 1 | When Disarm triggers, gain **1** Focus and your next attack has +**25%** crit chance. |
| **Ruthless Disarm** | 2 | Disarm chance +**5% / 10%**; staggered enemies take +**10% / 18%** damage from you. |

### 7. Feint — Rare (3 ranks)
> Attacks have an **18% / 25% / 32%** chance to blind the target for 1 turn (50% miss). Attacks against blinded enemies have +**12% / 18% / 24%** crit chance.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Misdirection** | 1 | Attacks against blinded enemies cannot miss and deal +**12%** damage. |
| **Feint Mastery** | 2 | Feint chance +**6% / 12%**; blinded enemies take +**8% / 15%** damage from crits. |

### 8. Vital Point — Rare (3 ranks)
> Against enemies below **60%** HP, crit chance +**20% / 30% / 40%** and crits heal **5% / 7% / 9%** max HP.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Executioner** | 1 | Vital Point applies below **75%** HP and grants +**10%** damage against enemies below the threshold. |
| **Vital Mastery** | 2 | Vital Point crit bonus +**10% / 15%**; crits against enemies below the threshold heal an extra **3% / 5%** max HP. |

### 9. Last Stand — Epic (2 ranks)
> Once per battle, when you would fall below 1 HP, drop to **25% / 40%** HP, gain **3 / 4** Focus, and your next attack is a guaranteed crit dealing **+100% / +150%** damage.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Last Breath** | 1 | When Last Stand triggers, deal **100%** of your attack to all enemies and gain **1** extra Focus. |
| **Undying Edge** | 2 | When Last Stand triggers, gain **20% / 30%** damage reduction for 2 turns and heal **5% / 8%** max HP each turn for 2 turns. |

### 10. Duelist's Pledge — Legendary (2 ranks)
> At the start of your turn with **4+ / 3+** Focus, your next attack becomes a **Perfect Strike**: it consumes all Focus, is a guaranteed crit, and deals +**12% / 16%** damage per Focus spent. A Perfect Strike counts as a crit for Flurry.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Duelist's Honor** | 2 | Perfect Strike also strikes an extra time for **50% / 70%** damage and grants a shield for **10% / 15%** max HP. |
| **Pledge Mastery** | 1 | Perfect Strike consumes only **half** your Focus (rounded down) and deals +**15%** damage per Focus spent. |

### Duelist synergy combos
- **Crit engine:** Precision + Focused Strike + Flurry + Vital Point. Crits build Focus, Focus
  raises crit chance, crits trigger Flurry extra attacks, and crits heal against weakened enemies.
- **Parry-riposte loop:** Parry + Riposte Mastery + Defensive Riposte + Focused Strike + Feint.
  Parries negate hits, ripostes crit and trigger on-attack effects, Feint blinds attackers so
  their follow-ups miss, and Misdirection turns blinded targets into guaranteed crit fodder.
- **Flurry of blades:** Blade Dance + Flurry + Whirling Blade + Disarm + Ruthless Disarm. Every
  hit can spawn more hits, each hit can stagger, and staggered enemies take bonus damage from
  the whole flurry. Whirling Blade turns the extra hits into Focus.
- **Focus cash-out:** Focused Strike + Concentration + Whirling Blade + Endless Blades +
  Duelist's Pledge + Duelist's Honor. Crits and extra hits fill Focus quickly; the next attack
  becomes a Perfect Strike whose crit triggers Flurry and bonus hits to rebuild Focus.
- **Last Stand swing:** Last Stand + Last Breath + Undying Edge + Vital Point + Duelist's Pledge.
  Surviving lethal grants Focus and a guaranteed crit next turn, often immediately arming
  Perfect Strike and Flurry while the shield/heal stabilizes you.

---

## CHRONOMANCER (Intellect)

A time-and-control caster who tags enemies with **Rifts**, freezes or staggers them, and lets
their attacks **Echo** across the field. Spellweaver builds stacks and casts spells; Chronomancer
sets up delayed bursts and control zones that reward planning several turns ahead. Every release
and burst is automatic (after attacks, on kills, or at turn start); no speed changes or manual triggers.

### Class mechanics
- **Echo:** battle resource (max **6**, starts at 0, resets after battle). Temporal Echo releases
  Echoes automatically as attacks build Echo; other Echo-using skills remain useful alongside it.
- **Rift:** a mark from Temporal Rift, lasting 2 turns (reapplying refreshes it). A rifted enemy
  counts as **controlled**.
- **Controlled enemy:** frozen, staggered, blinded, or rifted. No slows or speed changes.
- **Rarity table:**
  - Common: Temporal Echo, Stasis Field, Temporal Rift, Split Second
  - Uncommon: Future Sight, Loop
  - Rare: Rewind, Time Dilation
  - Epic: Paradox
  - Legendary: Singularity

### 1. Temporal Echo — Common (3 ranks)
> Attacks grant 1 Echo (max 6). After an attack, if you have 4+ Echo, release an Echo: hits all enemies for **35% / 50% / 65%** of your attack and consumes 4 Echo.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Reverberation** | 2 | Echoes deal +**15% / 30%** damage and have a **30% / 50%** chance to stagger each enemy hit for 1 turn. |
| **Echo Chamber** | 1 | Echoes release at **3 Echo** instead of 4. |

### 2. Stasis Field — Common (3 ranks)
> Attacks have a **15% / 22% / 30%** chance to freeze the target for 1 turn.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Deep Freeze** | 1 | Frozen enemies take +**20%** damage and freeze lasts 1 extra turn. |
| **Shatterpoint** | 2 | Hitting a frozen enemy has a **35% / 55%** chance to shatter it: deal +**40% / 65%** bonus damage and end the freeze. |

### 3. Temporal Rift — Common (3 ranks)
> Attacks place a Rift on the target for 2 turns. Rifted enemies take +**8% / 11% / 14%** damage from you. When a Rift expires or its target dies, it bursts for **60% / 80% / 100%** of your attack to all other enemies.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Unstable Rift** | 2 | Rift bursts deal +**20% / 35%** damage and have a **35% / 55%** chance to stagger enemies hit for 1 turn. |
| **Spreading Rift** | 1 | When a Rift bursts, place a fresh Rift on one other enemy for 2 turns. |

### 4. Split Second — Common (3 ranks)
> Attacks have a **20% / 28% / 36%** chance to strike a second time for **55% / 65% / 75%** damage. Extra hits count as attacks for Echo, Stasis Field and Rift.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Fractured Timeline** | 2 | Split Second extra hits deal +**15% / 30%** damage and have a **20% / 35%** chance to strike a third time for 50% damage. |
| **Stolen Moment** | 1 | Split Second extra hits cannot miss and gain +**20%** crit chance. |

### 5. Future Sight — Uncommon (3 ranks)
> When a single hit deals **12% / 10% / 8%**+ of your max HP, blind the attacker for 1 turn and gain a shield for **8% / 10% / 12%** max HP (once per turn).

| Upgrade | Ranks | Effect |
|---|---|---|
| **Precognition** | 1 | Future Sight also staggers the attacker for 1 turn. |
| **Forewarned** | 2 | Future Sight shield +**5% / 10%** max HP; while shielded, you take **8% / 12%** less damage. |

### 6. Loop — Uncommon (3 ranks)
> Kills grant 1 Loop stack for the fight (max **4 / 5 / 6**). Each stack grants +**5% / 6% / 8%** damage. At 3+ stacks, Echoes release with 1 less Echo.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Temporal Loop** | 2 | Each Loop stack also grants +**3% / 5%** chance for attacks to freeze the target. |
| **Endless Loop** | 1 | At max Loop stacks, each kill releases an Echo for 60% of your attack to all enemies and consumes 1 Loop stack. |

### 7. Rewind — Rare (2 ranks)
> Once per battle, when you would fall below 1 HP, rewind to **30% / 45%** max HP, deal **50% / 75%** of your attack to all enemies, and gain **3 / 4** Echo.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Second Timeline** | 1 | Rewind triggers **2** times per battle. |
| **Borrowed Time** | 2 | When Rewind triggers, gain a shield for **15% / 25%** max HP and +**30% / 50%** damage for 2 turns. |

### 8. Time Dilation — Rare (3 ranks)
> Deal +**6% / 8% / 10%** damage per controlled enemy, up to +**24% / 32% / 40%**.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Gravity of Time** | 2 | Each controlled enemy also grants +**3% / 4%** damage reduction, up to +**12% / 16%**. |
| **Temporal Mastery** | 1 | Controlled enemies take +**15%** damage from Echoes and Rift bursts. |

### 9. Paradox — Epic (2 ranks)
> At the start of your turn, each controlled enemy takes **20% / 30%** of your attack as true damage. If 2+ enemies are controlled, gain **1 / 2** Echo.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Closed Loop** | 2 | Paradox damage +**20% / 40%**; each enemy hit has a **20% / 35%** chance to be staggered for 1 turn. |
| **Grandfather Paradox** | 1 | Enemies killed by Paradox burst as if a Rift burst (**100%** of your attack to all other enemies). |

### 10. Singularity — Legendary (2 ranks, requires Temporal Echo)
> Every 3rd Echo release becomes a Singularity: hits all enemies for **120% / 160%** of your attack, staggers them for 1 turn, and grants **2 / 3** Echo.

| Upgrade | Ranks | Effect |
|---|---|---|
| **Absolute Zero** | 1 | Singularity freezes enemies for 1 turn instead of staggering and deals +**25%** damage to enemies that were already controlled. |
| **Event Horizon** | 2 | Singularity heals **4% / 7%** max HP per enemy hit and grants a shield for **10% / 15%** max HP. |

### Chronomancer synergy combos
- **Echo–Rift chain reaction:** Temporal Echo + Temporal Rift + Split Second + Singularity.
  Split Second adds attacks (and Echo), Echo releases hit every enemy and advance Singularity,
  and Rift bursts/chains clean up weakened packs. Spreading Rift turns one death into a chain.
- **Freeze control:** Stasis Field + Deep Freeze + Shatterpoint + Future Sight. Freeze locks
  enemies out of turns, Deep Freeze amplifies all damage into frozen targets, and Shatterpoint
  cashes a freeze for burst before reapplying it. Precognition adds an automatic stagger to big hits.
- **Control payoff:** Stasis Field + Temporal Rift + Future Sight + Temporal Echo (Reverberation)
  + Time Dilation + Paradox. Stack controlled enemies across the pack; Time Dilation scales all
  damage, Paradox ticks at turn start and refunds Echo, and control upgrades keep the chain alive.
- **Loop snowball:** Loop + Temporal Loop + Endless Loop + Temporal Rift. Kills grow Loop stacks
  for more damage and freeze chance; at max stacks every kill sends out an Echo while Rift bursts
  trigger further kills. Strongest in multi-enemy fights.
- **Rewind safety net:** Rewind + Second Timeline + Borrowed Time + Future Sight + Forewarned.
  Automatic shields, blinds and rewinds keep the Chronomancer alive long enough for Echo and
  Paradox to finish the fight; Rewind's Echo gain can immediately fuel the next release.
- **Tension:** Shatterpoint wants to consume freezes for burst, while Deep Freeze, Time Dilation
  and Paradox prefer frozen enemies kept alive. Echo Chamber makes Echoes release more often
  but changes the rhythm of Singularity; holding control effects vs. cashing them is the key decision.
