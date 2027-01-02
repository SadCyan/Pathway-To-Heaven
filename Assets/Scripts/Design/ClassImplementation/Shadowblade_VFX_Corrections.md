# Shadowblade VFX Plan - Corrections & Assumptions Log

**Document Purpose:** Track errors, corrections, and assumptions made during the VFX planning process.

**Last Updated:** January 1, 2027

---

## ✅ Verified Accurate Information

### State Variables (Cross-referenced with ShadowbladeTier23.cs)
- `sbMomentum` - Correct
- `sbMomentumTurns` - Correct  
- `sbEchoes` - Correct
- `sbShadows` - Correct
- `sbCourtDodgeCounter` - Correct
- `sbVanishingCrit` - Correct
- `sbBackstabReset` - Correct
- `sbMarkedEnemy` - Correct
- `sbContractEnemy` - Correct
- `sbDefenseShred[Dictionary]` - Correct
- `sbPlaguefatherRound` - Correct
- `sbNightfallLastRoundDodged` - Correct

### Enemy Properties (Cross-referenced with Combat.cs)
- `shadowMarked` - Boolean field exists ✓
- `contractMarked` - Boolean field exists ✓
- `poisonTurns` - Integer field exists ✓
- `poisonStacks` - Integer field exists ✓
- `bleeds` - List<int> field exists ✓
- `blinded` - Boolean field exists ✓

### Integration Methods (Verified in ShadowbladeTier23.cs)
- `ShadowOnDodge()` - Correct
- `ShadowAfterLandedAttack()` - Correct
- `ShadowDotTick()` - Correct
- `ShadowPoisonTick()` - Correct
- `ShadowEndRound()` - Correct
- `ShadowOnEnemyDeath()` - Correct
- `ShadowOnVanish()` - Correct
- `ShadowReleaseEchoes()` - Correct

---

## ⚠️ Assumptions & Clarifications Needed

### 1. Player VFX Management
**Assumption:** Player VFX are managed separately from enemy VFX  
**Clarification Needed:** 
- The codebase uses `Battle` class for battle state but doesn't show a dedicated "Hero" or "Player" class
- Need to verify where player visual state should be managed
- **Recommendation:** Create a `HeroVisuals` component or extend existing hero management

### 2. VFX Spawning Architecture
**Assumption:** VFX Manager is a standalone class  
**Clarification Needed:**
- Should VFX be managed in `ShadowbladeVFXManager` or integrated directly into `ShadowbladeTier23.cs`?
- Current implementation uses procedural state management in Battle class
- **Recommendation:** Keep VFX logic in `ShadowbladeTier23.cs` to maintain single source of truth

### 3. Sprite Asset Naming Convention
**Assumption:** `Effects/shadowblade_<id>.png`  
**Verification:** 
- `EffectsRegistry.cs` Line 31-32 confirms this pattern:
  ```csharp
  Resources.Load<Sprite>("Effects/shadowblade_" + id) ??
  Resources.Load<Sprite>("Effects/paladin_" + id) ??
  ```
- **Status:** ✅ Correct

### 4. Shadow Stack Maximums
**Assumption:** Max shadows = 2 or 3  
**Clarification:**
- Tier 1 (R1): max 2 shadows
- Tier 2 (R2): max 3 shadows  
- **Plan Update:** Document this tier dependency in 1.3 section

### 5. Momentum Max Stacks
**Assumption:** Max 8 or 6 with Perfect Form  
**Clarification:**
- With `momentum` only: max 3 or 5 stacks (R1/R2)
- With `perfect_form`: max 6 or 8 stacks (R1/R2)
- **Plan Update:** Update 1.1 to reflect this accurately

### 6. Echo Stack Maximums
**Assumption:** Max 4 echoes  
**Clarification:**
- Tier 1 (R1): max 3 echoes
- Tier 2 (R2): max 4 echoes
- **Plan Update:** Document tier dependency in 1.2 section

