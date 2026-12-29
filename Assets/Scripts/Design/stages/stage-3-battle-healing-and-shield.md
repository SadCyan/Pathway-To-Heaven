# Stage 3 — Battle Healing Numbers and Shield HUD

Approved 2026-12-28; all rules below are final. Plan only; no code/assets. Detailed plan:
`../feedback-plan-detailed.md`. No out-of-battle heal popups; shield uses existing
`Icons/OffHand`, reserved lane, light-blue outline, translucent overlay, `HP current/max + X`.
**Builds on:** Stage 1 (`Chance Space:` logs, actual healer amount), Stage 1.5 (top-bar/run layout
and item levels), Stage 2 (potion helper returning actual restored HP).
**Amends Stage 1.5 top bar:** HP bar is horizontally centered with a fixed shield-icon lane
reserved on its left (see 3.3).

**Goal:** show actual HP restored as floating green `+N` numbers for in-battle heals, and show
battle shield state on the HP bar via the existing shield asset, translucent overlay, outline,
and exact numeric text.

### 3.1 Shared combat effect data (`TurnLog.cs`, `Combat.cs`, `SpellweaverBattle.cs`)

Extend `TurnLog` so the animation layer can replay battle healing and shield changes without
changing combat results:

- Add `public readonly List<int> shield = new List<int>();` — shield snapshot for every log line.
  Add `public Func<int> ShieldSource;` set by the `Battle` constructor (`() => shield`) so every
  `TurnLog.Add` records `ShieldSource?.Invoke() ?? 0`. Lines before a battle record 0; post-battle
  lines record 0 once `EndBattle` resets shield.
- Add a small heal-effect record and parallel list:
  ```csharp
  public struct HealFx { public bool hero; public int enemy; public int amount; }
  ```
  `TurnLog` keeps `List<List<HealFx>> heals` parallel to `lines`/`strikes`, plus a pending list.
  `QueueHeal(bool hero, int enemy, int amount)` ignores non-positive amounts. `Add(...)` attaches
  all pending heals to that line, clears pending, and appends an empty list for the next line.
  Hero heals use `hero=true, enemy=-1`; enemy heals use the enemy index. Every battle heal source
  is immediately followed by a log line; add a defensive `FlushHeals()` at battle end that
  attaches any stray pending heal to the previous line rather than inventing a log line.
- Keep `strikes` semantics unchanged; heal FX may attach to a damage line (lifesteal, Mana Siphon,
  Vampiric Touch, ability damage) or a non-strike line (Troll/Ghoul regeneration, future Paladin
  heal). Multiple heal events on one line stay separate entries (each shows its own `+N`) so no
  heal is hidden; existing alternating-side popup placement keeps simultaneous numbers readable.
- Move shared shield state out of `SpellweaverBattle.cs` into a battle-core partial (e.g.
  `BattleShield.cs`): `int shield;`, `void AddShield(int percentOfMax)` (or int-returning
  equivalent), and `void AddShieldAmount(int rawAmount)`. Both funnel through one helper that
  applies the existing `HeroPower.ShieldPower` multiplier, enforces
  `HeroPower.MaxShieldTimesHp = 2` (double max HP) cap, and writes the existing
  `A shield forms ({shield}).` log line. Preserve current integer rounding/minimum 1 behavior for
  percent-based shields. Non-positive raw amounts add nothing. Existing Spellweaver calls keep
  working; Paladin in Stage 5 calls the same API.
- Shield starts at 0 for every battle and `EndBattle()` resets it to 0 after the fight. Do not
  persist shield in `RunData`; outside battle/loading the HUD shows no shield.

### 3.2 Battle healing numbers (`Combat.cs`, `SpellweaverBattle.cs`, `BattleStage.cs`)

- Change `Battle.Heal(int amount)` to return the **actual restored HP** (`hero.hp` after minus
  before), capped by max HP and after the existing `Equipment.Healing` multiplier. Queue a hero
  `HealFx` only when restored > 0. Keep the existing `Math.Max(1, ...)` floor for positive raw
  heal requests; return 0 if hero dead or amount <= 0.
