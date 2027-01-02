# Spellweaver Combat Visual Effects Integration Plan

**Class:** Spellweaver (Intellect)  
**File Created:** `Assets/Scripts/RogueBoard/SpellweaverVisuals.cs`  
**Status:** Draft Design Document

## Overview

This document outlines the integration of visual effects in combat for the Spellweaver class. The Spellweaver builds arcane stacks and unleashes lightning, fire, and frost spells. Visual feedback is crucial for communicating:
- Arcane stack buildup
- Elemental spell types and chain effects
- Status effects applied to enemies
- Shield mechanics
- Explosion and burst damage

## Architecture

### Files Modified/Created

| File | Purpose |
|------|---------|
| `SpellweaverVisuals.cs` (new) | Core visual effects system for Spellweaver |
| `EffectsRegistry.cs` | Add Spellweaver-specific effect definitions |
| `BattleStage.cs` | Integrate SpellweaverVisuals into battle rendering |
| `SpellweaverBattle.cs` | Call visual effects from combat logic |
| `SpellweaverTier23.cs` | Call visual effects from Tier 2/3 skill triggers |

### Integration Points

1. **Battle Lifecycle Hooks**
   - `SpellweaverStartBattle()` - Reset visual state
   - Battle end/clear - Clean up all effects

2. **Combat Event Hooks**
   - Stack changes - Arcane glow update
   - Spell casting - Lightning, fireball, frost nova effects
   - Enemy hits - Sparks and damage text
   - Enemy deaths - Explosion effects (especially for Burn)
   - Shield gain - Shield glow effect
   - Control effects - Elemental marks

## Visual Effects System

### 1. Arcane Stack Glow

**Trigger:** `ArcaneStacksChanged(int newStacks)`  
**Visual:** Pulsing purple aura around hero  
**Properties:**
- Color: Purple (`0.55, 0.4, 1`)
- Intensity scales with stack count (0.5f + stacks × 0.05f)
- Pulsing animation: 0.5f base + 0.3f sin wave
- Lifetime: 1.2 seconds

**Purpose:** Communicates current stack count and buildup progress.

### 2. Chain Lightning Bolts

**Trigger:** `ChainLightningCasting(int enemyIndex, int jumps)`  
**Visual:** Bolt sprites flying between enemies with arcs  
**Properties:**
- Flight time: 0.12 seconds
- Arc height: 24 pixels
- Color: Cyan-white (`0.85, 0.9, 1`)
- Fades during flight

**Purpose:** Shows chain damage propagation across enemies.

### 3. Fireball Projectile & Explosion

**Trigger:** `FireballCasting(int enemyIndex)`  
**Visual:** 
- Projectile: Orange fireball sprite flying to target
- Explosion: Orange burst at impact with particle effects

**Properties:**
- Flight time: 0.15 seconds
- Arc height: 32 pixels
- Projectile color: Orange (`1, 0.6, 0.2`)
- Explosion color: Brighter orange (`1, 0.6, 0.2`)
- Explosion particles: 16 random-direction fire particles

**Purpose:** Communicates direct damage spells and area impact.

### 4. Frost Nova Burst

**Trigger:** `FrostNovaCasting()`  
**Visual:**
- Central burst sprite at hero position
- 12 radiating frost particles

**Properties:**
- Lifetime: 1.5 seconds
- Color: Cyan (`0.5, 0.9, 1`)
- Particles: 12 outward-moving frost sprites

**Purpose:** Shows the AOE freeze effect on all enemies.

### 5. Burn Death Explosions

**Trigger:** `BurnDeath(Enemy enemy)`  
**Visual:**
- Explosion at enemy position
- 16 fire particles radiating outward

**Properties:**
- Lifetime: 0.6 seconds
- Color: Bright orange (`1.1, 0.7, 0.3`)
- Particles: Fast-moving fire sprites

**Purpose:** Visual feedback for Conflagration/Cinderstorm chain damage.

### 6. Arcane Shield Glow

**Trigger:** `ShieldGained()`  
**Visual:** Blue shield aura around hero  
**Properties:**
- Lifetime: 1.0 second
- Color: Blue (`0.35, 0.78, 1`)
- Pulsing animation similar to stack glow

