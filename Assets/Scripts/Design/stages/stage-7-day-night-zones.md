# Stage 7 — Day/night cycle, zones, and night rules

**Status:** Approved (2026-12-28)
**Part of:** First Feedback stage plan (`../feedback-plan-detailed.md`). Planning only; no code is
changed by this document.

**Goal:** add a 7-lap day/night cycle and 21-lap zones derived from `run.lap`, zone-only HUD naming,
Forest/Rocky scenery with night palettes, night enemies and first-turn rule, battle-local poison/
bleed debuffs, night rewards, night boost tiles, and the night black market.

### 7.1 World rules, transitions, and night rewards (`WorldRules.cs`, `RunRules.cs`, `ChanceEvents.cs`)

Pure `WorldRules` (no UnityEngine types; every helper treats `lap < 1` as 1):

```csharp
public const int DayLaps = 4, NightLaps = 3, CycleLength = 7;
public const int CyclesPerZone = 3, LapsPerZone = CycleLength * CyclesPerZone; // 21
public static int LapInCycle(int lap) => ((lap - 1) % CycleLength) + 1;       // 1..7
public static bool IsNight(int lap) => LapInCycle(lap) > DayLaps;             // 5..7
public static int CycleInZone(int lap) => ((lap - 1) % LapsPerZone) / CycleLength + 1;
public static int ZoneIndex(int lap) => (lap - 1) / LapsPerZone + 1;           // 1-based
public static int ZoneId(int lap) => (lap - 1) / LapsPerZone;                  // 0-based
public static int LapInZone(int lap) => (lap - 1) % LapsPerZone + 1;
public static int PhaseStep(int lap) => IsNight(lap) ? LapInCycle(lap) - DayLaps : LapInCycle(lap);
public static int PhaseLength(int lap) => IsNight(lap) ? NightLaps : DayLaps;
public static string PhaseLabel(int lap) => IsNight(lap) ? "Night" : "Day";
public static string ZoneName(int lap);       // Forest, Rocky Outcrop, or "Zone {ZoneIndex}"
public static string EnterZoneLine(int lap);  // "You enter ..." transition line
```

- `ZoneDef` table: `forest`/`Forest`, `rocky_outcrop`/`Rocky Outcrop`; later zones use `Zone {ZoneIndex}`.
  `EnterZoneLine` gives `You enter the Rocky Outcrop.` (zone 2) and `You enter Zone N.` later.
- Only `run.lap` is stored; phase/zone are derived, so old saves load in the right phase/zone. Laps
  1-4 day, 5-7 night; repeat per 7-lap cycle; 3 cycles = 21 laps per zone. Zone 1 = laps 1-21;
  lap 22 starts zone 2 (Rocky Outcrop), day. Bosses at laps 7/14/21 remain aligned with the last
  night of each cycle. New runs start in Forest day.
- `FinishLap`: capture `oldLap` before `run.lap++`; after `boosted.Clear()`, soulbound level-up, and
  `"The board reshuffles."`, add transition lines in phase-then-zone order before `Advance`:
  - day→night: `Night falls. Enemies act first and night creatures appear; gold and XP rewards rise.`
  - night→day: `Day breaks.`
  - new zone: `WorldRules.EnterZoneLine(run.lap)`
  - Lap 22 order: `Day breaks.` then `You enter the Rocky Outcrop.`
- Zone changes affect scenery, night roster, and phase rules only. No stat/gear/gold/board reset;
  lap difficulty and boss cadence are unchanged.
- **Night rewards:** helpers apply after existing lap scaling and event multipliers, rounding to
  the nearest whole with `Math.Round`:
  - `NightBattleXp(run, amount)` = `amount` × 1.33 at night (e.g. 10→13, 20→27, 50→67).
  - `NightGold(run, amount)` = `amount` × 1.20 at night (e.g. 35→42, 100→120).
  - Gold gains: battle victory, boss, treasure, ambush (double applied first), Chance purse,
    Cursed Idol payout, Gambler win, and reward sell. `IdolPayout` and `SellPrice` include the
    night multiplier so buttons/logs show the actual amount; `Bet` stays the unboosted wager and
    Gambler winnings use `NightGold(Bet)`. Losses, costs, shop prices, and starting gold are
    unaffected. Logs show the final awarded gold.
  - XP gains: battle victory, boss, ambush, and bounty Elite use `NightBattleXp`; training-dummy
    and other non-battle XP do not. Reward logs keep their wording; level-up logs are unchanged.
  - Update `EventPopups` Gambler description to show actual win/lose amounts when they differ at
    night (`4 to 6 wins X; 1 to 3 loses Y`); its wager button still shows `Bet`.

