# Simulation Guide — Stage 2 Balance & Scaling

This guide covers the Python balance simulators in `simulations/` and the finalized Stage 2 rules approved on 2026-12-29. It is the source of truth for how the scripts model Stage 2; the implementation prompt at `Assets/Scripts/Design/third-wave-stages/prompts/prompt-stage-2-implementation.md` is the source of truth for the Unity changes.

The simulators are approximations of the Unity RogueBoard code. They are meant for comparing balance curves (especially **current** vs **`--stage2`**), not for exact frame-for-frame replay.

---

## 1. Files

| File | Purpose |
|---|---|
| `simulations/first_run_sim.py` | Single-run simulation for a fresh hero (no meta upgrades, no gear). Also houses shared Stage-2 constants, scaling formulas, essence helpers, enemy roster, classes, skills, and combat. |
| `simulations/progression_sim.py` | Multi-run progression simulation: earns essence, spends it on permanent HP/ATK/DEF upgrades, and reruns with upgraded starting stats. Imports combat and helpers from `first_run_sim.py`. |
| `simulations/blade_charmer_sim.py` | Blade Charmer-specific combat simulation (orbiting blades, alternating cadence). |
| `simulations/duelist_sim.py` | Duelist-specific combat simulation (focus, parry/riposte, multi-hit chains). |
| `simulations/summoner_sim.py` | Summoner-specific combat simulation (autonomous summons, summon rotation). |
| `simulations/SIMULATION_GUIDE.md` | This guide. |

Both scripts are standalone Python 3 programs with no third-party dependencies.

---

## 2. Quick Start

Run from the repository root:

```bash
# Current live rules (default)
python3 simulations/first_run_sim.py --runs 1000 --class all
python3 simulations/progression_sim.py --class shadowblade --sims 30 --target-lap 14 --max-runs 50

# Finalized Stage-2 rules
python3 simulations/first_run_sim.py --runs 1000 --class all --stage2
python3 simulations/progression_sim.py --class shadowblade --sims 30 --target-lap 14 --max-runs 50 --stage2

# Test all 6 classes
python3 simulations/test_class_balance.py --single
python3 simulations/test_class_balance.py --multi --balance

# Single verbose progression run
python3 simulations/progression_sim.py --class shadowblade --single --max-runs 30 --stage2

# Compare spending strategies under Stage 2
python3 simulations/progression_sim.py --class spellweaver --strategy offense --sims 20 --stage2
python3 simulations/progression_sim.py --class shadowblade --strategy defense --sims 20 --stage2
```

### Common flags

`first_run_sim.py`:
- `--runs N` — runs per class (default `1000`).
- `--seed N` — base seed (default `42`).
- `--class {shadowblade,spellweaver,paladin,blade_charmer,duelist,summoner,all}` — class filter (default `all`). Now supports all 6 playable classes.
- `--stage2` — use finalized Stage-2 scaling and rewards.

`progression_sim.py`:
- `--class {shadowblade,spellweaver,paladin}` — class to simulate (default `shadowblade`).
- `--sims N` — number of parallel progression seeds (default `30`).
- `--max-runs N` — max runs per progression (default `50`).
- `--target-lap N` — stop once the rolling average lap reaches this value (default `14`).
- `--window N` — rolling average window (default `5`).
- `--strategy {greedy,offense,defense}` — essence spending strategy (default `greedy`).
- `--starting-essence N` — initial essence for testing (default `0`).
- `--seed N` — base seed (default `42`).
- `--single` — print every run instead of aggregate output.
- `--stage2` — use finalized Stage-2 scaling, essence costs, stat boosts, and rewards.

Without `--stage2`, both scripts use the current live rules: flat starting stats, flat upgrade costs/boosts, flat essence rewards, and current enemy scaling.

---

## 3. Finalized Stage-2 Rules Modeled

All new Stage-2 arithmetic uses **half-up rounding** ("Law of Perfect 5's"): `round_half_up(value) = floor(value + 0.5)`. This is `MidpointRounding.AwayFromZero` in C#.

### 3.1 Enemy scaling (2.1)

Cutoff is fixed at **lap 15**. Laps 1–14 use the early curves. Lap 15 is the first eased lap, anchored from lap 14 so there is **no stat drop**. Growth from lap 14 to lap 15 already uses the late multiplier.

| Stat | Laps 1–14 | Laps 15+ |
|---|---|---|
| HP multiplier | `1.28^(lap - 1)` | `1.28^13 × 1.14^(lap - 14)` |
| ATK multiplier | `1.20^(lap - 1)` | `1.20^13 × 1.10^(lap - 14)` |
| DEF gain | `floor(defensePerLap × (lap - 1))` | `floor(defensePerLap × (13 + 0.7 × (lap - 14)))` |

