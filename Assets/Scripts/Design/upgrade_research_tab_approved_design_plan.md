# Upgrade Research Tab — Approved Design Plan

Approved in principle 2026-12-30; revised the same day with user feedback. Plan only. No code has been changed.

Adds a permanent **Research** layer between the existing essence stat upgrades and long-term lap progression. Players spend essence to start a project, wait real time while it occupies a slot, and receive a permanent level that makes existing scaling systems stronger.

---

## 0. Locked decisions

| # | Decision |
|---|---|
| 1 | Add a fifth main-menu tab labeled **RESEARCH** in the order `Classes / Upgrades / Main / Research / Equipment`, keeping Main centered. |
| 2 | Five slots, unlocked at best lap **7, 21, 77, 144, and 350**. |
| 3 | **Pause does not refund essence.** The pause preserves progress, and that specific research target is **free to resume** later. After that level completes, the next level costs normally again. |
| 4 | Launch catalog is **14 lines / 1,020 total levels**: 2 Essential, 4 Power, 6 Prosperity, 2 Trials. Smithing stone gain/cost lines are in Prosperity with the essence-economy lines; Efficient Training is split into one line per primary stat. Lines now have varying max levels. |
| 5 | **No fixed max-out timeframe for now.** Cost/time curves use an increment-growth model with a **40% 10-level taper** (`0.6` retention of `g - 1` every 10 levels). Ascendance and Boss Study are deliberately expensive and long from level 1. |
| 6 | **All research effects apply immediately** on completion. There is no next-run delay. |
| 7 | Boss Study / Boss Slayer stay in the launch catalog. No accelerators, boosters, premium currency, or auto-repeat in v1. |
| 8 | Final line gates: Vitality, Might, Fortitude at lap 7; Scholarship, Frugal Methods, Essence Affinity at lap 21; Smithing Yield and Smithing Cost at lap 35; all three Efficient Training lines at lap 63; Boss Study at lap 84; Boss Slayer at lap 210; Ascendance at lap 420. |

The name **Ascendance** is kept as approved. It is explained in section 5.4 and is not a prestige/reset mechanic.

---

## 1. Summary

- Research costs **essence up front + real-life time**. It is not an in-run purchase.
- A project occupies one of **five research slots**, gated by best lap milestones.
- Research effects are **multipliers, cost reductions, smithing efficiency, and boss-scaling changes** on systems that already exist. They do not duplicate the flat essence stat upgrade buttons.
- Timers use UTC wall-clock time, continue while the app is closed, and are unaffected by the in-run game-speed setting.
- Pausing is forgiving in a different way from The Tower: the essence already spent is gone, but progress is kept and the paused target can be resumed later for **0 essence**.
- Cost and time curves use **increment-growth with a 40% taper every 10 levels**: after every 10 levels, the growth portion above `1.0` (`g - 1`) is multiplied by `0.6`.
- All nine 100-level lines share the same increment multipliers (`gC = 1.2526344597`, `gT = 1.1664600183`) from L6 onward. The 3 tutorial lines (Vitality, Might, Fortitude) keep their L1–L5 curve (`10 → 90` essence, `5m → 25m`), while the 6 other 100-level lines start at **20 essence / 5m** with L1–L5 increments scaled by **+33%**.
- No accelerators, premium currency, boosters, or auto-repeat in v1. Scholarship is the only way to shorten research timers.
- Power research (Vitality/Might/Fortitude) multiplies the **total** HP/ATK/DEF after base stats, essence upgrades, gear, and other multipliers. Ascendance stays an essence-bonus-only capstone.

---

## 2. What The Tower does and what to borrow

Primary reference: *The Tower: Idle Tower Defense* by Tech Tree Games, specifically its Laboratory / Labs system.

### 2.1 How the system works there

- **Separate permanent layer.** Laboratories do not replace the Workshop. Labs add multipliers, cap increases, feature unlocks, and economy improvements on top of normal upgrades.
- **Two costs.** Every research level has a coin cost paid up front and a real-time duration that occupies one lab slot.
- **Slots are the long-term constraint.** The first lab unlocks at Tier 1 Wave 30. Up to five labs can run at once; slots 2–5 cost 100 / 400 / 1,400 / 3,000 gems, 4,900 gems total.
- **Milestone gating.** Most research lines are locked until the player reaches a tier/wave milestone.
- **Scale of content.** The Labs reference lists 160 research lines across 11 categories, with effects including workshop multipliers, flat cap raises, economy multipliers, utility unlocks, and enemy-specific reductions.
- **Pause/switch is forgiving.** Switching a running lab refunds its coins and keeps the time already served. Resuming later requires paying the coin cost again.
- **Meta-research compounds.** Labs Speed has 99 levels and reaches ×2.98; Labs Coin Discount reaches 29.7% off all labs and discounts its own later levels. Both have long payback periods and shape the entire research plan.
- **Time becomes the bottleneck.** Early on coins limit research. Later, timers stretch into weeks/months and the number of occupied slots is what limits progress. Community priority advice is therefore: keep every slot busy, buy slots early, and compare each level by payback/ROI.
- **Optional acceleration exists.** Gem rushing, elite-cell boosts, and auto-research are part of The Tower's monetization/retention loop.

### 2.2 Why it creates long-term investment

1. **It gives every session a second progress track.** A run can fail and still advance research.
2. **It multiplies previous spending.** A research multiplier makes every future essence stat upgrade more valuable, instead of making old upgrades obsolete.
3. **It creates planning decisions.** Slots are scarce, so players choose between short immediate gains, long compounding projects, and projects that answer their current wall.
4. **It gives milestones a second meaning.** Reaching a new best lap unlocks both a line and sometimes a slot, so pushing deeper has a visible payoff beyond the current run.
5. **It uses real time as a resource.** The player cannot grind through a timer, which paces the long-term curve differently from repeatable runs.

### 2.3 Borrow / do not copy

| Borrow | Do not copy |
|---|---|
| Permanent upgrades bought with currency + wall-clock time | 160+ lines, 11 categories, 99-level curves, and 1,000-day timers |
| Five parallel slots as the long-term constraint | Gem-purchased slot costs; our slots unlock by lap milestones |
| Multipliers and scaling changes layered on existing upgrades | Gem rushing, boosters, premium acceleration, or elite cells |
| Milestone gating tied to best progress | Weapon/card/module-specific research trees that do not exist here |
| Pause/switch, preserved progress, and forgiving re-entry | Auto-research in v1; it needs an essence-reserve rule |
| Meta-research that speeds up and discounts future research | Locking existing QoL (game speed, auto-roll) behind new research |
| Payback/ROI as the prioritization lens | Huge coin numbers (trillions/quadrillions) that break a small integer economy |
| An always-visible research screen that rewards check-ins | Week/month timers as the *default* pacing; ours keeps growth tapered every 10 levels |

**PathToHeaven translation:** keep the structure — five slots, currency + time, multipliers, milestone gates, compounding research — but use 14 focused lines with varying max levels, tapered 10-level growth, and no paid acceleration.

---

## 3. Fit with PathToHeaven

### 3.1 Existing systems the feature should extend

- **Essence upgrades:** `MetaData.healthLevel / attackLevel / defenseLevel` bought on the Upgrades tab through `RunRules.UpgradeCost` and `BuyUpgrade`. They add flat HP, ATK, and DEF at run start.
- **Enemy scaling:** `Combat.HealthScale` uses `1.28` per lap before lap 15 and `1.14` after, anchored at lap 14. Attack uses `1.20` then `1.10`. Bosses appear every 7th lap and have 2–3× Brute HP and 1.2× attack.
- **Essence income:** lap rewards, boss kills, enemy kills, and Chance Space events add directly to `meta.essence`.
- **Smithing:** unwanted gear breaks down into Smithing Stones; slots cost `5 × level` stones, max level 20. Breaking down gear and soulbound items adds stones. Research will add a yield multiplier and a slot-cost discount.
- **Runs:** `RunRules.NewHero` builds the hero from base stats, essence upgrades, and worn gear. Combat reads `RunData` and `HeroPower`; there is no global meta lookup during combat.
- **Save:** `MetaData` and `RunData` are serialized with `JsonUtility` into `rogueboard.json`. New fields must tolerate missing/null data from older saves.
- **Menu:** `GameController` builds tabs at runtime; the current tabs are Classes, Upgrades, Main, Equipment. Upgrades is currently only three stat buttons.

### 3.2 Goals

- Give players a permanent way to improve the **rate and ceiling of power scaling**, not just another flat stat purchase.
- Make the existing essence upgrades, smithing progression, repeated runs, and boss walls feed into one another.
- Create a reason to return to the game between runs without requiring a run to be active.
- Keep every effect understandable in one sentence and testable in pure rules code.
- Make the tab useful immediately at lap 7, while leaving room for months of long-term advancement.

### 3.3 Non-goals for v1

- No new currency, premium gems, boosters, or instant-finish purchases.
- No research that modifies skills, cards, classes, or item-specific behavior.
- No retroactive gating of existing settings such as game speed or auto-roll.
- No automatic repeat/queue. A finished slot goes idle until the player starts another project.
- No changes to normal enemy scaling outside the specific boss study line.
- No separate level-by-level milestones; once a line unlocks, all of its levels can be researched in order up to that line's max.

---

## 4. Core rules

### 4.1 Slots and unlock gates

