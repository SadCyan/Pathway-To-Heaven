using System;

namespace RogueBoard
{
    // Unwanted gear breaks down into Smithing Stones, which level up the equipment slots.
    // A slot's level multiplies the stats of whatever is worn in it.
    public static class Smithing
    {
        public const int MaxLevel = 20;
        public const int PercentPerLevel = 10;        // HP, attack and defense. PLACEHOLDER numbers
        public const int ExtraPercentPerLevel = 4;    // secondary stats grow more slowly

        // Stones for one copy, by Rarity.
        static readonly int[] Stones = { 1, 3, 8, 25, 80 };

        // Slots start at level 1. Missing data counts as level 1 too.
        public static int Level(int[] levels, int slot) =>
            levels == null || slot >= levels.Length ? 1 : Math.Max(1, levels[slot]);

        public static int BonusPercent(int level) => (level - 1) * PercentPerLevel;

        public static int ExtraPercent(int level) => (level - 1) * ExtraPercentPerLevel;

        public static int Cost(int level) => 5 * level;

        public static bool CanUpgrade(MetaData meta, int slot)
        {
            int level = Level(meta.slotLevels, slot);
            return level < MaxLevel && meta.smithingStones >= Cost(level);
        }

        public static void Upgrade(MetaData meta, int slot)
        {
            if (!CanUpgrade(meta, slot)) return;
            int level = Level(meta.slotLevels, slot);
            meta.smithingStones -= Cost(level);
            meta.slotLevels[slot] = level + 1;
        }

        // Adds the slot's smithing to an item that already has its item level. The bonus itself
        // is a whole number, as before: rounded up for HP, attack and defense, and to the
        // nearest for secondary stats. Values are in tenths.
        public static LeveledItem InSlot(LeveledItem item, int[] levels)
        {
            if (item == null) return null;
            int level = Level(levels, (int)item.item.slot);
            if (level == 1) return item;

            int percent = BonusPercent(level), extraPercent = ExtraPercent(level);
            int Raise(int stat) => stat + (stat * percent + 999) / 1000 * 10;
            var extras = new (Stat, int)[item.extras.Length];
            for (int i = 0; i < extras.Length; i++)
            {
                var (stat, value) = item.extras[i];
                extras[i] = (stat, value + (value * extraPercent + 500) / 1000 * 10);
            }
            return new LeveledItem
            {
                item = item.item, level = item.level, extras = extras,
                health = Raise(item.health), attack = Raise(item.attack), defense = Raise(item.defense)
            };
        }

        // A pulled item gives back every copy that went into it.
        public static int Value(OwnedGear gear)
        {
            var item = Equipment.Find(gear.id);
            int copies = 1 + gear.dupes;
            for (int star = 0; star < gear.stars; star++) copies += GearPulls.Needed(item.rarity, star);
            return Stones[(int)item.rarity] * copies;
        }

        public static int Value(ItemDef soulbound) => Stones[(int)soulbound.rarity] * (1 + soulbound.stars);

        public static void BreakDown(MetaData meta, OwnedGear gear)
        {
            var item = Equipment.Find(gear.id);
            if (item == null || !meta.owned.Remove(gear)) return;
            meta.smithingStones += Value(gear);
            if (meta.loadout[(int)item.slot] == gear.id) meta.loadout[(int)item.slot] = "";
        }

        public static void BreakDownSoulbound(MetaData meta, string id)
        {
            var item = Equipment.Find(id);
            if (item == null || !meta.soulbound.Remove(id)) return;
            meta.smithingStones += Value(item);
            if (meta.carried == id) meta.carried = "";
        }
    }
}
