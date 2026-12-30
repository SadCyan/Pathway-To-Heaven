# New-player balance findings (2026-12-30, updated with Shop.cs, HeroPower.cs, Skills.cs)

Goal (user): addicting for new players: a real challenge, plus noticeable and meaningful progression between runs in the first several hours.

Source: balance_sim.py. Follows Combat.cs, Shop.cs, HeroPower.cs, Skills.cs, ItemData.cs. Still guessed: gold per enemy (not in the shared files), Paladin and Spellweaver battle effects (from skill text). Not modeled: smithing, treasure, black market, bounty. The bot buys every shop upgrade it can afford.

## Current state
- In-run shop gear changes the picture more than anything else. Stage 2, first-run average lap: no shop 4.2-4.9; gold 5 per enemy 5.8-8.0; gold 8 per enemy 6.2-9.3.
- Calibration: under pre-Stage-2 rules, gold 8 gives 4.4-5.4 (90th percentile 6-8), close to the user's test runs (lap 6-8).
- So Stage 2 may be too easy: with gold 5-8, the first boss is beaten on run 1 by 13-45% and by run 3 by 62-89%. Depends on the real gold income.
- The lap-6 change for 3-enemy fights and Ogre is on hold: with the shop it makes early runs easier still. Earlier lap numbers and proposals in this project did not include the shop.
- Paladin is weakest in every setting (no shop, run 10: 8.3 laps against 9.0 and 10.0).

## Code issues
- Shop.cs legendary odds are min(10, lap)% per item (lap 1: 1%, lap 10: 10%), not the table recorded in items.md (0.5% / 2% / 3.5% at laps 1 / 10 / 20). About 3-5 legendary offers in laps 1-20, target was about 1.
- Shop.MatchingWornUpgrade returns the worn id in every branch, so soulbound items get Star Up offers, and 3-star items get offers that add nothing.
- Combat.cs: `Battle.night` is not assigned in any shared file.

## Next
Need the gold reward code (and SpellweaverBattle / PaladinBattle) before tuning numbers. Gear-pull finding (stat levels beat pulls early) was measured without the shop.
