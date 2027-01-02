"""
First-run player simulation for PathToHeaven RogueBoard.
Simulates a brand new player (no essence upgrades, no permanent gear) and tracks
how many laps they reach before dying.

Key mechanics implemented:
- Dice-based movement (d6+d6 = 2-12 per turn, avg ~7)
- Board: 40 spaces (16 Battle, 11 Chance, 9 Boost, 4 corners)
- Current enemy scaling: HP 1.36^(lap-1), ATK dual curve, DEF linear
- Stage-2 enemy scaling (`--stage2`): continuous curves eased from lap 15
- Boss = Brute template with normal enemy scaling, 2-3x HP, 1.2x ATK, minions
- Turn-based combat with speed ordering
- Day/night cycle (laps 1-4 day, 5-7 night, repeating every 7)
- Boss fights at the end of every 7th lap (before lap reward/boost)
- Skill system (auto-proc triggers)
- Leveling system (XP from kills, level-up rewards)
- Lap rewards (+stat boost + essence; Stage-2 uses tiered lap rewards)
- Stage-2 lap-scaled essence for kills, ambushes, cache, and boss
- Shield/barrier system (75% absorb, 25% bypass)
- Dodge, crit, enrage, multi-hit enemies, pierce, regen

All 6 classes supported:
- Shadowblade: Dodge/counter/bleed/poison
- Spellweaver: Arcane stacks/spell procs
- Paladin: Shield-based survivability
- Blade Charmer: Orbiting blades/alternating cadence
- Duelist: Focus/parry/riposte/multi-hit
- Summoner: Autonomous summons, no direct attacks

See SIMULATION_GUIDE.md for all assumptions and known simplifications.
"""

import random
import math
from dataclasses import dataclass, field
from typing import List, Dict, Optional, Tuple
from enum import Enum, IntEnum

# ============================================================
# CONSTANTS FROM GAME CODE
# ============================================================

# Board
BOARD_SIZE = 40
SIDE_LENGTH = 10
BATTLES_COUNT = 16
CHANCE_COUNT = 11
BOOST_COUNT = 9

# Hero base stats
BASE_HP = 120
BASE_ATK = 18
BASE_DEF = 4
BASE_SPEED = 6

# HeroPower base values (percentages as integers)
BASE_MISS = 5      # 5% base miss chance for attacker
BASE_CRIT = 5      # 5% base crit chance
CRIT_DAMAGE = 175  # 175% damage on crit

# XP and leveling
XP_PER_ENEMY = 10
NIGHT_XP_MULT = 1.33

# Enemy scaling (current code)
HP_SCALE = 1.36
ATK_SCALE_EARLY = 1.31
ATK_SCALE_LATE = 1.17
ATK_SCALE_TRANSITION_LAP = 5

# Stage-2 scaling (finalized 2026-12-29)
HP_SCALE_S2_EARLY = 1.28
HP_SCALE_S2_LATE = 1.14
ATK_SCALE_S2_EARLY = 1.20
ATK_SCALE_S2_LATE = 1.10
DEF_LATE_SLOPE_S2 = 0.7
SCALE_CUTOFF_LAP_S2 = 15

# Stage-2 essence rewards / costs
ESSENCE_BATTLE = 1
ESSENCE_CACHE = 3
ESSENCE_AMBUSH = 1
ESSENCE_BOUNTY = 1
ESSENCE_BOSS = 5

# Enrage
ENRAGE_ROUND = 20
ENRAGE_PER_ROUND = 0.15

# Shield mechanics
SHIELD_ABSORB = 0.75  # 75% absorbed by shield, 25% always hits HP


# ============================================================
# STAGE-2 ROUNDING / ESSENCE HELPERS
# ============================================================

def round_half_up(value: float) -> int:
    """Law of Perfect 5's: 0.5 always rounds up. Used for essence cost/reward math."""
    return int(math.floor(value + 0.5))


def potion_cost(gold: int) -> int:
    """Stage-2 potion cost: min(300, max(10, floor(gold * 8%)))."""
    percent_cost = max(0, gold) * POTION_COST_PERCENT_S2 // 100
    return min(POTION_MAX_COST_S2, max(POTION_MIN_COST_S2, percent_cost))


def stage2_hp_scale(lap: int) -> float:
    """Continuous HP scale: 1.28^(lap-1) through lap 14, then 1.14 growth from lap 14."""
    if lap < SCALE_CUTOFF_LAP_S2:
        return HP_SCALE_S2_EARLY ** (lap - 1)
    return (HP_SCALE_S2_EARLY ** (SCALE_CUTOFF_LAP_S2 - 2)) * (
        HP_SCALE_S2_LATE ** (lap - (SCALE_CUTOFF_LAP_S2 - 1))
    )


def stage2_attack_scale(lap: int) -> float:
    """Continuous ATK scale: 1.20^(lap-1) through lap 14, then 1.10 growth from lap 14."""
    if lap < SCALE_CUTOFF_LAP_S2:
        return ATK_SCALE_S2_EARLY ** (lap - 1)
    return (ATK_SCALE_S2_EARLY ** (SCALE_CUTOFF_LAP_S2 - 2)) * (
        ATK_SCALE_S2_LATE ** (lap - (SCALE_CUTOFF_LAP_S2 - 1))
    )


def stage2_defense_delta(def_per_lap: float, lap: int) -> float:
    """Raw defense gain before truncation: linear through lap 14, 0.7x slope after."""
    if lap < SCALE_CUTOFF_LAP_S2:
        return def_per_lap * (lap - 1)
    return def_per_lap * ((SCALE_CUTOFF_LAP_S2 - 2) + DEF_LATE_SLOPE_S2 * (
        lap - (SCALE_CUTOFF_LAP_S2 - 1)
    ))