**Purpose:** Communicates defensive protection.

### 7. Elemental Marks

**Trigger:** `ElementalMarkApplied(Enemy enemy, Type type)`  
**Visual:** Small icon above enemy head  
**Properties:**
- Position: 60 pixels above enemy
- Size: 32x32 pixels
- Duration: 3 seconds (visual only, matches in-game duration)
- Three types:
  - **Fire (Burning):** Orange (`1, 0.5, 0.1`)
  - **Frost (Chilled):** Cyan (`0.5, 0.9, 1`)
  - **Lightning (Shocked):** Yellow (`0.95, 0.85, 0.25`)

**Purpose:** Shows which element is currently affecting an enemy.

### 8. Damage Sparks

**Trigger:** `Spark(float x, float height)` (existing, shared)  
**Visual:** 7 yellow streaks radiating from hit location  
**Purpose:** Critical hit or impact feedback (already exists).

### 9. Damage Text Popups

**Trigger:** `Popup(string word, float x, float y, bool crit)` (existing, shared)  
**Visual:** Text floating upward and fading  
**Purpose:** Damage/healing numbers (already exists).

## Spellweaver Tier 2/3 Skill Visual Effects

### Fireball Chain (Cinderstorm)
- **Effect:** All enemies hit with smaller fireballs
- **Visual:** Call `FireballCasting()` for each additional enemy
- **Burn Damage Multiplier:** No direct visual, but explosions are more prominent

### Chain Lightning Multi-Target
- **Effect:** More enemies struck per chain
- **Visual:** Already handled by `ChainLightningCasting()` with jump count

### Frost Nova AoE
- **Effect:** All enemies frozen
- **Visual:** `FrostNovaCasting()` already handles all enemies

### Elemental Attunement
- **Effect:** First spell gets elemental mark
- **Visual:** Call `ElementalMarkApplied()` after spell hits
- **Damage Bonus:** No direct visual (handled by damage number)

### Prismatic Infusion
- **Effect:** Random elemental marks every 2-3 attacks
- **Visual:** Call `ElementalMarkApplied()` with random type
- **Mark Duration:** 2-3 turns (visual matches)

### Burning Inferno / Conflagration / Cinderstorm
- **Effect:** Enemies on fire
- **Visual:** 
  - When enemy dies while burning: `BurnDeath()`
  - Explosion size and particle count could scale with burn duration
- **Burn Damage:** No direct visual (handled by health bar and damage number)

### Shocked (Lightning Mark)
- **Effect:** +10% spell damage taken
- **Visual:** Lightning mark above enemy
- **Spell Damage Bonus:** No direct visual

### Chilled (Frost Mark)
- **Effect:** Reduced damage output
- **Visual:** Frost mark above enemy
- **Damage Reduction:** No direct visual

### Mana Burn
- **Effect:** Target takes extra spell damage
- **Visual:** Could add a special "mana drain" mark
- **Spell Damage Increase:** No direct visual

### Explosive Rune
- **Effect:** Brand explodes on death or duration end
- **Visual:** Call `BurnDeath()` when it detonates
- **Splash Damage:** Already handled by explosion

### Frostbite (from Frost Nova)
- **Effect:** Ongoing damage and miss chance
- **Visual:** Could add a subtle frost aura around affected enemies
- **Miss Bonus:** No direct visual (handled by combat log)

### Reactive Ward
- **Effect:** Shield absorbs damage, counter-attacks
- **Visual:** Shield glow + small lightning bolt from attacker to hero
- **Counter Damage:** Could add damage popup on shield

### Stormwell
- **Effect:** Chain Lightning grants shield and stacks
- **Visual:** Shield glow after chain lightning completes
- **Stack Gain:** Arcane glow update

### Glacial Aegis
- **Effect:** Shield absorbs damage, chills attacker
- **Visual:** Shield glow + frost mark on attacker
- **Chill Duration:** Visual mark matches game duration

### Aetherflow
- **Effect:** Healing grants stacks, overheal becomes shield
- **Visual:** 
  - Healing: Existing heal particles
  - Stack gain: Arcane glow update
  - Overheal shield: Shield glow

