# Third Wave — Stage 5: Perk System & Milestone Unlocks

Approved 2026-12-29; plan only. Adds a persistent perk system with auto-automation perks and lap-based milestone unlocks.

---

### 5.1 Auto-roll perk

**Goal:** Automatically roll for new skills on level-up.

**Behavior:**
- When active, skill selection rolls automatically without player input.
- Player still chooses which skill to take from the rolled options.
- Toggle on/off in perk settings or before each roll.

**Implementation:** Add flag to level-up flow; auto-trigger roll when perk is enabled.

**Files:** Perk system data, level-up handler.

---

### 5.2 Auto-skill-select perk

**Goal:** Automatically select the best skill from rolled options.

**Behavior:**
- When active, after rolling skills (manually or via auto-roll), the system picks the highest-value option.
- Selection criteria:
  - Base skill strength (damage/utility rating).
  - Synergy with existing skills.
  - Tier and upgrade potential.
- Player can disable to manually choose.

**Implementation:** Add scoring function to evaluate offered skills; auto-select highest score.

**Files:** Perk system data, skill selection logic.

---

### 5.3 Auto-shop perk

**Goal:** Automatically purchase recommended items from the shop.

**Behavior:**
- When active, evaluates each shop offer and buys items meeting criteria:
  - Positive value (stat boost or utility outweighs cost).
  - Fits within a gold budget (e.g., spends up to X% of current gold).
- Player can review purchased items post-shop or disable perk.

**Implementation:** Add evaluation function for shop items; auto-purchase loop when perk is enabled.

**Files:** Perk system data, shop logic.

---

### 5.4 Auto-events perk

**Goal:** Automatically make decisions during random events.

**Behavior:**
- When active, selects the safest/most beneficial option in event dialogs.
- Decision criteria:
  - Prefer options with guaranteed rewards or no risk.
  - Avoid combat or high-risk choices unless they offer exceptional value.
- Player can disable to handle events manually.

**Implementation:** Add decision heuristic to event system; auto-select when perk is enabled.

**Files:** Perk system data, event system.

---

### 5.5 Milestone unlocks

**Goal:** Unlock perks progressively based on lap completion.

**Proposed unlock schedule:**
- Lap 3: Auto-roll.
- Lap 7: Auto-skill-select.
- Lap 12: Auto-shop.
- Lap 18: Auto-events.

**UI:** Show unlocked/perk status in a dedicated perk panel or menu. Locked perks display their lap requirement.

**Files:** Perk system data, lap completion handler, perk UI.

---

### Implementation notes

**Data structure:** Each perk has an ID, name, description, unlock lap, enabled/disabled state, and handler.

**Persistence:** Perk unlock state persists across runs; enabled/disabled state may persist or reset per run (decide based on design intent).

**Files:** `PerkSystem.cs`, perk data definitions, UI.

---

### Order

1. Perk system infrastructure (data, persistence, UI).
2. 5.1 Auto-roll (simplest perk).
3. 5.2 Auto-skill-select (requires skill scoring).
4. 5.3 Auto-shop (requires item evaluation).
5. 5.4 Auto-events (requires event decision logic).
6. 5.5 Milestone unlocks (ties perks to lap progress).

### Notes

- Requires saved-data changes (perk unlock state).
- Auto-perks should always be opt-in and easily toggleable.
- Test each auto-perk's decision quality to avoid frustrating or suboptimal choices.