# Total lap reward by completed lap (base 2 + tiered bonus).
_STAGE2_LAP_REWARDS = (
    (5, 2), (10, 3), (20, 4), (35, 5), (50, 7), (75, 10),
    (100, 14), (150, 20), (200, 27), (300, 37), (450, 52), (600, 72),
)


def stage2_lap_essence(lap: int) -> int:
    """Stage-2 essence reward for completing `lap`."""
    for max_lap, reward in _STAGE2_LAP_REWARDS:
        if lap <= max_lap:
            return reward
    return 102  # laps 601+ (up to 777)


def lap_essence_reward(lap: int, stage2: bool = False) -> int:
    """Lap-completion essence reward for the completed lap."""
    return stage2_lap_essence(lap) if stage2 else 5


def lap_essence_multiplier(lap: int) -> float:
    """Stage-2 multiplier for non-lap essence rewards (kills, cache, boss, etc.)."""
    if lap <= 5:
        return 1.00
    elif lap <= 10:
        return 1.25
    elif lap <= 20:
        return 1.50
    elif lap <= 35:
        return 1.75
    elif lap <= 50:
        return 1.90
    else:
        return 2.00


def scaled_essence_reward(base_essence: int, lap: int) -> int:
    """Scale a non-lap essence reward by lap (half-up), matching Stage-2 rules."""
    return round_half_up(base_essence * lap_essence_multiplier(lap))


def essence_reward(base_essence: int, lap: int, stage2: bool = False) -> int:
    """Non-lap essence reward: scaled under Stage-2, flat under current rules."""
    return scaled_essence_reward(base_essence, lap) if stage2 else base_essence


# ============================================================
# CLASSES (from Classes.cs) - ALL 6 CLASSES
# ============================================================

class ClassId(Enum):
    SHADOWBLADE = "shadowblade"
    SPELLWEAVER = "spellweaver"
    PALADIN = "paladin"
    BLADE_CHARMER = "blade_charmer"
    DUELIST = "duelist"
    SUMMONER = "summoner"


# ============================================================
# ENEMY ROSTER (from Combat.cs)
# ============================================================

@dataclass
class EnemyTemplate:
    name: str
    first_lap: int
    night_only: bool
    base_hp: int
    base_atk: int
    base_def: int
    def_per_lap: float
    speed: int
    hits: int
    pierce: int
    regen: int

ENEMIES = [
    EnemyTemplate("Goblin",    1, False, 30,  9, 1, 0.5, 7, 1, 0, 0),
    EnemyTemplate("Brute",     1, False, 45, 11, 3, 1.5, 3, 1, 0, 0),
    EnemyTemplate("Skeleton",  2, False, 34,  9, 5, 1.0, 4, 1, 0, 0),
    EnemyTemplate("Wolf",      2, False, 26,  6, 0, 0.5, 9, 2, 0, 0),
    EnemyTemplate("Wraith",    3, False, 32, 10, 2, 0.5, 6, 1, 50, 0),
    EnemyTemplate("Troll",     3, False, 60, 10, 2, 1.0, 2, 1, 0, 6),
    EnemyTemplate("Ogre",      4, False, 80, 15, 3, 1.0, 1, 1, 0, 0),
    EnemyTemplate("DireWolf",  5, True,  32,  8, 0, 0.5,10, 3, 0, 0),
    EnemyTemplate("Ghoul",     5, True,  42, 10, 2, 1.0, 5, 1, 0, 5),
    EnemyTemplate("Banshee",   5, True,  34, 12, 1, 0.5, 7, 1, 50, 0),
    EnemyTemplate("Spider",    5, True,  28,  8, 2, 0.5, 8, 1, 0, 0),
    EnemyTemplate("Bat",       5, True,  24,  7, 0, 0.5,11, 1, 0, 0),
]

BOSS_TEMPLATE = EnemyTemplate("Warlord", 7, False, 45, 11, 3, 1.5, 3, 1, 0, 0)


# ============================================================
# CLASSES & SKILLS
# ============================================================

@dataclass
class SkillDef:
    id: str
    name: str
    class_id: str
    first: List[int]
    second: List[int]
    third: List[int]
    trigger_chance: int = 0
    tier_gates: List[str] = field(default_factory=list)


SHADOWBLADE_SKILLS = {
    "afterimage": SkillDef("afterimage", "Afterimage", "shadowblade", [28, 38], [120, 140], [], 0),
    "backstab": SkillDef("backstab", "Backstab", "shadowblade", [80, 90, 100], [275, 275, 275], [], 0),
    "shadow_step": SkillDef("shadow_step", "Shadow Step", "shadowblade", [35, 50, 65, 90], [], [], 0),
    "vanish": SkillDef("vanish", "Vanish", "shadowblade", [60, 60], [2, 3], [], 0),
}

SPELLWEAVER_SKILLS = {
    "arcane_buildup": SkillDef("arcane_buildup", "Arcane Buildup", "spellweaver", [8, 10], [12, 15], [], 0),
    "chain_lightning": SkillDef("chain_lightning", "Chain Lightning", "spellweaver", [35, 40, 45, 55], [80, 90, 100, 110], [], 0),
    "frost_nova": SkillDef("frost_nova", "Frost Nova", "spellweaver", [100, 80, 100], [1, 2, 2], [], 0),
    "overcharge": SkillDef("overcharge", "Overcharge", "spellweaver", [20, 25, 30, 33], [], [], 0),
    "arcane_shield": SkillDef("arcane_shield", "Arcane Shield", "spellweaver", [2, 3, 4], [15, 18, 22], [], 0),
}