### 7. Bleed Stack Cap
**Assumption:** 1-6 stacks  
**Clarification:**
- Base cap: `max(2, Opportunity Strike rank + 1)`
- R1-R6: 2, 3, 4, 5, 6 stacks respectively
- **Plan Update:** Update 3.1 to reflect formula

---

## ❌ Errors & Corrections Needed

### 1. Integration Point Timing - ShadowOnDodge()
**Current Plan:** "Spawn momentum orb, echo particle, shadow particle"  
**Issue:** `ShadowOnDodge()` receives `Enemy enemy` parameter but the dodge target may not be the enemy being dodged
**Correction:**
```
// Change from:
ShadowOnDodge() → spawn all VFX

// To:
ShadowOnDodge() → spawn momentum orb, echo particle
ShadowEnemyMiss() with blindedMiss=true → may trigger Caltrops VFX
```

### 2. Shadow AfterLandedAttack Integration
**Current Plan:** "Attack hit particles, defense shred indicator"  
**Issue:** The method receives `Enemy target` but counterattacks don't target the same enemy
**Correction:**
```
// Change from:
ShadowAfterLandedAttack() → hit particles, defense shred for all attacks

// To:
ShadowAfterLandedAttack() → hit particles, defense shred ONLY if Shatterpoint triggered
ShadowFan() → Fan of Knives throw particles
ShadowTwin() → Shadow Twin strike particles
```

### 3. Perfect Form State Variable
**Current Plan:** `SBHas("perfect_form")`  
**Issue:** `perfect_form` is a modifier, not a skill - checking `SBHas()` won't work
**Correction:**
```
// Change from:
SBHas("perfect_form")

// To:
Has("perfect_form") // Use Has() for modifiers
```

### 4. Court of Shadows Trigger
**Current Plan:** "Every 2 dodges summons a shadow"  
**Issue:** Implementation uses `sbCourtDodgeCounter` which increments on ALL dodges (including enemy dodges vs Shadowblade)
**Correction:**
```
// Current code:
if (SBHas("court_of_shadows") && sbCourtDodgeCounter % 2 == 0)
    sbShadows = Math.Min(SB("court_of_shadows"), sbShadows + 1);

// Note: sbCourtDodgeCounter increments in ShadowOnDodge() for any dodge
```
**Recommendation:** Add clarification that shadows trigger on any dodge, not just player dodges

### 5. Vanish Duration
**Current Plan:** "2-3 attacks (R1/R2)"  
**Issue:** Vanish doesn't have explicit R1/R2 ranks in the base skill
**Verification:**
- `vanish` skill has only 2 ranks: 2 dodges (R1) and 3 dodges (R2)
- **Correction:** Update to "2-3 dodges, not attacks"

### 6. Death VFX Complexity
**Current Plan:** "Poisoned Death: Green/purple explosion with Toxic Bloom spread"  
**Issue:** Multiple death types with different VFX:
- Normal death: basic particles
- Poisoned death: green explosion + Toxic Bloom (if owned)
- Bleeding death: red explosion + Crimson Tide (if owned)
- Execution: frost nova + special particles
**Correction:**
```
5.2 Enemy Death
- Normal Death: Basic particle explosion
- Poisoned Death: Green/purple particles + Toxic Bloom spread VFX (if applicable)
- Bleeding Death: Red particles + Crimson Tide splash VFX (if applicable)
- Execution: Frost nova particles + dark energy surge
- Death's Encore: Extra attack visual indicator on player
```

### 7. Blood Oath Visual
**Current Plan:** "Player takes damage with red flash, then glows crimson"  
**Issue:** Blood Oath HP cost happens at `ShadowStartBattle()` (code level, no visual trigger currently)
**Correction:**
```
Add new integration point:
ShadowStartBattle() → Blood Oath activation VFX (if owned)
```

