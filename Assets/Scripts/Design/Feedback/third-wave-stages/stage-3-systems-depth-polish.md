# Third Wave — Stage 3: Systems Depth & Polish

Approved 2026-12-29; plan only. Enhances existing systems with more depth, clearer feedback, and smoother interactions.

---

### 3.1 Upgrade skills merged into base skill tooltips

**Goal:** Show upgrade effects directly in base skill tooltips.

**Changes:**
- Each upgrade's description is appended to its base skill's tooltip.
- Format:
  - Base skill description.
  - Divider.
  - Each upgrade: bullet or subsection with name, cost, and effect text.
- Tooltip UI adjusts height or becomes scrollable for long content.

**Example:**
```
Sword Slash
Deal 10 damage with your sword.

Upgrades:
• Heavy Edge (Cost: 2)
  Adds +5 damage to this skill.
• Rapid Strike (Cost: 3)
  Adds a second hit for 70% damage.
```

**Implementation:** `Skills.cs` method to collect upgrades per base skill and format tooltip string.

**Files:** `Skills.cs`, tooltip rendering code.

---

### 3.2 Boss loot uses shop comparison modal (Take item / Sell loot)

**Goal:** Reuse shop item comparison UI for boss drops; player chooses Take (equip) or Sell.

**Changes:**
- Boss loot screen shows the dropped item in the shop comparison panel, compared to current equipped slot.
- Two buttons:
  - `Take Item` — equips the boss drop (or adds to inventory if not equippable).
  - `Sell Loot` — sells for gold and closes the modal.
- Item description and stats display normally.

**Implementation:** Reuse shop comparison modal; pass boss item as the offer. Add Sell button handler.

**Files:** Boss loot handler, shop modal code, `ItemViews.cs`.

---

### 3.3 New tiered skill system with prerequisites

**Goal:** Organize skills into tiers; restrict access via prerequisites and upgrade limits.

**Changes:**
- Skills are assigned tiers (1, 2, 3+).
- Prerequisites: unlocking a tier-N skill requires owning at least one tier-(N-1) skill (or specific named prereq).
- Upgrade limit: can only upgrade skills up to rank 1 (one upgrade per skill) at a time.
- Skill selection UI filters and sorts by tier; disabled skills show locked icon with prereq hint.

**Implementation:** Add `tier` field to skill data. Add prerequisite checking logic to skill selection flow.

**Files:** `Skills.cs`, skill selection UI.

---

### 3.4 Level-up confetti celebration before skill selection

**Goal:** Add brief visual celebration when gaining a level, before skill selection appears.

**Changes:**
- On level-up:
  - Show confetti particles (burst from center or top).
  - Optional: short screen shake (~0.1–0.2s).
  - Optional: "Level Up!" text overlay.
- Duration: ~0.5–1s, then transition to skill selection.
- Non-blocking; no player input required.

**Implementation:** Particle system or sprite burst; trigger from level-up event.

**Files:** Level-up handler, particle assets.

---

### Order

1. 3.1 Upgrade tooltips (moderate; straightforward).
2. 3.2 Boss loot modal (moderate; reuse existing UI).
3. 3.4 Level-up confetti (simple visual).
4. 3.3 Tiered skills (highest impact; affects skill selection flow).

### Notes

- No saved-data changes for 3.1–3.4.
- 3.3 may require data migration if tier/prereq fields need to be added to existing skill definitions.
