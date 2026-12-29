using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RogueBoard
{
    // Square item tiles. Art for one item goes in Resources/Items/<item id>.png; without it
    // the tile shows the icon for its slot from Resources/Icons.
    public static class ItemIcons
    {
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        static Sprite fallbackCoin, fallbackPotion;

        public static Sprite Load(string path)
        {
            if (Cache.TryGetValue(path, out var cached) && cached != null) return cached;

            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                var texture = Resources.Load<Texture2D>(path);
                if (texture != null)
                    sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Middle);
            }
            Cache[path] = sprite;
            return sprite;
        }

        // A picture that doesn't block taps. Nothing is drawn if the file is missing.
        public static Image Picture(Transform parent, string path, Vector2 anchor, Vector2 position, float size)
        {
            var image = UIFactory.Rect(parent, "Picture", anchor, position, new Vector2(size, size))
                .gameObject.AddComponent<Image>();
            image.sprite = Load(path);
            image.enabled = image.sprite != null;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }


        // Agility off hands look like a knife, Intellect ones like a book and Intellect main
        // hands like a staff. Everything else uses the plain icon for its slot.
        public static string SlotIconPath(ItemDef item)
        {
            if (item == null) return "Icons/" + Slot.MainHand;
            if (item.slot == Slot.MainHand && item.affinity == Affinity.Intellect) return "Icons/Staff";
            if (item.slot == Slot.OffHand && item.affinity == Affinity.Agility) return "Icons/OffHandAgility";
            if (item.slot == Slot.OffHand && item.affinity == Affinity.Intellect) return "Icons/OffHandIntellect";
            return "Icons/" + item.slot;
        }

        public static Image SlotIcon(Transform parent, Vector2 anchor, Vector2 pos, float size, ItemDef item) =>
            PictureOrFallback(parent, SlotIconPath(item), anchor, pos, size,
                item == null ? "?" : Equipment.SlotName(item.slot).Substring(0, 1));

        public static Image SlotIcon(Transform parent, Vector2 anchor, Vector2 pos, float size, Slot slot) =>
            PictureOrFallback(parent, "Icons/" + slot, anchor, pos, size,
                Equipment.SlotName(slot).Substring(0, 1));

        public static Image Coin(Transform parent, Vector2 anchor, Vector2 pos, float size) =>
            PictureOrFallback(parent, "Icons/Gold", anchor, pos, size, "G", new Color(1f, 0.78f, 0.12f));

        public static Image Potion(Transform parent, Vector2 anchor, Vector2 pos, float size) =>
            PictureOrFallback(parent, "Icons/Potion", anchor, pos, size, "P", new Color(0.35f, 0.8f, 0.55f));

        static Image PictureOrFallback(Transform parent, string path, Vector2 anchor, Vector2 pos, float size,
            string fallback, Color? tint = null)
        {
            var image = UIFactory.Box(parent, "Icon_" + path.Replace('/', '_'), pos, new Vector2(size, size),
                new Color(0.12f, 0.1f, 0.18f, 0.95f));
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = anchor;
            image.raycastTarget = false;
            var sprite = Load(path);
            if (sprite != null)
            {
                image.sprite = sprite;
                image.type = Image.Type.Simple;
                image.preserveAspect = true;
                image.color = Color.white;
                return image;
            }
            if (path == "Icons/Gold" || path == "Icons/Potion")
            {
                image.sprite = Placeholder(path == "Icons/Gold");
                image.type = Image.Type.Simple;
                image.color = Color.white;
                return image;
            }
            UIFactory.Rounded(image, tint ?? new Color(0.28f, 0.28f, 0.34f, 1f));
            var label = UIFactory.Label(image.transform, Middle, Vector2.zero, new Vector2(size, size),
                Mathf.Max(18, (int)(size * 0.55f)));
            label.text = fallback;
            label.fontStyle = FontStyle.Bold;
            return image;
        }

        static Sprite Placeholder(bool coin)
        {
            if (coin && fallbackCoin != null) return fallbackCoin;
            if (!coin && fallbackPotion != null) return fallbackPotion;
            const int side = 128;
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[side * side];
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    bool fill = false;
                    Color32 color = new Color32(0, 0, 0, 0);
                    if (coin)
                    {
                        float dx = x - 64, dy = y - 64;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        if (r <= 54) { fill = true; color = r > 48 ? new Color32(105, 66, 17, 255) : new Color32(242, 184, 49, 255); }
                        if (r > 34 && r < 38) color = new Color32(179, 116, 24, 255);
                    }
                    else
                    {
                        bool neck = x >= 49 && x <= 79 && y >= 96 && y <= 116;
                        bool body = x >= 31 && x <= 97 && y >= 15 && y <= 101;
                        bool inside = x >= 37 && x <= 91 && y >= 21 && y <= 95;
                        if (neck || body) { fill = true; color = new Color32(211, 235, 218, 255); }
                        if (inside) color = new Color32(58, 166, 113, 255);
                        if (x >= 44 && x <= 84 && y >= 103 && y <= 110) color = new Color32(124, 76, 143, 255);
                    }
                    if (fill) pixels[y * side + x] = color;
                }
            texture.SetPixels32(pixels);
            texture.Apply();
            var sprite = Sprite.Create(texture, new Rect(0, 0, side, side), Middle, 100f);
            if (coin) fallbackCoin = sprite; else fallbackPotion = sprite;
            return sprite;
        }

        // Rarity color, icon, stars, and the soulbound and class marks.
        public static Button Tile(Transform parent, Vector2 anchor, Vector2 position, float size, ItemDef item,
            bool soulbound, UnityAction onClick)
        {
            var button = UIFactory.Button(parent, anchor, position, new Vector2(size, size), "", onClick);
            UIFactory.Rounded(button.image, ItemViews.RarityColor(item.rarity));

            string itemArt = "Items/" + item.id.Split('+')[0];
            bool hasItemArt = Load(itemArt) != null;
            if (hasItemArt) Picture(button.transform, itemArt, Middle, new Vector2(0, -4), size * 0.68f);
            else SlotIcon(button.transform, Middle, new Vector2(0, -4), size * 0.68f, item);
            // Slot fallback art already identifies the slot; only item-specific art gets a badge.
            if (hasItemArt) SlotIcon(button.transform, new Vector2(1f, 1f), new Vector2(-6, -6), size * 0.24f, item);

            if (item.stars > 0)
                Tag(button.transform, new string('*', item.stars), new Vector2(1f, 1f), new Vector2(-8, -2), 40)
                    .color = new Color(1f, 0.9f, 0.2f);

            ItemViews.AffinityMark(button.transform, item);
            if (soulbound) ItemViews.SoulboundMark(button.transform);
            return button;
        }

        public static Text Tag(Transform parent, string words, Vector2 anchor, Vector2 position, int fontSize)
        {
            var text = UIFactory.Label(parent, anchor, position, new Vector2(130, 44), fontSize);
            // Never wrap: a second line would be cut off and "Lv.10" would read "Lv.1".
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.alignment = anchor.x > 0.7f ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
            text.fontStyle = FontStyle.Bold;
            text.text = words;
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);
            return text;
        }
    }
}
