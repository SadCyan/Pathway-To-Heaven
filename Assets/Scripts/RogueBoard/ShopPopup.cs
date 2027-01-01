using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    public static class ShopPopup
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static RectTransform Build(RectTransform parent, SaveData save, Action onChanged, Action onLeave)
        {
            var run = save.run;
            var panel = UIFactory.Box(parent, "Shop", Vector2.zero, new Vector2(940, 1400),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
            bool market = run.blackMarket;
            var title = UIFactory.Label(panel, Top, new Vector2(0, -20), new Vector2(420, 100), 52);
            title.text = market ? "Black Market" : "Shop";
            Fit(title, 52);
            var currency = UIFactory.Box(panel, "ShopCurrency", new Vector2(1f, 1f), new Vector2(-28, -28), new Vector2(230, 82),
                new Color(0.07f, 0.06f, 0.12f));
            UIFactory.Rounded(currency, new Color(0.07f, 0.06f, 0.12f));
            ItemIcons.Coin(currency.transform, Middle, new Vector2(-70, 0), 48);
            UIFactory.Label(currency.transform, Middle, new Vector2(28, 0), new Vector2(110, 70), 36).text = run.gold.ToString();
            var note = UIFactory.Label(panel, Top, new Vector2(0, -105), new Vector2(860, 55), 25);
            note.text = market ? $"Rare gear, prices {run.blackMarketMarkup}% above normal." : run.shopNote;
            note.alignment = TextAnchor.MiddleCenter;

            for (int i = 0; i < run.shopOffers.Count; i++)
            {
                int index = i;
                var offer = run.shopOffers[i];
                var item = Equipment.Find(offer.itemId);
                if (item == null) continue;
                bool stale = Shop.IsStale(run, offer);
                bool affordable = run.gold >= offer.price;
                var card = UIFactory.Button(panel, Middle, new Vector2(0, 340 - i * 240), new Vector2(860, 220),
                    "", () =>
                    {
                        if (Shop.CanBuy(save, index)) ShowConfirm(parent, save, index, onChanged);
                    }, "ShopOffer" + i);
                card.image.color = ItemViews.RarityColor(item.rarity);
                card.interactable = Shop.CanBuy(save, index);
                var iconBacking = UIFactory.Box(card.transform, "IconBacking", new Vector2(-330, 0),
                    new Vector2(142, 184), new Color(0f, 0f, 0f, 0.28f));
                UIFactory.Rounded(iconBacking, new Color(0f, 0f, 0f, 0.28f));
                iconBacking.raycastTarget = false;
                var cardIcon = ItemIcons.Tile(iconBacking.transform, Middle, Vector2.zero, 132, item,
                    Equipment.IsSoulboundSlot(run, item.slot), () => { });
                cardIcon.interactable = false;
                cardIcon.image.raycastTarget = false;
                if (offer.sold || stale)
                {
                    var state = UIFactory.Label(card.transform, Middle, new Vector2(65, 0),
                        new Vector2(600, 185), 34);
                    state.alignment = TextAnchor.MiddleLeft;
                    state.text = offer.sold ? (string.IsNullOrEmpty(offer.upgradeFrom) ? "Sold and Equipped" : "Star Up Complete") : "No Longer Equipped";
                }
                else
                {
                    // Keep the item details in a dedicated lower region so the Star Up
                    // marker never overlaps the title or gets clipped by the card edge.
                    bool upgrade = !string.IsNullOrEmpty(offer.upgradeFrom);
                    var content = UIFactory.Label(card.transform, Middle,
                        new Vector2(30, upgrade ? -12 : 22),
                        new Vector2(540, upgrade ? 124 : 150), 27);
                    content.alignment = TextAnchor.MiddleLeft;
                    var effective = Equipment.Effective(item, offer.itemLevel, run.slotLevels);
                    var before = upgrade ? Equipment.Find(offer.upgradeFrom) : null;
                    string itemName = upgrade && before != null
                        ? $"{item.name} ({before.stars}★ → {item.stars}★)" : item.Title;
                    content.text = $"{itemName}   [{item.rarity}]\n{Equipment.SlotName(item.slot)}  Lv.{effective.level}\n{effective.Bonus()}";
                    Fit(content, 27);
                    if (upgrade)
                    {
                        var starUp = UIFactory.Label(card.transform, Middle, new Vector2(30, 84),
                            new Vector2(540, 28), 22);
                        starUp.alignment = TextAnchor.MiddleCenter;
                        starUp.text = "STAR UP";
                        starUp.raycastTarget = false;
                    }
                    PriceRow(card.transform, new Vector2(1f, 0f), new Vector2(-28, 18), offer.price,
                        offer.price < offer.fullPrice ? offer.fullPrice : 0, 30);
                }
                if (!offer.sold && !stale && !affordable) Darken(card);
            }

            if (!market)
            {
            bool soldOut = run.shopBoosts >= Shop.MaxBoosts;
            var training = UIFactory.Button(panel, Middle, new Vector2(0, -330), new Vector2(860, 140), "", () =>
            {
                if (run.shopBoosts < Shop.MaxBoosts && run.gold >= Shop.BoostPrice(run))
                {
                    Shop.BuyBoost(run);
                    onChanged();
                }
            });
            training.image.color = new Color(0.55f, 0.35f, 0.15f);
            var trainingText = UIFactory.Label(training.transform, Middle, new Vector2(-50, 0), new Vector2(600, 120), 34);
            trainingText.text = soldOut ? "Training sold out" : $"Train {Shop.BoostLabel(run)}\n{Shop.MaxBoosts - run.shopBoosts} left";
            ItemIcons.Coin(training.transform, Middle, new Vector2(285, 0), 40);
            UIFactory.Label(training.transform, Middle, new Vector2(350, 0), new Vector2(90, 50), 30).text = soldOut ? "" : Shop.BoostPrice(run).ToString();
            training.interactable = !soldOut && run.gold >= Shop.BoostPrice(run);
            if (!soldOut && run.gold < Shop.BoostPrice(run)) Darken(training);

            // Rerolls a fresh roll of every slot. It locks once gear or training is bought this visit.
            var reroll = UIFactory.Button(panel, Middle, new Vector2(0, -460), new Vector2(860, 110), "", () =>
            {
                if (Shop.Reroll(run)) onChanged();
            });
            reroll.image.color = new Color(0.2f, 0.32f, 0.55f);
            var rerollText = UIFactory.Label(reroll.transform, Middle, new Vector2(-50, 0), new Vector2(600, 100), 34);
            rerollText.text = run.shopCommitted ? "Rerolls locked after a purchase"
                : run.shopRerolls > 0 ? $"Reroll shop ({run.shopRerolls} so far)" : "Reroll shop";
            if (!run.shopCommitted)
            {
                ItemIcons.Coin(reroll.transform, Middle, new Vector2(285, 0), 40);
                UIFactory.Label(reroll.transform, Middle, new Vector2(350, 0), new Vector2(90, 50), 30).text = Shop.RerollCost(run).ToString();
            }
            reroll.interactable = Shop.CanReroll(run);
            if (!Shop.CanReroll(run)) Darken(reroll);

            var potion = UIFactory.Button(panel, Middle, new Vector2(-220, -600), new Vector2(420, 140), "", () =>
            {
                if (Shop.CanBuyPotion(run)) { Shop.BuyPotion(run); onChanged(); }
            });
            potion.image.color = new Color(0.25f, 0.42f, 0.36f);
            ItemIcons.Potion(potion.transform, Middle, new Vector2(-145, 0), 82);
            var potionText = UIFactory.Label(potion.transform, Middle, new Vector2(48, 15), new Vector2(280, 76), 26);
            potionText.alignment = TextAnchor.MiddleLeft;
            potionText.text = run.potionSold ? "Sold" : $"Restores {Shop.PotionPercent(run)}% Max HP";
            if (!run.potionSold)
            {
                ItemIcons.Coin(potion.transform, Middle, new Vector2(38, -43), 34);
                UIFactory.Label(potion.transform, Middle, new Vector2(100, -43), new Vector2(90, 42), 27).text = Shop.PotionCost(run).ToString();
            }
            potion.interactable = Shop.CanBuyPotion(run);
            if (!run.potionSold && run.gold < Shop.PotionCost(run)) Darken(potion);
            if (run.potionSold) Darken(potion);
            }

            UIFactory.Button(panel, Middle, new Vector2(market ? 0 : 220, -600), new Vector2(market ? 860 : 420, 140),
                market ? "Leave Black Market" : "Leave Shop", () => onLeave?.Invoke());
            return panel;
        }

        public static RectTransform ShowConfirm(RectTransform parent, SaveData save, int index, Action onChanged)
        {
            if (!Shop.CanBuy(save, index)) return null;
            return ItemComparePopup.ShowShop(parent, save, index, onChanged);
        }

        static void Column(RectTransform panel, float x, string title)
        {
            UIFactory.Label(panel, Top, new Vector2(x, -125), new Vector2(300, 55), 30).text = title;
        }

        public static void PriceRow(Transform parent, Vector2 anchor, Vector2 position, int price, int oldPrice, int fontSize)
        {
            float width = oldPrice > 0 ? 220 : 120;
            var row = UIFactory.Rect(parent, "PriceRow", anchor, position, new Vector2(width, 44));
            float x = oldPrice > 0 ? -width * 0.28f : -28;
            if (oldPrice > 0)
            {
                ItemIcons.Coin(row, Middle, new Vector2(x - 42, 0), 30);
                var old = UIFactory.Label(row, Middle, new Vector2(x + 10, 0), new Vector2(70, 40), fontSize);
                old.text = oldPrice.ToString();
                old.color = new Color(0.7f, 0.7f, 0.7f);
                var strike = UIFactory.Box(row, "OldPriceStrike", new Vector2(x - 16, 0), new Vector2(100, 2), Color.white);
                strike.raycastTarget = false;
                x += 110;
            }
            ItemIcons.Coin(row, Middle, new Vector2(x, 0), 30);
            UIFactory.Label(row, Middle, new Vector2(x + 48, 0), new Vector2(72, 40), fontSize).text = price.ToString();
        }

        public static void Fit(Text text, int size)
        {
            text.fontSize = size;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 16;
            text.resizeTextMaxSize = size;
        }

        static void Darken(Button button)
        {
            foreach (var graphic in button.GetComponentsInChildren<Graphic>(true))
                graphic.color = new Color(graphic.color.r * 0.4f, graphic.color.g * 0.4f,
                    graphic.color.b * 0.4f, graphic.color.a);
            var colors = button.colors;
            colors.disabledColor = Color.white;
            button.colors = colors;
            button.interactable = false;
        }
    }
}
