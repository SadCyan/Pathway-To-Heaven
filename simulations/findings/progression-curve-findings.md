# New-Player Progression Curve — Detailed Findings

**Date:** 2026-12-30 (gold formula corrected 2026-12-30)
**Scope:** Stage-2 rules finalized 2026-12-29. Simulations follow Combat.cs, Shop.cs, HeroPower.cs, Skills.cs, ItemData.cs, RunRules.cs gold rewards.
**Goal:** Quantify how many more laps a player can complete between runs as they spend essence on stat upgrades, so the design team can make informed balancing decisions.

**Not modeled:** smithing, treasure corner, black market, bounty. Gold rewards now match game code.

**Correction:** Initial findings used an incorrect gold formula (per-enemy instead of per-battle), underestimating gold by ~29%. All tables below reflect the corrected formula verified against RunRules.cs.

---

## TL;DR — Key Numbers

### First-run baseline (no upgrades)
| Class | Avg Lap | Median | Essence Earned |
|---|---:|---:|---:|
| Shadowblade | 8.89 | 9 | 50.4 |
| Spellweaver | 11.29 | 11 | 70.9 |
| Paladin | 7.71 | 8 | 41.2 |

### Progression with shop + gear + stats (realistic player experience)
| Class | Run 1 → Run 3 | Run 3 → Run 10 | Run 10 → Run 20 |
|---|---:|---:|---:|
| Shadowblade | +11.3 laps | +9.2 laps | +1.9 laps |
| Spellweaver | +7.5 laps | +8.2 laps | +2.8 laps |
| Paladin | +11.5 laps | +8.9 laps | +1.3 laps |

**Run 20 averages:** Shadowblade 36.0, Spellweaver 29.9, Paladin 29.6.

**Key change from corrected gold:** All classes improve, especially Paladin (+6.1 laps at run 20 vs old value). Paladin now starts its explosive growth earlier (run 1→2: +6.7 laps) and nearly catches Spellweaver by run 20.

**The shop is the dominant progression driver:** Without shop (stats-only sim), Shadowblade gains only +5.2 laps over 40 runs. With shop and corrected gold, it gains +22.4 laps in just 20 runs.

---

## 1. Methodology

Three simulation angles were used:

| Simulation | File | Scope | Runs |
|---|---|---|---:|
| First-run baseline | `first_run_sim.py` | No upgrades, no gear, no shop spending | 1000 per class |
| Stats-only progression | `progression_sim.py` | Essence → stats only, no shop/gear | 50 seeds × 40 runs |
| Full progression | `balance_sim.py --progress` | Shop buying, gear pulls, soulbound items, stats | 100 seeds × 20 runs |

All use finalized Stage-2 rules (continuous enemy scaling from lap 15, tiered essence costs/boosts/rewards).

---

## 2. First-Run Baseline (No Essence Spent)

Simulates a brand-new player with no meta upgrades, no gear purchases, one starting skill. 1000 runs per class.

### Shadowblade (8.89 avg, range 7–12)

| Lap | Count | Pct |
|---|---:|---:|
| 7 | 44 | 4.4% |
| 8 | 345 | 34.5% |
| 9 | 365 | 36.5% |
| 10 | 178 | 17.8% |
| 11 | 61 | 6.1% |
| 12 | 7 | 0.7% |

- Earns ~50 essence per run on average.
- Dies mostly laps 8-9, clustered tightly. Consistent but not great.

### Spellweaver (11.29 avg, range 8–14)

| Lap | Count | Pct |
|---|---:|---:|
| 8 | 28 | 2.8% |
| 9 | 88 | 8.8% |
| 10 | 193 | 19.3% |
| 11 | 249 | 24.9% |
| 12 | 216 | 21.6% |
| 13 | 148 | 14.8% |
| 14 | 78 | 7.8% |

- Strongest first-run class. Chain Lightning AoE + Arcane Buildup synergize early.
- Earns ~71 essence per run — highest of all classes.
- Wider spread (8-14) means more variance but higher ceiling.

### Paladin (7.71 avg, range 6–12)

