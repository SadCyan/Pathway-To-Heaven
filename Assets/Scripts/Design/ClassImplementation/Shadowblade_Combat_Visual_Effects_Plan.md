# Shadowblade Combat Visual Effects Plan

**Status:** Planning Phase  
**Class:** Shadowblade (Rogue)  
**Affinity:** Agility  

## Overview

This document outlines the integration of visual effects (VFX) for the Shadowblade class during combat. The Shadowblade is a poison/bleed-focused assassin class with extensive state-dependent effects including dodges, counters, shadows, momentum, echoes, and various status effects.

## Design Philosophy

1. **Elegance and Stealth:** Visuals should reflect the Shadowblade's assassin identity - fluid, shadowy, and deadly
2. **Clarity:** VFX should communicate game state clearly without overwhelming the player
3. **Feedback:** Every significant combat action should have clear visual feedback
4. **Thematic Consistency:** Use a dark, mysterious color palette with purple, black, crimson, and shadow gray

---

## 1. Player Visual State Effects

### 1.1 Momentum (Buff)
- **Visual:** Floating momentum orbs/energy around the player
- **Stacks:** 1 orb per stack (max 3-5 with `momentum`, or 6-8 with `perfect_form`)
  - `momentum` R1: max 3 stacks
  - `momentum` R2: max 5 stacks
  - `perfect_form` R1: max 6 stacks
  - `perfect_form` R2: max 8 stacks
- **Color:** Deep purple/crimson gradient
- **Animation:** Gentle pulsing, faster at max stacks
- **Trigger:** On dodge, orbs appear and pulse
- **State Variables:** `sbMomentum`, `sbMomentumTurns`
- **Note:** With `perfect_form`, stacks persist until battle end (no turn decay)

### 1.2 Umbral Echoes (Buff)
- **Visual:** Ghostly echo particles trailing the player
- **Stacks:** 1-4 echoes stored (max depends on Tier)
  - R1 (no Tier 2): max 3 echoes
  - R2: max 4 echoes
- **Color:** Translucent violet/white
- **Animation:** Echoes appear when dodging, release in a burst on next attack
- **Release VFX:** Small explosion of ghost particles at target location
- **State Variables:** `sbEchoes`

### 1.3 Court of Shadows (Buff)
- **Visual:** Shadow figures following the player
- **Stacks:** 1-3 shadows (max depends on Tier)
  - R1: max 2 shadows
  - R2: max 3 shadows
- **Color:** Dark gray/black with purple rim light
- **Animation:** Shadows float behind player, strike at end of round
- **Trigger:** Every 2 dodges (any dodge increments counter, not just player dodges)
- **Strike VFX:** Shadow lunge animation with purple energy trail
- **End-of-Round Animation:** Shadows dash forward and strike
- **State Variables:** `sbShadows`, `sbCourtDodgeCounter`

### 1.4 Vanish (Buff)
- **Visual:** Player becomes semi-transparent, ghostly outline
- **Duration:** 2-3 **dodges** (not attacks), R1=2 dodges, R2=3 dodges
- **Color:** White/blue tint, increasing transparency
- **Animation:** Fade in/out during dodge, return to normal after triggers
- **Trigger VFX:** Particle burst on first dodge
- **All-Enemy Blind:** Purple smoke cloud around player
- **State Variable:** `sbVanishingCrit`

### 1.5 Blood Oath (Buff)
- **Visual:** Crimson energy veins pulsing on player
- **Duration:** Entire fight
- **Color:** Deep red/crimson
- **Animation:** Pulse with attacks
- **Lifesteal Visual:** Red particles flowing back to player on hit
- **Activation VFX:** Player takes damage with red flash, then glows crimson
- **Integration Point:** `ShadowStartBattle()` when Blood Oath is owned
- **State Variable:** HP reduction tracked via `hero.hp`

### 1.6 Perfect Form (Buff - Perfect Form)
- **Visual:** Golden aura at max momentum stacks
- **Condition:** Max momentum stacks (6 or 8 depending on Rank)
- **Color:** Gold/amber
- **Animation:** Rotating golden rings, faster pulse
- **Bonus Damage Visual:** Flash on bonus damage
- **Crit Refresh Visual:** Brief glow on crit when refreshing stacks
- **State Variable:** `Has("perfect_form")`

---

## 2. Attack VFX

### 2.1 Basic Attack
- **Animation:** Quick stabbing motion
- **Particle:** Small red spark on hit
- **Sound:** Light metallic clang

