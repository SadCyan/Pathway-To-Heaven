# Simulation Update Plan — Adding 3 New Classes & Tier 1 Gates

**Date:** 2027-01-01  
**Status:** Planning Phase  
**Goal:** Update simulation to model all 6 playable classes with Tier 1 Gates system

---

## Executive Summary

The game now has **6 playable classes** (added 2027-01-01), but the simulation only models 3. This plan documents:
1. **Updates** to existing classes (Shadowblade, Spellweaver, Paladin) with Tier 1 Gates
2. **New simulations** for Blade Charmer, Duelist, and Summoner
3. **Integration** of all new class-specific battle mechanics

**Timeline:** 3-4 weeks for complete implementation

---

## Current State

### Simulated Classes (3 of 6)
| Class | Status | Battle Effects | Tier 1 Gates |
|-------|--------|----------------|--------------|
| Shadowblade | ✅ Modeled | ✅ Basic | ❌ Not yet |
| Spellweaver | ✅ Modeled | ⚠️ Partial | ❌ Not yet |
| Paladin | ✅ Modeled | ⚠️ Partial | ❌ Not yet |
| Blade Charmer | ❌ Missing | ❌ Missing | ❌ Missing |
| Duelist | ❌ Missing | ❌ Missing | ❌ Missing |
| Summoner | ❌ Missing | ❌ Missing | ❌ Missing |

### Missing Systems
- **Tier 1 Gates:** Skill prerequisites for Tier 2/3 skills
- **Blade Charmer:** Orbiting blades, alternating cadence, dagger/greataxe
- **Duelist:** Focus/parry/riposte mechanics, empty off-hand
- **Summoner:** Summon rotation, autonomous allies, no direct attacks

---

## Phase 1: Update Existing Classes (Tier 1 Gates)

### 1.1 Add Tier 1 Gates System

**File:** `simulations/sim scripts/first_run_sim.py`

**Add to ClassId enum:**
```python
class ClassId(Enum):
    SHADOWBLADE = "shadowblade"
    SPELLWEAVER = "spellweaver"
    PALADIN = "paladin"
    BLADE_CHARMER = "blade_charmer"
    DUELIST = "duelist"
    SUMMONER = "summoner"
```

**Add Tier 1 Gates data structure:**
```python
# Tier 1 Gates — Skills that require Tier 1 skills maxed + all modifiers owned
TIER1_GATES = {
    "shadowblade": {
        "afterimage": ["mirror", "phantom"],  # Mirror requires Afterimage max + all mods
        "backstab": ["precision", "piercer"],
        "vanish": ["evasion", "evasion_burst"],
        "shadow_step": ["silent", "ghost_step"],
    },
    "spellweaver": {
        "buildup": ["arcane_mastery", "surge_e", "mana_surge"],
        "chain": ["electrocute", "storm"],
        "nova": ["permafrost"],
        "overcharge": ["surge_o", "overload"],
        "shield": ["reinforced"],
        "siphon": ["vampiric"],
        "intellect": ["resonance"],
        "telekinesis": ["gravity", "forcefield"],
    },
    "paladin": {
        "barrier": ["sanctuary", "faithful"],
        "lay": ["grace", "mercy"],
        "smite": ["zealotry", "edge"],
        "consec": ["hallowed"],
        "aegis": ["steadfast"],
        "retri": ["vengeful", "wrathful"],
        "devout": ["fervor", "vigor"],
        "ward": ["brilliant"],
        "judgment": ["law", "verdict"],
        "avatar": ["dawn", "seconddawn"],
    },
}
```

**Update SkillDef to include tier gates:**
```python
@dataclass
class SkillDef:
    id: str
    name: str
    class_id: str
    first: List[int]
    second: List[int]
    third: List[int]
    trigger_chance: int = 0
    tier_gates: List[str] = field(default_factory=list)  # NEW: Tier 1 skill IDs required
    
# Update ALL existing skills with their gates
```

**Add Tier 1 Gate validation:**
```python
def check_tier1_gates(skill_id: str, class_id: str, skill_levels: Dict[str, int], 
                      skill_modifiers: Set[str]) -> bool:
    """Check if Tier 1 skill is maxed with all modifiers owned."""
    base_skill = get_skill(class_id, skill_id)
    if not base_skill:
        return False
    
    # Check base skill is maxed
    if skill_levels.get(skill_id, 0) < 3:  # Assuming max rank 3
        return False
    
    # Check all modifiers owned
    required_mods = TIER1_GATES[class_id].get(skill_id, [])
    for gate_skill in required_mods:
        if gate_skill not in skill_modifiers:
            return False
    
    return True
```

