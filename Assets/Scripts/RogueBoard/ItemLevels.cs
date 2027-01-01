using System;
using System.Collections.Generic;
using System.Globalization;

namespace RogueBoard
{
    // An item as it performs at an item level (and, in a slot, with smithing). Stats are stored
    // in tenths, so 204 means 20.4, which keeps sums and saves exact.
    public class LeveledItem
    {
        public ItemDef item;
        public int level;
        public int health, attack, defense;          // tenths
        public (Stat stat, int value)[] extras;      // tenths of a percent

        public int Get(Stat stat)
        {
            foreach (var extra in extras)
                if (extra.stat == stat) return extra.value;
            return 0;
        }

        public string Bonus(string separator = "  ")
        {
            var parts = new List<string>();
            if (health != 0) parts.Add($"+{Number(health)} HP");
            if (attack != 0) parts.Add($"+{Number(attack)} ATK");
            if (defense != 0) parts.Add($"+{Number(defense)} DEF");
            foreach (var extra in extras) parts.Add(Equipment.DescribeStat(extra.stat, Number(extra.value)));
            return string.Join(separator, parts);
        }

        // At most one decimal, and none when it would be ".0".
        public static string Number(int tenths) => (tenths / 10m).ToString("0.#", CultureInfo.InvariantCulture);
    }

    // Item levels. An item's stats go: stars, then item level, then the slot's smithing.
    public static partial class Equipment
    {
        public const int MaxItemLevel = 777;   // matches the planned number of laps

        public static int ClampLevel(int level) => Math.Max(1, Math.Min(MaxItemLevel, level));

        // The nearest whole number to a value in tenths.
        public static int Whole(int tenths) => (tenths + 5) / 10;

        // Primary stats (HP, attack, defense) gain PrimaryPercentPerLevel% per level above 1, to the
        // nearest tenth (halves round up). Secondary stats do not change with item level, so an
        // upgrade shows up in the main stats rather than spread over many small bonuses.
        public const int PrimaryPercentPerLevel = 4;

        public static LeveledItem AtLevel(ItemDef item, int level)
        {
            if (item == null) return null;
            int lv = ClampLevel(level);
            int Primary(int stat) => (stat * (100 + (lv - 1) * PrimaryPercentPerLevel) + 5) / 10;
            int Secondary(int stat) => stat * 10;   // flat, in tenths

            var extras = new (Stat, int)[item.extras.Length];
            for (int i = 0; i < extras.Length; i++)
                extras[i] = (item.extras[i].stat, Secondary(item.extras[i].value));
            return new LeveledItem
            {
                item = item, level = lv, extras = extras,
                health = Primary(item.health), attack = Primary(item.attack), defense = Primary(item.defense)
            };
        }

        public static LeveledItem Effective(ItemDef item, int level, int[] slotLevels) =>
            Smithing.InSlot(AtLevel(item, level), slotLevels);

        public static int WornLevel(RunData run, Slot slot) =>
            run.gearLevels == null ? 1 : ClampLevel(run.gearLevels[(int)slot]);

        // What this run has on in a slot, or null.
        public static LeveledItem Worn(RunData run, Slot slot) =>
            Effective(Find(run.gear[(int)slot]), WornLevel(run, slot), run.slotLevels);

        // Puts an item on during a run, removing the stats of whatever it replaces.
        public static void Wear(RunData run, ItemDef item, int level)
        {
            var old = Worn(run, item.slot);
            var now = Effective(item, level, run.slotLevels);
            // Replacing the soulbound item frees the slot. It stays in the stash for later runs.
            if (IsSoulboundSlot(run, item.slot)) run.soulboundId = "";
            run.gear[(int)item.slot] = item.id;
            run.gearLevels[(int)item.slot] = now.level;
            Shift(run.hero, old, now);
        }

        // Changes the level of what is worn in a slot.
        public static void SetLevel(RunData run, Slot slot, int level)
        {
            var old = Worn(run, slot);
            if (old == null) return;
            run.gearLevels[(int)slot] = ClampLevel(level);
            Shift(run.hero, old, Worn(run, slot));
        }

        // Moves the hero's primary stats from one item to another. Secondary stats are added up
        // when they are needed, so they need nothing here.
        static void Shift(HeroStats hero, LeveledItem old, LeveledItem now)
        {
            int health = Whole(now.health) - Whole(old?.health ?? 0);
            hero.maxHp += health;
            hero.hp = Math.Max(1, Math.Min(hero.maxHp, hero.hp + health));
            hero.attack += Whole(now.attack) - Whole(old?.attack ?? 0);
            hero.defense += Whole(now.defense) - Whole(old?.defense ?? 0);
        }

        // Loot and its levels are two lists that must stay in step, so only change them here.
        public static void AddLoot(RunData run, string id, int level)
        {
            run.loot.Add(id);
            run.lootLevels.Add(ClampLevel(level));
        }

        public static void RemoveLoot(RunData run, string id)
        {
            int index = run.loot.IndexOf(id);
            if (index < 0) return;
            run.loot.RemoveAt(index);
            if (index < run.lootLevels.Count) run.lootLevels.RemoveAt(index);
        }

        // Fills in levels for a run saved before items had them.
        public static void Normalize(RunData run)
        {
            if (run.gearLevels == null || run.gearLevels.Length != SlotCount) run.gearLevels = new int[SlotCount];
            if (run.bonusStats == null || run.bonusStats.Length != StatCount)
            {
                var old = run.bonusStats ?? new int[0];
                run.bonusStats = new int[StatCount];
                Array.Copy(old, run.bonusStats, Math.Min(old.Length, run.bonusStats.Length));
            }
            var soulbound = Find(run.soulboundId);
            for (int i = 0; i < SlotCount; i++)
            {
                if (run.gearLevels[i] >= 1) run.gearLevels[i] = ClampLevel(run.gearLevels[i]);
                else if (!string.IsNullOrEmpty(run.gear[i]))
                {
                    run.gearLevels[i] = 1;   // old runs began at lap 1
                    // The soulbound item follows the lap, and the hero's stats have to catch up.
                    if (run.active && soulbound != null && (int)soulbound.slot == i) SetLevel(run, (Slot)i, run.lap);
                }
            }

            if (run.lootLevels == null) run.lootLevels = new List<int>();
            while (run.lootLevels.Count < run.loot.Count) run.lootLevels.Add(ClampLevel(run.lap));
            while (run.lootLevels.Count > run.loot.Count) run.lootLevels.RemoveAt(run.lootLevels.Count - 1);

            run.rewardLevel = ClampLevel(run.rewardLevel < 1 ? run.lap : run.rewardLevel);

            foreach (var offer in run.shopOffers)
            {
                if (offer.itemLevel >= 1) offer.itemLevel = ClampLevel(offer.itemLevel);
                else
                {
                    var item = Find(offer.itemId);
                    bool upgrade = item != null && !string.IsNullOrEmpty(offer.upgradeFrom);
                    offer.itemLevel = upgrade ? WornLevel(run, item.slot) : ClampLevel(run.lap);
                }
            }
        }
    }
}
