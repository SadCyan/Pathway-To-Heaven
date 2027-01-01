using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RogueBoard
{
    public enum LoadoutMode { Equipment, RunStats, MetaStats }

    public class LoadoutEntry
    {
        public ItemDef item;
        public bool soulbound;
        public int itemLevel = 1;
        public int smithLevel = 1;
        public bool canUpgrade;
    }

    // Shared hero-and-worn-gear presentation for editing and read-only stats screens.
    public static class LoadoutView
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color Empty = new Color(0.22f, 0.2f, 0.32f);
        const float WornSize = 170f, WornX = 400f, FirstRow = -180f, RowStep = 190f;

        static readonly (Slot slot, int side, int row)[] Places =
        {
            (Slot.MainHand, -1, 0), (Slot.OffHand, -1, 1), (Slot.Jewelry, -1, 2),
            (Slot.Helmet, 1, 0), (Slot.Body, 1, 1), (Slot.Trinket, 1, 2)
        };

        public static void BuildWorn(RectTransform parent, LoadoutEntry[] worn, Action<Slot> onSlotTap,
            LoadoutMode mode, bool showUpgradeArrows, string classId = null)
        {
            ItemIcons.Picture(parent, ItemIcons.Load("Characters/Hero") != null ? "Characters/Hero" : "Icons/HeroFigure",
                Top, new Vector2(0, -120), 460);

            int total = 0;
            foreach (var (slot, side, row) in Places)
            {
                var entry = worn[(int)slot];
                int level = entry != null ? Math.Max(1, entry.smithLevel) : 1;
                total += level;
                bool locked = Equipment.SlotBlocked(classId, slot);
                UnityAction open = () => { if (!locked) onSlotTap?.Invoke(slot); };
                Button tile;
                if (entry != null && entry.item != null && !locked)
                    tile = ItemIcons.Tile(parent, Middle, Vector2.zero, WornSize, entry.item, entry.soulbound, open);
                else
                {
                    tile = UIFactory.Button(parent, Middle, Vector2.zero, new Vector2(WornSize, WornSize), "", open);
                    UIFactory.Rounded(tile.image, Empty);
                    var emptyIcon = ItemIcons.SlotIcon(tile.transform, Middle, Vector2.zero, WornSize * 0.6f, slot);
                    emptyIcon.color = new Color(1f, 1f, 1f, 0.18f);
                    var placeholder = emptyIcon.GetComponentInChildren<Text>();
                    if (placeholder != null) placeholder.color = new Color(1f, 1f, 1f, 0.18f);
                }
                if (locked)
                {
                    tile.interactable = false;
                    tile.image.color *= new Color(0.55f, 0.55f, 0.55f, 1f);
                    if (mode == LoadoutMode.Equipment)
                        ItemIcons.Tag(tile.transform, "NO OFF-HAND", new Vector2(0.5f, 0f), new Vector2(0, -30), 16);
                }

                var rect = (RectTransform)tile.transform;
                rect.anchorMin = rect.anchorMax = Top;
                rect.pivot = Middle;
                rect.anchoredPosition = new Vector2(side * WornX, FirstRow - row * RowStep);

                if (mode == LoadoutMode.Equipment)
                {
                    // Keep the equipment tiles compact: show only the level in the gap
                    // toward the hero, on the inward-facing side of each slot.
                    var levelTag = ItemIcons.Tag(tile.transform, $"Lv.{level}",
                        side < 0 ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f),
                        new Vector2(side < 0 ? 95f : -95f, 0f), 25);
                    levelTag.rectTransform.sizeDelta = new Vector2(90f, 44f);
                    levelTag.alignment = side < 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
                }
                else
                {
                    // Smithing level labels are not shown in the run and meta views; the bonus still applies.
                    if (entry != null && entry.item != null)
                        ItemIcons.Tag(tile.transform, $"Lv.{Math.Max(1, entry.itemLevel)}", new Vector2(0.5f, 0f), new Vector2(0, 46), 23);
                }

                if (showUpgradeArrows && entry != null && entry.canUpgrade)
                    ItemIcons.Picture(tile.transform, "Icons/UpArrow", new Vector2(1f, 0.5f), new Vector2(30, 0), 60);
            }

            UIFactory.Label(parent, Top, new Vector2(0, -650), new Vector2(600, 60), 44).text = $"Smithing Level: {total}";
        }
    }
}