### 7.2 HUD indicator and scenery (`GameController.cs`, `RunMenu.cs`, `LandscapeView.cs`, `RogueBoardSceneBaker.cs`)

- **HUD indicator:** the indicator shows only the current zone name — never phase, day/night,
  lap-in-cycle, or cycle progress (e.g. `Forest`, `Rocky Outcrop`, `Zone 3`).
  - Add `worldLabel` in `GameController.BuildScreen` as `root` child `WorldLabel` (reused in baked
    scenes): right-aligned single line, font 26, best-fit min 14, no wrapping.
  - Place on the XP row: anchor top-right, top `-100`, right edge `20` from the root's right edge,
    height `28` (bottom `-128`, above the Lap/coin/Level row starting at `-128`).
  - Width is owned by `RunMenu.ApplyRunLayout`/`TickRunMenu` alongside dynamic HP/XP sizing:
    `xpRight = xpFrame.anchoredPosition.x + xpFrame.sizeDelta.x / 2`;
    `width = max(1, root.width / 2 - 20 - xpRight - 12)`. This keeps a 12 px gap from the XP bar and
    stays clear of the hamburger button (bottom `-96`) and centered HUD row.
  - Full text is always `WorldRules.ZoneName(run.lap)`. Best-fit handles narrower safe areas; no
    phase/cycle fallback text exists. Stage 2 structured HUD snapshots/coin icon are unchanged.
- **Refresh:** `RefreshWorldOverlay()` called from `RefreshHud()` (covers ShowRun/Continue/StartRun,
  lap changes, FinishLap, and end of PlayMove) reads `run.lap`, sets `worldLabel.text`, and calls
  `landscape.SetWorld(WorldRules.ZoneId(lap), WorldRules.IsNight(lap))`. No temporary banner;
  transition log lines plus scenery/zone-name change announce the lap.
- **Scenery (`LandscapeView`):** store sky `Image`, orb rect/image, layer `RawImage`s, and cached
  Forest/Rocky textures. Add `SetWorld(int zoneId, bool night)` with an early-out when the effective
  visual zone (`0` Forest, `1+` Rocky) and night flag are unchanged. Constructor starts Forest day;
  scrolling `Tick` is unchanged.
  - Forest uses `Resources/UI/Landscape0..2`; Rocky uses `Resources/UI/Rocky0..2` if present, else
    generates and caches `CreateLayerTexture(1, i)`. Zone 2+ reuses Rocky layers/palette.
  - Palettes: Forest day = current light-blue sky/yellow sun/untinted layers; Forest night = deep
    navy sky, pale moon, cooler/darker layer tint. Rocky day = dusty blue-gray sky, warm sun,
    untinted gray/brown layers; Rocky night = dark navy sky, pale moon, cool dark layer tint.
  - Recolor/resize the same rounded orb for sun/moon (70→60 px); no separate orb PNG or starfield.
    `BossWarning`/`BattleStage` remain above scenery.
  - Keep `CreateLayerTexture(int index)` as Forest wrapper and add
    `CreateLayerTexture(int zoneId, int index)`. Zone 1+ uses the same code-generated style as
    Forest: transparent 512×256, seamless periodic silhouettes, flat colors, far/mid/near depth
    layers, generated in code. Rocky layers draw jagged gray/brown ridges and rock spires/boulders
    (far slate ridge, mid brown-gray crags, near dark spire silhouettes) using periodic wave/peak
    profiles like Forest's mountains/hills/treeline.
  - `RogueBoardSceneBaker.EnsureLandscapeAssets` also writes missing `Rocky0..2.png` from
    `CreateLayerTexture(1, i)` and applies the same importer settings as Forest. Runtime generation
    remains the fallback when PNGs are absent.

### 7.3 Night enemies, first turn, and enemy-inflicted debuffs (`Combat.cs`, `BattleStage.cs`, `TurnLog.cs`, `RunRules.cs`)

- `EnemyKind` gains `nightOnly` (default false), `poisonChance`/`bleedChance` (default 0); `Enemy`
  copies the trait chances on spawn. Add the night roster (placeholder stats, tune after playtest):

