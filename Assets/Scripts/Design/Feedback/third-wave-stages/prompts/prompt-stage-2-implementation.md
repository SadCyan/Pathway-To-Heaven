# Stage 2 Implementation: Balance & Scaling

Implement these changes on the existing Unity C# turn-based roguelite. This is a balance/economy stage only: no new features, no new skills/items, no saved-data schema changes, and no migrations. Preserve existing save compatibility, deterministic seeds/RNG order, offer/shop probabilities, combat mechanics, and UI patterns.

**Source of truth:** This prompt overrides `stage-2-balance-scaling.md`, `stage-2-implementation-analysis.md`, and `simulation-data.md` wherever they conflict. In particular, the original proposal for 2.1/2.2/2.4 is superseded, the enemy cutoff is **15 with continuous scaling**, the boss uses the existing Brute-based 2-3× HP / 1.2× ATK behavior, potion pricing **is included**, and enemy-kill/chance/boss essence **is also lap-scaled**.

Read the existing files before changing anything.

## Key Files

| Purpose | Path |
|---|---|
| Enemy roster, `EnemyKind.Spawn`, scaling formulas, boss/elite/random spawn | `Assets/Scripts/RogueBoard/Combat.cs` |
| `NewHero`, lap completion, `UpgradeCost`, boss/battle essence rewards | `Assets/Scripts/RogueBoard/RunRules.cs` |
| Chance event essence rewards (cache, ambush, bounty) | `Assets/Scripts/RogueBoard/ChanceEvents.cs` |
| Potion price, affordability, purchase | `Assets/Scripts/RogueBoard/Shop.cs` |
| Potion price display/button state | `Assets/Scripts/RogueBoard/ShopPopup.cs` |
| Upgrade tab labels (currently hardcoded) | `Assets/Scripts/RogueBoard/GameController.cs` |
| Save/run data (read-only reference; do not add fields) | `Assets/Scripts/RogueBoard/GameData.cs` |

## Resolved Decisions

- **Rounding:** Use half-up (`MidpointRounding.AwayFromZero`, the "Law of Perfect 5's") for all new Stage-2 calculations: essence costs, cumulative stat bonuses, scaled essence rewards, and potion price math where rounding/floor is specified. Preserve existing `Combat.cs` enemy HP/ATK `Math.Round` and defense truncation behavior.
- **Enemy scaling cutoff:** `15`, fixed as a private constant in `Combat.cs` (no settings/config UI; follow the existing const style). Laps 1-14 use the early curve; lap 15 is the first eased lap. **No stat drop at any lap** — late growth is anchored to lap 14.
- **Boss stats:** Keep the existing simulated boss behavior: boss is the Brute template scaled with the **normal** enemy `HealthScale(lap)` / `AttackScale(lap)`, then existing `hp *= 2.0 + rng.NextDouble()` and `attack *= 1.2`. Do **not** implement the separate `1.18^(lap-1)` / `1.09^(lap-1)` boss formulas from the analysis. Boss minions use normal scaling; Elite retains `1.8×` HP; the idol curse retains `1.15×` HP; Enrage is unchanged.
- **Essence stat boost brackets:** `1-5 / 6-10 / 11-20 / 21-35 / 36+` with per-upgrade values below. Sum the exact fractional bonus across purchased levels, then round the **total** once half-up in `NewHero`.
- **Essence cost tier convention:** `UpgradeCost(level)` receives the current (0-based) level. Use the analysis convention `level <= 5` → 25%, `<= 10` → 50%, `<= 20` → 75%, `<= 35` → 90%, `36+` → 100% (so current levels 0-5, i.e. the first six purchases, cost 25%).
- **Potion pricing:** `8%` of current gold, minimum `10`, maximum `300`, floor the percentage result, clamp to `[10, 300]`.
- **Non-lap essence scaling:** Scale boss, battle-kill, ambush, bounty, and essence-cache rewards by lap using cost-tier-style multipliers (details below). Lap completion uses its own separate tier table.
- **No saved-data changes:** Derive everything from existing `MetaData` levels, lap, and run gold. Do not add fields to `MetaData`, `RunData`, or `SaveData`.