### 8. UI Health Bar Colors
**Current Plan:** Specifies colors for poison/bleed in health bar  
**Issue:** HealthBar.cs uses a single HP bar, not segmented colors
**Correction:**
```
6.1 Health Bar
- Remove: "Poison: Green/purple bar segment"
- Remove: "Bleed: Red bar segment"
- Keep only: "Defense Shred: Dimmed bar"
```

---

## 📝 Additional Notes & Recommendations

### Performance Considerations
1. **Object Pooling:** Essential for shadow and echo particles (frequent spawning)
2. **Battle Scope:** All VFX must clean up in `ShadowStartBattle()` cleanup or Battle reset
3. **Mobile Optimization:** Consider disabling complex VFX on mobile devices

### Unity Implementation Notes
1. **ParticleSystem:** Use Unity's built-in Particle System for most effects
2. **Sprite Animations:** Use Animation Component for status icons
3. **Prefabs:** Create prefabs for reusable effects (shadows, echoes, etc.)
4. **Coroutines:** Use for timed effects (momentum decay, etc.)

### Missing Elements to Add
1. **Shadow Visual State:** Should track shadow count separately (currently only in Battle)
2. **Echo Release Timing:** Need to know when to trigger release VFX
3. **Backstab Reset:** Track when Backstab is reset for visual feedback
4. **Contract Completion:** Add VFX trigger for Contract completion

### Files to Create (Updated List)
```
Assets/Resources/Effects/shadowblade_bleed.png
Assets/Resources/Effects/shadowblade_poison.png
Assets/Resources/Effects/shadowblade_momentum.png
Assets/Resources/Effects/shadowblade_echoes.png
Assets/Resources/Effects/shadowblade_shadows.png
Assets/Resources/Effects/shadowblade_marked.png
Assets/Resources/Effects/shadowblade_contract.png
Assets/Resources/Effects/shadowblade_defense_shred.png
Assets/Resources/Effects/shadowblade_vanish.png (NEW)
Assets/Resources/Effects/shadowblade_backstab.png (NEW)
Assets/VFX/VFX_Shadowblade_MomentumOrb.prefab
Assets/VFX/VFX_Shadowblade_EchoRelease.prefab
Assets/VFX/VFX_Shadowblade_ShadowStrike.prefab
Assets/VFX/VFX_Shadowblade_CrimsonSplash.prefab
Assets/VFX/VFX_Shadowblade_PoisonTick.prefab
Assets/VFX/VFX_Shadowblade_BloodOath.prefab
Assets/VFX/VFX_Shadowblade_VanishBurst.prefab
Assets/VFX/VFX_Shadowblade_FanThrow.prefab (NEW)
Assets/VFX/VFX_Shadowblade_TwinStrike.prefab (NEW)
Assets/Scripts/RogueBoard/ShadowbladeVFXManager.cs
Assets/Scripts/RogueBoard/ShadowbladeVisuals.cs
```

---

## 🔧 Action Items

### High Priority
1. [ ] Fix Perfect Form check: `SBHas()` → `Has()`
2. [ ] Update Integration Points table with corrections
3. [ ] Clarify dodge-based shadow triggering
4. [ ] Fix Vanish duration description (dodges vs attacks)

### Medium Priority
5. [ ] Update bleed stack cap formula
6. [ ] Add tier dependency notes for echoes/shadows
7. [ ] Expand Death VFX section with all variants
8. [ ] Remove incorrect health bar color specifications

### Low Priority
9. [ ] Create action item checklist
10. [ ] Add performance optimization notes
11. [ ] Document missing VFX elements

---

## Summary

**Errors Found:** 8 (mostly integration timing and state variable usage)  
**Assumptions Made:** 7 (mostly about architecture and mechanics)  
**Corrections Needed:** 8 (mostly in integration points and state descriptions)  

**Overall Accuracy:** ~85%  
**Recommendation:** Apply corrections before implementation begins