**Update skill offer logic:**
```python
def get_available_offers(class_id: str, skill_levels: Dict[str, int], 
                         skill_modifiers: Set[str], owned_skills: Set[str]) -> List[str]:
    """Get skills that can be offered (respecting Tier 1 gates)."""
    offers = []
    
    for skill_id, skill in ALL_SKILLS.items():
        if skill.class_id != class_id:
            continue
        if skill_id in owned_skills:
            continue
        
        # Check Tier 1 gate if applicable
        if skill.tier_gates and not check_tier1_gates(
            skill.tier_gates[0], class_id, skill_levels, skill_modifiers
        ):
            continue  # Cannot offer gated skill
        
        offers.append(skill_id)
    
    return offers
```

### 1.2 Update Existing Class Battle Effects

#### Shadowblade (already functional, verify)
- Afterimage counter
- Backstab crit
- Shadow Step bonus damage
- Vanish dodge
- All working ✅

#### Spellweaver (needs verification/update)
**Current issues:**
- Arcane Buildup stacking not fully modeled
- Chain Lightning AoE may differ from actual
- Mana Surge interaction unclear

**Fix:**
```python
# In SpellweaverBattle.cs simulation
def spellweaver_attack(run: RunState, target: Enemy, rng: Random) -> Tuple[int, bool]:
    """Spellweaver attack with Arcane Stacks."""
    # Build stacks (1-2 per hit based on Arcane Mastery)
    run.arcane_stacks = min(run.arcane_stacks + 1, 
                           max_stacks(run))  # 12-15 based on skill rank
    
    # Check spell procs
    if rng.random() * 100 < chain_chance():
        # Chain Lightning AoE
        damage = int(run.hero.atk * chain_damage_pct())
        for enemy in enemies:
            if enemy.hp > 0:
                enemy.hp -= damage
        run.arcane_stacks = 0  # Spend stacks
    
    # ... rest of attack logic
```

#### Paladin (needs verification/update)
**Current issues:**
- Sacred Barrier timing unclear
- Consecration AoE trigger uncertain
- Retribution shield absorb interaction unclear

**Fix:**
```python
# In PaladinBattle.cs simulation
def paladin_attack(run: RunState, target: Enemy, rng: Random) -> Tuple[int, bool]:
    """Paladin attack with Consecration and Retribution."""
    # Check Consecration trigger (round start AoE)
    if run.combat_round % consecration_interval() == 0:
        consecration_damage = int(run.hero.atk * consecration_pct())
        for enemy in enemies:
            if enemy.hp > 0:
                enemy.hp -= consecration_damage
    
    # Check Retribution on shield absorb
    if run.shield_was_absorbed:
        retribution_damage = int(run.hero.atk * retribution_pct())
        target.hp -= retribution_damage
        run.shield_was_absorbed = False
    
    # Normal attack
    ...
```

---

## Phase 2: Add New Classes (Blade Charmer, Duelist, Summoner)

### 2.1 Blade Charmer Simulation

**File:** `simulations/sim scripts/first_run_sim.py` (new files: `blade_charmer_sim.py`)

#### Add to Classes.cs simulation:
```python
class BladeCharmerId(Enum):
    pass  # Will be merged into main ClassId enum

@dataclass
class BladeCharmerSkills:
    """Blade Charmer skill system."""
    orbiting_blades: int = 0  # 0-4 max
    cadence: str = "dagger"  # "dagger" or "greataxe"
    
    dagger_fan_rank: int = 1
    conjure_greataxe_rank: int = 1
    whirling_blades_rank: int = 1
    blade_ward_rank: int = 1
    blade_command_rank: int = 1
    arcane_edge_rank: int = 1
    hail_of_knives_rank: int = 1
    mirror_ward_rank: int = 1
    titans_swing_rank: int = 1
```

