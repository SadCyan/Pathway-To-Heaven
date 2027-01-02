# Current design and code (2026-12-27)

Code: Assets/Scripts/RogueBoard (namespace RogueBoard). This replaces the starter scripts described in game-basics.md. Not yet compiled in Unity by Claude.

## Decided
- Keep the Monopoly-style board, 11x11.
- Spaces between corners are randomized among chance events, battles and basic stat boosts.
- Every 7th lap ends with a boss fight at Start that can't be skipped (other laps have none). Completing a lap opens a menu to pick a stat boost or an upgrade to an owned skill, then the non-corner spaces are re-randomized.
- Equipment slots: Helmet, Body, Main hand, Off hand, Necklace, Ring.
- Menu has four bottom buttons, left to right: Classes, Upgrades, Main (start or continue a run), Equipment.
- Classes: the player sets an active class, which decides the pool of skills and skill upgrades that can be randomly offered during a run. Shadowblade, Spellweaver, Paladin, Blade Charmer, Duelist and Summoner are implemented (see `ClassDesign/Shadowblade.md`, `ClassDesign/Spellweaver.md`, `ClassDesign/Paladin.md`, `ClassDesign/BladeCharmer.md`, `ClassDesign/Duelist.md` and `ClassDesign/Summoner.md`). The class is fixed when a run starts.
- Equipment tab on the main menu: top 3/8 shows equipped items, the rest is the Stash (owned, unequipped).
- The shop can be used when passing by. Landing on it guarantees a rare or better item, or discounts 2 of 3 items.
- Difficulty scales with laps: enemy health and damage rise slightly, gold from battles and events rises a little, and higher rarity items get more likely in the shop.
- Once the player has bought at least 1 item in a run, one shop slot offers an upgrade (one tier higher, better stats) for a random equipped item, shown before buying.
- The shop sells stat training: one random primary stat (HP, ATK, DEF) per visit, up to 2 boosts. Stand-ins: +20 HP / +3 ATK / +2 DEF, 35g then 55g. Added because items were too easy to get.
- Scaling lowered again (deaths around lap 6 with the new items): enemy HP x1.36 per lap, attack x1.31 to lap 5 then x1.17. This replaces the numbers further down.
- Learned skills show as chips on the board. Tapping one opens a tooltip with its effect; tapping anywhere else closes it. Auto-roll waits while it's open.
- Game speed control: 1.0x to 4.0x in steps of 0.5, with separate - and + buttons (no wrap), in the Settings popup.
- Crits show a small yellow spark.
- Boss: 2-3x Brute health, slightly more damage than the lap's enemies, at most 2 minions (usually 0 or 1), drawn much larger. After losing a turn it can't be frozen or stunned for 2 turns. "BOSS INCOMING" pulses in bright red over the landscape and fades out when the fight begins.
- Boss stand-ins: named Warlord, attack 1.2x Brute, minions 55% none / 35% one / 10% two; reward 100 gold (lap scaled), 5 essence, 50 XP. Warning appears once Start is within 12 spaces on a boss lap.
- Boss victory reward choice: after the existing gold, essence and XP rewards, choose either one of up to 3 class skills (new skills before upgrades) or a random Epic/Legendary class-appropriate item at the boss lap level. Resolve this choice before the lap-completion boost; the saved offers persist across reloads.
- "Auto-roll" toggle: rolls for the player whenever they could press Roll, and waits when their input is needed (shop, lap boost, menus).
- Unaffordable shop items are darkened.
- On defeat, the player may pick one item gathered in the run to keep, or keep nothing. A kept item becomes soulbound (small purple "s", thin black outline, bottom right).
- A new run takes the soulbound item equipped in the Equipment tab, if any (no prompt at run start). Soulbound items are kept automatically and are not in the keep list. They can be replaced during a run, but get no shop upgrade offers while worn.
- XP bar: like the HP bar, yellow, a third of its width.
- Every attack, hero and enemy, has a 5% miss chance and a 5% crit chance for 175% damage. Misses and dodges show small "miss" / "dodge" text that floats up and fades over the target. Bleed, poison, burn and splash damage can't miss or crit. Blinded enemies miss 50% of the time.

