# Chance Space events: 12 designs (2026-12-27, updated 2026-12-28)

Built: Training Dummy, Essence Cache, Shifting Ground, Ambush, Loaded Dice, Blood Altar, Gambler, Cursed Idol, Bounty Poster (code in ChanceEvents.cs). Not built: Wandering Smith, Abandoned Pack, Forgotten Tome. Choice events can be declined. Bounty appears from lap 3, and its prize can be worn or sold.

Existing events: purse, healer, trap, pickpocket (-20 gold). Healer: restores 10-25% of max HP, weighted higher as HP drops (Healing bonus applies). Trap: 5-15% of max HP, never more than half of current HP, so it can't kill. Every log line starts "Chance Space:".

All numbers are first guesses. "Scaled" gold rises 10% per lap, like current gold. HP costs never drop the hero below 1.

## Happen at once
| Event | Effect |
|---|---|
| Training Dummy | Gain 15 XP, +5 per lap. |
| Essence Cache | Gain 3 essence, which carries over between runs. |
| Shifting Ground | The next 3 battle or chance spaces ahead become boost spaces. |
| Ambush | Fight now. Enemies act first on round 1. Double gold if you win. |

## Player chooses
Every one of these can be declined. Auto-roll waits for the answer.

| Event | Offer | Trade-off |
|---|---|---|
| Loaded Dice | Pick your next roll from 3 random results (2-12). | None; a chance to aim for the shop or avoid a fight. |
| Blood Altar | +10% ATK for the run. | Lose 25% of max HP now. |
| Gambler | Bet 30 scaled gold. Roll a die: 4-6 pays double. | 1-3 loses the bet. |
| Wandering Smith | Upgrade one random worn item a tier for 40 scaled gold. | Never Legendary or soulbound items. |
| Abandoned Pack | A random item: equip it, or sell it for gold. | Equipping replaces what is in that slot. |
| Forgotten Tome | Pick 1 of 3 skills or skill upgrades. | Enemies have +25% ATK in your next battle. |
| Cursed Idol | 100 scaled gold now. | Enemies have +15% HP for your next 3 battles. |
| Bounty Poster | Fight one elite (an Ogre or Troll with 1.8x HP) now. Winning gives a Rare or better item. | Losing ends the run. |

## Notes
- Suggested weighting: instant events a little more common than choices, so runs don't stop too often.
- The healer and trap scale with max HP (2026-12-28).
- Events that need something the player lacks (no upgradable item, not enough gold) should not be rolled.