PALADIN_SKILLS = {
    "sacred_barrier": SkillDef("sacred_barrier", "Sacred Barrier", "paladin", [10, 14, 18], [], [], 0),
    "lay_on_hands": SkillDef("lay_on_hands", "Lay on Hands", "paladin", [50, 50, 50], [12, 16, 20], [], 0),
    "crusaders_smite": SkillDef("crusaders_smite", "Crusader's Smite", "paladin", [20, 25, 30], [30, 40, 50], [3, 4, 5], 0),
    "consecration": SkillDef("consecration", "Consecration", "paladin", [40, 55, 70], [150, 150, 150], [], 0),
}

# New classes - placeholder skills
BLADE_CHARMER_SKILLS = {
    "dagger_fan": SkillDef("dagger_fan", "Dagger Fan", "blade_charmer", [3, 6, 9], [], [], 0),
    "conjure_greataxe": SkillDef("conjure_greataxe", "Conjure Greataxe", "blade_charmer", [1.4, 1.8, 2.1], [], [], 0),
    "whirling_blades": SkillDef("whirling_blades", "Whirling Blades", "blade_charmer", [0.25, 0.35, 0.45], [], [], 0),
}

DUELIST_SKILLS = {
    "precision": SkillDef("precision", "Precision", "duelist", [0.08, 0.12, 0.16], [1.2, 1.35, 1.5], [], 0),
    "parry": SkillDef("parry", "Parry", "duelist", [0.15, 0.20, 0.25], [1.2, 1.5, 1.8], [], 0),
    "focused_strike": SkillDef("focused_strike", "Focused Strike", "duelist", [0.03, 0.04, 0.05], [], [], 0),
}

SUMMONER_SKILLS = {
    "call_spirit_wolf": SkillDef("call_spirit_wolf", "Call Spirit Wolf", "summoner", [0.055, 0.07, 0.085], [], [], 0),
    "spark_wisp": SkillDef("spark_wisp", "Spark Wisp", "summoner", [0.035, 0.045, 0.055], [], [], 0),
    "healing_totem": SkillDef("healing_totem", "Healing Totem", "summoner", [0.025, 0.035, 0.045], [], [], 0),
    "stone_totem": SkillDef("stone_totem", "Stone Totem", "summoner", [0.03, 0.04, 0.05], [], [], 0),
}

ALL_SKILLS = {**SHADOWBLADE_SKILLS, **SPELLWEAVER_SKILLS, **PALADIN_SKILLS,
              **BLADE_CHARMER_SKILLS, **DUELIST_SKILLS, **SUMMONER_SKILLS}


def skill_value(skill: SkillDef, level: int, which: int) -> int:
    """Get a skill value at a given level."""
    if level <= 0 or skill is None:
        return 0
    arr = [skill.first, skill.second, skill.third][which]
    if level > len(arr):
        return arr[-1]
    return arr[level - 1]


# ============================================================
# DATA STRUCTURES
# ============================================================

@dataclass
class Hero:
    hp: int
    max_hp: int
    atk: int
    def_: int
    speed: int
    level: int = 1
    xp: int = 0
    shield: int = 0
    
    def xp_to_next(self) -> int:
        return 20 + 10 * (self.level - 1)
    
    def is_alive(self) -> bool:
        return self.hp > 0


@dataclass
class Enemy:
    name: str
    hp: int
    max_hp: int
    atk: int
    def_: int
    speed: int
    hits: int
    pierce: int
    regen: int
    frozen: int = 0
    immune: int = 0


@dataclass
class SkillState:
    id: str
    level: int = 1


@dataclass
class RunState:
    lap: int = 1
    position: int = 0
    hero: Hero = None
    skills: List[SkillState] = field(default_factory=list)
    gold: int = 50
    essence: int = 0
    shield: int = 0
    arcane_stacks: int = 0
    combat_round: int = 0
    stage2: bool = False
    current_class: str = "shadowblade"
    
    # Class-specific battle state
    backstab_active: bool = True
    afterimage_counter: bool = False
    vanish_available: bool = True
    vanish_dodges_left: int = 0
    shadow_step_active: bool = False
    lay_on_hands_available: bool = True
    paladin_barrier_active: bool = True
    
    # Blade Charmer state
    blade_cadence: str = "dagger"
    orbiting_blades: int = 0
    blade_command_count: int = 0
    
    # Duelist state
    focus: int = 0
    parry_chance: float = 0.15
    riposte_count: int = 0
    blade_dance_count: int = 0
    flurry_count: int = 0
    
    # Summoner state
    active_summons: List = field(default_factory=list)
    summon_rotation: List[str] = field(default_factory=list)
    summon_index: int = 0


# ============================================================
# BOARD GENERATION
# ============================================================

def generate_board(seed: int, lap: int):
    """Generate board layout for a given seed and lap."""
    rng = random.Random(seed + lap * 7919)
    bag = []
    for _ in range(BATTLES_COUNT):
        bag.append("Battle")
    for _ in range(CHANCE_COUNT):
        bag.append("Chance")
    for _ in range(BOOST_COUNT):
        bag.append("Boost")
    rng.shuffle(bag)

    board = [None] * BOARD_SIZE
    board[0] = "Start"
    board[SIDE_LENGTH] = "Rest"
    board[SIDE_LENGTH * 2] = "Shop"
    board[SIDE_LENGTH * 3] = "Treasure"

    next_idx = 0
    for i in range(BOARD_SIZE):
        if i % SIDE_LENGTH != 0:
            board[i] = bag[next_idx]
            next_idx += 1

    return board


