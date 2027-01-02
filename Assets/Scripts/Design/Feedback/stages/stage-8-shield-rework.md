# Stage 8 — Shield 75/25 Rework

Approved 2026-12-28; final plan only (no code/assets). Builds on Stage 3 (shared shield HUD and
feedback) and Stage 5 (Paladin shield interactions). All shield sources share the rule.

### 8.1 Rule

A shield no longer absorbs a hit completely. After all pre-shield mitigation, every landed enemy
hit is split between shield and health:

```csharp
// shieldShare is the part offered to the shield; healthShare always remains for HP.
int shieldShare = damage * 75 / 100;          // integer floor
int healthShare = damage - shieldShare;       // includes the 25% and rounding remainder
int absorbed = Math.Min(shield, shieldShare);
shield -= absorbed;
int healthDamage = healthShare + (shieldShare - absorbed);
```

- `absorbed` is deducted from shield; `healthDamage` is deducted from `hero.hp` (clamped at 0 for
  death checks).
- If shield has enough for the share, it loses exactly 75% (floored) and health loses the rest.
- If shield has less than the share, it is fully consumed and health loses the remainder of the
  hit; no damage is created or lost.
- For any positive final hit, health takes at least 1 (for 1–3 damage, `shieldShare` is 0/1/2 and
  health always takes the remainder); a shield therefore never turns a hit into 0 HP damage.
- If `shield == 0`, nothing changes: health takes the whole hit.
- Shield break is `shieldAfter == 0` (previously `shieldBefore > 0 && shield == 0` for Avatar);
  remaining hits in a multi-hit attack are handled independently (full damage once broken).
- No change to shield creation: `BattleShield.AddShield`/`AddShieldAmount` keep `ShieldPower`,
  min-1 for positive percent shields, `2 × max HP` cap, and existing shield log line.

### 8.2 Order inside `Combat.EnemyHit`

1. Miss/blind/dodge checks (unchanged; dodges do not touch shield).
2. Enemy attack power + enrage, defense/minimum damage (25% of attack), crit, Deflect, gear
   Damage Reduction (unchanged).
3. Class pre-shield reduction: Paladin Aegis of Faith/Steadfast/Faithful Aegis when `shield > 0`
   (existing check before shield is touched); Summoner Ancestral Guard/Elder Ward is applied at
   the same pre-shield stage for Summoner.
4. **75/25 split** above (new).
5. Apply `healthDamage` to `hero.hp`; add hit log/strike with post-hit shield snapshot; call
   `PaladinAfterEnemyHit(enemy, absorbed, shieldBefore)` only if hero is alive (existing guard).
6. Existing `CheckVanish()` and Counter logic unchanged.

Examples (no other mitigation):

| Final hit | Shield before | Shield after | Health loss |
|---:|---:|---:|---:|
| 100 | 200 | 125 | 25 |
| 100 | 40 | 0 | 60 |
| 3 | 50 | 48 | 1 |
| 1 | 50 | 50 | 1 |
| 100 (1st of two hits) | 80 | 5 | 25 |
| 100 (2nd hit) | 5 | 0 | 95 |

### 8.3 Paladin and other shield interactions

- **Retribution:** `absorbed > 0` triggers once per landed enemy hit (including partial/insufficient
  shield absorption); amount/damage rules unchanged; `Wrathful Barrier` splash unchanged.
- **Avatar of Light:** triggers when a hit takes a positive shield to 0 and hero is alive, limited
  as before (`SecondDawn` etc.); heal/shield grants use normal helpers and can be reduced by the
  next hit under the same split. A shield that was already 0 does not trigger it.
- **Aegis of Faith / Faithful Aegis:** applied to the whole hit before the split while shield > 0,
  so both the shield share and health share benefit; unchanged threshold check (checked before
  split).
- **Consecration / Avatar damage bonus / other shield-presence checks:** still `shield > 0` before
  the hit; no changes.
- **Spellweaver Arcane Shield / Force Field / future Summoner shields:** all share
  `AddShield`/`AddShieldAmount` and the common split automatically through `EnemyHit`. Shield
  starts at 0 per battle and resets in `EndBattle`; never persisted in `RunData`.
- **HUD:** Stage 3 shield HUD remains `HP current/max + X`, reserved lane/icon, blue outline, and
  translucent overlay; overlay/label update from each log snapshot after shield loss. No layout
  changes.

### 8.4 Logs, popups, and copy

- Enemy hit line: `{enemy} hits/crits you for {healthDamage}{deflected} (shield absorbed {absorbed}).`
  when `absorbed > 0`; if no shield was absorbed keep existing `"{enemy} hits you for {healthDamage}."`
  (do not write `(shield absorbed 0)`). Keep shield snapshot after the split on that log line.
- Floating popup over hero shows health damage only (`-{healthDamage}`); it is always at least 1 on
  a landed hit, so the old `blocked` popup path is effectively unused (keep a defensive fallback if
  future 100% immunity exists). Do not add a second floating popup for shield loss; the log text
  and HUD overlay/`+X` communicate it.
- Update player-facing skill descriptions for shield skills (`Sacred Barrier`, `Crusader's Smite`,
  `Radiant Ward`, `Avatar of Light`, `Arcane Shield`, `Reinforced Shield`, `Force Field`, and any
  future Summoner shield text) and docs (`design.md`, `ClassDesign/Paladin.md`, `ClassDesign/Spellweaver.md`,
  `classes.md`) with a short note that a shield absorbs 75% of incoming damage and 25% still hits
  health. Keep existing skill numbers; changes are explanatory wording only.

### 8.5 Files / verification

Files: `Combat.cs`, `BattleShield.cs`, `PaladinBattle.cs` (comments/signature if needed), `Skills.cs`
(text), docs. `TurnLog.cs`/`HealthBar.cs` need no schema/visual change (existing shield snapshots
already work if shield is updated before logging).

Verification:

- With shield ≥ share: 100 hit → shield -75, HP -25; overlay/`+X` and log/popup match.
- With shield < share: shield consumed, HP takes 25% + shortfall; shield 0 and broken state.
- Tiny hit 1–3: HP always loses at least 1; no free block.
- No shield: full damage as before; shield cap 2× max HP and ShieldPower unchanged.
- Multi-hit enemy (Wolf) splits each hit; second hit full damage after break.
- Paladin: Aegis before split; Retribution triggers on any `absorbed > 0` once per hit; Avatar
  break triggers at shield 0 only when hero survives; existing guards/prevented death behavior
  preserved; shield resets after battle and on reload.
- HUD snapshots replay correctly at 1x and 4x; manual log text shows health damage and absorbed
  amount; spellweaver/paladin/new summoner shields all obey the same rule.
- Mobile layout unchanged; safe areas unaffected.
