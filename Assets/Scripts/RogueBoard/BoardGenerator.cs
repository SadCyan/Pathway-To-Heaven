using System.Collections.Generic;

namespace RogueBoard
{
    // 11 spaces per edge counting both corners: 40 in all, corners at 0, 10, 20 and 30.
    public static class BoardGenerator
    {
        public const int Size = SideLength * 4;
        public const int ShopIndex = SideLength * 2;
        public const int SideLength = 10;   // steps from one corner to the next

        // How many of each go into the 36 non-corner spaces. Must add up to 36.
        const int Battles = 16;
        const int Chances = 11;
        const int Boosts = 9;

        public static SpaceType[] Generate(int seed, int lap)
        {
            var bag = new List<SpaceType>();
            for (int i = 0; i < Battles; i++) bag.Add(SpaceType.Battle);
            for (int i = 0; i < Chances; i++) bag.Add(SpaceType.Chance);
            for (int i = 0; i < Boosts; i++) bag.Add(SpaceType.StatBoost);

            // Shuffle. The same seed and lap always give the same board.
            var rng = new System.Random(unchecked(seed + lap * 7919));
            for (int i = bag.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (bag[i], bag[j]) = (bag[j], bag[i]);
            }

            var board = new SpaceType[Size];
            board[0] = SpaceType.Start;
            board[SideLength] = SpaceType.Rest;
            board[SideLength * 2] = SpaceType.Shop;
            board[SideLength * 3] = SpaceType.Treasure;

            int next = 0;
            for (int i = 0; i < Size; i++)
                if (i % SideLength != 0) board[i] = bag[next++];

            return board;
        }
    }
}
