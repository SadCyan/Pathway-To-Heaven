# Duelist — Class Plan, T1 Foundation, T2 & T3 Brainstorm

> Organized class doc: [`ClassDesign/Duelist.md`](../ClassDesign/Duelist.md) (includes the
> Tier 1 kit from `planned-classes.md`). This file remains the design/planning notes.

Design-only planning document. Numbers are placeholders for simulation. Tier 2 / Tier 3 use **R1 / R2** ranks.
References checked: `planned-classes.md` (Duelist T1 kit, Focus), `third_feedback.txt`, `third-feedback-plan.md` (Stage 4.1),
`third-wave-stages/stage-4-new-classes-visual-identity.md`, `item-list.md` (Duelist's Guard/Ring/Glove).

**Class fantasy:** A single slender sword, an empty off-hand, and absolute confidence. The Duelist wins by reading
the enemy: parrying the blow, answering with a riposte, turning every crit into tempo, and finally cashing Focus
into a Perfect Strike. They are the anti-armor, anti-monster fencer — precision over brute force.

**Unique playstyle:** **Focus** (max 6, starts 0 each battle; crits grant 1 Focus) + **Parry/Riposte** + multi-hit
**Blade Dance/Flurry** chains. Everything triggers automatically from attacks, crits, parries, staggers, blinds, and
turn starts. No speed changes; control is stagger (skip next attack) and blind (50% miss). Lower HP than average.

**Reference conflict resolved:** `third_feedback.txt` says the off-hand slot is restricted ("cannot equip anything
there"); Stage 4 says "limited to light off-hand items". This plan follows the sharper user-feedback version:
**Duelist cannot equip any off-hand item** (no shield, no off-hand weapon, no parrying dagger). Their parry is innate,
and the empty-off-hand restriction is part of the class's identity and balance budget.

---

## T1 Foundation (from `planned-classes.md`)

### Base skills (10)
| Skill | Rarity | Ranks | Effect |
|---|---|---:|---|
| Precision | Common | 3 | +8% / 12% / 16% crit chance; crits +20% / 35% / 50% damage. |
| Parry | Common | 3 | When hit, 15% / 20% / 25% parry: negate hit and riposte for 120% / 150% / 180% attack (can crit and proc on-attack effects). |
| Focused Strike | Common | 3 | Parries also grant 1 Focus; each Focus grants +3% / 4% / 5% crit chance and crit damage. |
| Blade Dance | Common | 3 | Every attack has 25% / 35% / 45% chance to strike again for 60% / 70% / 80% damage; rank 3 can trigger a third hit. |
| Flurry | Uncommon | 3 | Crits have 35% / 45% / 55% chance to trigger an extra attack for 60% / 70% / 80% damage (max 3/turn; Flurry attacks can crit and trigger Flurry). |
| Disarm | Uncommon | 3 | Attacks have 18% / 25% / 32% chance to stagger 1 turn. Staggered enemies take extra damage from Ruthless Disarm. |
| Feint | Rare | 3 | Attacks have 18% / 25% / 32% chance to blind 1 turn; attacks vs blinded enemies +12% / 18% / 24% crit chance. |
| Vital Point | Rare | 3 | Vs enemies below 60% HP: +20% / 30% / 40% crit chance; crits heal 5% / 7% / 9% max HP. |
| Last Stand | Epic | 2 | Once per battle, when falling below 1 HP drop to 25% / 40% HP, gain 3 / 4 Focus, next attack guaranteed crit +100% / +150%. |
| Duelist's Pledge | Legendary | 2 | Start of turn with 4+ / 3+ Focus: next attack is a Perfect Strike (consumes all Focus, guaranteed crit, +12% / 16% damage per Focus spent). Counts as crit for Flurry. |

### Modifiers (20)
Lethal Precision (2), Critical Mastery (1), Riposte Mastery (2), Defensive Riposte (1), Concentration (2), Focused Mind (1),
Whirling Blade (2), Blade Dance Mastery (1), Blade Storm (2), Endless Blades (1), Silencing Flourish (1), Ruthless Disarm (2),
Misdirection (1), Feint Mastery (2), Executioner (1), Vital Mastery (2), Last Breath (1), Undying Edge (2), Duelist's Honor (2), Pledge Mastery (1).

### T1 Synergistic Combos
1. **Crit Engine** — Precision + Focused Strike + Flurry + Vital Point (Lethal Precision, Critical Mastery, Blade Storm, Executioner, Vital Mastery). Crits build Focus, Focus raises crit chance, crits trigger Flurry, and crits heal below 60%.
2. **Parry-Riposte Loop** — Parry + Riposte Mastery + Defensive Riposte + Focused Strike + Feint + Misdirection + Focused Mind + Concentration. Parries grant Focus/shield, ripostes crit and proc on-attack effects, blinded enemies miss follow-ups, guaranteed crits vs blinded feed the engine.
3. **Hundred Cuts** — Blade Dance + Whirling Blade + Blade Dance Mastery + Flurry + Blade Storm + Endless Blades + Disarm + Ruthless Disarm + Silencing Flourish. Every hit spawns more hits, extra hits grant Focus, staggers increase damage from the whole flurry.
4. **Perfect Strike Cash-out** — Focused Strike + Concentration + Whirling Blade + Endless Blades + Duelist's Pledge + Pledge Mastery + Duelist's Honor. Multi-hits fill Focus; the next turn's Perfect Strike crits, triggers Flurry, and the bonus hits rebuild Focus.
5. **Last Stand Duel** — Last Stand + Last Breath + Undying Edge + Vital Point + Duelist's Pledge. Surviving lethal grants Focus and a guaranteed crit, often immediately arming Perfect Strike and Flurry while shields/heals stabilize.
6. **Blind Fencer** — Feint + Feint Mastery + Misdirection + Disarm + Silencing Flourish + Parry + Defensive Riposte. Blind forces misses, attacks vs blinded crit more, and Disarm staggers attackers to lock them out of turns.

---

## T2 / T3 Brainstorm — Four Iterations

### Iteration 1 — Branch Expansion
- Multi-hit: Flow/Tempo stacks, extra-hit cleave, extra-hit defense shred, gathering Focus from extra hits.
- Focus/Perfect Strike: Focus defense, Focus overflow crit damage, Perfect Strike amplifier, patient duelist.
- Parry/Riposte: double riposte, riposte control procs, guaranteed crit riposte on staggered/blinded.
- Control: blind-miss rewards, stagger pressure, defense shred, disarm lockdown.
- Piercing/single-target: defense ignore, lone-enemy bonuses, first-hit crits, sunder defense.
- Low HP: comeback bonuses, execute-range crits, survive-and-punish, last-stand support.

### Iteration 2 — Hooks & Conversion
- Use existing crit, parry, riposte, stagger, blind, extra attack, extra hit, Focus gain/spend, and lethal hooks.
- Do not duplicate T1 modifiers; T2 adds new triggers and resource conversions (extra hit -> Flow, crit -> Flow/defense shred, etc.).
- New trackers: **Flow** (extra-hit stacks), **Opening** (single-target defense shred), **Focus overflow**, **Parry/Riposte counters**.
- Add anti-recursion: extra hits cannot recursively trigger themselves; riposte chains cap per parry; once-per-turn Focus triggers.
- Cut raw "+X% crit" duplicates; keep only effects that change decisions or unlock branches.

### Iteration 3 — Choice Pairs & Anchors
Paired opposing philosophies: multi-hit Flow vs patient Focused Duelist; reactive Riposte Cascade vs aggressive Relentless Advance;
armor-shred Sundering Blades vs defensive Perfect Riposte; low-enemy Coup de Grace vs low-hero Cornered Beast;
wide Blade Cyclone vs single-target Piercing Thrust. T3 capstones anchor to the branch they directly extend; generic capstones
support cross-branch crit/parry/Focus play.

### Iteration 4 — Combo Stress Test & Trim
Checked every top-10 combo for choice-pair legality and anchored T3 prerequisites. Cut any combo needing both halves.
Capped Flow stacks, riposte chains, and Focus overflow. Final: 20 T2 (10 choice + 10 normal), 11 T3 (7 anchored + 4 generic).

---

## Top 10 Combos

| # | Combo | T2 picks | T3 picks | Engine |
|---:|---|---|---|---|
| 1 | Flowing Storm | Flowing Steel, Blade Cyclone, Gathering Steel | Endless Tempest, Thousand-Blade Hurricane | Blade Dance/Flurry spam builds Flow crit/attack; every 3rd extra hit becomes a cyclone; Tempest turns extra hits into free hits. |
| 2 | Perfect Duel | Focused Duelist, Perfect Clarity, Duelist's Poise, Lone Duel | Perfect Duelist, Duelist's Crown | Hoard Focus for defense/damage, overflow crits, then Perfect Strike cash-out; lone enemy adds crit damage. |
| 3 | Mirror Steel | Riposte Cascade, Perfect Riposte, Reflexive Control, Duelist's Poise | Mirror of Steel, Flawless Guard | Parry triggers double riposte; ripostes blind/stagger and guaranteed-crit controlled targets; Focus feeds defense. |
| 4 | Relentless Executioner | Relentless Advance, Coup de Grace, Blinding Dance, Relentless Pursuit | Duelist's Verdict, Piercing Crescendo | Disarm/Feint control grants Focus and crit vs controlled targets; low-HP crits heal and finish; Verdict executes. |
| 5 | Last Argument | Cornered Beast, Focused Duelist, Duelist's Poise, Vital Flow | Last Argument, Perfect Duelist | Below 50% HP: parry chance/damage/heal ramp, Focus defense protects, last parry or crit turns the duel. |
| 6 | Heartseeker | Piercing Thrust, Sundering Blades, Lone Duel, Opening Gambit | Heartseeker, Piercing Crescendo | Single-target armor ignore + defense shred from extra hits; lone-enemy bonus stacks; first crits open the guard. |
| 7 | Blinding Duelist | Perfect Riposte, Blinding Dance, Reflexive Control, Duelist's Poise | Flawless Guard, Grandmaster's Poise | Feint blinds, missed attacks grant Focus, ripostes vs blinded are guaranteed crits; parry shields sustain. |
| 8 | Sundering Flurry | Sundering Blades, Flowing Steel, Gathering Steel, Relentless Pursuit | Endless Tempest, Grandmaster's Poise | Every extra hit shreds defense; Flow ramps crits; stagger converts into crit chance on the shred target. |
| 9 | Relentless Corner | Relentless Advance, Cornered Beast, Duelist's Poise, Perfect Clarity | Last Argument, Flawless Guard | Aggressive control + low-HP parry engine: stagger/blind gives Focus/crit, low HP gives parry/damage/heal. |
| 10 | Riposte Focus | Riposte Cascade, Focused Duelist, Reflexive Control, Perfect Clarity | Mirror of Steel, Perfect Duelist | Parries generate double ripostes and Focus; Focus shields/damage; Perfect Strike and riposte crits loop Focus. |



---

## Tier 2 — Choice-Node Pairs (10 skills, 5 pairs)

### Pair 1 — **Flowing Steel** ↔ **Focused Duelist**
**Flowing Steel** — *Choice node (excludes Focused Duelist) · Anchor: Flurry*
- **R1 / R2:** Each extra attack or extra hit grants 1 Flow stack (max **5 / 7**) for the fight: +**2% / 3%** crit chance and +**1% / 2%** crit damage per stack.
- **Trigger:** extra attacks (Flurry, gear, Blade Dance) and extra hits (Blade Dance, Duelist's Honor); excludes ripostes/counters.

**Focused Duelist** — *Choice node (excludes Flowing Steel) · Anchor: Focused Strike*
- **R1 / R2:** Each Focus also grants **+1% / +2%** damage reduction (up to +6% / +12%). While you have **4+ / 3+** Focus, your attacks deal **+10% / +15%** damage and cannot miss. When you spend Focus, gain a shield equal to **4% / 6%** max HP per Focus spent (once per spend).

### Pair 2 — **Riposte Cascade** ↔ **Relentless Advance**
**Riposte Cascade** — *Choice node (excludes Relentless Advance) · Anchor: Parry*
- **R1 / R2:** When Parry triggers, perform a second riposte at **55% / 75%** power. If either riposte crits, gain 1 additional Focus and your next attack has +**10% / 15%** crit chance.

**Relentless Advance** — *Choice node (excludes Riposte Cascade) · Anchor: Disarm*
- **R1 / R2:** Attacks against staggered or blinded enemies gain **+15% / +25%** crit chance and ignore **10% / 18%** defense. When you apply stagger or blind to an enemy, gain 1 Focus (once per action).

### Pair 3 — **Sundering Blades** ↔ **Perfect Riposte**
**Sundering Blades** — *Choice node (excludes Perfect Riposte) · Anchor: Blade Dance*
- **R1 / R2:** Each extra hit or extra attack reduces the target's defense by **2% / 3%** for the fight, up to **18% / 28%**. Against staggered enemies this reduction is doubled.

**Perfect Riposte** — *Choice node (excludes Sundering Blades) · Anchor: Parry*
- **R1 / R2:** Ripostes against blinded or staggered enemies are guaranteed critical hits and deal +**20% / 35%** critical damage. If a riposte kills its target, your next attack is a guaranteed critical hit.

### Pair 4 — **Coup de Grace** ↔ **Cornered Beast**
**Coup de Grace** — *Choice node (excludes Cornered Beast) · Anchor: Vital Point*
- **R1 / R2:** Critical hits against enemies below **40% / 50%** HP deal +**20% / 35%** damage and heal **3% / 5%** max HP.

**Cornered Beast** — *Choice node (excludes Coup de Grace) · Anchor: Last Stand*
- **R1 / R2:** While below **50% / 60%** HP, gain +**10% / 16%** parry chance and +**12% / 20%** damage. Each parry below the threshold heals **2% / 3%** max HP and grants 1 Focus.

### Pair 5 — **Blade Cyclone** ↔ **Piercing Thrust**
**Blade Cyclone** — *Choice node (excludes Piercing Thrust) · Anchor: Blade Dance*
- **R1 / R2:** Every **3rd / 2nd** extra hit also strikes all other enemies for **45% / 65%** attack. If no other enemies exist, it instead hits the primary target again for **25% / 40%** attack.

**Piercing Thrust** — *Choice node (excludes Blade Cyclone) · Anchor: Precision*
- **R1 / R2:** Your attacks ignore **15% / 25%** of enemy defense. When only one enemy remains, your attacks deal **+10% / 15%** more damage and critical hits ignore an additional **10%** defense.

---

## Tier 2 — Normal Skills (10)

**Reflexive Control** — *Anchor: Parry*
- **R1 / R2:** Your ripostes roll Disarm and Feint at **50% / 75%** of their normal chance. A riposte that staggers or blinds grants 1 Focus.

**Blinding Dance** — *Anchor: Feint*
- **R1 / R2:** When a blinded enemy misses you, gain 1 Focus and your next attack against that enemy has +**15% / 25%** crit chance (once per enemy turn; stacks up to 2 / 3).

**Relentless Pursuit** — *Anchor: Disarm*
- **R1 / R2:** Staggered enemies take **+8% / 12%** damage from you. When a stagger expires, your next attack against that enemy has +**15% / 25%** crit chance.

**Opening Gambit** — *Anchor: Precision*
- **R1 / R2:** The first attack of each battle is a guaranteed critical hit dealing **+40% / 60%** damage. Every **3rd / 2nd** turn, your first attack also has +**15% / 20%** crit chance.

**Vital Flow** — *Anchor: Vital Point*
- **R1 / R2:** The first critical hit each turn heals **2% / 3%** max HP even when the target is above Vital Point's threshold.

**Gathering Steel** — *Anchor: Blade Dance*
- **R1 / R2:** Every **3rd / 2nd** extra hit grants 1 Focus and increases your next main attack's damage by **10% / 15%** (stacks up to 2 / 3; consumed on main attack).

**Perfect Clarity** — *Anchor: Focused Strike*
- **R1 / R2:** When you would gain Focus while at cap, instead gain +**8% / 12%** crit damage for your next attack (stacks up to 2 / 3).

**Duelist's Poise** — *Anchor: Parry*
- **R1 / R2:** While you have **3+ / 2+** Focus, gain +**5% / 8%** parry chance and you cannot be staggered or blinded.

**Lone Duel** — *Anchor: Precision*
- **R1 / R2:** While only one enemy remains, gain +**8% / 14%** parry chance and +**10% / 16%** critical damage.

**Staggering Blow** — *Anchor: Disarm*
- **R1 / R2:** Every **3rd / 2nd** landed attack against a staggered enemy triggers a free riposte for **80% / 120%** attack (counts as a riposte; can crit; cannot trigger itself).

---

## Tier 3 — Capstones (11)

**Endless Tempest** — *Tier 3 · Anchored: **requires Flowing Steel** (T2)*
- **R1 / R2:** Flow stacks no longer expire (already for fight) and cap rises to **9 / 12**. At **6+ / 8+** Flow, your extra attacks and extra hits cannot miss and deal **+25% / +40%** damage; every **5th / 4th** extra hit triggers one free Blade Dance hit.
- **Requirement:** Flowing Steel is required to select this skill. Locked if Focused Duelist was chosen.

**Perfect Duelist** — *Tier 3 · Anchored: **requires Focused Duelist** (T2)*
- **R1 / R2:** While you have **4+ / 3+** Focus, your attacks deal +**20% / 30%** damage, critical hits grant **+1** additional Focus (once per turn), and shields from spending Focus are **50% / 75%** stronger. At **6 / 5+** Focus, your next attack also cannot miss.
- **Requirement:** Focused Duelist is required. Locked if Flowing Steel was chosen.

**Mirror of Steel** — *Tier 3 · Anchored: **requires Riposte Cascade** (T2)*
- **R1 / R2:** Riposte Cascade's second riposte deals **100% / 125%** power, and if it crits it triggers a third riposte at **50% / 70%** power (max once per parry). Each parry heals **3% / 5%** max HP.
- **Requirement:** Riposte Cascade is required. Locked if Relentless Advance was chosen.

**Duelist's Verdict** — *Tier 3 · Anchored: **requires Coup de Grace** (T2)*
- **R1 / R2:** The first time each battle a critical hit drops a non-boss enemy below **25% / 35%** HP, execute it; against bosses instead deal **+80% / +120%** bonus damage. Executions grant 1 extra attack this turn and 1 Focus.
- **Requirement:** Coup de Grace is required. Locked if Cornered Beast was chosen.

**Last Argument** — *Tier 3 · Anchored: **requires Cornered Beast** (T2)*
- **R1 / R2:** While below **50% / 60%** HP, your parries grant **+2** Focus instead of 1 and each critical hit heals **4% / 6%** max HP. The first time each battle you would fall below 1 HP while below the threshold, spend 4 Focus if you have it to survive at 1 HP and gain a shield for **20% / 30%** max HP.
- **Requirement:** Cornered Beast is required. Locked if Coup de Grace was chosen.

**Heartseeker** — *Tier 3 · Anchored: **requires Piercing Thrust** (T2)*
- **R1 / R2:** Piercing Thrust ignores **40% / 60%** defense total. While only one enemy remains, critical hits deal **+30% / +50%** critical damage and reduce that enemy's damage dealt by **15% / 25%** for 1 turn.
- **Requirement:** Piercing Thrust is required. Locked if Blade Cyclone was chosen.

**Thousand-Blade Hurricane** — *Tier 3 · Anchored: **requires Blade Cyclone** (T2)*
- **R1 / R2:** Blade Cyclone triggers every **2nd / 1st** extra hit and its other-enemy damage rises to **65% / 90%**. With one enemy, its repeat strike is **40% / 60%**; cyclone hits can trigger Blade Dance's chance but cannot trigger another cyclone.
- **Requirement:** Blade Cyclone is required. Locked if Piercing Thrust was chosen.

**Grandmaster's Poise** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Your first attack each turn cannot miss and gains +**10% / 15%** crit chance. Each critical hit grants +**4% / 6%** crit damage for the fight (max **5 / 8** stacks).

**Flawless Guard** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Gain +**5% / 8%** parry chance. Each parry grants a shield equal to **6% / 9%** max HP and makes your next attack deal **+15% / +25%** damage.

**Duelist's Crown** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** At battle start gain **2 / 3** Focus, and your first attack each battle is a guaranteed critical hit dealing **+50% / +80%** damage. Whenever you spend Focus, gain +**3% / 5%** crit damage for the fight (max **5 / 8** stacks).

**Piercing Crescendo** — *Tier 3 · Generic T3 gate*
- **R1 / R2:** Every **3rd / 2nd** consecutive landed attack against the same enemy ignores all defense and grants 1 Focus. Critical hits against that enemy deal **+15% / +25%** damage.

---

## T3 Gating Summary

| T3 skill | Gate | T2 requirement | Why |
|---|---|---|---|
| Endless Tempest | Anchored | **Flowing Steel** | Directly upgrades Flow stacks/multi-hit loop. |
| Perfect Duelist | Anchored | **Focused Duelist** | Directly upgrades Focus defense/damage package. |
| Mirror of Steel | Anchored | **Riposte Cascade** | Extends second-riposte chain. |
| Duelist's Verdict | Anchored | **Coup de Grace** | Directly upgrades low-HP crit finisher. |
| Last Argument | Anchored | **Cornered Beast** | Extends low-HP parry/comeback package. |
| Heartseeker | Anchored | **Piercing Thrust** | Directly upgrades single-target armor pierce. |
| Thousand-Blade Hurricane | Anchored | **Blade Cyclone** | Directly upgrades extra-hit cyclone. |
| Grandmaster's Poise | Generic | Any maxed T2 + upgrades | Cross-branch crit scaling. |
| Flawless Guard | Generic | Any maxed T2 + upgrades | Cross-branch parry durability. |
| Duelist's Crown | Generic | Any maxed T2 + upgrades | Cross-branch opener/Focus payoff. |
| Piercing Crescendo | Generic | Any maxed T2 + upgrades | Single-target pressure for any build. |

---

## Counts & Validation
- T2: **20** unique (10 choice-node in 5 pairs + 10 normal). T3: **11** (7 anchored, 4 generic).
- Choice pairs: Flowing Steel ↔ Focused Duelist; Riposte Cascade ↔ Relentless Advance; Sundering Blades ↔ Perfect Riposte;
  Coup de Grace ↔ Cornered Beast; Blade Cyclone ↔ Piercing Thrust.
- Anchored T3 skills follow their chosen branch and are locked if their choice-node T2's partner was selected.
- No listed Top-10 combo contains both halves of any pair; all anchored prerequisites are met by listed T2 picks.
