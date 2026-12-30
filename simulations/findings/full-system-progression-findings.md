# Full-system progression findings (2026-12-30)

**New:** Smithing, treasure corners, black market, bounty, and full chance event table now modeled.

Goal (user): addicting for new players: a real challenge, plus noticeable and meaningful progression between runs in the first several hours.

Source: `balance_sim.py`. Now models Combat.cs, Shop.cs, HeroPower.cs, Skills.cs, ItemData.cs, RunRules.cs gold, Smithing.cs (slot upgrades via stones), ChanceEvents.cs (full event table), BoardGenerator.cs (treasure corners), Combat.cs Elite() (bounty fights).

## Summary: How many more laps between runs?

With all systems active (smithing, treasure, black market, bounty), the progression curve extends significantly compared to the previous sim that only modeled shop:

| Run | Shadowblade avg lap | Spellweaver avg lap | Paladin avg lap | Smithing levels (avg) |
|-----|---------------------|---------------------|-----------------|------------------------|
| 1   | 14.3                | 12.9                | 8.1             | 0.0                    |
| 3   | 25.0                | 22.3                | 16.5            | 0.0                    |
| 5   | 29.2                | 25.8                | 20.5            | 0.1                    |
| 10  | 32.4                | 28.4                | 25.8            | 0.5                    |
| 15  | 35.1                | 29.6                | 28.0            | 1.1                    |
| 20  | 35.4                | 30.8                | 30.1            | 2.2                    |
| 25  | 37.3                | 31.9                | 31.1            | 4.0                    |

**Key insight:** Smithing is still very early at run 25. It becomes a meaningful progression driver around run 30-40+ as stone accumulation compounds. The curve doesn't plateau as sharply as the shop-only sim because:

1. **Treasure corners** add consistent gold income each lap (+40 scaled per lap)
2. **Black Market** (5% on night chance spaces) provides Rare+ gear without spending essence
3. **Bounty events** (10% on lap 3+) give Rare+ items + essence for risk-takers
4. **Smithing** starts negligible but by run 50+ could add 10-15+ levels = 100-150% bonus to equipped gear

## Detailed statistics

### Shadowblade progression (100 seeds × 25 runs)

| Run | Avg lap | P10 lap | P90 lap | Boss 1 clear % | Avg essence/run | Avg smithing lvl |
|-----|---------|---------|---------|----------------|-----------------|------------------|
| 1   | 14.3    | 5       | 36      | 66%            | 117             | 0.0              |
| 2   | 22.4    | 10      | 40      | 96%            | 205             | 0.0              |
| 3   | 25.0    | 13      | 39      | 99%            | 235             | 0.0              |
| 5   | 29.2    | 15      | 43      | 100%           | 288             | 0.2              |
| 8   | 32.7    | 16      | 42      | 100%           | 333             | 0.2              |
| 10  | 32.4    | 16      | 43      | 100%           | 328             | 0.5              |
| 15  | 35.1    | 21      | 43      | 100%           | 358             | 1.1              |
| 20  | 35.4    | 21      | 45      | 100%           | 366             | 2.2              |
| 25  | 37.3    | 27      | 44      | 100%           | 394             | 4.0              |

### Spellweaver progression (100 seeds × 25 runs)

| Run | Avg lap | P10 lap | P90 lap | Boss 1 clear % | Avg essence/run | Avg smithing lvl |
|-----|---------|---------|---------|----------------|-----------------|------------------|
| 1   | 12.9    | 4       | 24      | 68%            | 97              | 0.0              |
| 2   | 20.6    | 10      | 30      | 95%            | 182             | 0.0              |
| 3   | 22.3    | 14      | 30      | 99%            | 198             | 0.0              |
| 5   | 25.8    | 15      | 33      | 100%           | 240             | 0.1              |
| 8   | 28.1    | 21      | 33      | 100%           | 268             | 0.2              |
| 10  | 28.4    | 20      | 33      | 100%           | 271             | 0.3              |
| 15  | 29.6    | 23      | 34      | 100%           | 286             | 0.8              |
| 20  | 30.8    | 26      | 35      | 100%           | 303             | 1.7              |
| 25  | 31.9    | 28      | 35      | 100%           | 315             | 2.7              |

### Paladin progression (100 seeds × 25 runs)

| Run | Avg lap | P10 lap | P90 lap | Boss 1 clear % | Avg essence/run | Avg smithing lvl |
|-----|---------|---------|---------|----------------|-----------------|------------------|
| 1   | 8.1     | 4       | 14      | 43%            | 45              | 0.0              |
| 2   | 13.7    | 7       | 22      | 88%            | 100             | 0.0              |
| 3   | 16.5    | 11      | 26      | 97%            | 127             | 0.0              |
| 5   | 20.5    | 13      | 32      | 99%            | 176             | 0.1              |
| 8   | 24.8    | 15      | 32      | 100%           | 229             | 0.4              |
| 10  | 25.8    | 18      | 33      | 100%           | 240             | 0.7              |
| 15  | 28.0    | 18      | 35      | 100%           | 267             | 1.8              |
| 20  | 30.1    | 24      | 35      | 100%           | 295             | 3.5              |
| 25  | 31.1    | 25      | 36      | 100%           | 306             | 5.6              |

## Systems added and their impact