| Lap | Count | Pct |
|---|---:|---:|
| 6 | 5 | 0.5% |
| 7 | 449 | 44.9% |
| 8 | 412 | 41.2% |
| 9 | 107 | 10.7% |
| 10 | 23 | 2.3% |
| 11 | 3 | 0.3% |
| 12 | 1 | 0.1% |

- Weakest first-run class. Defensive skills don't compensate for raw damage gap early.
- Earns ~41 essence per run — lowest.
- Very tight cluster at laps 7-8 (86% of runs). Frustratingly consistent.

---

## 3. Full Progression Curve (With Shop + Gear + Stats)

Each run: player buys every shop upgrade they can afford, one gear pull when essence ≥20, then spends remaining essence on stats (greedy balanced). A soulbound item is kept and improved between runs.

### Shadowblade Progression

| Run | Avg Lap | P10 | Median | P90 | Past Boss 1 | Essence/run | + vs Run 1 |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 13.6 | 5 | 13 | 22 | 61% | 68 | — |
| 2 | 20.1 | 8 | 18 | 33 | 89% | 109 | **+6.5** |
| 3 | 24.9 | 10 | 22 | 41 | 95% | 149 | **+11.3** |
| 5 | 29.0 | 12 | 26 | 44 | 99% | 186 | **+15.4** |
| 8 | 31.9 | 14 | 30 | 44 | 100% | 216 | **+18.3** |
| 10 | 34.1 | 16 | 32 | 45 | 100% | 238 | **+20.5** |
| 15 | 35.7 | 18 | 34 | 45 | 100% | 272 | **+22.1** |
| 20 | 36.0 | 19 | 34 | 45 | 100% | 285 | **+22.4** |

**Observations (corrected gold):**
- First-run baseline now 13.6 avg (vs 8.89 no-shop baseline) — higher gold from start.
- Massive jump runs 1→3: +11.3 laps. The first gear purchases and cheap essence upgrades compound faster.
- By run 3, first boss is 95% clear (was run 5 before correction).
- Starts plateauing around run 15-20; P10 still stuck at 18-19 even when average is 36.
- High variance (P10 to P90 spread of ~26 laps) means some runs are wildly successful.
- **vs old numbers:** Run 20 improved from 32.0 → 36.0 (+4 laps). Run 1 improved from 8.6 → 13.6 (+5 laps).

### Spellweaver Progression

| Run | Avg Lap | P10 | Median | P90 | Past Boss 1 | Essence/run | + vs Run 1 |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 11.4 | 5 | 11 | 18 | 62% | 64 | — |
| 2 | 16.2 | 7 | 15 | 27 | 84% | 92 | **+4.8** |
| 3 | 18.9 | 10 | 17 | 30 | 93% | 114 | **+7.5** |
| 5 | 22.0 | 13 | 20 | 33 | 99% | 138 | **+10.6** |
| 8 | 25.2 | 16 | 23 | 35 | 100% | 171 | **+13.8** |
| 10 | 27.1 | 18 | 25 | 37 | 100% | 190 | **+15.7** |
| 15 | 29.4 | 20 | 27 | 39 | 100% | 220 | **+18.0** |
| 20 | 29.9 | 21 | 28 | 39 | 100% | 234 | **+18.5** |

**Observations (corrected gold):**
- Still strongest start among no-shop baselines (11.29 avg), but Shadowblade overtakes it by run 2 with shop access.
- Plateaus earlier than Shadowblade — by run 15 growth nearly stops (+0.5 laps from run 15→20).
- Narrower P10-P90 spread (~18-19 laps) — more consistent but less ceiling.
- **vs old numbers:** Run 20 improved from 27.5 → 29.9 (+2.4 laps). Smallest improvement of three classes.
- Chain Lightning AoE + Arcane Buildup synergize early but hit diminishing returns faster.

### Paladin Progression

| Run | Avg Lap | P10 | Median | P90 | Past Boss 1 | Essence/run | + vs Run 1 |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 7.9 | 3 | 8 | 14 | 42% | 44 | — |
| 2 | 14.6 | 7 | 14 | 27 | 82% | 80 | **+6.7** |
| 3 | 19.4 | 11 | 18 | 32 | 94% | 114 | **+11.5** |
| 5 | 23.3 | 13 | 22 | 36 | 99% | 143 | **+15.4** |
| 8 | 26.8 | 16 | 26 | 39 | 100% | 182 | **+18.9** |
| 10 | 28.3 | 17 | 27 | 40 | 100% | 199 | **+20.4** |
| 15 | 29.3 | 18 | 28 | 40 | 100% | 221 | **+21.4** |
| 20 | 29.6 | 21 | 28 | 40 | 100% | 228 | **+21.7** |

