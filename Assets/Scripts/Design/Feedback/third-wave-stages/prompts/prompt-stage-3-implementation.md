# Stage 3 Implementation: Systems Depth & Polish

Implement these changes on a Unity C# turn-based roguelite. Quality-of-life and systems polish only; no saved-data changes, no new skill definitions/combat effects, and no performance targets. UI supports 16:9–21:9 portrait mobile safe areas. Preserve existing formulas, RNG/offer probabilities, deterministic seeds, and save compatibility.

Read the existing files before changing anything. Match existing `UIFactory`/`ItemViews`/partial-class patterns.

## Key Files

| Purpose | Path |
|---|---|
| Skill definitions, modifiers, offers, prereq helpers | `Assets/Scripts/RogueBoard/Skills.cs` |
| Board skill chips + tooltip | `Assets/Scripts/RogueBoard/SkillList.cs` |
| Level-up/lap/boss skill pickers, run flow | `Assets/Scripts/RogueBoard/GameController.cs` |
| Reward/boss popups, `ShowPending` priority | `Assets/Scripts/RogueBoard/EventPopups.cs` |
| Shop stock + comparison modal | `Assets/Scripts/RogueBoard/ShopPopup.cs` |
| Shared item view helpers | `Assets/Scripts/RogueBoard/ItemViews.cs` |
| Item rules / effective stats | `Assets/Scripts/RogueBoard/Equipment.cs`, `ItemLevels.cs` |
| `RunRules.TakeReward`, `SellPrice`, `Waiting` | `Assets/Scripts/RogueBoard/ChanceEvents.cs` |
| Boss gear roll, XP/level-up, offers | `Assets/Scripts/RogueBoard/RunRules.cs` |
| Turn log snapshots (level/xp) | `Assets/Scripts/RogueBoard/TurnLog.cs` |
| Pause/timeScale/cleanup | `Assets/Scripts/RogueBoard/RunMenu.cs` |
| Save/run data | `Assets/Scripts/RogueBoard/GameData.cs` |
| UI construction helpers | `Assets/Scripts/RogueBoard/UIFactory.cs` |

New files are allowed where useful (e.g. `ItemComparePopup.cs`, `SkillTreeScreen.cs`, `LevelUpCelebration.cs`). Keep the existing public entry points (`ShopPopup.ShowConfirm`, `SkillList.Fill`, `SkillList.Tooltip`, `ShowRewardPopup`, `RunRules.TakeReward`) working.

## Resolved Decisions

- **3.1:** Hide owned modifier/upgrade skills as separate skill-list chips. Base-skill tooltips append **owned modifiers only**, showing rank/current values. There is no gold/point "cost" for skill upgrades in this game; do not invent one.
- **3.2:** The shop-style comparison modal is used for **all** `run.rewardItem` rewards (boss gear and bounty rewards), with `Take Item` / `Sell Loot`. Non-equippable items safely fall back to inventory/loot.
- **3.3:** "all upgrades at least rank 1" is a **prerequisite unlock condition**, not a global rank cap. Keep existing `MaxLevel` ranks. Implement the tier/prereq/UI infrastructure only; do **not** add new skill definitions or combat effects in this stage. Existing base skills are Tier 1; modifiers are upgrade attachments, not tier nodes. Keep the current random 3-offer flows; add a separate skill-tree screen for locked/tiered display.
- **3.4:** Celebration is ~1 second, with confetti + `Level Up!` text and **no screen shake**. Play once per level-up batch (not before the initial new-run skill picker, not between consecutive pending level picks, and not on reload of an already-pending state).

---

## 3.1 Upgrade Skills Merged Into Base Skill Tooltips

### Requirements

- Treat modifier/upgrade skills as entries where `skill.modifies != null` (`Mod`, `SpellMod`, `PaladinMod` in `Skills.cs`). Do not change their data or earning logic.
- **Hide modifier chips:**
  - In `SkillList.Fill`, render only owned **base** skills (skip entries where `skill.modifies != null`).
  - Keep `run.skills` unchanged; modifiers still exist in save/run data and continue to appear in level-up/lap/boss offers via their own descriptions.
  - Compute chip count/layout from the filtered base-skill list only.
- Add reusable helpers in `Skills.cs` so 3.1 and 3.3 share the same definition of "upgrades attached to a base":
  - `ModifiersFor(string baseId)` / equivalent: modifiers whose `requires` contains `baseId` and `modifies != null`, in `Skills.All` definition order.
  - `IsModifier(SkillDef)` helper.
