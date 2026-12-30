# New-player balance findings (2026-12-30, gold formula verified and corrected)

Goal (user): addicting for new players: a real challenge, plus noticeable and meaningful progression between runs in the first several hours.

Source: balance_sim.py. Follows Combat.cs, Shop.cs, HeroPower.cs, Skills.cs, ItemData.cs, RunRules.cs gold rewards. Not modeled: smithing, treasure, black market, bounty. The bot buys every shop upgrade it can afford.

**Update:** Gold reward formula verified against RunRules.cs and corrected. All numbers below reflect actual game gold.

## Current state (with corrected gold)

### Progression with shop (100 seeds × 20 runs per class)
- **Run 1 averages:** Shadowblade 13.6, Spellweaver 11.4, Paladin 7.9
- **Run 20 averages:** Shadowblade 36.0, Spellweaver 29.9, Paladin 29.6
- **First boss clear on run 1:** Shadowblade 61%, Spellweaver 62%, Paladin 42%

### Key observations
- Shop gear is the dominant progression driver. Stats-only sim gains only +5 laps over 40 runs; with shop, Shadowblade gains +22 laps in 20 runs.
- Early progression is explosive (runs 1-3): +7.5 to +11.5 laps gained. This hooks players well.
- Late progression plateaus sharply (runs 15-20): +0.3 to +2.8 laps. Players may churn here.
- Paladin's explosive early growth (7.9 → 29.6 over 20 runs, biggest "wow" factor) means it no longer needs a significant buff, but its late-game plateau is the hardest.
- Shadowblade scales best long-term (36.0 avg at run 20), Spellweaver and Paladin are nearly identical (29.9 vs 29.6).

### Stage 2 difficulty assessment
- First boss (lap 7) clear on run 1: 42-62%. Shadowblade/Spellweaver may be too easy here.
- By run 5, boss 1 is 99-100% cleared — early game becomes trivial.
- The curve is too steep early, too flat late. Consider slowing early growth and extending late growth.

## Code issues
- Shop.cs legendary odds are min(10, lap)% per item (lap 1: 1%, lap 10: 10%), not the table recorded in items.md (0.5% / 2% / 3.5% at laps 1 / 10 / 20). About 3-5 legendary offers in laps 1-20, target was about 1.
- Shop.MatchingWornUpgrade returns the worn id in every branch, so soulbound items get Star Up offers, and 3-star items get offers that add nothing.
- Combat.cs: `Battle.night` is not assigned in any shared file.

## Next
1. Gold reward formula ✅ verified and fixed.
2. Class-specific battle effects (SpellweaverBattle.cs, PaladinBattle.cs) need verification against actual sim behavior.
3. Consider adding Smithing, Treasure corner, Black Market, and Bounty systems to extend progression past run 20.
4. Legendary item rarity needs tuning (Shop.cs uses min(10, lap)% vs intended 0.5/2/3.5% table).

See [/simulations/findings/progression-curve-findings.md](<simulations/findings/progression-curve-findings.md>) for full detailed tables.
