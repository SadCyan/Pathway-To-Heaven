using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Compact landscape tray: one white-framed buff group and one red-framed debuff group.
    public sealed class BuffsPanel
    {
        public const int MaxSlots = 8;
        const float IconSize = 64f, TileSize = 68f, GroupPadding = 5f, GroupGap = 8f;
        const float FadeTime = 0.15f;
        static readonly Color BuffOutline = Color.white;
        static readonly Color DebuffOutline = new Color(0.75f, 0.12f, 0.16f);
        static readonly Color TileFill = new Color(0.05f, 0.06f, 0.12f, 0.82f);

        readonly List<ActiveEffect> currentEffects = new List<ActiveEffect>();
        public IReadOnlyList<ActiveEffect> Current => currentEffects;
        readonly RectTransform root, buffGroup, debuffGroup;
        readonly RectTransform homeParent;
        readonly Vector2 homeAnchor, homePosition;
        readonly Tile[] tiles = new Tile[MaxSlots];

        sealed class Tile
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image icon;
            public Text glyph, value;
            public float alpha, target;
        }

        public static List<ActiveEffect> StatusOrder(IReadOnlyList<ActiveEffect> effects)
        {
            var ordered = new List<ActiveEffect>();
            if (effects == null) return ordered;
            foreach (var e in effects)
                if (e.id != EffectsRegistry.Shield && EffectsRegistry.Find(e.id) is EffectDef d && d.kind == EffectKind.Buff)
                    ordered.Add(e);
            foreach (var e in effects)
                if (EffectsRegistry.Find(e.id) is EffectDef d && d.kind == EffectKind.Debuff)
                    ordered.Add(e);
            return ordered;
        }

        public BuffsPanel(RectTransform parent, Vector2 anchor, Vector2 position)
        {
            homeParent = parent;
            homeAnchor = anchor;
            homePosition = position;
            root = UIFactory.Rect(parent, "BuffsPanel", anchor, position, new Vector2(600f, 0f));
            buffGroup = BuildGroup("Buffs", BuffOutline);
            debuffGroup = BuildGroup("Debuffs", DebuffOutline);
            for (int i = 0; i < MaxSlots; i++) tiles[i] = BuildTile(i);
        }

        RectTransform BuildGroup(string name, Color outline)
        {
            var group = UIFactory.Box(root, name, new Vector2(0f, 1f), Vector2.zero,
                new Vector2(TileSize + GroupPadding * 2f, TileSize + GroupPadding * 2f), outline).rectTransform;
            var fill = UIFactory.Box(group, "Fill", new Vector2(0f, 0f), new Vector2(2f, 2f),
                new Vector2(TileSize + 2f, TileSize + 2f), TileFill);
            fill.raycastTarget = false;
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.offsetMin = new Vector2(2f, 2f);
            fill.rectTransform.offsetMax = new Vector2(-2f, -2f);
            group.GetComponent<Image>().raycastTarget = false;
            return group;
        }

        Tile BuildTile(int index)
        {
            var tile = new Tile();
            tile.rect = UIFactory.Rect(root, "Effect" + index, new Vector2(0f, 1f), Vector2.zero,
                new Vector2(TileSize, TileSize));
            tile.group = UIFactory.Ensure<CanvasGroup>(tile.rect);
            tile.group.alpha = 0f;
            tile.icon = UIFactory.Box(tile.rect, "Icon", Middle, Vector2.zero, new Vector2(IconSize, IconSize), Color.white);
            tile.icon.preserveAspect = true;
            tile.glyph = UIFactory.Label(tile.rect, Middle, Vector2.zero, new Vector2(IconSize, IconSize), 22, "Glyph");
            tile.value = UIFactory.Label(tile.rect, new Vector2(1f, 0f), new Vector2(-2f, 2f),
                new Vector2(26f, 25f), 19, "Counter");
            tile.value.alignment = TextAnchor.LowerRight;
            tile.value.color = Color.white;
            foreach (var graphic in new Graphic[] { tile.icon, tile.glyph, tile.value }) graphic.raycastTarget = false;
            return tile;
        }

        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public void SetCombatAnchor(RectTransform landscapeFrame, float groundLift, bool active)
        {
            if (root == null) return;
            if (active && landscapeFrame != null)
            {
                if (root.parent != landscapeFrame) root.SetParent(landscapeFrame, false);
                root.anchorMin = root.anchorMax = new Vector2(0f, 0f);
                root.pivot = new Vector2(0f, 1f);
                root.anchoredPosition = new Vector2(16f, groundLift * 0.98f);
                root.SetAsLastSibling();
            }
            else if (homeParent != null)
            {
                if (root.parent != homeParent) root.SetParent(homeParent, false);
                root.anchorMin = root.anchorMax = homeAnchor;
                root.pivot = Middle;
                root.anchoredPosition = homePosition;
            }
        }

        public void Show(List<ActiveEffect> effects)
        {
            currentEffects.Clear();
            if (effects != null) currentEffects.AddRange(effects);
            var buffs = new List<ActiveEffect>();
            var debuffs = new List<ActiveEffect>();
            foreach (var effect in effects ?? new List<ActiveEffect>())
            {
                if (effect.id == EffectsRegistry.Shield) continue;
                var def = EffectsRegistry.Find(effect.id);
                if (def == null) continue;
                if (def.kind == EffectKind.Buff) buffs.Add(effect);
                else debuffs.Add(effect);
            }

            PositionGroup(buffGroup, buffs.Count, 0f);
            PositionGroup(debuffGroup, debuffs.Count, buffs.Count > 0 ? TileSize + GroupPadding * 2f + GroupGap : 0f);
            int index = 0;
            BindGroup(buffs, ref index, 0f);
            BindGroup(debuffs, ref index, TileSize + GroupPadding * 2f + GroupGap);
            for (; index < MaxSlots; index++) tiles[index].target = 0f;
        }

        void PositionGroup(RectTransform group, int count, float y)
        {
            group.gameObject.SetActive(count > 0);
            if (count <= 0) return;
            group.anchoredPosition = new Vector2(0f, -y);
            group.sizeDelta = new Vector2(count * TileSize + GroupPadding * 2f, TileSize + GroupPadding * 2f);
        }

        void BindGroup(List<ActiveEffect> effects, ref int index, float y)
        {
            for (int i = 0; i < effects.Count && index < MaxSlots; i++, index++)
            {
                var tile = tiles[index];
                var def = EffectsRegistry.Find(effects[i].id);
                tile.rect.anchoredPosition = new Vector2(GroupPadding + i * TileSize, -y - GroupPadding);
                tile.icon.sprite = def.icon;
                tile.icon.color = def.icon != null ? Color.white : def.iconColor;
                tile.glyph.text = def.icon != null ? "" : def.glyph;
                tile.value.text = effects[i].Number > 0 ? effects[i].Number.ToString() : "";
                tile.target = 1f;
            }
        }

        public void Tick(float deltaTime)
        {
            float step = deltaTime / FadeTime;
            foreach (var tile in tiles)
            {
                tile.alpha = Mathf.MoveTowards(tile.alpha, tile.target, step);
                tile.group.alpha = tile.alpha;
                bool active = tile.alpha > 0f;
                if (tile.rect.gameObject.activeSelf != active) tile.rect.gameObject.SetActive(active);
            }
        }
    }
}
