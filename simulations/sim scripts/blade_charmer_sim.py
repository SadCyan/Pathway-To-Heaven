"""
Blade Charmer simulation for PathToHeaven RogueBoard.

Models the Blade Charmer's unique mechanics:
- Orbiting blades resource (0-4)
- Alternating Dagger Hail / Greataxe cadence
- Blade Command launches
- Mirror Ward survival mechanics
- Tier 1 gates and skill system

See BladeCharmer.md in Assets/Scripts/Design/ClassDesign/ for full design.
"""

import sys
import os
import random
import math
from dataclasses import dataclass, field
from typing import List, Dict, Optional, Tuple

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "."))
from first_run_sim import (
    Hero, Enemy, SkillState, RunState, BASE_HP, BASE_ATK, BASE_DEF, BASE_SPEED,
    generate_board, random_enemies, fight as base_fight,
    is_night, gain_xp, XP_PER_ENEMY, NIGHT_XP_MULT,
    ESSENCE_BATTLE, ESSENCE_CACHE, ESSENCE_AMBUSH, ESSENCE_BOSS,
    round_half_up, lap_essence_reward, essence_reward,
)


@dataclass
class BladeCharmerState:
    """Blade Charmer battle state."""
    orbiting_blades: int = 0
    cadence: str = "dagger"  # "dagger" or "greataxe"
    blade_command_count: int = 0  # For tracking Blade Command trigger
    mirror_ward_active: bool = False
    mirror_ward_available: bool = True
    blade_ward_active: bool = False
    
    def reset(self):
        """Reset battle-local state."""
        self.orbiting_blades = 0
        self.cadence = "dagger"
        self.blade_command_count = 0
        self.mirror_ward_active = False
        self.mirror_ward_available = True
        self.blade_ward_active = False


@dataclass
class BladeCharmerEnemy:
    """Enemy with Blade Charmer damage calculations."""
    enemy: Enemy
    damage_received: int = 0


def blade_charmer_dagger_hail(hero_atk: int, enemies: List[Enemy], rng: random.Random) -> List[Tuple[Enemy, int]]:
    """Dagger Hail: 3 daggers, 35% attack each."""
    damage_per_dagger = max(1, int(hero_atk * 0.35))
    results = []
    
    # First dagger hits primary target
    if enemies:
        target = enemies[0]
        results.append((target, damage_per_dagger))
    
    # Remaining daggers hit other enemies if possible
    for i in range(1, 3):
        if enemies:
            # Find enemy that hasn't been hit yet
            hit_targets = [e for e, _ in results]
            for enemy in enemies:
                if enemy not in hit_targets:
                    results.append((enemy, damage_per_dagger))
                    break
            else:
                # No other enemies, hit primary target again
                if enemies:
                    results.append((enemies[0], damage_per_dagger))
    
    return results


def blade_charmer_greataxe(hero_atk: int, enemies: List[Enemy], rng: random.Random) -> List[Tuple[Enemy, int]]:
    """Greataxe: 140% attack to primary target."""
    damage = max(1, int(hero_atk * 1.40))
    results = []
    
    if enemies:
        target = enemies[0]
        results.append((target, damage))
    
    return results


def blade_charmer_update_cadence(state: BladeCharmerState):
    """Advance blade cadence."""
    if state.cadence == "dagger":
        state.cadence = "greataxe"
    else:
        state.cadence = "dagger"


def blade_charmer_generate_orbiting_blades(
    run: RunState, 
    state: BladeCharmerState, 
    rng: random.Random
) -> int:
    """Generate orbiting blades from crits, Hail of Knives, etc."""
    blades_gained = 0
    
    # Arcane Edge crits conjure blade
    if rng.random() * 100 < 12:  # Max rank 3
        blades_gained += 1
    
    # Hail of Knives may conjure blade
    if rng.random() * 100 < 45:  # Max rank 3
        blades_gained += 1
    
    return blades_gained


def blade_charmer_blade_command(hero_atk: int, enemies: List[Enemy], state: BladeCharmerState, rng: random.Random) -> List[Tuple[Enemy, int]]:
    """Blade Command: launch all orbiting blades at primary target."""
    results = []
    damage_per_blade = max(1, int(hero_atk * 0.90))  # Max rank 3
    
    # Check if Blade Command triggers (every 1st attack at max rank)
    if state.blade_command_count == 0:
        # Launch all orbiting blades
        for enemy in enemies:
            if enemy.hp > 0:
                results.append((enemy, damage_per_blade))
        
        # Shatter all blades
        state.orbiting_blades = 0
        state.blade_command_count += 1
    else:
        state.blade_command_count += 1
    
    return results


def blade_charmer_mirror_ward(
    hero: Hero, 
    state: BladeCharmerState, 
    damage: int, 
    rng: random.Random
) -> int:
    """Mirror Ward: survive at 1 HP when would fall below, shatter blades for shield."""
    if not state.mirror_ward_available:
        return damage
    
    if state.orbiting_blades > 0 and hero.hp <= 1:
        # Shatter all blades
        shield_per_blade = max(1, int(hero.max_hp * 0.16))  # Max rank 2
        total_shield = state.orbiting_blades * shield_per_blade
        
        hero.shield = min(hero.shield + total_shield, hero.max_hp * 2)
        state.orbiting_blades = 0
        state.mirror_ward_available = False
        
        # Survive at 1 HP
        return max(0, damage - (damage - 1))
    
    return damage