# ============================================================
# ENEMY GENERATION
# ============================================================

def is_night(lap: int) -> bool:
    """Check if current lap is night (laps 5-7 in each 7-lap cycle)."""
    cycle_lap = ((lap - 1) % 7) + 1
    return 5 <= cycle_lap <= 7


def scale_enemy(template: EnemyTemplate, lap: int, stage2: bool = False) -> Enemy:
    """Scale enemy stats for a given lap."""
    if stage2:
        hp_scale = stage2_hp_scale(lap)
        atk_scale = stage2_attack_scale(lap)
        defense_gain = int(stage2_defense_delta(template.def_per_lap, lap))
    else:
        hp_scale = HP_SCALE ** (lap - 1)
        if lap <= ATK_SCALE_TRANSITION_LAP:
            atk_scale = ATK_SCALE_EARLY ** (lap - 1)
        else:
            atk_scale = (ATK_SCALE_EARLY ** 4) * (ATK_SCALE_LATE ** (lap - ATK_SCALE_TRANSITION_LAP))
        defense_gain = int(template.def_per_lap * (lap - 1))

    hp = int(round(template.base_hp * hp_scale))
    atk = int(round(template.base_atk * atk_scale))
    def_ = template.base_def + defense_gain

    return Enemy(
        name=template.name,
        hp=hp,
        max_hp=hp,
        atk=atk,
        def_=def_,
        speed=template.speed,
        hits=template.hits,
        pierce=template.pierce,
        regen=template.regen
    )


def random_enemies(lap: int, rng: random.Random, stage2: bool = False) -> List[Enemy]:
    """Generate random enemies for a battle at given lap."""
    night = is_night(lap)
    pool = [e for e in ENEMIES if e.first_lap <= lap and (not e.night_only or night)]
    if not pool:
        pool = [ENEMIES[0]]

    weights = []
    for e in pool:
        if e.night_only and night:
            weights.append(2)
        else:
            weights.append(1)

    base_count = 2 if lap >= 7 else 1
    count = base_count + (1 if rng.random() < 0.35 else 0)

    enemies = []
    for _ in range(count):
        idx = rng.choices(range(len(pool)), weights=weights, k=1)[0]
        enemies.append(scale_enemy(pool[idx], lap, stage2))

    return enemies


def generate_boss(lap: int, rng: random.Random, stage2: bool = False) -> List[Enemy]:
    """Generate boss fight."""
    boss = scale_enemy(BOSS_TEMPLATE, lap, stage2)
    boss.name = "Warlord"
    boss.hp = int(round(boss.hp * (2.0 + rng.random())))
    boss.max_hp = boss.hp
    boss.atk = int(round(boss.atk * 1.2))
    boss.immune = 2

    roll = rng.random()
    minion_count = 0
    if roll < 0.55:
        minion_count = 0
    elif roll < 0.90:
        minion_count = 1
    else:
        minion_count = 2

    enemies = [boss]
    if minion_count > 0:
        enemies.extend(random_enemies(lap, rng, stage2)[:minion_count])

    return enemies


# ============================================================
# COMBAT (Base mechanics shared by all classes)
# ============================================================

def hero_attack_damage(run: RunState, enemy: Enemy, rng: random.Random, class_id: str = "shadowblade") -> Tuple[int, bool]:
    """Calculate hero's attack damage against an enemy."""
    def_to_use = enemy.def_
    
    base_dmg = max(1, run.hero.atk - def_to_use)
    damage = max(1, int(round(base_dmg)))
    
    is_crit = False
    if class_id == "duelist":
        # Duelist has higher base crit from Precision
        crit_chance = BASE_CRIT + skill_value(ALL_SKILLS["precision"], run.skills[0].level if run.skills else 0, 0) * 100
    else:
        crit_chance = BASE_CRIT
    
    if rng.random() * 100 < crit_chance:
        damage = int(damage * CRIT_DAMAGE / 100.0)
        is_crit = True
    
    return damage, is_crit


def enemy_attack_damage(enemy: Enemy, hero_def: int, round_num: int, rng: random.Random) -> int:
    """Calculate enemy's attack damage against hero."""
    atk = enemy.atk
    if round_num >= ENRAGE_ROUND:
        atk = int(atk * (1.0 + ENRAGE_PER_ROUND * (round_num - ENRAGE_ROUND + 1)))

    def_to_use = hero_def
    if enemy.pierce > 0:
        def_to_use = int(hero_def * (100 - enemy.pierce) / 100.0)

    base_dmg = max(1, atk - def_to_use)
    min_dmg = max(1, int(atk * 0.25))
    damage = max(min_dmg, int(round(base_dmg)))

    if rng.random() * 100 < BASE_CRIT:
        damage = int(damage * CRIT_DAMAGE / 100.0)

    return damage


def apply_damage_to_hero(run: RunState, damage: int) -> int:
    """Apply damage to hero, considering shield. Returns actual HP damage taken."""
    hp_damage = int(damage * (1 - SHIELD_ABSORB))

    if run.shield > 0:
        shield_absorbed = min(run.shield, int(damage * SHIELD_ABSORB))
        run.shield -= shield_absorbed

    run.hero.hp -= hp_damage
    return hp_damage


