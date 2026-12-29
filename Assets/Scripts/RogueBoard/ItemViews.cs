using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RogueBoard
{
    // Shared pieces for every screen that shows items.
    public static class ItemViews
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static Color RarityColor(Rarity rarity) =>
            rarity == Rarity.Legendary ? new Color(0.7f, 0.45f, 0.05f)
            : rarity == Rarity.Epic ? new Color(0.45f, 0.2f, 0.65f)
            : rarity == Rarity.Rare ? new Color(0.15f, 0.4f, 0.85f)
            : rarity == Rarity.Uncommon ? new Color(0.15f, 0.5f, 0.25f)
            : new Color(0.35f, 0.4f, 0.5f);

        public static Button Card(Transform parent, Vector2 position, Vector2 size, string caption,
            Color color, bool soulbound, UnityAction onClick)
        {
            var button = UIFactory.Button(parent, Middle, position, size, caption, onClick);
            button.image.color = color;
            button.GetComponentInChildren<Text>().fontSize = 30;
            if (soulbound) SoulboundMark(button.transform);
            return button;
        }

        // A small purple "s" with a thin black outline in the bottom right corner.
        public static void SoulboundMark(Transform card)
        {
            var mark = UIFactory.Label(card, new Vector2(1f, 0f), new Vector2(-8, 2), new Vector2(40, 48), 40);
            mark.text = "s";
            mark.fontStyle = FontStyle.Bold;
            mark.color = new Color(0.72f, 0.3f, 1f);
            var outline = mark.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        // A colored letter in the bottom left corner of items only some classes can use.
        public static void AffinityMark(Transform card, ItemDef item)
        {
            if (item == null || item.affinity == Affinity.None) return;
            var mark = UIFactory.Label(card, Vector2.zero, new Vector2(8, 2), new Vector2(40, 48), 36);
            mark.text = item.affinity == Affinity.Strength ? "S" : item.affinity == Affinity.Agility ? "A" : "I";
            mark.fontStyle = FontStyle.Bold;
            mark.color = item.affinity == Affinity.Strength ? new Color(1f, 0.2f, 0.2f)
                : item.affinity == Affinity.Agility ? new Color(0.25f, 0.95f, 0.3f)
                : new Color(0.25f, 0.65f, 1f);
            var outline = mark.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        // A scrolling grid of cards filling the parent, inset by the given margins.
        public static RectTransform ScrollGrid(RectTransform parent, float topMargin, float bottomMargin, int columns,
            Vector2? cell = null)
        {
            var view = UIFactory.Rect(parent, "Viewport", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(view);
            view.offsetMin = new Vector2(0, bottomMargin);
            view.offsetMax = new Vector2(0, -topMargin);
            view.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.3f);
            view.gameObject.AddComponent<RectMask2D>();

            var content = UIFactory.Rect(view, "Content", Top, Vector2.zero, Vector2.zero);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = Vector2.one;
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = cell ?? new Vector2(320, 200);
            grid.spacing = new Vector2(15, 15);
            grid.padding = new RectOffset(0, 0, 15, 15);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            grid.childAlignment = TextAnchor.UpperCenter;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.horizontal = false;
            return content;
        }

        // A card for one item inside a ScrollGrid. note adds a last line.
        public static Button ItemCard(RectTransform grid, ItemDef item, bool soulbound, UnityAction onClick,
            string note = null)
        {
            var caption = $"{item.Title}\n{Equipment.SlotName(item.slot)}\n{item.Bonus("\n")}";
            if (note != null) caption += $"\n{note}";
            var card = Card(grid, Vector2.zero, new Vector2(320, 200), caption,
                RarityColor(item.rarity), soulbound, onClick);
            card.GetComponentInChildren<Text>().fontSize = 24;
            AffinityMark(card.transform, item);
            return card;
        }
    }
}
