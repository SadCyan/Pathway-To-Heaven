"""
First-run player simulation for PathToHeaven RogueBoard.
Simulates a brand new player (no essence upgrades, no permanent gear) and tracks
how many laps they reach before dying.

Key mechanics implemented:
- Dice-based movement (d6+d6 = 2-12 per turn, avg ~7)
- Board: 40 spaces (16 Battle, 11 Chance, 9 Boost, 4 corners)
- Current enemy scaling: HP 1.36^(lap-1), ATK dual curve, DEF linear
- Stage-2 enemy scaling (`--stage2`): continuous curves eased from lap 15;
  HP 1.28^13 * 1.14^(lap-14), ATK 1.20^13 * 1.10^(lap-14), DEF slope 0.7x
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
# Laps 1-14 use early growth; lap 15+ continues from lap-14 values with late growth.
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

# Stage-2 potion pricing (not currently exercised by run sims; no shop buying modeled)
POTION_COST_PERCENT_S2 = 8
POTION_MIN_COST_S2 = 10
POTION_MAX_COST_S2 = 300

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
    hits: int           # multi-hit: Wolf=2, Dire Wolf=3
    pierce: int         # % defense ignored (0-100)
    regen: int          # % max HP regen per round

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

# Boss is based on Brute template
BOSS_TEMPLATE = EnemyTemplate("Warlord", 7, False, 45, 11, 3, 1.5, 3, 1, 0, 0)

# ============================================================
# CLASSES (from Classes.cs)
# ============================================================

class ClassId(Enum):
    SHADOWBLADE = "shadowblade"
    SPELLWEAVER = "spellweaver"
    PALADIN = "paladin"

# ============================================================
# SKILL DEFINITIONS (from Skills.cs)
# ============================================================

@dataclass
class SkillDef:
    id: str
    name: str
    class_id: str
    # Values per level: first[level-1], second[level-1], third[level-1]
    first: List[int]   # primary stat values
    second: List[int]  # secondary stat values
    third: List[int]   # tertiary stat values
    trigger_chance: int = 0  # 0 = not a trigger skill

# Only including core skills relevant to first-run simulation
# A first-run player will typically pick one starting skill via RollOffers

SHADOWBLADE_SKILLS = {
    "afterimage": SkillDef(
        "afterimage", "Afterimage", "shadowblade",
        first=[28, 38],      # dodge%
        second=[120, 140],   # counter damage%
        third=[],
        trigger_chance=0
    ),
    "backstab": SkillDef(
        "backstab", "Backstab", "shadowblade",
        first=[80, 90, 100], # crit chance% on first attack
        second=[275, 275, 275], # crit damage%
        third=[],
        trigger_chance=0
    ),
    "shadow_step": SkillDef(
        "shadow_step", "Shadow Step", "shadowblade",
        first=[35, 50, 65, 90], # bonus damage% after dodge
        second=[],
        third=[],
        trigger_chance=0
    ),
    "vanish": SkillDef(
        "vanish", "Vanish", "shadowblade",
        first=[60, 60],      # HP threshold%
        second=[2, 3],       # attacks dodged
        third=[],
        trigger_chance=0
    ),
}

SPELLWEAVER_SKILLS = {
    "arcane_buildup": SkillDef(
        "arcane_buildup", "Arcane Buildup", "spellweaver",
        first=[8, 10],       # damage% per stack
        second=[12, 15],     # max stacks
        third=[],
        trigger_chance=0
    ),
    "chain_lightning": SkillDef(
        "chain_lightning", "Chain Lightning", "spellweaver",
        first=[35, 40, 45, 55], # trigger chance%
        second=[80, 90, 100, 110], # damage%
        third=[],
        trigger_chance=0  # auto-proc, no base trigger needed
    ),
    "frost_nova": SkillDef(
        "frost_nova", "Frost Nova", "spellweaver",
        first=[100, 80, 100], # freeze chance% on kill
        second=[1, 2, 2],     # turns frozen
        third=[],
        trigger_chance=0
    ),
    "overcharge": SkillDef(
        "overcharge", "Overcharge", "spellweaver",
        first=[20, 25, 30, 33], # trigger chance%
        second=[],
        third=[],
        trigger_chance=0
    ),
    "arcane_shield": SkillDef(
        "arcane_shield", "Arcane Shield", "spellweaver",
        first=[2, 3, 4],     # stack threshold
        second=[15, 18, 22], # shield% of max HP
        third=[],
        trigger_chance=0
    ),
}

PALADIN_SKILLS = {
    "sacred_barrier": SkillDef(
        "sacred_barrier", "Sacred Barrier", "paladin",
        first=[10, 14, 18],  # barrier% of max HP
        second=[],
        third=[],
        trigger_chance=0
    ),
    "lay_on_hands": SkillDef(
        "lay_on_hands", "Lay on Hands", "paladin",
        first=[50, 50, 50],  # HP threshold%
        second=[12, 16, 20], # heal% of max HP
        third=[],
        trigger_chance=0
    ),
    "crusaders_smite": SkillDef(
        "crusaders_smite", "Crusader's Smite", "paladin",
        first=[20, 25, 30],  # trigger chance%
        second=[30, 40, 50], # damage bonus%
        third=[3, 4, 5],     # barrier% of max HP
        trigger_chance=0
    ),
    "consecration": SkillDef(
        "consecration", "Consecration", "paladin",
        first=[40, 55, 70],  # attack% split as AoE
        second=[150, 150, 150], # DEF bonus%
        third=[],
        trigger_chance=0
    ),
}

ALL_SKILLS = {**SHADOWBLADE_SKILLS, **SPELLWEAVER_SKILLS, **PALADIN_SKILLS}


def get_skill(class_id: str, skill_id: str) -> Optional[SkillDef]:
    return ALL_SKILLS.get(skill_id)


def skill_value(skill: SkillDef, level: int, which: int) -> int:
    """Get a skill value at a given level. which: 0=first, 1=second, 2=third."""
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
    frozen: int = 0       # rounds remaining frozen (lose turn)
    immune: int = 0       # boss immunity after losing turn
    poison: int = 0       # poison damage pending
    bleed: int = 0        # bleed damage pending


@dataclass
class SkillState:
    """Tracks a player's owned skills and their levels."""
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
    # Combat state
    combat_round: int = 0
    # Skill effects
    backstab_active: bool = True
    afterimage_counter: bool = False
    vanish_available: bool = True
    vanish_dodges_left: int = 0
    shadow_step_active: bool = False
    lay_on_hands_available: bool = True
    paladin_barrier_active: bool = True
    # Simulation settings
    stage2: bool = False  # Use Stage-2 scaling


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
    """Scale enemy stats for a given lap.

    HP/ATK use round-to-even (Python round() matches C# Math.Round default).
    Defense gain is truncated toward zero (int()), matching Combat.cs.
    """
    if stage2:
        hp_scale = stage2_hp_scale(lap)
        atk_scale = stage2_attack_scale(lap)
        defense_gain = int(stage2_defense_delta(template.def_per_lap, lap))
    else:
        # Current code scaling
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
    # Build pool
    pool = [e for e in ENEMIES if e.first_lap <= lap and (not e.night_only or night)]
    if not pool:
        pool = [ENEMIES[0]]

    # Night enemies weighted 2x
    weights = []
    for e in pool:
        if e.night_only and night:
            weights.append(2)
        else:
            weights.append(1)

    # Count
    base_count = 2 if lap >= 7 else 1
    count = base_count + (1 if rng.random() < 0.35 else 0)

    enemies = []
    for _ in range(count):
        idx = rng.choices(range(len(pool)), weights=weights, k=1)[0]
        enemies.append(scale_enemy(pool[idx], lap, stage2))

    return enemies