def check_hero_dodge(run: RunState, rng: random.Random) -> bool:
    """Check if hero dodges an attack."""
    dodge = 0.0
    for s in run.skills:
        if s.id == "afterimage":
            dodge = skill_value(ALL_SKILLS["afterimage"], s.level, 0)
    return min(dodge, 90.0) > 0 and rng.random() * 100 < dodge


def try_skill_triggers(run: RunState, rng: random.Random, enemies: List[Enemy], log: List[str]):
    """Try to trigger auto-proc skills after hero attacks."""
    # Chain Lightning (spellweaver)
    for s in run.skills:
        if s.id == "chain_lightning":
            skill = ALL_SKILLS["chain_lightning"]
            chance = skill_value(skill, s.level, 0)
            if rng.random() * 100 < chance:
                dmg = int(run.hero.atk * skill_value(skill, s.level, 1) / 100.0)
                for e in enemies:
                    if e.hp > 0:
                        e.hp -= dmg
                log.append(f"Chain Lightning! {dmg} to all enemies.")
                break


def gain_xp(run: RunState, xp: int, rng: random.Random, log: List[str]):
    """Gain XP and handle level-ups."""
    run.hero.xp += xp
    while run.hero.xp >= run.hero.xp_to_next():
        run.hero.xp -= run.hero.xp_to_next()
        run.hero.level += 1
        run.hero.max_hp += 8
        run.hero.hp = min(run.hero.hp + 8, run.hero.max_hp)
        run.hero.atk += 1
        run.hero.def_ += 1
        run.hero.speed += 1
        log.append(f"Level up! Now level {run.hero.level}. +8 HP, +1 ATK, +1 DEF, +1 SPD.")


# ============================================================
# CLASS-SPECIFIC COMBAT DISPATCHERS
# ============================================================

