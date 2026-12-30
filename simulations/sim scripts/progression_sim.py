"""
Progression simulation for PathToHeaven RogueBoard.

Simulates a player's journey over multiple runs:
1. Start with 0 essence (or specified starting essence)
2. Run → earn essence → spend on upgrades → run again → repeat
3. Track stats, laps, essence over time

Usage:
    python3 progression_sim.py --class shadowblade --sims 50 --target-lap 14
    python3 progression_sim.py --class shadowblade --single --max-runs 30
    python3 progression_sim.py --class shadowblade --sims 30 --stage2

See SIMULATION_GUIDE.md for finalized Stage-2 rules, assumptions, and known simplifications.

Key design decisions:
- Spending strategy: greedy balanced (spend on cheapest stat first)
- Each run is independent (no carry-over gear or skills)
- Meta stats (from essence) directly apply to hero starting stats
"""

import random
import math
import argparse
import sys
import os
from dataclasses import dataclass, field
from typing import List, Dict, Tuple, Optional

# Import from first_run_sim
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from first_run_sim import (
    create_run, BASE_HP, BASE_ATK, BASE_DEF, BASE_SPEED, BOARD_SIZE,
    roll_dice, generate_board, generate_boss, random_enemies, fight,
    gain_xp, is_night, XP_PER_ENEMY, NIGHT_XP_MULT,
    ESSENCE_BATTLE, ESSENCE_CACHE, ESSENCE_AMBUSH, ESSENCE_BOSS,
    round_half_up, stage2_hp_scale, stage2_attack_scale, stage2_defense_delta,
    stage2_lap_essence, lap_essence_reward, lap_essence_multiplier,
    scaled_essence_reward, essence_reward,
)


# ============================================================
# ESSENCE UPGRADE SYSTEM (from RunRules.cs)
# ============================================================

def upgrade_cost(level: int) -> int:
    """Cost for next upgrade at given level. 5 * (level + 1)."""
    return 5 * (level + 1)


# ============================================================
# STAGE-2 ESSENCE UPGRADE SYSTEM (USER APPROVED)
# ============================================================

# Essence cost scaling (finalized: analysis-helper convention, current 0-based level):
# current level 0-5 -> 25%, 6-10 -> 50%, 11-20 -> 75%, 21-35 -> 90%, 36+ -> 100%.
# This means the first six purchases (current levels 0-5) cost 25%.
def _stage2_cost_multiplier(level: int) -> float:
    """Cost multiplier for the next upgrade at the given current (0-based) level."""
    if level <= 5:
        return 0.25
    elif level <= 10:
        return 0.50
    elif level <= 20:
        return 0.75
    elif level <= 35:
        return 0.90
    else:
        return 1.0


def stage2_upgrade_cost(level: int) -> int:
    """Stage-2 cost for next upgrade at current level (half-up rounding)."""
    base_cost = 5 * (level + 1)
    return round_half_up(base_cost * _stage2_cost_multiplier(level))


# Essence stat boost curve (finalized brackets: 1-5 / 6-10 / 11-20 / 21-35 / 36+):
# HP: +8 / +10 / +12 / +15 / +18
# ATK: +1.5 / +2 / +2.5 / +3 / +3.5
# DEF: +0.8 / +1 / +1.2 / +1.5 / +1.8
def _stage2_tier(level: int) -> int:
    """Tier for the next upgrade from current level (next_level 1-5, 6-10, 11-20, 21-35, 36+)."""
    next_level = level + 1
    if next_level <= 5:
        return 0
    elif next_level <= 10:
        return 1
    elif next_level <= 20:
        return 2
    elif next_level <= 35:
        return 3
    else:
        return 4


def stage2_hp_bonus(level: int) -> int:
    """Stage-2 HP boost for upgrade from current level."""
    tier = _stage2_tier(level)
    return [8, 10, 12, 15, 18][tier]


def stage2_atk_bonus(level: int) -> float:
    """Stage-2 ATK boost for upgrade from current level (exact fractional gain)."""
    tier = _stage2_tier(level)
    return [1.5, 2.0, 2.5, 3.0, 3.5][tier]


