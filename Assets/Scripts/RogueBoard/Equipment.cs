using System;
using System.Collections.Generic;

namespace RogueBoard
{
    // The order matters: it is the index into RunData.gear.
    public enum Slot { Helmet, Body, MainHand, OffHand, Jewelry, Trinket }

    public enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

    // None means the generic pool, usable by every class.
    public enum Affinity { None, Strength, Agility, Intellect }

    // Secondary stats. All are percentages.
    public enum Stat
    {
        Dodge, Crit, Lifesteal, DamageReduction, Deflect, ExtraAttack,
        SecondStrike,   // chance of a second attack at 50% damage
        SkillProc, AoeDamage, HealingReceived, ShieldPower,
        Counter,        // chance to strike back when hit
        CritDamage,     // added to the damage of a crit
        Parry,          // chance to stop a hit and riposte
        DotDamage,      // more bleed, poison and burn damage
        Thorns,         // share of an attacker's attack sent back when its hit lands
        Block,          // chance to stop most of a hit
        Cleave,         // chance an attack also strikes every other enemy
        DotCrit,        // special effect: damage over time can crit
        SkillCrit       // special effect: skills that aren't damage over time can crit
    }

    public class ItemDef
    {
        public string id, name;
        public Slot slot;
        public Rarity rarity;
        public Affinity affinity;
        public int health, attack, defense;
        public int stars;

        // The name with one asterisk per star.
        public string Title => stars == 0 ? name : $"{name} {new string('*', stars)}";
        public (Stat stat, int value)[] extras;

        public int Get(Stat stat)
        {
            foreach (var extra in extras)
                if (extra.stat == stat) return extra.value;
            return 0;
        }

        public string Bonus(string separator = "  ")
        {
            var parts = new List<string>();
            if (health != 0) parts.Add($"+{health} HP");
            if (attack != 0) parts.Add($"+{attack} ATK");
            if (defense != 0) parts.Add($"+{defense} DEF");
            foreach (var extra in extras) parts.Add(Describe(extra.stat, extra.value));
            return string.Join(separator, parts);
        }

        static string Describe(Stat stat, int value) => Equipment.DescribeStat(stat, value.ToString());
    }

    // Equip rules. The items themselves are listed in ItemData.cs.
    public static partial class Equipment
    {
        public const int SlotCount = 6;
        public const int StatCount = (int)Stat.SkillCrit + 1;

        // The player-facing name of a secondary stat.
        public static string StatName(Stat stat)
        {
            switch (stat)
            {
                case Stat.Dodge: return "Dodge";
                case Stat.Crit: return "Crit";
                case Stat.Lifesteal: return "Lifesteal";
                case Stat.DamageReduction: return "Dmg Reduction";
                case Stat.Deflect: return "Deflect";
                case Stat.ExtraAttack: return "Extra Attack";
                case Stat.SecondStrike: return "2nd hit";
                case Stat.SkillProc: return "Skill Trigger Chance";
                case Stat.AoeDamage: return "AoE Dmg";
                case Stat.HealingReceived: return "Healing";
                case Stat.Counter: return "Counter";
                case Stat.CritDamage: return "Crit Damage";
                case Stat.Parry: return "Parry";
                case Stat.DotDamage: return "Damage Over Time";
                case Stat.Thorns: return "Thorns";
                case Stat.Block: return "Block";
                case Stat.Cleave: return "Cleave Chance";
                case Stat.DotCrit: return "Damage over time can crit";
                case Stat.SkillCrit: return "Skills can crit";
                default: return "Shield Power";
            }
        }

        // Special effects are on or off, so they are described without a number.
        public static bool IsEffect(Stat stat) => stat == Stat.DotCrit || stat == Stat.SkillCrit;

        public static string DescribeStat(Stat stat, string value) =>
            IsEffect(stat) ? StatName(stat) :
            stat == Stat.SecondStrike ? $"{value}% {StatName(stat)} (50% dmg)" : $"+{value}% {StatName(stat)}";

