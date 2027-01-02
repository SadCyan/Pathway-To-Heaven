# Third Wave — Stage 1: Core UI/UX & Combat Clarity

Approved 2026-12-29; plan only. Foundational QoL changes benefiting all future content. Aspect set: 16:9–21:9.

---

### 1.1 Enemy health bars

Small horizontal bars rendered under each enemy's ground position (not following sprite). No numbers/percentages.

- Normal: ~60–80 px wide, 4–6 px tall. Boss: ~100–140 px wide.
- Color: red fill, thin dark stroke. Opacity ~85–90%.
- Fade-in on enter (~0.15s); shrink/dissolve on death.
- Stack vertically with small gap if enemies share a lane.
- Combat-only; no new game state.

**Files:** `BattleRenderer.cs` (or equivalent).

---

### 1.2 Buffs/debuffs panel with stack counts

Persistent panel showing all active effects.

- Position: top-left or top-right corner, avoiding HUD overlap. ~180–240 px wide, auto-height (max ~6–8 slots, then scroll).
- Per-effect tile (~36–48 px tall): icon (32×32), short name, prominent stack count (`×3`), color tint (buffs green/blue, debuffs red/purple).
- Optional: remaining turns, max-stack indicator (`×2/5`).
- Refresh every turn resolution; animate new/remove (~0.15s fade).

**Implementation:** New `BuffsPanel.cs`. New `EffectsRegistry.cs` mapping effect IDs → display name, icon, color, stack limits.

**Files:** `BuffsPanel.cs`, `EffectsRegistry.cs` (if needed), icon assets.

---

### 1.3 Combat pause + scrollable combat log

**Pause button:** Top-right, ~48×48 px. Toggles pause state.

- Paused: combat/animations halt; dimmed overlay (~30% opacity) with `Resume` + optional `Main Menu`; UI remains interactive.
- Resumed: continues from paused state, no turns lost.
- Pausing stops in-progress auto-roll; resuming restores it.

**Scrollable log:** Wrap existing combat log in `ScrollRect`.

- Height ~200–300 px, vertical scrollbar.
- Auto-scroll to bottom by default; pause auto-scroll when user scrolls up; resume when scrolled back down.
- Keep last ~200–300 entries. Standard formatting (damage red/green, gold yellow, system white).

**Files:** `CombatController.cs` (pause flag), log UI wrapper.

---

### 1.4 Remove "Smithing Lv.X" from mid-run UI

Remove from equipment stats screen and shop item offers mid-run. Retain in post-run review and smithing-specific screens.

**Files:** `ItemViews.cs`, `ShopPopup.cs`, `EquipmentPanel.cs` — audit and remove mid-run occurrences.

---

### 1.5 Main menu "Continue" shows current class

Append class display name to continue button: `Continue Run — Duelist`. Read from `run.classId` via `Skills.ClassDisplayName()`. Wrap/truncate on narrow screens.

**Files:** `MainMenu.cs`.

---

### Order

1. 1.4 Smithing removal (trivial cleanup)
2. 1.5 Continue button (simple text change)
3. 1.3 Pause + scrollable log (moderate effort, immediate impact)
4. 1.1 Enemy health bars (visual-only)
5. 1.2 Buffs panel (most involved; requires effect registry)

### Notes

- No saved-data changes. All UI respects safe areas.
- Performance test health bars + buff panel on target mobile hardware.