- **Base skill tooltip:**
  - Keep current base title, rank/modifies line, and base description.
  - If the run owns one or more modifiers for that base skill, append a divider and an `Upgrades:` section.
  - List **only owned modifiers**, in stable definition order.
  - For each owned modifier show name, rank/status, and effect using the modifier's `Describe(level, HeroPower.SkillProc(run))` at its current owned level. Do not show a fake cost; no unowned/locked modifiers in this tooltip.
  - Example format:
    ```
    Afterimage
    Rank 1 of 2
    28% to dodge, then counter for 120% damage

    Upgrades:
    • Mirror Strike — Rank 1 of 1
      Counter damage also applies to your next attack
    ```
  - If a modifier is multi-rank, show its current rank (e.g. `Rank 1 of 2`); single-rank modifiers can show `Rank 1 of 1` or just the name.
  - If `SkillList.Tooltip` is somehow called with a modifier id, keep it functional by showing that skill's own description as before.
  - Keep rich-text highlight colors from `Describe`; legacy `Text` supports this.
- **Tooltip sizing:**
  - Maintain the 760-wide panel style, tap-outside-to-close layer, and panel blocking taps.
  - Content can now be taller: auto-size panel height up to a safe maximum (~85% of safe-area height). If content still exceeds it, make the content area vertically scrollable (`ScrollRect` + `RectMask2D`) without clipping text or breaking safe areas.
  - Do not add new input dependency; no new saved state.

**Files:** `Skills.cs`, `SkillList.cs`, possibly `GameController.cs` if tooltip cleanup/layout is touched.

---

## 3.2 Boss Loot / Item Rewards Use Shop Comparison Modal

### Requirements

- **Generalize the shop comparison modal:**
  - Extract the comparison UI currently in `ShopPopup.ShowConfirm` (`You Buy` / `Actions` / `Equipped`, item icon, level/bonus, star-up comparison, soulbound warning, `PriceRow`, `Fit`) into a reusable builder (e.g. in `ItemViews.cs` or new `ItemComparePopup.cs`).
  - Keep shop purchases behaving exactly as before: title `Confirm Purchase`, `Confirm`/`Cancel`, price/old-price row, affordability check `Shop.CanBuy`, stale-offer disabled behavior, star-up `old → new` comparison, soulbound warning, shade tap closes confirm, and `Shop.Buy` + `onChanged` flow.
  - Support a variant with custom title/column labels and action buttons that have no price/purchase coupling.
- **Use it for all pending item rewards:**
  - Replace `EventPopups.ShowRewardPopup` with the shared comparison modal for any `run.rewardItem`/`run.rewardLevel` (both boss gear from `RunRules.TakeBossGear` and bounty rewards from `ChanceEvents.FightBounty`). No source-tracking field or saved-data change is needed.
  - Left column: incoming item icon via `ItemIcons.Tile` (show soulbound mark when applicable), item title, rarity, slot, item level (`run.rewardLevel` clamped as existing), and `Equipment.Effective(item, run.rewardLevel, run.slotLevels).Bonus()`.
  - Right column `Equipped`: same logic as shop modal using `Equipment.Worn(run, item.slot)`; show `Nothing Equipped` when empty, otherwise icon/title/rarity/level/bonus. Show the existing soulbound replacement warning when `Equipment.IsSoulboundSlot(run, item.slot)`.
  - Actions: `Take Item` (green, primary) and `Sell Loot` with the gold sell value (`RunRules.SellPrice(run, item)` in `ChanceEvents.cs`, which includes the existing night/lap scaling). No `Cancel`; the reward must be resolved. Do not allow shade-tap dismissal for the reward variant.
  - `Take Item`: call `RunRules.TakeReward(save, true)` (with fallback below), save, refresh HUD, close modal, call `ShowPending()`.
  - `Sell Loot`: call `RunRules.TakeReward(save, false)`, add gold, no loot entry, save, refresh HUD, close modal, call `ShowPending()`.
- **Non-equippable fallback:**
  - Update `RunRules.TakeReward` in `ChanceEvents.cs`: when equipping, if the item is usable/equippable for this run (`Equipment.CanUse(item, run.classId)`; keep the check centralized so future class restrictions can extend it), wear it and add to loot as now. If not equippable, simply `Equipment.AddLoot(run, item.id, run.rewardLevel)` without changing worn stats. All current pools are class-appropriate, so this is defensive/future-proof.
- **Flow/persistence:**
  - Preserve existing `ShowPending` priority: shop → boss reward choice → pending item reward (`rewardItem`) → lap boost → pending event → level-up skill offers → normal buttons (`EventPopups.cs`).
  - Boss gear choice still rolls once in `RunRules.TakeBossGear`, stores `run.rewardItem`/`run.rewardLevel`, clears boss pending/offers, and opens the comparison modal before the lap reward.
  - Closing to Main Menu / Continue Run while a reward is pending must reopen the same reward modal; `CloseRunScreen` must destroy the reward modal cleanly (track it in `eventPopup` or add it to the cleanup list).
  - Keep `RunRules.Waiting` blocking rolls while `rewardItem` is non-empty.