**Observations (corrected gold):**
- Still weakest start (7.71 avg first-run no-shop, 7.9 with shop), but with corrected gold, run 1 boss clear is 42% (was 28%).
- **Most dramatic improvement from gold correction:** run 20 jumped from 23.5 → 29.6 (+6.1 laps). Biggest beneficiary of the fix.
- Explosive early growth: run 1→2 is +6.7 laps, run 1→3 is +11.5 laps. This is the most noticeable "I'm getting stronger!" moment for players.
- By run 10, Paladin (28.3) is almost catching Spellweaver (27.1). By run 20, they're nearly identical (29.6 vs 29.9).
- Plateaus earliest and hardest: run 15→20 only +0.3 laps. This is a balancing concern.
- The defensive skills + shop items create a massive ramp that compresses into runs 2-8.
- **vs old numbers:** Run 1 improved from 6.5 → 7.9 (+1.4), run 10 from 18.3 → 28.3 (+10.0), run 20 from 23.5 → 29.6 (+6.1).

---

## 4. Progression Curve Shape

### Phase 1: Hook (Runs 1-3)
- Shadowblade: +11.3 laps
- Spellweaver: +7.5 laps
- Paladin: +11.5 laps

**This is the most addicting part.** The first few runs show explosive, visible improvement. With corrected gold:
- Shadowblade: lap 13.6 → 24.9 in 3 runs
- Spellweaver: lap 11.4 → 18.9 in 3 runs
- Paladin: lap 7.9 → 19.4 in 3 runs (**biggest "wow" factor** — 2.5x improvement)

The combination of first gear purchases in shop, first essence upgrades (25% cost tier — cheapest), and first soulbound item locked in creates compounding gains.

### Phase 2: Core Loop (Runs 3-10)
- Shadowblade: +9.2 more laps
- Spellweaver: +8.2 more laps
- Paladin: +8.9 more laps

**Still highly engaging.** Roughly 1 lap gained per run on average. Players feel their builds coming together. Boss 1 becomes trivial by run 5 for all classes, creating a sense of mastery.

### Phase 3: Diminishing Returns (Runs 10-20)
- Shadowblade: +1.9 more laps
- Spellweaver: +2.8 more laps
- Paladin: +1.3 more laps

**Growth slows sharply.** By run 20, all classes hit a "soft cap" where gear/stat costs outpace essence rewards. Paladin plateaus hardest (+0.3 laps from run 15→20). Without additional systems (smithing, treasure, black market), progression feels less impactful here — this is where players may churn.

**Balancing concern:** The curve is too steep early, too flat late. Consider:
- Slowing early growth (higher early essence costs, slower shop scaling)
- Extending late growth (additional progression systems, harder scaling enemies)

---

## 5. What Drives Progression?

### Shop is the dominant factor
Comparison of stats-only vs full progression (Shadowblade):

| Metric | Stats-only (40 runs) | With shop (20 runs, corrected gold) |
|---|---:|---:|
| Run 1 avg lap | 8.6 | 13.6 |
| Final avg lap | 13.8 | 36.0 |
| Total gain | +5.2 | +22.4 |

The shop provides:
- Immediate gear upgrades each run (star-ups and new items)
- Stat training between battles (+20 HP / +3 ATK / +2 DEF per purchase)
- Potions for survivability
- Legendary odds scaling with lap (min(10, lap)% per item)

**Note:** The stats-only baseline (8.6) doesn't include shop gold, so the comparison isn't apples-to-apples. The corrected gold gives ~29% more gold, making shop purchases more impactful.

### Essence stat upgrades
Provide steady baseline growth. By run 20:
- Average ~17-24 levels across HP/ATK/DEF
- Starting stats boosted by roughly +150-200 HP, +25-30 ATK, +15-20 DEF
- Most impactful in early runs due to 25% cost tier