def stage2_def_bonus(level: int) -> float:
    """Stage-2 DEF boost for upgrade from current level (exact fractional gain)."""
    tier = _stage2_tier(level)
    return [0.8, 1.0, 1.2, 1.5, 1.8][tier]


@dataclass
class MetaStats:
    """Permanent account-level stats from essence upgrades."""
    essence: int = 0
    health_level: int = 0   # +10 HP per level
    attack_level: int = 0   # +2 ATK per level
    defense_level: int = 0  # +1 DEF per level

    def _calc_hp_bonus(self, stage2: bool) -> int:
        if stage2:
            # Sum exact per-purchase gains, round the total once (half-up).
            return round_half_up(sum(stage2_hp_bonus(i) for i in range(self.health_level)))
        return self.health_level * 10

    def _calc_atk_bonus(self, stage2: bool) -> int:
        if stage2:
            return round_half_up(sum(stage2_atk_bonus(i) for i in range(self.attack_level)))
        return self.attack_level * 2

    def _calc_def_bonus(self, stage2: bool) -> int:
        if stage2:
            return round_half_up(sum(stage2_def_bonus(i) for i in range(self.defense_level)))
        return self.defense_level * 1

    def hp_bonus(self, stage2: bool = False) -> int:
        return self._calc_hp_bonus(stage2)

    def atk_bonus(self, stage2: bool = False) -> int:
        return self._calc_atk_bonus(stage2)

    def def_bonus(self, stage2: bool = False) -> int:
        return self._calc_def_bonus(stage2)

    def copy(self) -> 'MetaStats':
        return MetaStats(
            essence=self.essence,
            health_level=self.health_level,
            attack_level=self.attack_level,
            defense_level=self.defense_level
        )

    def __str__(self):
        return f"Essence={self.essence} HP+{self.hp_bonus()} ATK+{self.atk_bonus():.1f} DEF+{self.def_bonus():.1f}"


# ============================================================
# SPENDING STRATEGIES
# ============================================================

def spend_greedy_balanced(meta: MetaStats, rng: random.Random, stage2: bool = False) -> int:
    """
    Spend essence on cheapest stat first. Break ties by priority: ATK > HP > DEF.
    Returns essence spent.
    """
    cost_fn = stage2_upgrade_cost if stage2 else upgrade_cost
    spent = 0

    while True:
        hp_cost = cost_fn(meta.health_level)
        atk_cost = cost_fn(meta.attack_level)
        def_cost = cost_fn(meta.defense_level)

        min_cost = min(hp_cost, atk_cost, def_cost)
        if meta.essence < min_cost:
            break

        # Pick cheapest stat (priority: ATK > HP > DEF for ties)
        if atk_cost == min_cost and meta.essence >= atk_cost:
            meta.essence -= atk_cost
            meta.attack_level += 1
        elif hp_cost == min_cost and meta.essence >= hp_cost:
            meta.essence -= hp_cost
            meta.health_level += 1
        elif def_cost == min_cost and meta.essence >= def_cost:
            meta.essence -= def_cost
            meta.defense_level += 1
        else:
            break

        spent += min_cost

    return spent


def spend_offense_first(meta: MetaStats, rng: random.Random, stage2: bool = False) -> int:
    """Prioritize ATK, then HP, then DEF."""
    cost_fn = stage2_upgrade_cost if stage2 else upgrade_cost
    spent = 0

    while True:
        atk_cost = cost_fn(meta.attack_level)
        if meta.essence >= atk_cost:
            meta.essence -= atk_cost
            meta.attack_level += 1
            spent += atk_cost
            continue

        hp_cost = cost_fn(meta.health_level)
        if meta.essence >= hp_cost:
            meta.essence -= hp_cost
            meta.health_level += 1
            spent += hp_cost
            continue

        def_cost = cost_fn(meta.defense_level)
        if meta.essence >= def_cost:
            meta.essence -= def_cost
            meta.defense_level += 1
            spent += def_cost
            continue

        break

    return spent