There are **five slots**, stored as fixed data but gated by `MetaData.bestLap`:

| Slot | Unlock | Starting capacity |
|---|---|---|
| Slot 1 | Best lap 7 | One project |
| Slot 2 | Best lap 21 | Two projects |
| Slot 3 | Best lap 77 | Three projects |
| Slot 4 | Best lap 144 | Four projects |
| Slot 5 | Best lap 350 | Five projects |

- The Research tab is always visible so players can see the long-term goal. Before best lap 7 it shows a locked preview: **"Complete lap 7 to open the first Research slot."**
- Slots unlock automatically when `bestLap` reaches the threshold; no purchase is required.
- A project occupies exactly one slot. The same research line cannot be active in two slots at once.
- A paused line has no slot assigned. Its progress stays with the research line, not the slot.
- Slots are independent. Each slot can show its own project, progress bar, remaining time, and Pause action.
- New lines are also gated by `bestLap`; see section 5.2 for the full milestone table.

### 4.2 Cost and time model (increment-growth with 40% 10-level taper)

Every track grows the **level-to-level increment**, not the total directly. Work in unrounded raw values for the recurrence, then round only for the final cost/timer.

**10-level multiplier taper (applies to every track):**

After every 10 levels of research, reduce the growth portion above `1.0` by **40%** (retaining `60%` of `g - 1`):

```text
taperedGrowth(baseGrowth, n) =
    1 + (baseGrowth - 1) * 0.6^floor((n - 1) / 10)
```

- Levels 1–10 (`tier 0`): `g = baseGrowth` (e.g., `1.2000`)
- Levels 11–20 (`tier 1`): `g = 1 + (baseGrowth - 1) * 0.6` (e.g., `1.20 → 0.20 * 0.6 = 0.12 → 1.1200`)
- Levels 21–30 (`tier 2`): `g = 1 + (baseGrowth - 1) * 0.6^2` (e.g., `1.12 → 0.12 * 0.6 = 0.072 → 1.0720`)
- General rule: each completed block of 10 levels multiplies `(g - 1)` by `0.6`.

**Standard tracks (maxLevel != 100)** start at level 1 and use `taperedGrowth` on each step:

```text
gC0 = line.costIncrementGrowth
gT0 = line.timeIncrementGrowth

rawCost(1) = line.baseCost
rawSeconds(1) = line.baseMinutes * 60

if n >= 2:
    costIncrement(2) = line.baseCost * (gC0 - 1)
    timeIncrement(2) = line.baseMinutes * 60 * (gT0 - 1)

for n >= 3:
    costIncrement(n) = costIncrement(n - 1) * taperedGrowth(gC0, n)
    timeIncrement(n) = timeIncrement(n - 1) * taperedGrowth(gT0, n)

for n >= 2:
    rawCost(n) = rawCost(n - 1) + costIncrement(n)
    rawSeconds(n) = rawSeconds(n - 1) + timeIncrement(n)
```

**100-level tracks — tutorial override (Vitality, Might, Fortitude):**

```text
Levels 1..5: explicit tutorial values in section 5.7
  cost  [10, 20, 35, 60, 90]
  time  [5m, 8m, 12m, 17m, 25m]

Level-to-level increments at level 5:
  costIncrement(5) = 90 - 60 = 30
  timeIncrement(5) = (25 - 17) * 60 = 480 seconds

Base increment multipliers (L6–L10, before taper):
  gC_100 = 1.2526344597   // +25.26% per level
  gT_100 = 1.1664600183   // +16.65% per level

for n >= 6:
    costIncrement(n) = costIncrement(n - 1) * taperedGrowth(gC_100, n)
    rawCost(n) = rawCost(n - 1) + costIncrement(n)

    timeIncrement(n) = timeIncrement(n - 1) * taperedGrowth(gT_100, n)
    rawSeconds(n) = rawSeconds(n - 1) + timeIncrement(n)
```

For `n = 6..10`, `floor((n - 1) / 10) = 0`, so the taper has no effect yet and level 10 lands at **400 essence** and **5,400 seconds (1h 30m)** raw. Starting at level 11, the excess growth tapers by 40% every 10 levels, bringing raw **level 99 → 100** to **186,080 essence / 8d 7h 42m** (and **93,040 essence / 4d 3h 51m** with max Frugal and Scholarship).

**100-level tracks — non-tutorial (Scholarship, Eff. HP/ATK/DEF Training, Smithing Yield, Smithing Cost):**

Start at **20 essence / 5m**, with the L1–L5 level-to-level increments increased by **+33%** compared to the tutorial track:

```text
Levels 1..5: explicit values derived from tutorial increments * 1.33
  cost  [20.00, 33.30, 53.25, 86.50, 126.40]   // rounded: 20, 35, 55, 85, 125
  time  [5m 00s, 8m 59s, 14m 19s, 20m 58s, 31m 36s]

Level-to-level increments at level 5:
  costIncrement(5) = 30 * 1.33 = 39.90
  timeIncrement(5) = 480 * 1.33 = 638.4 seconds (10m 38.4s)

for n >= 6:
    costIncrement(n) = costIncrement(n - 1) * taperedGrowth(gC_100, n)
    rawCost(n) = rawCost(n - 1) + costIncrement(n)

    timeIncrement(n) = timeIncrement(n - 1) * taperedGrowth(gT_100, n)
    rawSeconds(n) = rawSeconds(n - 1) + timeIncrement(n)
```

With the 40% taper every 10 levels, raw **level 99 → 100** lands at **247,490 essence / 11d 1h 35m** (and **123,745 essence / 5d 12h 47m** with max Frugal and Scholarship).

Final paid cost and timer:

```text
cost(meta, line, n) =
    roundToMultipleOf5(rawCost(n) * (1 - 0.01 * FrugalMethodsLevel))

baseSeconds(line, n) =
    round(rawSeconds(n))

effectiveSeconds(meta, line, n) =
    ceil(baseSeconds(line, n) / (1 + 0.01 * ScholarshipLevel))
```

- Paid costs are whole essence; `roundToMultipleOf5` keeps prices visually consistent with the Upgrades tab. Minimum cost is 5 essence, except a free resume.
- Max level is per line (`line.maxLevel`), not a single global cap. Scholarship caps at 100, Frugal Methods at 50, etc.; see 5.3.
- Cost is paid when the project starts (or first resumes after a normal start). It is not paid again when the timer finishes.
- The duration uses Scholarship at the moment of start. If Scholarship finishes while projects are running, their remaining times are shortened immediately — see 4.5.
- Frugal Methods discounts every research line's cost, including its own next level. It caps at −50% at level 50. It applies to the next start/resume; it does not re-price an already-paid project or retroactively refund anything.
- Ascendance and Boss Study deliberately start with much higher base cost and time and cap at level 10 (before the first taper at L11).
- No cost or timer depends on the player's active run, in-run game speed, or real-world time zone.

### 4.3 Starting, pausing, resuming, completing

**Start (normal)**
1. Resolve any timers that have already finished.
2. Check: slot unlocked and idle, line unlocked, line not maxed, line not active in another slot, essence >= current cost.
3. Deduct cost; set slot `id`, `startUtcTicks`, `endUtcTicks`, and the base work remaining for this target.
4. Mark the line's `freeResume` flag false while it is actively running.
5. Save immediately.

**Pause — no refund, free resume, progress kept**
1. If the timer has already reached its end, resolve it as a completion instead of pausing.
2. Compute the base work served so far and add it to the line's stored `progressBaseSeconds` (capped at the target's full base duration).
3. **Do not refund essence.**
4. Set the line's `freeResume = true`.
5. Clear the slot. The line is now paused with its progress and a free-resume token for that target level.
6. Save immediately.

**Resume**
1. Only possible if the line is not active and not maxed.
2. If `freeResume` is true, the cost is **0**. Otherwise the current discounted cost is paid.
3. `freeResume` is consumed when the project restarts; it becomes true again only if the player pauses this same target again.
4. Put the line in any free unlocked slot. Progress is attached to the line, not the old slot.
5. Respect scholarship speed immediately: remaining effective time = `ceil((baseSeconds - progressBaseSeconds) / currentSpeed)`. If that is 0, the level completes immediately.
6. If the level completes, reset `progressBaseSeconds` and `freeResume`, then increment the level. The *next* level starts with its normal cost and `freeResume = false`.
7. Save immediately.

**Complete**
- A line completes when `nowTicks >= slot.endUtcTicks`.
- Level increases by 1, `progressBaseSeconds` resets to 0, `freeResume` resets to false, slot clears.
- Completion is automatic; there is no separate Claim button.
- If a slot completed while the app was closed, it resolves on next load and is reported as "Completed while you were away."
- Without auto-repeat, extra time beyond a completed timer is not banked for the following level.

**Why pause without refund?** The player keeps all time progress and never has to pay that target's essence cost again when returning. The cost is paid once per target level; pausing simply costs the use of that slot until the player comes back. This matches the requested rule and is simpler than refunds while still preventing a dead-end mistake.

### 4.4 Real time, offline time, and clock safety

