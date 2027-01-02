# Stage 2 — Icons, Shop Layout, Confirmation Dialog, and Potion Percentage

Approved 2026-12-28; final plan only (no code/image assets). Uses Stage 1.5
`Equipment.Effective`/`Worn`, `Offer.itemLevel`, and in-run `Lv.N` display rules. Aspect set:
16:9 (720×1280 / 1080×1920), 18:9, 19.5:9, 20:9, 21:9, including notches/rounded corners.

### 2.1 Icon assets and helpers (`ItemIcons.cs`)

Create scratch-made 128×128 transparent RGBA PNGs in the existing `Resources/Icons` pixel-art/UI
style, readable at 60–80 px:

- `Gold.png` — gold coin; `Staff.png` — staff for Intellect Main Hand; `Potion.png` — shop potion
  icon. No `Shield.png`; Stage 3 uses existing `OffHand.png`.

Add helpers:

```csharp
public static string SlotIconPath(ItemDef item)
// Icons/Staff when slot == MainHand && affinity == Intellect; else "Icons/" + item.slot
public static Image SlotIcon(Transform parent, Vector2 anchor, Vector2 pos, float size, ItemDef item)
public static Image Coin(Transform parent, Vector2 anchor, Vector2 pos, float size)
public static Image Potion(Transform parent, Vector2 anchor, Vector2 pos, float size)
```

- `SlotIconPath` is the single mapping point (future weapon icons need no call-site edits);
  `ItemIcons.Tile` fallback also uses it.
- Tile badge: fallback slot/type icon (no `Items/<id>.png`) shows one large icon, no corner badge.
  Item-specific art keeps the small top-right slot/type badge via `SlotIconPath` for sorting.
- Missing icons fall back to visible placeholders: neutral rounded tile with slot initial; plain
  gold circle; simple bottle. Never render invisible icons.
- Shop cards, worn slots, stash tiles, reward tiles, and confirm tiles all use `SlotIconPath`, so
  Intellect Main Hand never shows the sword anywhere.

### 2.2 Shop layout (`ShopPopup.cs`)

Keep the 940×1400 panel and existing vertical rhythm (header, three 860×220 offer cards, training,
potion/leave); replace text-only buttons with composed cards.

**Header**
- `Shop` title. Top-right dark rounded currency infobox: coin icon + `run.gold`, no `Gold:`.
  `shopNote` below header in sentence case.

**Offer cards**
- Rarity background via `ItemViews.RarityColor`. Left ~140 px icon tile on dark translucent rounded
  backing: item-specific art else `SlotIcon(item)` (Staff for Intellect Main Hand); stars and
  affinity/soulbound marks visible.
- Right, left-aligned:
  - name, rarity, slot;
  - effective stats via `Equipment.Effective(item, offer.itemLevel, run.slotLevels).Bonus(...)`
    with `Lv.N` (Stage 1.5);
  - Star Up: `Star Up`, `Name (N★ → N+1★)`, only the upgraded item's stats at `offer.itemLevel`;
    full old/new comparison stays in the dialog. Existing third-slot offer preserves worn level;
    duplicate-converted offer uses the new roll level (Stage 1.5);
  - price row: coin icon + current price. Discounted: original `[coin] 70` struck through, then
    discounted `[coin] 49` with coin to the right. Draw a thin line over the old price group
    (legacy `Text` strikethrough is unreliable); never use `Was ...`.
- No worn-item details on cards: remove `Wearing: ...` and `Replaces Soulbound Item`; comparison
  and soulbound warning live only in the confirmation dialog.
- States: sold shows `Sold and Equipped` / `Star Up Complete` disabled; stale upgrade shows
  `No Longer Equipped` disabled; unaffordable disabled + darkened. `Darken` dims all child text and
  icon graphics. Tap an affordable/unsold/non-stale card to open confirmation; never buy directly.