def spend_defense_first(meta: MetaStats, rng: random.Random, stage2: bool = False) -> int:
    """Prioritize HP, then DEF, then ATK."""
    cost_fn = stage2_upgrade_cost if stage2 else upgrade_cost
    spent = 0

    while True:
        hp_cost = cost_fn(meta.health_level)
        if meta.essence >= hp_cost:
            meta.essence -= hp_cost
            meta.health_level += 1
            spent += hp_cost
            continue

        def_cost = cost_fn(meta.defense_level)
        if meta.essence >= def_cost:
            meta.essence -= def_cost
            meta.defense_level += 1
            spent += def_cost
            continue

        atk_cost = cost_fn(meta.attack_level)
        if meta.essence >= atk_cost:
            meta.essence -= atk_cost
            meta.attack_level += 1
            spent += atk_cost
            continue

        break

    return spent


SPEND_STRATEGIES = {
    "greedy": spend_greedy_balanced,
    "offense": spend_offense_first,
    "defense": spend_defense_first,
}


# ============================================================
# RUN SIMULATION WITH META STATS
# ============================================================

def simulate_run_with_meta(
    class_id: str,
    seed: int,
    meta: MetaStats,
    max_turns: int = 2000,
    stage2: bool = False
) -> Tuple[int, int, int, int]:
    """
    Simulate a single run with meta stats applied to hero.
    Returns (laps_reached, essence_earned, max_level, battles_won).
    """
    # Create base run
    run = create_run(class_id, seed, stage2)
    rng = random.Random(seed)

    # Apply meta stat bonuses to hero
    run.hero.max_hp = BASE_HP + meta.hp_bonus(stage2)
    run.hero.hp = run.hero.max_hp
    run.hero.atk = BASE_ATK + meta.atk_bonus(stage2)
    run.hero.def_ = BASE_DEF + meta.def_bonus(stage2)

    battles_won = 0
    essence_earned = 0
    max_lap = 1
    turns = 0

    while run.hero.is_alive() and turns < max_turns:
        board = generate_board(run.seed, run.lap)

        while run.hero.is_alive() and turns < max_turns:
            turns += 1
            roll = roll_dice(rng)
            old_pos = run.position
            run.position += roll

            # Check lap completion (passed Start)
            if old_pos < BOARD_SIZE and run.position >= BOARD_SIZE:
                completed_lap = run.lap
                run.position = run.position % BOARD_SIZE

                # Boss fight at the end of every 7th lap, before lap reward/boost.
                if completed_lap % 7 == 0:
                    boss_enemies = generate_boss(completed_lap, rng, run.stage2)
                    if fight(run, boss_enemies, rng):
                        battles_won += 1
                        essence_earned += essence_reward(
                            ESSENCE_BOSS, completed_lap, run.stage2
                        )
                    else:
                        break

                # Lap reward is only earned by getting past the boss.
                essence_earned += lap_essence_reward(completed_lap, run.stage2)

                # Stat boost: +25 HP / +4 ATK / +2 DEF
                boost_choice = rng.randint(0, 2)
                if boost_choice == 0:
                    run.hero.max_hp += 25
                    run.hero.hp = min(run.hero.hp + 25, run.hero.max_hp)
                elif boost_choice == 1:
                    run.hero.atk += 4
                else:
                    run.hero.def_ += 2

                # FinishLap advances to the next lap and generates its board.
                run.lap += 1
                max_lap = max(max_lap, run.lap)
                board = generate_board(run.seed, run.lap)

            space = board[run.position]
            if space == "Battle":
                enemies = random_enemies(run.lap, rng, run.stage2)
                if fight(run, enemies, rng):
                    battles_won += 1
                    essence_earned += essence_reward(
                        ESSENCE_BATTLE, run.lap, run.stage2
                    )
                    xp_gained = XP_PER_ENEMY * len(enemies)
                    if is_night(run.lap):
                        xp_gained = int(xp_gained * NIGHT_XP_MULT)
                    gain_xp(run, xp_gained, rng, [])
                else:
                    break

            elif space == "Boost":
                boost = rng.randint(0, 2)
                if boost == 0:
                    run.hero.max_hp += 15
                    run.hero.hp = min(run.hero.hp + 15, run.hero.max_hp)
                elif boost == 1:
                    run.hero.atk += 3
                else:
                    run.hero.def_ += 1

            elif space == "Chance":
                roll_chance = rng.random()
                if roll_chance < 0.25:
                    run.gold += rng.randint(20, 50)
                elif roll_chance < 0.45:
                    heal = int(run.hero.max_hp * rng.uniform(0.10, 0.25))
                    run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
                elif roll_chance < 0.60:
                    essence_earned += essence_reward(
                        ESSENCE_CACHE, run.lap, run.stage2
                    )
                elif roll_chance < 0.70:
                    dmg = int(run.hero.max_hp * rng.uniform(0.05, 0.15))
                    run.hero.hp = max(1, run.hero.hp - dmg)
                elif roll_chance < 0.80:
                    gain_xp(run, 15 + 5 * run.lap, rng, [])
                elif roll_chance < 0.90:
                    enemies = random_enemies(run.lap, rng, run.stage2)
                    if fight(run, enemies, rng, ambush=True):
                        battles_won += 1
                        essence_earned += essence_reward(
                            ESSENCE_AMBUSH, run.lap, run.stage2
                        )
                        gain_xp(run, XP_PER_ENEMY * len(enemies), rng, [])
                    else:
                        break

            elif space == "Rest":
                heal = int(run.hero.max_hp * 0.3)
                run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)

    return max_lap, essence_earned, run.hero.level, battles_won


