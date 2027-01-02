# Paladin Visual Effects Implementation Guide (Corrected)

## Architecture

The visual effects system follows the existing patterns in `BattleStage.cs`:
- **Visual effects are methods INSIDE BattleStage**, not separate components
- Effects use `Image` and `Text` components from Unity's UI system
- All animations run on unscaled time (`Time.unscaledDeltaTime`)
- Effects are created and destroyed dynamically as needed

## Key Corrections from Original

### ❌ What Was Wrong:
1. **No `Battle.Instance`** - Battle is not a static class
2. **No `ShakeScreen()` method** - Use particle effects instead
3. **Effects should NOT be separate components** - They're methods in BattleStage
4. **No `Battle.IsPaladin` property** - Use `Classes.OrDefault(run.classId).id == "paladin"`
5. **No `enemyBarIndex()` method** - Use `enemies.IndexOf(attacker)`

### ✅ Corrected Approach:
- Visual effects are private methods inside `BattleStage`
- Use `Time.unscaledDeltaTime` for all animations
- Pass battle state through TurnLog or callback actions
- All effects integrate into existing `Update()`, `Clear()`, and combat methods

---

## 1. BattleStage Paladin Visual State

Add to `BattleStage.cs` (after existing fields):

```csharp
// Paladin-specific visual state (only used if IsPaladin)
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
    // Create Zeal counter
    if (zealText == null)
    {
        var zealCounter = new GameObject("ZealCounter");
        zealCounter.transform.SetParent(frame, false);
        zealCounter.transform.position = new Vector3(100f, 150f, 0);
        
        var rect = UIFactory.Rect(zealCounter, "ZealCounter", Vector2.zero, 
            new Vector2(70f, 70f), Vector2.zero);
        rect.pivot = new Vector2(0.5f, 0.5f);
        
        zealBackground = rect.gameObject.AddComponent<Image>();
        zealBackground.color = new Color(1f, 0.85f, 0.35f, 0.3f);
        
        zealText = rect.gameObject.AddComponent<Text>();
        zealText.text = "0";
        zealText.fontSize = 32;
        zealText.fontStyle = FontStyle.Bold;
        zealText.alignment = TextAnchor.MiddleCenter;
        zealText.color = new Color(1f, 0.9f, 0.5f);
    }
    
    // Create barrier glow effect
    if (barrierGlowImage == null)
    {
        barrierGlowImage = new GameObject("BarrierGlow").transform as Image;
        var rect = UIFactory.Rect(frame, "BarrierGlow", Vector2.zero, 
            new Vector2(80f, 80f), Vector2.zero);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(HeroX, Ground + 20f);
        barrierGlowImage = rect.gameObject.AddComponent<Image>();
        barrierGlowImage.color = new Color(0.35f, 0.78f, 1f, 0f);
        barrierGlowImage.raycastTarget = false;
    }
    
    // Create relic glow effect
    if (relicGlowImage == null)
    {
        relicGlowImage = new GameObject("RelicGlow").transform as Image;
        var rect = UIFactory.Rect(frame, "RelicGlow", Vector2.zero, 
            new Vector2(100f, 100f), Vector2.zero);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(HeroX, Ground + 50f);
        relicGlowImage = rect.gameObject.AddComponent<Image>();
        relicGlowImage.color = new Color(1f, 0.9f, 0.5f, 0f);
        relicGlowImage.raycastTarget = false;
    }
    
    // Create retribution popup
    if (retributionPopup == null)
    {
        retributionPopup = new GameObject("RetributionPopup");
    }
}

void ClearPaladinVisuals()
{
    if (barrierGlowImage != null) UnityEngine.Object.Destroy(barrierGlowImage.gameObject);
    if (relicGlowImage != null) UnityEngine.Object.Destroy(relicGlowImage.gameObject);
    if (zealBackground != null) UnityEngine.Object.Destroy(zealBackground.gameObject);
    if (retributionPopup != null) UnityEngine.Object.Destroy(retributionPopup.gameObject);
    
    barrierGlowImage = null;
    relicGlowImage = null;
    zealBackground = null;
    retributionPopup = null;
}

void UpdatePaladinVisuals(float deltaTime)
{
    // Update barrier glow
    barrierGlowAlpha = Mathf.Lerp(barrierGlowAlpha, GetBarrierGlowTargetAlpha(), 10f * deltaTime);
    if (barrierGlowImage != null)
    {
        barrierGlowImage.canvasRenderer.SetAlpha(barrierGlowAlpha);
    }
    
    // Update relic glow
    relicGlowAlpha = Mathf.Lerp(relicGlowAlpha, GetRelicGlowTargetAlpha(), 5f * deltaTime);
    if (relicGlowImage != null)
    {
        relicGlowImage.canvasRenderer.SetAlpha(relicGlowAlpha);
    }
    
    // Update Zeal counter glow
    float zealGlow = Mathf.Min(0.5f, Mathf.FloorToInt(zealVisual) / 20f);
    zealBackground.color = new Color(1f, 0.85f, 0.35f, zealGlow);
}

private float GetBarrierGlowTargetAlpha()
{
    if (!IsPaladin || !Alive) return 0f;
    if (shield > 0)
    {
        return Mathf.Lerp(0.5f, 1f, shield / hero.maxHp);
    }
    return 0f;
}

private float GetRelicGlowTargetAlpha()
{
    if (!IsPaladin || !Alive) return 0f;
    
    bool hasRelic = Has("RelicOfTheDawn");
    if (!hasRelic) return 0f;
    
    int blessingStage = GetBlessingStage();
    
    switch (blessingStage)
    {
        case 1: return 0.3f;
        case 2: return 0.6f;
        case 3: return 1.0f;
        default: return 0f;
    }
}

private int GetBlessingStage()
{
    // Check actual blessing stage from combat logic
    return 1; // Placeholder
}

bool IsPaladin => Classes.OrDefault(run.classId).id == "paladin";
```

