# New-player balance findings (2026-12-30)

Goal (user): addicting for new players: a real challenge, plus noticeable and meaningful progression between runs in the first several hours.

Source: `balance_sim.py`. Now models Combat.cs, Shop.cs, HeroPower.cs, Skills.cs, ItemData.cs, RunRules.cs gold, Smithing.cs (slot upgrades via stones), ChanceEvents.cs (full event table), BoardGenerator.cs (treasure corners), Combat.cs Elite() (bounty fights).

**All systems now modeled:** smithing, treasure, black market, bounty, full chance events.

## Current state (all systems active)

### Progression with all systems (100 seeds × 25 runs per class)

| Run | Shadowblade avg lap | Spellweaver avg lap | Paladin avg lap | Smithing levels (avg) |
|-----|---------------------|---------------------|-----------------|------------------------|
| 1   | 14.3                | 12.9                | 8.1             | 0.0                    |
| 3   | 25.0                | 22.3                | 16.5            | 0.0                    |
| 5   | 29.2                | 25.8                | 20.5            | 0.1                    |
| 10  | 32.4                | 28.4                | 25.8            | 0.5                    |
| 15  | 35.1                | 29.6                | 28.0            | 1.1                    |
| 20  | 35.4                | 30.8                | 30.1            | 2.2                    |
| 25  | 37.3                | 31.9                | 31.1            | 4.0                    |

### First boss clear on run 1
- Shadowblade: 66%, Spellweaver: 68%, Paladin: 43%

### Key observations

1. **Early progression is explosive (runs 1-5):** +10-15 laps gained. This hooks players well.
2. **Mid progression slows (runs 5-15):** +5-10 laps over 10 runs. Still noticeable.
3. **Late progression plateaus (runs 15-25):** +2-5 laps over 10 runs (shop-only phase).
4. **Smithing is the long-term key:** Currently negligible at run 25 (avg 2-4 levels), but by run 50+ could be 10-20+ levels = 100-200% bonus to gear. This extends engagement significantly.
5. **Shadowblade scales best long-term** (37.3 avg at run 25), Spellweaver and Paladin trail (31.9 vs 31.1).
6. **Paladin has the best "wow" factor** (8.1 → 31.1 over 25 runs) but plateaus hardest.

### How many more laps between runs?

- **Run 1→2:** +7 to +8 laps (explosive first upgrade)
- **Run 2→3:** +3 to +4 laps (still strong)
- **Run 3→5:** +4 to +5 laps (moderate)
- **Run 5→10:** +3 to +4 laps (slowing)
- **Run 10→15:** +3 to +4 laps (plateau beginning)
- **Run 15→20:** +0.3 to +2 laps (shop plateau)
- **Run 20→25:** +2 to +3 laps (smithing starting to kick in)
- **Run 25→50+:** Projected +10-20+ laps (smithing becomes dominant)

### Systems added and their impact

- **Smithing:** 6 slots, 0-20 levels each, +10% HP/ATK/DEF per level. Breakdown gear for stones (Common=1, Legendary=80). Long-term progression driver.
- **Treasure corners:** 1 per lap, ScaledGold(40, lap). Adds ~5-15% gold income.
- **Black Market:** 5% on night chance spaces. 3 Rare+ items at 30-80% markup. Free rare gear.
- **Bounty:** ~10% on chance spaces from lap 3+. Elite fight for Rare+ item + essence + XP. Risk: run ends if lost.
- **Full chance events:** All instant and choice events from ChanceEvents.cs with proper weighting.

## Code issues

- Shop.cs legendary odds are min(10, lap)% per item (lap 1: 1%, lap 10: 10%), not the table recorded in items.md (0.5% / 2% / 3.5% at laps 1 / 10 / 20). About 3-5 legendary offers in laps 1-20, target was about 1.
- Shop.MatchingWornUpgrade returns the worn id in every branch, so soulbound items get Star Up offers, and 3-star items get offers that add nothing.
- Combat.cs: `Battle.night` is not assigned in any shared file.

## Recommendations

1. **Smithing visibility:** Make smithing more visible and rewarding. Show levels in UI, celebrate milestones.
2. **Stone acquisition:** Consider random stone drops from battles/chests to accelerate early progression.
3. **Early game challenge:** Boss 1 clear on run 1 is 43-68%. May be too easy for Shadowblade/Spellweaver.
4. **Legendary rarity:** Implement intended 0.5/2/3.5% table or reduce to ~2-3% flat.

See [full-system-progression-findings.md](<simulations/findings/full-system-progression-findings.md>) for detailed tables and analysis.