        // A starred item's id is the base id plus "+1", "+2" or "+3" (its stars), so it saves like any other.
        static readonly Dictionary<string, ItemDef> Upgraded = new Dictionary<string, ItemDef>();

        public static ItemDef Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            var parts = id.Split('+');
            ItemDef found = null;
            foreach (var item in Items)
                if (item.id == parts[0]) found = item;
            if (found == null || parts.Length == 1) return found;

            if (!Upgraded.TryGetValue(id, out var result))
            {
                int tiers = Math.Min(GearPulls.MaxStars, int.Parse(parts[1]));
                var extras = new (Stat, int)[found.extras.Length];
                for (int e = 0; e < extras.Length; e++)
                {
                    var (stat, value) = found.extras[e];
                    extras[e] = (stat, Boost(value, ExtraGrowth, tiers));
                }
                result = new ItemDef
                {
                    id = id, name = found.name, slot = found.slot, affinity = found.affinity,
                    rarity = found.rarity, stars = tiers,
                    health = Boost(found.health, StatGrowth, tiers), attack = Boost(found.attack, StatGrowth, tiers),
                    defense = Boost(found.defense, StatGrowth, tiers), extras = extras
                };
                Upgraded[id] = result;
            }
            return result;
        }

        // Stars never change rarity. A 3-star Common is about as strong as a fresh Rare.
        const double StatGrowth = 1.4, ExtraGrowth = 1.15;   // per star

        // Every star gains at least 1 in each stat the item has.
        static int Boost(int stat, double growth, int tiers) =>
            stat == 0 ? 0 : Math.Max(stat + tiers, (int)(stat * Math.Pow(growth, tiers) + 0.001));

        // The same item with one more star.
        public static string UpgradeId(string id)
        {
            var parts = id.Split('+');
            int tiers = parts.Length > 1 ? int.Parse(parts[1]) : 0;
            return $"{parts[0]}+{tiers + 1}";
        }

        public static string SlotName(Slot slot) =>
            slot == Slot.MainHand ? "Main hand" : slot == Slot.OffHand ? "Off hand" : slot.ToString();

        // A secondary stat added up over everything worn, to the nearest whole percent. Caps are
        // applied in HeroPower, where skills are counted too.
        public static int TotalTenths(RunData run, Stat stat)
        {
            int tenths = 0;
            for (int i = 0; i < SlotCount; i++) tenths += Worn(run, (Slot)i)?.Get(stat) ?? 0;
            return tenths;
        }

        public static int Total(RunData run, Stat stat) => Whole(TotalTenths(run, stat) +
            (run?.bonusStats != null && (int)stat < run.bonusStats.Length ? run.bonusStats[(int)stat] : 0));

        // A heal after the Healing Received bonus.
        public static int Healing(RunData run, int amount) =>
            amount * (100 + HeroPower.Healing(run)) / 100;

        // Some class rules lock an equipment slot regardless of item affinity.
        public static bool SlotBlocked(string classId, Slot slot) =>
            slot == Slot.OffHand && Classes.OrDefault(classId).id == "duelist";

        // Generic items suit everyone; the rest need a class of the same attribute.
        // The Duelist fights without an off-hand item.
        public static bool CanUse(ItemDef item, string classId) =>
            item != null && !SlotBlocked(classId, item.slot) &&
            (item.affinity == Affinity.None || item.affinity == Classes.OrDefault(classId).affinity);

