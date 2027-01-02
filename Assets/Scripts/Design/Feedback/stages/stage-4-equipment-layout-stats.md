# Stage 4 — Run Stats as Equipment-Layout Screen

Approved 2026-12-28; all rules below are final. Plan only; no code/assets. Detailed plan:
`../feedback-plan-detailed.md`. Run stats, main-menu STATS, and Equipment worn slots share one
layout; equipped-item views stay read-only and uncluttered.

**Aspect set (A):** 16:9 (720×1280 / 1080×1920), 18:9, 19.5:9, 20:9, 21:9, incl notches/rounded
corners.

### 4.1 Reusable loadout frame

Extract the worn-gear portion of `EquipmentScreen` into a shared helper (e.g. `LoadoutView.cs` or
public methods on `ItemViews`):

```csharp
public class LoadoutEntry {
    public ItemDef item;       // starred item; null for empty slot
    public bool soulbound;
    public int itemLevel = 1;  // run item level; unused (level 1) in main menu
    public int smithLevel = 1; // slot smithing level
    public bool canUpgrade;    // main Equipment tab green arrow only
}
public static void BuildWorn(RectTransform parent, LoadoutEntry[] worn,
    Action<Slot> onSlotTap, LoadoutMode mode, bool showUpgradeArrows)
```

- Preserve current `WornSize`, `WornX`, `FirstRow`, `RowStep`, `Places`, hero figure/slot
  positions, and Stage 2 tile rules (Staff for Intellect Main Hand, fallback icon without duplicate
  badge). Draw hero, six slots (rarity/icon/soulbound/affinity/stars), and total
  `Smithing Level: {sum smithLevel}`.
- Tile labels by mode:
  - **Equipment tab (menu):** single `Smithing Lv.N` label (never plain `Lv.N`); green upgrade
    arrows only from `canUpgrade` (`Smithing.CanUpgrade`). No item-level tag/bonus. Existing
    interactive `ShowSlot` upgrade/take-off flows stay unchanged.
  - **Run stats:** item `Lv.N`; if `smithLevel > 1`, add only simple `Smithing Lv.N` as a second
    compact label. No smithing bonus %, upgrade costs, arrows, or other smithing details.
  - **Main-menu stats preview:** simple `Smithing Lv.N` only; no item `Lv.N`, arrows, or extra
    smithing details. Read-only view, not an editing view.
- Smithing slot level appears only in currently-equipped-item views (Equipment/Run stats worn
  slots and equipped-item detail popups), never on shop cards, reward cards, stash tiles, or other
  item views.
- Entry sources:
  - Equipment tab: existing `Collect` (main-menu gear), `itemLevel=1`,
    `smithLevel=Smithing.Level(meta.slotLevels, i)`, `canUpgrade=Smithing.CanUpgrade(meta, i)`.
  - Run stats: `RunData` only — `item=Equipment.Find(run.gear[i])` (with stars),
    `itemLevel=Equipment.WornLevel(run, (Slot)i)` (fallback 1/clamped),
    `smithLevel=Smithing.Level(run.slotLevels, i)` (frozen run levels),
    `soulbound=Equipment.IsSoulboundSlot(run, (Slot)i)`, `canUpgrade=false`. Never read meta
    loadout; shop/reward/carried soulbound must show run's actual worn gear/levels.
  - Main-menu stats: `MetaData` only via same `Collect` rules (carried soulbound overrides owned
    loadout slot; class usability; owned stars), `itemLevel=1`,
    `smithLevel=Smithing.Level(meta.slotLevels, i)`, `canUpgrade=false`. Never read `RunData`.

### 4.2 Shared stats screen (`StatsScreen.cs`)

```csharp
public static RectTransform ShowRun(RectTransform overlay, RunData run, Action onClose);
public static RectTransform ShowMeta(RectTransform parent, MetaData meta, Action onClose);
```

- **Both modes:** full-screen opaque layer (`new Color(0.09f, 0.07f, 0.15f, 1f)` or matching
  game background) above everything in the passed parent, with full-screen tap blocker. Destroy
  layer and call `onClose` on `Close`. Header `Hero Stats` (Title Case) top; `Close` top-right
  (large touch target); no Essence/Stones labels, bottom tabs, stash grid, sort, or `Obtain Gear`.
  Hero + six worn slots via `LoadoutView.BuildWorn`; `Stats` heading at former STASH/bar area; below
  it a vertical scroll view (drag/inertia, dark translucent background, slim scrollbar) roughly
  y=-760 to 40–60 px bottom margin filled by `StatSheet` rows (4.3).