### 2.2 Backstab (Critical First Hit)
- **Animation:** Extended strike with shadow lunge
- **Visual:** Dark energy trail behind blade
- **Particle:** Purple/crimson particle burst
- **Critical Flash:** Screen flash or player glow
- **State Variable:** `sbBackstabReset`

### 2.3 Counterattack
- **Animation:** Parry motion followed by riposte
- **Visual:** Golden spark on parry, then red on counter
- **Particle:** Small explosion at target
- **Acrobatic Assault:** Additional shadow clones attack other enemies
- **Shatterpoint:** Defense shred indicator on target (see Debuffs)

### 2.4 Shadow Weapon Hits (Summoned Attacks)
- **Animation:** Shadow hand/figure strikes from darkness
- **Visual:** Black energy projectile or spectral hand
- **Particle:** Dark smoke trail
- **Sound:** Whispering or shadowy growl
- **Locations:**
  - Court of Shadows end-of-round strikes
  - Umbral Echo releases
  - Fan of Knives throws
  - Shadow Twin strikes

---

## 3. Status Effect VFX

### 3.1 Bleed (Debuff)
- **Color:** Crimson red
- **Icon:** `Effects/shadowblade_bleed.png` (claw cuts)
- **Stacks:** 1-6 stacks (cap = `max(2, Opportunity Strike rank + 1)`)
- **Tick Visual:** Red particle burst from wound
- **Crimson Tide Splash:** Red particles spread to other enemies
- **Defense Shred Visual:** Target glows slightly dimmer
- **State Variable:** `target.bleeds.Count`

### 3.2 Poison (Debuff)
- **Color:** Toxic green/violet
- **Icon:** `Effects/shadowblade_poison.png` (venom)
- **Stacks:** Unbounded (with `Toxic Mastery`), otherwise 1 stack
- **Tick Visual:** Green/purple particles with smoke
- **Damage Visual:** Green flash on damage tick
- **State Variables:** `target.poisonStacks`, `target.poisonTurns`

### 3.3 Blind (Debuff)
- **Color:** Grey/blue
- **Icon:** `Effects/shadowblade_blind.png` (feint skill)
- **Visual:** Enemy sprite becomes semi-transparent/blurry
- **Miss Particle:** Gray sparkle
- **State Variable:** `e.blinded`

### 3.4 Defense Shred (Debuff)
- **Visual:** Target sprite dims/fades
- **Icon:** `Effects/shadowblade_defense_shred.png` (claw cuts)
- **Indicator:** Small text or icon near target showing %
- **Max:** 30% (base) or 45% (with `shatterpoint` R2)
- **State Variable:** `sbDefenseShred[target]`

### 3.5 Marked for Death (Debuff)
- **Visual:** Target has a glowing mark (target icon)
- **Color:** Orange/red
- **Animation:** Mark pulses, glows brighter on damage
- **Death Transition:** Mark passes to next target with visual transition
- **State Variables:** `target.shadowMarked`, `sbMarkedEnemy`

### 3.6 Assassin's Contract (Debuff)
- **Visual:** Target has contract target icon
- **Color:** Red/pink
- **Completion VFX:** Explosion of red particles when completed
- **Extra Attack:** Player gets visual indication of extra attack
- **State Variables:** `target.contractMarked`, `sbContractEnemy`

---

## 4. Round/Phase VFX

### 4.1 Round Start
- **Visual:** Ambient particles fade in/out
- **Nightfall:** All enemies blinded with purple smoke cloud
- **State Variable:** `sbNightfallLastRoundDodged`

### 4.2 End of Round
- **Court of Shadows:** Shadows strike with lunge animation
- **Plaguefather:** Double ticks with enhanced particle effects
- **State Variable:** `sbPlaguefatherRound`

---

## 5. Death VFX

### 5.1 Player Death
- **Visual:** Dramatic explosion of shadow particles
- **Animation:** Slow fade to darkness
- **Audio:** Echoing whisper