---

## 1. Enemy Scaling (2.1)

**File:** `Assets/Scripts/RogueBoard/Combat.cs`

Replace the current constants `HealthPerLap = 1.36`, `EarlyAttackPerLap = 1.31`, `LateAttackPerLap = 1.17`, `EarlyLaps = 5`, and `AttackScale` with the following continuous piecewise curves (`ScalingCutoffLap = 15`):

```csharp
const int ScalingCutoffLap = 15;

// Laps 1-14: standard growth. Laps 15+: late growth anchored at lap 14 (no drop).
static double HealthScale(int lap) =>
    lap < ScalingCutoffLap
        ? Math.Pow(1.28, lap - 1)
        : Math.Pow(1.28, ScalingCutoffLap - 2) * Math.Pow(1.14, lap - (ScalingCutoffLap - 1));

static double AttackScale(int lap) =>
    lap < ScalingCutoffLap
        ? Math.Pow(1.20, lap - 1)
        : Math.Pow(1.20, ScalingCutoffLap - 2) * Math.Pow(1.10, lap - (ScalingCutoffLap - 1));
```

With cutoff 15 this means:
- Laps 1-14: HP `1.28^(lap-1)`, ATK `1.20^(lap-1)`.
- Laps 15+: HP `1.28^13 × 1.14^(lap-14)`, ATK `1.20^13 × 1.10^(lap-14)`.
- Growth from lap 14→15 uses the late factor (`×1.14` HP, `×1.10` ATK) and never decreases.

Defense (in `EnemyKind.Spawn`, inside the `new Enemy { ... }` initializer or before it): early linear growth, then 0.7× slope after lap 14, anchored at lap 14, preserving truncation (rounded down):

```csharp
double rawDefense = lap < ScalingCutoffLap
    ? defensePerLap * (lap - 1)
    : defensePerLap * ((ScalingCutoffLap - 2) + 0.7 * (lap - (ScalingCutoffLap - 1)));
defense = defense + (int)rawDefense;   // still rounded down
```

With cutoff 15: laps 1-14 = `defensePerLap × (lap-1)`; laps 15+ = `defensePerLap × (13 + 0.7 × (lap-14))`.

### `Spawn` signature and callers

Change `EnemyKind.Spawn` to accept already-computed scales instead of a per-lap base, because `Spawn` currently does `Math.Pow(healthPerLap, lap - 1)`. Keep the existing `Math.Round` for HP/attack:

```csharp
public Enemy Spawn(int lap, double healthScale, double attackScale)
{
    int health = (int)Math.Round(hp * healthScale);
    ...
    attack = (int)Math.Round(attack * attackScale),
    ...
}
```

Update **all** call sites:
- `BossFight` minions: `Spawn(lap, HealthScale(lap), AttackScale(lap))`.
- `BossFight` boss (`Kinds[1]`, Brute): `Spawn(lap, HealthScale(lap), AttackScale(lap))`; **keep** the existing `boss.hp = boss.maxHp = (int)Math.Round(boss.maxHp * (2.0 + rng.NextDouble()));` and `boss.attack = (int)Math.Round(boss.attack * 1.2);`. Do not remove/alter these multipliers, and preserve RNG call order.
- `RandomEnemies`: compute `double health = HealthScale(lap); double attack = AttackScale(lap);` once and pass both to every `Spawn`.
- `Elite`: `Spawn(lap, HealthScale(lap), AttackScale(lap))`; keep the `×1.8` HP modifier.
- Do not change `Fight`'s idol curse `×1.15` HP or `Battle`'s enrage logic.

---

## 2. Essence Stat Boost Tiers (2.2)

**File:** `Assets/Scripts/RogueBoard/RunRules.cs`

Current `NewHero` (lines ~20-39) uses flat `healthLevel * 10`, `attackLevel * 2`, `defenseLevel`. Replace with tiered per-purchase values:

| Purchased levels | HP per level | ATK per level | DEF per level |
|---|---|---|---|
| 1-5 | +8 | +1.5 | +0.8 |
| 6-10 | +10 | +2.0 | +1.0 |
| 11-20 | +12 | +2.5 | +1.2 |
| 21-35 | +15 | +3.0 | +1.5 |
| 36+ | +18 | +3.5 | +1.8 |