| Enemy | HP | ATK | DEF | DEF/lap | SPD | Trait | Unlock |
|---|---|---|---|---|---|---|---|
| **Dire Wolf** | 32 | 8 | 0 | 0.5 | 10 | hits 3 | firstLap 5, `nightOnly` |
| **Ghoul** | 42 | 10 | 2 | 1.0 | 5 | regen 5% | firstLap 5, `nightOnly` |
| **Banshee** | 34 | 12 | 1 | 0.5 | 7 | pierce 50% | firstLap 5, `nightOnly` |
| **Spider** | 28 | 8 | 2 | 0.5 | 8 | 35% poison on hit | firstLap 5, `nightOnly` |
| **Bat** | 24 | 7 | 0 | 0.5 | 11 | 35% bleed on hit | firstLap 5, `nightOnly` |

- **Pool selection:** one weighted helper used by random battles, boss minions, and bounty Elite.
  Day excludes all `nightOnly` kinds. At night, eligible base kinds have weight 1 and eligible
  `nightOnly` kinds (all five) weight 2 (duplicate entries for weighted pick). Existing enemy-count
  rules and lap scaling are unchanged. `RandomEnemies(lap, rng)` uses `WorldRules.IsNight(lap)` so
  call sites do not change; `BossFight` minions use the night pool while the boss stays Warlord;
  `Elite` by day is only Troll/Ogre and at night adds all `nightOnly` kinds with night-only weight 2.
  Regular battles, ambushes, bounties, and boss minions all inherit the pool from `run.lap`.
- **BattleStage:** fallback height/colors: Dire Wolf `32*SpriteScale` dark slate `(0.22,0.28,0.35)`;
  Ghoul `68*SpriteScale` sickly green `(0.45,0.6,0.35)`; Banshee `78*SpriteScale` pale cyan
  `(0.65,0.85,0.9)`; Spider `28*SpriteScale` dark violet `(0.3,0.15,0.35)`; Bat `28*SpriteScale`
  charcoal purple `(0.3,0.25,0.4)`. Optional sprites load from `Resources/Characters/DireWolf.png`,
  `Ghoul.png`, `Banshee.png`, `Spider.png`, `Bat.png`; map display name `Dire Wolf` to art name
  `DireWolf`. Colored fallbacks work without new art.
- **Turn order:**
  - `Battle` reads `night = WorldRules.IsNight(run.lap)`.
  - In `Run`, `bool enemiesFirst = round == 1 && (ambush || night);` feeds both enemy-turn loops.
    Round 1 at night: all living enemies (including slower ones and bosses) act before the hero.
    Rounds 2+ keep existing speed order; night + ambush uses one enemy phase, not two. Stage 5
    `PaladinRoundStart` stays before turns.
  - At the top of `Battle.Run`, when `night && !ambush`, log `Night: enemies act first.` before
    `CheckVanish`/start-of-battle hooks. Night ambush keeps only the existing ambush line. Day
    behavior is unchanged.
- **Spider/Bat debuffs:**
  - Battle-local state only (`poisoned`/`bleeding` flags on `Battle`), never in `RunData`/saves, and
    cleared on every battle start and `EndBattle` regardless of outcome. They never affect
    out-of-combat heals, stats page, or later battles.
  - **Application:** after a landed enemy hit (not miss/dodge; a hit fully absorbed by shield still
    counts), if the hero is alive, Spider rolls 35% for poison and Bat rolls 35% for bleed. A
    successful roll sets that debuff active for the rest of the battle; it does not stack and a
    repeat roll only logs when newly applied. Log `"{enemy.name} poisons you. Defense reduced by 10%."`
    and `"{enemy.name} makes you bleed. Healing reduced by 25%."`.
  - **Poison:** incoming enemy defense calculation uses `defense = defense * 90 / 100` after
    `enemy.pierce` (minimum 0). At end of each round while active, poison deals 3% of the hero's
    maximum HP as direct HP loss.
  - **Bleed:** every positive in-battle heal through `Battle.Heal` (skills, lifesteal, Paladin,
    etc.), after gear/run healing bonuses, is multiplied by `75 / 100` with a minimum of 1. At end
    of each round while active, bleed deals 5% of the hero's maximum HP as direct HP loss.
  - Both round-end ticks happen after enemy turns/enemy damage-over-time and before enemy
    regeneration, poison then bleed; each is rounded to nearest and min 1, ignores defense, shield,
    and damage reduction, cannot miss or be dodged, and can kill the hero (skip the second tick if
    the first kills). If both are active they tick independently.
  - Log ticks as `"Poison deals {n} to you."` / `"You bleed for {n}."` with red popup
    `-{n} [poison]` / `-{n} [bleed]` over the hero. Extend `Strike` with `heroTarget` and let
    `BattleStage` show a self-targeted `StrikeKind.Tick` over the hero without an attacker leap;
    `TurnLog` snapshots update HP with each tick.