- `SpellweaverBattle.Restore`, `Proc` (Mana Siphon), `Damage` (lifesteal and Vampiric Touch), and
  future Paladin heals use the returning helper so all in-battle hero heal sources queue actual
  amounts automatically.
- Enemy Troll regeneration (and future Ghoul night enemy): compute actual restored HP, queue
  `QueueHeal(false, enemyIndex, actual)` before its existing `"regenerates N"` line (skip when
  actual is 0); keep the log line's wording.
- Out-of-battle heals show **no floating popup** and do not queue `TurnLog` heals:
  - Refactor `RunRules.Heal(RunData run, int rawAmount)` to apply `Equipment.Healing` once, cap at
    max HP, update HP, and return actual restored HP. Rest calls it with `maxHp * 3 / 10`.
  - Rest: if restored > 0 log `You rest and recover {restored} HP.`; if 0 log exactly
    `You rest, but you are already at full HP.`
  - Chance Space healer (Stage 1 formula): compute raw heal `floor(maxHp * pct / 100)` and pass
    through `RunRules.Heal` so `Equipment.Healing` is applied once; if restored > 0 keep
    actual-heal log (`Chance Space: A healer helps you. +{restored} HP.`); if 0 log exactly
    `Chance Space: a healer finds no wounds to mend.` No popup in either case.
  - Potion: Stage 2 `Shop.BuyPotion` returns actual restored HP; `ShopPopup` refreshes HUD/gold as
    usual. No popup and no special Stage 3 callback hook is required.
- `BattleStage`:
  - Extend `Popup` styling: strings starting with `+` are green `new Color(0.25f, 1f, 0.4f)`,
    bold, 32 px, with the existing black outline. Damage stays red, miss/dodge white.
  - Add `public void ShowHeal(bool hero, int enemyIndex, int amount)`: skip `amount <= 0`; resolve
    hero at `HeroX` or enemy via `EnemyX(index)`; skip missing/inactive enemies; call popup with
    `+{amount}`. No out-of-battle hero-heal entry is needed.
- `GameController.PlayMove`:
  - On each line, render attached heal effects at that line's moment: for strike lines, apply
    HUD snapshot and call `ShowHeal` for each attached heal inside the `onImpact` callback; for
    non-strike lines, update HUD then show attached heals as the line is revealed. Handle line 0
    defensively too.
  - Only in-battle heal FX are queued, so Rest/healer/potion never call `ShowHeal`.

### 3.3 Shield HUD and top-bar layout (`HealthBar.cs`, `RunMenu.cs`, `GameController.cs`)

**Top-bar amendment (Stage 1.5):** reserve a permanent shield-icon lane to the left of the HP bar
so the HP bar never moves when shield appears/breaks.

- Reserve a fixed `76×76` shield slot plus `12 px` gap immediately left of the HP bar. The
  existing shield asset is `Resources/Icons/OffHand` (the blue/gold shield PNG already in
  `Icons/`; no new `Shield.png`). Show the icon in that slot only while shield > 0; otherwise
  leave the slot empty.
- Keep the HP bar horizontally centered in the safe-area width with its width
  `min(720, safeWidth - 248)` (on full 1080 safe width: HP bar x≈180..900, shield lane x≈92..168;
  hamburger stays 88×76 at right margin 20, preserving a clear gap). On narrower safe widths the
  bar shrinks while centered and the shield lane stays reserved; layout depends only on safe
  width, never shield state. XP bar remains below aligned to the HP bar's left edge at 240×36
  (y≈-100). HUD row stays below; no overlap with hamburger/notches.