**Training, potion, leave**
- Training: `Train +20 Max HP` (from `Shop.BoostLabel`), coin + price, remaining count; one-tap.
- Potion: 420×140 button; `Potion.png` left (~80 px), right two lines `Restores X% Max HP` and
  coin + `Y`; no `Potion` word. `X` = rounded `% max HP` actually healed after `Equipment.Healing`
  (including Healing Received), clamped 100; `Y` = cost 30. One-tap, allowed at full HP; sold shows
  dimmed icon + `Sold`; unaffordable darkens/disables.
- Leave: `Leave Shop`.

### 2.3 Purchase confirmation

Add `ShopPopup.ShowConfirm(RectTransform parent, SaveData save, int index, Action onChanged)` (or
`ShopConfirm.cs`), on the root overlay to block the whole shop.

- Full-screen dim shade; shade or `Cancel` closes with no change; tapping inside the panel does not
  dismiss. Panel ~980×1120, title `Confirm Purchase`.
- **Left `You Buy`:** icon tile (staff rule/item art), stars, affinity/soulbound marks; name,
  rarity, slot; effective stats via `Equipment.Effective(...).Bonus(...)` with `Lv.N`; Star Up shows
  `Star Up`, `Star N → N+1`, full old → new stat comparison (old/new `Lv.N` when levels differ);
  soulbound warning in sentence case: `Replacing your soulbound item returns it to your collection.`
  (item stays in `meta.soulbound`). No price in this column.
- **Middle actions:** green `Confirm` above neutral `Cancel`, vertically centered, ~260×130–150
  buttons so the price fits. Price only on `Confirm` below the word: normal `Confirm` /
  `[coin] 30`; discounted `Confirm` / struck `[coin] 70` then `[coin] 49` (same drawn-line and row
  layout as the card). `Cancel` has no price.
- **Right `Equipped`:** worn slot item from `run.gear` with icon, stars, soulbound/affinity marks,
  and effective stats via `Equipment.Worn(run, slot)` with `Lv.N`; empty slot: dimmed slot icon +
  `Nothing Equipped`; stale upgrade: `No Longer Equipped`, `Confirm` disabled.
- **Behavior:** unaffordable/sold/stale cards never open the dialog; `Confirm` rechecks
  `Shop.CanBuy`, destroys the dialog before callbacks, calls `Shop.Buy`, then `onChanged()` (save,
  HUD refresh, rebuild shop); double-taps cannot buy twice.

### 2.4 Shop rules (`Shop.cs`)

**Guards**
- `public static bool CanBuy(SaveData save, int index)`: valid index, unsold, item exists,
  `run.gold >= offer.price`, and upgrade source still worn.
- `public static bool IsStale(RunData run, ShopOffer offer)`: shared by card, dialog, and buy.
  `Buy` validates via `CanBuy` and returns `bool`.

**Duplicate rolls → discounted Star Up**
In `Shop.Open`, after each fresh offer roll:
- Compare the rolled item's base id (before `+N` stars) with each worn item's base id.
- Matching worn item that can be upgraded (not soulbound, fewer than 3 stars) and has no existing
  offer/upgrade slot this shop → convert to Star Up: `upgradeFrom` = worn id including current
  stars; `itemId = Equipment.UpgradeId(wornId)`; `fullPrice = UpgradePrice`; `price = floor(50% of
  fullPrice)`; `itemLevel` = new roll level (`run.lap`). Buying replaces the worn item and updates
  `run.gearLevels` and loot level to that level; otherwise behaves as normal Star Up.
- Matching worn item that cannot be upgraded (soulbound or 3 stars) or already has an upgrade
  offer → reroll the fresh slot excluding worn-item bases and already-targeted upgrade items; if no
  alternative exists, fall back to a normal offer. Never intentionally offer a duplicate downgrade
  or a second upgrade for the same worn item.
- Existing third-slot `PickUpgrade` stays; a fresh roll matching a different upgradeable worn item
  may become a second discounted Star Up.