### 7.4 Night boost tiles and run bonuses (`GameData.cs`, `ItemLevels.cs`, `HeroPower.cs`, `Equipment.cs`, `RunRules.cs`, `Classes.cs`)

- **Data:** `Equipment.StatCount = (int)Stat.Counter + 1`; add `RunData.bonusStats`
  (`int[StatCount]`, **tenths of a percentage point**: +1% = 10, +1.5% = 15). `NewHero` creates a
  zeroed array; `Equipment.Normalize` initializes/resizes old saves preserving existing entries;
  `GameController.Start` already calls it. Saved by JsonUtility, reset by a new run, absent on
  inactive runs until normalized.
- **Classes:** `ClassDef` gains `bool canShield` (Spellweaver/Paladin true, Shadowblade false) and
  `Classes.CanShield(string classId)`. `ShieldPower` random night boosts are excluded for classes
  without shields.
- **Reading bonuses:** add `Equipment.TotalTenths(run, stat)` (raw summed gear tenths) and make
  `Equipment.Total` its `Whole(...)` value for item tooltips. `HeroPower`'s private per-stat helper
  uses `Equipment.Whole(Equipment.TotalTenths(run, stat) + RunBonus(run, stat))` with safe bonus
  array read, so gear + run tenths are summed and rounded once exactly as today; all capped getters
  apply caps after that total (overflow rules for Crit/Deflect remain), uncapped `ExtraAttack`,
  `AoeDamage`, `HealingReceived`, and `ShieldPower` stack. `Equipment.Healing(run, amount)` routes
  through `HeroPower.Healing(run)` so Rest, potions, Chance Space healers, lifesteal, and in-battle
  heals include the bonus. `StatSheet` totals and capped-yellow values update automatically; no
  separate bonus section.
- **Roll rules:** `RunRules.Boost(RunData run, Random rng, TurnLog log)` replaces
  `Boost(HeroStats...)`; `Resolve` passes `run`.
  - Always apply the existing primary boost first (1/3 each: +3 attack, +1 defense, or +15 max HP
    and heal 15; existing log line unchanged). Day stops here.
  - At night, roll `rng.Next(100) < 20`; on success also choose uniformly one eligible secondary
    stat: all 12 for shield-capable classes, 11 excluding `ShieldPower` for Shadowblade. Add
    `SecondStrike` +15 tenths (+1.5%) and every other eligible stat +10 tenths (+1%); log
    `Night bonus: +1.5% 2nd hit.` / `Night bonus: +1% {StatName}.` (format tenths with at most one
    decimal). This is in addition to, not instead of, the primary boost.
  - Boosts stack indefinitely; caps still apply through `HeroPower`. Selection is at landing time,
    so Shifting Ground spaces converted to `StatBoost` follow night/day rules. Lap-complete boosts,
    skill upgrades, and shop training are unaffected.

### 7.5 Black market (`ChanceEvents.cs`, `Shop.cs`, `ShopPopup.cs`, `GameData.cs`, `RunRules.cs`)

- **Trigger:** only when resolving a `SpaceType.Chance` at night, before normal chance-event
  selection, roll `rng.Next(100) < 5` (`BlackMarketChancePercent = 5`, placeholder). On a hit,
  skip the normal Chance event, set up the market via `Shop.OpenBlackMarket(run, rng)`, and log
  `Chance Space: You find a black market.` The board tile stays `Chance`. Day and non-triggered
  night Chance spaces keep all existing events/weights.