def blade_charmer_fight(
    run: RunState,
    enemies: List[Enemy],
    rng: random.Random,
    ambush: bool = False
) -> bool:
    """Blade Charmer combat."""
    log = []
    
    # Initialize Blade Charmer state
    if not hasattr(run, "blade_charmer_state"):
        run.blade_charmer_state = BladeCharmerState()
    state = run.blade_charmer_state
    
    # Reset battle state
    state.reset()
    
    # Check Mirror Ward at battle start
    if state.mirror_ward_available and state.orbiting_blades > 0:
        state.mirror_ward_active = True
        log.append(f"Mirror Ward ready! {state.orbiting_blades} blades.")
    
    combat_round = 0
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and combat_round < 200:
        combat_round += 1
        
        # Blade Charmer's turn (always summons first, then acts)
        
        # Generate orbiting blades
        if state.cadence == "dagger":
            # Dagger Hail
            dagger_results = blade_charmer_dagger_hail(
                run.hero.atk, enemies, rng
            )
            for enemy, damage in dagger_results:
                if enemy.hp > 0:
                    enemy.hp -= damage
            # Generate blades from dagger crits
            if rng.random() * 100 < 12:  # Arcane Edge
                state.orbiting_blades = min(state.orbiting_blades + 1, 4)
        else:
            # Greataxe
            greataxe_results = blade_charmer_greataxe(
                run.hero.atk, enemies, rng
            )
            for enemy, damage in greataxe_results:
                if enemy.hp > 0:
                    enemy.hp -= damage
            # Generate blades from greataxe crits
            if rng.random() * 100 < 12:
                state.orbiting_blades = min(state.orbiting_blades + 1, 4)
        
        # Update cadence
        blade_charmer_update_cadence(state)
        
        # Check Blade Command trigger
        if state.blade_command_count > 0 and state.blade_command_count <= skill_level("blade_command"):
            command_results = blade_charmer_blade_command(
                run.hero.atk, enemies, state, rng
            )
            for enemy, damage in command_results:
                if enemy.hp > 0:
                    enemy.hp -= damage
            state.blade_command_count -= 1
        
        # Check if Mirror Ward activated
        if state.mirror_ward_active:
            state.mirror_ward_active = False
        
        # Check for death and Mirror Ward
        if not run.hero.is_alive():
            if state.mirror_ward_available and state.orbiting_blades > 0:
                hero.hp = 1
                log.append("Mirror Ward activated!")
                continue
            else:
                return False
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            
            # Check if enemy is frozen
            if enemy.frozen > 0:
                enemy.frozen -= 1
                continue
            
            # Enemy attacks
            damage = enemy_attack_damage(enemy, run.hero.def_, combat_round, rng)
            
            # Blade Ward check
            if state.blade_ward_active and state.orbiting_blades > 0:
                # 40% chance to shatter and reduce damage by 50%
                if rng.random() * 100 < 40:
                    shield_reduction = int(damage * 0.50)
                    damage -= shield_reduction
                    state.orbiting_blades = max(0, state.orbiting_blades - 1)
            
            # Apply damage to hero
            run.hero.hp -= damage
            if run.hero.hp <= 0:
                run.hero.hp = 0
                return False
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def skill_level(skill_id: str, rank: int = 1) -> int:
    """Get skill value at given rank."""
    # Placeholder - would use actual skill data
    return rank


def enemy_attack_damage(enemy: Enemy, hero_def: int, round_num: int, rng: random.Random) -> int:
    """Calculate enemy's attack damage against hero."""
    # Enrage starting at round 20
    atk = enemy.atk
    if round_num >= 20:
        atk = int(atk * (1.0 + 0.15 * (round_num - 20 + 1)))
    
    # Pierce ignores half defense
    def_to_use = hero_def
    if enemy.pierce > 0:
        def_to_use = int(hero_def * (100 - enemy.pierce) / 100.0)
    
    base_dmg = max(1, atk - def_to_use)
    min_dmg = max(1, int(atk * 0.25))
    damage = max(min_dmg, int(round(base_dmg)))
    
    # Enemy crit (5% base)
    if rng.random() * 100 < 5:
        damage = int(damage * 1.75)
    
    return damage


def main():
    """Test Blade Charmer simulation."""
    print("Blade Charmer Simulation")
    print("=" * 50)
    
    # Test a single run
    seed = 42
    run = RunState(
        lap=1,
        position=0,
        hero=Hero(
            hp=BASE_HP,
            max_hp=BASE_HP,
            atk=BASE_ATK,
            def_=BASE_DEF,
            speed=BASE_SPEED
        ),
        blade_charmer_state=BladeCharmerState(),
        stage2=False
    )
    run.current_class = "blade_charmer"
    rng = random.Random(seed)
    
    # Simulate 10 laps
    for lap in range(1, 11):
        enemies = random_enemies(lap, rng, stage2=False)
        won = blade_charmer_fight(run, enemies, rng)
        print(f"Lap {lap}: {'Won' if won else 'Lost'} ({len(enemies)} enemies)")
        if not won:
            break
    
    print("\nBlade Charmer simulation complete!")


if __name__ == "__main__":
    main()