def generate_boss(lap: int, rng: random.Random, stage2: bool = False) -> List[Enemy]:
    """Generate boss (Warlord) fight.

    Finalized Stage-2 keeps the simulated boss behavior: Brute template with
    normal enemy scaling, then 2-3x HP and 1.2x ATK (matching Combat.BossFight).
    """
    boss = scale_enemy(BOSS_TEMPLATE, lap, stage2)
    boss.name = "Warlord"
    # HP multiplier: 2.0 + random [0, 1); C# uses Math.Round
    boss.hp = int(round(boss.hp * (2.0 + rng.random())))
    boss.max_hp = boss.hp
    boss.atk = int(round(boss.atk * 1.2))
    boss.immune = 2  # boss immunity after losing a turn

    # Minions: 0 (55%), 1 (35%), 2 (10%)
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
# COMBAT
# ============================================================

def get_hero_dodge(run: RunState) -> float:
    """Get hero's total dodge percentage."""
    dodge = 0.0
    for s in run.skills:
        if s.id == "afterimage":
            dodge = skill_value(ALL_SKILLS["afterimage"], s.level, 0)
    return min(dodge, 90.0)


def get_hero_crit(run: RunState) -> float:
    """Get hero's base crit percentage."""
    return float(BASE_CRIT)


def get_hero_skill_proc(run: RunState) -> float:
    """Get hero's skill proc bonus (capped at 50%). First-run has no gear."""
    return 0.0  # No gear in first-run