- **Stock and prices:** 3 fresh class-appropriate gear offers at `Equipment.ClampLevel(run.lap)`
  item level, deduped among themselves, each rarity from `Shop.RollBetter(run.lap, rng)` (the
  existing guaranteed rare-or-better table); no Star Up/upgrade offers, no lucky-stop bonus or
  discounts, no training, no potion. Roll one shop-wide markup uniformly 30-80% inclusive for the
  visit; `ShopOffer.fullPrice` is typical `Shop.BasePrice(rarity)`, `price =
  (fullPrice * (100 + markup) + 50) / 100` (round half up), and store
  `RunData.blackMarket`/`blackMarketMarkup` for display/persistence. All three cards use the same
  purchase confirmation, gold-icon price row, affordability/darkened/sold states, and `Shop.CanBuy`/
  `Buy` guards as normal gear (marked-up price charged; no old-price strikethrough).
- **UI:** `ShopPopup.Build` branches on `run.blackMarket`: title `Black Market`, note
  `Rare gear, prices {markup}% above normal.`, same three offer cards, hide training/potion, and show
  a single wide `Leave Black Market` button in their place (same 940-wide panel/vertical rhythm,
  fits all aspect ratios). Normal shop rendering is unchanged when the flag is false.
- **Flow/save:** `Shop.OpenBlackMarket` sets `shopPending` plus stock and flags; after the move
  animation `ShowPending` opens the market modal (blocking roll as usual). Stock, markup, and flag
  are serialized, so quit/reload restores the open market. `LeaveShop` logs
  `You leave the black market.`, clears `shopPending`/`blackMarket`/markup, and continues any
  `stepsLeft` normally. Normal `Shop.Open` clears the black-market flags; new runs start false.

### 7.6 Balance and verification

- Boundary laps 1, 4, 5, 7, 8, 12, 14, 15, 19, 21, 22, 43: phase/cycle/zone/boss alignment and
  `ZoneName`/`EnterZoneLine` correct; old saves at various laps load with right zone/phase/scenery
  and normalized `bonusStats`; lap-22 log order exact; no stat/gear/gold reset on zone change.
- Night rewards: every gold source listed gains 20% at night (including ambush double, idol payout,
  gambler win, reward sell), losses/costs unchanged, every battle XP source gains 33% including
  ambush/boss/bounty while dummy is unchanged, day values unchanged, all displayed amounts match
  awarded amounts, and rounding examples match.
- HUD/scenery: label text is only `Forest`/`Rocky Outcrop`/`Zone N`, never phase/cycle; placement
  clears XP/menu/HUD across 16:9, 18:9, 19.5:9, 20:9, 21:9 with notches/rounded safe areas;
  updates on load/lap transitions; Forest unchanged; Rocky PNGs generated or runtime fallback;
  zone 3+ reuses Rocky without crashing; night/sun/moon palettes switch correctly.
- Night enemies: all five appear only at night in random battles, boss minions, bounties, and
  ambushes; day pools unchanged; night-only weight 2; boss remains Warlord; turn order applies
  round 1 to all night fights including bosses/bounties, rounds 2+ stay speed-ordered, night+ambush
  single enemy phase, day non-ambush unchanged, `Night: enemies act first.` once.
- Debuffs: only landed hits trigger; shield-absorbed hits still count, miss/dodge do not; poison
  applies -10% defense after pierce, bleed reduces post-bonus in-battle healing by 25%; 3%/5% ticks
  occur each round, min 1, direct HP loss ignoring defense/shield/DR, both can tick, popups/logs
  match, non-stacking, no out-of-combat effect, cleared after victory/defeat, work with all classes
  and Paladin healing/shield hooks.
- Night boost tiles: primary always applies; 20% secondary roll only at night, eligible stats only
  (ShieldPower excluded for Shadowblade), +1.5% 2nd hit / +1% others stored in tenths and combined
  before rounding, stacking, caps/overflow, StatSheet, combat/mitigation/heals/shield/lifesteal/
  trigger checks, save/load, day/training/lap rewards unchanged.
- Black market: only night Chance spaces, 5% trigger before normal events, 3 rare+ gear offers,
  no discounts/upgrades/training/potion, markup 30-80% applied/displayed/charged, confirm/double-tap/
  affordability/sold states, sticky save/reload, leave resumes cleanly, normal shop flags reset.
- Playtest the full 21-lap first zone and start of zone 2 with each class; tune night enemy stats,
  weights/trait chances, debuff tick/penalty values, night reward percentages, black market rate/
  markup/odds, and night boost chance/amounts.
