using System;
using System.Collections.Generic;

namespace RogueBoard
{
    public class PullResult
    {
        public ItemDef item;       // as now owned, with its stars
        public bool isNew, starredUp, refunded;
    }

    // Permanent gear: bought with essence between runs, and starred up with duplicates.
    public static class GearPulls
    {
        public const int Cost = 20;
        public const int MaxStars = 3;

        // Duplicates needed for the 1st, 2nd and 3rd star, by Rarity.
        static readonly int[][] Dupes =
        {
            new[] { 1, 2, 3 },   // Common
            new[] { 1, 2, 3 },   // Uncommon
            new[] { 1, 2, 3 },   // Rare
            new[] { 1, 2, 2 },   // Epic
            new[] { 1, 1, 1 }    // Legendary
        };

        // Chances out of 1000, by Rarity.
        static readonly int[] Odds = { 850, 110, 30, 9, 1 };

        public static int Needed(Rarity rarity, int stars) => stars >= MaxStars ? 0 : Dupes[(int)rarity][stars];

        public static OwnedGear Owned(MetaData meta, string baseId) => meta.owned.Find(g => g.id == baseId);

        // The id of an owned item with its stars, as worn in a run.
        public static string StarredId(OwnedGear gear) => gear.stars > 0 ? $"{gear.id}+{gear.stars}" : gear.id;

        static Rarity RollRarity(Random rng)
        {
            int roll = rng.Next(1000);
            for (int i = 0; i < Odds.Length; i++)
            {
                if (roll < Odds[i]) return (Rarity)i;
                roll -= Odds[i];
            }
            return Rarity.Common;
        }

        // Affinity.None pulls generic gear. Returns null if the player can't pay.
        public static PullResult Pull(MetaData meta, Affinity affinity, Random rng)
        {
            if (meta.essence < Cost) return null;
            meta.essence -= Cost;

            var rarity = RollRarity(rng);
            var pool = Equipment.Pool(rarity, affinity, meta.activeClass);
            // Maxed items drop out, so duplicates keep counting toward something.
            var useful = pool.FindAll(item => (Owned(meta, item.id)?.stars ?? 0) < MaxStars);
            var picks = useful.Count > 0 ? useful : pool;
            var picked = picks[rng.Next(picks.Count)];

            var result = new PullResult();
            var gear = Owned(meta, picked.id);
            if (gear == null)
            {
                gear = new OwnedGear { id = picked.id, level = RunRules.StartLap(meta) };
                meta.owned.Add(gear);
                result.isNew = true;
            }
            else if (gear.stars >= MaxStars)
            {
                meta.essence += Cost;   // everything of this rarity is maxed
                result.refunded = true;
            }
            else if (++gear.dupes >= Needed(picked.rarity, gear.stars))
            {
                gear.stars++;
                gear.dupes = 0;
                result.starredUp = true;
            }
            result.item = Equipment.Find(StarredId(gear));
            return result;
        }
    }
}