### 5.2 Enemy Death
- **Normal Death:** Explosion of particles (color based on class)
- **Poisoned Death:** Green/purple explosion with "Toxic Bloom" spread VFX (if owned)
- **Bleeding Death:** Red explosion with "Crimson Tide" spread VFX (if owned)
- **Execution:** Dark energy surge (Reaper's Due, Death Incarnate)
- **Death's Encore:** Player gets extra attack indicator

---

## 6. UI Indicators

### 6.1 Health Bar
- **Defense Shred:** Dimmed bar
- **Note:** HP bar uses single color, not segmented by status

### 6.2 Status Icons
- **Momentum:** Purple orb icon (stack count)
- **Echoes:** Violet ghost icon (stack count)
- **Shadows:** Dark shadow icon (count)
- **Vanish:** Ghostly icon
- **Blood Oath:** Crimson icon

### 6.3 Combat Log
- **Momentum:** "Momentum rises to X"
- **Echoes:** "You store an Umbral Echo (X)"
- **Shadows:** "A shadow joins the Court (X)"
- **Court Strike:** "Shadow strikes [target]"
- **Crimson Tide:** "Crimson Tide splashes X to [target]"

---

## 7. Implementation Requirements

### 7.1 Required Components

1. **VFX Manager Script**
   - Manages all Shadowblade VFX
   - Handles particle system spawning
   - Tracks active VFX instances

2. **State Tracker**
   - Mirror Battle state variables
   - Syncs with UI and VFX
   - Handles cleanup between battles

3. **Animation Triggers**
   - Attack animations
   - Dodge animations
   - Counter animations
   - Status effect triggers

4. **Sprite Assets**
   - `Assets/Resources/Effects/shadowblade_bleed.png`
   - `Assets/Resources/Effects/shadowblade_poison.png`
   - `Assets/Resources/Effects/shadowblade_momentum.png`
   - `Assets/Resources/Effects/shadowblade_echoes.png`
   - `Assets/Resources/Effects/shadowblade_shadows.png`
   - `Assets/Resources/Effects/shadowblade_marked.png`
   - `Assets/Resources/Effects/shadowblade_contract.png`
   - `Assets/Resources/Effects/shadowblade_defense_shred.png`
   - `Assets/Resources/Effects/shadowblade_vanish.png` (NEW)
   - `Assets/Resources/Effects/shadowblade_backstab.png` (NEW)

5. **Particle Systems** (in Unity Editor)
   - `Shadowblade_MomentumOrb`
   - `Shadowblade_EchoRelease`
   - `Shadowblade_ShadowStrike`
   - `Shadowblade_CrimsonSplash`
   - `Shadowblade_PoisonTick`
   - `Shadowblade_BloodOath`
   - `Shadowblade_VanishBurst`
   - `Shadowblade_FanThrow` (NEW)
   - `Shadowblade_TwinStrike` (NEW)

### 7.2 Integration Points (CORRECTED)

| Event | Method | VFX Action | Notes |
|-------|--------|------------|-------|
| Dodge | `ShadowOnDodge()` | Spawn momentum orb, echo particle | Shadows trigger every 2 dodges |
| Dodge | `ShadowOnDodge()` | Spawn shadow particle | If `sbCourtDodgeCounter % 2 == 0` |
| Attack Land | `ShadowAfterLandedAttack()` | Attack hit particles, defense shred ONLY if Shatterpoint | Fan/Shadow Twin have separate handlers |
| Attack Land | `ShadowFan()` | Fan of Knives throw particles | Applies to all other enemies |
| Attack Land | `ShadowTwin()` | Shadow Twin strike particles | Spreads Bleed if target bleeding |
| Poison Tick | `ShadowPoisonTick()` | Green particle burst at target | - |
| Bleed Tick | `ShadowDotTick()` | Red particle burst, splash if Crimson Tide | - |
| Round End | `ShadowEndRound()` | Shadow strike animations | Court of Shadows only |
| Enemy Death | `ShadowOnEnemyDeath()` | Death particles, status spread | Toxic Bloom/Crimson Tide if owned |
| Vanish Trigger | `ShadowOnVanish()` | Ghost particles, blind smoke | - |
| Battle Start | `ShadowStartBattle()` | Blood Oath activation VFX (if owned) | HP cost visual |

---

## 8. Priority Implementation Order

### Phase 1: Core Feedback (MVP)
1. Basic attack hit particles
2. Bleed/Poison status icons and colors
3. Momentum stack indicator
4. Backstab critical visual
5. Death VFX

### Phase 2: Status Effects
1. Blind effect (transparency/blur)
2. Defense shred indicator
3. Marked for Death visual
4. Assassin's Contract visual
5. Toxic Bloom/Crimson Tide splash

### Phase 3: Advanced Mechanics
1. Court of Shadows (shadow entities)
2. Umbral Echo release burst
3. Vanish ghost effect
4. Blood Oath crimson pulse
5. Perfect Form golden aura

### Phase 4: Polish
1. Sound effects integration
2. Particle system optimization
3. Animation smoothing
4. UI indicator polish
5. Performance tuning

---

## 9. Technical Considerations

### 9.1 Performance
- Limit concurrent particle systems
- Use object pooling for effects
- Disable VFX when not in battle
- Batch similar particles

### 9.2 Unity Implementation
- Use Unity Particle System for effects
- Sprite animations for status icons
- Prefabs for reusable effect instances
- Coroutine-based timing for state effects

### 9.3 State Synchronization
- Ensure VFX state matches Battle state
- Handle Battle reset properly
- Clean up VFX on battle end

---

## 10. File Structure

```
Assets/
├── Resources/
│   ├── Effects/
│   │   ├── shadowblade_bleed.png
│   │   ├── shadowblade_poison.png
│   │   ├── shadowblade_momentum.png
│   │   ├── shadowblade_echoes.png
│   │   ├── shadowblade_shadows.png
│   │   ├── shadowblade_marked.png
│   │   ├── shadowblade_contract.png
│   │   ├── shadowblade_defense_shred.png
│   │   ├── shadowblade_vanish.png (NEW)
│   │   └── shadowblade_backstab.png (NEW)
│   └── Skills/
│       └── feint.png (for Blind icon)
├── VFX/
│   ├── VFX_Shadowblade_MomentumOrb.prefab
│   ├── VFX_Shadowblade_EchoRelease.prefab
│   ├── VFX_Shadowblade_ShadowStrike.prefab
│   ├── VFX_Shadowblade_CrimsonSplash.prefab
│   ├── VFX_Shadowblade_PoisonTick.prefab
│   ├── VFX_Shadowblade_BloodOath.prefab
│   ├── VFX_Shadowblade_VanishBurst.prefab
│   ├── VFX_Shadowblade_FanThrow.prefab (NEW)
│   └── VFX_Shadowblade_TwinStrike.prefab (NEW)
├── Scripts/
│   └── RogueBoard/
│       ├── ShadowbladeVisuals.cs (NEW)
│       └── ShadowbladeVFXManager.cs (NEW)
└── Design/
    └── ClassImplementation/
        ├── Shadowblade_Combat_Visual_Effects_Plan.md (THIS FILE)
        ├── Shadowblade_VFX_Summary.md
        └── Shadowblade_VFX_Corrections.md
```

---

## 11. Code Structure Outline

```csharp
// ShadowbladeVisuals.cs - Handles individual effect visualizations
public class ShadowbladeVisuals : MonoBehaviour
{
    // Visual state tracking
    public int momentumStacks { get; set; }
    public int echoStacks { get; set; }
    public int shadowCount { get; set; }
    
    // Methods
    public void UpdateMomentumVisual()
    public void UpdateEchoVisual()
    public void UpdateShadowVisual()
    public void ShowVanishEffect()
    public void ShowBloodOathEffect()
    public void ShowPerfectFormEffect()
}

// ShadowbladeVFXManager.cs - Manages all VFX spawning and cleanup
public class ShadowbladeVFXManager
{
    // Prefab references
    private SpriteRenderer _playerRenderer;
    private ParticleSystem _momentumOrb;
    private ParticleSystem _echoBurst;
    private ParticleSystem _shadowStrike;
    
    // Methods
    public void OnDodge(Enemy enemy)
    public void OnAttackLand(Enemy target, bool crit, bool backstab, bool counter, int dealt)
    public void OnPoisonTick(Enemy target)
    public void OnBleedTick(Enemy target, bool splash)
    public void OnRoundEnd()
    public void OnEnemyDeath(Enemy target, bool poisoned, int bleedStacks)
    public void OnBloodOathActivate() (NEW)
    public void Cleanup()
}
```

---

## 12. Testing Checklist

- [ ] All status effects show correct icons
- [ ] Momentum orbs appear on dodge (correct max stacks)
- [ ] Echoes release on attack
- [ ] Shadows trigger every 2 dodges (not just player)
- [ ] Vanish effect activates correctly (dodges, not attacks)
- [ ] Blood Oath visual activates at battle start
- [ ] Backstab critical has distinct visual
- [ ] Defense shred indicator updates correctly
- [ ] Marked/Contract markers appear
- [ ] Death VFX triggers properly
- [ ] All VFX clean up between battles
- [ ] Performance remains acceptable

---

## 13. Future Enhancements

1. **Dynamic Difficulty:** Reduce VFX intensity for mobile devices
2. **Accessibility Options:** Toggle VFX on/off, reduce flashing
3. **RNG Visual Feedback:** Show dice roll results visually
4. **Combo Indicators:** Visualize skill chains
5. **Critical Trail:** Extended particle trails on crits
6. **Execution Timer:** Visual countdown for Reaper's Due

---

**Corrections Log:** See `Shadowblade_VFX_Corrections.md` for detailed corrections applied.

**Last Updated:** January 1, 2027  
**Author:** PathToHeaven Development Team