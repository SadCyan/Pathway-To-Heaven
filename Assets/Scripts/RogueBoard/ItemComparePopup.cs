using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Shared item comparison used by shop purchases (matching the mockup layout) and pending rewards.
    public static class ItemComparePopup
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color GainColor = new Color(0.28f, 0.92f, 0.48f);
        static readonly Color LossColor = new Color(1f, 0.36f, 0.36f);

        public static RectTransform ShowShop(RectTransform parent, SaveData save, int index, Action onChanged)
        {
            if (!Shop.CanBuy(save, index)) return null;
            var run = save.run;
            var offer = run.shopOffers[index];
            var item = Equipment.Find(offer.itemId);
            return Build(parent, run, item, offer.itemLevel, "Confirm Purchase", "Equipped", "You Buy",
                Equipment.IsSoulboundSlot(run, item.slot), true, true, () =>
                {
                    if (!Shop.CanBuy(save, index)) return;
                    if (Shop.Buy(save, index)) onChanged?.Invoke();
                }, null, null, offer.price, offer.fullPrice, offer.upgradeFrom,
                () => Shop.CanBuy(save, index));
        }

        public static RectTransform ShowReward(RectTransform parent, SaveData save, Action onResolved)
        {
            var run = save.run;
            var item = Equipment.Find(run.rewardItem);
            if (item == null) return null;
            int level = run.rewardLevel;
            return Build(parent, run, item, level, "Item Reward", "Reward", "Equipped",
                Equipment.IsSoulboundSlot(run, item.slot), false, false,
                () =>
                {
                    RunRules.TakeReward(save, true);
                    SaveSystem.Save(save);
                    onResolved?.Invoke();
                },
                () =>
                {
                    RunRules.TakeReward(save, false);
                    SaveSystem.Save(save);
                    onResolved?.Invoke();
                }, "Sell Loot", 0, 0, null, () => !string.IsNullOrEmpty(save.run.rewardItem));
        }

        static RectTransform Build(RectTransform parent, RunData run, ItemDef item, int level,
            string title, string leftTitle, string rightTitle, bool soulbound, bool allowShadeClose,
            bool shopMode, Action primary, Action secondary, string secondaryLabel,
            int price, int oldPrice, string upgradeFrom, Func<bool> canConfirm)
        {
            var shade = UIFactory.Box(parent, shopMode ? "ShopConfirmShade" : "RewardCompareShade",
                Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0.78f));
            UIFactory.Stretch(shade.rectTransform);
            if (allowShadeClose)
            {
                var shadeButton = shade.gameObject.AddComponent<Button>();
                shadeButton.targetGraphic = shade;
                shadeButton.onClick.AddListener(() => { if (shade != null) UnityEngine.Object.Destroy(shade.gameObject); });
            }
            var panel = UIFactory.Box(shade.transform, "ItemCompare", Vector2.zero,
                shopMode ? new Vector2(980, 1280) : new Vector2(980, 1400),
                new Color(0.12f, 0.1f, 0.22f)).rectTransform;
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
            UIFactory.Label(panel, Top, new Vector2(0, -28), new Vector2(900, 80), 46).text = title;

            var incoming = Equipment.Effective(item, level, run.slotLevels);
            var worn = Equipment.Worn(run, item.slot);

            if (shopMode)
            {
                BuildShopLayout(panel, run, item, incoming, worn, leftTitle, rightTitle, soulbound,
                    upgradeFrom, price, oldPrice, canConfirm, primary, () =>
                    {
                        if (shade != null) UnityEngine.Object.Destroy(shade.gameObject);
                    });
                return shade.rectTransform;
            }

            BuildRewardLayout(panel, run, item, incoming, worn, leftTitle, rightTitle, soulbound,
                upgradeFrom, secondaryLabel, canConfirm, primary, secondary, () =>
                {
                    if (shade != null) UnityEngine.Object.Destroy(shade.gameObject);
                });
            return shade.rectTransform;
        }

        // Reward-mode layout that shows both items plus the same Stat Changes block the shop uses.
        static void BuildRewardLayout(RectTransform panel, RunData run, ItemDef itemDef,
            LeveledItem incoming, LeveledItem worn, string leftTitle, string rightTitle,
            bool soulbound, string upgradeFrom, string secondaryLabel,
            Func<bool> canConfirm, Action onTake, Action onSell, Action onClose)
        {
            // Left column: incoming reward item
            Column(panel, -320, leftTitle);
            var buyIcon = UIFactory.Box(panel, "IncomingIconBacking", Top, new Vector2(-320, -295),
                new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
            var buyTile = ItemIcons.Tile(buyIcon.transform, Middle, Vector2.zero, 176, itemDef, soulbound, () => { });
            buyTile.interactable = false;
            buyTile.image.raycastTarget = false;
            var buyText = UIFactory.Label(panel, Top, new Vector2(-320, -510), new Vector2(290, 240), 24);
            buyText.text = $"{itemDef.Title}\n{itemDef.rarity} · {Equipment.SlotName(itemDef.slot)}\nLv.{incoming.level}\n{incoming.Bonus()}";
            ShopPopup.Fit(buyText, 24);

            // Right column: currently equipped item
            Column(panel, 320, rightTitle);
            if (worn == null)
            {
                var emptyIcon = ItemIcons.SlotIcon(panel, Top, new Vector2(320, -295), 150, itemDef);
                emptyIcon.color = new Color(0.45f, 0.45f, 0.5f, 0.55f);
                var empty = UIFactory.Label(panel, Top, new Vector2(320, -460), new Vector2(290, 70), 26);
                empty.text = "Nothing Equipped";
                empty.color = new Color(0.65f, 0.65f, 0.7f);
            }
            else
            {
                var wornBacking = UIFactory.Box(panel, "WornIconBacking", Top, new Vector2(320, -295),
                    new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
                var wornTile = ItemIcons.Tile(wornBacking.transform, Middle, Vector2.zero, 176, worn.item,
                    Equipment.IsSoulboundSlot(run, itemDef.slot), () => { });
                wornTile.interactable = false;
                wornTile.image.raycastTarget = false;
                var wornText = UIFactory.Label(panel, Top, new Vector2(320, -510), new Vector2(290, 240), 24);
                wornText.text = $"{worn.item.Title}\n{worn.item.rarity} · {Equipment.SlotName(worn.item.slot)}\nLv.{worn.level}\n{worn.Bonus()}";
                ShopPopup.Fit(wornText, 24);
            }

            // Center: action buttons below the items
            Button confirm = null;
            confirm = UIFactory.Button(panel, Top, new Vector2(0, -295), new Vector2(270, 145), "", () =>
            {
                if (canConfirm != null && !canConfirm())
                {
                    if (confirm != null) confirm.interactable = false;
                    return;
                }
                onClose?.Invoke();
                onTake?.Invoke();
            });
            confirm.interactable = canConfirm == null || canConfirm();
            confirm.image.color = new Color(0.18f, 0.55f, 0.3f);
            UIFactory.Label(confirm.transform, Middle, new Vector2(0, 0), new Vector2(250, 120), 30).text = "Take Item";

            if (onSell != null)
            {
                var sell = UIFactory.Button(panel, Top, new Vector2(0, -475), new Vector2(270, 125),
                    $"{secondaryLabel}\n{RunRules.SellPrice(run, itemDef)} gold", () =>
                    {
                        onClose?.Invoke();
                        onSell?.Invoke();
                    });
                sell.image.color = new Color(0.32f, 0.3f, 0.4f);
                sell.GetComponentInChildren<Text>().fontSize = 25;
            }

            // Wide "Stat Changes" block — same comparison the shop uses — below the buttons.
            // Buttons end around -600; start the box at -640 for a 40px gap.
            var deltaBox = UIFactory.Box(panel, "StatDeltaBox", Top, new Vector2(0f, -640),
                new Vector2(900, 540), new Color(0.07f, 0.06f, 0.13f, 0.96f)).rectTransform;
            deltaBox.pivot = new Vector2(0.5f, 1f);
            UIFactory.Label(deltaBox, Top, new Vector2(0f, -14), new Vector2(860, 44), 30).text = "Stat Changes";

            // BuildComparisonRows puts current (worn) on left and incoming on right,
            // so the headers match that order regardless of item column placement.
            var currentHeader = UIFactory.Label(deltaBox, Top, new Vector2(-215f, -72), new Vector2(400, 42), 28);
            currentHeader.text = "Current";
            currentHeader.color = new Color(0.85f, 0.85f, 0.92f);

            var incomingHeader = UIFactory.Label(deltaBox, Top, new Vector2(215f, -72), new Vector2(400, 42), 28);
            incomingHeader.text = "To Equip";
            incomingHeader.color = new Color(0.85f, 0.85f, 0.92f);

            var rows = BuildComparisonRows(worn, incoming);
            if (rows.Count == 0)
            {
                var same = UIFactory.Label(deltaBox, Middle, new Vector2(0f, 10), new Vector2(820, 60), 26);
                same.text = "No stat changes";
                same.color = new Color(0.75f, 0.75f, 0.82f);
            }
            else
            {
                const float rowHeight = 52f;
                for (int i = 0; i < rows.Count; i++)
                {
                    float y = -126f - i * rowHeight;
                    var (leftLine, rightLine) = rows[i];

                    var leftLabel = UIFactory.Label(deltaBox, Top, new Vector2(-215f, y), new Vector2(410, rowHeight), 26);
                    leftLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
                    leftLabel.alignment = TextAnchor.MiddleLeft;
                    leftLabel.text = leftLine;
                    ShopPopup.Fit(leftLabel, 26);

                    var rightLabel = UIFactory.Label(deltaBox, Top, new Vector2(215f, y), new Vector2(410, rowHeight), 26);
                    rightLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
                    rightLabel.alignment = TextAnchor.MiddleLeft;
                    rightLabel.text = rightLine;
                    ShopPopup.Fit(rightLabel, 26);
                }
            }

            // Soulbound warning below the comparison block.
            if (soulbound)
            {
                var warning = UIFactory.Label(panel, Top, new Vector2(0f, -1188), new Vector2(900, 56), 20);
                warning.text = "Replacing your soulbound item returns it to your collection.";
                warning.color = new Color(0.85f, 0.7f, 1f);
                ShopPopup.Fit(warning, 20);
            }
        }

        static void BuildShopLayout(RectTransform panel, RunData run, ItemDef incomingDef,
            LeveledItem incoming, LeveledItem worn, string leftTitle, string rightTitle,
            bool soulbound, string upgradeFrom, int price, int oldPrice, Func<bool> canConfirm,
            Action onConfirm, Action onCancel)
        {
            const float leftX = -325f;
            const float rightX = 325f;

            // Left: currently equipped item (header + icon + compact metadata only)
            Column(panel, leftX, leftTitle);
            if (worn == null)
            {
                var emptyIcon = ItemIcons.SlotIcon(panel, Top, new Vector2(leftX, -295), 150, incomingDef);
                emptyIcon.color = new Color(0.45f, 0.45f, 0.5f, 0.55f);
                var empty = UIFactory.Label(panel, Top, new Vector2(leftX, -455), new Vector2(340, 90), 25);
                empty.text = "Nothing Equipped";
                empty.color = new Color(0.65f, 0.65f, 0.7f);
            }
            else
            {
                var wornBacking = UIFactory.Box(panel, "WornIconBacking", Top, new Vector2(leftX, -280),
                    new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
                var wornTile = ItemIcons.Tile(wornBacking.transform, Middle, Vector2.zero, 176, worn.item,
                    soulbound, () => { });
                wornTile.interactable = false;
                wornTile.image.raycastTarget = false;
                var wornMeta = UIFactory.Label(panel, Top, new Vector2(leftX, -478), new Vector2(350, 115), 24);
                wornMeta.text = $"{worn.item.Title}\n{worn.item.rarity} · {Equipment.SlotName(worn.item.slot)}\nLv.{worn.level}";
                ShopPopup.Fit(wornMeta, 24);
            }

            // Center-top: Star Up pill above the arrow when upgrading stars
            if (!string.IsNullOrEmpty(upgradeFrom))
            {
                var oldItem = Equipment.Find(upgradeFrom);
                if (oldItem != null)
                {
                    var badgeImg = UIFactory.Box(panel, "StarUpBadge", Top, new Vector2(0f, -195),
                        new Vector2(310, 62), new Color(0.16f, 0.52f, 0.48f, 0.96f));
                    var badge = badgeImg.rectTransform;
                    UIFactory.Rounded(badgeImg, new Color(0.16f, 0.52f, 0.48f, 0.96f));
                    var starLabel = UIFactory.Label(badge, Middle, Vector2.zero, new Vector2(290, 52), 26);
                    starLabel.text = $"Star Up: {oldItem.stars}★ → {incomingDef.stars}★";
                    starLabel.fontStyle = FontStyle.Bold;
                }
            }

            // Center: directional arrow above stacked Confirm / Cancel buttons
            var arrow = UIFactory.Label(panel, Top, new Vector2(0f, -278), new Vector2(120, 76), 68);
            arrow.text = "→";
            arrow.alignment = TextAnchor.MiddleCenter;
            arrow.fontStyle = FontStyle.Bold;
            arrow.color = new Color(0.82f, 0.9f, 1f);

            Button confirm = null;
            confirm = UIFactory.Button(panel, Top, new Vector2(0f, -395), new Vector2(320, 136), "", () =>
            {
                if (canConfirm != null && !canConfirm())
                {
                    if (confirm != null) confirm.interactable = false;
                    return;
                }
                onCancel?.Invoke();
                onConfirm?.Invoke();
            });
            confirm.interactable = canConfirm == null || canConfirm();
            confirm.image.color = new Color(0.18f, 0.55f, 0.3f);
            UIFactory.Label(confirm.transform, Middle, new Vector2(0, 26), new Vector2(300, 50), 30).text = "Confirm";
            ShopPopup.PriceRow(confirm.transform, Middle, new Vector2(0, -32), price, oldPrice > price ? oldPrice : 0, 25);

            var cancel = UIFactory.Button(panel, Top, new Vector2(0f, -538), new Vector2(320, 122), "Cancel",
                () => onCancel?.Invoke());
            cancel.image.color = new Color(0.32f, 0.3f, 0.4f);
            cancel.GetComponentInChildren<Text>().fontSize = 30;

            // Right: incoming item (header + icon + compact metadata only)
            Column(panel, rightX, rightTitle);
            var buyIcon = UIFactory.Box(panel, "IncomingIconBacking", Top, new Vector2(rightX, -280),
                new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
            var buyTile = ItemIcons.Tile(buyIcon.transform, Middle, Vector2.zero, 176, incomingDef, soulbound, () => { });
            buyTile.interactable = false;
            buyTile.image.raycastTarget = false;
            var buyMeta = UIFactory.Label(panel, Top, new Vector2(rightX, -478), new Vector2(350, 115), 24);
            buyMeta.text = $"{incomingDef.Title}\n{incomingDef.rarity} · {Equipment.SlotName(incomingDef.slot)}\nLv.{incoming.level}";
            ShopPopup.Fit(buyMeta, 24);

            // Wide comparison block directly beneath the item headers/icons/buttons
            // Cancel ends at -660; -700 gives ~40px gap. Height 540 puts bottom at -1240
            // (40px bottom margin matching left/right padding).
            var deltaBox = UIFactory.Box(panel, "StatDeltaBox", Top, new Vector2(0f, -700),
                new Vector2(900, 540), new Color(0.07f, 0.06f, 0.13f, 0.96f)).rectTransform;
            deltaBox.pivot = new Vector2(0.5f, 1f);
            UIFactory.Label(deltaBox, Top, new Vector2(0f, -14), new Vector2(860, 44), 30).text = "Stat Changes";

            var currentHeader = UIFactory.Label(deltaBox, Top, new Vector2(-215f, -72), new Vector2(400, 42), 28);
            currentHeader.text = "Current";
            currentHeader.color = new Color(0.85f, 0.85f, 0.92f);

            var purchaseHeader = UIFactory.Label(deltaBox, Top, new Vector2(215f, -72), new Vector2(400, 42), 28);
            purchaseHeader.text = "To Purchase";
            purchaseHeader.color = new Color(0.85f, 0.85f, 0.92f);

            var rows = BuildComparisonRows(worn, incoming);
            if (rows.Count == 0)
            {
                var same = UIFactory.Label(deltaBox, Middle, new Vector2(0f, 10), new Vector2(820, 60), 26);
                same.text = "No stat changes";
                same.color = new Color(0.75f, 0.75f, 0.82f);
            }
            else
            {
                const float rowHeight = 52f;
                for (int i = 0; i < rows.Count; i++)
                {
                    float y = -126f - i * rowHeight;
                    var (leftLine, rightLine) = rows[i];

                    var leftLabel = UIFactory.Label(deltaBox, Top, new Vector2(-215f, y), new Vector2(410, rowHeight), 26);
                    leftLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
                    leftLabel.alignment = TextAnchor.MiddleLeft;
                    leftLabel.text = leftLine;
                    ShopPopup.Fit(leftLabel, 26);

                    var rightLabel = UIFactory.Label(deltaBox, Top, new Vector2(215f, y), new Vector2(410, rowHeight), 26);
                    rightLabel.rectTransform.pivot = new Vector2(0.5f, 1f);
                    rightLabel.alignment = TextAnchor.MiddleLeft;
                    rightLabel.text = rightLine;
                    ShopPopup.Fit(rightLabel, 26);
                }
            }

            if (soulbound)
            {
                var warning = UIFactory.Label(panel, Top, new Vector2(0f, -1188), new Vector2(900, 56), 20);
                warning.text = "Replacing your soulbound item returns it to your collection.";
                warning.color = new Color(0.85f, 0.7f, 1f);
                ShopPopup.Fit(warning, 20);
            }
        }

        static List<(string current, string purchase)> BuildComparisonRows(LeveledItem worn, LeveledItem incoming)
        {
            var rows = new List<(string, string)>();
            AddTenthsRow(rows, "HP", worn?.health ?? 0, incoming?.health ?? 0, "");
            AddTenthsRow(rows, "ATK", worn?.attack ?? 0, incoming?.attack ?? 0, "");
            AddTenthsRow(rows, "DEF", worn?.defense ?? 0, incoming?.defense ?? 0, "");

            foreach (Stat stat in Enum.GetValues(typeof(Stat)))
            {
                int before = worn?.Get(stat) ?? 0;
                int after = incoming?.Get(stat) ?? 0;
                if (before == 0 && after == 0) continue;

                if (Equipment.IsEffect(stat))
                {
                    string name = Equipment.StatName(stat);
                    string left = before > 0 ? $"{name}: Active" : $"{name}: —";
                    string right;
                    if (after > before)
                    {
                        string hex = ColorUtility.ToHtmlStringRGB(GainColor);
                        right = $"{name}: <color=#{hex}>▲ Unlocked</color>";
                    }
                    else if (after < before)
                    {
                        string hex = ColorUtility.ToHtmlStringRGB(LossColor);
                        right = $"{name}: <color=#{hex}>▼ Removed</color>";
                    }
                    else
                    {
                        right = $"{name}: Active";
                    }
                    rows.Add((left, right));
                }
                else
                {
                    AddTenthsRow(rows, Equipment.StatName(stat), before, after, "%");
                }
            }
            return rows;
        }

        static void AddTenthsRow(List<(string, string)> rows, string label, int beforeTenths, int afterTenths, string suffix)
        {
            if (beforeTenths == 0 && afterTenths == 0) return;
            string left = $"{label}: {LeveledItem.Number(beforeTenths)}{suffix}";
            string afterStr = $"{LeveledItem.Number(afterTenths)}{suffix}";
            int delta = afterTenths - beforeTenths;
            string right;
            if (delta > 0)
            {
                string hex = ColorUtility.ToHtmlStringRGB(GainColor);
                right = $"{label}: {afterStr} <color=#{hex}>▲ +{LeveledItem.Number(delta)}{suffix}</color>";
            }
            else if (delta < 0)
            {
                string hex = ColorUtility.ToHtmlStringRGB(LossColor);
                right = $"{label}: {afterStr} <color=#{hex}>▼ -{LeveledItem.Number(Math.Abs(delta))}{suffix}</color>";
            }
            else
            {
                right = $"{label}: {afterStr}";
            }
            rows.Add((left, right));
        }

        static void Column(RectTransform panel, float x, string title) =>
            UIFactory.Label(panel, Top, new Vector2(x, -125), new Vector2(340, 55), 30).text = title;
    }
}
