# Paladin Visual Effects - CORRECTED Implementation

## Critical Corrections

After reviewing the actual codebase, I've identified several **critical errors** in the previous implementation that need to be corrected:

### Errors Fixed:

1. **NO `Battle.Instance`** - The Battle class is NOT a static instance. It's created locally in `Combat.Run()` and passed to BattleStage via the TurnLog.
2. **NO `BattleStage.ShakeScreen()`** - Screen shake doesn't exist in the current implementation.
3. **Visual effects must be INTEGRATED INTO BattleStage**, not separate components attached to it.
4. **`UIFactory.Label` returns `Text`** - This is correct.
5. **No `Battle.IsPaladin` property** - Check class using `Classes.OrDefault(run.classId).id`.
6. **No `Battle.enemyBarIndex()` method** - Use `enemies.IndexOf()` or iterate directly.

---

## Architecture (Corrected)

The visual effects should be **methods inside BattleStage**, not separate MonoBehaviour components. This follows the existing pattern where effects like `Spark()`, `Popup()`, and `StartBasicHealingVfx()` are all methods in BattleStage.

### Recommended Structure:

```csharp
public class BattleStage
{
    // ... existing fields ...
    
    // Paladin visual state (only used if IsPaladin)
    private int zealVisual = 0;
    private int zealCapacity;
    private float barrierGlowAlpha = 0f;
    private float relicGlowAlpha = 0f;
    private Image barrierGlowImage;
    private Image relicGlowImage;
    private Text zealText;
    private Image zealBackground;
    
    void Update()
    {
        // ... existing code ...
        
        if (IsPaladin)
        {
            UpdatePaladinVisuals(Time.unscaledDeltaTime);
        }
    }
    
    void Clear()
    {
        // ... existing code ...
        
        if (IsPaladin)
        {
            ClearPaladinVisuals();
        }
    }
    
    // ... other methods ...
    
    private void UpdatePaladinVisuals(float deltaTime)
    {
        // Update all Paladin visual effects
    }
    
    private void ClearPaladinVisuals()
    {
        // Clear all Paladin visual effects
    }
}
```

---

## 1. Paladin Visual State Management

Add to BattleStage.cs (after existing fields):

```csharp
// Paladin-specific visual state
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
        zealCounter.transform.position = new Vector3(100f, 150f, 0); // Above hero
        
        var rect = UIFactory.Rect(zealCounter, "ZealCounter", Vector2.zero, 
            new Vector2(70f, 70f), Vector2.zero);
        rect.pivot = new Vector2(0.5f, 0.5f);
        
        // Background with glow effect
        zealBackground = rect.gameObject.AddComponent<Image>();
        zealBackground.color = new Color(1f, 0.85f, 0.35f, 0.3f);
        
        // Text display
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
    
    // Check for Relic of the Dawn blessing
    bool hasRelic = Has("RelicOfTheDawn");
    if (!hasRelic) return 0f;
    
    // Check blessing stage (1 = wall, 2 = healer, 3 = protector)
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
    // This would need to be implemented based on actual blessing logic
    // For now, assume stage 1 if Relic is active
    return 1;
}

bool IsPaladin => Classes.OrDefault(run.classId).id == "paladin";
```

---

## 2. Integration with Combat Flow

### Add to BattleStage.Strike() method:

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
        
        // PALADIN: Trigger Retribution visual if applicable
        if (IsPaladin && kind != StrikeKind.Miss)
        {
            // Check if this hit absorbed into barrier (absorbed > 0)
            // This would be passed via onImpact or checked from log
            PaladinOnEnemyHit(attacker, enemy);
        }
    }
}
```

### Add to BattleStage.OnCrit() method:

```csharp
void OnCrit(int taken, Enemy attacker)
{
    // ... existing code ...
    
    // PALADIN: Trigger Retribution visual
    if (IsPaladin)
    {
        PaladinOnEnemyHit(attacker, attacker);
    }
}
```

### Add to BattleStage.ShowHeal() method:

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
void PaladinOnEnemyHit(Enemy attacker, Enemy hitBy)
{
    if (!IsPaladin || !Alive) return;
    
    // Calculate Zeal amount (absorbed damage)
    // This would need the actual absorbed amount passed in
    int zealAmount = 5; // Placeholder - get from actual combat logic
    
    if (zealAmount > 0)
    {
        zealVisual = Mathf.Max(0, zealVisual + zealAmount);
        AddZealGlimmer();
        
        // Update Zeal counter text
        if (zealText != null)
        {
            zealText.text = zealVisual.ToString();
        }
    }
    
    // Trigger Retribution visual
    if (zealAmount > 0)
    {
        PaladinRetributionVisual(hitBy, zealAmount);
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

// Add a simple particle
void AddParticle(float x, float y, Color color, Vector2 direction)
{
    var rect = UIFactory.Rect(frame, "ZealParticle", Vector2.zero, 
        new Vector2(4f, 4f), new Vector2(x, y));
    rect.pivot = new Vector2(0.5f, 0.5f);
    
    var image = rect.gameObject.AddComponent<Image>();
    image.color = color;
    
    // Use existing TickSparks pattern
    var sparks = this as BattleStage;
    sparks.sparks.Add(image);
    sparks.sparkSpeeds.Add(direction * 80f);
    sparks.sparkAges.Add(0f);
}

// Retribution visual effect
void PaladinRetributionVisual(Enemy attacker, int damage)
{
    float enemyX = EnemyX(enemies.IndexOf(attacker));
    float enemyHeight = HeightFor(attacker.name);
    float popupY = Ground + enemyHeight + 20f;
    
    // Show damage popup with golden color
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
    var stage = this as BattleStage;
    stage.healParticles.Add(new HealParticle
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
        
        var stage = this as BattleStage;
        stage.sparks.Add(image);
        stage.sparkSpeeds.Add(direction);
        stage.sparkAges.Add(0f);
    }
}
```

---

## 4. Corrected Integration Example

### In Combat.cs where Battle is run:

```csharp
// Don't try to access Battle from BattleStage
// Instead, pass the battle reference to BattleStage when needed

partial class Battle
{
    // When logging a hit, include absorbed amount
    void LogHit(Enemy attacker, int absorbed, int healthDamage)
    {
        // ... existing code ...
        
        // Pass absorbed amount for visual effects
        log.Add($"Enemy hits you for {healthDamage} (absorbed: {absorbed}).",
            new Strike {
                heroTarget = true,
                kind = StrikeKind.Tick,
                popup = $"-{healthDamage}",
                absorbed = absorbed  // NEW: pass absorbed amount
            });
    }
}
```

### In BattleStage, read from log:

```csharp
void Tick(bool walking)
{
    // ... existing code ...
    
    if (IsPaladin)
    {
        // Process log entries for visual effects
        ProcessPaladinLogEffects();
    }
}

void ProcessPaladinLogEffects()
{
    // This would read from the TurnLog and trigger visual effects
    // based on what happened in the last turn
}
```

---

## Key Takeaways

1. **Visual effects are methods INSIDE BattleStage, not separate components**
2. **No `Battle.Instance` - use the battle reference passed via TurnLog or log**
3. **Use `Time.unscaledDeltaTime` for visual animations**
4. **`UIFactory.Label` returns `Text`**
5. **Access `IsPaladin` via `Classes.OrDefault(run.classId).id == "paladin"`**
6. **Use `enemies.IndexOf(enemy)` to find enemy index**
7. **No screen shake - use particle effects instead**