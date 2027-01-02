"""
Duelist simulation for PathToHeaven RogueBoard.

Models the Duelist's unique mechanics:
- Focus resource (0-6)
- Parry/riposte mechanics
- Blade Dance/Flurry multi-hit chains
- Empty off-hand restriction
- Tier 1 gates and skill system

See Duelist.md in Assets/Scripts/Design/ClassDesign/ for full design.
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
class DuelistState:
    """Duelist battle state."""
    focus: int = 0
    max_focus: int = 6
    parry_chance: float = 0.15
    riposte_count: int = 0
    blade_dance_count: int = 0
    flurry_count: int = 0
    staggered_targets: Dict[int, int] = field(default_factory=dict)  # enemy_idx -> turns
    blinded_targets: Dict[int, int] = field(default_factory=dict)
    perfect_strike_available: bool = True
    duelists_verdict_available: bool = True
    
    def reset(self):
        """Reset battle-local state."""
        self.focus = 0
        self.riposte_count = 0
        self.blade_dance_count = 0
        self.flurry_count = 0
        self.staggered_targets.clear()
        self.blinded_targets.clear()
        self.perfect_strike_available = True
        self.duelists_verdict_available = True


@dataclass
class DuelistEnemy:
    """Enemy with Duelist control effects."""
    enemy: Enemy
    stagger_turns: int = 0
    blind_turns: int = 0
    damage_reduction: float = 0.0


def duelist_parry_check(run: RunState, rng: random.Random) -> bool:
    """Check if Duelist parries an incoming attack."""
    base_chance = skill_level("parry") * 5  # Base 15% at rank 3
    
    # Cornered Beast bonus when below 50% HP
    if run.hero.hp < run.hero.max_hp * 0.5 and skill_level("cornered_beast") >= 2:
        base_chance += 16
    
    # Duelist's Poise with Focus
    if run.duelist_state.focus >= 2 and skill_level("duelists_poise") >= 2:
        base_chance += 8
    
    return rng.random() * 100 < base_chance


def duelist_riposte(damage: int, rng: random.Random) -> int:
    """Calculate riposte damage."""
    base_riposte = max(1, int(damage * 1.50))
    
    # Riposte Mastery bonus
    riposte_mastery = skill_level("riposte_mastery")
    if riposte_mastery >= 2:
        base_riposte *= 1.35
    
    # Focus bonus from Focused Duelist
    if run.duelist_state.focus >= 4:
        base_riposte *= 1.15
    
    return base_riposte


def duelist_blade_dance_check(run: RunState, rng: random.Random) -> bool:
    """Check if Blade Dance triggers."""
    base_chance = skill_level("blade_dance") * 15  # Base 45% at rank 3
    
    # Blade Dance Mastery bonus
    if skill_level("blade_dance_mastery") >= 2:
        base_chance += 10
    
    return rng.random() * 100 < base_chance


def duelist_flurry_check(run: RunState, rng: random.Random) -> bool:
    """Check if Flurry triggers on crit."""
    base_chance = skill_level("flurry") * 55  # Base 55% at rank 3
    
    # Flurry bonus from Blade Storm
    if skill_level("blade_storm") >= 2:
        base_chance += 20
    
    return rng.random() * 100 < base_chance


def duelist_focus_gain(run: RunState, source: str):
    """Grant Focus for various actions."""
    focus_gained = 1
    
    # Focused Mind heal on Focus gain
    if source == "parry" and skill_level("focused_mind") >= 1:
        run.hero.hp = min(run.hero.max_hp, run.hero.hp + int(run.hero.max_hp * 0.02))
    
    # Cornered Beast grants extra Focus
    if source == "parry" and run.hero.hp < run.hero.max_hp * 0.5:
        if skill_level("cornered_beast") >= 2:
            focus_gained = 2
    
    run.duelist_state.focus = min(run.duelist_state.focus + focus_gained, run.duelist_state.max_focus)


def duelist_perfect_strike(hero_atk: int, enemies: List[Enemy], state: DuelistState, rng: random.Random) -> List[Tuple[Enemy, int]]:
    """Perfect Strike: guaranteed crit, consumes all Focus."""
    results = []
    base_damage = max(1, int(hero_atk * 2.0))  # Base damage multiplier
    
    # Damage bonus per Focus spent
    damage_multiplier = 1.0 + (state.focus * 0.12)  # Max rank 2
    
    # Duelist's Honor extra hit
    if skill_level("duelists_honor") >= 2:
        damage_multiplier *= 1.70
    
    # Pledge Mastery half Focus cost
    if skill_level("pledge_mastery") >= 1:
        half_focus = state.focus // 2
        damage_multiplier += (half_focus * 0.15)
        state.focus = half_focus
    else:
        state.focus = 0
    
    # Guaranteed crit damage
    if rng.random() * 100 < 5:  # Base crit damage
        damage_multiplier *= 1.75
    
    damage = int(base_damage * damage_multiplier)
    
    if enemies:
        target = enemies[0]
        results.append((target, damage))
    
    return results


def duelist_fight(
    run: RunState,
    enemies: List[Enemy],
    rng: random.Random,
    ambush: bool = False
) -> bool:
    """Duelist combat with parry/riposte/Flurry mechanics."""
    log = []
    
    # Initialize Duelist state
    if not hasattr(run, "duelist_state"):
        run.duelist_state = DuelistState()
    state = run.duelist_state
    
    # Reset battle state
    state.reset()
    
    combat_round = 0
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and combat_round < 200:
        combat_round += 1
        
        # Duelist's turn
        enemy_targets = [e for e in enemies if e.hp > 0]
        
        if not enemy_targets:
            break
        
        target = enemy_targets[0]
        
        # Check Last Stand trigger
        if not state.perfect_strike_available and run.hero.hp <= 0:
            if skill_level("last_stand") >= 2:
                # Survive at 40% HP, gain 4 Focus
                run.hero.hp = int(run.hero.max_hp * 0.40)
                state.focus = 4
                state.perfect_strike_available = True
                log.append("Last Stand activated!")
                continue
            else:
                return False
        
        # Check Perfect Strike availability
        if state.perfect_strike_available and state.focus >= 3:
            # Use Perfect Strike
            perfect_results = duelist_perfect_strike(
                run.hero.atk, enemies, state, rng
            )
            for enemy, damage in perfect_results:
                if enemy.hp > 0:
                    enemy.hp -= damage
            state.perfect_strike_available = False
            continue
        
        # Check if we were hit this turn
        # (In real game, parry happens during enemy attack)
        
        # Normal attack
        damage, is_crit = hero_attack_damage(run, target, rng)
        
        # Apply damage
        if target.hp > 0:
            target.hp -= damage
        
        # Check Flurry trigger
        if is_crit and rng.random() * 100 < 55:
            flurry_damage = int(damage * 0.60)
            state.flurry_count += 1
            
            if state.flurry_count >= 3:
                state.flurry_count = 0
            else:
                # Add flurry hit
                if target.hp > 0:
                    target.hp -= flurry_damage
        
        # Check Blade Dance trigger
        if rng.random() * 100 < 45:
            blade_dance_damage = int(damage * 0.60)
            state.blade_dance_count += 1
            
            # Blade Dance can trigger again (max 3 extra hits)
            if state.blade_dance_count <= 3:
                if target.hp > 0:
                    target.hp -= blade_dance_damage
        
        # Grant Focus from crit
        if is_crit:
            duelist_focus_gain(run, "crit")
        
        # Grant Focus from parry (if we parried an enemy attack)
        # (This would happen during enemy turn in real combat)
        
        # Check Duelist's Verdict trigger
        if not state.duelists_verdict_available and is_crit:
            if target.hp < run.hero.max_hp * 0.35 and skill_level("duelist_verdict") >= 2:
                # Execute!
                bonus_damage = int(damage * 1.80)
                target.hp -= bonus_damage
                state.duelists_verdict_available = False
        
        # Enemy turn
        for i, enemy in enumerate(enemies):
            if enemy.hp <= 0:
                continue
            
            # Check if enemy is staggered or blinded
            if i in state.staggered_targets and state.staggered_targets[i] > 0:
                state.staggered_targets[i] -= 1
                if state.staggered_targets[i] == 0:
                    del state.staggered_targets[i]
                continue
            
            if i in state.blinded_targets and state.blinded_targets[i] > 0:
                state.blinded_targets[i] -= 1
                if state.blinded_targets[i] == 0:
                    del state.blinded_targets[i]
                continue
            
            # Enemy attacks
            damage = enemy_attack_damage(enemy, run.hero.def_, combat_round, rng)
            
            # Check parry
            if duelist_parry_check(run, rng):
                # Parry! Negate hit and riposte
                riposte_damage = duelist_riposte(damage, rng)
                
                # Riposte can crit
                if rng.random() * 100 < 5:
                    riposte_damage = int(riposte_damage * 1.75)
                
                if target.hp > 0:
                    target.hp -= riposte_damage
                
                # Grant Focus from parry
                duelist_focus_gain(run, "parry")
                
                # Riposte Cascade check
                if skill_level("riposte_cascade") >= 2:
                    # Second riposte
                    second_riposte_damage = int(riposte_damage * 1.25)
                    if rng.random() * 100 < 5:
                        second_riposte_damage = int(second_riposte_damage * 1.75)
                    if target.hp > 0:
                        target.hp -= second_riposte_damage
                
                continue
            
            # Apply damage to hero
            run.hero.hp -= damage
            if run.hero.hp <= 0:
                run.hero.hp = 0
                return False
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def hero_attack_damage(run: RunState, enemy: Enemy, rng: random.Random) -> Tuple[int, bool]:
    """Calculate hero's attack damage against an enemy."""
    def_to_use = enemy.def_
    
    # Check if enemy is staggered or blinded
    for i, e in enumerate(enemies if 'enemies' in dir() else [enemy]):
        if i == 0 and e == enemy:
            if i in run.duelist_state.staggered_targets:
                def_to_use *= 1.2  # Staggered enemies take extra damage
            if i in run.duelist_state.blinded_targets:
                # Blinded enemies cannot miss (already handled)
                pass
    
    base_dmg = max(1, run.hero.atk - def_to_use)
    damage = max(1, int(round(base_dmg)))
    
    # Crit check
    is_crit = False
    crit_chance = 5  # Base
    
    # Precision bonus
    if skill_level("precision") >= 3:
        crit_chance += 16
    
    if rng.random() * 100 < crit_chance:
        damage = int(damage * 1.75)
        is_crit = True
        
        # Focus from crit
        if run.duelist_state.focus < run.duelist_state.max_focus:
            run.duelist_state.focus += 1
    
    return damage, is_crit


# enemies: List[Enemy] = []  # Global for access in hero_attack_damage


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
    """Test Duelist simulation."""
    print("Duelist Simulation")
    print("=" * 50)
    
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
        duelist_state=DuelistState(),
        stage2=False
    )
    run.current_class = "duelist"
    rng = random.Random(seed)
    
    # Simulate 10 laps
    for lap in range(1, 11):
        enemies = random_enemies(lap, rng, stage2=False)
        won = duelist_fight(run, enemies, rng)
        print(f"Lap {lap}: {'Won' if won else 'Lost'} ({len(enemies)} enemies)")
        if not won:
            break
    
    print("\nDuelist simulation complete!")


if __name__ == "__main__":
    main()