### Boss clear rates as engagement markers (corrected)
- **Run 1:** 42-62% clear first boss (lap 7) — Shadowblade/Spellweaver are fair, Paladin is challenging
- **Run 2-3:** Jumps to 82-95% — players feel progression strongly
- **Run 5+:** 99-100% — early game becomes trivial

**Balancing concern:** Boss 1 clear on run 1 may be too high for Shadowblade/Spellweaver (61-62%). Consider if lap-7 boss should be harder to create more tension.

---

## 6. Balancing Recommendations

### For addictiveness (stated goal: real challenge + noticeable progression in first several hours)

1. **Early progression is well-tuned.** Runs 1-3 show massive improvement. This hooks players.

2. **Runs 5-10 are the sweet spot.** Players reliably reach laps 15-25 with visible power growth each run. Engagement should peak here.

3. **Post-run-15 needs support.** Growth slows; consider:
   - Adding smithing, treasure, or black market to provide additional progression curves
   - Adding a second major checkpoint boss around lap 15-20 for mid-game engagement
   - Tuning essence rewards at later laps to keep progression meaningful

4. **Paladin no longer needs a significant buff (corrected gold).** With actual gold formula:
   - Run 20: 29.6 avg vs 29.9 (Spellweaver) and 36.0 (Shadowblade)
   - Paladin nearly ties Spellweaver by run 20
   - Still weakest first-run (7.7 avg no-shop) but explosive growth runs 1-8 creates strong "I'm getting stronger!" feedback
   - **Remaining concern:** Paladin plateaus hardest (run 15→20: +0.3 laps). Consider late-game buffs or ensuring Smithing/Treasure systems benefit Paladin's shield-focused playstyle.

5. **Class diversity is good.** Spellweaver feels powerful early, Shadowblade scales best long-term, Paladin is the grindy survivor. Players have reasons to try different classes.

6. **First boss at lap 7 is a good checkpoint.** 40-50% clear on run 1 feels right. By run 3 it becomes routine, reinforcing progression.

---

## 7. Gold Reward Formula — Verified from Code

### Actual game code (RunRules.cs lines 458-466):

**Regular battle:**
```csharp
int gold = WorldRules.NightGold(run, ScaledGold(rng.Next(15, 31), run.lap));
```

**Boss fight (line 375):**
```csharp
int gold = WorldRules.NightGold(run, ScaledGold(100, run.lap));
```

**Ambush (ChanceEvents.cs line 165):**
```csharp
int gold = WorldRules.NightGold(run, ScaledGold(rng.Next(15, 31), run.lap) * 2);
```

Where:
- `ScaledGold(amount, lap) = amount * (1 + 0.1 * (lap - 1))` — 10% more per lap
- `NightGold(run, amount)` — adds 20% bonus during night laps (5-7, 12-14, etc.)
- `rng.Next(15, 31)` = uniform 15 to 30 (exclusive max)
- Gold is **per battle**, not per enemy

### Simulated vs actual gold comparison

**FIXED 2026-12-30:** balance_sim.py now uses per-battle gold matching game code:
```python
# Regular battle
base_gold = rng.randint(15, 30)  # uniform 15-30
# Boss fight
base_gold = 100
# Ambush
base_gold = rng.randint(15, 30) * 2
# Apply lap scaling and night bonus
gold = WorldRules.NightGold(run, ScaledGold(base_gold, lap))
```

**Old buggy behavior (for reference):**
The old sim used `scaled(K["gold"] * n, lap)` where `n` was enemy count. With default `K["gold"]=8` and average 2 enemies per battle:

| Lap | Old sim gold/battle | Actual avg gold/battle | Old Error |
|---:|---:|---:|---:|
| 1 | 16 | 22.5 | **-29%** |
| 5 | 22.4 | 31.5 | **-29%** |
| 7 | 25.6 | 36 | **-29%** |
| 10 | 30.4 | 42.75 | **-29%** |
| 15 | 38.4 | 54 | **-29%** |
| 20 | 46.4 | 65.25 | **-29%** |

**Impact of the fix:** All progression numbers in this document now reflect corrected gold. Paladin benefited most (+6.1 laps at run 20), followed by Shadowblade (+4 laps), then Spellweaver (+2.4 laps).

### Enemy count per battle (Combat.cs lines 126-139):