---

## 2. Integration with Combat Flow

### Modify BattleStage.Strike() method:

```csharp
public IEnumerator Attack(bool heroAttacks, int enemyIndex, bool defeated, StrikeKind kind,
    string popup, bool crit, bool counter, Action onImpact)
{
    var enemy = enemies[enemyIndex];
    var attacker = heroAttacks ? hero : enemy;
    var target = heroAttacks ? enemy : hero;
    bool swings = kind != StrikeKind.Tick;

    // ... existing code ...
    
    void Impact()
    {
        onImpact?.Invoke();
        if (kind != StrikeKind.Miss) target.color = new Color(1f, 0.85f, 0.3f);
        if (!string.IsNullOrEmpty(popup)) Popup(popup, rest.x, Height(target) + lift, crit);
        if (crit && kind != StrikeKind.Miss) Spark(rest.x, Height(target) + lift * 2f);
        
        // PALADIN: Trigger Retribution visual
        if (IsPaladin && kind != StrikeKind.Miss && heroAttacks)
        {
            PaladinOnEnemyHit(attacker, enemyIndex);
        }
    }
}
```

### Modify BattleStage.OnCrit() method:

```csharp
void OnCrit(int taken, Enemy attacker)
{
    // ... existing code ...
    
    // PALADIN: Trigger Retribution visual
    if (IsPaladin)
    {
        PaladinOnEnemyHit(attacker, -1); // -1 = enemy index
    }
}
```

### Modify BattleStage.ShowHeal() method:

```csharp
public void ShowHeal(bool heroTarget, int enemyIndex, int amount)
{
    if (amount <= 0) return;
    Image target;
    if (heroTarget) target = hero;
    else
    {
        if (enemyIndex < 0 || enemyIndex >= enemies.Count) return;
        target = enemies[enemyIndex];
    }
    if (target == null || !target.gameObject.activeInHierarchy) return;
    float x = heroTarget ? HeroX : EnemyX(enemyIndex);
    Popup($"+{amount}", x, Height(target), false);
    if (heroTarget) StartBasicHealingVfx();
    
    // PALADIN: Trigger radiant healing visual
    if (IsPaladin && heroTarget)
    {
        PaladinOnHeal(amount);
    }
}
```

---

## 3. Paladin Visual Methods

Add to BattleStage.cs:

