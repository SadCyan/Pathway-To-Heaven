# Paladin Visual Effects Integration Plan

## Overview
This document outlines the plan to integrate visual effects for the Paladin class during combat. The visual effects should provide clear, impactful feedback for the Paladin's unique mechanics including Retribution, Zeal, Radiance, barrier generation, and various burst abilities.

## Existing Visual Infrastructure
The game already has a robust visual system in `BattleStage.cs`:
- **BladeVisuals**: Orbiting conjured blades with flying/striking animations
- **Popups**: Damage/heal number popups with crit styling
- **Sparks**: Burst effects on critical hits
- **Healing VFX**: Orb-based healing animation with ground glow
- **Enemy Bar**: Health bars with debuff display

## Paladin-Specific Visual Effects to Implement

### 1. Retribution (Passive Tick Damage)
**Trigger**: Every time the hero takes damage (absorbed by barrier or health damage)

**Visuals**:
- A subtle golden aura pulse around the hero
- Small light streaks flying from the hero to the enemy who hit them
- A small damage number popup for the retaliation hit
- Color: Golden/white (`Color.white` with slight yellow tint `new Color(1f, 0.95f, 0.8f)`)

**Implementation**:
```csharp
void PaladinRetributionVisuals(Enemy attacker, int amount)
{
    // Trigger when PaladinRetribution is called from PalAfterEnemyHit
    // Could be called from the attack flow in BattleStage
}
```

### 2. Zeal (Barrier Storage)
**Trigger**: When barrier is absorbed from incoming damage

**Visuals**:
- Barrier counter displayed near the hero (circular HUD element)
- Each Zeal stack adds a small increment to the counter
- Visual indicator of Zeal capacity (filling up to max)
- Color: Orange/gold gradient (matching the `Zeal` effect color `new Color(1f, 0.85f, 0.35f)`)

**Implementation**:
```csharp
void UpdateZealVisual(int currentZeal)
{
    // Display Zeal value as a number or progress indicator
    // Position: Above or beside the hero
    // Style: Circular counter with glow effect
}
```