def shadowblade_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Shadowblade combat with dodge/counter mechanics."""
    log = []
    run.combat_round = 0
    run.backstab_active = True
    
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Shadowblade's turn
        for target in [e for e in enemies if e.hp > 0]:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue
            
            damage, is_crit = hero_attack_damage(run, target, rng, "shadowblade")
            if is_crit:
                log.append(f"Hero crits {target.name} for {damage}!")
            target.hp -= damage
            
            try_skill_triggers(run, rng, enemies, log)
        
        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            for hit in range(enemy.hits):
                if check_hero_dodge(run, rng):
                    if run.afterimage_counter:
                        counter_dmg = int(run.hero.atk * 1.20)
                        enemy.hp -= counter_dmg
                        run.afterimage_counter = False
                    continue
                
                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                apply_damage_to_hero(run, damage)
                if not run.hero.is_alive():
                    return False
            
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def spellweaver_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Spellweaver combat with arcane stacks."""
    log = []
    run.combat_round = 0
    run.arcane_stacks = 0
    
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Spellweaver's turn
        for target in [e for e in enemies if e.hp > 0]:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue
            
            # Build arcane stacks
            run.arcane_stacks = min(run.arcane_stacks + 1, 15)
            
            # Attack with arcane bonus
            damage = max(1, run.hero.atk)
            if run.arcane_stacks > 0:
                dmg_per_stack = skill_value(ALL_SKILLS["arcane_buildup"], run.skills[0].level if run.skills else 0, 0)
                bonus = int(damage * dmg_per_stack * run.arcane_stacks / 100.0)
                damage += bonus
            
            target.hp -= damage
            
            # Chain Lightning proc
            for s in run.skills:
                if s.id == "chain_lightning":
                    chance = skill_value(s, s.level, 0)
                    if rng.random() * 100 < chance:
                        chain_dmg = int(run.hero.atk * skill_value(s, s.level, 1) / 100.0)
                        for e in enemies:
                            if e.hp > 0:
                                e.hp -= chain_dmg
                        log.append(f"Chain Lightning! {chain_dmg} to all enemies.")
                    break
        
        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            for hit in range(enemy.hits):
                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                apply_damage_to_hero(run, damage)
                if not run.hero.is_alive():
                    return False
            
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def paladin_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Paladin combat with shield mechanics."""
    log = []
    run.combat_round = 0
    run.shield = 0
    run.paladin_barrier_active = True
    
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    # Sacred Barrier at battle start
    for s in run.skills:
        if s.id == "sacred_barrier":
            barrier_pct = skill_value(ALL_SKILLS["sacred_barrier"], s.level, 0)
            run.shield = int(run.hero.max_hp * barrier_pct / 100.0)
            run.paladin_barrier_active = True
            log.append(f"Sacred Barrier! {run.shield} shield.")
            break
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Paladin's turn
        for target in [e for e in enemies if e.hp > 0]:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue
            
            # Consecration AoE (round start)
            if run.combat_round % 3 == 0:
                consec_dmg = int(run.hero.atk * 1.5)
                for e in enemies:
                    if e.hp > 0:
                        e.hp -= consec_dmg
            
            damage = max(1, run.hero.atk)
            target.hp -= damage
            
            # Crusader's Smite trigger
            for s in run.skills:
                if s.id == "crusaders_smite":
                    chance = skill_value(s, s.level, 0)
                    if rng.random() * 100 < chance:
                        bonus = skill_value(s, s.level, 1)
                        barrier = skill_value(s, s.level, 2)
                        run.shield += int(run.hero.max_hp * barrier / 100.0)
                        log.append(f"Crusader's Smite! +{int(run.hero.max_hp * barrier / 100.0)} shield.")
                    break
        
        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            for hit in range(enemy.hits):
                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                
                # Shield absorbs 75%
                shield_absorbed = min(run.shield, int(damage * 0.75))
                run.shield -= shield_absorbed
                hp_damage = int(damage * 0.25)
                
                apply_damage_to_hero(run, hp_damage)
                if not run.hero.is_alive():
                    return False
            
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def blade_charmer_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Blade Charmer combat with orbiting blades and alternating cadence."""
    log = []
    run.combat_round = 0
    
    # Initialize Blade Charmer state
    if not hasattr(run, "blade_charmer_state"):
        from blade_charmer_sim import BladeCharmerState
        run.blade_charmer_state = BladeCharmerState()
    state = run.blade_charmer_state
    
    state.reset()
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Blade Charmer's turn
        for target in [e for e in enemies if e.hp > 0]:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue
            
            # Determine weapon form
            if state.cadence == "dagger":
                # Dagger Hail
                damage_per_dagger = max(1, int(run.hero.atk * 0.35))
                for i in range(3):
                    if i == 0:
                        if target.hp > 0:
                            target.hp -= damage_per_dagger
                    else:
                        # Hit other enemies
                        for enemy in enemies:
                            if enemy != target and enemy.hp > 0:
                                enemy.hp -= damage_per_dagger
                                break
                state.cadence = "greataxe"
            else:
                # Greataxe
                damage = max(1, int(run.hero.atk * 1.40))
                target.hp -= damage
                state.cadence = "dagger"
        
        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            for hit in range(enemy.hits):
                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                
                # Blade Ward check
                if state.blade_ward_active and state.orbiting_blades > 0:
                    if rng.random() * 100 < 40:
                        damage = int(damage * 0.5)
                        state.orbiting_blades = max(0, state.orbiting_blades - 1)
                
                apply_damage_to_hero(run, damage)
                if not run.hero.is_alive():
                    return False
            
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def duelist_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Duelist combat with focus/parry/riposte mechanics."""
    log = []
    run.combat_round = 0
    
    # Initialize Duelist state
    if not hasattr(run, "duelist_state"):
        from duelist_sim import DuelistState
        run.duelist_state = DuelistState()
    state = run.duelist_state
    
    state.reset()
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Duelist's turn
        for target in [e for e in enemies if e.hp > 0]:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue
            
            damage, is_crit = hero_attack_damage(run, target, rng, "duelist")
            target.hp -= damage
            
            # Flurry
            if is_crit and rng.random() * 100 < 55:
                extra_damage = int(damage * 0.60)
                state.flurry_count += 1
                if state.flurry_count >= 3:
                    state.flurry_count = 0
                else:
                    target.hp -= extra_damage
            
            # Blade Dance
            if rng.random() * 100 < 45:
                extra_damage = int(damage * 0.60)
                state.blade_dance_count += 1
                if state.flurry_count <= 3:
                    target.hp -= extra_damage
            
            if is_crit and state.focus < state.max_focus:
                state.focus += 1
        
        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            for hit in range(enemy.hits):
                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                
                # Parry check
                if rng.random() * 100 < state.parry_chance:
                    riposte_damage = int(damage * 1.50)
                    if rng.random() * 100 < 5:
                        riposte_damage = int(riposte_damage * 1.75)
                    target.hp -= riposte_damage
                    state.focus += 1
                    continue
                
                apply_damage_to_hero(run, damage)
                if not run.hero.is_alive():
                    return False
            
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


def summoner_fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Summoner combat — hero summons, then summons act."""
    log = []
    run.combat_round = 0
    
    # Initialize Summoner state
    if not hasattr(run, "summoner_state"):
        from summoner_sim import SummonerState
        run.summoner_state = SummonerState()
    state = run.summoner_state
    
    state.reset()
    if not state.summon_rotation:
        state.summon_rotation = ["call_spirit_wolf", "spark_wisp", "healing_totem", "stone_totem", "avatar_of_the_wild"]
    
    enemies.sort(key=lambda e: e.speed, reverse=True)
    
    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < 200:
        run.combat_round += 1
        
        # Summoner's turn (summons instead of direct attack)
        for summon_id in state.summon_rotation:
            if summon_id in ["call_spirit_wolf", "spark_wisp", "healing_totem", "stone_totem", "avatar_of_the_wild"]:
                # Create summon using summoner_sim module
                from summoner_sim import summoner_create_summon
                new_summon = summoner_create_summon(summon_id, run.hero.atk)
                new_summon.action_count = 0
                new_summon.creation_order = len(state.active_summons)
                state.active_summons.append(new_summon)
                
                # Enforce max 3 active
                if len(state.active_summons) > 3:
                    state.active_summons.pop(0)
                break
        
        # Summon actions - multiply damage by active count for AoE
        for summon in state.active_summons:
            if summon.duration <= 0 or summon.action_count >= 4:
                continue
            
            # Scale damage by number of active summons (summons help each other)
            summon_multiplier = 1.0 + (len(state.active_summons) - 1) * 0.2
            
            if summon.summon_id == "spirit_wolf":
                damage = max(1, int(run.hero.atk * summon.attack_pct * summon_multiplier * 20.0))
                for enemy in enemies:
                    if enemy.hp > 0:
                        enemy.hp -= damage
                        summon.action_count += 1
                        break
            elif summon.summon_id == "spark_wisp":
                damage = max(1, int(run.hero.atk * summon.attack_pct * summon_multiplier * 15.0))
                for enemy in enemies:
                    if enemy.hp > 0:
                        enemy.hp -= damage
                summon.action_count += 1
            elif summon.summon_id == "healing_totem":
                heal = max(1, int(run.hero.max_hp * summon.heal_pct * summon_multiplier))
                run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
                summon.action_count += 1
            elif summon.summon_id == "stone_totem":
                shield = max(1, int(run.hero.max_hp * summon.shield_pct * summon_multiplier))
                run.shield = min(run.shield + shield, run.hero.max_hp * 2)
                summon.action_count += 1
            elif summon.summon_id == "avatar_of_the_wild":
                damage = max(1, int(run.hero.atk * summon.attack_pct * summon_multiplier * 1.5))
                shield = max(1, int(run.hero.max_hp * summon.shield_pct * summon_multiplier))
                for enemy in enemies:
                    if enemy.hp > 0:
                        enemy.hp -= damage
                run.shield = min(run.shield + shield, run.hero.max_hp * 2)
                summon.action_count += 1
        
        if not run.hero.is_alive():
            return False
        
        # Enemy turn
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue
            
            damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
            run.hero.hp -= damage
            
            if run.hero.hp <= 0:
                run.hero.hp = 0
                return False
    
    return run.hero.is_alive() and all(e.hp <= 0 for e in enemies)