# ============================================================
# PROGRESSION SIMULATION
# ============================================================

@dataclass
class RunResult:
    run_num: int
    lap_reached: int
    essence_earned: int
    battles_won: int
    level_reached: int
    meta_before: MetaStats
    meta_after: MetaStats
    spent: int


@dataclass
class ProgressionResult:
    """Full progression over multiple runs."""
    runs: List[RunResult] = field(default_factory=list)
    total_runs: int = 0
    total_essence_earned: int = 0
    total_essence_spent: int = 0
    best_lap: int = 0
    avg_lap_last_n: float = 0.0
    stage2: bool = False

    def add_run(self, result: RunResult):
        self.runs.append(result)
        self.total_runs += 1
        self.total_essence_earned += result.essence_earned
        self.total_essence_spent += result.spent
        self.best_lap = max(self.best_lap, result.lap_reached)


def simulate_progression(
    class_id: str,
    base_seed: int,
    max_runs: int,
    target_lap: int,
    spend_strategy: str,
    starting_essence: int = 0,
    avg_window: int = 5,
    stage2: bool = False
) -> ProgressionResult:
    """
    Simulate progression over multiple runs.
    Returns when target_lap is reached (on average over avg_window runs) or max_runs exceeded.
    """
    spend_func = SPEND_STRATEGIES[spend_strategy]
    meta = MetaStats(essence=starting_essence)
    result = ProgressionResult(stage2=stage2)
    rng = random.Random(base_seed)

    for run_num in range(1, max_runs + 1):
        meta_before = meta.copy()

        # Run simulation with current meta stats
        seed = base_seed + run_num * 7919
        lap, essence, level, battles = simulate_run_with_meta(class_id, seed, meta, stage2=stage2)

        # Apply essence earned
        meta.essence += essence

        # Spend essence on upgrades
        spent = spend_func(meta, rng, stage2)

        meta_after = meta.copy()

        run_result = RunResult(
            run_num=run_num,
            lap_reached=lap,
            essence_earned=essence,
            battles_won=battles,
            level_reached=level,
            meta_before=meta_before,
            meta_after=meta_after,
            spent=spent
        )
        result.add_run(run_result)

        # Check termination: average lap over last N runs >= target_lap
        if len(result.runs) >= avg_window:
            recent_laps = [r.lap_reached for r in result.runs[-avg_window:]]
            avg = sum(recent_laps) / len(recent_laps)
            result.avg_lap_last_n = avg
            if avg >= target_lap:
                break

    return result


