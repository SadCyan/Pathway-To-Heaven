# Items (2026-12-27)

From the user's older item design document, implemented in ItemData.cs (all 360 items and numbers live there) and Equipment.cs. Not yet compiled in Unity.

## Second wave (2026-12-29)
- User asked for many more standard and attribute items: now 360 (3 per slot, rarity and pool). Full name list: Assets/Scripts/Design/item-list.md.
- Claude's choices: new items are sidegrades of the originals (different stat mixes, similar power), untested. Standard items now get small secondary stats from Rare up.
- Fallback icons (user's request): Agility off hands show a point-down knife (Icons/OffHandAgility), Intellect off hands a book (Icons/OffHandIntellect). Other off hands keep the shield.
- Duplicates per star lowered to a third, rounded up (user's request): Common/Uncommon/Rare 1/2/3, Epic 1/2/2, Legendary 1/1/1.

## Shop and black market rarity (2026-12-29)
- User's target: about 1 legendary in the first 20 laps (was often 2+), rarer gear rising slowly to lap 777, Common and Uncommon falling.
- Shop legendary chance per item: 0.5% lap 1, 2% lap 10, 3.5% lap 20, 4% lap 50, 6% lap 100, 9% lap 200, 13% lap 400, 18% lap 777. Full tables in Shop.cs.
- Simulated laps 1-20: about 1.0 legendary offered on average (was about 4).
- Bounty and boss rewards unchanged.

## Stat spread (2026-12-29, user's rules; in code, untested)
- Agility: helmet/body/jewelry/trinket have Dodge, Crit, Crit Damage (Epic+), Parry. Jewelry/trinket/main/off have Damage Over Time. Main hand and jewelry, Rare+: Lifesteal 1-5%.
- Intellect: all slots have AoE, Skill Trigger, Healing, Shield Power. Main/off, Rare+: Lifesteal 1-5%. All but helmet/body: Crit, Crit Damage (Epic+).
- Strength: non-main-hand slots have Healing, Shield Power, HP. Helmet/body/off: Block, Deflect, Thorns (Epic+). Main hand: Crit, Lifesteal (Rare+), Cleave 15-70% (Epic+), AoE.
- Special effects: damage over time can crit (Whisper of Death, Coil of the Serpent); skills can crit (The Unwritten Tome, Ring of the Cosmos).
- Claude's battle rules (open to change): Parry negates the hit and ripostes for 30% (cap 30%); Block stops 75% (cap 40%); Thorns returns that % of the attacker's attack; Cleave hits all other enemies for 50%.
- Claude's call to confirm: spells (Fireball, Chain Lightning) no longer crit without the effect; HeroPower.SpellsCritWithoutGear reverts it.

## Decided by the user
- Slots: Helmet, Body, Main hand, Off hand, Jewelry (old ring + necklace), Trinket.
- Classes are Strength, Agility or Intellect. Standard items suit every class; attribute pools only that attribute.
- An attribute item can only be taken into a run as the soulbound item if the active class matches.
- Attribute items show a letter bottom left: red S, green A, blue I.
- Classes not built yet: Berserker, Ironclad (Strength), Duelist (Agility), Chronomancer (Intellect). Class-specific legendaries are still to be designed.
- Design notes from the document: about 1.5x per rarity tier, secondary stats capped at 15-18%, no slows.

## Claude's choices (open to change)
- Rarities: Common, Uncommon, Rare, Legendary. Prices 40/70/110/180g; upgrades 50/75/120g, 1.5x stats per step.
- Attack is about 1/3 of the document's numbers, Defense about 1/5, HP about the same or slightly lower.
- Second-hit off hands: 35/45/60/85% (document said 85% at every rarity).
- Name clashes renamed: Strength "Tower Shield" to Bulwark Shield, Agility "Executioner's Blade" to Assassin's Edge.
- Stacked caps: dodge 75%, damage reduction 40%, lifesteal 30%. Deflect halves a hit.
- Shop odds lap 1: 60/28/10/2 (Common to Legendary).
- Class 3 placeholder is Strength so that pool can be tested.

## Item levels (2026-12-28, approved)
- Every item has an Item Level, 1 to 777. After stars: +2% HP/ATK/DEF and +0.3% secondary stats per level above 1, to the nearest 0.1.
- Run gear starts at the run's first lap (1 for now); shop and bounty items come at the current lap; the soulbound item follows the lap.

## Settled later the same day
- The shop potion stays (used up on purchase).
- Counter-Attack Chance goes on some Agility items. Claude put it on the four Agility body armors in place of their Dodge: 5/8/12/15%. A counter deals 50% damage (stand-in).