def hero_attack_damage(run: RunState, enemy: Enemy, rng: random.Random) -> Tuple[int, bool]:
    """Calculate hero's attack damage against an enemy. Returns (damage, is_crit)."""
    def_to_use = enemy.def_
    # Backstab makes first attack crit at high chance
    if run.backstab_active:
        skill = ALL_SKILLS["backstab"]
        for s in run.skills:
            if s.id == "backstab":
                crit_chance = skill_value(skill, s.level, 0)
                if rng.random() * 100 < crit_chance:
                    run.backstab_active = False
                    base_dmg = max(1, run.hero.atk - def_to_use)
                    dmg_mult = skill_value(skill, s.level, 1) / 100.0
                    damage = max(1, int(round(base_dmg * dmg_mult)))
                    return damage, True

    # Shadow Step bonus
    dmg_mult = 1.0
    if run.shadow_step_active:
        skill = ALL_SKILLS["shadow_step"]
        for s in run.skills:
            if s.id == "shadow_step":
                dmg_mult += skill_value(skill, s.level, 0) / 100.0
                run.shadow_step_active = False

    base_dmg = max(1, run.hero.atk - def_to_use)
    damage = max(1, int(round(base_dmg * dmg_mult)))

    # Crit check
    is_crit = False
    if rng.random() * 100 < get_hero_crit(run):
        damage = int(damage * CRIT_DAMAGE / 100.0)
        is_crit = True

    return damage, is_crit


def enemy_attack_damage(enemy: Enemy, hero_def: int, round_num: int, rng: random.Random) -> int:
    """Calculate enemy's attack damage against hero."""
    # Enrage starting at round 20: power *= 1 + 0.15 * (round - 20 + 1)
    atk = enemy.atk
    if round_num >= ENRAGE_ROUND:
        atk = int(atk * (1.0 + ENRAGE_PER_ROUND * (round_num - ENRAGE_ROUND + 1)))

    # Pierce ignores half defense
    def_to_use = hero_def
    if enemy.pierce > 0:
        def_to_use = int(hero_def * (100 - enemy.pierce) / 100.0)

    base_dmg = max(1, atk - def_to_use)
    # Minimum damage: 25% of attack always gets through
    min_dmg = max(1, int(atk * 0.25))
    damage = max(min_dmg, int(round(base_dmg)))

    # Enemy crit (5% base, 175% damage)
    if rng.random() * 100 < BASE_CRIT:
        damage = int(damage * CRIT_DAMAGE / 100.0)

    return damage


def apply_damage_to_hero(run: RunState, damage: int) -> int:
    """Apply damage to hero, considering shield. Returns actual HP damage taken."""
    # Shield absorbs 75%, 25% always hits HP
    hp_damage = int(damage * (1 - SHIELD_ABSORB))

    if run.shield > 0:
        shield_absorbed = min(run.shield, int(damage * SHIELD_ABSORB))
        run.shield -= shield_absorbed

    run.hero.hp -= hp_damage
    return hp_damage


