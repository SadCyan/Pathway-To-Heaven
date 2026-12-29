# Implementation Prompt: Stage 1 — Core UI/UX & Combat Clarity

You are implementing Stage 1 of a third-wave quality-of-life pass on a Unity-based roguelite turn-based combat game. This document is self-contained: it includes the full spec, file locations, and architecture notes. Follow it exactly.

---

## Project Context

- **Game:** Single-player roguelite with turn-based combat, multiple character classes, equipment/gear slots, and status effects (poison, bleed, burn, freeze, blind, silence, arcane stacks).
- **Tech:** Unity C#. Combat occurs in a "landscape area" where enemies are positioned in a line.
- **Goal:** Quality-of-life changes that make the game *feel* better. No performance targets. No saved-data changes.

---

## File Map (Key Files You'll Touch)

| Purpose | File Path |
|---|---|
| Enemy rendering/positioning | `Assets/Scripts/RogueBoard/BattleStage.cs` |
| Existing health bar component | `Assets/Scripts/RogueBoard/HealthBar.cs` |
| Combat logic + inline effect fields | `Assets/Scripts/RogueBoard/Combat.cs` |
| Skill IDs and class display names | `Assets/Scripts/RogueBoard/Skills.cs` |
| Combat log UI controller | `Assets/Scripts/UI/GameUI.cs` |
| Scene setup (creates CombatLog panel) | `Assets/Scripts/Editor/SetupBoardGameScene.cs` |
| Equipment/gear screen | `Assets/Scripts/RogueBoard/EquipmentScreen.cs` |
| Loadout view (hero + worn gear) | `Assets/Scripts/RogueBoard/LoadoutView.cs` |
| Item detail popups | `Assets/Scripts/RogueBoard/StatsScreen.cs` |
| Reward popups | `Assets/Scripts/RogueBoard/EventPopups.cs` |
| Shop UI | `Assets/Scripts/RogueBoard/ShopPopup.cs` |
| Item display helpers | `Assets/Scripts/RogueBoard/ItemViews.cs` |
| Main menu | `Assets/Scripts/UI/MainMenu.cs` |
| Stage spec (reference) | `Assets/Scripts/Design/third-wave-stages/stage-1-core-ui-ux-combat-clarity.md` |

**New files you will create:**
- `Assets/Scripts/RogueBoard/EffectsRegistry.cs`
- `Assets/Scripts/UI/BuffsPanel.cs`

---

## Implementation Spec

### 1.1 Enemy Health Bars

**Requirement:** Every enemy gets a small horizontal health bar during combat.

**Details:**
- Normal enemy: ~60–80 px wide, 4–6 px tall. Red fill, thin dark stroke, ~85–90% opacity.
- **Anchor point:** Enemy's position in the combat line. Read the enemy's ground position from `BattleStage.cs` rendering logic. Bar sits under the sprite, not following it.
- **On damage taken:** Bar flickers yellow briefly as health lowers.
- **Fade-in:** ~0.15s when enemy enters combat.
- **On death:** Bar shrinks/dissolves.
- **Stacking:** If multiple enemies share a lane/position, stack bars vertically with a small gap.
- **Boss health bar:** Dramatic treatment — anchors to **top-right of the combat/landscape area**, takes up ~50% of the screen width. Same red color scheme but much larger presence.
- Combat-only; no new game state.

**Implementation notes:**
- Use/extend `HealthBar.cs` for the bar visuals (it already renders rounded bars with optional shield overlay).
- Create bars in `BattleStage.cs` alongside enemy sprite setup.
- Confirm the scene layout: combat happens in the "landscape area" — place boss bar relative to that area's top-right.

---

### 1.2 Buffs/Debuffs Panel (Player) + Enemy Debuff Icons

#### Player Panel

**Requirement:** Persistent top-left panel showing all active player buffs and debuffs.

**Details:**
- **Position:** Top-left corner. Avoid HUD overlap.
- **Size:** ~180–240 px wide, auto-height (max ~6–8 slots, then scroll later).
- **Per-effect tile (~36–48 px tall):**
  - Icon placeholder (32×32; all icons still need to be created).
  - Short effect name.
  - Stack count or turns remaining shown as a **plain number** (e.g., `3` or `×3`).
  - **Buffs:** White box outline.
  - **Debuffs:** Dark red box outline.
  - Buffs and debuffs are visually separated (not mixed).
- Refresh every turn resolution.
- Animate new/remove with ~0.15s fade.

#### Enemy Debuff Icons

**Requirement:** Small debuff icons under each enemy's health bar.

**Details:**
- **Max 3 icons visible** per enemy.
- Sized so 3 fit under their health bar with a small gap between each.
- No stack numbers on enemy icons for now.

#### EffectsRegistry