### Time Slip
- **Effect:** Extra attacks every 2-3 rounds
- **Visual:** Small clock/timer icon above hero before extra attack
- **Stack Gain:** Arcane glow update

### Arcane Ritual
- **Effect:** Periodic auto-casts
- **Visual:** Small lightning/fire sprites at round start
- **No Player Control:** Could have subtle pulse effect

### Simulacrum
- **Effect:** Spells repeat
- **Visual:** Second instance of spell effect at reduced opacity
- **Repeat Opacity:** 50-75% based on rank

### Arcane Singularity
- **Effect:** Periodic stack discharge
- **Visual:** Large explosion at hero position, then particles to all enemies
- **Discharge Effect:** Could use expanded version of explosion
- **Stack Regain:** Arcane glow update (half stacks)

### Blood of the Arcane
- **Effect:** First spell costs HP but grants stacks
- **Visual:** 
  - HP Cost: Red pulse on hero
  - Stack Gain: Arcane glow update
- **Spell Bonus:** Arcane glow intensity

### Elemental Harmony
- **Effect:** All three elements active = spell repeats
- **Visual:** Rainbow aura when all marks present
- **Stack Gain:** Rainbow stack counter above hero

### Phoenix Rebirth
- **Effect:** Survive lethal damage
- **Visual:** Phoenix burst animation when triggered
- **Revive Effect:** Golden glow around hero
- **Damage to Enemies:** Fire explosion on all enemies

### Time Stop
- **Effect:** Enemies skip action, hero attacks faster
- **Visual:** 
  - Enemy skip: "pause" icon or freeze effect
  - Hero bonus: Speed lines or faster spark effects
- **Damage Bonus:** Larger damage numbers

### Mimicry
- **Effect:** Copy enemy trait
- **Visual:** Small icon showing copied trait (boss/attack/regen/pierce/default)
- **Trait Icons:**
  - Boss: Skull icon
  - Multi-hit: Double sword icon
  - Regen: Heart icon
  - Pierce: Dagger icon
  - Default: Star icon

## Implementation Details

### Effect Object Pools

To optimize performance, consider implementing object pooling:
- `LightningBolt` objects
- `Fireball` objects  
- `Explosion` objects
- `FrostParticle` objects
- `FireParticle` objects

### Sprite Generation

All sprites are procedurally generated as pixel art:
- `PixelSprite(width, height, alphaAt)` function
- Simple gradient/gradient-circle patterns
- Can be replaced with actual PNG sprites later

### Canvas Hierarchy

```
Canvas
├── SpellweaverVisuals (parent)
│   ├── Arcane Stack Glow
│   ├── Lightning Bolts (dynamic)
│   ├── Fireballs (dynamic)
│   ├── Frost Nova (dynamic)
│   ├── Explosions (dynamic)
│   ├── Shield Glow (dynamic)
│   ├── Elemental Marks (dynamic)
│   ├── Sparks (dynamic)
│   └── Popups (dynamic)
└── BattleStage
    ├── Hero
    └── Enemies
```

### Tick Loop

The `Tick(float deltaTime)` method updates all effects every frame:
- Arcane glow pulse animation
- Projectile flight interpolation
- Particle movement and fading
- Cleanup of expired effects
- Alpha-based destruction

## Code Integration Steps

### Step 1: Add Visuals Instance to Battle

In `SpellweaverBattle.cs`:
```csharp
void SpellweaverStartBattle()
{
    if (!IsSpellweaver) return;
    // ... existing code ...
    swVisuals = new SpellweaverVisuals(stageRoot, hero);
}

void EndBattle()
{
    // ... existing code ...
    swVisuals?.Clear();
    swVisuals = null;
}
```

### Step 2: Wire Up Stack Changes

In `SpellweaverBattle.cs`:
```csharp
void GainStacks(int amount)
{
    if (!Has(Skills.Buildup)) return;
    // ... existing code ...
    swVisuals?.ArcaneStacksChanged(stacks);
}
```

### Step 3: Wire Up Spell Casting

