# Third Wave — Stage 2: Balance & Scaling

Approved 2026-12-29; plan only. Adjusts enemy scaling, essence rewards/costs, and potion pricing. No new features.

---

### 2.1 Tone down enemy scaling past lap 9/14

**Goal:** Reduce HP/attack growth late-game to prevent exponential bloat.

**Proposed changes:**

- Apply a multiplier decay to scaling formulas past lap 9 and again past lap 14:
  - Laps 1–9: standard scaling (current formulas).
  - Laps 10–14: HP and attack multipliers ×0.75–0.85 (test to land near ×0.8).
  - Laps 15+: HP and attack multipliers ×0.6–0.7 (test to land near ×0.65).

**Example adjustment (pseudocode):**
```csharp
float GetScalingMultiplier(int lap)
{
    if (lap <= 9)   return 1.0f;
    if (lap <= 14)  return 0.8f;
    return 0.65f;
}
```

**Verification:** Check generated enemy stats for laps 9, 12, 15, 20, 30. Confirm late-game enemies are challenging but not overwhelmingly inflated.

**Files:** `EnemyScaling.cs` or equivalent.

---

### 2.2 Essence stat boost scaling

**Goal:** Reduce early essence boosts so players don't feel overly powerful before investing.

**Per-level stat boost curve:**
- Levels 1–5: **+1** per level (reduced from +2; "decrease the first 5 levels to be very low").
- Levels 6–10: **+1.5** per level (alternating +1/+2 if integers required).
- Levels 11–18: **+2** per level (current baseline).
- Levels 19–30: **+2.5** per level.
- Levels 31–50: **+3** per level.
- Levels 51+: **+3.5** per level (soft cap TBD).

**Implementation:**
```csharp
public static float StatBoostPerLevel(int essenceLevel)
{
    if (essenceLevel <= 5)   return 1.0f;
    if (essenceLevel <= 10)  return 1.5f;
    if (essenceLevel <= 18)  return 2.0f;
    if (essenceLevel <= 30)  return 2.5f;
    if (essenceLevel <= 50)  return 3.0f;
    return 3.5f;
}
```

**Files:** `EssenceRules.cs` or `RunRules.cs`.

---

### 2.3 Essence cost scaling

**Goal:** Lower early essence costs, scale gradually so mid-to-late investment feels rewarding but not punitive.

**Proposed tiers:**
- Levels 1–5: **~25%** of current cost.
- Levels 6–10: **~50%** of current cost.
- Levels 11–20: **~75%** of current cost.
- Levels 21–35: **~90%** of current cost.
- Levels 36+: **~100%** of current cost (full price).

**Verification:** Check gold cost for each level across the curve. Early upgrades should feel accessible; late upgrades should feel like a meaningful commitment.

**Files:** `EssenceRules.cs` or `RunRules.cs`.

---

### 2.4 Lap-based essence rewards with tiered bonuses

**Goal:** Increase essence income mid-to-late run to offset reduced early boosts and higher costs.

**Proposed structure:**
- Each completed lap grants a base essence reward (e.g., 1–3 essence per lap, depending on class/difficulty).
- Tiered bonus: extra essence granted at lap groups:
  - Laps 1–3: +0 bonus.
  - Laps 4–7: +1 bonus per lap.
  - Laps 8–12: +2 bonus per lap.
  - Laps 13–18: +3 bonus per lap.
  - Laps 19–24: +4 bonus per lap.
  - Laps 25+: +5 bonus per lap (capped or scaled to match overall run length).

**Example:**
- Lap 5 completion: base 2 + bonus 1 = 3 essence.
- Lap 15 completion: base 2 + bonus 3 = 5 essence.

**Implementation:** Add to lap-completion logic; store as a curve/lookup.

**Files:** Lap completion handler, `EssenceRules.cs` (curve).

---

### 2.5 Potion costs as % of player money with minimum floor

**Goal:** Make potion pricing scale with player wealth; early potions cheap, late potions expensive but affordable.

**Formula:**
```
cost = max(minCost, floor(playerGold × percentage))
```

**Proposed parameters:**
- `percentage`: ~5–8% of current gold (tune based on average gold per lap).
- `minCost`: ~5–10 gold (prevents trivially cheap potions early).
- Optional `maxCost`: ~200–300 gold (prevents exorbitant prices late run).

**Verification:** Check costs at various gold levels: 20g, 50g, 100g, 300g, 500g+. Ensure potions feel accessible mid-run but still meaningful late.

**Files:** `ShopPotions.cs` or equivalent pricing logic.

---

### Order

1. 2.5 Potion costs (simple formula swap).
2. 2.3 Essence cost scaling (curve adjustment).
3. 2.2 Essence stat boost scaling (curve adjustment).
4. 2.4 Lap-based essence rewards (moderate; affects economy).
5. 2.1 Enemy scaling (high impact; test carefully).

### Notes

- No saved-data changes.
- Playtest full runs after each change; balance shifts compound.