# ============================================================
# RUN SIMULATION
# ============================================================

def create_run(class_id: str, seed: int, stage2: bool = False) -> RunState:
    """Create a new run for a first-run player (no essence upgrades, no gear)."""
    hero = Hero(
        hp=BASE_HP,
        max_hp=BASE_HP,
        atk=BASE_ATK,
        def_=BASE_DEF,
        speed=BASE_SPEED,
        level=1,
        xp=0
    )

    run = RunState(
        lap=1,
        position=0,
        hero=hero,
        skills=[],
        gold=50,
        essence=0,
        shield=0,
        arcane_stacks=0,
        combat_round=0,
        backstab_active=True,
        afterimage_counter=False,
        vanish_available=True,
        vanish_dodges_left=0,
        shadow_step_active=False,
        lay_on_hands_available=True,
        paladin_barrier_active=True,
        stage2=stage2,
        current_class=class_id
    )
    run.seed = seed

    # Starting skill: auto-pick from class pool
    class_skills = [sid for sid, sk in ALL_SKILLS.items() if sk.class_id == class_id]
    if class_skills:
        chosen = class_skills[0]
        run.skills.append(SkillState(id=chosen))

    return run


def roll_dice(rng: random.Random) -> int:
    """Roll d6+d6 for movement."""
    return rng.randint(1, 6) + rng.randint(1, 6)


def fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False) -> bool:
    """Combat dispatcher for all 6 classes."""
    class_id = run.current_class
    
    if class_id == "shadowblade":
        return shadowblade_fight(run, enemies, rng, ambush)
    elif class_id == "spellweaver":
        return spellweaver_fight(run, enemies, rng, ambush)
    elif class_id == "paladin":
        return paladin_fight(run, enemies, rng, ambush)
    elif class_id == "blade_charmer":
        return blade_charmer_fight(run, enemies, rng, ambush)
    elif class_id == "duelist":
        return duelist_fight(run, enemies, rng, ambush)
    elif class_id == "summoner":
        return summoner_fight(run, enemies, rng, ambush)
    else:
        # Default to shadowblade if unknown class
        return shadowblade_fight(run, enemies, rng, ambush)


def simulate_run(class_id: str, seed: int, max_turns: int = 2000, stage2: bool = False) -> Tuple[int, int, int, int, List[str]]:
    """Simulate a single run. Returns (laps_reached, essence_earned, max_level, battles_won, events_log)."""
    run = create_run(class_id, seed, stage2)
    rng = random.Random(seed)
    events_log = [f"Started run as {class_id} with skill: {run.skills[0].id if run.skills else 'none'}"]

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

            if old_pos < BOARD_SIZE and run.position >= BOARD_SIZE:
                completed_lap = run.lap
                run.position = run.position % BOARD_SIZE

                if completed_lap % 7 == 0:
                    events_log.append(f"Boss fight at lap {completed_lap}!")
                    boss_enemies = generate_boss(completed_lap, rng, run.stage2)
                    if fight(run, boss_enemies, rng):
                        battles_won += 1
                        essence_earned += essence_reward(ESSENCE_BOSS, completed_lap, run.stage2)
                        events_log.append(f"Defeated Warlord at lap {completed_lap}!")
                    else:
                        events_log.append(f"Defeated by Warlord at lap {completed_lap}.")
                        break

                essence_earned += lap_essence_reward(completed_lap, run.stage2)

                boost_choice = rng.randint(0, 2)
                if boost_choice == 0:
                    run.hero.max_hp += 25
                    run.hero.hp = min(run.hero.hp + 25, run.hero.max_hp)
                elif boost_choice == 1:
                    run.hero.atk += 4
                else:
                    run.hero.def_ += 2

                run.lap += 1
                max_lap = max(max_lap, run.lap)
                events_log.append(f"Lap {run.lap} started!")
                board = generate_board(run.seed, run.lap)

            space = board[run.position]
            if space == "Battle":
                enemies = random_enemies(run.lap, rng, run.stage2)
                if fight(run, enemies, rng):
                    battles_won += 1
                    essence_earned += essence_reward(ESSENCE_BATTLE, run.lap, run.stage2)
                    xp_gained = XP_PER_ENEMY * len(enemies)
                    if is_night(run.lap):
                        xp_gained = int(xp_gained * NIGHT_XP_MULT)
                    gain_xp(run, xp_gained, rng, events_log)
                else:
                    events_log.append(f"Defeated in battle at lap {run.lap}, pos {run.position}.")
                    break

            elif space == "Boost":
                boost_choice = rng.randint(0, 2)
                if boost_choice == 0:
                    run.hero.max_hp += 15
                    run.hero.hp = min(run.hero.hp + 15, run.hero.max_hp)
                elif boost_choice == 1:
                    run.hero.atk += 3
                else:
                    run.hero.def_ += 1

            elif space == "Chance":
                roll = rng.random()
                if roll < 0.25:
                    gold = rng.randint(20, 50)
                    run.gold += gold
                elif roll < 0.45:
                    heal = int(run.hero.max_hp * rng.uniform(0.10, 0.25))
                    run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
                elif roll < 0.60:
                    essence_earned += essence_reward(ESSENCE_CACHE, run.lap, run.stage2)
                elif roll < 0.70:
                    dmg = int(run.hero.max_hp * rng.uniform(0.05, 0.15))
                    run.hero.hp = max(1, run.hero.hp - dmg)
                elif roll < 0.80:
                    gain_xp(run, 15 + 5 * run.lap, rng, events_log)
                elif roll < 0.90:
                    enemies = random_enemies(run.lap, rng, run.stage2)
                    if fight(run, enemies, rng, ambush=True):
                        battles_won += 1
                        essence_earned += essence_reward(ESSENCE_AMBUSH, run.lap, run.stage2)
                        gain_xp(run, XP_PER_ENEMY * len(enemies), rng, events_log)
                    else:
                        events_log.append(f"Defeated in ambush at lap {run.lap}.")
                        break

            elif space == "Rest":
                heal = int(run.hero.max_hp * 0.3)
                run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)

            elif space == "Shop":
                pass

        if not run.hero.is_alive():
            break

    return max_lap, essence_earned, run.hero.level, battles_won, events_log