def check_hero_dodge(run: RunState, rng: random.Random) -> bool:
    """Check if hero dodges an attack."""
    dodge = get_hero_dodge(run)
    if rng.random() * 100 < dodge:
        # Afterimage counter
        for s in run.skills:
            if s.id == "afterimage":
                run.afterimage_counter = True
                return True
        # Shadow Step
        if not run.shadow_step_active:
            for s in run.skills:
                if s.id == "shadow_step":
                    run.shadow_step_active = True
        return True
    return False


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

    # Overcharge (spellweaver)
    for s in run.skills:
        if s.id == "overcharge":
            skill = ALL_SKILLS["overcharge"]
            chance = skill_value(skill, s.level, 0)
            if rng.random() * 100 < chance:
                # Double damage next attack - apply to current
                # Simplified: already attacked, so skip for now
                pass
            break

    # Crusader's Smite (paladin)
    for s in run.skills:
        if s.id == "crusaders_smite":
            skill = ALL_SKILLS["crusaders_smite"]
            chance = skill_value(skill, s.level, 0)
            if rng.random() * 100 < chance:
                bonus_dmg_pct = skill_value(skill, s.level, 1)
                barrier_pct = skill_value(skill, s.level, 2)
                run.shield += int(run.hero.max_hp * barrier_pct / 100.0)
                log.append(f"Crusader's Smite! +{int(run.hero.max_hp * barrier_pct / 100.0)} shield.")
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

        # For first-run sim, auto-learn a random skill from class pool
        class_id = run.current_class
        pool = [sid for sid, sk in ALL_SKILLS.items() if sk.class_id == class_id]
        if pool:
            chosen = rng.choice(pool)
            run.skills.append(SkillState(id=chosen))
            log.append(f"Learned: {chosen}.")