- `HealthBar` gets optional shield UI enabled for HP (disabled for XP):
  - Store `Image frameImage`, `Image shieldIcon` (`Icons/OffHand`), `Image shieldFill` (child of
    `inside`, created above HP fill and below label), `Text label`.
  - Shield inactive (`shield == 0`): icon and overlay hidden; frame border stays white; label is
    `HP {hp}/{maxHp}`.
  - Shield active (`shield > 0`): icon visible in reserved lane; HP bar frame/outline tinted
    light blue; translucent light-blue shield fill overlaid directly on top of the red HP fill
    (alpha ~0.55–0.65 so actual HP remains visible underneath), width
    `Mathf.Clamp01(shield / maxHp)`. When shield exceeds max HP, fill stays full-width (still
    translucent; optionally slightly brighter) while numeric text shows exact value.
  - Label changes to `HP {hp}/{maxHp} + {shield}` (spaces around `+`). Shield is defensively
    clamped to `0..2*maxHp`; exact cap is also enforced in battle logic.
- Add fields `int maxHp, shieldAmount` and update `Set(int hp, int maxHp, int shield = 0)` (keep
  2-arg overload forwarding 0). Keep existing HP-fill smoothing; shield overlay/icon/outline/text
  update immediately in `Set` and `Snap`, matching the current log snapshot.
- `GameController.SetHud(string text, int hp, int maxHp, int shield = 0)` passes shield into
  `healthBar.Set`. Update callers:
  - `RefreshHud`: shield 0 outside an active battle.
  - `PlayMove` initial line, non-strike lines, strike impact, and final HUD: pass matching
    `TurnLog.shield[line]` snapshot.
- Battle shield logs (`AddShield`/`AddShieldAmount`) and absorbed-hit lines already call `log.Add`,
  so their snapshots include the new shield; verify shield changes happen before adding their log
  line and `ShieldSource` sees current value. At battle end `RefreshHud` sets shield 0 and HUD
  overlay/icon/outline hide. Existing shield stat row on the stats screen remains unchanged.
- `RunMenu.ApplyRunLayout` / `TickRunMenu` own the top-bar geometry update; remove the old
  left-justified HP/XP placement so shield lane and centered HP bar stay consistent.

### 3.4 Verification (mobile-first)

- In-battle heals: attack with lifesteal shows red damage on enemy and green bold `+N` over hero
  at impact; amount matches actual restored HP after max-HP cap and `Healing Received`. With
  Vampiric Touch plus lifesteal on one strike, both heals appear as separate alternating popups.
- Mana Siphon and future Paladin heals show correct green `+N`; 0-restored heals show no popup.
  Troll/Ghoul regeneration shows green `+N` over the regenerating enemy.
- Out-of-battle heals (Rest, Chance Space healer, potion) show **no** floating popup. Rest logs
  actual restored HP or exact full-HP line; healer logs actual restored HP or exact zero line;
  potion changes HP by actual restored amount with no popup.
- Shield HUD states:
  - Before any shield: no shield icon, white HP border, no overlay, label `HP hp/max`, reserved
    lane empty; HP bar position matches centered layout.
  - Shield formed: existing shield icon appears in reserved lane; HP bar does not move; light-blue
    outline appears; translucent blue fill overlays HP from left with width shield/max HP; label
    reads `HP hp/max + X`.
  - Enemy hits shield: overlay and `+ X` shrink while HP stays; actual red HP visible through
    translucent overlay. Shield above max HP fills full bar and still shows exact `X` up to 2× max
    HP; further shield gain clamps at 2× max HP.
  - Shield breaks / battle ends / app relaunches outside battle: icon, outline, overlay disappear
    and label returns to `HP hp/max`; bar remains in same position and saved HP is unchanged.
- Layout: at 16:9 (720×1280 / 1080×1920), 18:9, 19.5:9, 20:9, 21:9 incl. notches/rounded safe
  areas, centered HP + reserved shield lane + hamburger + XP + HUD never overlap; shield on/off
  produces zero HP bar movement. Narrow safe widths shrink the HP bar while preserving lane/gaps.
- Replay saved mid-run turn at 1x and 4x speed: popups use real-time life, HUD/overlay matches each
  log snapshot, shield logs update before logged snapshot, and shield is battle-local after reload.
