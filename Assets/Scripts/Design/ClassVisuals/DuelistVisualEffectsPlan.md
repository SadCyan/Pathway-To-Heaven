# Duelist Visual Effects Integration Plan

**Class**: Duelist (Agility)  
**Document Type**: Visual Effects Implementation Plan  
**Date**: 2027-01-01  
**Status**: Planning Phase

---

## Table of Contents

1. [Core Visual Identity](#core-visual-identity)
2. [Architecture Overview](#architecture-overview)
3. [Visual Effect Categories](#visual-effect-categories)
4. [Implementation Approach](#implementation-approach)
5. [Asset Design Guidelines](#asset-design-guidelines)
6. [Integration Workflow](#integration-workflow)
7. [Example Code Integration](#example-code-integration)
8. [Files to Create](#files-to-create)
9. [Priority Order](#priority-order)
10. [Testing Checklist](#testing-checklist)

---

## Core Visual Identity

> "A single slender sword, an empty off-hand, and absolute confidence. The Duelist reads the enemy, parries blows, answers with ripostes, turns crits into tempo, and cashes Focus into a Perfect Strike."

**Visual Themes:**
- **Precision**: Sharp, clean lines; minimal, elegant symbols
- **Grace**: Flowing, smooth motion; swift but controlled strikes
- **Confidence**: Bold flourishes; golden accents on critical moments
- **Empty Off-Hand**: No shield or secondary weapon; subtle accent to emphasize the fantasy

**Color Palette:**
| Color | RGB | Usage |
|-------|-----|-------|
| **Duelist Gold** | `1.0, 0.8, 0.5` | Focus, critical hits, precision effects |
| **Crimson Red** | `0.9, 0.3, 0.35` | Damage, execution, Sundering Blades |
| **Deep Purple** | `0.5, 0.3, 0.8` | Blinding Dance, magical effects |
| **White/Silver** | `0.9, 0.9, 0.95` | Flow, purity, defensive effects |
| **Pale Pink** | `0.9, 0.5, 0.55` | Duelist Shred (defense shred) |

---

## Architecture Overview

### Existing Patterns to Follow

The implementation follows established patterns in the codebase:

1. **`BladeVisuals.cs`** - Conjured weapon orbit system
2. **`EffectsRegistry.cs`** - Effect definitions and icons
3. **`BuffsPanel.cs`** - Status effect display UI
4. **`GameController.cs`** - Combat log processing and visual dispatch
5. **`Combat.cs::Damage()`** - Attack recording with `blade` parameter

### Architecture Flow

```
┌─────────────────────────────────────────────────────────────────┐
│  DuelistBattle.cs                                               │
│  (Calls Damage() with duelistVisual parameter)                │
└─────────────────────────────────────────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────────┐
│  Combat.cs::Damage()                                            │
│  (Records attack in combat log with visual metadata)           │
└─────────────────────────────────────────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────────┐
│  GameController.cs                                              │
│  (Processes log entries, dispatches to BattleStage)            │
└─────────────────────────────────────────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────────┐
│  BattleStage.cs                                                 │
│  (Calls Attack/BladeVisuals for visual effects)                │
└─────────────────────────────────────────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────────┐
│  BattleStage.cs::Attack() / BladeVisuals.cs                     │
│  (Renders visual effects)                                       │
└─────────────────────────────────────────────────────────────────┘
```

### New Components

```
Assets/Scripts/Design/ClassVisuals/
├── DuelistVisualEffectsPlan.md (this document)

Assets/Scripts/RogueBoard/
├── DuelistVisual.cs (enum for visual types - similar to BladeVisual)
└── DuelistBattle.cs (modified to pass duelistVisual parameter)

Assets/Resources/Duelist/
├── [All effect sprites]
└── [Meta files]
```

### Key Differences from BladeCharmer

The BladeCharmer uses a `blade` parameter in `Damage()` calls:
```csharp
Damage(target, dmg, n => $"Orbiting blade hits {target.name} for {n}.", 
       StrikeKind.Hit, crit: crit, blade: BladeVisual.Sword);
```

The Duelist will follow the same pattern with a `duelistVisual` parameter.

---

## Visual Effect Categories

### A. Attack Animations (Core Combat)

| Effect | Visual Description | Asset File | Trigger |
|--------|-------------------|------------|---------|
| **Basic Attack** | Quick, precise slash motion - thin, elegant swipe | `duelist_basic_attack.png` | Every attack |
| **Perfect Strike** | Grand, confident flourish - sword extends outward with golden accent | `duelist_perfect_strike.png` | `DuelistsPledge` active |
| **Flurry** | Rapid succession of 3-4 quick slashes in different directions | `duelist_flurry.png` | `Flurry` skill active |
| **Blade Dance** | Elegant spinning motion with blade trails | `duelist_blade_dance.png` | `BladeDance` skill active |
| **Vital Flow** | Smooth, flowing motion with slight afterglow | `duelist_vital_flow.png` | `VitalFlow` skill active |

### B. Status Effects (Debuffs)

| Effect | Visual Description | Asset File | Trigger |
|--------|-------------------|------------|---------|
| **Sundering Blades** | Red, jagged shards orbiting the target | `duelist_shred.png` | `SunderingBlades` skill |
| **Blinding Dance** | Purple/indigo mist or blindness icon overlay | `duelist_blind.png` | `BlindingDance` skill |
| **Stagger** | Slow-motion visual distortion or red haze | `duelist_stagger.png` | `Stagger` effect |

### C. Status Effects (Buffs)

| Effect | Visual Description | Asset File | Trigger |
|--------|-------------------|------------|---------|
| **Flow Stacks** | Golden rings around hero, increasing with stacks (max 5-8) | `duelist_flow.png` | `FlowingSteel`, `EndlessTempest` |
| **Focus** | Concentric rings or glowing focus points | `duelist_focus.png` | `FocusedStrike` |
| **Focused Strike** | Glowing accent on weapon | `duelist_focused_strike.png` | `FocusedStrike` active |
| **Lethal Precision** | Sharp, precise golden line through weapon | `duelist_lethal_precision.png` | `LethalPrecision` active |
| **Grandmaster's Poise** | Shield icon with elegant flourish | `duelist_grandmasters_poise.png` | `GrandmastersPoise` active |
| **Coup de Grace** | Elegant crosshair or mark on target | `duelist_coup_de_grace.png` | `CoupDeGrace` active |
| **Last Stand** | Shield icon with golden aura | `duelist_last_stand.png` | `LastStand` active |
| **Vital Flow (Heal)** | Green/white healing glow | `duelist_vital_flow_heal.png` | `VitalFlow` heal trigger |

### D. Special Effects

| Effect | Visual Description | Asset File | Trigger |
|--------|-------------------|------------|---------|
| **Execution** | Red X or execution mark | `duelist_execution.png` | `DuelistsVerdict` execution |
| **Vital Point Hit** | Pulsing red mark on target | `duelist_vital_point.png` | `VitalPoint` hit |
| **Piercing Crescendo** | Arrow or streak indicator | `duelist_piercing_crescendo.png` | `PiercingCrescendo` trigger |
| **Opening Gambit** | Gambit icon or star mark | `duelist_opening_gambit.png` | `OpeningGambit` trigger |
| **Last Argument** | Shield/argument mark | `duelist_last_argument.png` | `LastArgument` heal |

---

## Implementation Approach

### A. DuelistVisual Enum

```csharp
// Similar to BladeVisual.cs
public static class DuelistVisual
{
    public const string 
        Basic = "basic",
        Perfect = "perfect",
        Flurry = "flurry",
        BladeDance = "bladedance",
        VitalFlow = "vitalflow",
        Sundering = "sundering",
        Blind = "blind",
        Stagger = "stagger",
        Flow = "flow",
        Focus = "focus",
        FocusedStrike = "focusedstrike",
        LethalPrecision = "lethalprecision",
        GrandmastersPoise = "grandmasterspoise",
        CoupDeGrace = "coupdegrace",
        LastStand = "laststand",
        VitalFlowHeal = "vitalflowheal",
        Execution = "execution",
        VitalPoint = "vitalpoint",
        PiercingCrescendo = "piercingcrescendo",
        OpeningGambit = "openinggambit",
        LastArgument = "lastargument";
}
```

### B. Damage Method Enhancement

The `Combat.cs::Damage()` method already accepts a `blade` parameter. We need to:

1. Add support for `duelistVisual` parameter
2. Update `BattleStage` to handle Duelist visuals
3. Update `DuelistBattle.cs` to pass the appropriate visual

### C. Integration Points in DuelistBattle.cs

Add visual effect calls at these key moments:

1. **`DuelistBeforeAttack()`** - Queue attack animation based on skill
2. **`DuelistAfterLandedAttack()`** - Trigger landing effects
3. **`OnDuelistExtraHit()`** - Honor strike effect
4. **`AddDuelistFocus()`** - Focus stack visual update
5. **`AddDuelistFlow()`** - Flow stack visual update
6. **Crit events** - Special crit visual
7. **`DuelistRoundStart()`** - Perfect Strike preparation

---

## Asset Design Guidelines

### Weapon Design
- **Style**: Thin, elegant slender sword (reference: `Assets/Resources/Blades/conjured_sword.png`)
- **Size**: Smaller than Brute's weapon, similar to Rogue's dagger
- **Motion**: Quick, precise, graceful strikes
- **No off-hand**: Empty space or subtle accent to emphasize the fantasy

### Art Style
- **Symbols**: Minimalist, elegant lines and flourishes
- **Motion Lines**: Subtle trails to indicate speed and direction
- **Impact Frames**: Brief flash or sparkle on landing
- **No Overkill**: Effects should be elegant, not flashy or over-the-top

### Icon Sizes
- **Status Icons**: 64x64 pixels (matches existing `BuffsPanel`)
- **Attack Sprites**: 128x128 pixels
- **Orbital Effects**: 48x48 pixels (smaller for orbiting)

### Animation Considerations
- **Orbit Speed**: 1.3 radians per second (reference: `BladeVisuals.OrbitSpeed`)
- **Spawn Time**: 0.25 seconds for attack visuals
- **Land Fade**: 0.2 seconds for attack impact fade
- **Flight Time**: 0.12 seconds for projectile effects
- **Return Delay**: 0.25 seconds for orbital effect reappearance

---

## Integration Workflow

### Phase 1: Core Infrastructure

1. **Create `DuelistVisual.cs`**
   - Enum for visual types
   - Sprite cache management
   - Color palette definitions

2. **Create Asset Folder Structure**
   - `Assets/Resources/Duelist/`
   - Add placeholder sprites or create simple test assets

3. **Modify `Combat.cs::Damage()`**
   - Add support for `duelistVisual` parameter
   - Pass it through to combat log

4. **Update `GameController.cs`**
   - Handle `duelistVisual` in combat log processing
   - Dispatch to appropriate `BattleStage` method

5. **Modify `BattleStage.cs::Attack()`**
   - Add Duelist-specific visual handling
   - Integrate with sprite system

6. **Test Integration**
   - Verify basic attack shows visual feedback
   - Check no performance issues

### Phase 2: Status Effects

1. **Implement Buff/Debuff Icon System**
   - Integrate with existing `BuffsPanel`
   - Add custom icons for Duelist-specific effects

2. **Add Stack Counters**
   - Flow stacks (max 5-8)
   - Focus stacks (max 6)
   - Visual increment/decrement animations

3. **Create Orbital Effect**
   - Sundering Blades orbit system
   - Reference `BladeVisuals.cs` orbit mechanics
   - Smooth continuous rotation

4. **Status Gain/Loss Feedback**
   - Visual flash when status applied
   - Fade out when status expires
   - Counter updates in UI

### Phase 3: Special Effects

1. **Perfect Strike Flourish**
   - Grand animation with golden accent
   - Triggered by `DuelistsPledge`
   - Distinct from basic attack

2. **Flurry Animation**
   - Rapid succession of 3-4 slashes
   - Slightly faster than basic attack
   - Chain effect visual

3. **Execution Visual**
   - Red X or execution mark on target
   - Triggered by `DuelistsVerdict`
   - Accompanying text feedback

4. **Vital Point Pulsing**
   - Pulsing red mark on target
   - Sync with `VitalPoint` skill trigger
   - Subtle but noticeable

5. **Crit Accent Effects**
   - Golden sparkle on critical hit
   - Scale with `duCritDamageStacks`
   - Optional particle system integration

### Phase 4: Polish

1. **Particle Effects (Optional)**
   - Gold sparkles for Focus
   - Red shards for Sundering Blades
   - Purple mist for Blinding Dance

2. **Screen Shake**
   - Heavy attacks (Perfect Strike, Flurry)
   - Critical hits
   - Subtle for basic attacks

3. **Flash/Overlays**
   - Brief white flash on crit
   - Red tint on execution
   - Purple tint on blind

4. **Sound Integration Points**
   - Mark where sound effects would trigger
   - Sync with visual events

---

## Example Code Integration

### 1. Create DuelistVisual.cs

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace RogueBoard
{
    // The visual effect a Duelist attack has. Art: Assets/Resources/Duelist/duelist_<kind>.png
    public static class DuelistVisual
    {
        public const string 
            Basic = "basic",
            Perfect = "perfect",
            Flurry = "flurry",
            BladeDance = "bladedance",
            VitalFlow = "vitalflow",
            Sundering = "sundering",
            Blind = "blind",
            Stagger = "stagger",
            Flow = "flow",
            Focus = "focus",
            FocusedStrike = "focusedstrike",
            LethalPrecision = "lethalprecision",
            GrandmastersPoise = "grandmasterspoise",
            CoupDeGrace = "coupdegrace",
            LastStand = "laststand",
            VitalFlowHeal = "vitalflowheal",
            Execution = "execution",
            VitalPoint = "vitalpoint",
            PiercingCrescendo = "piercingcrescendo",
            OpeningGambit = "openinggambit",
            LastArgument = "lastargument";
    }
}
```

### 2. Modify Combat.cs::Damage()

```csharp
int Damage(Enemy target, int amount, Func<int, string> line, StrikeKind kind, 
    bool splash = false, bool crit = false, string tag = null, 
    bool fromHeroAttack = false, string blade = null, string duelistVisual = null)
{
    // ... existing code ...
    
    // Add duelistVisual to combat log entry
    if (duelistVisual != null)
    {
        line += $" [{duelistVisual}]";
    }
    
    // ... rest of existing code ...
}
```

### 3. Update DuelistBattle.cs - Basic Attack

```csharp
void DuelistBeforeAttack(Enemy target, bool firstAttack, bool swing, ref float power, ref bool canMiss, ref float bonus)
{
    if (!IsDuelist) return;
    
    // Determine which visual to use
    string duelistVisual = "basic";
    if (Has(Skills.Flurry) && duFlurryThisTurn > 0)
        duelistVisual = "flurry";
    if (duPerfectStrikeArmed)
        duelistVisual = "perfect";
    if (Has(Skills.BladeDance) && duExtraHitsThisTurn > 0)
        duelistVisual = "bladedance";
    
    // Pass to Damage() call
    // This will be added to the damage() method signature
    Attack(target, power, false, false, duelistVisual: duelistVisual);
}
```

### 4. Update DuelistBattle.cs - Perfect Strike

```csharp
if (swing && duPerfectStrikeArmed)
{
    int spent = Has(Skills.PledgeMastery) ? duFocus / 2 : duFocus;
    ConsumeDuelistFocus(spent);
    duPerfectStrikeArmed = false;
    duPerfectStrikePendingConsume = false;
    
    // Perfect Strike visual is handled by the Damage() call
    // with duelistVisual = "perfect"
}
```

### 5. Sundering Blades (orbital effect)

```csharp
void AddDuelistShred(Enemy target, int duration)
{
    // ... existing logic ...
    target.duelistDefenseShredPct = Math.Min(maxShred, target.duelistDefenseShredPct + shred);
    
    // Add visual effect
    log.Add($"Sundering Blades shreds {target.name}'s defense by {shred}%.", 
            new Strike { duelistVisual: "sundering" });
}
```

---

## Files to Create

### C# Scripts

| File Path | Purpose |
|-----------|---------|
| `Assets/Scripts/RogueBoard/DuelistVisual.cs` | Enum for visual types (similar to BladeVisual) |
| `Assets/Scripts/RogueBoard/DuelistEffectIcons.cs` (optional) | Helper class for icon management and UI updates |

### Image Assets (in `Assets/Resources/Duelist/`)

#### Attack Sprites
| File | Resolution |
|------|------------|
| `duelist_basic_attack.png` | 128x128 |
| `duelist_perfect_strike.png` | 128x128 |
| `duelist_flurry.png` | 128x128 |
| `duelist_blade_dance.png` | 128x128 |
| `duelist_vital_flow.png` | 128x128 |

#### Status Effect Icons
| File | Resolution |
|------|------------|
| `duelist_shred.png` | 64x64 |
| `duelist_blind.png` | 64x64 |
| `duelist_stagger.png` | 64x64 |
| `duelist_flow.png` | 64x64 |
| `duelist_focus.png` | 64x64 |
| `duelist_focused_strike.png` | 64x64 |
| `duelist_lethal_precision.png` | 64x64 |
| `duelist_grandmasters_poise.png` | 64x64 |
| `duelist_coup_de_grace.png` | 64x64 |
| `duelist_last_stand.png` | 64x64 |
| `duelist_vital_flow_heal.png` | 64x64 |

#### Special Effects
| File | Resolution |
|------|------------|
| `duelist_execution.png` | 64x64 |
| `duelist_vital_point.png` | 64x64 |
| `duelist_piercing_crescendo.png` | 64x64 |
| `duelist_opening_gambit.png` | 64x64 |
| `duelist_last_argument.png` | 64x64 |

**Note**: Each `.png` file needs a corresponding `.meta` file for Unity integration.

---

## Priority Order

### High Priority (Core Combat)

1. **Basic attack visual**
   - Essential combat feedback
   - Foundation for all other visuals

2. **Crit accent**
   - Core Duelist identity (crit-focused class)
   - Visual feedback for key mechanic

3. **Status effect icons**
   - Focus and Flow counters
   - Required for class gameplay understanding

4. **Combat log text color**
   - Readability of combat events
   - Consistent with existing UI patterns

### Medium Priority (Enhancement)

5. **Perfect Strike flourish**
   - Major class ability visual
   - Defines the "Perfect Strike" fantasy

6. **Flurry animation**
   - Multi-hit visual feedback
   - Enhances combat flow

7. **Sundering Blades (orbital effect)**
   - Persistent debuff visual
   - Matches existing `BladeVisuals` pattern

8. **Blinding Dance visual**
   - Status effect clarity
   - Purple mist/overlay

### Low Priority (Polish)

9. **Execution visual**
   - Special case effect
   - Nice to have

10. **Vital Point pulsing**
    - Target highlight
    - Subtle enhancement

11. **All other special effect icons**
    - Tier 2/3 specific effects
    - Can be added as needed

12. **Particle effects**
    - Optional enhancement
    - Performance consideration

13. **Screen shake**
    - Optional impact feedback
    - Can be added later

14. **Advanced animations**
    - Complex motion sequences
    - Future enhancement

---

## Testing Checklist

### Core Functionality
- [ ] Basic attack shows visual feedback
- [ ] Crits have accent visual
- [ ] Status effects display correctly in buff/debuff panels
- [ ] Orbital effects (Sundering Blades) orbit smoothly
- [ ] Perfect Strike has distinct visual
- [ ] Flurry shows rapid succession
- [ ] Combat log shows colored text for effects

### Integration Testing
- [ ] Visuals work with all Tier 2 skills
- [ ] Visuals work with all Tier 3 skills
- [ ] Visuals work with `DuelistsPledge`
- [ ] Visuals work with `DuelistsHonor` (extra hit)
- [ ] Visuals work with `DuelistsVerdict` (execution)
- [ ] Visuals work with all Focus-spending skills

### Performance Testing
- [ ] No lag during combat with multiple effects active
- [ ] Orbital effects maintain smooth animation (60 FPS)
- [ ] Memory usage acceptable with all effects active
- [ ] No visual glitches or artifacts

### Edge Cases
- [ ] Visuals reset properly after battle end
- [ ] Visuals work correctly with multiple enemies
- [ ] Visuals work correctly with boss enemies
- [ ] Visuals don't interfere with other classes' visuals

### User Feedback
- [ ] Visuals clearly communicate effect types
- [ ] Visuals match the Duelist's class fantasy
- [ ] Visuals are not distracting or overwhelming
- [ ] Visuals improve combat understanding

---

## Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 2.0 | 2027-01-01 | - | Corrected architecture to match existing patterns; simplified integration approach |

---

**End of Document**