```csharp
// Called when Paladin takes damage and barrier is absorbed
void PaladinOnEnemyHit(Enemy attacker, int enemyIndex)
{
    if (!IsPaladin || !Alive) return;
    
    // Calculate Zeal amount (absorbed damage)
    // In real implementation, pass absorbed amount from combat logic
    int zealAmount = 5; // Placeholder
    
    if (zealAmount > 0)
    {
        zealVisual = Mathf.Max(0, zealVisual + zealAmount);
        AddZealGlimmer();
        
        if (zealText != null)
        {
            zealText.text = zealVisual.ToString();
        }
    }
    
    // Trigger Retribution visual
    if (zealAmount > 0 && enemyIndex >= 0)
    {
        PaladinRetributionVisual(enemyIndex, zealAmount);
    }
}

// Add golden particles around hero
void AddZealGlimmer()
{
    for (int i = 0; i < 3; i++)
    {
        float angle = UnityEngine.Random.Range(0f, 360f);
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), 
            Mathf.Sin(angle * Mathf.Deg2Rad)) * 30f;
        
        AddParticle(HeroX, Ground + 50f, new Color(1f, 0.85f, 0.35f), direction);
    }
}

// Add a simple particle using existing spark array
void AddParticle(float x, float y, Color color, Vector2 direction)
{
    var rect = UIFactory.Rect(frame, "ZealParticle", Vector2.zero, 
        new Vector2(4f, 4f), new Vector2(x, y));
    rect.pivot = new Vector2(0.5f, 0.5f);
    
    var image = rect.gameObject.AddComponent<Image>();
    image.color = color;
    
    // Reuse existing spark tracking arrays
    sparks.Add(image);
    sparkSpeeds.Add(direction * 80f);
    sparkAges.Add(0f);
}

// Retribution visual effect
void PaladinRetributionVisual(int enemyIndex, int damage)
{
    if (enemyIndex < 0 || enemyIndex >= enemies.Count) return;
    
    float enemyX = EnemyX(enemyIndex);
    float enemyHeight = HeightFor(enemies[enemyIndex].name);
    float popupY = Ground + enemyHeight + 20f;
    
    var rect = UIFactory.Rect(frame, "RetributionPopup", Vector2.zero, 
        new Vector2(60f, 30f), new Vector2(enemyX, popupY));
    rect.pivot = new Vector2(0.5f, 0.5f);
    
    var text = rect.gameObject.AddComponent<Text>();
    text.text = "+" + damage;
    text.fontSize = 24;
    text.fontStyle = FontStyle.Bold;
    text.alignment = TextAnchor.MiddleCenter;
    text.color = new Color(1f, 0.95f, 0.8f);
    
    // Animate popup
    float age = 0f;
    while (age < 0.8f)
    {
        age += Time.unscaledDeltaTime;
        text.canvasRenderer.SetAlpha(1f - age / 0.8f);
        if (age >= 0.8f)
        {
            UnityEngine.Object.Destroy(rect.gameObject);
            break;
        }
        yield return null;
    }
}

// Enhanced healing visual for Paladin
void PaladinOnHeal(int amount)
{
    if (amount <= 0) return;
    
    // Create more golden orbs (12 instead of 7)
    for (int i = 0; i < 12; i++)
    {
        float size = UnityEngine.Random.Range(4f, 7f);
        float angle = UnityEngine.Random.Range(0f, 360f);
        float x = HeroX + UnityEngine.Random.Range(-20f, 20f);
        float y = Ground + UnityEngine.Random.Range(10f, 40f);
        
        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), 
            Mathf.Sin(angle * Mathf.Deg2Rad)) * 50f;
        direction.y += UnityEngine.Random.Range(-20f, 20f);
        
        AddHealingOrb(x, y, new Color(1f, 0.95f, 0.6f), direction);
    }
}

void AddHealingOrb(float x, float y, Color color, Vector2 velocity)
{
    var rect = UIFactory.Rect(frame, "HealingOrb", Vector2.zero, 
        new Vector2(6f, 6f), new Vector2(x, y));
    rect.pivot = new Vector2(0.5f, 0.5f);
    
    var image = rect.gameObject.AddComponent<Image>();
    image.sprite = healOrbSprite;
    image.color = color;
    
    // Add to existing healing particles list
    healParticles.Add(new HealParticle
    {
        image = image,
        velocity = velocity,
        life = 2.4f,
        alpha = 0.95f,
        age = 0f
    });
}

// Zeal burst effect
void PaladinZealBurst(float amount)
{
    // Create explosion at hero position
    int rays = 8;
    for (int i = 0; i < rays; i++)
    {
        float angle = i * 360f / rays;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 80f;
        
        var rect = UIFactory.Rect(frame, "ZealBurst", Vector2.zero, 
            new Vector2(6f, 6f), new Vector2(HeroX, Ground + 50f));
        rect.pivot = new Vector2(0.5f, 0.5f);
        
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(1f, 0.85f, 0.35f);
        
        sparks.Add(image);
        sparkSpeeds.Add(direction);
        sparkAges.Add(0f);
    }
}

// Consecration ground explosion
void PaladinConsecration(int enemyIndex, float damage)
{
    if (enemyIndex < 0 || enemyIndex >= enemies.Count) return;
    
    float enemyX = EnemyX(enemyIndex);
    float enemyHeight = HeightFor(enemies[enemyIndex].name);
    
    // Show damage popup with golden color
    Popup($"-{(int)damage}", enemyX, enemyHeight, false);
    
    // Create rising damage effect from ground
    var rect = UIFactory.Rect(frame, "ConsecrationDamage", Vector2.zero, 
        new Vector2(40f, 40f), new Vector2(enemyX, Ground + 1f));
    rect.pivot = new Vector2(0.5f, 0f);
    
    var text = rect.gameObject.AddComponent<Text>();
    text.text = "+" + (int)damage;
    text.fontSize = 28;
    text.fontStyle = FontStyle.Bold;
    text.alignment = TextAnchor.MiddleCenter;
    text.color = new Color(1f, 0.8f, 0.5f);
    
    // Animate rising
    float age = 0f;
    while (age < 0.5f)
    {
        age += Time.unscaledDeltaTime;
        float t = age / 0.5f;
        rect.anchoredPosition = new Vector2(enemyX, Ground + 1f + t * enemyHeight * 0.5f);
        text.canvasRenderer.SetAlpha(t);
        
        if (age >= 0.5f)
        {
            UnityEngine.Object.Destroy(rect.gameObject);
            break;
        }
        yield return null;
    }
}
```