- All timers use UTC ticks (`DateTime.UtcNow.Ticks`), never `Time.time`, `Time.timeScale`, `meta.gameSpeed`, or a frame counter.
- Research continues while the app is closed, backgrounded, on another menu tab, or during a run. The next frame after resume calls `Resolve`.
- Store `MetaData.lastSeenUtcTicks` and use `now = max(DateTime.UtcNow.Ticks, lastSeenUtcTicks)` for timer calculations. This prevents a backward device-clock change from extending or corrupting a saved timer.
- Moving the device clock forward can complete research early. This is a single-player, offline-friendly game with no trading or leaderboards, so accepting that is preferable to requiring a server or punishing legitimate clock skew.
- Save writes happen on start, pause, resume, and completion only. Do not write the save file every second while a timer is running.
- `Time.unscaledDeltaTime` or a one-second real-time check in `GameController.Update` is enough to notice completions while the app is open.
- Progress is stored in **base-time seconds**, not effective seconds. That makes Scholarship changes deterministic: remaining base work is divided by the current speed.

### 4.5 Immediate effect rules

All completed research applies immediately; none of it waits for the next run.

| Effect | What "immediate" means |
|---|---|
| Vitality / Might / Fortitude | Recompute the final total HP/ATK/DEF multiplier and apply the difference immediately to the active hero's total. An HP increase also adds the same amount to current HP (never above the new max). Future runs use the new multiplier from the start. |
| Ascendance | Recompute the essence-upgrade bonus in the active hero's total and apply the difference immediately. An HP increase also adds the same amount to current HP (never above the new max). |
| Essence Affinity | The very next essence gain (including mid-run or in a Chance Space) uses the new multiplier and carry. |
| Efficient HP / Attack / Defense Training | The very next purchase of that stat uses the new cost; the Upgrades tab updates immediately. |
| Scholarship | Recalculate remaining time for every running project from its remaining base work. A project that now has 0 remaining time completes on resolution. Future starts/resumes use the new speed. Caps at +100% (×2.00) at level 100. |
| Frugal Methods | The next start or resume uses the new cost. An already-running project was already paid for and is not re-priced/refunded. |
| Smithing Yield | The next gear break-down uses the new multiplier; fractional stone progress carries. |
| Smithing Cost | Slot upgrade costs and buttons update immediately, including the current Equipment screen. |
| Boss Study | Bosses spawned after completion use the new HP/attack multipliers. A boss already spawned in an in-progress fight is not retroactively resized. |
| Boss Slayer | Damage to bosses from the next hit onward uses the new multiplier, including the current boss fight. |

- To make active-run stat updates safe and non-duplicating, store the research levels already applied to the run in `RunData` and apply only the delta when `MetaData` levels increase. On load, sync once; this handles completions that happened while the app was closed.
- Research completion mid-fight is applied when the timer resolves in `Update`; if a combat calculation has already begun, it takes effect from the next hit/spawn as described above.

---

## 5. Launch research catalog, gates, and pacing

### 5.1 Categories and line list

**Essential** — research about research itself.

- Scholarship — research speed
- Frugal Methods — research essence cost

**Power** — multiplies total hero stats or the essence-upgrade portion.

- Vitality — total HP multiplier
- Might — total ATK multiplier
- Fortitude — total DEF multiplier
- Ascendance — late capstone that boosts all three essence stat bonuses

**Prosperity** — essence income, essence-upgrade efficiency, and Smithing economy.

- Essence Affinity — all essence gains
- Efficient HP Training — HP essence-upgrade cost
- Efficient Attack Training — ATK essence-upgrade cost
- Efficient Defense Training — DEF essence-upgrade cost
- Smithing Yield — Smithing Stones gained from breaking down gear
- Smithing Cost — Smithing Stone cost to upgrade gear slots

**Trials** — answers the 7-lap boss wall.

- Boss Study — boss HP and attack
- Boss Slayer — damage to bosses

**14 lines / 1,020 total levels.** Category split: 2 Essential, 4 Power, 6 Prosperity, 2 Trials. Max levels vary by line and are listed in 5.3.

### 5.2 Milestone gating in detail

**What counts as a milestone:** `MetaData.bestLap` — the highest lap ever *completed*. It updates only when a lap is completed in `RunRules` (after the boss on boss laps). It is permanent, never spent, and never relocked. The current run's lap does not matter. Gates are checked against `bestLap`, not against how far the current run has reached.

**Two separate gate types:**

1. **Slot gates** open parallel capacity at best lap 7 / 21 / 77 / 144 / 350.
2. **Line gates** open individual research lines at specific best-lap values. Some lines also require prerequisite research levels.

| Best lap | Slot unlocked | Research lines unlocked | Extra requirement |
|---:|---|---|---|
| 7 | Slot 1 | Vitality, Might, Fortitude | — |
| 21 | Slot 2 | Scholarship, Frugal Methods, Essence Affinity | — |
| 35 | — | Smithing Yield, Smithing Cost | — |
| 63 | — | Efficient HP Training, Efficient Attack Training, Efficient Defense Training | — |
| 77 | Slot 3 | — | — |
| 84 | — | Boss Study | — |
| 144 | Slot 4 | — | — |
| 210 | — | Boss Slayer | — |
| 350 | Slot 5 | — | — |
| 420 | — | Ascendance | Vitality, Might, Fortitude all Lv 5 |

- Every line gate (7, 21, 35, 63, 84, 210, 420) is a boss lap, so it arrives after beating the Warlord. Of the slot gates, 7, 21, 77, and 350 are boss laps; lap 144 is a normal lap.
- **No level-by-level milestones.** Once a line is unlocked, all of its levels are available in sequence up to that line's max; level 2 requires level 1 to be completed, and so on. Time and essence costs escalate per level, not milestone gates.
- **No prerequisite chains beyond Ascendance.** The other 13 lines are gated only by best lap.
- **Milestones do not consume anything and do not expire.** A player returning after a long break keeps every unlock.
- **Multiple unlocks at once** are all applied; the tab can show a one-line notice such as `New research unlocked: Smithing Yield`.
- **UI for locked content:** the tab shows the lap-7 requirement before unlocking; locked slot rows show the exact lap (`Unlocks at Best Lap 21`); locked catalog cards show their requirement (`Best Lap 35` or `Power lines Lv 5 (3/3)`). Do not hide future lines completely — showing them is what makes the milestone a goal.
- **Why these numbers:** lap 7 is the first boss and opens the three core Power lines; lap 21 adds the second slot plus research speed/cost and Essence Affinity; lap 35 opens both Smithing lines; lap 63 opens the three split training lines; lap 77 adds the third slot; lap 84 opens Boss Study; lap 144 adds the fourth slot; lap 210 opens Boss Slayer; lap 350 adds the fifth slot; lap 420 opens the Ascendance capstone.

### 5.3 Tuning table

The table lists raw **level-1 base** cost/time before Frugal Methods and Scholarship. All tracks use the increment-growth model with the **40% 10-level taper** in 4.2. The listed `Cost incr. growth` and `Time incr. growth` values are the **tier-0 (levels 1–10)** multipliers; every 10 levels, `(g - 1)` is multiplied by `0.6`. Costs are shown rounded to the nearest 5 essence and times to the nearest minute. `At max` shows the total effect at the line's max level.

| Line | Category | Unlock | Max | Effect per level | At max | Base cost L1 | Cost incr. growth | Base time L1 | Time incr. growth |
|---|---|---|---:|---|---|---:|---:|---|---:|
| **Scholarship** | Essential | Lap 21 | 100 | +1% research speed | +100% speed (×2.00) | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Frugal Methods** | Essential | Lap 21 | 50 | −1% research essence cost | −50% cost | 80 | 1.05 | 24m | 1.05 |
| **Vitality** | Power | Lap 7 | 100 | +0.5% total HP | +50% total HP | 10 | 1.252634† | 5m | 1.166460† |
| **Might** | Power | Lap 7 | 100 | +0.5% total ATK | +50% total ATK | 10 | 1.252634† | 5m | 1.166460† |
| **Fortitude** | Power | Lap 7 | 100 | +0.5% total DEF | +50% total DEF | 10 | 1.252634† | 5m | 1.166460† |
| **Ascendance** | Power | Lap 420 | 10 | +2% to all three essence stat bonuses | +20% all three | 50,000 | 1.50 | 4d 18h | 1.25 |
| **Essence Affinity** | Prosperity | Lap 21 | 25 | +2% essence from all sources | +50% essence | 250 | 1.10 | 44m | 1.10 |
| **Efficient HP Training** | Prosperity | Lap 63 | 100 | −0.5% HP essence-upgrade cost | −50% HP cost | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Efficient Attack Training** | Prosperity | Lap 63 | 100 | −0.5% ATK essence-upgrade cost | −50% ATK cost | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Efficient Defense Training** | Prosperity | Lap 63 | 100 | −0.5% DEF essence-upgrade cost | −50% DEF cost | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Smithing Yield** | Prosperity | Lap 35 | 100 | +2.5% Smithing Stones from break-down | +250% stones (×3.50) | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Smithing Cost** | Prosperity | Lap 35 | 100 | −0.5% Smithing Stone slot-upgrade cost | −50% stone cost | 20 | 1.252634‡ | 5m | 1.166460‡ |
| **Boss Study** | Trials | Lap 84 | 10 | Boss −2% HP and −1% ATK | −20% HP, −10% ATK | 5,000 | 1.50 | 24h 29m | 1.40 |
| **Boss Slayer** | Trials | Lap 210 | 25 | +1% damage to bosses | +25% boss damage | 700 | 1.10 | 1h 42m | 1.10 |