- Converted duplicates are always 50% off and count toward the max **two discounted offers**.
  Lucky-stop's 30% off fills only remaining discount slots and never stacks; if both are taken,
  grant no extra lucky discount and make `shopNote` describe the actual discounts granted.
- No extra per-offer discount type field beyond `price < fullPrice` and `upgradeFrom`; 50% vs 30%
  exists only in generation/allocation logic.

**Potion helpers**
- `PotionHeal(RunData run)` = `Equipment.Healing(run, run.hero.maxHp / 2)`.
- `PotionPercent(RunData run)` = rounded `% max HP` represented by `PotionHeal`, clamped 100,
  guard `maxHp <= 0`.
- `CanBuyPotion(RunData run)`.
- `BuyPotion(RunData run)` returns actual HP restored after the max-HP cap (0 if invalid, sold, or
  unaffordable). No Stage 3 out-of-combat heal popup; shop refresh uses the existing change
  callback.

### 2.5 Gold icon scope

Coin icon replaces `gold` wherever gold renders as a UI amount/control:
- Shop header, offer prices, discount rows, training, potion, and confirm `Confirm`.
- Top HUD: `Gold 123` → coin + `123`, keeping Lap/Level/ATK/DEF. Change `TurnLog.Hud` snapshots
  from one legacy string to structured values (lap, gold, level, attack, defense), rendered as text
  parts + coin `Image` in both `RefreshHud` and every `PlayMove` HUD snapshot.
- Chance buttons: `Bet [coin] 30`, `Take [coin] 100`; reward button: `Sell For [coin] 50`; future
  UI amounts where a button/label can compose an icon.

Keep `gold` in prose/logs (`Victory! +47 gold.`, `Chance Space: you find a purse. +35 gold.`,
`Gold now, but enemies have +15% HP...`). Essence and Stones remain words now (Stage 1 reserves
later Essence icon work for infobox/costs; Smithing Stones are not in this pass).

### 2.6 Files and verification

Files: `Resources/Icons/Gold.png`, `Staff.png`, `Potion.png`; `ItemIcons.cs`, `ShopPopup.cs`
(+ optional `ShopConfirm.cs`), `ItemViews.cs`, `Shop.cs`, `TurnLog.cs`, `GameController.cs`,
`EventPopups.cs`, docs (`design.md`, `items.md`). No saved-data shape changes beyond offer
ordering/generation behavior.

- On aspect set (CanvasScaler 1080×1920 Expand, safe-area root), cards, header, training/potion/
  leave, and three-column confirm fit without clipping; long text wraps/shrinks; touch targets
  usable.
- Fallback tiles show one large Staff/Slot icon without a badge; item art keeps its typed badge;
  Intellect Main Hand never shows a sword in shop, stash, worn, reward, or confirm.
- Coin icon appears on all UI gold amounts above; no `Gold:` in shop; logs still say `gold`.
- Cards and confirm show `Lv.N` + tenth-precision effective stats via `Equipment.Effective`/`Worn`;
  third-slot Star Up preserves worn level; duplicate Star Up uses new roll level with old→new
  comparison.
- Purchases: cancel spends nothing; confirm matches old `Buy`; discounts show struck old + new on
  card and only on dialog `Confirm`; duplicate Star Up is 50% off at the new roll level, rerolls
  non-upgradeable/targeted duplicates, counts toward the two-discount cap, and never stacks with
  lucky 30%; upgrade card shows only upgraded stats while dialog shows old→new and stale state;
  soulbound replacement warning appears only in dialog and item stays in collection; disabled cards
  cannot open or buy; double-tap cannot double-charge.
- Potion: `Potion.png` + `Restores X% Max HP` + coin 30; `X` matches `PotionHeal/maxHp` including
  Healing Received and clamp; sold shows dimmed icon + `Sold`; buying applies actual restored HP
  with no out-of-combat heal popup.