def fight(run: RunState, enemies: List[Enemy], rng: random.Random, ambush: bool = False, max_rounds: int = 200) -> bool:
    """Run combat. Returns True if hero wins, False if hero dies."""
    log = []

    # Initialize combat state
    run.combat_round = 0

    # Shield skills at battle start
    # Sacred Barrier (paladin)
    for s in run.skills:
        if s.id == "sacred_barrier":
            skill = ALL_SKILLS["sacred_barrier"]
            barrier_pct = skill_value(skill, s.level, 0)
            run.shield = int(run.hero.max_hp * barrier_pct / 100.0)
            run.paladin_barrier_active = True
            log.append(f"Sacred Barrier! {run.shield} shield.")
            break

    # Arcane Shield (spellweaver)
    for s in run.skills:
        if s.id == "arcane_shield" and run.arcane_stacks > 0:
            skill = ALL_SKILLS["arcane_shield"]
            threshold = skill_value(skill, s.level, 0)
            if run.arcane_stacks >= threshold:
                shield_pct = skill_value(skill, s.level, 1)
                run.shield = max(run.shield, int(run.hero.max_hp * shield_pct / 100.0))
                log.append(f"Arcane Shield! {run.shield} shield.")
                break

    # Sort enemies by speed (faster first)
    enemies.sort(key=lambda e: e.speed, reverse=True)

    while any(e.hp > 0 for e in enemies) and run.hero.is_alive() and run.combat_round < max_rounds:
        run.combat_round += 1

        # Determine turn order
        night = is_night(run.lap)
        enemies_first = night or ambush

        # Hero attacks
        alive_enemies = [e for e in enemies if e.hp > 0]
        for target in alive_enemies:
            if target.frozen > 0:
                target.frozen -= 1
                continue
            if target.immune > 0:
                target.immune -= 1
                continue

            # Arcane stacks (spellweaver)
            for s in run.skills:
                if s.id == "arcane_buildup":
                    skill = ALL_SKILLS["arcane_buildup"]
                    max_stacks = skill_value(skill, s.level, 1)
                    run.arcane_stacks = min(run.arcane_stacks + 1, max_stacks)
                    break

            damage, is_crit = hero_attack_damage(run, target, rng)

            # Arcane Buildup bonus
            for s in run.skills:
                if s.id == "arcane_buildup":
                    skill = ALL_SKILLS["arcane_buildup"]
                    if run.arcane_stacks > 0:
                        dmg_per_stack = skill_value(skill, s.level, 0)
                        bonus = int(damage * dmg_per_stack * run.arcane_stacks / 100.0)
                        damage += bonus
                    break

            target.hp -= damage
            if is_crit:
                log.append(f"Hero crits {target.name} for {damage}!")
            else:
                pass  # Don't log every hit

            try_skill_triggers(run, rng, enemies, log)

        # Check skill triggers on kill (Frost Nova)
        for e in enemies:
            if e.hp <= 0:
                for s in run.skills:
                    if s.id == "frost_nova":
                        skill = ALL_SKILLS["frost_nova"]
                        chance = skill_value(skill, s.level, 0)
                        turns = skill_value(skill, s.level, 1)
                        if rng.random() * 100 < chance:
                            for other in enemies:
                                if other.hp > 0 and other != e:
                                    other.frozen = turns
                            log.append(f"Frost Nova! Enemies frozen for {turns} turns.")
                        break

        if not any(e.hp > 0 for e in enemies) or not run.hero.is_alive():
            break

        # Enemies attack
        for enemy in enemies:
            if enemy.hp <= 0:
                continue
            if enemy.frozen > 0:
                enemy.frozen -= 1
                # Boss immunity when frozen/stunned
                if enemy.name == "Warlord":
                    enemy.immune = 2
                continue
            if enemy.immune > 0:
                enemy.immune -= 1
                continue

            # Multi-hit
            for hit in range(enemy.hits):
                # Dodge check
                if check_hero_dodge(run, rng):
                    # Counter attack from Afterimage
                    if run.afterimage_counter:
                        counter_dmg = int(run.hero.atk * 120 / 100.0)
                        enemy.hp -= counter_dmg
                        run.afterimage_counter = False
                    continue

                damage = enemy_attack_damage(enemy, run.hero.def_, run.combat_round, rng)
                hp_damaged = apply_damage_to_hero(run, damage)

                if not run.hero.is_alive():
                    return False

            # Regen (end of enemy turn)
            if enemy.regen > 0 and enemy.hp > 0:
                regen_amount = int(enemy.max_hp * enemy.regen / 100.0)
                enemy.hp = min(enemy.max_hp, enemy.hp + regen_amount)

            # Lay on Hands check (paladin)
            if not run.lay_on_hands_available:
                pass
            else:
                for s in run.skills:
                    if s.id == "lay_on_hands":
                        skill = ALL_SKILLS["lay_on_hands"]
                        threshold = skill_value(skill, s.level, 0)
                        if run.hero.hp * 100 // run.hero.max_hp < threshold:
                            heal_pct = skill_value(skill, s.level, 1)
                            heal = int(run.hero.max_hp * heal_pct / 100.0)
                            run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
                            run.lay_on_hands_available = False
                            log.append(f"Lay on Hands! Healed {heal} HP.")
                        break

            # Vanish check (shadowblade)
            if run.vanish_available:
                for s in run.skills:
                    if s.id == "vanish":
                        skill = ALL_SKILLS["vanish"]
                        threshold = skill_value(skill, s.level, 0)
                        if run.hero.hp * 100 // run.hero.max_hp < threshold:
                            run.vanish_dodges_left = skill_value(skill, s.level, 1)
                            run.vanish_available = False
                            log.append(f"Vanish activated! Will dodge next {run.vanish_dodges_left} attacks.")
                        break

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
        paladin_barrier_active=True
    )
    run.current_class = class_id
    run.seed = seed
    run.stage2 = stage2

    # Starting skill: player picks from RollOffers (one from each class, but player picks their class)
    # Simplified: auto-pick a starting skill from the player's class
    class_skills = [sid for sid, sk in ALL_SKILLS.items() if sk.class_id == class_id]
    if class_skills:
        chosen = class_skills[0]  # First skill is typically the most iconic
        run.skills.append(SkillState(id=chosen))

    return run