## Placeholder choices (open to change)
- 40 spaces, 36 non-corner (16 battles, 11 chance, 9 boosts). Corners: Start, Rest, Shop, Treasure.
- The move pauses on Start or the shop, then finishes.
- Lap choices: +25 max HP, +4 attack, +2 defense. Each lap gives 5 essence.
- Classes made the player far stronger, so (2026-12-27) enemy HP and attack compound per lap (current values above; knobs in Combat.cs). Battle, treasure and purse gold +10% per lap.
- Enemy attacks always deal at least 25% of their attack before shields. From round 20 of a fight enemies gain +15% attack per round.
- Roster: Goblin, Brute (lap 1); Skeleton (armored), Wolf (hits twice) from lap 2; Wraith (ignores half defense), Troll (heals 6% per round, stops after round 10) from lap 3; Ogre from lap 4. 1-2 enemies, 35% chance of 3 from lap 4, at least 2 from lap 7.
- Shop odds on lap 1: 70% Common, 25% Rare, 5% Epic. Each lap adds 5 points Rare (max 50) and 3 points Epic (max 30). Lucky rare-or-better is Epic 20% of the time, +5 per lap (max 60).
- Rarities (2026-12-27): Common, Uncommon, Rare, Epic, Legendary. Every natural Legendary has an extra bonus stat.
- Stars replace rarity upgrades: up to 3 per item, HP/ATK/DEF x1.4 and secondary stats x1.15 per star (at least +1). Rarity never changes. A 3-star Common is about a fresh Rare.
- Obtaining gear (Equipment tab, "Obtain Gear"): 20 Essence each, from a standard banner or the active class's attribute banner. Odds: Common 85%, Uncommon 11%, Rare 3%, Epic 0.9%, Legendary 0.1%. Obtained gear is kept between runs.
- Duplicates needed for stars 1/2/3: Common 3/5/8, Uncommon 3/5/7, Rare 2/5/7, Epic 2/4/6, Legendary 1/1/3. Maxed items leave the pool; if a whole rarity is maxed the essence is refunded.
- A run can start with obtained gear in every slot, but still only 1 soulbound item, which takes over its slot.
- Equipment screen (2026-12-27, from the user's mockup): worn gear as icon tiles around the hero (weapon, off hand, jewelry left; helmet, body, trinket right), Smithing Level total, a By Rarity / By Slot sort, an Obtain Gear button, and a scrolling 5-wide icon stash. Item level is separate from rarity and only shows during runs. Per-item art can go in Resources/Items/<id>.png.
- Smithing (2026-12-28): unwanted stash gear breaks down into Smithing Stones (per copy: Common 1, Uncommon 3, Rare 8, Epic 25, Legendary 80). Stones level up equipment slots, not items: +10% HP/ATK/DEF per level (rounded up) from whatever is worn there, max Lv.20, cost 5 x current level. Smithing Level = sum of slot levels. A green arrow marks an affordable upgrade. Secondary stats grow +4% per slot level.
- Caps (2026-12-28, gear and skills combined; in HeroPower.cs): Dodge 90% (Vanish and Perfect Dodge sure dodges are separate), Skill Trigger Chance bonus 50%, Lifesteal 50%, Crit chance 100% (each 1% over = +2% crit damage, Backstab included), Deflect chance 90% (each 1% over = +2% of damage deflected, base 50%), 2nd hit 100%. Extra Attack, Healing and Shield Power have no cap; a shield can't exceed 2x max HP. Damage Reduction and Counter stay at 40%.
- Extra attack over 100%: one extra is certain, the rest is the chance of a third attack. Extra attacks and 2nd hits trigger on-attack effects (bleed, poison, smoke, stacks, Overcharge, spells); Backstab stays first attack only. A 2nd hit can extra attack and an extra attack can 2nd hit, but neither loops back.
- AoE: a collateral target never takes more than the primary target, before its own damage-taken effects. Death Mark is limited to the killing blow (100% attack for bleed/poison/burn kills); Chain Lightning crits or not as one bolt; Gravity Well is limited to the pushing hit.
- A Stats button (run screen and Equipment tab) lists the hero's totals and percentages; capped values show in yellow. No skill sections.
- Trigger chances in skill tooltips and offers show total (base% + bonus%) when there is a bonus, capped at 100% in yellow.
- Chance Space events (tile label "Chance"): the trap takes 5-15% of max HP, at most half of current HP; the healer restores 10-25% of max HP, leaning higher the lower the hero's HP.
- Telekinesis "stuns" for 1 turn (same behavior as the old push back).
- Stage 1.5 (2026-12-28): the main menu has New Run (with confirmation) beside Continue Run. HP and XP bars sit top left, a menu button top right opens Settings, Abandon Run and Main Menu. Speed and auto-roll live in Settings. Abandoning keeps no item.
- Item levels 1-777 (ItemLevels.cs): after stars, +2% HP/ATK/DEF and +0.3% other stats per level above 1, kept in tenths, then slot smithing. New gear comes at the lap's level, the soulbound item levels with the lap, star ups keep the level. Levels only show during runs; in the menu, slot upgrades are labeled "Smithing Lv.N".
- Shop upgrade offers add one star (price 60% / 90% / 130% of the item's price for stars 1 / 2 / 3). Maxed items and the soulbound slot are never offered. If nothing qualifies, the slot sells a normal item. An upgraded item replaces the old one in the keep list.
- Speed and auto-roll are remembered between sessions. Auto-roll stays on after input is given, with a 0.8s (game time) pause before each roll.
- Single hero. All numbers are untuned.
- Tiers: Common 40g, Rare 90g, Epic 160g; 30% discount. Landing picks one of the two bonuses at random.
- Shop gear is equipped at once and lasts for the run. Potion (30g) still sold.
- "Cannot be upgraded" means only the soulbound item itself; other upgrade offers still appear.
- Starter items removed. The stash holds soulbound items only.

- Shields absorb 75% of each landed incoming hit (integer floor); the remaining 25%, including rounding remainder, always reaches health. If the shield cannot cover its share, it is consumed and the shortfall also reaches health.
