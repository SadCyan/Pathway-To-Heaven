using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Shared three-column item comparison used by shop purchases and pending rewards.
    public static class ItemComparePopup
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static RectTransform ShowShop(RectTransform parent, SaveData save, int index, Action onChanged)
        {
            if (!Shop.CanBuy(save, index)) return null;
            var run = save.run;
            var offer = run.shopOffers[index];
            var item = Equipment.Find(offer.itemId);
            return Build(parent, run, item, offer.itemLevel, "Confirm Purchase", "You Buy", "Equipped",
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
            var panel = UIFactory.Box(shade.transform, "ItemCompare", Vector2.zero, new Vector2(980, 1120),
                new Color(0.12f, 0.1f, 0.22f)).rectTransform;
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
            UIFactory.Label(panel, Top, new Vector2(0, -28), new Vector2(900, 80), 46).text = title;

            Column(panel, -320, leftTitle);
            var buyIcon = UIFactory.Box(panel, "IncomingIconBacking", Middle, new Vector2(-320, 250),
                new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
            var buyTile = ItemIcons.Tile(buyIcon.transform, Middle, Vector2.zero, 176, item, soulbound, () => { });
            buyTile.interactable = false;
            buyTile.image.raycastTarget = false;
            var incoming = Equipment.Effective(item, level, run.slotLevels);
            var buyText = UIFactory.Label(panel, Middle, new Vector2(-320, 10), new Vector2(290, 270), 25);
            buyText.text = $"{item.Title}\n{item.rarity} · {Equipment.SlotName(item.slot)}\nLv.{incoming.level}\n{incoming.Bonus()}";
            ShopPopup.Fit(buyText, 25);
            if (!string.IsNullOrEmpty(upgradeFrom))
            {
                var oldItem = Equipment.Find(upgradeFrom);
                if (oldItem != null)
                {
                    var oldLevel = Equipment.Effective(oldItem, Equipment.WornLevel(run, item.slot), run.slotLevels);
                    var comparison = UIFactory.Label(panel, Middle, new Vector2(-320, -210), new Vector2(290, 180), 22);
                    comparison.text = $"Star Up\n{oldItem.stars}★ → {item.stars}★\nLv.{oldLevel.level}: {oldLevel.Bonus()}\nLv.{incoming.level}: {incoming.Bonus()}";
                    ShopPopup.Fit(comparison, 22);
                }
            }
            if (soulbound)
            {
                var warning = UIFactory.Label(panel, Middle, new Vector2(-320, -420), new Vector2(290, 110), 20);
                warning.text = "Replacing your soulbound item returns it to your collection.";
                warning.color = new Color(0.85f, 0.7f, 1f);
                ShopPopup.Fit(warning, 20);
            }

            Column(panel, 0, "Actions");
            Button confirm = null;
            confirm = UIFactory.Button(panel, Middle, new Vector2(0, 105), new Vector2(270, 145), "", () =>
            {
                if (canConfirm != null && !canConfirm())
                {
                    if (confirm != null) confirm.interactable = false;
                    return;
                }
                if (shade != null) UnityEngine.Object.Destroy(shade.gameObject);
                primary?.Invoke();
            });
            confirm.interactable = canConfirm == null || canConfirm();
            confirm.image.color = new Color(0.18f, 0.55f, 0.3f);
            UIFactory.Label(confirm.transform, Middle, new Vector2(0, shopMode ? 28 : 0),
                new Vector2(250, shopMode ? 55 : 120), 30).text = shopMode ? "Confirm" : "Take Item";
            if (shopMode) ShopPopup.PriceRow(confirm.transform, Middle, new Vector2(0, -35),
                price, oldPrice > price ? oldPrice : 0, 26);
            if (secondary != null)
            {
                var cancel = UIFactory.Button(panel, Middle, new Vector2(0, -100), new Vector2(270, 125),
                    shopMode ? "Cancel" : $"{secondaryLabel}\n{RunRules.SellPrice(run, item)} gold", () =>
                    {
                        if (shade != null) UnityEngine.Object.Destroy(shade.gameObject);
                        secondary();
                    });
                cancel.image.color = new Color(0.32f, 0.3f, 0.4f);
                cancel.GetComponentInChildren<Text>().fontSize = 25;
            }
            else if (shopMode)
            {
                var cancel = UIFactory.Button(panel, Middle, new Vector2(0, -100), new Vector2(270, 125), "Cancel",
                    () => { if (shade != null) UnityEngine.Object.Destroy(shade.gameObject); });
                cancel.image.color = new Color(0.32f, 0.3f, 0.4f);
            }

            Column(panel, 320, rightTitle);
            var worn = Equipment.Worn(run, item.slot);
            if (worn == null)
            {
                var emptyIcon = ItemIcons.SlotIcon(panel, Middle, new Vector2(320, 250), 150, item);
                emptyIcon.color = new Color(0.45f, 0.45f, 0.5f, 0.55f);
                var empty = UIFactory.Label(panel, Middle, new Vector2(320, 100), new Vector2(290, 70), 26);
                empty.text = "Nothing Equipped";
                empty.color = new Color(0.65f, 0.65f, 0.7f);
            }
            else
            {
                var wornBacking = UIFactory.Box(panel, "WornIconBacking", Middle, new Vector2(320, 250),
                    new Vector2(190, 190), new Color(0, 0, 0, 0.25f));
                var wornTile = ItemIcons.Tile(wornBacking.transform, Middle, Vector2.zero, 176, worn.item,
                    Equipment.IsSoulboundSlot(run, item.slot), () => { });
                wornTile.interactable = false;
                wornTile.image.raycastTarget = false;
                var wornText = UIFactory.Label(panel, Middle, new Vector2(320, 0), new Vector2(290, 250), 24);
                wornText.text = $"{worn.item.Title}\n{worn.item.rarity}\nLv.{worn.level}\n{worn.Bonus()}";
                ShopPopup.Fit(wornText, 24);
            }
            return shade.rectTransform;
        }

        static void Column(RectTransform panel, float x, string title) =>
            UIFactory.Label(panel, Top, new Vector2(x, -125), new Vector2(300, 55), 30).text = title;

    }
}