**Files:** `ShopPopup.cs`, `ItemViews.cs` (or new `ItemComparePopup.cs`), `EventPopups.cs`, `ChanceEvents.cs`, `RunRules.cs`, `GameController.cs`, `RunMenu.cs`.

---

## 3.3 Tiered Skill System With Prerequisites

### Scope

- Build the data + rules + UI infrastructure for tiers and prerequisite gates.
- Do **not** add new skill definitions, new combat hooks, or change any existing skill numbers/ranks/effects.
- Keep existing `MaxLevel` ranks and all upgrade flows unchanged: no global rank-1/rank-2 cap, no clamping existing saved levels, no migration.
- Adding fields to static `SkillDef` definitions requires no saved-data changes; existing `SkillLevel` saves store only `id`/`level`.

### Data and Rules (`Skills.cs`)

- Extend `SkillDef` with:
  - `public int tier = 1;`
  - `public string[] requiresMaxed;` (all listed prerequisite base-skill ids must meet the maxed + all-upgrades condition; supports one or multiple prereqs, e.g. two).
- Existing fields keep their exact meaning:
  - `requires`: any listed skill owned (`Level > 0`)
  - `needs`: all listed skills owned (`Level > 0`)
  - `modifies`: upgrade attachment to base skill
- Existing base skills default to Tier 1; modifiers are not tier nodes (`modifies != null`). No new skill entries are added now.
- Centralize eligibility in `Skills.cs` so `Unlearned`, `IsOfferEligible`, and the tree UI agree:
  - `CanLearn(RunData run, SkillDef skill)` / `IsPrereqSatisfied(...)` and `LockReason(RunData run, string id)` returning empty when eligible or a concise readable prerequisite hint when locked.
  - Preserve existing `requires`/`needs` checks.
  - New gated skill rule: every id in `requiresMaxed` must be a base skill at `MaxLevel` **and** every modifier attached to that base (via `ModifiersFor`) must be owned at `level >= 1`. This is the "prereq skills maxed AND all upgrades on that skill at least rank 1" condition.
  - For future `tier > 1` skills with no `requiresMaxed` entries, provide a sensible fallback: require at least one same-class skill in `tier - 1` to be maxed with all its modifiers owned at rank >= 1. Explicit `requiresMaxed` takes precedence.
  - `LockReason` examples: existing needs/requires hints by name; `"Requires {name} at max rank and all upgrades"` for each missing maxed prereq; tier fallback `"Requires a maxed Tier {N-1} skill and all upgrades"`.
  - `Unlearned` and `IsOfferEligible` must both use the same gate so stale/locked offers are pruned and refilled correctly. Also ensure `TakeBossSkill` rejects ineligible/obsolete offers via `IsOfferEligible` rather than only checking membership/class/max rank.
- Keep existing offer generation semantics and RNG untouched:
  - `RollOffers` probability/mix unchanged;
  - `RollBossOffers` new-skills-first then upgrades unchanged;
  - `RollUpgrades` lap-reward upgrades unchanged;
  - `Upgradable`, `Learn`, `MaxLevel` unchanged.

### Selection UI

- Keep the existing random 3-offer picker flows (`GameController.ShowSkillPopup`, `EventPopups.ShowBossSkillPopup`, `GameController.ShowUpgradeMenu`); do not replace them with a full picker or change offer counts.
- Sort displayed offers by `tier` ascending (stable by definition/original order) and show tier information in `SkillCaption` (e.g. tag includes `Tier {tier}` alongside `NEW`/`Rank N`/`modifies ...`). Locked skills must not be selectable offers.
- Add a separate read-only **Skill Tree** screen:
  - Accessible from the run UI without changing normal selection flow (e.g. a `Skill Tree` row in the RunMenu dropdown or a dedicated button; ensure it is paused/frozen like `StatsScreen` and cleaned up by `CloseRunScreen`).
  - Shows all skills for the current class, grouped/sorted by tier (`Tier 1`, `Tier 2`, ...); modifiers can be shown nested under their base skill or as upgrade entries.
  - Each entry shows name, tier, status (owned rank/max, available, or locked), description, and for locked entries a disabled/grayed state with a simple lock marker/icon and the prerequisite hint from `LockReason`. No new art asset is required; build a simple UI lock marker or clear `LOCKED` treatment.
  - Read-only (no skill selection/leveling from this screen); scrollable if needed, safe-area-compliant, with a Close/Back control. Data-driven so future `tier`/`requiresMaxed` entries appear automatically without UI changes.
  - Keep the owned base-skill tooltip from 3.1 working.

**Files:** `Skills.cs`, `GameController.cs`, `EventPopups.cs` (captions/cleanup), `RunMenu.cs` (pause/cleanup if adding overlay), new `SkillTreeScreen.cs` if desired, `UIFactory.cs`/`ItemViews.cs` for shared UI patterns.

