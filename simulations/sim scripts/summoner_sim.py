"""
Summoner simulation for PathToHeaven RogueBoard.

Models the Summoner's unique mechanics:
- Summon rotation (Call Spirit Wolf → Spark Wisp → Healing Totem → Stone Totem → Avatar of the Wild)
- Max 3 active summons (4th fades oldest)
- No direct hero attacks — all damage from summons
- Autonomous summon actions
- Tier 1 gates and skill system

See Summoner.md in Assets/Scripts/Design/ClassDesign/ for full design.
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
class Summon:
    """Active summon."""
    summon_id: str
    duration: int  # Rounds remaining
    attack_pct: float
    heal_pct: float = 0.0
    shield_pct: float = 0.0
    action_count: int = 0  # Actions this phase (max 4)
    creation_order: int = 0  # For determining which summons act first
    
    def is_active(self) -> bool:
        return self.duration > 0 and self.action_count < 4


@dataclass
class SummonerState:
    """Summoner battle state."""
    active_summons: List[Summon] = field(default_factory=list)
    summon_rotation: List[str] = field(default_factory=list)
    summon_phase_count: int = 0
    rite_counter: int = 0
    max_active_summons: int = 3
    summon_index: int = 0  # Current rotation index
    
    def reset(self):
        """Reset battle-local state."""
        self.active_summons.clear()
        self.summon_phase_count = 0
        self.rite_counter = 0
        self.summon_index = 0


@dataclass
class SummonerEnemy:
    """Enemy with Summoner damage calculations."""
    enemy: Enemy
    damage_received: int = 0


# Summon definitions (base damage values scaled for simulation)
SUMMON_DATA = {
    "spirit_wolf": {
        "base_duration": 4,
        "attack_pct": 0.15,  # 15% at rank 1 (scaled up for simulation)
        "description": "Spirit Wolf"
    },
    "spark_wisp": {
        "base_duration": 3,
        "attack_pct": 0.12,  # AoE (scaled up for simulation)
        "description": "Spark Wisp"
    },
    "healing_totem": {
        "base_duration": 4,
        "heal_pct": 0.10,  # 10% at rank 1 (scaled up)
        "description": "Healing Totem"
    },
    "stone_totem": {
        "base_duration": 4,
        "shield_pct": 0.15,  # 15% at rank 1 (scaled up)
        "description": "Stone Totem"
    },
    "avatar_of_the_wild": {
        "base_duration": 5,
        "attack_pct": 0.25,  # AoE (scaled up)
        "shield_pct": 0.12,
        "description": "Avatar of the Wild"
    },
    "rite_wolf": {
        "base_duration": 3,
        "attack_pct": 0.050,
        "description": "Rite Spirit Wolf"
    }
}


def summoner_create_summon(summon_id: str, hero_atk: int, rank: int = 1) -> Summon:
    """Create a summon with base stats."""
    data = SUMMON_DATA.get(summon_id)
    if not data:
        return Summon("spirit_wolf", 4, 0.055)
    
    # Apply skill rank bonus
    if summon_id == "spirit_wolf":
        attack_pct = 0.055 + (rank - 1) * 0.015
    elif summon_id == "spark_wisp":
        attack_pct = 0.035 + (rank - 1) * 0.010
    elif summon_id == "healing_totem":
        heal_pct = 0.025 + (rank - 1) * 0.010
    elif summon_id == "stone_totem":
        shield_pct = 0.030 + (rank - 1) * 0.010
    elif summon_id == "avatar_of_the_wild":
        attack_pct = 0.090 + (rank - 1) * 0.030
    
    return Summon(
        summon_id=summon_id,
        duration=data["base_duration"],
        attack_pct=attack_pct,
        heal_pct=heal_pct if "heal_pct" in data else 0.0,
        shield_pct=shield_pct if "shield_pct" in data else 0.0,
        action_count=0,
        creation_order=len(summoner_state.active_summons)
    )


def summoner_get_summon_rank(run: RunState, summon_id: str) -> int:
    """Get summon skill rank."""
    # Placeholder - would use actual skill data
    return skill_level(summon_id)


def summoner_add_summon(run: RunState, summon_id: str):
    """Add summon to rotation, enforcing max 3 active."""
    rank = summoner_get_summon_rank(run, summon_id)
    new_summon = summoner_create_summon(summon_id, run.hero.atk, rank)
    
    # Enforce max active summons
    if len(run.summoner_state.active_summons) >= run.summoner_state.max_active_summons:
        # Remove oldest first
        if run.summoner_state.active_summons:
            run.summoner_state.active_summons.pop(0)
    
    run.summoner_state.active_summons.append(new_summon)


def summoner_summon_phase(
    run: RunState, 
    enemies: List[Enemy], 
    rng: random.Random
) -> List[Tuple[str, str, int]]:
    """Execute summon actions in order."""
    results = []
    
    # Sort summons by creation order
    active_summons = sorted(
        [s for s in run.summoner_state.active_summons if s.is_active()],
        key=lambda s: s.creation_order
    )
    
    for summon in active_summons:
        # Each summon gets 4 actions max this phase
        if summon.action_count >= 4:
            continue
        
        if summon.summon_id == "spirit_wolf":
            # Attack first enemy
            damage = max(1, int(run.hero.atk * summon.attack_pct))
            for enemy in enemies:
                if enemy.hp > 0:
                    enemy.hp -= damage
                    results.append((summon.summon_id, "attack", damage))
                    summon.action_count += 1
                    break
        elif summon.summon_id == "spark_wisp":
            # AoE damage
            damage = max(1, int(run.hero.atk * summon.attack_pct))
            for enemy in enemies:
                if enemy.hp > 0:
                    enemy.hp -= damage
                    results.append((summon.summon_id, "aoe", damage))
            summon.action_count += 1
        elif summon.summon_id == "healing_totem":
            # Heal hero
            heal = max(1, int(run.hero.max_hp * summon.heal_pct))
            run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
            results.append((summon.summon_id, "heal", heal))
            summon.action_count += 1
        elif summon.summon_id == "stone_totem":
            # Shield hero
            shield = max(1, int(run.hero.max_hp * summon.shield_pct))
            run.hero.shield = min(run.hero.shield + shield, run.hero.max_hp * 2)
            results.append((summon.summon_id, "shield", shield))
            summon.action_count += 1
        elif summon.summon_id == "avatar_of_the_wild":
            # AoE damage + shield
            damage = max(1, int(run.hero.atk * summon.attack_pct))
            shield = max(1, int(run.hero.max_hp * summon.shield_pct))
            for enemy in enemies:
                if enemy.hp > 0:
                    enemy.hp -= damage
            run.hero.shield = min(run.hero.shield + shield, run.hero.max_hp * 2)
            results.append((summon.summon_id, "aoe+shield", damage + shield))
            summon.action_count += 1
    
    return results


def summoner_fight(
    run: RunState,
    enemies: List[Enemy],
    rng: random.Random,
    ambush: bool = False
) -> bool:
    """Summoner combat — hero summons, then summons act."""
    log = []
    
    # Initialize Summoner state
    if not hasattr(run, "summoner_state"):
        run.summoner_state = SummonerState()
    state = run.summoner_state
    
    # Reset battle state
    state.reset()
    
    # Set summon rotation (default order if no skills learned)
    if not state.summon_rotation:
        state.summon_rotation = [
            "call_spirit_wolf",
            "spark_wisp",
            "healing_totem",
            "stone_totem",
            "avatar_of_the_wild"
        ]
    
    combat_round = 0
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and combat_round < 200:
        combat_round += 1
        
        # Summon Phase: Hero summons first
        # (In real game, Summoner replaces attack with summon action)
        
        # Find next summon in rotation
        summon_id = None
        for i in range(state.summon_index, len(state.summon_rotation)):
            summon_id = state.summon_rotation[i]
            if summon_id in ["call_spirit_wolf", "spark_wisp", "healing_totem", 
                           "stone_totem", "avatar_of_the_wild"]:
                break
        
        if summon_id:
            summoner_add_summon(run, summon_id)
            state.summon_index = (state.summon_index + 1) % len(state.summon_rotation)
        
        # Summon actions
        summon_results = summoner_summon_phase(run, enemies, rng)
        for summon_id, action, damage in summon_results:
            log.append(f"{action.upper()}: {summon_id} for {damage}")
        
        # Check if Summoner died
        if not run.hero.is_alive():
            return False
        
        # Enemy turn (enemies still target hero only, not summons)
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            
            # Enemy attacks hero (summons are untargetable)
            damage = enemy_attack_damage(enemy, run.hero.def_, combat_round, rng)
            run.hero.hp -= damage
            
            if run.hero.hp <= 0:
                run.hero.hp = 0
                return False
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def hero_attack_damage(run: RunState, enemy: Enemy, rng: random.Random) -> Tuple[int, bool]:
    """
    Calculate hero's attack damage against an enemy.
    For Summoner, this is replaced by summon actions.
    """
    # This is a fallback - Summoner doesn't have direct attacks
    def_to_use = enemy.def_
    base_dmg = max(1, run.hero.atk - def_to_use)
    damage = max(1, int(round(base_dmg)))
    
    # Crit check (Summoner doesn't crit, but keep for compatibility)
    is_crit = rng.random() * 100 < 5
    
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
    """Test Summoner simulation."""
    print("Summoner Simulation")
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
        summoner_state=SummonerState(),
        stage2=False
    )
    run.current_class = "summoner"
    rng = random.Random(seed)
    
    # Simulate 10 laps
    for lap in range(1, 11):
        enemies = random_enemies(lap, rng, stage2=False)
        won = summoner_fight(run, enemies, rng)
        print(f"Lap {lap}: {'Won' if won else 'Lost'} ({len(enemies)} enemies)")
        if not won:
            break
    
    print("\nSummoner simulation complete!")


if __name__ == "__main__":
    main()