| Lap range | Enemy count |
|---|---|
| 1-3 | 1-2 (uniform) |
| 4-6 | 1-2 normally, 35% chance of 3 |
| 7+ | At least 2, with 35% chance of 3 from lap 4 onward |

Average: ~1.5 enemies early, ~2.35 enemies late.

---

## 8. Class Battle Effects — Verified from Code

### Spellweaver (SpellweaverBattle.cs)

**Arcane Stacks system:**
- Built up each attack (1-2 per hit depending on Arcane Mastery)
- Max stacks: 12-15 depending on skill rank
- Arcane Resonance: raises max HP by up to 15% with stacks (battle-only)
- Arcane Shield: auto-shield at stack threshold
- Mana Surge: spent stacks boost crit chance for next attack

**Spell procs (per attack):**
- Fireball: single-target fire damage, procs on attack
- Chain Lightning: AoE lightning, procs on attack
- Both spells can crit with SkillCrit gear
- Mana Siphon: heals on successful proc
- Overcharge: chance to double spell damage, higher with more stacks

**Key insight:** Spellweaver's power comes from stacking + spell procs. Strong early because Chain Lightning handles multi-enemy fights well. Arcane Resonance provides survivability scaling.

### Paladin (PaladinBattle.cs)

**Sacred Shield:** Auto-shield at battle start

**Consecration:** Round-start AoE damage to all enemies (splits damage based on enemy count; uses both ATK and DEF as damage sources)

**Radiant Ward:** Converts healing into shield

**Lay on Hands:** One-time emergency heal when HP drops below threshold (50-60%)

**Retribution:** When shield absorbs damage, retaliates against attacker

**Avatar of Light:** When shield breaks, heals + re-shields (limited uses per battle)

**Key insight:** Paladin is extremely shield-dependent. Without shield, Consecration doesn't trigger and Retribution/Avatar are useless. This explains the weak early performance — shield requires skill investment and gear to be reliable. Once shield is stable, Paladin becomes a damage sponge.

### Shadowblade

Uses standard Combat.cs mechanics with dodge/counter/bleed/poison skills. No special battle partial class needed — all effects flow through the standard combat loop.

---

## 9. Code Issues Found

- **balance_sim.py gold formula bug:** ✅ **FIXED** — was using per-enemy gold (`K["gold"] * n`) instead of per-battle gold (`rng.Next(15, 31)`). Now matches game code.

- **Shop.cs legendary odds:** `min(10, lap)%` per item (lap 1: 1%, lap 10: 10%), not the table recorded in items.md (0.5% / 2% / 3.5%). This means ~3-5 legendary offers in laps 1-20, but target was ~1.

- **Shop.MatchingWornUpgrade:** Returns the worn id in every branch, so soulbound items get Star Up offers, and 3-star items get offers that add nothing.

- **Combat.cs:** `Battle.night` is not assigned in any shared file.

- **Treasure spaces not modeled:** RunRules.cs line 484-488 gives `ScaledGold(40, lap)` gold for treasure spaces. Sim uses a simplified chance event set that doesn't include treasure.

---

## 8. Known Simplifications / Gaps

The following are NOT modeled and may affect accuracy:

| Gap | Impact |
|---|---|
| Gold reward | ✅ Verified and fixed — matches game code. |
| Spellweaver battle effects | Partially modeled from skill text; may differ from actual implementation. |
| Paladin battle effects | Partially modeled from skill text; may differ from actual implementation. |
| Smithing | Not modeled — would add progression curve post-run 15. |
| Treasure corner | Not modeled — would add gold/gear rewards. |
| Black market | Not modeled — would add alternative progression path. |
| Bounty system | Not modeled — would add essence/gold rewards. |
| Full chance event table | Simplified subset used; live code has more events. |
| Player decision-making | Bot buys every upgrade it can afford; real players may optimize differently. |

**Remaining gaps to address for higher accuracy:**
1. Class-specific battle effects (verify Spellweaver/Paladin partial classes against actual sim behavior)
2. Treasure spaces, smithing, bounty, black market — these would extend progression past run 20
3. Legendary item rarity tuning (Shop.cs uses min(10, lap)% vs intended 0.5/2/3.5% table)