---

## 4. Integration with Tick and Clear

Add to BattleStage.UpdatePaladinVisuals():

```csharp
// In BattleStage.Update()
void Tick(bool walking)
{
    // ... existing code ...
    
    if (IsPaladin)
    {
        UpdatePaladinVisuals(Time.unscaledDeltaTime);
    }
}
```

Add to BattleStage.Clear():

```csharp
public void Clear()
{
    ClearHealingVfx();
    blades.Clear();
    foreach (var enemy in enemies) UnityEngine.Object.Destroy(enemy.gameObject);
    enemies.Clear();
    foreach (var bar in enemyBars) UnityEngine.Object.Destroy(bar.rect.gameObject);
    enemyBars.Clear();
    leaper = null;
    Rotate(hero, 0f);
    hero.color = HeroColor;
    Place(hero, HeroX, 0f);
    SetCombatZoom(false);
    
    // PALADIN: Clear visual effects
    ClearPaladinVisuals();
}
```

---

## Key Code Patterns

### Pattern 1: Class Check
```csharp
// Correct
bool isPaladin = Classes.OrDefault(run.classId).id == "paladin";

// Wrong
bool isPaladin = Battle.IsPaladin;
```

### Pattern 2: Enemy Index
```csharp
// Correct
int index = enemies.IndexOf(attacker);

// Wrong
int index = enemyBarIndex(attacker);
```

### Pattern 3: Animation Timing
```csharp
// Correct (unscaled time)
void Update() { age += Time.unscaledDeltaTime; ... }

// Wrong (scaled time)
void Update() { age += Time.deltaTime; ... }
```

### Pattern 4: Effect Cleanup
```csharp
// Correct (in BattleStage.Clear)
void Clear() { ClearPaladinVisuals(); }

// Wrong (separate component)
void OnDestroy() { CleanUp(); }
```

---

## Visual Style Guide

| Effect | Color | Purpose |
|--------|-------|---------|
| Retribution | `#FFFFFF` (golden tint) | Retaliation damage |
| Zeal | `#FFDA6A` (gold/orange) | Stored barrier power |
| Radiant Healing | `#FFFFFF` (bright gold) | Holy healing |
| Barrier | `#5CCFE6` (blue/white) | Protection |
| Consecration | `#FFCC80` (golden orange) | Ground AoE |
| Relic Glow | `#FFD700` (white-gold gradient) | Buff intensity |

---

## Testing Checklist

- [ ] Zeal counter displays and updates correctly
- [ ] Retribution effects trigger on damage
- [ ] Barrier glow intensifies with shield
- [ ] Healing effects are visibly enhanced
- [ ] All effects clean up properly in Clear()
- [ ] Performance remains acceptable (>50 FPS)
- [ ] Effects are readable at high game speeds
- [ ] Visuals match the intended color scheme
- [ ] Class identity is clear in combat