- Tier level counts are `{5, 5, 10, 15, int.MaxValue}` (cumulative boundaries 5/10/20/35/∞).
- Compute the exact cumulative `double` bonus for the owned level (`m.healthLevel` = number of HP upgrades purchased; a level-6 bonus includes five tier-1 purchases plus one tier-2 purchase). Then round the **total** once using `MidpointRounding.AwayFromZero` when constructing the hero:
  - `hp = 120 + roundHalfUp(HealthBonus(m.healthLevel))`
  - `attack = 18 + roundHalfUp(AttackBonus(m.attackLevel))`
  - `defense = 4 + roundHalfUp(DefenseBonus(m.defenseLevel))`
- Do **not** round each level or each tier chunk separately. Example: ATK level 11 = `5×1.5 + 5×2 + 1×2.5 = 20.0` → `+20` (not 21). HP level 5 = `+40`; DEF level 1 = `0.8` → `+1`; DEF level 3 = `2.4` → `+2`.
- Suggested helpers can return `double` or rounded `int`; if UI needs the next gain, expose a helper for the per-level gain of a stat at a given current level (see UI section).
- `StatsScreen.ShowMeta` calls `RunRules.NewHero(meta, 1)` so the menu preview updates automatically.

### UI labels (`Assets/Scripts/RogueBoard/GameController.cs`)

The Upgrade tab currently hardcodes button names at lines ~753-755:
```csharp
UpgradeButton(0, "+10 HP", m.healthLevel, 180);
UpgradeButton(1, "+2 Attack", m.attackLevel, 0);
UpgradeButton(2, "+1 Defense", m.defenseLevel, -180);
```
Update these labels dynamically to show the **next purchase's** gain for the current level, e.g. `+8 HP`, `+10 HP`, `+12 HP`, `+15 HP`, `+18 HP`; Attack `+1.5` / `+2` / `+2.5` / `+3` / `+3.5`; Defense `+0.8` / `+1` / `+1.2` / `+1.5` / `+1.8` (trim trailing `.0`; use invariant formatting). The cost in `UpgradeButton` already calls `RunRules.UpgradeCost(level)` and will update automatically.

---

## 3. Essence Upgrade Cost Scaling (2.3)

**File:** `Assets/Scripts/RogueBoard/RunRules.cs`

Replace `public static int UpgradeCost(int level) => 5 * (level + 1);` with:

```csharp
public static int UpgradeCost(int level)
{
    int baseCost = 5 * (level + 1);
    double multiplier;
    if (level <= 5)       multiplier = 0.25;
    else if (level <= 10) multiplier = 0.50;
    else if (level <= 20) multiplier = 0.75;
    else if (level <= 35) multiplier = 0.90;
    else                  multiplier = 1.00;

    return (int)Math.Round(baseCost * multiplier, MidpointRounding.AwayFromZero);
}
```

`level` is the current 0-based level in `MetaData`. So current levels 0-5 (the first six purchases) use 25%, 6-10 use 50%, 11-20 use 75%, 21-35 use 90%, and 36+ use 100%.

Expected examples (half-up):
- Level 0: `5 × 0.25 = 1.25` → `1`
- Level 1: `10 × 0.25 = 2.5` → `3`
- Level 5: `30 × 0.25 = 7.5` → `8`
- Level 6: `35 × 0.50 = 17.5` → `18`
- Level 10: `55 × 0.50 = 27.5` → `28`
- Level 20: `105 × 0.75 = 78.75` → `79`
- Level 35: `180 × 0.90 = 162`
- Level 50: `255 × 1.00 = 255`

`BuyUpgrade` and the Upgrade tab UI already call `UpgradeCost`; no other cost callers exist.

---

## 4. Lap-Based Essence Rewards (2.4)

**Files:** `Assets/Scripts/RogueBoard/RunRules.cs`

Add a static helper on `RunRules` and use it at lap completion (`Advance`, currently lines ~127-130). Reward is based on the **completed lap** (`run.lap` before `FinishLap` increments it), matching the existing log/lap flow:

```csharp
public static int LapEssenceReward(int lap)
{
    int baseReward = 2;
    int bonus;
    if (lap <= 5)       bonus = 0;
    else if (lap <= 10) bonus = 1;
    else if (lap <= 20) bonus = 2;
    else if (lap <= 35) bonus = 3;
    else if (lap <= 50) bonus = 5;
    else if (lap <= 75) bonus = 8;
    else if (lap <= 100) bonus = 12;
    else if (lap <= 150) bonus = 18;
    else if (lap <= 200) bonus = 25;
    else if (lap <= 300) bonus = 35;
    else if (lap <= 450) bonus = 50;
    else if (lap <= 600) bonus = 70;
    else                bonus = 100;
    return baseReward + bonus;
}
```

Total rewards by lap: 1-5 → 2; 6-10 → 3; 11-20 → 4; 21-35 → 5; 36-50 → 7; 51-75 → 10; 76-100 → 14; 101-150 → 20; 151-200 → 27; 201-300 → 37; 301-450 → 52; 451-600 → 72; 601-777 → 102.

Update lap completion in `Advance`:
```csharp
int reward = LapEssenceReward(run.lap);
save.meta.essence += reward;
save.meta.bestLap = Math.Max(save.meta.bestLap, run.lap);
result.log.Add($"Lap {run.lap} complete! +{reward} essence.");
```
Keep boss-lap flow unchanged: boss is fought first; only if the hero survives does the lap reward/boost apply.

---

## 5. Lap-Scaled Non-Lap Essence Rewards

**Files:** `Assets/Scripts/RogueBoard/RunRules.cs`, `Assets/Scripts/RogueBoard/ChanceEvents.cs`

Add a shared helper on `RunRules` (usable from the partial class and `ChanceEvents.cs`) that scales a base essence amount by lap and rounds the final result half-up:

```csharp
public static double LapEssenceMultiplier(int lap)
{
    if (lap <= 5)       return 1.00;
    else if (lap <= 10) return 1.25;
    else if (lap <= 20) return 1.50;
    else if (lap <= 35) return 1.75;
    else if (lap <= 50) return 1.90;
    else                return 2.00;
}

public static int ScaledEssenceReward(int baseEssence, int lap) =>
    (int)Math.Round(baseEssence * LapEssenceMultiplier(lap), MidpointRounding.AwayFromZero);
```

Apply this helper to all non-lap essence sources (leave lap completion on `LapEssenceReward` above):
- **Boss victory** — `RunRules.BossFight` (line ~295): base `5`. Add `ScaledEssenceReward(5, run.lap)` and update the log line `The Warlord falls! +{gold} gold, +{essence} essence.` (e.g. boss lap 7 → 6 essence; lap 14 → 8; lap 42 → 10).
- **Battle victory** — `RunRules.Resolve` `SpaceType.Battle` (line ~379): base `1`. Add `ScaledEssenceReward(1, run.lap)` and log `+{essence} essence.` (lap 1-10 → 1; lap 11+ → 2).
- **Essence cache (chance event)** — `ChanceEvents.Chance` (line ~92): base `CacheEssence` = `3`. Add `ScaledEssenceReward(CacheEssence, run.lap)` and log `+{essence} essence.`.
- **Ambush victory** — `ChanceEvents.Ambush` (line ~166): base `1`. Add `ScaledEssenceReward(1, run.lap)` and log `+{essence} essence.`.
- **Bounty victory** — `ChanceEvents.FightBounty` (line ~242): base `1`. Add `ScaledEssenceReward(1, run.lap)` (optionally mention it in the log; preserve reward resolution flow).

Do not change the base amounts, event probabilities, or `CacheEssence` constant other than scaling the awarded result. Other reward types (gold/XP/items) are unchanged.

---

## 6. Potion Costs as % of Gold (2.5)

**Files:** `Assets/Scripts/RogueBoard/Shop.cs`, `Assets/Scripts/RogueBoard/ShopPopup.cs`

Replace the flat `public const int PotionCost = 30;` with dynamic pricing based on current run gold:

```csharp
public const int PotionCostPercent = 8;
public const int PotionMinCost = 10;
public const int PotionMaxCost = 300;

public static int PotionCost(RunData run)
{
    int gold = Math.Max(0, run?.gold ?? 0);
    int percentCost = gold * PotionCostPercent / 100;   // floors for non-negative ints
    return Math.Min(PotionMaxCost, Math.Max(PotionMinCost, percentCost));
}
```

Expected costs: 20g → 10; 50g → 10; 100g → 10; 300g → 24; 500g → 40; 3750g → 300; 4167g+ → 300. Formula is `min(300, max(10, floor(gold × 0.08)))`.

Update all usages:
- `Shop.CanBuyPotion(run)`: `!run.potionSold && run.gold >= PotionCost(run)`.
- `Shop.BuyPotion(run)`: compute `int cost = PotionCost(run);` once, check affordability, then `run.gold -= cost;`.
- `ShopPopup.cs` line ~118: display `Shop.PotionCost(run).ToString()`.
- `ShopPopup.cs` line ~121: darken when `run.gold < Shop.PotionCost(run)`.
- Black market behavior (`potionSold = true`, no potion) is unchanged. Potion healing/consumption behavior is unchanged.

---

## Order

1. Potion pricing (2.5) — isolated formula + UI display.
2. Essence cost scaling (2.3) — isolated function; update UI labels alongside 2.2.
3. Essence stat boost tiers (2.2) — `NewHero` calculation + Upgrade tab labels.
4. Lap essence rewards + lap-scaled kill/chance/boss essence (2.4) — economy updates.
5. Enemy scaling formulas + `Spawn` signature/callers (2.1) — highest combat impact; verify carefully.

## Verification Checklist

- **Compile:** Unity C# project builds with no new errors/warnings; no `UnityEngine` introduced into rule files.
- **Enemy scaling:**
  - Laps 1-14 use HP `1.28^(lap-1)`, ATK `1.20^(lap-1)`, DEF `base + floor(defensePerLap × (lap-1))`.
  - Lap 14→15 has **no drop**: HP ×1.14, ATK ×1.10, DEF increases by roughly `0.7 × defensePerLap` (truncated); laps 15+ continue from lap-14 values.
  - Check generated HP/ATK/DEF at laps 5, 9, 14, 15, 20, 30, 50.
  - Boss at laps 7, 14, 21 uses normal scaled Brute stats, then `2-3×` HP and `×1.2` ATK; minions use normal scaling; Elite `1.8×` HP unchanged; no extra RNG calls introduced.
- **Essence costs:** Verify levels 0, 1, 5, 6, 10, 20, 35, 50 match examples above; Upgrade tab cost/affordability updates automatically.
- **Essence stat boosts:** Verify stats at levels 0, 5, 6, 10, 11, 20, 21, 35, 36, 50 using cumulative double + one half-up round (e.g. HP lvl 5 `+40`, lvl 36 `+453`; ATK lvl 11 `+20`; DEF lvl 1 `+1`, lvl 3 `+2`, lvl 35 `+44`). StatsScreen preview reflects new starting stats; Upgrade tab labels show next tier gain (e.g. `+8 HP`, `+1.5 Attack`, `+0.8 Defense`).
- **Lap rewards:** Verify `LapEssenceReward` at laps 5, 6, 10, 11, 20, 21, 35, 36, 50, 100, 200, 300, 450, 600, 777; log shows actual awarded amount; boss lap only awards after surviving boss.
- **Non-lap essence:** Verify battle/ambush/bounty base 1 → 1 until lap 10 then 2 from lap 11; cache base 3 → 3 / 4 (lap 6) / 5 (lap 11) / 6 (lap 36+); boss base 5 at lap 7 → 6, lap 14 → 8, lap 42 → 10.
- **Potion:** Verify costs at 20g/50g/100g/300g/500g/3750g/4167g; display and grey-out state update after gold changes; purchase deducts computed cost and sets sold; black market still has no potion.
- **Persistence/determinism:** No saved-data fields changed; existing saves load with same schema; deterministic seeds/offers unaffected; no migration needed.
