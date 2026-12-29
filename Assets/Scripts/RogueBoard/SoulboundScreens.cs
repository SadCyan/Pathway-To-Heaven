using System;
using UnityEngine;

namespace RogueBoard
{
    public static class SoulboundScreens
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

        // After a defeat: choose one piece of this run's gear to keep for good.
        public static void Keep(RectTransform parent, SaveData save, Action<string> onPick)
        {
            UIFactory.Label(parent, Top, new Vector2(0, -60), new Vector2(1000, 220), 48).text =
                "DEFEATED\nPick one item to keep.\nIt becomes soulbound.";

            var grid = ItemViews.ScrollGrid(parent, 320, 220, 3);
            UIFactory.Button(parent, Bottom, new Vector2(0, 40), new Vector2(600, 140), "Keep nothing",
                () => onPick(""));
            foreach (var item in Equipment.Keepable(save))
            {
                string id = item.id;
                ItemViews.ItemCard(grid, item, false, () => onPick(id));
            }
        }
    }
}
