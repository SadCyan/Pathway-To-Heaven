using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    [Serializable]
    public class ShopOffer
    {
        public string itemId;
        public int price, fullPrice;
        public int itemLevel;   // the level it will have once bought
        public bool sold;
        public string upgradeFrom;   // set when this offer upgrades a worn item
    }

    // Shop stock, prices and buying.
    public static class Shop
    {
        public const int PotionCostPercent = 8;
        public const int PotionMinCost = 10;
        public const int PotionMaxCost = 300;

        public static int PotionCost(RunData run)
        {
            int gold = Math.Max(0, run?.gold ?? 0);
            int percentCost = (int)((long)gold * PotionCostPercent / 100);
            return Math.Min(PotionMaxCost, Math.Max(PotionMinCost, percentCost));
        }
        const int DiscountPercent = 30;
        const int MaxDiscountedOffers = 2;

        // Reroll: the first costs RerollBaseCost, and each one after costs RerollGrowth times the last.
        public const int RerollBaseCost = 30;
        public const double RerollGrowth = 2.0;

        // Stat training: one random stat per visit, buyable twice. The second costs more.
        public const int MaxBoosts = 2;
        static readonly int[] BoostAmounts = { 20, 3, 2 };     // max HP, attack, defense
        static readonly int[] BoostPrices = { 35, 55 };
        static readonly string[] BoostNames = { "Max HP", "Attack", "Defense" };

        public static string BoostLabel(RunData run) => $"+{BoostAmounts[run.shopStat]} {BoostNames[run.shopStat]}";
        public static int BoostPrice(RunData run) => BoostPrices[Math.Min(run.shopBoosts, MaxBoosts - 1)];

        public static void BuyBoost(RunData run)
        {
            if (run.shopBoosts >= MaxBoosts || run.gold < BoostPrice(run)) return;
            run.gold -= BoostPrice(run);
            int amount = BoostAmounts[run.shopStat];
            if (run.shopStat == 0) { run.hero.maxHp += amount; run.hero.hp += amount; }
            else if (run.shopStat == 1) run.hero.attack += amount;
            else run.hero.defense += amount;
            run.shopBoosts++;
            run.shopCommitted = true;
        }

        public static int BasePrice(Rarity rarity) =>
            rarity == Rarity.Legendary ? 180 : rarity == Rarity.Epic ? 145 : rarity == Rarity.Rare ? 110
            : rarity == Rarity.Uncommon ? 70 : 40;

        public static void OpenBlackMarket(RunData run, Random rng)
        {
            run.shopPending = true;
            run.blackMarket = true;
            run.blackMarketMarkup = rng.Next(30, 81);
            run.potionSold = true;
            run.shopBoosts = MaxBoosts;
            run.shopNote = "";
            run.shopOffers = new List<ShopOffer>();
            var items = new List<ItemDef>();
            while (items.Count < 3)
            {
                var rarity = RollBetter(run.lap, rng);
                var item = PickNewExcluding(items, run, new List<string>(), rarity, rng);
                if (item == null) continue;
                items.Add(item);
                int full = BasePrice(item.rarity);
                int price = (full * (100 + run.blackMarketMarkup) + 50) / 100;
                run.shopOffers.Add(new ShopOffer { itemId = item.id, fullPrice = full, price = price,
                    itemLevel = Equipment.ClampLevel(run.lap), upgradeFrom = "" });
            }
        }

        public static void Open(RunData run, bool landed, Random rng)
        {
            run.shopPending = true;
            run.blackMarket = false;
            run.blackMarketMarkup = 0;
            run.potionSold = false;
            run.shopRerolls = 0;
            run.shopCommitted = false;
            Stock(run, landed, rng);
            run.shopStat = rng.Next(3);
            run.shopBoosts = 0;
        }

        public static int RerollCost(RunData run) =>
            (int)Math.Round(RerollBaseCost * Math.Pow(RerollGrowth, Math.Max(0, run?.shopRerolls ?? 0)),
                MidpointRounding.AwayFromZero);

        // Rerolling stays open until something gear-like or training is bought this visit.
        // Not in the black market. Buying a potion does not lock it.
        public static bool CanReroll(RunData run) =>
            run != null && run.shopPending && !run.blackMarket && !run.shopCommitted && run.gold >= RerollCost(run);

        // Every slot gets a fresh rarity roll, and the Star Up slot is picked again. Training stat,
        // training count and potion state are kept, so a reroll never refills a potion.
        // A lucky stop does not carry over: the reroll is a plain stock roll.
        public static bool Reroll(RunData run)
        {
            if (!CanReroll(run)) return false;
            run.gold -= RerollCost(run);
            run.shopRerolls++;
            var rng = new Random(unchecked(run.seed * 151 + run.turn * 13 + run.shopRerolls + 1));
            Stock(run, false, rng);
            if (string.IsNullOrEmpty(run.shopNote)) run.shopNote = "Rerolled: new stock.";
            return true;
        }

        static void Stock(RunData run, bool landed, Random rng)
        {
            run.shopNote = "";

            var items = new List<ItemDef>();
            var upgrades = new List<string>();
            string upgradeFrom = PickUpgrade(run, rng);
            if (!string.IsNullOrEmpty(upgradeFrom)) upgrades.Add(upgradeFrom);
            int fresh = upgradeFrom == null ? 3 : 2;
            int attempts = 0;
            while (items.Count < fresh && attempts++ < 100)
            {
                var rolledRarity = RollRarity(run.lap, rng);
                var rolled = PickNew(items, rolledRarity, run.classId, rng);
                string matching = MatchingWornUpgrade(run, rolled);
                if (!string.IsNullOrEmpty(matching) && !upgrades.Contains(matching) && upgrades.Count < MaxDiscountedOffers)
                {
                    upgrades.Add(matching);
                    items.Add(Equipment.Find(Equipment.UpgradeId(matching)));
                    continue;
                }
                // Never offer a fresh copy of gear already worn, so a roll that lands on one is
                // replaced with a different item of the same rarity.
                if (IsWornBase(run, rolled)) rolled = PickNewExcluding(items, run, upgrades, rolledRarity, rng);
                items.Add(rolled);
            }
            while (items.Count < fresh)
            {
                var fillRarity = RollRarity(run.lap, rng);
                var fill = PickNew(items, fillRarity, run.classId, rng);
                if (IsWornBase(run, fill)) fill = PickNewExcluding(items, run, upgrades, fillRarity, rng);
                items.Add(fill);
            }

            // A lucky rare roll replaces a fresh item, not a discounted Star Up.
            if (landed && rng.Next(2) == 0)
            {
                if (!items.Exists(i => i.rarity >= Rarity.Rare))
                {
                    var replaceable = new List<int>();
                    for (int i = 0; i < fresh; i++)
                    {
                        bool starUp = false;
                        foreach (var source in upgrades)
                            if (Equipment.UpgradeId(source) == items[i].id) { starUp = true; break; }
                        if (!starUp) replaceable.Add(i);
                    }
                    if (replaceable.Count > 0)
                    {
                        var better = RollBetter(run.lap, rng);
                        int replace = replaceable[rng.Next(replaceable.Count)];
                        var taken = new List<ItemDef>(items);
                        taken.RemoveAt(replace);
                        var betterItem = PickNewExcluding(taken, run, upgrades, better, rng);
                        if (betterItem != null) items[replace] = betterItem;
                    }
                }
                run.shopNote = "Lucky stop: rare or better item in stock!";
            }

            if (upgradeFrom != null) items.Add(Equipment.Find(Equipment.UpgradeId(upgradeFrom)));

            var offers = new List<ShopOffer>();
            var duplicateOffers = new HashSet<int>();
            for (int i = 0; i < 3; i++)
            {
                var item = items[i];
                // Star-up offers generated from duplicate rolls retain their exact worn source.
                string duplicateSource = null;
                foreach (var candidate in upgrades)
                    if (Equipment.UpgradeId(candidate) == item.id) { duplicateSource = candidate; break; }
                bool thirdUpgrade = upgradeFrom != null && i == 2;
                if (thirdUpgrade) duplicateSource = upgradeFrom;
                bool upgrade = !string.IsNullOrEmpty(duplicateSource);
                if (upgrade && !thirdUpgrade) duplicateOffers.Add(i);
                int full = upgrade ? UpgradePrice(item) : BasePrice(item.rarity);
                offers.Add(new ShopOffer
                {
                    itemId = item.id,
                    upgradeFrom = upgrade ? duplicateSource : "",
                    fullPrice = full,
                    itemLevel = upgrade && thirdUpgrade ? Equipment.WornLevel(run, item.slot) : Equipment.ClampLevel(run.lap),
                    price = full
                });
            }

            // Duplicate Star Ups always take priority; lucky 30% discounts fill remaining slots.
            int discounted = 0;
            foreach (int index in duplicateOffers)
            {
                offers[index].price = offers[index].fullPrice / 2;
                discounted++;
            }
            if (landed && !run.shopNote.StartsWith("Lucky stop: rare"))
            {
                var eligible = new List<int>();
                for (int i = 0; i < offers.Count; i++) if (!duplicateOffers.Contains(i)) eligible.Add(i);
                int luckyDiscounts = 0;
                while (discounted < MaxDiscountedOffers && eligible.Count > 0)
                {
                    int pick = rng.Next(eligible.Count);
                    var offer = offers[eligible[pick]];
                    eligible.RemoveAt(pick);
                    offer.price = offer.fullPrice * (100 - DiscountPercent) / 100;
                    discounted++;
                    luckyDiscounts++;
                }
                run.shopNote = luckyDiscounts > 0 ? "Lucky stop: discounted items in stock!"
                    : discounted > 0 ? "Lucky stop: Star Up discounts already applied."
                    : "Lucky stop: no additional discounts available.";
            }
            else if (discounted > 0)
                run.shopNote = run.shopNote.StartsWith("Lucky stop: rare")
                    ? "Lucky stop: rare item and discounted Star Up offers!"
                    : "Duplicate finds: discounted Star Up offers!";

            run.shopOffers = offers;
        }

        // The worn copy of this item's base, if it can still gain a star. Soulbound gear and
        // 3-star gear cannot, so they return null.
        static string MatchingWornUpgrade(RunData run, ItemDef rolled)
        {
            if (rolled == null) return null;
            foreach (var id in run.gear)
            {
                var worn = Equipment.Find(id);
                if (worn == null || worn.id.Split('+')[0] != rolled.id.Split('+')[0]) continue;
                return worn.stars < GearPulls.MaxStars && !Equipment.IsSoulboundSlot(run, worn.slot) ? id : null;
            }
            return null;
        }

        // Whether this base item is already worn in some slot.
        static bool IsWornBase(RunData run, ItemDef item)
        {
            if (item == null) return false;
            foreach (var id in run.gear)
            {
                var worn = Equipment.Find(id);
                if (worn != null && worn.id.Split('+')[0] == item.id) return true;
            }
            return false;
        }

        static ItemDef PickNewExcluding(List<ItemDef> taken, RunData run, List<string> targeted,
            Rarity rarity, Random rng)
        {
            var choices = Equipment.Pool(rarity, run.classId);
            choices.RemoveAll(item => taken.Contains(item) || run.gear.Any(id =>
            {
                var worn = Equipment.Find(id);
                return worn != null && worn.id.Split('+')[0] == item.id;
            }));
            // If no alternative exists at this rarity, fall back to a normal roll.
            return choices.Count == 0 ? PickNew(taken, rarity, run.classId, rng) : choices[rng.Next(choices.Count)];
        }

        // Each star costs more than the last. upgraded is the item as it will be.
        static int UpgradePrice(ItemDef upgraded)
        {
            int percent = upgraded.stars >= 3 ? 130 : upgraded.stars == 2 ? 90 : 60;
            return BasePrice(upgraded.rarity) * percent / 100;
        }

        // Legendary odds per roll, in tenths of a percent. None before lap 12, then +0.3% a lap,
        // capped at 15% (reached on lap 61). At 3 fresh shop slots a lap that is about 0.4
        // legendaries by lap 20.
        public const int LegendaryFirstLap = 12;
        const int LegendaryPerLap = 3;      // tenths of a percent
        const int LegendaryCap = 150;       // tenths of a percent

        public static int LegendaryChance(int lap) =>
            Math.Min(LegendaryCap, Math.Max(0, (lap - (LegendaryFirstLap - 1)) * LegendaryPerLap));

        // Rare or better, for guaranteed finds (black market, elite fights, lucky stops).
        // Odds are out of 1000, like RollRarity.
        public static Rarity RollBetter(int lap, Random rng)
        {
            int legendary = LegendaryChance(lap);
            int epic = Math.Min(350, 150 + 30 * (lap - 1));
            int roll = rng.Next(1000);
            return roll < legendary ? Rarity.Legendary : roll < legendary + epic ? Rarity.Epic : Rarity.Rare;
        }

        // Better items turn up more often on later laps. Odds are out of 1000 (tenths of a percent).
        static Rarity RollRarity(int lap, Random rng)
        {
            int legendary = LegendaryChance(lap);
            int epic = Math.Min(180, 30 + 20 * (lap - 1));
            int rare = Math.Min(300, 100 + 40 * (lap - 1));
            int uncommon = Math.Min(350, 280 + 20 * (lap - 1));
            int roll = rng.Next(1000);
            if (roll < legendary) return Rarity.Legendary;
            if (roll < legendary + epic) return Rarity.Epic;
            if (roll < legendary + epic + rare) return Rarity.Rare;
            return roll < legendary + epic + rare + uncommon ? Rarity.Uncommon : Rarity.Common;
        }

        // A random worn item that can still gain a star, or null if there is none.
        static string PickUpgrade(RunData run, Random rng)
        {
            if (run.loot.Count == 0) return null;

            var choices = new List<string>();
            foreach (var id in run.gear)
            {
                var item = Equipment.Find(id);
                if (item != null && item.stars < GearPulls.MaxStars && !Equipment.IsSoulboundSlot(run, item.slot))
                    choices.Add(id);
            }
            return choices.Count == 0 ? null : choices[rng.Next(choices.Count)];
        }

        // An item of this rarity that isn't already on the shelf.
        static ItemDef PickNew(List<ItemDef> taken, Rarity rarity, string classId, Random rng)
        {
            var choices = Equipment.Pool(rarity, classId);
            choices.RemoveAll(taken.Contains);
            return choices[rng.Next(choices.Count)];
        }

        public static bool IsStale(RunData run, ShopOffer offer)
        {
            if (run == null || offer == null || string.IsNullOrEmpty(offer.upgradeFrom)) return false;
            var item = Equipment.Find(offer.itemId);
            return item == null || run.gear == null || run.gear[(int)item.slot] != offer.upgradeFrom;
        }

        public static bool CanBuy(SaveData save, int index)
        {
            if (save?.run?.shopOffers == null || index < 0 || index >= save.run.shopOffers.Count) return false;
            var run = save.run;
            var offer = run.shopOffers[index];
            return offer != null && !offer.sold && Equipment.Find(offer.itemId) != null &&
                run.gold >= offer.price && !IsStale(run, offer);
        }

        // Bought gear is put on straight away and lasts for this run.
        public static bool Buy(SaveData save, int index)
        {
            if (!CanBuy(save, index)) return false;
            var run = save.run;
            var offer = run.shopOffers[index];
            var item = Equipment.Find(offer.itemId);
            bool upgrade = !string.IsNullOrEmpty(offer.upgradeFrom);
            run.gold -= offer.price;
            offer.sold = true;
            run.shopCommitted = true;
            int level = offer.itemLevel;
            if (upgrade) Equipment.RemoveLoot(run, offer.upgradeFrom);
            Equipment.Wear(run, item, level);
            Equipment.AddLoot(run, item.id, level);
            return true;
        }

        public static int PotionHeal(RunData run) => run == null || run.hero == null
            ? 0 : Equipment.Healing(run, run.hero.maxHp / 2);

        public static int PotionPercent(RunData run)
        {
            if (run?.hero == null || run.hero.maxHp <= 0) return 0;
            return Math.Min(100, (int)Math.Round(PotionHeal(run) * 100.0 / run.hero.maxHp, MidpointRounding.AwayFromZero));
        }

        public static bool CanBuyPotion(RunData run) => run != null && !run.potionSold && run.gold >= PotionCost(run);

        public static int BuyPotion(RunData run)
        {
            int cost = PotionCost(run);
            if (run == null || run.potionSold || run.gold < cost) return 0;
            run.gold -= cost;
            run.potionSold = true;
            return RunRules.Heal(run, run.hero.maxHp / 2);
        }

    }
}