Enemy HP/ATK continue to use `.NET Math.Round` (banker's rounding) and defense truncation, matching `Combat.cs`. The Stage-2 half-up rule applies to essence costs/rewards/stat boosts, not to enemy HP/ATK rounding.

Verification values (`stage2_hp_scale`, `stage2_attack_scale`, `stage2_defense_delta(1.5, lap)`):

| Lap | HP scale | ATK scale | DEF gain (defPerLap 1.5) |
|---:|---:|---:|---:|
| 1 | 1.0000 | 1.0000 | 0.0 |
| 5 | 2.6844 | 2.0736 | 6.0 |
| 9 | 7.2058 | 4.2998 | 12.0 |
| 14 | 24.7588 | 10.6993 | 19.5 |
| 15 | 28.2250 | 11.7693 | 20.55 |
| 16 | 32.1765 | 12.9462 | 21.6 |
| 20 | 54.3449 | 18.9545 | 25.8 |
| 30 | 201.4685 | 49.1631 | 36.3 |
| 50 | 2768.8808 | 330.7447 | 57.3 |

**Boss behavior:** keep the simulated/existing behavior. The boss is the **Brute** template scaled with the normal Stage-2 enemy curves, then:
- HP `× (2.0 + rng.NextDouble())` (2–3×; simulation uses `rng.random()`),
- ATK `× 1.2`,
- boss immunity remains 2.

Boss minions use normal Stage-2 scaling. The separate `1.18^(lap-1)` / `1.09^(lap-1)` boss curves from the early analysis are **not** modeled.

### 3.2 Essence stat boosts (2.2)

Stat boost brackets are **1–5 / 6–10 / 11–20 / 21–35 / 36+**. Each purchased level contributes the tier value; the exact fractional total is summed and rounded **once** half-up at hero creation.

| Purchased levels | HP per level | ATK per level | DEF per level |
|---|---:|---:|---:|
| 1–5 | +8 | +1.5 | +0.8 |
| 6–10 | +10 | +2.0 | +1.0 |
| 11–20 | +12 | +2.5 | +1.2 |
| 21–35 | +15 | +3.0 | +1.5 |
| 36+ | +18 | +3.5 | +1.8 |

Starting stats: `120 + roundHalfUp(HP bonus)`, `18 + roundHalfUp(ATK bonus)`, `4 + roundHalfUp(DEF bonus)`.

| Level | HP bonus | ATK bonus | DEF bonus |
|---:|---:|---:|---:|
| 0 | 0 | 0 | 0 |
| 5 | 40 | 8 | 4 |
| 6 | 50 | 10 | 5 |
| 10 | 90 | 18 | 9 |
| 11 | 102 | 20 | 10 |
| 20 | 210 | 43 | 21 |
| 21 | 225 | 46 | 23 |
| 35 | 435 | 88 | 44 |
| 36 | 453 | 91 | 45 |
| 50 | 705 | 140 | 71 |

Examples: ATK level 11 = `5×1.5 + 5×2 + 1×2.5 = 20.0`; DEF level 1 = `0.8 → 1`; DEF level 3 = `2.4 → 2`.

### 3.3 Essence upgrade costs (2.3)

`UpgradeCost(level)` uses the current 0-based level, with the analysis-helper convention: current levels **0–5** = 25%, **6–10** = 50%, **11–20** = 75%, **21–35** = 90%, **36+** = 100%. Base cost is `5 × (level + 1)` and the result rounds half-up.

This means the first six purchases (current levels 0, 1, 2, 3, 4, 5) cost 25%.

| Current level | Base cost | Multiplier | Cost |
|---:|---:|---:|---:|
| 0 | 5 | 25% | 1 |
| 1 | 10 | 25% | 3 |
| 5 | 30 | 25% | 8 |
| 6 | 35 | 50% | 18 |
| 10 | 55 | 50% | 28 |
| 11 | 60 | 75% | 45 |
| 20 | 105 | 75% | 79 |
| 21 | 110 | 90% | 99 |
| 35 | 180 | 90% | 162 |
| 36 | 185 | 100% | 185 |
| 50 | 255 | 100% | 255 |

### 3.4 Lap completion essence rewards (2.4)

Lap reward depends on the **completed lap** and is separate from kill/event/boss essence scaling. Base is 2 essence plus a tiered bonus.

| Completed lap | Bonus | Total |
|---|---:|---:|
| 1–5 | 0 | 2 |
| 6–10 | 1 | 3 |
| 11–20 | 2 | 4 |
| 21–35 | 3 | 5 |
| 36–50 | 5 | 7 |
| 51–75 | 8 | 10 |
| 76–100 | 12 | 14 |
| 101–150 | 18 | 20 |
| 151–200 | 25 | 27 |
| 201–300 | 35 | 37 |
| 301–450 | 50 | 52 |
| 451–600 | 70 | 72 |
| 601+ (through 777) | 100 | 102 |

### 3.5 Lap-scaled kill/event/boss essence

Non-lap essence rewards use cost-tier-style multipliers applied to the base reward and rounded half-up:

| Lap | Multiplier |
|---:|---:|
| 1–5 | 1.00 |
| 6–10 | 1.25 |
| 11–20 | 1.50 |
| 21–35 | 1.75 |
| 36–50 | 1.90 |
| 51+ | 2.00 |

Base rewards and resulting examples:

| Source | Base | 1–5 | 6–10 | 11–20 | 21–35 | 36–50 | 51+ |
|---|---:|---:|---:|---:|---:|---:|---:|
| Battle kill / ambush / bounty | 1 | 1 | 1 | 2 | 2 | 2 | 2 |
| Essence cache | 3 | 3 | 4 | 5 | 5 | 6 | 6 |
| Boss victory | 5 | 5 | 6 | 8 | 9 | 10 | 10 |

The simulators implement battle, ambush, cache, and boss essence scaling. Bounty is defined as a constant (`ESSENCE_BOUNTY`) but the current chance-event model does not include bounties.

### 3.6 Potion pricing (2.5)

Potion cost is dynamic based on current run gold:

```text
cost = min(300, max(10, floor(gold × 0.08)))
```

| Gold | Potion cost |
|---:|---:|
| 20 | 10 |
| 50 | 10 |
| 100 | 10 |
| 300 | 24 |
| 500 | 40 |
| 3750 | 300 |
| 5167 | 300 |

`first_run_sim.potion_cost(gold)` implements this helper. **Potion purchasing is not part of the run-outcome simulations** because the simulators do not model shop spending or healing potions; the helper exists for rule parity and future shop/economy work.

---

## 4. Run Flow and Reward Timing

Both simulators now follow the live lap-crossing order:

1. Roll dice and move.
2. On crossing `Start` (position ≥ 40):
   - use the **completed lap** (`run.lap` before increment) for lap scaling;
   - if `completedLap % 7 == 0`, generate and fight the boss **first**;
   - if the hero dies in the boss fight, stop immediately — no lap reward and no stat boost;
   - if the hero survives, award `lap_essence_reward(completedLap)`;
   - apply the random lap boost (`+25 HP`, `+4 ATK`, or `+2 DEF`);
   - advance to `run.lap + 1` and generate the new lap's board.
3. Process the space landed on.

Boss rewards use the completed lap for scaling. Battle/ambush/cache rewards use the current lap (`run.lap`). Do not replicate the old simulation off-by-one that incremented `run.lap` before awarding the lap reward.

---

## 5. Current vs Stage 2 (`--stage2`)

| Aspect | Current (default) | Stage 2 (`--stage2`) |
|---|---|---|
| Enemy HP scaling | `1.36^(lap-1)` | `1.28^(lap-1)` through lap 14; then `1.28^13 × 1.14^(lap-14)` |
| Enemy ATK scaling | `1.31^(lap-1)` through lap 5; then late `1.17` | `1.20^(lap-1)` through lap 14; then `1.20^13 × 1.10^(lap-14)` |
| Enemy DEF | `defensePerLap × (lap-1)` | linear through lap 14; `0.7×` slope from lap 14→15 onward |
| Boss | Brute scaling ×2–3 HP ×1.2 ATK | Same shape with Stage-2 Brute scaling ×2–3 HP ×1.2 ATK |
| Lap essence | `+5` flat | Tiered table (2 → 102) |
| Kill/cache/boss essence | Flat base (`1` / `3` / `5`) | Lap multiplier (×1.00 → ×2.00) |
| Upgrade cost | `5 × (level + 1)` | Tiered percentages of base, half-up |
| Stat boosts | `+10 HP`, `+2 ATK`, `+1 DEF` per level | Tiered values (HP/ATK/DEF), total rounded once half-up |
| Potion | Flat 30 gold (not simulated) | 8% of gold, min 10, max 300 (helper only) |

---

## 6. Simulator Scope and Known Simplifications

These are inherited approximations; keep them in mind when interpreting results.

- **No gear, relics, treasure rewards, or shop purchases.** Gold is tracked in places but not spent. Treasure rooms and shop tiles are no-ops in the run loops. Potion pricing is not consumed.
- **No elite/bounty or idol-curse modeling.** Chance events are a simplified subset (gold find, healer, essence cache, trap, training dummy, ambush), not the full live `ChanceEvents` table.
- **Simplified boss minions.** Boss stats match the Brute-scaled + 2–3× HP + 1.2× ATK behavior, and minion count is 0/1/2 at 55/35/10%, but minion selection uses the simulator's simplified enemy pool/random-enemy helper.
- **Enemy composition/count is simplified** relative to live `Combat.RandomEnemies` (spawn pool, night weighting, and count rules are approximations).
- **Starting skill only.** The simulator auto-picks a starting iconic skill; skill offers and level-up choices are not modeled as player decisions.
- **Lap boost** is applied immediately after surviving the boss (live code pauses for the boost picker); expected values match the three choices.
- **Combat formulas** implement the main mechanics (speed ordering, day/night, miss/crit, shield, dodge, multi-hit, pierce, regen, enrage, key class skills) but are a compact model of the full Unity combat code.
- **Rounding parity** uses Python's `round()` for enemy HP/ATK to approximate C# `Math.Round` (banker's rounding), while Stage-2 essence/boost math uses explicit `round_half_up`.
- **Progression spending** uses greedy/offense/defense strategies and does not model gear pulls or non-stat essence sinks.

