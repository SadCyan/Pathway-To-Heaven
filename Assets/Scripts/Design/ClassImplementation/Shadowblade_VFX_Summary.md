# Shadowblade Visual Effects - Executive Summary (Corrected)

## Core Visual Identity
- **Theme:** Shadowy assassin with poison/bleed mechanics
- **Colors:** Purple, crimson, dark gray, white (vanish)
- **Mood:** Elegant, fluid, deadly, mysterious

## Key Visual States

| State | Visual | Stacks/Max | Triggers |
|-------|--------|------------|----------|
| **Momentum** | Purple orbs | 3-5 (`momentum`) / 6-8 (`perfect_form`) | Dodge |
| **Echoes** | Ghost particles | 3 (R1) / 4 (R2) | Dodge → Attack release |
| **Shadows** | Dark figures | 2 (R1) / 3 (R2) | Every 2 dodges (any dodge) |
| **Vanish** | Semi-transparent ghost | 2-3 **dodges** | <60% HP |
| **Blood Oath** | Crimson pulse veins | 1 (entire fight) | Battle start |
| **Perfect Form** | Golden aura | Max momentum stacks | `Has("perfect_form")` |

## Status Effects

| Effect | Color | Visual |
|--------|-------|--------|
| Bleed | Crimson | Claw cuts icon, red tick particles |
| Poison | Green/Violet | Venom icon, toxic smoke particles |
| Blind | Grey/Blue | Transparency/blur, gray sparkle on miss |
| Defense Shred | Dim | Faded sprite, claw cuts icon |
| Marked | Orange | Pulsing mark icon |
| Contract | Red/Pink | Contract target icon |

## Visual Hierarchy (Priority)

### Phase 1 (MVP)
1. Basic attack hit particles
2. Bleed/Poison status icons
3. Momentum indicator (correct tier values)
4. Death VFX
5. Backstab critical flash

### Phase 2
6. Blind effect (blur/transparency)
7. Defense shred indicator
8. Marked/Contract markers
9. Splash effects (Crimson Tide/Toxic Bloom)
10. Vanish ghost effect

### Phase 3
11. Court of Shadows (entity VFX)
12. Echo release burst
13. Blood Oath pulse
14. Perfect Form golden aura
15. All death variations

## Required Files

```
Assets/Resources/Effects/shadowblade_*.png (10 files)
Assets/VFX/*.prefab (9 particle systems)
Assets/Scripts/RogueBoard/ShadowbladeVFXManager.cs (new)
```

## Integration Points (CORRECTED)

```csharp
// Call from existing Shadowblade methods:
ShadowOnDodge()    → momentum + echoes + shadow particle (every 2 dodges)
ShadowAfterLandedAttack() → hit particles, defense shred ONLY if Shatterpoint
ShadowFan()        → Fan of Knives throw particles
ShadowTwin()       → Shadow Twin strike particles
ShadowPoisonTick() → poison particles
ShadowDotTick()    → bleed particles, splash if Crimson Tide
ShadowEndRound()   → shadow strikes (Court of Shadows)
ShadowOnEnemyDeath() → death VFX, status spread
ShadowOnVanish()   → ghost effect
ShadowStartBattle() → Blood Oath activation VFX (if owned)
```

## Corrections Applied

1. **Perfect Form:** Changed `SBHas("perfect_form")` → `Has("perfect_form")` (modifier, not skill)
2. **Shadow Triggering:** Shadows trigger on ANY dodge (not just player)
3. **Vanish Duration:** 2-3 **dodges**, not attacks
4. **Defense Shred:** Only for Shatterpoint attacks, not all attacks
5. **Bleed Cap:** Formula `max(2, Opportunity Strike rank + 1)`
6. **Echo/Shadows:** Tier-dependent max values (R1 vs R2)
7. **Blood Oath VFX:** Added `ShadowStartBattle()` integration point
8. **Health Bar:** Removed segmented color claims (single color bar)

## Performance Notes
- Use object pooling for particles
- Disable VFX outside battle
- Batch similar effects
- Consider mobile optimization

**See:** `Shadowblade_VFX_Corrections.md` for full correction details