**Requirement:** Centralized registry for all non-permanent combat effects.

**Details:**
- New file: `EffectsRegistry.cs`.
- Extract from inline fields in `Combat.cs`: poison, bleed, burn, freeze, blind, silence, arcane stacks, and any other non-permanent effects.
- **Scope:** Only effects that are *not permanently active*. Even if an effect lasts the rest of combat once gained, include it if it's not always on.
- Each entry maps: effect ID → display name, icon reference, color/type (buff/debuff), stack limits.
- This becomes the single source of truth for effect display data.

**Implementation notes:**
- Read `Combat.cs` carefully to identify all effect fields.
- Read `Skills.cs` to see existing skill IDs (Poison, Opportunity/bleed, Smoke/blind, FrostNova/freeze, etc.). Use those IDs or create clean parallel effect IDs.
- Create `BuffsPanel.cs` as a new UI script that reads from `EffectsRegistry` and the current combat state to display player effects.

---

### 1.3 Combat Pause + Scrollable Combat Log

#### Pause Button

**Requirement:** Pause button (top-right, ~48×48 px) that freezes combat mid-action.

**Details:**
- **Toggle behavior:** Click to pause, click again (or use Resume button) to resume.
- **Paused state:**
  - All combat and animations freeze **mid-frame** (including mid-attack, mid-auto-roll).
  - Dimmed overlay (~30% opacity) over the combat area.
  - UI remains interactive.
  - Show `Resume` button + optional `Main Menu` button.
- **Resumed state:** Continues from paused state, no turns lost.
- Pausing stops in-progress auto-roll; resuming restores it.

#### Scrollable Combat Log

**Requirement:** Wrap the existing non-scrollable combat log in a scrollable container.

**Details:**
- Current implementation: `GameUI.cs` holds `combatLogText` (Text component) and `combatLogLines` list. Scene created by `SetupBoardGameScene.cs`.
- Wrap the log in a Unity `ScrollRect` (~200–300 px tall, vertical scrollbar).
- **Auto-scroll:** Default is auto-scroll to bottom.
- **Pause auto-scroll:** When user scrolls up, pause auto-scroll. Resume auto-scroll when user scrolls back to the bottom.
- **"New entries" prompt:** Show a visual indicator (e.g., small button/badge) when auto-scroll is paused and new messages arrive.
- Keep last ~200–300 entries.
- Standard formatting: damage in red/green, gold in yellow, system messages in white.
- **Resets per battle** (clear log when a new combat starts).

**Implementation notes:**
- Add a pause flag to `Combat.cs` (or `BattleStage.cs`) that gates all combat state changes and animation updates.
- Modify `GameUI.cs` to support scroll-based auto-scroll behavior.
- Update `SetupBoardGameScene.cs` to create the ScrollRect wrapper, or do this via scene editing.

---

### 1.4 Remove "Smithing Lv.X" from Mid-Run UI

**Requirement:** Hide the label `"Smithing Lv.X"` from all mid-run views. Keep the underlying stat multiplier.

**Files and locations to update:**
- `EquipmentScreen.cs` — line 206
- `LoadoutView.cs` — lines 75, 78 (RunStats/MetaStats modes: also hide)
- `StatsScreen.cs` — line 94
- `EventPopups.cs` — line 182
- Audit `ShopPopup.cs` and `ItemViews.cs` for any additional occurrences.

**Retain the label in:**
- Post-run review screens.
- Dedicated smithing screens.
- Any meta-stats or progression screens not viewed during active combat/run flow.

**Implementation notes:**
- Do not remove the smithing level data or its stat effects — only strip the text label from mid-run displays.
- Be precise: only remove the visible label, not the underlying field.

---

### 1.5 Main Menu "Continue" Shows Current Class

**Requirement:** Append the current class name to the Continue button.

**Details:**
- Format: `Continue Run — Duelist` (example class).
- Read from `run.classId` via `Skills.ClassDisplayName()`.
- Wrap or truncate on narrow screens.
- The Continue button already only appears when there is an active run; no extra guard needed.

**File:** `MainMenu.cs`.

---

## Implementation Order

Implement in this order:

1. **1.4** — Smithing label removal (trivial cleanup)
2. **1.5** — Continue button text (simple change)
3. **1.3** — Pause + scrollable log (moderate effort, immediate impact)
4. **1.1** — Enemy health bars (visual-only)
5. **1.2** — Buffs panel + EffectsRegistry (most involved)

---

## Constraints

- **No saved-data changes.**
- All UI respects safe areas for 16:9–21:9 aspect ratios.
- Read existing files before making changes — confirm architecture and naming conventions.
- Prefer minimal invasive changes; reuse existing components where possible.
- When in doubt about a design detail, follow this document.

---

End of prompt.