### 6.1 New Classes (Added 2027-01-01)

The simulation now supports all 6 playable classes:

| Class | Key Mechanics | Simulation File |
|-------|---------------|------------------|
| Shadowblade | Dodge/counter, bleed/poison skills | Integrated in `first_run_sim.py` |
| Spellweaver | Arcane stacks, spell AoE procs | Integrated in `first_run_sim.py` |
| Paladin | Shield-based, Consecration AoE | Integrated in `first_run_sim.py` |
| Blade Charmer | Orbiting blades (0-4), alternating Dagger Hail/Greataxe cadence, Blade Command launches, Mirror Ward survival | `blade_charmer_sim.py` |
| Duelist | Focus resource (0-6), Parry/Riposte, Blade Dance/Flurry multi-hit chains, empty off-hand | `duelist_sim.py` |
| Summoner | No direct attacks, summon rotation (Wolf→Wisp→Heal→Stone→Avatar), max 3 active summons, autonomous summon actions | `summoner_sim.py` |

**Balance considerations:**
- Blade Charmer: High sustained DPS from orbiting blades, fragile HP pool
- Duelist: Focus-based burst potential, parry survivability, multi-hit pressure
- Summoner: Lowest direct damage, relies on summon uptime and positioning
- All classes should reach similar lap ranges in simulation to ensure balance

