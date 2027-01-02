# Stage 1 Implementation: Core UI/UX & Combat Clarity

Implement these changes on a Unity C# turn-based roguelite. Quality-of-life only; no performance targets; no saved-data changes. UI supports 16:9–21:9.

## Key Files

| Purpose | Path |
|---|---|
| Enemy rendering/positioning | `Assets/Scripts/RogueBoard/BattleStage.cs` |
| Existing health bar component | `Assets/Scripts/RogueBoard/HealthBar.cs` |
| Combat logic + inline effect fields | `Assets/Scripts/RogueBoard/Combat.cs` |
| Skill IDs, class names | `Assets/Scripts/RogueBoard/Skills.cs` |
| Combat log UI | `Assets/Scripts/UI/GameUI.cs` |
| Scene setup (creates CombatLog panel) | `Assets/Scripts/Editor/SetupBoardGameScene.cs` |
| Equipment screen | `Assets/Scripts/RogueBoard/EquipmentScreen.cs` |
| Loadout view | `Assets/Scripts/RogueBoard/LoadoutView.cs` |
| Item detail popups | `Assets/Scripts/RogueBoard/StatsScreen.cs` |
| Reward popups | `Assets/Scripts/RogueBoard/EventPopups.cs` |
| Shop UI | `Assets/Scripts/RogueBoard/ShopPopup.cs` |
| Item display helpers | `Assets/Scripts/RogueBoard/ItemViews.cs` |
| Main menu | `Assets/Scripts/Menu/MainMenuManager.cs` |

**New files:** `Assets/Scripts/RogueBoard/EffectsRegistry.cs`, `Assets/Scripts/UI/BuffsPanel.cs`.

Read existing files before changing anything.

---

## 1.1 Enemy Health Bars

Every enemy gets a horizontal bar during combat.

- **Normal:** ~60–80 px wide, 4–6 px tall. Red fill, thin dark stroke, ~85–90% opacity.
- **Anchor:** Enemy's ground position in the combat line (read from `BattleStage.cs`). Bar sits under the sprite.
- **On damage:** Flicker yellow briefly as health lowers.
- **Fade-in:** ~0.15s on enter; shrink/dissolve on death.
- **Stacking:** If enemies share a position, stack bars vertically with small gap.
- **Boss bar:** Anchored to **top-right of the combat/landscape area**, ~50% screen width. Same color, dramatic size.

Use/extend `HealthBar.cs`. Create bars in `BattleStage.cs`.

---

## 1.2 Buffs/Debuffs Panel (Player) + Enemy Debuff Icons

### Player Panel (top-left)

Persistent panel showing active player buffs/debuffs.

- ~180–240 px wide, auto-height (max ~6–8 slots).
- Per tile (~36–48 px tall): icon placeholder (32×32), short name, stack/turns as plain number.
- **Buffs:** white box outline. **Debuffs:** dark red box outline. Visually separated.
- Refresh each turn resolution; ~0.15s fade on add/remove.
- All icon assets still need creation.

### Enemy Debuff Icons

Under each enemy's health bar:

- **Max 3 icons.** Sized to fit 3 with small gaps. No stack numbers.

### EffectsRegistry (`EffectsRegistry.cs`)

Central registry for all non-permanent combat effects.

- Extract from inline fields in `Combat.cs`: poison, bleed, burn, freeze, blind, silence, arcane stacks, etc.
- **Scope:** Effects not permanently active. Include even if they last the rest of combat once gained.
- Each entry: effect ID → display name, icon, type (buff/debuff), stack limits.
- Check `Skills.cs` for existing skill IDs (Poison, Opportunity, Smoke, FrostNova, etc.); reuse or create clean parallel IDs.

Create `BuffsPanel.cs` to read from `EffectsRegistry` and current combat state.

---

## 1.3 Combat Pause + Scrollable Combat Log

### Pause Button (top-right, ~48×48 px)

- Toggle pause/resume.
- **Paused:** All combat and animations freeze mid-frame (including mid-attack, mid-auto-roll). Dimmed overlay (~30% opacity). UI interactive. Show `Resume` + optional `Main Menu` buttons.
- **Resumed:** Continues from paused state; no turns lost.

Add a pause flag to `Combat.cs` or `BattleStage.cs` gating all state changes and animation updates.

### Scrollable Combat Log

Current log: `GameUI.cs` holds `combatLogText` (Text component) and `combatLogLines` list.

- Wrap in `ScrollRect` (~200–300 px tall, vertical scrollbar).
- Auto-scroll to bottom by default.
- Pause auto-scroll when user scrolls up; resume when scrolled back to bottom.
- Show "New entries" prompt when paused and new messages arrive.
- Keep last ~200–300 entries. Formatting: damage red/green, gold yellow, system white.
- **Reset per battle.**

Update `SetupBoardGameScene.cs` or scene to create ScrollRect wrapper. Modify `GameUI.cs` for scroll behavior.

---

## 1.4 Remove "Smithing Lv.X" from Mid-Run UI

Hide the label only; keep the underlying stat multiplier.

Update:
- `EquipmentScreen.cs` line 206
- `LoadoutView.cs` lines 75, 78 (hide in RunStats/MetaStats too)
- `StatsScreen.cs` line 94
- `EventPopups.cs` line 182
- Audit `ShopPopup.cs`, `ItemViews.cs` for others

Retain label in post-run review and dedicated smithing screens.

---

## 1.5 Main Menu "Continue" Shows Current Class

Append class name: `Continue Run — Duelist`.

- Read `run.classId` via `Skills.ClassDisplayName()`.
- Wrap/truncate on narrow screens.
- Button already only appears with active run.

File: `MainMenuManager.cs`.

---

## Order

1. 1.4 (trivial)
2. 1.5 (trivial)
3. 1.3 (moderate)
4. 1.1 (visual)
5. 1.2 (most involved)
