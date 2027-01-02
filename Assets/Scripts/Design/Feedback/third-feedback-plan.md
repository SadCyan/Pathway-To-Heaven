# Third Feedback — Organized Implementation Plan

## Stage 1: Core UI/UX & Combat Clarity
**Goal:** Improve player information, reduce confusion, and polish the combat experience. These are foundational quality-of-life changes that benefit all future content.

| # | Item | Priority | Notes |
|---|------|----------|-------|
| 1.1 | Enemy health bars | High | Small bars under enemy position (not following sprite). Visual-only, no numbers. |
| 1.2 | Buffs/debuffs display with stack counts | High | New UI panel showing active effects and stack numbers. Critical for combat clarity. |
| 1.3 | Combat pause button + scrollable combat log | Medium | Add pause control and scroll functionality to combat log. |
| 1.4 | Remove "Smithing Lv.X" from mid-run UI | Low | Remove from equipment stats screen and shop item offers mid-run. Retain where relevant (e.g., post-run review, smithing-focused screens). |
| 1.5 | Main menu "Continue" shows current class | Low | Append class name to continue button text. |

---

## Stage 2: Balance & Scaling
**Goal:** Fix long-term progression curve so players can realistically reach 777 laps without being wall'd early. These changes affect core gameplay feel.

| # | Item | Priority | Notes |
|---|------|----------|-------|
| 2.1 | Tone down enemy scaling | High | Reduce HP scaling past lap 9. Reduce DEF, ATK, HP scaling past lap 14. Combat currently drags and unlucky variance ends runs prematurely. |
| 2.2 | Scale essence stat boosts | High | Early levels (1-5): reduce from +2 to +1 per level. Slowly scale upward to reward long-term investment. |
| 2.3 | Scale essence costs | Medium | Lower early-level essence costs; apply gradual scaling to match the toned-down stat gains. |
| 2.4 | Lap-based essence rewards | Medium | Bonus essence for completing laps. Possible tiers: laps 1-7, 8-14, etc. (1:1 or tiered bonus). |
| 2.5 | Shop potion cost scaling | Medium | Potion costs % of player's money with a minimum floor. Prevents healing being too cheap late-run. |

---

## Stage 3: Systems Depth & Polish
**Goal:** Deepen existing systems (skills, loot, progression) before adding new classes or major features.

| # | Item | Priority | Notes |
|---|------|----------|-------|
| 3.1 | Upgrade skill tooltips merged into base skills | High | Upgrade skills no longer have their own markers. Instead, append upgrade tooltip info to the base skill it modifies. |
| 3.2 | Boss loot uses shop comparison modal | Medium | Reuse shop item comparison modal; replace "Confirm Purchase/Cancel" with "Take Item/Sell Loot". Lets players compare loot to current gear. |
| 3.3 | New tiered skill system (skill tree) | High | New skill layer unlocked only when: prerequisite skills are maxed AND all upgrades on that skill are at least rank 1. Some skills require two maxed prereqs. Creates meaningful build investment and extends skill relevance past lap 20s. |
| 3.4 | Level-up confetti celebration | Low | Confetti pop-up before the skill selection screen on level-up. Explodes, falls, then fades. |

---

## Stage 4: New Classes & Visual Identity
**Goal:** Expand class variety and player expression. Depends on Stage 3's skill system being solid.

| # | Item | Priority | Notes |
|---|------|----------|-------|
| 4.1 | Duelist class (Agility) | High | Off-hand slot restricted (cannot equip). Thematic: sword-wielding duelist. Kit: multi-hit combos, parrying blows, piercing key enemy defenses. |
| 4.2 | Sword Charmer class (Intellect) | High | Thematic: conjures magical blades/weapons. Kit: multi-hit combos, hail of daggers/knives, massive magical greataxe for single-target demolition. |
| 4.3 | Class visual identity on player character | Medium | Pixel art accessories on the white block character (e.g., thief mask, wizard hat). Gives each class distinct visual identity. |

---

## Stage 5: Perk System (Milestone Unlocks)
**Goal:** Provide long-term progression and reduce mental fatigue for players attempting very long runs. These are endgame/meta features.

| # | Item | Priority | Notes |
|---|------|----------|-------|
| 5.1 | Auto-Roll perk | Medium | Currently baseline; convert to an earned perk after reaching certain milestones. |
| 5.2 | Auto-skill-select perk | Medium | Players set skill priority list; auto-chooses skills mid-run. Unlock conditions: must have used and maxed each skill in a previous run. Priority list length gradually unlocks with milestones. |
| 5.3 | Auto-Shop perk | Medium | Filterable auto-buy: priority stats, rarity filters, attribute-specific gear, only upgrades in priority stat, star-ups/higher-level same gear. Additional features: auto-buy potion if not full HP, auto-buy training till out of stock. Gradual unlock of deeper features. |
| 5.4 | Auto-accept/decline chance events perk | Low | Players can set rules for auto-handling random events. |

---

## Implementation Order Summary

1. **Stage 1** — UI/UX & clarity (quick wins, immediate quality impact)
2. **Stage 2** — Balance & scaling (critical for long-term gameplay viability)
3. **Stage 3** — Systems depth (skill tree, tooltips, loot polish)
4. **Stage 4** — New classes & visuals (content expansion)
5. **Stage 5** — Perk system (endgame/milestone progression)

## Cross-Cutting Considerations

- **Skill system (3.3)** is the most ambitious single feature and will require careful design to integrate with existing skills and new classes.
- **Enemy scaling (2.1)** changes will affect all classes and should be tested before new classes launch.
- **Perk system (Stage 5)** depends on a solid base game loop; premature implementation could lock in bad patterns.