### 3. Zeal Burst (Stored Zeal Release)
**Trigger**: When barrier breaks and Zeal is released (Martyr's Vow)
**OR**: Unbroken Oath activation

**Visuals**:
- Large explosion effect centered on the hero
- Multiple "shard" particles flying outward to all enemies
- Screen shake or zoom pulse
- Large damage numbers with special styling
- Flashing white/golden light
- Color: Golden white with orange highlights

**Implementation**:
```csharp
void ZealBurstVisual(float burstAmount, List<Enemy> targets)
{
    // Create explosion at hero position
    // Spawn particles flying to each target
    // Add damage popups with special formatting
}
```

### 4. Radiance (Healing Power)
**Trigger**: Each heal cast by the Paladin

**Visuals**:
- Enhanced healing effect with more orbs
- Golden/radiant color scheme
- Light rays or lens flare effect
- Pulsing glow on the target
- Color: Golden/white (`new Color(1f, 0.95f, 0.6f)` for Radiance)

**Implementation**:
```csharp
void RadiantHealVisual(bool isMajorHeal = false)
{
    // Spawn more healing orbs (10-15 instead of 7)
    // Add golden color to orbs
    // Optional: Add light ray particles
}
```

### 5. Consecration (Ground AoE Effect)
**Trigger**: When Consecration is activated

**Visuals**:
- Circular light effect expanding from hero position
- Ground glow with expanding rings
- Damage numbers rise from ground
- Enemies briefly flash red when hit
- Color: Golden/white with orange edges

**Implementation**:
```csharp
void ConsecrationVisual(float radius, List<Enemy> affected)
{
    // Create expanding circle at hero position
    // Spawn damage popups from ground
    // Add ground glow effect
}
```

### 6. Sacred Shield (Barrier Generation)
**Trigger**: Initial barrier gain at battle start

**Visuals**:
- Shield icon appears and fills up
- Blue/white glowing shield around the hero
- Light particles floating around
- Color: Blue/white (matching the `Shield` effect color `new Color(0.35f, 0.78f, 1f)`)

**Implementation**:
```csharp
void SacredShieldVisual(int amount)
{
    // Create shield ring around hero
    // Animate shield filling
    // Add particle effects
}
```

### 7. Avatar of Light (Barrier Break Heal)
**Trigger**: When barrier is broken and Avatar of Light is active

**Visuals**:
- Bright flash of light
- Healing effect with golden/orange particles
- Avatar sprite briefly appears above hero
- Color: Golden/orange gradient

**Implementation**:
```csharp
void AvatarOfLightVisual(int amount)
{
    // Create bright flash at hero position
    // Spawn golden healing particles
    // Optional: Show avatar sprite
}
```

### 8. Sunforged Avatar (Barrier Break Nova)
**Trigger**: When barrier is broken and Sunforged Avatar is active

**Visuals**:
- Massive explosion centered on the hero
- Sun-like particle burst with rays
- Enemies knocked back slightly
- Large damage numbers
- Color: Golden/yellow with white highlights

**Implementation**:
```csharp
void SunforgedNovaVisual(float damagePerEnemy, List<Enemy> targets)
{
    // Create massive explosion effect
    // Spawn ray particles outward
    // Add damage popups
}
```

### 9. Wrathful Retribution
**Trigger**: When Wrathful is active and Retribution hits multiple enemies

**Visuals**:
- Fire/energy effect on each splash hit
- Red/orange color for splash damage
- Small explosion at splash locations
- Color: Red/orange (`new Color(0.95f, 0.3f, 0.3f)`)

**Implementation**:
```csharp
void WrathfulSplashVisual(Enemy target, Enemy splashTarget)
{
    // Create small explosion at splash target
    // Add splash damage popup with red color
}
```

### 10. Dawnfire Brand (DoT)
**Trigger**: When healing with Sanctified Flame

**Visuals**:
- Fire emblem appears on marked enemies
- Burning particles over time
- Periodic damage popups with fire color
- Color: Orange/red (`new Color(1f, 0.6f, 0.2f)`)

**Implementation**:
```csharp
void DawnfireBrandVisual(Enemy enemy)
{
    // Create fire emblem on enemy
    // Add burning particle effect
}
```

### 11. Banner of the Dawn (Active Buff)
**Trigger**: When Banner is deployed

**Visuals**:
- Large banner sprite appears beside the hero
- Golden glow and particles
- Banner displays during active rounds
- Color: Golden/white

**Implementation**:
```csharp
void BannerVisual(bool active)
{
    // Show/hide banner sprite beside hero
    // Add glow effect when active
}
```

### 12. Relic of the Dawn (Blessing Stages)
**Trigger**: When blessing reaches different stages (1, 2, 3)

**Visuals**:
- Hero glows with different intensities per stage
- Stage 1: Light glow (white)
- Stage 2: Medium glow (golden)
- Stage 3: Intense glow (bright white-gold)
- Optional: Progress indicator

**Implementation**:
```csharp
void RelicGlowVisual(int stage)
{
    // Change hero's glow intensity based on stage
    // Stage 1: 30% glow, Stage 2: 60%, Stage 3: 100%
}
```

### 13. Vengeful Mark (Enemy Debuff)
**Trigger**: When enemy is marked with Vengeful Mark

**Visuals**:
- Red mark icon on enemy
- Enemy glows with red aura
- Mark fades over time
- Color: Red (`new Color(0.7f, 0.2f, 0.2f)`)

**Implementation**:
```csharp
void VengefulMarkVisual(Enemy enemy)
{
    // Add red mark to enemy sprite
    // Add red glow effect
}
```

### 14. Aegis Pulse
**Trigger**: When Aegis is active and barrier is gained

**Visuals**:
- Shield icon pulses when barrier is gained
- Aegis symbol appears briefly
- Color: Blue/white

**Implementation**:
```csharp
void AegisPulseVisual()
{
    // Pulse shield icon
    // Show aegis symbol briefly
}
```

### 15. Judgment (Special Attack)
**Trigger**: When Judgment ability is used

**Visuals**:
- Sacred light projectile flying to target
- Target briefly flashes golden
- Large damage number with golden outline
- Color: Golden/white

**Implementation**:
```csharp
void JudgmentVisual(Enemy target, float damage)
{
    // Create golden projectile animation
    // Add golden flash on target
    // Style damage popup
}
```

### 16. Smite (Special Attack)
**Trigger**: When Smite ability is used

**Visuals**:
- Holy energy projectile
- Target takes damage with holy flash
- Color: Bright white/golden

**Implementation**:
```csharp
void SmiteVisual(Enemy target)
{
    // Create holy projectile
    // Add holy flash effect
}
```

## Integration Points

### 1. BattleStage Modifications
Add a `PaladinVisuals` component to `BattleStage`:

```csharp
public class PaladinVisuals
{
    // Zeal counter display
    // Retribution effect triggers
    // Burst effects
    // Aura effects
}
```

### 2. Visual Effects Manager
Create a centralized manager for coordinating effects:

```csharp
public class PaladinVisualsManager : MonoBehaviour
{
    // Coordinate all Paladin visual effects
    // Handle timing and cleanup
}
```

### 3. Integration with Attack Flow
Modify `BattleStage` to trigger Paladin visuals during attacks:

```csharp
// In Strike method
if (IsPaladin && palZeal > 0)
{
    // Trigger retlibution visuals
}

// In OnCrit method
if (IsPaladin)
{
    // Trigger Zeal burst if barrier broke
}
```

## Art Requirements

### Needed Sprites:
1. **Zeal Counter**: Circular HUD element
2. **Retribution Icon**: Small golden symbol
3. **Burst Explosion**: Multiple variants (small, medium, large)
4. **Banner**: Large banner sprite
5. **Relic Glow**: Hero glow sprites (3 intensities)
6. **Vengeful Mark**: Red mark symbol
7. **Aegis Symbol**: Blue shield symbol
8. **Judgment/Smite Projectiles**: Light trails
9. **Sunforged Nova**: Large explosion with rays
10. **Avatar Sprite**: Optional avatar above hero

### Placeholder Colors:
- Retribution: `new Color(1f, 0.95f, 0.8f)`
- Zeal: `new Color(1f, 0.85f, 0.35f)`
- Radiant: `new Color(1f, 0.95f, 0.6f)`
- Consecration: `new Color(1f, 0.8f, 0.5f)`
- Barrier: `new Color(0.35f, 0.78f, 1f)`
- Wrathful: `new Color(0.95f, 0.3f, 0.3f)`
- Sunforged: `new Color(1f, 0.7f, 0.1f)`

## Implementation Priority

### Phase 1 (Core Identity):
1. Zeal counter display
2. Retribution visual feedback
3. Basic barrier glow
4. Healing enhancement

### Phase 2 (Burst Effects):
1. Zeal burst explosion
2. Consecration ground effect
3. Sunforged nova
4. Avatar of Light heal

### Phase 3 (Advanced Effects):
1. Banner visual
2. Dawnfire brand
3. Wrathful splash
4. Judgment/Smite specials
5. Relic glow stages

### Phase 4 (Polish):
1. Particle effects refinement
2. Screen shake effects
3. Timing optimization
4. Performance tuning

## Technical Considerations

1. **Performance**: Keep effects lightweight, reuse objects where possible
2. **Timing**: Effects should run on unscaled time for smooth animation
3. **Cleanup**: Ensure all effects are properly cleaned up when battle ends
4. **Readability**: Effects should enhance, not obscure, combat information
5. **Class Identity**: Effects should clearly identify the Paladin in combat

## Example Integration Code

```csharp
// In BattleStage.cs (add methods inside the class):

private int zealVisual = 0;
private int zealCapacity;
private float barrierGlowAlpha = 0f;
private float relicGlowAlpha = 0f;
private Image barrierGlowImage;
private Image relicGlowImage;
private Text zealText;
private Image zealBackground;
private GameObject retributionPopup;

void SetupPaladinVisuals()
{
    // Create Zeal counter UI
    // Create barrier glow image
    // Create relic glow image
    // Setup retribution popup template
}

void ClearPaladinVisuals()
{
    // Destroy all Paladin visual elements
}

void UpdatePaladinVisuals(float deltaTime)
{
    // Update all Paladin visual effects
}

void PaladinOnEnemyHit(int enemyIndex, int absorbed)
{
    // Trigger Zeal gain and Retribution visual
}

void PaladinOnHeal(int amount)
{
    // Trigger radiant healing visual
}

void PaladinZealBurst(float amount)
{
    // Play burst explosion effect
}

void PaladinConsecration(int enemyIndex, float damage)
{
    // Play ground explosion effect
}

bool IsPaladin => Classes.OrDefault(run.classId).id == "paladin";

// In BattleStage.Update() (Tick method):
void Tick(bool walking)
{
    // ... existing code ...
    if (IsPaladin)
    {
        UpdatePaladinVisuals(Time.unscaledDeltaTime);
    }
}

// In BattleStage.Clear():
void Clear()
{
    // ... existing code ...
    ClearPaladinVisuals();
}

// In BattleStage.Strike().Impact():
void Impact()
{
    onImpact?.Invoke();
    if (kind != StrikeKind.Miss) target.color = new Color(1f, 0.85f, 0.3f);
    if (!string.IsNullOrEmpty(popup)) Popup(popup, rest.x, Height(target) + lift, crit);
    if (crit && kind != StrikeKind.Miss) Spark(rest.x, Height(target) + lift * 2f);
    if (IsPaladin && kind != StrikeKind.Miss && heroAttacks)
    {
        PaladinOnEnemyHit(enemyIndex, absorbed);
    }
}

// In BattleStage.ShowHeal():
void ShowHeal(bool heroTarget, int enemyIndex, int amount)
{
    // ... existing code ...
    if (IsPaladin && heroTarget)
    {
        PaladinOnHeal(amount);
    }
}

```

## Testing Checklist

- [ ] Zeal counter displays correctly
- [ ] Retribution effects trigger on damage
- [ ] Burst effects activate on barrier break
- [ ] Healing effects are visibly enhanced
- [ ] All effects clean up properly
- [ ] Performance remains acceptable
- [ ] Effects are readable at high game speeds
- [ ] Visuals match the intended color scheme