        // Fills in anything missing from older saves, and swaps old item names for new ones.
        public static void Prepare(MetaData meta)
        {
            if (meta.soulbound == null) meta.soulbound = new List<string>();
            if (meta.carried == null) meta.carried = "";

            var updated = new List<string>();
            foreach (var id in meta.soulbound)
                if (!updated.Contains(Modern(id))) updated.Add(Modern(id));
            meta.soulbound = updated;
            meta.carried = Modern(meta.carried);

            if (meta.owned == null) meta.owned = new List<OwnedGear>();
            if (meta.loadout == null || meta.loadout.Length != SlotCount) meta.loadout = new string[SlotCount];
            if (meta.slotLevels == null || meta.slotLevels.Length != SlotCount) meta.slotLevels = new int[SlotCount];
            foreach (var gear in meta.owned)
            {
                gear.level = ClampLevel(gear.level);

                // Saves from before duplicate counts were lowered may already hold enough for a star.
                var item = Find(gear.id);
                while (item != null && gear.stars < GearPulls.MaxStars &&
                    gear.dupes >= GearPulls.Needed(item.rarity, gear.stars))
                {
                    gear.dupes -= GearPulls.Needed(item.rarity, gear.stars);
                    gear.stars++;
                }
            }
        }

        static string Modern(string id)
        {
            var parts = id.Split('+');
            if (!Renamed.TryGetValue(parts[0], out var name)) return id;
            return parts.Length > 1 ? $"{name}+{parts[1]}" : name;
        }

        // Gear from this run that can still be chosen. Soulbound items are already safe.
        public static List<ItemDef> Keepable(SaveData save)
        {
            var list = new List<ItemDef>();
            foreach (var id in save.run.loot)
            {
                var item = Find(id);
                if (item != null && !save.meta.soulbound.Contains(id) && !list.Contains(item))
                    list.Add(item);
            }
            return list;
        }

        public static void Keep(SaveData save, string id)
        {
            // An empty id means the player chose to keep nothing.
            if (!string.IsNullOrEmpty(id) && !save.meta.soulbound.Contains(id)) save.meta.soulbound.Add(id);
            save.run.keepPending = false;
        }

        // True while the soulbound item is still worn in this slot. It can be replaced, not upgraded.
        public static bool IsSoulboundSlot(RunData run, Slot slot) => Find(run.soulboundId)?.slot == slot;

        // Base items of a rarity that this class can find.
        public static List<ItemDef> Pool(Rarity rarity, string classId)
        {
            var list = new List<ItemDef>();
            foreach (var item in Items)
                if (item.rarity == rarity && CanUse(item, classId)) list.Add(item);
            return list;
        }

        // Base items of a rarity from one gear pull banner.
        public static List<ItemDef> Pool(Rarity rarity, Affinity affinity, string classId = null)
        {
            var list = new List<ItemDef>();
            foreach (var item in Items)
                if (item.rarity == rarity && item.affinity == affinity &&
                    (classId == null || CanUse(item, classId))) list.Add(item);
            return list;
        }

        // Starts the run in the chosen permanent gear, plus the one soulbound item over its slot,
        // all at the item level of the lap the run starts on.
        public static void Apply(MetaData meta, RunData run, int startLap)
        {
            run.gear = new string[SlotCount];
            run.gearLevels = new int[SlotCount];
            run.soulboundId = "";
            run.slotLevels = (int[])meta.slotLevels.Clone();

            var carried = Find(meta.carried);
            if (carried != null && (!meta.soulbound.Contains(carried.id) || !CanUse(carried, run.classId)))
                carried = null;

            for (int i = 0; i < SlotCount; i++)
            {
                if (carried != null && (int)carried.slot == i) continue;
                var item = Loadout(meta, i);
                if (item != null && CanUse(item, run.classId)) Wear(run, item, startLap);
            }

            if (carried == null) return;
            Wear(run, carried, startLap);
            run.soulboundId = carried.id;
        }

        // The permanent item chosen for a slot, with its stars, or null.
        public static ItemDef Loadout(MetaData meta, int slot)
        {
            var id = meta.loadout[slot];
            if (string.IsNullOrEmpty(id)) return null;
            var gear = GearPulls.Owned(meta, id);
            return gear == null ? null : Find(GearPulls.StarredId(gear));
        }
    }
}