def roll_dice(rng: random.Random) -> int:
    """Roll d6+d6 for movement."""
    return rng.randint(1, 6) + rng.randint(1, 6)


def simulate_run(class_id: str, seed: int, max_turns: int = 2000, stage2: bool = False) -> Tuple[int, int, int, int, List[str]]:
    """
    Simulate a single run. Returns (laps_reached, essence_earned, max_level, battles_won, events_log).
    """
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
            # Roll dice and move
            roll = roll_dice(rng)
            old_pos = run.position
            run.position += roll

            # Check lap completion (passed Start)
            if old_pos < BOARD_SIZE and run.position >= BOARD_SIZE:
                completed_lap = run.lap
                run.position = run.position % BOARD_SIZE

                # Boss fight at the end of every 7th lap, before lap reward/boost.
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
                events_log.append(f"Lap {run.lap} started!")
                board = generate_board(run.seed, run.lap)

            # Handle space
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
                # Simplified chance events for first-run sim
                roll = rng.random()
                if roll < 0.25:
                    # Gold find
                    gold = rng.randint(20, 50)
                    run.gold += gold
                elif roll < 0.45:
                    # Healer
                    heal = int(run.hero.max_hp * rng.uniform(0.10, 0.25))
                    run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
                elif roll < 0.60:
                    # Essence cache
                    essence_earned += essence_reward(ESSENCE_CACHE, run.lap, run.stage2)
                elif roll < 0.70:
                    # Trap
                    dmg = int(run.hero.max_hp * rng.uniform(0.05, 0.15))
                    run.hero.hp = max(1, run.hero.hp - dmg)
                elif roll < 0.80:
                    # Training dummy
                    gain_xp(run, 15 + 5 * run.lap, rng, events_log)
                elif roll < 0.90:
                    # Ambush
                    enemies = random_enemies(run.lap, rng, run.stage2)
                    if fight(run, enemies, rng, ambush=True):
                        battles_won += 1
                        essence_earned += essence_reward(ESSENCE_AMBUSH, run.lap, run.stage2)
                        gain_xp(run, XP_PER_ENEMY * len(enemies), rng, events_log)
                    else:
                        events_log.append(f"Defeated in ambush at lap {run.lap}.")
                        break
                # else: nothing or pickpocket

            elif space == "Rest":
                heal = int(run.hero.max_hp * 0.3)
                run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)

            elif space == "Shop":
                # First-run player has gold but no gear purchases modeled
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
                        choices=["shadowblade", "spellweaver", "paladin", "all"],
                        help="Class to simulate (default: all)")
    parser.add_argument("--stage2", action="store_true",
                        help="Use finalized Stage-2 rules (continuous scaling from lap 15, tiered/scaled essence rewards)")
    args = parser.parse_args()

    classes = ["shadowblade", "spellweaver", "paladin"]
    if args.cls and args.cls != "all":
        classes = [args.cls]

    scaling = "Stage-2" if args.stage2 else "Current"
    print(f"PathToHeaven First-Run Simulation ({args.runs} runs per class, seed={args.seed}, {scaling} scaling)")
    print()

    results = {}
    for class_id in classes:
        results[class_id] = run_simulations(class_id, args.runs, args.seed, args.stage2)

    # Summary table
    print(f"{'Class':<15} {'Avg':>6} {'Median':>8} {'Mode':>8} {'Min':>6} {'Max':>6}")
    print("-" * 50)
    for class_id in classes:
        r = results[class_id]
        print(f"{class_id:<15} {r['avg_laps']:>6.2f} {r['median_laps']:>8} {r['mode_laps']:>8} {r['min_laps']:>6} {r['max_laps']:>6}")
    print()

    # Distribution per class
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