---

## 3.4 Level-Up Confetti Celebration

### Requirements

- Add a ~1 second, non-input-required UI celebration on real level-ups before the level-up skill selection popup:
  - Procedural confetti (no new art assets required): burst/explode from center or top, pieces fly down the screen with drift/rotation, then fade.
  - Show a `Level Up!` text overlay.
  - No screen shake.
  - Use unscaled/real-time timing (~1s) so game speed setting does not make it too fast; if the game is paused/frozen, hold/respect pause rather than continuing behind pause. Block roll/auto-roll and do not create the skill popup until the celebration ends.
- **Trigger rules:**
  - Skip the initial new-run skill picker (`RunRules.StartRun` sets `levelsPending = 1` and rolls offers immediately) — no confetti there.
  - Skip when a pending level-up picker is reopened after Continue Run/reload with no new level gain.
  - Only trigger when a level gain actually happened during live play and pending level-up skill offers exist to open (if all skills are mastered and no picker opens, do nothing).
  - Play **once per level-up batch**, before the first level-up skill selection popup that opens. If `GainXp` grants multiple levels or the player has multiple consecutive pending level picks (`ChooseSkill` → `ShowPending` → next `ShowSkillPopup`), do not replay confetti between consecutive picks after the first celebration.
  - Boss rewards/lap boost can resolve before the level-up picker; queue the pending celebration flag and play it when `ShowSkillPopup` is actually about to open, after earlier pending popups are resolved.
  - Use an ephemeral/UI-only flag; do not add saved-data fields. Detect level gain from the turn log frame (e.g. `TurnLog.level` first vs last) or an equivalent UI flag before `ShowPending`. Clear the flag once consumed or when no level-up picker opens.
- **Lifecycle/cleanup:**
  - Ensure `ShowPending` keeps the roll button hidden during celebration and while the picker is open.
  - Main Menu / `CloseRunScreen` during a celebration must stop coroutines, destroy the celebration overlay, and clear the pending celebration flag; Continue Run then reopens the pending picker without celebration.
  - Existing level log lines (`Level N! All stats up.`) and stat/XP behavior remain unchanged.

**Files:** `GameController.cs` (coroutine/trigger/cleanup), `RunMenu.cs` (`Paused`/`CloseRunScreen`/timeScale if needed), new `LevelUpCelebration.cs` if desired, `UIFactory.cs`/`UIFactory.Box` for procedural pieces.

---

## Order

1. **3.1** Upgrade tooltips + remove modifier chips (straightforward).
2. **3.2** Generalize comparison modal; route all item rewards through it (moderate refactor, verify shop flow unchanged).
3. **3.4** Level-up celebration (UI/coroutine, no save changes).
4. **3.3** Tier/prereq infrastructure + skill tree screen (highest impact, touches offer eligibility; verify existing offer flows remain identical).

## Verification Checklist

- **3.1:** Board shows only base-skill chips; modifiers remain in run data and can still be offered/learned. Base tooltip lists only owned modifiers with rank/current effect text, no cost field. Long tooltip fits or scrolls without clipping; tap outside closes; safe areas respected.
- **3.2:** Both boss gear and bounty rewards open the comparison modal with incoming vs equipped stats, soulbound warning where applicable, and `Take Item` / `Sell Loot`. Take equips + adds loot (or only adds loot if not equippable); Sell adds `RunRules.SellPrice` gold and no loot. No double resolution; Save/Refresh/`ShowPending` order preserved. Existing shop confirm flow (buy/star-up/stale/affordable/soulbound) is unchanged. Reload/Continue reopens the same pending reward modal.
- **3.3:** Existing `RollOffers`/`RollBossOffers`/`RollUpgrades` outputs and deterministic behavior unchanged for current skills; existing prerequisites/needs still work; all current base skills are Tier 1 and modifiers are not tier nodes; no new skills added; no rank caps/migration. Offer captions sorted by tier and show tier. Skill Tree shows all current class skills with owned/available/locked status and prerequisite hints; locked entries disabled; scroll/pause/close/cleanup work. Prereq helper correctly checks base max level + all attached modifiers rank >= 1 for a future gated skill (verify with reasoning or a temporary non-committed test).
- **3.4:** New-run first picker has no celebration; battle level-up plays ~1s confetti + `Level Up!` text then opens the picker; multi-level batch celebrates once, consecutive picks do not replay; boss-XP level-up waits until after boss reward/boost and plays before the picker; reload/Continue pending picker has no celebration; Main Menu/pause during celebration cleans up cleanly; no saved-data changes.
- **General:** Unity project compiles with no new errors/warnings; 16:9–21:9 safe areas and large touch targets preserved; no unintended changes to shop prices, item stats, skill numbers, RNG, or save schema.