- **Run (`ShowRun`):** mount on topmost run `overlay`, above HUD/hamburger/board/controls. Run tile
  rules and total from `run.slotLevels`.
  - Slot tap opens read-only detail popup: icon, name/rarity/stars, soulbound/affinity marks;
    simple `Lv.N` and, when >1, simple `Smithing Lv.N`; stats from
    `Equipment.Worn(run, slot)?.Bonus("\n")` (item level + stars + smithing, tenths); `Close` or
    shade tap. Empty slot shows `Nothing Equipped`. No upgrade/take-off/equip/breakdown controls or
    smithing bonus/cost detail.
- **Main-menu (`ShowMeta`):** mount as last child of the `parent` passed to `EquipmentScreen.Build`
  (main-menu `menu` root), covering Equipment UI/tabs and blocking all underlying input. Meta tile
  rules (simple `Smithing Lv.N`); total from `meta.slotLevels`; no item-level tag/bonus or arrows.
  - Stats rows from `RunRules.NewHero(meta, 1)` (base hero + permanent upgrades + equipped
    loadout/smithing at item level 1), matching old Equipment-tab STATS preview.
  - Slot tap uses same read-only popup with `MetaData`: simple `Smithing Lv.N`; stats from
    `Equipment.Effective(item, 1, meta.slotLevels)?.Bonus("\n")` (stars + smithing only; no item
    level/bonus). Empty slot `Nothing Equipped`; `Close` only; no smithing bonus/cost or
    upgrade/take-off/equip/breakdown controls.
  - Close destroys only overlay and returns to Equipment tab with previous state/stash scroll; no
    save/state mutation. Reopening after gear/smithing changes shows current values.
- `EquipmentScreen.Build`: replace STATS button's `StatSheet.Show(parent, RunRules.NewHero(meta, 1),
  null)` with `StatsScreen.ShowMeta(parent, meta, null)`.
- `GameController.ShowRunStats`: replace `StatSheet.Show(overlay, save.run, ...)` with
  `StatsScreen.ShowRun(overlay, save.run, ...)`; keep `statsPopup`, `ApplySettings` pause/resume
  (`Time.timeScale=0`), Paused/TickAutoRoll pause, `CloseTooltip`, and auto-roll wait behavior.

### 4.3 Shared stat list (`StatSheet.cs`)

- Refactor `StatSheet` to expose reusable row/scroll building only (e.g. `Fill(RectTransform list,
  RunData run, ref float y)` and `BuildScroll(RectTransform parent, RunData run)`). Both stats
  screens use it; remove old plain `StatSheet.Show` overlay so no separate layout remains.
  `StatSheet` owns no screen chrome.
- Keep character stats only (locked default 11): `Primary`, `Offense`, `Defense`, `Healing`; no
  `SKILL CHANCES`, `SKILL BONUSES`, skill descriptions, or skill metadata. `Skills.cs` unchanged.
- Keep Stage 1 terminology/capped-yellow rules: `Bonus Skill Trigger Chance`, values clamped and
  yellow at cap, current percentage format, Title Case section/row labels (`Hero Stats`, etc.).
- Values read from passed `RunData` (`HeroPower`/`Equipment.Total`/`run.hero`) so run item levels,
  smithing, skills, and future Stage 7 boosts appear automatically; no extra run-bonus section.

### 4.4 Verification (mobile-first)

- Run `STATS`: full-screen layout shows hero + all six `run.gear` items (incl. shop purchase,
  reward, carried soulbound), correct icons/staff rule, stars, marks, `Lv.N`, simple `Smithing Lv.N`
  only when smithing > 1, total `Smithing Level`; no extra smithing bonus/cost.
- Run slot popup read-only, correct `Equipment.Worn` stats (tenths, item level + stars + smithing),
  `Close`/shade dismissal, empty `Nothing Equipped`; no upgrade/take-off/equip/breakdown actions.
- Main Equipment `STATS`: same combined layout from `MetaData`; current worn gear incl. carried
  soulbound/stars/marks, only simple `Smithing Lv.N`, no item `Lv.N`/item-level bonus, total
  `Smithing Level`, stats match `RunRules.NewHero(meta, 1)`/old preview. Read-only popup uses
  stars+smithing `Equipment.Effective(..., 1, ...)` and plain `Smithing Lv.N`; no upgrade/take-off/
  equip/breakdown or smithing bonus/cost; empty `Nothing Equipped`; Close returns to unchanged
  Equipment tab/stash scroll; reopen reflects changes.
- Both modes: character sections only, values match shared `StatSheet`/live `HeroPower`, capped
  yellow, Title Case, scroll reaches bottom; fit across A incl notches/rounded corners; opaque layer
  blocks HUD/hamburger/board/controls/tabs/stash.
- Run stats pauses animation/time scale; Close resumes original speed; auto-roll stays paused and
  resumes wait. Main Equipment flows unchanged; menu never shows item levels or item-level bonuses,
  only `Smithing Lv.N`/`Smithing Level`.
- Test mid-run shop purchase, upgraded slot, soulbound item, high item level, Spellweaver/Paladin
  skills (night secondary boosts later).