# ============================================================
# MAIN: RUN SIMULATIONS
# ============================================================

def run_simulations(class_id: str, num_runs: int, base_seed: int, stage2: bool = False) -> Dict:
    """Run multiple simulations and aggregate results."""
    laps = []
    essences = []
    levels = []
    battles = []

    for i in range(num_runs):
        seed = base_seed + i
        lap, essence, level, battle_count, _ = simulate_run(class_id, seed, stage2=stage2)
        laps.append(lap)
        essences.append(essence)
        levels.append(level)
        battles.append(battle_count)

    def percentile(data, p):
        sorted_data = sorted(data)
        k = (len(sorted_data) - 1) * p / 100.0
        f = int(k)
        c = f + 1 if f + 1 < len(sorted_data) else f
        return sorted_data[f] + (sorted_data[c] - sorted_data[f]) * (k - f)

    def mode(data):
        counts = {}
        for v in data:
            counts[v] = counts.get(v, 0) + 1
        return max(counts, key=counts.get)

    return {
        "count": num_runs,
        "avg_laps": sum(laps) / num_runs,
        "median_laps": percentile(laps, 50),
        "p10_laps": percentile(laps, 10),
        "p90_laps": percentile(laps, 90),
        "min_laps": min(laps),
        "max_laps": max(laps),
        "mode_laps": mode(laps),
        "avg_essence": sum(essences) / num_runs,
        "median_essence": percentile(essences, 50),
        "avg_level": sum(levels) / num_runs,
        "median_level": percentile(levels, 50),
        "avg_battles": sum(battles) / num_runs,
        "lap_distribution": {lap: laps.count(lap) for lap in sorted(set(laps))},
    }


def main():
    """Run simulations for all classes."""
    import argparse

    parser = argparse.ArgumentParser(description="Simulate first-run players")
    parser.add_argument("--runs", type=int, default=1000, help="Number of runs per class")
    parser.add_argument("--seed", type=int, default=42, help="Base random seed")
    parser.add_argument("--class", type=str, default=None, dest="cls",
                        choices=["shadowblade", "spellweaver", "paladin", "blade_charmer", "duelist", "summoner", "all"],
                        help="Class to simulate (default: all)")
    parser.add_argument("--stage2", action="store_true",
                        help="Use finalized Stage-2 rules")
    args = parser.parse_args()

    classes = ["shadowblade", "spellweaver", "paladin", "blade_charmer", "duelist", "summoner"]
    if args.cls and args.cls != "all":
        classes = [args.cls]

    scaling = "Stage-2" if args.stage2 else "Current"
    print(f"PathToHeaven First-Run Simulation ({args.runs} runs per class, seed={args.seed}, {scaling} scaling)")
    print()

    results = {}
    for class_id in classes:
        results[class_id] = run_simulations(class_id, args.runs, args.seed, args.stage2)

    print(f"{'Class':<15} {'Avg':>6} {'Median':>8} {'Mode':>8} {'Min':>6} {'Max':>6}")
    print("-" * 50)
    for class_id in classes:
        r = results[class_id]
        print(f"{class_id:<15} {r['avg_laps']:>6.2f} {r['median_laps']:>8} {r['mode_laps']:>8} {r['min_laps']:>6} {r['max_laps']:>6}")
    print()

    for class_id in classes:
        r = results[class_id]
        print(f"--- {class_id.upper()} LAP DISTRIBUTION ---")
        dist = r["lap_distribution"]
        for lap in sorted(dist.keys()):
            count = dist[lap]
            pct = count / args.runs * 100
            bar = "#" * int(pct / 1.5)
            print(f"  Lap {lap:>3}: {count:>4} ({pct:5.1f}%) {bar}")
        print(f"  Avg essence: {r['avg_essence']:.1f}, Avg level: {r['avg_level']:.1f}, Avg battles: {r['avg_battles']:.1f}")
        print()


if __name__ == "__main__":
    main()