- † **Tutorial 100-level tracks** (Vitality, Might, Fortitude): explicit L1–L5 values (`10 → 20 → 35 → 60 → 90` essence; `5m → 8m → 12m → 17m → 25m`), then grow their L5 increments (`30` essence; `8m`) by `1.252634` / `1.166460` with the 40% taper every 10 levels. Raw L99 → L100: **186,080 essence / 8d 7h 42m**.
- ‡ **Non-tutorial 100-level tracks** (Scholarship, Efficient HP/ATK/DEF Training, Smithing Yield, Smithing Cost): start at **20 essence / 5m**, with L1–L5 increments scaled by **+33%** vs. the tutorial track (`20 → 35 → 55 → 85 → 125` essence rounded; `5m → 9m → 14m → 21m → 32m` rounded). From L6 onward they grow their L5 increments (`39.90` essence; `638.4s`) by the same `1.252634` / `1.166460` multipliers with the 40% taper every 10 levels. Raw L99 → L100: **247,490 essence / 11d 1h 35m**.
- **Ascendance** and **Boss Study** remain intentionally expensive and slow at **level 1**: Ascendance starts at **50,000 essence / 4d 18h**; Boss Study starts at **5,000 essence / 24h 29m**. Because both cap at level 10, neither hits the first taper at L11.
- Costs are paid in essence up front. Frugal Methods caps at −50% at level 50.

**40% Tapered Multiplier Reference by Tier:**

| Line(s) | Metric | L1–L10 (`k=0`) | L11–L20 (`k=1`) | L21–L30 (`k=2`) | L51–L60 (`k=5`) | L91–L100 (`k=9`) |
|---|---|---:|---:|---:|---:|---:|
| **All nine 100-level tracks** | Cost | `1.2526` | `1.1516` | `1.0909` | `1.0196` | `1.0025` |
| **All nine 100-level tracks** | Time | `1.1665` | `1.0999` | `1.0599` | `1.0129` | `1.0017` |
| **Frugal Methods** *(max 50)* | Cost / Time | `1.0500` | `1.0300` | `1.0180` | — | — |
| **Essence Affinity, Boss Slayer** *(max 25)* | Cost / Time | `1.1000` | `1.0600` | `1.0360` | — | — |
| **Ascendance, Boss Study** *(max 10)* | Cost / Time | no taper *(caps at L10)* | — | — | — | — |

### 5.4 Ascendance explained

**Ascendance is not a prestige/reset mechanic.** It is the Power category's late-game capstone: 10 levels, each adding **+2% to all three essence stat bonuses**, for a maximum of **+20%**.

- It still multiplies only the **essence-upgrade portion** of HP/ATK/DEF, not base stats, gear, item levels, smithing, or skills.
- It no longer combines additively with Vitality/Might/Fortitude, because those three are now final total-stat multipliers (`+0.5% per level`, max `+50%` each). Ascendance scales the essence-upgrade contribution; the matching Power line then multiplies the final total.
- It unlocks at lap 420 and requires Vitality, Might, and Fortitude at Lv 5.
- It is deliberately very expensive and long even at level 1: base **50,000 essence** and **4d 18h**, with steep growth on later levels.
- **Naming:** the name **Ascendance** is kept as approved.

### 5.5 Pacing status

- **No max-out timeframe target** for now. Growth uses the **40% 10-level taper**, which prevents late-game exponential blowup and keeps all 100-level tracks comfortably within 32-bit `int` cost/time storage.
- **L99 → L100 endpoints (40% taper):**
  - **3 tutorial 100-level tracks:** **186,080 essence / 8d 7h 42m** raw (**93,040 essence / 4d 3h 51m** with max Frugal & Scholarship).
  - **6 other 100-level tracks:** **247,490 essence / 11d 1h 35m** raw (**123,745 essence / 5d 12h 47m** with max Frugal & Scholarship).
- **Max class bonuses:** Scholarship ×2.00 speed; Frugal Methods −50% cost; Essence Affinity +50% essence; Efficient Training −50% cost per stat; Smithing Yield ×3.50 stones; Smithing Cost −50%; Boss Slayer +25% boss damage; Power lines +50% total stat; Ascendance +20% essence bonus.

### 5.6 Balance targets

- **Early (laps 7–21):** one slot, with Vitality, Might, and Fortitude available from lap 7. Each starts at 10 essence and 5m, so the player can try the system immediately. Level 1 effects are small (+0.5% total stat each).
- **Mid (laps 21–77):** two or three slots; Scholarship, Frugal Methods, Essence Affinity, both Smithing lines, and the three split training lines open across laps 21–63. Scholarship's 100 levels give a long, steady speed curve.
- **Late (laps 77–420+):** three slots, then four at 144 and five at 350. Boss Study opens at 84, Boss Slayer at 210, and Ascendance is the long-term capstone at 420.
- **Guardrail:** no research line should let a player skip more than two laps beyond their current best on its own. Boss Study and Boss Slayer are the deliberate exception when combined; tune their cost/time first if boss walls disappear too early.
- **Guardrail:** a player who ignores Research still makes normal essence-upgrade and Smithing progress; Research should compound that progress, not be the only way to progress.
- **Guardrail:** Smithing Yield (max ×3.50 stones) plus Smithing Cost (max −50%) makes Smithing up to ~7× more efficient overall; check this against slot max-level 20.
- **Guardrail:** Power lines now multiply total stats, including base, essence, gear, and other multipliers. Their max +50% each is intentionally the strongest general stat layer; Ascendance is limited to the essence bonus and caps at +20%.

### 5.7 Tutorial and non-tutorial 100-level L1–L10 curves

The earliest 100-level lines (Vitality, Might, Fortitude) are deliberately the cheapest and shortest to start, so they teach the research loop by being used:

- **Lap 7 entry point:** Vitality, Might, and Fortitude all unlock with Slot 1 and all have 100 levels. Each starts at **10 essence / 5 minutes** — affordable and fast enough to try right after the first boss.
- **Simple first effects:** each is a single, visible total-stat bonus (`+0.5% HP/ATK/DEF`). The detail sheet can show the exact new total and `Applies immediately on completion`.
- **They teach every core rule in one loop:** spend essence up front → occupy a research slot → wait real time (including offline) → complete automatically → gain a permanent level → pause keeps progress and makes that specific level free to resume.
- **Self-explanatory UI, not hidden rules:** the Research header includes a three-step strip: `1. Spend essence` → `2. Wait real time — continues offline` → `3. Keep the permanent bonus`. Each detail sheet restates cost, effective time, current→next effect, immediate application, and the pause/free-resume rule in plain text.
- **First-start guidance:** the first time a player opens the tab after lap 7, show a dismissible one-time coach mark pointing at Vitality Lv 1 and the Start button. No forced modal and no blocking tutorial; the screen itself stays fully usable.
- **Hide the max level in UI:** show only `Lv N` (and the next level's cost/effect), never `Lv N / Max` or a large total level count. A long 100-level ladder is design data, not a number new players need to see; hiding it keeps the first project approachable.

**First five levels — Tutorial 100-level tracks** (Vitality, Might, Fortitude; base values before Frugal Methods/Scholarship):

| Level | Cost | Base time |
|---:|---:|---:|
| 1 | 10 | 5m |
| 2 | 20 | 8m |
| 3 | 35 | 12m |
| 4 | 60 | 17m |
| 5 | 90 | 25m |

**First five levels — Non-tutorial 100-level tracks** (Scholarship, Efficient HP/ATK/DEF Training, Smithing Yield, Smithing Cost; starts at 20 essence / 5m with L1–L5 increments scaled by +33%):

| Level | Cost increment | Raw cost (rounded to 5) | Time increment | Base time |
|---:|---:|---:|---:|---:|
| 1 | — | **20** *(20.00)* | — | **5m 00s** |
| 2 | +13.30 | **35** *(33.30)* | +3m 59s | **8m 59s** |
| 3 | +19.95 | **55** *(53.25)* | +5m 19s | **14m 19s** |
| 4 | +33.25 | **85** *(86.50)* | +6m 39s | **20m 58s** |
| 5 | +39.90 | **125** *(126.40)* | +10m 38s | **31m 36s** |

**Tutorial levels 6–10** (before the first 40% taper kicks in at level 11):

| Level | Cost increment | Total cost (rounded) | Time increment | Total base time |
|---:|---:|---:|---:|---:|
| 6 | +37.58 | **130** | +9m 20s | **34m 20s** |
| 7 | +47.07 | **175** | +10m 53s | **45m 13s** |
| 8 | +58.97 | **235** | +12m 42s | **57m 55s** |
| 9 | +73.86 | **305** | +14m 49s | **1h 12m 43s** |
| 10 | +92.52 | **400** | +17m 17s | **1h 30m 00s** |

- Costs are rounded to the nearest 5 essence and times to the nearest second.
- Frugal Methods reduces the displayed cost; Scholarship reduces effective time.
- Starting at level 11, all nine 100-level tracks apply the 40% taper every 10 levels (`1 + (g - 1) * 0.6^floor((n - 1) / 10)`).

---

## 6. Effect formulas and integration points

### 6.1 Power: total-stat and essence-bonus multipliers

Vitality, Might, and Fortitude are **final total-stat multipliers**. Ascendance remains an **essence-upgrade-bonus multiplier** only.

```text
powerMultiplier(stat) = 1 + 0.005 * matchingPowerLevel   // 1.00..1.50 at 100 levels
ascendanceMultiplier  = 1 + 0.02  * ascendanceLevel      // 1.00..1.20 at 10 levels

essencePortionHP = roundAwayFromZero(HealthBonus(healthLevel) * ascendanceMultiplier)

preResearchHP = existing total HP from:
    base 120 + essencePortionHP + gear HP + item levels + smithing
    + skills + temporary effects + all other existing multipliers

HP = roundAwayFromZero(preResearchHP * powerMultiplier(HP))
```

The same structure applies to ATK (base 18, `AttackBonus`, Might) and DEF (base 4, `DefenseBonus`, Fortitude).

- Power lines multiply the **whole final stat** after base stats, essence upgrades, gear, item levels, smithing, skills, in-run gains, and any other multipliers.
- Ascendance is applied only to the **essence-upgrade portion** before the total is summed and before the matching Power total-stat multiplier. It does not scale base stats, gear, smithing, or other systems.
- Max Power line is `+50%` total stat at level 100. Max Ascendance is `+20%` to the essence bonus at level 10.
- Keep raw `HealthBonus`, `AttackBonus`, and `DefenseBonus` curves. Add helpers that return the final total and show the Power multiplier on the Upgrades tab, e.g. `Total stat research: HP ×1.25 · ATK ×1.25 · DEF ×1.00`.
- **Immediate mid-run update:** store applied levels in `RunResearchState`. On completion or load sync, compute the old and new final total from the same pre-research total, then add only the delta to `hero.maxHp`/`hero.hp`, `hero.attack`, and/or `hero.defense`. For HP, add the max-HP delta to current HP as well. Never multiply an already-multiplied stored hero stat or double-apply across save/load.
- Upgrades tab changes: show the effective per-stat cost (its Efficient Training level applied), the base upgrade gain, and the current total-stat research multiplier so players can see that gear and existing stats are included.

### 6.2 Essence Affinity (fractional carry)

Small essence rewards make a simple 2% rounding boost invisible (`1 × 1.02 → 1`). Use a deterministic hundredths carry stored on `MetaData`:

```text
multiplierPercent = 100 + 2 * affinityLevel       // 100..150 (25 levels)
totalHundredths   = rawEssence * multiplierPercent + meta.essenceCarry
meta.essence     += totalHundredths / 100
meta.essenceCarry = totalHundredths % 100         // 0..99
```

- Replace every reward-side `save.meta.essence += reward` with one helper, e.g. `RunRules.GainEssence(save.meta, reward)`.
- Sources to route through it: lap completion, boss kill, enemy kill, and every Chance Space essence grant. Refunds/returns (such as an "everything maxed" gear-pull return) must use the raw path and bypass the multiplier/carry.
- The carry is stored and saved, so no fractional essence is lost between runs or app sessions.
- The helper takes/returns whole essence only; no floats.
- Cap: `+50%` at level 25.

### 6.3 Efficient HP / Attack / Defense Training

Each is a separate line tied to one stat, max level 100:

```text
effectiveUpgradeCost(stat) =
    max(1, roundAwayFromZero(
        baseUpgradeCost(statLevel)
        * (1 - 0.005 * efficientTrainingLevel[stat])
    ))
```

- Apply after the existing tiered cost curve.
- HP Training discounts only HP upgrades, Attack Training only ATK, Defense Training only DEF.
- Both the Upgrades button and `RunRules.BuyUpgrade` must use the same effective-cost function for that stat.
- Cap at `−50%` per stat at level 100.

### 6.4 Boss Study and Boss Slayer

- **Boss Study** has 10 levels, same effect as before. It applies to the **boss only**, after the existing 2–3× HP and 1.2× attack multipliers:
  - `bossHp *= 1 - 0.02 * bossStudyLevel`
  - `bossAttack *= 1 - 0.01 * bossStudyLevel`
  - Round after applying; never reduce below 1. Minions are unaffected.
  - It affects bosses spawned after completion in the current run and all future runs. Already-spawned bosses are not resized.
  - Level 1 is intentionally much more expensive and longer: base **5,000 essence** and **24h 29m**.
- **Boss Slayer** has 25 levels. It is applied in `Battle.Damage` (the single function every point of hero damage passes through), only when `target.boss`:
  - `damage *= 1 + 0.01 * bossSlayerLevel`
  - Max `+25%` boss damage at level 25.
  - It reads the current run's live synced level, so a completion during a boss fight applies to the next hit.
- No effect on elite or normal enemies in v1, so the copy and implementation stay simple.
- No run-start snapshot is needed for research levels. Store the levels currently applied to the run for delta sync; update them immediately on completion.

### 6.5 Scholarship and Frugal Methods

- `Scholarship`: `researchSpeed = 1 + 0.01 * level`, max level 100, cap `×2.00` speed. It affects future start/resume and **all currently running projects immediately**.
- `Frugal Methods`: `researchCostMultiplier = 1 - 0.01 * level`, max level 50, cap `−50%` cost. It applies to all lines including its own next level. It is used only when computing a start/resume cost; already-paid projects are not re-priced.
- Progress is stored as **base-time seconds served**. On start/resume, remaining effective time is `ceil((baseSeconds - progressBaseSeconds) / currentSpeed)`.
- When Scholarship completes, recalculate each running slot from its remaining base work and the new speed, then check for completion. Do not touch paused progress; it already stores base work and will use the new speed when resumed.
- A paused project remembers `freeResume` per target level, so returning to it costs 0. Completing that target resets the token for the next level.

### 6.6 Smithing Yield and Smithing Cost

**Smithing Yield — +2.5% stones per level, max 100 levels, +250% (×3.50)**

Stones are small integers (Common = 1 stone), so use a thousandths carry:

```text
multiplierPermille = 1000 + 25 * smithingYieldLevel      // 1000..3500
totalThousandths   = rawStones * multiplierPermille + meta.smithingStoneCarry
meta.smithingStones += totalThousandths / 1000
meta.smithingStoneCarry = totalThousandths % 1000        // 0..999
```

- Route both `Smithing.BreakDown` and `Smithing.BreakDownSoulbound` through a single helper.
- The break-down preview/confirmation should show the exact stones that will be awarded with the current carry, or clearly state the +X% bonus and that fractional progress is kept. Do not mutate the carry during preview.
- `smithingStoneCarry` is saved on `MetaData` in `0..999`.

**Smithing Cost — −0.5% stone cost per level, max 100 levels, −50%**

```text
effectiveStoneCost(meta, level) =
    max(1, floor(5 * level * (200 - smithingCostLevel) / 200))
```

- Apply in `Smithing.CanUpgrade`, `Smithing.Upgrade`, and the Equipment screen's slot-upgrade label/button.
- At max research, a slot's total cost to go from level 1 to 20 drops from 950 stones to 475; all six slots drop from 5,700 to 2,850. Combined with max Yield (×3.50 stones), Smithing is up to ~7× more efficient overall.
- Rounding down makes the discount visible even at low slot levels (for example, level 1 cost 5 becomes 4 at the first research level).

---

## 7. UI / UX

### 7.1 Main-menu tab bar

Add a fifth tab and keep Main centered:

```text
CLASSES   UPGRADES   MAIN   RESEARCH   EQUIPMENT
  -420      -210       0       +210       +420      (centers, 200px wide)
```

- Tab button size: about `200 × 130`, font size 26–28. All five fit inside the 1080-wide reference with 10px gaps.
- Label: **RESEARCH**. Page title: **RESEARCH** with `Essence: N` on the right. Do not call the tab "Upgrade Research" in the bar; it is too wide. The page subtitle can read "Permanent upgrades bought with essence and time."
- Extend `MenuTab` and `BuildTabs`; add tab handling in `ShowMenu`.

### 7.2 Research screen layout (1080 × 1920 portrait, inside SafeArea)

1. **Header** (top): title, subtitle, current essence, `Research speed ×1.06` when Scholarship is owned, and a compact three-step tutorial strip: `1. Spend essence` → `2. Wait real time — continues offline` → `3. Keep the permanent bonus`. Keep the strip visible even after the first project; it is the screen's self-explanatory summary.
2. **Slots list** (five compact stacked rows, each about `1000 × 96`):
   - Slot number and unlock state.
   - Idle: `Empty — choose a research below`.
   - Running: line name, level, progress bar, time remaining (`2d 4h`, `4h 12m`, `3m 20s`), and a `Pause` button.
   - Locked: `Unlocks at Best Lap 21` (or 77 / 144 / 350), dimmed.
3. **Catalog list** (scrollable, grouped by category with section headers):
   - Category headers: Essential, Power, Prosperity, Trials.
   - Each card shows name, `Lv N` (never `Lv N / Max` or the max level), one-line next effect, next cost, next effective time, and status.
   - Status states: `Locked` (with requirement), `Available`, `Not enough essence`, `Running`, `Paused — 37% · Resume Free`, `Max`.
   - Tapping a card opens the detail sheet. Do not start a project from a single accidental tap on the list row.
4. **Detail sheet/popup** (for the selected line):
   - Name and category; current level only. Do not show total max or `N / 100`; when a line is actually finished, show the `MAX` state without advertising the number of levels up front.
   - Current effect → next-level effect, e.g. `Total HP +25.0% → +25.5%` or `Boss Study Lv 4 → 5: Boss HP −8% → −10%, ATK −4% → −5%`.
   - Cost and time, with a small note when cost/time are discounted/shortened: `10h base ÷ ×1.10 = 9h 05m`.
   - `Applies immediately on completion` note (no next-run warning).
   - For a free line: one button per idle unlocked slot: `Start in Slot 1`, etc. Disabled if unaffordable, with `Need N more essence`.
   - For a paused line: `Resume Free in Slot N`; progress is shown, e.g. `37% already researched`.
   - For a running line: `Pause & Keep Progress` with a confirmation popup explaining that essence is not refunded, progress is kept, and resuming this target will be free.
   - For a maxed line: `MAX`.

### 7.3 Interaction details

- **First-time coach mark:** the first time the tab is opened after lap 7, highlight Vitality Lv 1 and the Start button with a dismissible note: `Spend essence, wait real time, keep the bonus forever. This level costs 10 essence and takes 5 minutes.` It dismisses on tap or after starting a project and never blocks input.
- **Starting:** spend essence, return to the research screen with the running row and updated progress. Preserve catalog scroll position.
- **Pausing:** open confirm dialog: `Pause Vitality Lv.3? Essence is not refunded, but 42% progress is kept and resuming this level will be free.` On confirm, preserve progress/free-resume, clear slot, save, rebuild.
- **Resuming:** choose any idle unlocked slot; cost is 0 if this target was paused, otherwise the current discounted cost. Start from stored progress.
- **Completion while on menu:** update the catalog card, clear the slot, save once, and show a small dismissible popup listing all completions. Do not auto-open during another modal.
- **Completion while in a run:** immediate effect on the run, plus a non-blocking toast/banner (`Research complete: Vitality Lv.3 — total HP increased`). If a modal is already open, defer the banner until it closes.
- **Completion while away:** on next launch, resolve first, apply immediate run deltas if a run is active, then show a `While you were away` list after the main menu is built.
- **Locked tab/slot:** keep the tab and locked rows visible; hidden future content reduces discoverability. Locked cards show the exact lap or prerequisite.
- **Run-active access:** Main Menu is already available during a run, so the player can start/pause research there without abandoning the run. Research also keeps running with the menu closed.
- **Refresh without rebuild:** `ShowMenu` rebuilds the whole menu on every click, which is too heavy for a one-second timer. Create a small `ResearchScreen` view handle holding references to timer texts/progress images and a `Tick(nowTicks)` method. `GameController.Update` calls it while the research tab is open; callbacks only rebuild when state changes (completion/pause/start). This mirrors the way `EquipmentScreen` returns a scroll list to the controller.
- **Scroll preservation:** store the catalog's `anchoredPosition.y` on the controller like `stashScroll`/`classScroll`, and restore it after a rebuild.
- **Accessibility/readability:** minimum 26px body text in the list, 30px+ in detail; use numbers and labels rather than icon-only states; do not rely on color alone for Locked/Paused/Running. Progress bars should have a text percentage or time remaining.
- **No dead ends:** if all slots are busy, the detail sheet still explains why Start is disabled (`All slots busy — pause a project or wait`).
- **Immediate updates elsewhere:** when Smithing research completes while the Equipment screen is open, refresh its stone costs; when stat training completes while Upgrades is open, refresh its costs/gains.

### 7.4 Copy examples

- Tab locked: `Research unlocks at Best Lap 7. Spend essence and let time do the rest.`
- First available line: `Vitality — +0.5% to total HP. Lv 0 → 1 · 10 essence · 5m.`
- Running: `Boss Study Lv 4 → 5 · 2d 4h left · ×1.06 research speed`.
- Paused: `Paused at 37% — resume this level for free`.
- Completion: `Research complete — Scholarship Lv 6. All research is now 6% faster, including running projects.`

---

## 8. Data model and save compatibility

All new save types are `[Serializable]` classes/arrays/lists; no dictionaries or properties, because Unity uses `JsonUtility`.

```csharp
[Serializable]
public class ResearchRecord
{
    public string id = "";
    public int level;                    // 0..def.maxLevel (per line)
    public int progressBaseSeconds;      // base-time work served at last pause
    public bool freeResume;              // paused target can restart for 0 essence
}

[Serializable]
public class ResearchSlot
{
    public string id = "";               // empty = idle
    public long startUtcTicks;
    public long endUtcTicks;
    public int baseRemainingAtStart;     // base-seconds left when this run started
}
```

Add to `MetaData`:

```csharp
public List<ResearchRecord> research = new List<ResearchRecord>();
public ResearchSlot[] researchSlots = new ResearchSlot[0];   // normalized to 5
public int essenceCarry;              // hundredths, 0..99
public int smithingStoneCarry;        // thousandths, 0..999
public long lastSeenUtcTicks;
```

Add to `RunData` a small applied-research record so immediate stat deltas are applied exactly once:

```csharp
[Serializable]
public class RunResearchState
{
    public int vitalityLevel;         // levels already included in this run's hero stats
    public int mightLevel;
    public int fortitudeLevel;
    public int ascendanceLevel;
    public int bossStudyLevel;        // levels used for future boss spawns in this run
    public int bossSlayerLevel;       // live damage multiplier for this run
}

// On RunData:
public RunResearchState research = new RunResearchState();
```

`bossStudyLevel` and `bossSlayerLevel` are updated immediately when their research completes, so they are no longer a run-start snapshot. The four stat levels are the "already applied" baseline for delta calculation.

### 8.1 Normalization on load

Call `ResearchRules.Normalize(meta, run)` from `GameController.Start` after `SaveSystem.Load`, alongside `Equipment.Prepare`/`Equipment.Normalize`:

- If `meta.research` is null, create an empty list.
- For every catalog definition, ensure a `ResearchRecord` exists; clamp level to `0..def.maxLevel` and `progressBaseSeconds` to `0..baseSeconds(level target)`.
- If `freeResume` is true on a maxed line, clear it.
- Keep unknown records untouched for forward/backward compatibility rather than deleting data.
- Ensure `researchSlots` has exactly 5 entries, creating default entries as needed.
- For each slot: if `id` is empty, normalize to idle. If `id` is unknown, or the line is already maxed, clear the slot and set the matching record's `freeResume = true` instead of silently swallowing a paid target. If a slot's timestamps are invalid (`endUtcTicks <= startUtcTicks` or `baseRemainingAtStart <= 0`), clear it and set `freeResume = true` on the matching record.
- Ensure `essenceCarry` is in `0..99` and `smithingStoneCarry` is in `0..999`; `%`/clamp defensively.
- If `run.research` is null, create a default state. Clamp levels to the current catalog max.
- Call `ResearchRules.SyncRunResearch(meta, run)` once after normalization. For a run saved before this feature, the applied levels start at 0, so any existing research is applied to the active run immediately and exactly once.
- Run `ResearchRules.Resolve(meta, nowTicks)` after normalization and before building the menu, then save the normalized state.

### 8.2 Save behavior

- Old saves load with zero research levels, no active slots, and zero carry. No migration version bump is required.
- New fields are additive and null-safe. A save from a future version with extra research entries should keep those entries.
- Save immediately after start, pause, resume, completion, and normalization. Update `lastSeenUtcTicks` immediately before each save.
- On mobile app pause/quit, optionally call the existing save path once so `lastSeenUtcTicks` is fresh; do not add a per-second save.
- WebGL uses the same IndexedDB/private-mode failure behavior as the rest of `SaveSystem`; research state already exists in memory and will save when possible.

---

## 9. Architecture and file plan

No code is written by this document. The intended split keeps rules testable and UI thin.

### 9.1 New files

| File | Responsibility |
|---|---|
| `Assets/Scripts/RogueBoard/ResearchCatalog.cs` | Immutable definitions: id, display name, category, description, unlock lap, optional prerequisite, max level, effect values, L1 cost/time base, increment-growth multipliers, 40% 10-level taper, and L1–L5 overrides for tutorial and non-tutorial 100-level lines. No UnityEngine dependency. |
| `Assets/Scripts/RogueBoard/ResearchRules.cs` | Pure static rules: normalization, slot unlock count, cost/time calculation, start/pause/resume/resolve, immediate effect sync, essence/stone carry, completion results. All time-dependent methods accept `long nowUtcTicks`. No UnityEngine dependency. |
| `Assets/Scripts/RogueBoard/ResearchScreen.cs` | Runtime UI builder for the tab and detail sheet, state labels, progress bars, timer refresh handle. Mirrors `EquipmentScreen`/`ClassScreen` patterns. |

### 9.2 Modified files (later implementation)

| File | Change |
|---|---|
| `GameData.cs` | Add `ResearchRecord`, `ResearchSlot`, `RunResearchState`, `MetaData` fields, and `RunData.research`. |
| `RunRules.cs` | Route essence rewards through `GainEssence`; apply Power total-stat multipliers and Ascendance's essence modifier in `NewHero`; use per-stat effective upgrade cost in `BuyUpgrade`/Upgrades UI; store applied stat research levels at run start; call immediate sync on completion. |
| `Combat.cs` | Apply Boss Study multipliers in `BossFight`; apply Boss Slayer in `Battle.Damage`; no other combat changes. |
| `Smithing.cs` | Apply Smithing Yield carry in both break-down paths; apply Smithing Cost discount in `CanUpgrade`, `Upgrade`, and preview/cost helpers. |
| `EquipmentScreen.cs` | Show effective Smithing Stone cost and exact break-down yield with carry; refresh when Smithing research completes. |
| `GameController.cs` | Add `MenuTab.Research`; add fifth tab layout; call normalization/resolve/sync on load; build `ResearchScreen` in `ShowMenu`; tick the research view; handle immediate completion notifications. |
| `GearPulls.cs` | Keep refund paths as raw essence writes; do not route refunds through Affinity. |
| `ChanceEvents.cs` | Replace direct `meta.essence +=` reward lines with `RunRules.GainEssence`. |
| `SaveSystem.cs` | No format change; timing/save call sites only if lifecycle save is added. |

### 9.3 Suggested rules API

```csharp
public static class ResearchRules
{
    public static void Normalize(MetaData meta, RunData run);
    public static int UnlockedSlotCount(MetaData meta);
    public static ResearchRecord Record(MetaData meta, string id);
    public static bool IsUnlocked(MetaData meta, ResearchDef def);
    public static bool PrerequisitesMet(MetaData meta, ResearchDef def);
    public static int NextCost(MetaData meta, ResearchDef def);       // 0 when freeResume
    public static int NextEffectiveSeconds(MetaData meta, ResearchDef def);
    public static bool CanStart(MetaData meta, int slot, string id, out string reason);
    public static bool Start(MetaData meta, int slot, string id, long nowTicks);
    public static bool Pause(MetaData meta, int slot, long nowTicks);
    public static bool Resume(MetaData meta, int slot, string id, long nowTicks);
    public static List<ResearchCompletion> Resolve(MetaData meta, long nowTicks);
    public static void SyncRunResearch(MetaData meta, RunData run);
    public static double StatMultiplier(MetaData meta, int statIndex);
    public static int GainEssence(MetaData meta, int rawEssence);
    public static int SmithingYield(MetaData meta, int rawStones);
    public static int EffectiveStoneCost(MetaData meta, int baseCost);
    public static double BossHealthMultiplier(RunData run);
    public static double BossAttackMultiplier(RunData run);
    public static double BossDamageMultiplier(RunData run);
}
```

- `ResearchCompletion` is a plain result object (`id`, `newLevel`) returned by `Resolve`; the caller saves, syncs the active run, and displays it.
- All time methods are pure with an explicit `nowTicks`, so tests can simulate seconds, days, pauses, offline gaps, Scholarship speed changes, and clock rollback without sleeping.
- `StatMultiplier` indices should use named constants or an enum matching HP/ATK/DEF rather than magic numbers in UI.
- Add a pure catalog validation helper/test for max levels, gate values, finite positive increment growth, 40% 10-level taper, tutorial L10 raw targets (400 essence / 5,400s), and L99→L100 targets (186,080 / 8d 7h 42m for tutorial; 247,490 / 11d 1h 35m for non-tutorial 100-level lines).

---

## 10. Implementation order

Implement in vertical slices so each stage is playable and verifiable.

1. **Rules and data first**
   - Add 14-line catalog with per-line max levels, save types, normalization, formulas (including the 40% 10-level taper), start/pause/resume/resolve, immediate stat sync, and carry helpers.
   - Hook `Start()` normalization and `NewHero` total-stat/essence multipliers.
   - Write deterministic rule tests (or a pure console test harness if no Unity test runner is set up).

2. **Research tab shell and project flow**
   - Add fifth tab and layout.
   - Build locked header, five slot rows, category-grouped catalog, detail sheet, start/pause/resume actions, timers, and scroll preservation.
   - Wire save-on-action and completion resolution while the app is open.

3. **Apply Power, Prosperity, and Essential effects**
   - Total-stat multipliers for Vitality/Might/Fortitude, essence-only Ascendance, immediate run delta sync, and Upgrades tab display.
   - Essence Affinity helper with hundredths carry and replace all reward sources.
   - Split Efficient HP/ATK/DEF costs with −0.5% per level up to 100.
   - Scholarship (+1%/level up to 100) / Frugal (−1%/level up to 50) + active-timer recalculation.
   - Smithing Yield/Cost with thousandths stone carry and Equipment screen display.

4. **Apply Trials effects**
   - Boss Study multipliers for new boss spawns and Boss Slayer live damage.
   - Verify normal enemies and elites are unchanged.

5. **Completion and offline polish**
   - "While you were away" summary, in-run completion toast, all-complete/maxed states, clock rollback handling, app lifecycle save.
   - Playtest at 1080 × 1920 and a narrow mobile aspect ratio.

6. **Balance pass**
   - Extend the existing progression simulations with research strategies and verify cost affordability and lap progress.

---

## 11. Verification checklist

### Rules and save checks

- [ ] A save from before this feature loads with zero research and no errors.
- [ ] Missing/null `research`, `researchSlots` (length 5), carry fields, and `run.research` normalize safely.
- [ ] Starting a project deducts exactly `NextCost`, and insufficient essence does nothing.
- [ ] Slots unlock at exactly best lap 7 / 21 / 77 / 144 / 350; best lap is permanent and never consumed.
- [ ] Lines unlock at exactly best lap 7 / 21 / 35 / 63 / 84 / 210 / 420 as listed in section 5.2.
- [ ] Locked lines cannot start; Ascendance additionally requires Vitality/Might/Fortitude at Lv 5.
- [ ] A project cannot run in two slots or start at max level; each line stops at its own max level (100 / 50 / 25 / 10 as listed in 5.3).
- [ ] Pausing refunds **nothing**, keeps progress, and sets `freeResume` for that target.
- [ ] Resuming a paused target costs 0; after it completes, the next level costs normally again.
- [ ] Pausing again after a free resume sets `freeResume` again and still refunds nothing.
- [ ] A paused project can be resumed in a different free slot; progress follows the line.
- [ ] Completion increments level once, resets progress/freeResume, clears the slot, and does not double-complete on repeated frames.
- [ ] Pausing a project whose timer already elapsed completes it instead of marking it paused.
- [ ] Offline elapsed time completes multiple slots correctly on load.
- [ ] Backward clock changes do not produce negative timers or extra progress.
- [ ] Save writes are not happening every frame/second during a running timer.
- [ ] Unknown/future research records and malformed slots do not crash or destroy paid targets; invalid slots become free-resume instead of losing paid essence.

### Effect checks

- [ ] `NewHero` applies Vitality/Might/Fortitude to the final total stat (base + essence + gear + other multipliers) at +0.5% per level, max +50%.
- [ ] Ascendance applies only to the essence-upgrade portion at +2% per level, max +20%; it does not multiply base stats, gear, smithing, or other systems.
- [ ] Vitality/Might/Fortitude/Ascendance completion immediately adds the exact delta to an active run's max HP/current HP/ATK/DEF once; reload does not re-apply it.
- [ ] Upgrades tab shows the effective per-stat cost, base upgrade gain, and current total-stat research multipliers, matching `BuyUpgrade`/`NewHero`.
- [ ] Essence Affinity uses +2% per level (max 25 levels, +50%), carry never loses fractional essence, and raw refunds/gear-pool payouts bypass it.
- [ ] Efficient HP/Attack/Defense Training each use −0.5% cost per level (max 100 levels, −50%), affect only their own stat, and never reduce an upgrade below 1 essence.
- [ ] Scholarship uses +1% speed per level (max 100 levels, ×2.00), immediately recalculates active project timers and future starts; paused progress is untouched.
- [ ] Frugal Methods uses −1% cost per level (max 50 levels, −50%), affects the next start/resume, self-discounts, and does not re-price active projects.
- [ ] Smithing Yield uses +2.5% per level (max 100 levels, +250% / ×3.50), thousandths carry is correct for both owned gear and soulbound break-downs, and previews do not consume carry.
- [ ] Smithing Cost uses −0.5% per level (max 100 levels, −50%) in `CanUpgrade`, `Upgrade`, and Equipment display, with a minimum cost of 1 stone.
- [ ] Boss Study has 10 levels, costs 5,000 essence / 24h 29m at L1, affects bosses spawned after completion, not minions/normal/elites.
- [ ] Boss Slayer has 25 levels at +1% damage per level (max +25%), multiplies all hero damage to a boss exactly once, and affects no non-boss target.
- [ ] Mid-run completion updates meta/economy/smithing effects immediately where specified and stat/boss levels as described.
- [ ] In-run game-speed setting (1–4×) has no effect on research timer duration.

### Catalog and balance checks

- [ ] Catalog contains 14 lines and **1,020 total levels**, with max levels matching 5.3 exactly: Scholarship 100, Frugal 50, Vitality/Might/Fortitude 100 each, Ascendance 10, Essence Affinity 25, Efficient HP/Attack/Defense 100 each, Smithing Yield 100, Smithing Cost 100, Boss Study 10, Boss Slayer 25.
- [ ] Tapered growth applies after every 10 levels using `1 + (baseGrowth - 1) * 0.6^floor((n - 1) / 10)`.
- [ ] Early lap-7 tutorial lines (Vitality, Might, Fortitude) share the L1–L5 sequence (`10 → 20 → 35 → 60 → 90` essence; `5m → 8m → 12m → 17m → 25m`), hit L10 raw targets of **400 essence / 1h 30m**, and reach **186,080 essence / 8d 7h 42m** raw at L99 → L100.
- [ ] The six non-tutorial 100-level lines (Scholarship, Eff. HP/ATK/DEF, Smithing Yield/Cost) start at **20 essence / 5m**, scale L1–L5 increments by **+33%** (`20 → 35 → 55 → 85 → 125` rounded), use the same L6+ multipliers and 40% taper, and reach **247,490 essence / 11d 1h 35m** raw at L99 → L100.
- [ ] All cost/time values across all 14 lines fit comfortably inside 32-bit `int` storage under the 40% taper.
- [ ] A player who ignores Research still makes normal Upgrades and Smithing progress; Research compounds it without trivializing lap scaling.
- [ ] Boss Study + Boss Slayer do not make the 7-lap boss a non-event before their late levels.
- [ ] Maxed Smithing Yield (+250%) + Smithing Cost (−50%) produce the expected ~7× overall Smithing efficiency and no overflow.
- [ ] Power lines max at +50% total stat each; Ascendance maxes at +20% essence bonus; Affinity maxes at +50% essence; Frugal/Training max at −50% cost.

### UI checks

- [ ] Five tabs fit on 1080 × 1920 with no overlap and Main remains centered.
- [ ] Five slot rows fit above the catalog scroll and remain readable on narrow aspect ratios.
- [ ] Safe-area/notch margins keep all text and buttons visible.
- [ ] Locked, available, unaffordable, running, paused-free-resume, and max states are distinguishable without color alone.
- [ ] Max levels and total level counts are hidden: cards show `Lv N`, never `Lv N / 100` or `Lv N / Max`; detail sheets show current level only.
- [ ] Timers update once per second without rebuilding the whole menu or resetting scroll.
- [ ] Progress bar and remaining time agree with stored timestamps and Scholarship speed changes.
- [ ] Pause confirmation clearly says essence is not refunded, progress is kept, and this target resumes free.
- [ ] All-slots-busy and cannot-afford messages explain the reason and next step.
- [ ] Completion popup/toast is readable, non-blocking during a run, and does not stack behind another modal.
- [ ] First-time lap-7 coach mark points to Vitality/Start, is dismissible, and never blocks input.
- [ ] The three-step Research header strip remains readable and teaches spend → wait → permanent bonus without a modal.
- [ ] "Completed while you were away" appears on launch when applicable.

---

## 12. Risks and mitigations

| Risk | Mitigation |
|---|---|
| Players start a long project and regret the sunk essence | Pause keeps all progress and makes that target free to resume; no essence is lost on a later resume. |
| Players park many projects for free resumes | Each paused target occupies no slot until resumed; paid cost was already consumed, and there is no refund, so parking has no economic exploit. |
| New players do not notice the tab | Keep the tab visible while locked with the lap-7 goal; first projects are affordable after the first boss. |
| Real-time gates frustrate players who want immediate progress | All nine 100-level lines start at 5m; other first levels are 24m–1h42m, with Ascendance (4d 18h) and Boss Study (24h 29m) as deliberate exceptions; all effects apply immediately on completion. |
| Scholarship becomes mandatory/overpowered | Cap at ×2.00 speed across 100 levels; it is the only timer accelerator. |
| Late-game exponential blowup or `int` overflow | The **40% 10-level taper** reduces `(g - 1)` by 40% every 10 levels, keeping L99 → L100 at 186K–247K essence and 8.3–11.1 days raw (well within 32-bit `int` limits). |
| Save corruption or old saves break | Null-safe normalization, fixed 5-slot array, id-string records (not index-based), invalid slots become free-resume, immediate sync is delta-based and idempotent. |
| Clock manipulation/rollback | Use UTC and `lastSeenUtcTicks` clamp; accept forward-clock completion in a single-player offline game. |
| UI rebuilding every second causes jank | View handle with `Tick` updates only text/images; rebuild only on state changes. |
| Immediate mid-run effects double-apply or break HP | Store applied levels in `RunData`; compute rounded old/new delta; add HP delta to current HP; sync once on load. |
| Economy inflation from Affinity/Training/Research discount | Affinity uses carry and caps at +50% (25 levels); Training caps at −50% per stat (100 levels); Frugal caps at −50% (50 levels); verify against simulations. |
| Smithing becomes trivial too early | Yield/Cost both unlock at lap 35 and require 100 levels to max; guardrail test checks overall ~7× efficiency cap (×3.50 stones, −50% cost). |
| Feature scope grows into a second full game | Launch with 14 lines, 5 slots, no accelerators, no auto-repeat, no class/gear-specific lines. Add categories only after v1 is tuned. |

---

## 13. Resolved final decisions

1. **Ascendance:** kept in the catalog at lap 420, requiring Vitality, Might, and Fortitude at Lv 5. The name **Ascendance** is kept.
2. **Slot gates:** best lap 7 / 21 / 77 / 144 / 350.
3. **Line gates:** lap 7 — Vitality, Might, Fortitude; lap 21 — Scholarship, Frugal Methods, Essence Affinity; lap 35 — Smithing Yield, Smithing Cost; lap 63 — Efficient HP, Attack, and Defense Training; lap 84 — Boss Study; lap 210 — Boss Slayer; lap 420 — Ascendance.
4. **Categories:** `Essential` (Scholarship, Frugal Methods), `Power` (Vitality, Might, Fortitude, Ascendance), `Prosperity` (Essence Affinity, three Efficient Training lines, Smithing Yield, Smithing Cost), `Trials` (Boss Study, Boss Slayer).
5. **Catalog size:** 14 lines / 1,020 total levels.
6. **Max levels:** Scholarship 100; Frugal Methods 50; Vitality, Might, Fortitude 100 each; Ascendance 10; Essence Affinity 25; Efficient HP, Attack, Defense Training 100 each; Smithing Yield 100; Smithing Cost 100; Boss Study 10; Boss Slayer 25.
7. **Per-level effects:** Scholarship +1% speed; Frugal −1% research cost; Vitality/Might/Fortitude +0.5% total stat; Ascendance +2% essence bonus; Affinity +2% essence; each Efficient Training −0.5% upgrade cost; Smithing Yield +2.5% stones; Smithing Cost −0.5% stone cost; Boss Study unchanged (boss HP −2%, ATK −1%); Boss Slayer +1% boss damage.
8. **Power semantics:** Vitality/Might/Fortitude multiply the final total stat after base, essence, gear, and other multipliers. Ascendance remains essence-upgrade-only.
9. **Special L1 cost/time:** Ascendance 50,000 essence / 4d 18h; Boss Study 5,000 essence / 24h 29m. Both cap at L10 before the first taper.
10. **10-level taper:** every 10 levels, both cost and time increment multipliers taper by reducing `(g - 1)` by **40%** (`1 + (g - 1) * 0.6^floor((n - 1) / 10)`).
11. **Tutorial 100-level lines (Vitality, Might, Fortitude):** explicit L1–L5 sequence (`10 → 20 → 35 → 60 → 90` essence; `5m → 8m → 12m → 17m → 25m`), growing from L6 onward by `1.2526344597` (cost) and `1.1664600183` (time) with the 40% taper. L99 → L100 raw: **186,080 essence / 8d 7h 42m**.
12. **Non-tutorial 100-level lines (Scholarship, Eff. HP/ATK/DEF, Smithing Yield/Cost):** start at **20 essence / 5m**, with L1–L5 increments increased by **+33%** vs. the tutorial track (`20 → 35 → 55 → 85 → 125` rounded), growing from L6 onward by the same `1.2526344597` / `1.1664600183` multipliers with the 40% taper. L99 → L100 raw: **247,490 essence / 11d 1h 35m**.

No open design questions remain; the plan is ready for implementation when approved.

---

## 14. Sources

- Towerstats.org, **The Tower Labs: Slots, Research Categories, Lab Speed and Boosts** (updated 2026-12-22): <https://towerstats.org/guide/labs/>
  - Lab unlock at Tier 1 Wave 30; up to five slots; 4,900 gems total; 160 research lines in 11 categories; switching refunds coins and preserves time; Labs Speed ×2.98 at Lv 99; Labs Coin Discount 29.7%; gem rushing and elite-cell boosts.
- Towerstats.org, **The Tower Lab Priority: Which Labs to Research First** (updated 2026-12-22): <https://towerstats.org/guide/lab-priority/>
  - Early/mid/late priority tables, keep all slots busy, payback/ROI logic for Labs Speed, slots-first advice, Labs Speed ×2.98, switching and boost guidance.
- *The Tower: Idle Tower Defense* Fandom wiki, **Laboratory** and **Labs Speed**: <https://the-tower-idle-tower-defense.fandom.com/wiki/Laboratory>
  - Labs as scaling and max-cap upgrades, additional currency of time, coin-limited early / time-and-slot-limited late, five labs and slot costs, pause/switch rules.
- Tower Hub, **Lab Upgrades** (last verified 2026-12-19): <https://www.tower-hub.com/wiki/lab/lab-upgrades>
  - Cross-check of slot costs, switching behavior, auto-research, gem-rush efficiency, boost costs, Labs Coin Discount, and research time curves.
- Local project context: `Assets/Scripts/RogueBoard/RunRules.cs`, `Combat.cs`, `GameData.cs`, `GameController.cs`, `Equipment.cs`, `ItemLevels.cs`, `Smithing.cs`, `HeroPower.cs`, `SaveSystem.cs`; `simulation-data.md`; `Assets/Scripts/Design/third-wave-stages/stage-2-balance-scaling.md`; `Assets/Scripts/Design/fourth_feedback.txt`.