### 6.2 Tier 1 Gates System (Future)

The simulation is prepared for Tier 1 Gates implementation:
- Tier 2/3 skills will require their Tier 1 base skill to be maxed with all modifiers owned
- Gate validation prevents offering locked skills
- Currently placeholder implementation; full gates will be added in next update

### 6.3 Player Decision-Making (Future)

Currently simulators use bot behavior (auto-buy everything, auto-spend essence). Future updates will add:
- Player risk tolerance models (bounty acceptance, gamble events)
- Optimization levels (smart vs impulse shopping)
- Player profiles (risk-taking, hoarding, patience)
- Fatigue modeling (session length, decision degradation)

---

## 7. Expected Sanity Checks

After editing the simulators, run these quick checks:

```bash
python3 -m py_compile simulations/first_run_sim.py simulations/progression_sim.py

python3 - <<'PY'
import sys
sys.path.insert(0, "simulations")
import first_run_sim as f
import progression_sim as p

assert f.stage2_lap_essence(1) == 2
assert f.stage2_lap_essence(11) == 4
assert f.stage2_lap_essence(200) == 27
assert f.stage2_lap_essence(601) == 102
assert f.lap_essence_multiplier(51) == 2.0
assert f.scaled_essence_reward(5, 14) == 8
assert f.potion_cost(3750) == 300
assert p.stage2_upgrade_cost(0) == 1
assert p.stage2_upgrade_cost(5) == 8
assert p.stage2_upgrade_cost(6) == 18
assert p.stage2_upgrade_cost(20) == 79
m = p.MetaStats(health_level=36, attack_level=11, defense_level=35)
assert m.hp_bonus(True) == 453
assert m.atk_bonus(True) == 20
assert m.def_bonus(True) == 44
assert abs(f.stage2_hp_scale(14) * 1.14 - f.stage2_hp_scale(15)) < 1e-9
assert f.stage2_hp_scale(15) > f.stage2_hp_scale(14)
print("Stage-2 simulation helpers OK")
PY
```

Also compare smoke output:

```bash
python3 simulations/first_run_sim.py --runs 20 --class shadowblade --stage2
python3 simulations/progression_sim.py --class shadowblade --single --max-runs 3 --stage2
```

If you change Stage-2 constants, update all of: `first_run_sim.py` constants/helpers, `progression_sim.py` imported helpers/costs/boosts, the implementation prompt, and this guide.