### Smithing (Smithing.cs)
- **Mechanics:** 6 slots (Helmet, Body, MainHand, OffHand, Trinket, Jewelry), each levels 0-20
- **Bonus:** +10% HP/ATK/DEF per level to items in that slot
- **Stones:** Breakdown unwanted gear: Common=1, Uncommon=3, Rare=8, Epic=25, Legendary=80
- **Cost:** 5 × current_level stones per upgrade
- **Impact:** Negligible before run 10-15. By run 25, average 2-5 levels. By run 50+ could be 10-20+ levels = 100-200% bonus. This is the key long-term progression system.

### Treasure corners (RunRules.cs / BoardGenerator.cs)
- **Mechanics:** 1 treasure space per lap at position SideLength×3
- **Reward:** ScaledGold(40, lap) = 40 × (1 + 0.10 × (lap-1)) gold
- **Impact:** Adds ~5-15% more gold income per lap. Enables more shop purchases and black market buys.

### Black Market (Shop.cs / ChanceEvents.cs)
- **Mechanics:** 5% chance when landing on chance space during night laps
- **Offer:** 3 items at 30-80% markup, guaranteed Rare+ (uses RollBetter)
- **Impact:** Rare but powerful. Provides gear without spending essence. More impactful at higher laps where night laps are frequent.

### Bounty (ChanceEvents.cs / Combat.cs Elite())
- **Mechanics:** ~10% chance on chance spaces from lap 3+. Fight elite Troll/Ogre at 180% HP
- **Reward:** Rare+ item (RollBetter) + essence + XP
- **Risk:** Losing ends the run immediately
- **Impact:** High-risk/high-reward. Adds excitement and occasional big rewards. Most players will accept when strong enough.

### Full chance event table (ChanceEvents.cs)
- **Instant events (3× weight):** Ambush, Healer, Trap, Purse, Pickpocket, TrainingDummy, EssenceCache
- **Choice events (1× weight):** GroundShift, LoadedDice, BloodAltar, Gambler, CursedIdol
- **Special:** Black Market (5% night), Bounty (10% lap 3+)
- **Impact:** More varied and engaging chance encounters. GroundShift makes runs smoother. LoadedDice gives control. BloodAltar/Gambler offer risk/reward.

## Progression analysis

### Early game (runs 1-5)
- **Explosive growth:** +10-15 laps gained in first 5 runs
- **Primary driver:** Shop gear purchases with accumulated gold
- **Smithing:** Zero impact (not enough stones)
- **Assessment:** Hooks players well. Clear "wow" moment when run 2-3 is dramatically better than run 1.

### Mid game (runs 5-15)
- **Moderate growth:** +5-10 laps over 10 runs
- **Primary driver:** Better shop items + occasional black market/bounty rewards
- **Smithing:** Starts to matter around run 10-12 (1-2 levels)
- **Assessment:** Progression slows but is still noticeable. The curve starts to bend.

### Late game (runs 15-25+)
- **Slow growth:** +2-5 laps over 10 runs (shop-only phase)
- **Primary driver:** Smithing becomes increasingly important
- **Smithing:** 2-5 levels at run 25, but still early
- **Assessment:** This is the danger zone. Shop-only progression has plateaued. Smithing is the key to extending engagement, but it needs more time to compound.

### Extended game projection (runs 25-50+)
- **Smithing projection:** By run 50, players could have 10-20+ smithing levels = 100-200% bonus
- **Gear synergy:** Smithing amplifies all gear investments. A legendary item at smithing level 15 = 150% bonus stats.
- **Assessment:** If smithing is properly communicated and rewarded, it can extend engagement to 50+ runs. The key is making players feel the smithing progression.

## Recommendations

### 1. Smithing visibility and feedback
- Smithing is currently invisible and slow. Consider:
  - Showing smithing levels in UI prominently
  - Notifying when stones are earned from breakdown
  - Celebrating level-up milestones (e.g., "Your sword is now level 5!")
  - Making the first few upgrades cheaper (cost 3 instead of 5 stones initially)

### 2. Stone acquisition
- Currently only from breakdown. Consider:
  - Random stone drops from battles or chests
  - Higher rarity items give significantly more stones on breakdown (already implemented: Legendary=80)
  - Smithing quests that reward stones

### 3. Smithing scaling
- Current formula (5×level stones) means max level 20 costs:
  - 5+10+15+20+25+30+35+40+45+50+55+60+65+70+75+80+85+90+95+100 = 1050 stones per slot
  - 6 slots × 1050 = 6300 stones total to max everything
- This is reasonable but could be tuned based on stone drop rates

### 4. Early game challenge
- Boss 1 clear on run 1 is 43-68%. This may be too easy for Shadowblade/Spellweaver.
- Consider increasing boss HP multiplier slightly (from 2.0-3.0 to 2.5-3.5)

### 5. Legendary item rarity
- Shop.cs uses min(10, lap)% per item vs intended 0.5/2/3.5% table
- This creates too many legendaries early
- **Fix:** Implement the intended table or reduce to ~2-3% flat

## Notes on "itemdata.cs in simscripts"

There is no separate ItemData.cs in simscripts. The sim loads items directly from `Assets/Scripts/RogueBoard/ItemData.cs`. The parser extracts all 360 items with their slots, rarities, affinities, and stats.

## Files modified
- `simulations/sim scripts/balance_sim.py` — added Smithing class, treasure spaces, full chance events, black market, bounty, elite fights