#### Add blade charmer battle mechanics:
```python
def blade_charmer_attack(run: RunState, target: Enemy, rng: Random) -> List[Tuple[Enemy, int]]:
    """Blade Charmer attack with alternating cadence."""
    results = []
    
    # Determine current weapon form
    if run.blade_cadence == "dagger":
        # Dagger Hail: 3 daggers, 35% attack each
        damage_per_dagger = int(run.hero.atk * 0.35)
        for i in range(3):
            if i == 0:
                # First dagger hits primary target
                results.append((target, damage_per_dagger))
            else:
                # Other daggers hit other enemies if possible
                for enemy in enemies:
                    if enemy != target and enemy.hp > 0:
                        results.append((enemy, damage_per_dagger))
                        break
        # Advance cadence
        run.blade_cadence = "greataxe"
    else:
        # Greataxe: 140% attack to primary target
        damage = int(run.hero.atk * 1.40)
        results.append((target, damage))
        # Advance cadence
        run.blade_cadence = "dagger"
    
    # Apply modifiers and skill effects
    # ... orbiting blades, crits, Blade Command, etc.
    
    return results
```

#### Add orbiting blades system:
```python
def update_orbiting_blades(run: RunState):
    """Update orbiting blades at end of round."""
    # Generate blades from crits, Hail of Knives, etc.
    run.orbiting_blades += blades_gained(run)
    
    # Cap at 4 (or increased by modifiers)
    run.orbiting_blades = min(run.orbiting_blades, 4)
    
    # Strike with Whirling Blades
    if run.whirling_blades_activated:
        for enemy in enemies:
            if enemy.hp > 0:
                damage = int(run.hero.atk * 0.25 * skill_level("whirling_blades"))
                enemy.hp -= damage
```

### 2.2 Duelist Simulation

**File:** `simulations/sim scripts/duelist_sim.py`

#### Add duelist mechanics:
```python
@dataclass
class DuelistState:
    """Duelist battle state."""
    focus: int = 0  # 0-6 max
    parry_chance: float = 0.15  # Base 15%
    riposte_chance: float = 0.15
    staggered_targets: Dict[str, int] = field(default_factory=dict)  # target_id -> turns remaining
    blinded_targets: Dict[str, int] = field(default_factory=dict)
    blade_dance_count: int = 0
    flurry_count: int = 0
```

#### Add duelist battle logic:
```python
def duelist_turn(run: RunState, rng: Random) -> List[Tuple[Enemy, int]]:
    """Duelist turn with parry/riposte/Flurry mechanics."""
    results = []
    
    # Check parry chance
    if rng.random() * 100 < run.hero.parry_chance:
        # Parry! Negate hit and riposte
        riposte_damage = int(run.hero.atk * 1.50 * skill_level("parry"))
        results.append((attacker, riposte_damage))
        run.focus += 1  # Focused Strike grants Focus on parry
        run.parry_chance = 0  # Reset parry for this turn
    
    # Normal attack (if not parried)
    damage, is_crit = hero_attack_damage(run, target, rng)
    
    # Check Flurry
    if rng.random() * 100 < flurry_chance():
        # Extra attack
        extra_damage = int(damage * 0.60)
        results.append((target, extra_damage))
        run.flurry_count += 1
        if run.flurry_count >= 3:
            run.flurry_count = 0
    
    # Check Blade Dance
    if rng.random() * 100 < blade_dance_chance():
        # Extra hit
        extra_hit_damage = int(damage * 0.60)
        run.blade_dance_count += 1
    
    # Apply Focus spending
    if run.focus >= 4 and skill_level("duelist_pledge") >= 3:
        # Perfect Strike!
        perfect_strike_damage = int(run.hero.atk * (1.0 + run.focus * 0.12))
        results.append((target, perfect_strike_damage))
        run.focus = 0
    
    return results
```

### 2.3 Summoner Simulation

**File:** `simulations/sim scripts/summoner_sim.py`

#### Add summoner mechanics:
```python
@dataclass
class SummonerState:
    """Summoner battle state."""
    active_summons: List[Summon] = field(default_factory=list)
    summon_rotation: List[str] = field(default_factory=list)
    summon_phase_count: int = 0
    rite_counter: int = 0
    max_active_summons: int = 3
```

#### Add summon data structure:
```python
@dataclass
class Summon:
    """Active summon."""
    summon_id: str  # "spirit_wolf", "spark_wisp", "healing_totem", etc.
    duration: int = 0  # Rounds remaining
    attack_pct: float = 0.0
    heal_pct: float = 0.0
    shield_pct: float = 0.0
    action_count: int = 0  # Actions this phase (max 4)
    creation_order: int = 0
```