# ============================================================
# PARALLEL SIMULATIONS
# ============================================================

def run_parallel_simulations(
    class_id: str,
    num_sims: int,
    base_seed: int,
    max_runs: int,
    target_lap: int,
    spend_strategy: str,
    starting_essence: int = 0,
    avg_window: int = 5,
    stage2: bool = False
) -> List[ProgressionResult]:
    """Run multiple progression simulations with different seeds."""
    results = []
    for i in range(num_sims):
        seed = base_seed + i * 10000
        prog = simulate_progression(
            class_id, seed, max_runs, target_lap, spend_strategy, starting_essence, avg_window, stage2
        )
        results.append(prog)
    return results


def aggregate_parallel(results: List[ProgressionResult]) -> Dict:
    """Aggregate results from multiple progression simulations."""
    if not results:
        return {}

    max_runs_tracked = max(len(r.runs) for r in results)

    # Per-run statistics
    run_stats = []
    for run_num in range(1, max_runs_tracked + 1):
        laps_at_run = [r.runs[run_num - 1].lap_reached for r in results if len(r.runs) >= run_num]
        if not laps_at_run:
            break

        essence_at_run = [r.runs[run_num - 1].essence_earned for r in results if len(r.runs) >= run_num]
        total_essence_at_run = [
            sum(r2.essence_earned for r2 in r.runs[:run_num])
            for r in results if len(r.runs) >= run_num
        ]

        health_levels = [r.runs[run_num - 1].meta_after.health_level for r in results if len(r.runs) >= run_num]
        attack_levels = [r.runs[run_num - 1].meta_after.attack_level for r in results if len(r.runs) >= run_num]
        defense_levels = [r.runs[run_num - 1].meta_after.defense_level for r in results if len(r.runs) >= run_num]

        run_stats.append({
            "run": run_num,
            "avg_lap": sum(laps_at_run) / len(laps_at_run),
            "median_lap": sorted(laps_at_run)[len(laps_at_run) // 2],
            "min_lap": min(laps_at_run),
            "max_lap": max(laps_at_run),
            "avg_essence_earned": sum(essence_at_run) / len(essence_at_run),
            "total_essence_avg": sum(total_essence_at_run) / len(total_essence_at_run),
            "avg_health_level": sum(health_levels) / len(health_levels),
            "avg_attack_level": sum(attack_levels) / len(attack_levels),
            "avg_defense_level": sum(defense_levels) / len(defense_levels),
            "simulations_active": len(laps_at_run)
        })

    # Overall stats
    total_runs_to_target = [len(r.runs) for r in results]
    best_laps = [r.best_lap for r in results]

    return {
        "num_simulations": len(results),
        "runs_to_target": {
            "avg": sum(total_runs_to_target) / len(total_runs_to_target),
            "median": sorted(total_runs_to_target)[len(total_runs_to_target) // 2],
            "min": min(total_runs_to_target),
            "max": max(total_runs_to_target),
        },
        "best_lap": {
            "avg": sum(best_laps) / len(best_laps),
            "max": max(best_laps),
        },
        "run_stats": run_stats
    }


# ============================================================
# DISPLAY
# ============================================================

def print_progression(result: ProgressionResult):
    """Print a single progression result."""
    print(f"\nProgression: {result.total_runs} runs, best lap {result.best_lap}")
    print(f"Total essence: earned {result.total_essence_earned}, spent {result.total_essence_spent}")
    m = result.runs[-1].meta_after
    print(f"Final stats: HP+{m.hp_bonus(result.stage2)}, "
          f"ATK+{m.atk_bonus(result.stage2)}, "
          f"DEF+{m.def_bonus(result.stage2)}")

    print(f"\n{'Run':>4} {'Lap':>5} {'Ess':>6} {'Spent':>7} {'HP+':>5} {'ATK+':>6} {'DEF+':>6}")
    print("-" * 45)
    for r in result.runs:
        m = r.meta_after
        print(f"{r.run_num:>4} {r.lap_reached:>5} {r.essence_earned:>6} {r.spent:>7} "
              f"{m.hp_bonus(result.stage2):>5} {m.atk_bonus(result.stage2):>6} {m.def_bonus(result.stage2):>6}")


def print_aggregate(agg: Dict, target_lap: int, spend_strategy: str):
    """Print aggregated results from parallel simulations."""
    print(f"\n{'=' * 80}")
    print(f"PROGRESSION SIMULATION RESULTS")
    print(f"{'=' * 80}")
    print(f"Simulations: {agg['num_simulations']}, Strategy: {spend_strategy}, Target lap: {target_lap}")
    print(f"\nRuns to reach target (avg lap >= {target_lap}):")
    rt = agg['runs_to_target']
    print(f"  Avg: {rt['avg']:.1f}, Median: {rt['median']}, Min: {rt['min']}, Max: {rt['max']}")
    print(f"\nBest lap reached (across all runs):")
    bl = agg['best_lap']
    print(f"  Avg: {bl['avg']:.1f}, Max: {bl['max']}")

    print(f"\n{'=' * 80}")
    print(f"PROGRESSION OVER TIME")
    print(f"{'=' * 80}")
    print(f"{'Run':>5} {'Avg Lap':>9} {'Med Lap':>9} {'Min':>6} {'Max':>6} {'Ess/run':>9} {'Tot Ess':>10} {'HP+':>6} {'ATK+':>7} {'DEF+':>7}")
    print("-" * 90)
    for rs in agg['run_stats']:
        print(f"{rs['run']:>5} {rs['avg_lap']:>9.2f} {rs['median_lap']:>9} "
              f"{rs['min_lap']:>6} {rs['max_lap']:>6} {rs['avg_essence_earned']:>9.1f} "
              f"{rs['total_essence_avg']:>10.1f} {rs['avg_health_level']:>6.1f} "
              f"{rs['avg_attack_level']:>7.1f} {rs['avg_defense_level']:>7.1f}")


# ============================================================
# MAIN
# ============================================================

def main():
    parser = argparse.ArgumentParser(description="Simulate player progression over multiple runs")
    parser.add_argument("--class", type=str, default="shadowblade", dest="cls",
                        choices=["shadowblade", "spellweaver", "paladin"],
                        help="Class to simulate")
    parser.add_argument("--target-lap", type=int, default=14,
                        help="Target average lap to reach")
    parser.add_argument("--max-runs", type=int, default=50,
                        help="Maximum runs per simulation")
    parser.add_argument("--sims", type=int, default=30,
                        help="Number of parallel simulations")
    parser.add_argument("--seed", type=int, default=42,
                        help="Base random seed")
    parser.add_argument("--strategy", type=str, default="greedy",
                        choices=["greedy", "offense", "defense"],
                        help="Essence spending strategy")
    parser.add_argument("--starting-essence", type=int, default=0,
                        help="Starting essence (for testing)")
    parser.add_argument("--window", type=int, default=5,
                        help="Window size for average lap check")
    parser.add_argument("--single", action="store_true",
                        help="Run single simulation (verbose)")
    parser.add_argument("--stage2", action="store_true",
                        help="Use finalized Stage-2 rules (continuous scaling from lap 15, tiered costs/boosts/rewards)")
    args = parser.parse_args()

    scaling = "Stage-2" if args.stage2 else "Current"
    if args.single:
        result = simulate_progression(
            args.cls, args.seed, args.max_runs, args.target_lap,
            args.strategy, args.starting_essence, args.window, args.stage2
        )
        print_progression(result)
    else:
        print(f"Running {args.sims} progression simulations ({args.cls}, target lap {args.target_lap}, strategy={args.strategy}, {scaling} scaling)...")
        results = run_parallel_simulations(
            args.cls, args.sims, args.seed, args.max_runs, args.target_lap,
            args.strategy, args.starting_essence, args.window, args.stage2
        )
        agg = aggregate_parallel(results)
        print_aggregate(agg, args.target_lap, args.strategy)


if __name__ == "__main__":
    main()
