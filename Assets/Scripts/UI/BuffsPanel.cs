using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The hero's active combat buffs and debuffs, in the top left. Buffs have a white outline and
    // debuffs a dark red one, with a gap between the two groups. Refreshed as each line of a fight plays.
    public sealed class BuffsPanel
    {
        public const int MaxSlots = 8;
        readonly List<ActiveEffect> currentEffects = new List<ActiveEffect>();

        // Returns the last effects list that was shown (may be empty).
        public IReadOnlyList<ActiveEffect> Current => currentEffects;

        // Orders effects the same way this panel does: buffs first (excluding Shield), then debuffs.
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
        const float Width = 210f, TileHeight = 42f, TileGap = 4f, GroupGap = 10f, Icon = 32f;
        const float FadeTime = 0.15f;
        static readonly Color BuffOutline = Color.white;
        static readonly Color DebuffOutline = new Color(0.55f, 0.05f, 0.08f);
        static readonly Color TileFill = new Color(0.1f, 0.08f, 0.16f, 0.9f);

        readonly RectTransform root;
        readonly RectTransform homeParent;
        readonly Vector2 homeAnchor;
        readonly Vector2 homePosition;
        readonly Tile[] tiles = new Tile[MaxSlots];

        sealed class Tile
        {
            public RectTransform rect;
            public CanvasGroup group;
            public Image outline, icon;
            public Text glyph, label, value;
            public string id;     // the effect on show; null while empty
            public float alpha, target;
        }

        public BuffsPanel(RectTransform parent, Vector2 anchor, Vector2 position)
        {
            homeParent = parent as RectTransform;
            homeAnchor = anchor;
            homePosition = position;
            root = UIFactory.Rect(parent, "BuffsPanel", anchor, position, new Vector2(Width, 0f));
            for (int i = 0; i < MaxSlots; i++) tiles[i] = BuildTile(i);
        }

        // Anchors the player's buff/debuff combo tray inside the combat landscape at 2% of the
        // ground height below the top of the ground, or restores its default position when inactive.
        public void SetCombatAnchor(RectTransform landscapeFrame, float groundLift, bool active)
        {
            if (root == null) return;
            if (active && landscapeFrame != null)
            {
                if (root.parent != landscapeFrame) root.SetParent(landscapeFrame, false);
                root.anchorMin = new Vector2(0f, 0f);
                root.anchorMax = new Vector2(0f, 0f);
                root.pivot = new Vector2(0f, 1f);
                float topY = groundLift * 0.98f;
                root.anchoredPosition = new Vector2(16f, topY);
                root.SetAsLastSibling();
            }
            else if (homeParent != null)
            {
                if (root.parent != homeParent) root.SetParent(homeParent, false);
                root.anchorMin = homeAnchor;
                root.anchorMax = homeAnchor;
                root.pivot = new Vector2(0.5f, 0.5f);
                root.anchoredPosition = homePosition;
            }
        }

        Tile BuildTile(int index)
        {
            var tile = new Tile();
            tile.rect = UIFactory.Rect(root, "Buff" + index, new Vector2(0f, 1f), Vector2.zero,
                new Vector2(Width, TileHeight));
            tile.group = UIFactory.Ensure<CanvasGroup>(tile.rect);
            tile.group.alpha = 0f;
            tile.outline = UIFactory.Box(tile.rect, "Outline", new Vector2(0f, 1f), Vector2.zero,
                new Vector2(Width, TileHeight), BuffOutline);
            var fill = UIFactory.Box(tile.outline.transform, "Fill", new Vector2(0f, 1f), new Vector2(2f, -2f),
                new Vector2(Width - 4f, TileHeight - 4f), TileFill);
            tile.icon = UIFactory.Box(fill.transform, "Icon", new Vector2(0f, 0.5f), new Vector2(6f, 0f),
                new Vector2(Icon, Icon), Color.white);
            tile.glyph = UIFactory.Label(tile.icon.transform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(Icon, Icon), 13);
            tile.label = UIFactory.Label(fill.transform, new Vector2(0f, 0.5f), new Vector2(Icon + 14f, 0f),
                new Vector2(Width - Icon - 74f, TileHeight), 20);
            tile.label.alignment = TextAnchor.MiddleLeft;
            tile.value = UIFactory.Label(fill.transform, new Vector2(1f, 0.5f), new Vector2(-8f, 0f),
                new Vector2(56f, TileHeight), 22);
            tile.value.alignment = TextAnchor.MiddleRight;
            // The panel is display only; taps pass through it to the board.
            foreach (var graphic in new Graphic[] { tile.outline, fill, tile.icon, tile.glyph, tile.label, tile.value })
                graphic.raycastTarget = false;
            return tile;
        }

        // Shows the effects active now: buffs first, then debuffs, up to MaxSlots. Null or empty clears it.
        public void Show(List<ActiveEffect> effects)
        {
            currentEffects.Clear();
            if (effects != null) currentEffects.AddRange(effects);
            var ordered = new List<ActiveEffect>();
            if (effects != null)
            {
                foreach (var effect in effects)
                    if (effect.id != EffectsRegistry.Shield &&
                        EffectsRegistry.Find(effect.id) is EffectDef def && def.kind == EffectKind.Buff)
                        ordered.Add(effect);
                foreach (var effect in effects)
                    if (EffectsRegistry.Find(effect.id) is EffectDef def && def.kind == EffectKind.Debuff)
                        ordered.Add(effect);
            }

            int firstDebuff = -1;
            for (int i = 0; i < ordered.Count; i++)
                if (EffectsRegistry.Find(ordered[i].id).kind == EffectKind.Debuff) { firstDebuff = i; break; }
            bool separate = firstDebuff > 0;

            for (int i = 0; i < MaxSlots; i++)
            {
                var tile = tiles[i];
                if (i >= ordered.Count)
                {
                    tile.target = 0f;   // fades out and stays where it was
                    continue;
                }
                Bind(tile, ordered[i]);
                tile.target = 1f;
                float y = i * (TileHeight + TileGap) + (separate && i >= firstDebuff ? GroupGap : 0f);
                tile.rect.anchoredPosition = new Vector2(0f, -y);
            }
        }

        void Bind(Tile tile, ActiveEffect effect)
        {
            var def = EffectsRegistry.Find(effect.id);
            tile.id = effect.id;
            bool debuff = def.kind == EffectKind.Debuff;
            tile.outline.color = debuff ? DebuffOutline : BuffOutline;
            tile.icon.color = def.iconColor;
            tile.glyph.text = def.glyph;
            tile.label.text = def.name;
            int number = effect.Number;
            tile.value.text = number > 0 ? number.ToString() : "";
        }

        // Fades tiles in and out over FadeTime of game time, so they freeze with the fight.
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