#### Add summoner battle logic:
```python
def summoner_turn(run: RunState, enemies: List[Enemy], rng: Random):
    """Summoner turn — hero summons, then summons act."""
    
    # Hero Summon Action
    new_summon = summon_next_in_rotation(run)
    run.active_summons.append(new_summon)
    
    # Enforce max 3 active summons
    if len(run.active_summons) > run.max_active_summons:
        run.active_summons.pop(0)  # Remove oldest
    
    # Summon Phase: active summons act
    summoner_summon_phase(run, enemies, rng)
```

#### Add summon rotation:
```python
def summon_next_in_rotation(run: RunState) -> Summon:
    """Summon next summon in rotation."""
    if not run.summon_rotation:
        # No skills learned, use fallback Spirit Wolf
        return SpiritWolf(run.hero.atk)
    
    # Find first summon in rotation not yet summoned this battle
    for summon_id in run.summon_rotation:
        if is_summon_ready(summon_id, run):
            return create_summon(summon_id, run.hero.atk)
    
    # Rotation complete, start over
    return summon_next_in_rotation(run)
```

#### Add summon action logic:
```python
def summoner_summon_phase(run: RunState, enemies: List[Enemy], rng: Random):
    """Execute summon actions in order."""
    for i, summon in enumerate(run.active_summons):
        if summon.duration <= 0:
            continue
        
        # Each summon gets 4 actions max this phase
        if summon.action_count >= 4:
            continue
        
        if summon.summon_id == "spirit_wolf":
            # Attack first enemy
            damage = int(run.hero.atk * summon.attack_pct)
            for enemy in enemies:
                if enemy.hp > 0:
                    enemy.hp -= damage
                    break
            summon.action_count += 1
        elif summon.summon_id == "spark_wisp":
            # AoE damage
            damage = int(run.hero.atk * summon.attack_pct)
            for enemy in enemies:
                if enemy.hp > 0:
                    enemy.hp -= damage
            summon.action_count += 1
        elif summon.summon_id == "healing_totem":
            # Heal hero
            heal = int(run.hero.max_hp * summon.heal_pct)
            run.hero.hp = min(run.hero.max_hp, run.hero.hp + heal)
            summon.action_count += 1
        elif summon.summon_id == "stone_totem":
            # Shield hero
            shield = int(run.hero.max_hp * summon.shield_pct)
            run.hero.shield += shield
            summon.action_count += 1
```

---

## Phase 3: Integrate All Classes

### 3.1 Update Main Simulation Files

**File:** `simulations/sim scripts/first_run_sim.py`

**Add class selection:**
```python
def simulate_run(class_id: str, seed: int, max_turns: int = 2000, stage2: bool = False) -> Tuple[int, int, int, int, List[str]]:
    """Simulate a single run for any of 6 classes."""
    run = create_run(class_id, seed, stage2)
    
    # Class-specific initialization
    if class_id == "shadowblade":
        run.skills.append(SkillState(id="afterimage"))
    elif class_id == "spellweaver":
        run.skills.append(SkillState(id="buildup"))
    elif class_id == "paladin":
        run.skills.append(SkillState(id="barrier"))
    elif class_id == "blade_charmer":
        run.blade_charmer_state = BladeCharmerState()
        run.skills.append(SkillState(id="dagger_fan"))
    elif class_id == "duelist":
        run.duelist_state = DuelistState()
        run.skills.append(SkillState(id="precision"))
    elif class_id == "summoner":
        run.summoner_state = SummonerState()
        run.summon_rotation = ["call_spirit_wolf", "spark_wisp", "healing_totem", 
                                "stone_totem", "avatar_of_the_wild"]
        run.skills.append(SkillState(id="call_spirit_wolf"))
```

**Update combat dispatcher:**
```python
def fight(run: RunState, enemies: List[Enemy], rng: Random, ambush: bool = False) -> bool:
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
```

### 3.2 Update Progression Simulation

**File:** `simulations/sim scripts/progression_sim.py`

**Add class-specific progression:**
```python
def simulate_run_with_meta(
    class_id: str,
    seed: int,
    meta: MetaStats,
    max_turns: int = 2000,
    stage2: bool = False
) -> Tuple[int, int, int, int]:
    """Simulate run with meta stats for any of 6 classes."""
    run = create_run(class_id, seed, stage2)
    
    # Apply meta stats
    apply_meta_stats(run, meta, stage2)
    
    # Initialize class-specific battle state
    if class_id == "blade_charmer":
        run.blade_charmer_state = BladeCharmerState()
    elif class_id == "duelist":
        run.duelist_state = DuelistState()
    elif class_id == "summoner":
        run.summoner_state = SummonerState()
```