In `SpellweaverBattle.cs`:
```csharp
void Fireball(Enemy target)
{
    SwCastFireball(target, 1f, "Fireball", true);
    swVisuals?.FireballCasting(targetIndex);
}

void ChainLightning()
{
    SwCastChainLightning(1f, "Chain Lightning", true);
    swVisuals?.ChainLightningCasting(firstEnemyIndex, jumps);
}

void FrostNova()
{
    // ... existing code ...
    swVisuals?.FrostNovaCasting();
}
```

### Step 4: Wire Up Enemy Events

In `SpellweaverBattle.cs`:
```csharp
void EnemyDeath(int enemyIndex)
{
    // ... existing code ...
    if (IsSpellweaver && target.burnTurns > 0)
        swVisuals?.BurnDeath(target);
}

void ApplyShock(Enemy enemy, int turns)
{
    // ... existing code ...
    swVisuals?.ElementalMarkApplied(enemy, SpellweaverVisuals.Type.Lightning);
}

void ApplyBurn(Enemy enemy, int turns)
{
    // ... existing code ...
    swVisuals?.ElementalMarkApplied(enemy, SpellweaverVisuals.Type.Fire);
}

void ApplyChill(Enemy enemy, int turns)
{
    // ... existing code ...
    swVisuals?.ElementalMarkApplied(enemy, SpellweaverVisuals.Type.Frost);
}
```

### Step 5: Shield Effects

In `SpellweaverBattle.cs`:
```csharp
void AddShieldAmount(int amount)
{
    // ... existing code ...
    if (IsSpellweaver)
        swVisuals?.ShieldGained();
}
```

### Step 6: Update BattleStage

In `BattleStage.cs`:
```csharp
public void SpawnEnemies(List<string> names)
{
    Clear();
    // ... existing code ...
    swVisuals?.OnEnemiesSpawned(enemies);
}

public void SetEnemyDefeated(int enemyIndex)
{
    // ... existing code ...
    swVisuals?.OnEnemyDefeated(enemyIndex);
}
```

### Step 7: Add to EffectsRegistry

In `EffectsRegistry.cs`, add Spellweaver-specific effects if needed:
```csharp
public const string ElementalMark = "elemental_mark", HarmonyStacks = "harmony_stacks";
```

## Testing Checklist

- [ ] Arcane stack glow appears and pulses correctly
- [ ] Lightning bolts chain between enemies with proper arcs
- [ ] Fireball projectile flies to target and explodes
- [ ] Frost nova burst and particles radiate correctly
- [ ] Burn death explosions trigger on burning enemy deaths
- [ ] Shield glow appears when shield is gained
- [ ] Elemental marks appear above enemy heads
- [ ] All visual effects fade out smoothly
- [ ] Effects are cleaned up between battles
- [ ] No memory leaks from uncollected objects
- [ ] Performance is acceptable at high game speeds

## Future Enhancements

1. **Sound Effects**
   - Lightning crackle
   - Fireball whoosh
   - Frost nova chime
   - Explosion booms

2. **Particle Systems**
   - More complex fire particles
   - Ice crystal formations
   - Lightning spark trails

3. **Screen Effects**
   - Flash on critical hits
   - Color tint for elemental damage
   - Shake on explosions

4. **UI Enhancements**
   - Stack counter above hero
   - Elemental timer on marks
   - Shield percentage indicator

5. **Tier 3 Specific Visuals**
   - Phoenix burst animation
   - Time stop pause effect
   - Mimicry trait icons
   - Harmony rainbow aura

## Notes

- All timing values are in real seconds (affected by `Time.timeScale`)
- Sprite sizes are in pixels at game resolution
- Effects use `CanvasRenderer.SetAlpha()` for smooth fading
- Particle lifetimes are shorter than parent effects
- Visual effects do not affect game logic (separation of concerns)
- Object pooling can be added for performance optimization

## References

- `BladeVisuals.cs` - Similar implementation for Shadowblade
- `BattleStage.cs` - Main battle rendering
- `EffectsRegistry.cs` - Effect definitions
- `SpellweaverBattle.cs` - Spellweaver combat logic
- `SpellweaverTier23.cs` - Tier 2/3 skill logic