---

## Phase 4: Testing & Validation

### 4.1 Verification Tests

**File:** `simulations/test_class_balance.py`

```python
def test_class_balance():
    """Verify all 6 classes are balanced and functional."""
    
    # Test 1: All classes can complete a run
    for class_id in ["shadowblade", "spellweaver", "paladin", 
                     "blade_charmer", "duelist", "summoner"]:
        lap, essence, level, battles, _ = simulate_run(class_id, 42)
        assert lap > 0, f"{class_id} cannot complete any laps"
    
    # Test 2: Tier 1 gates work correctly
    assert check_tier1_gates("mirror", "shadowblade", 
                            {"afterimage": 3, "opportunity": 3}, 
                            {"mirror", "phantom"})
    
    # Test 3: Class-specific mechanics work
    run = create_run("summoner", 42)
    summon = summon_next_in_rotation(run)
    assert summon.duration > 0
    
    # Test 4: Balance comparison
    shadowblade = simulate_run("shadowblade", 42)
    duelist = simulate_run("duelist", 42)
    summoner = simulate_run("summoner", 42)
    
    # All classes should reach similar lap ranges
    assert abs(shadowblade[0] - duelist[0]) < 10
    assert abs(shadowblade[0] - summoner[0]) < 10
```

### 4.2 Balance Comparison

Run simulations for all 6 classes:
```bash
python3 first_run_sim.py --runs 1000 --class all
python3 progression_sim.py --class all --sims 30 --target-lap 14 --stage2
```

Expected output:
```
Class           Avg    Median  Mode    Min    Max
shadowblade     8.89   9       9       7      12
spellweaver    11.29  11      11      8      14
paladin        7.71   8       8       6      12
blade_charmer   ?      ?       ?       ?      ?
duelist        ?      ?       ?       ?      ?
summoner       ?      ?       ?       ?      ?
```

---

## Phase 5: Documentation

### 5.1 Update SIMULATION_GUIDE.md

Add sections for:
- New classes overview
- Tier 1 Gates system
- Class-specific battle mechanics
- New simulation files

### 5.2 Create Class Design Documents

```
simulations/class_design/
├── blade_charmer_simulation.md
├── duelist_simulation.md
├── summoner_simulation.md
└── tier1_gates.md
```

---

## Implementation Priority

| Phase | Task | Priority | Effort |
|-------|------|----------|--------|
| 1 | Add Tier 1 Gates system to existing classes | 🔴 High | 2 days |
| 1 | Verify/update Spellweaver battle effects | 🔴 High | 2 days |
| 1 | Verify/update Paladin battle effects | 🔴 High | 2 days |
| 2 | Add Blade Charmer simulation | 🟡 Medium | 5 days |
| 2 | Add Duelist simulation | 🟡 Medium | 5 days |
| 2 | Add Summoner simulation | 🟡 Medium | 7 days |
| 3 | Integrate all classes into main sims | 🟡 Medium | 3 days |
| 4 | Testing & balance validation | 🟢 Low | 3 days |
| 5 | Documentation | 🟢 Low | 2 days |

**Total:** ~3-4 weeks

---

## Files to Create/Modify

### New Files
- `simulations/sim scripts/blade_charmer_sim.py`
- `simulations/sim scripts/duelist_sim.py`
- `simulations/sim scripts/summoner_sim.py`
- `simulations/class_design/` (directory)
- `simulations/test_class_balance.py`

### Modified Files
- `simulations/sim scripts/first_run_sim.py`
- `simulations/sim scripts/progression_sim.py`
- `simulations/SIMULATION_GUIDE.md`
- `simulations/balance-findings.md`

---

## Success Criteria

✅ All 6 classes can be simulated  
✅ Tier 1 Gates system implemented  
✅ Class-specific battle mechanics accurate  
✅ Balance comparable across all classes  
✅ Documentation complete  
✅ Tests passing

---

## Notes

- **Blade Charmer:** High DPS, orbiting blades resource, alternating cadence
- **Duelist:** Focus/parry/riposte mechanics, empty off-hand, multi-hit chains
- **Summoner:** No direct attacks, summon rotation, autonomous allies, max 3 active
- **Tier 1 Gates:** Prevents offering Tier 2/3 skills until prerequisites met
- **Balance:** All classes should have similar lap ranges to prevent any one class dominating