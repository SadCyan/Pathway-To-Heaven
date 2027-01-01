using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // A rounded bar with an optional battle-shield overlay, used for HP and XP.
    public class HealthBar
    {
        const float Border = 6f;
        static readonly Color ShieldBlue = new Color(0.35f, 0.78f, 1f);
        static Sprite softRoundedSprite;

        readonly RectTransform fill;
        readonly Image frameImage;
        readonly Image shieldIcon;
        readonly Image shieldFill;
        readonly Text label;
        readonly bool supportsShield;
        readonly RectTransform frameRect, labelRect;
        readonly Image fillImage;
        readonly Color fillColor;
        float target = 1f, shown = 1f;
        int maxHp, shieldAmount;
        readonly string prefix;

        // Enemy bars blink yellow for a moment whenever health drops.
        public bool flashOnLoss;
        float flicker;   // seconds of yellow flash left
        static readonly Color FlashYellow = new Color(1f, 0.92f, 0.25f);
        const float FlashTime = 0.4f, FlashBlink = 0.07f;

        public HealthBar(Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
            : this(parent, anchor, position, size, new Color(0.85f, 0.12f, 0.15f), "HP", 40, Border, false) { }

        public HealthBar(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color,
            string prefix, int fontSize, float border, bool enableShield = false, bool roundedBar = true,
            bool softRoundedBar = false)
        {
            this.prefix = prefix;
            supportsShield = enableShield && prefix == "HP";
            var frame = UIFactory.Rect(parent, prefix + "Bar", anchor, position, size);
            frameRect = frame;
            if (roundedBar)
            {
                UIFactory.RoundedImage(frame, Color.white);
                frameImage = frame.GetComponent<Image>();
            }
            else if (softRoundedBar)
            {
                frameImage = SoftRoundedImage(frame, Color.white);
            }
            else
            {
                frameImage = UIFactory.Ensure<Image>(frame);
                frameImage.color = Color.white;
                frameImage.sprite = null; // Clear any rounded sprite retained by a baked scene.
                frameImage.type = Image.Type.Simple;
            }

            var inside = UIFactory.Rect(frame, "Inside", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            UIFactory.Stretch(inside);
            inside.offsetMin = new Vector2(border, border);
            inside.offsetMax = new Vector2(-border, -border);

            var insideBg = UIFactory.Ensure<Image>(
                UIFactory.Rect(inside, "Background", Vector2.zero, Vector2.zero, Vector2.zero));
            UIFactory.Stretch(insideBg.rectTransform);
            insideBg.color = Color.white;
            insideBg.raycastTarget = false;
            if (roundedBar) UIFactory.Rounded(insideBg, Color.white);
            else if (softRoundedBar) SoftRoundedImage(insideBg.rectTransform, Color.white);
            insideBg.rectTransform.SetAsFirstSibling(); // Stay behind Fill even when reusing a baked scene.

            fill = UIFactory.Rect(inside, "Fill", Vector2.zero, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(fill);
            if (roundedBar) UIFactory.RoundedImage(fill, color);
            else if (softRoundedBar) SoftRoundedImage(fill, color);
            else
            {
                var square = UIFactory.Ensure<Image>(fill);
                square.color = color;
                square.sprite = null; // Clear old baked rounded sprites when a square bar is requested.
                square.type = Image.Type.Simple;
            }
            fillImage = fill.GetComponent<Image>();
            fillColor = color;

            if (supportsShield)
            {
                shieldFill = UIFactory.Ensure<Image>(
                    UIFactory.Rect(inside, "ShieldFill", Vector2.zero, Vector2.zero, Vector2.zero));
                shieldFill.color = new Color(0.35f, 0.78f, 1f, 0.32f);
                shieldFill.raycastTarget = false;
                shieldFill.rectTransform.SetAsLastSibling();
                shieldFill.gameObject.SetActive(false);

                var iconRect = UIFactory.Rect(parent, "ShieldIcon", anchor, Vector2.zero, new Vector2(76, 76));
                shieldIcon = UIFactory.Ensure<Image>(iconRect);
                shieldIcon.preserveAspect = true;
                shieldIcon.raycastTarget = false;
                var sprite = Resources.Load<Sprite>("Icons/OffHand");
                if (sprite == null)
                {
                    var texture = Resources.Load<Texture2D>("Icons/OffHand");
                    if (texture != null) sprite = Sprite.Create(texture,
                        new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                }
                shieldIcon.sprite = sprite;
                shieldIcon.gameObject.SetActive(false);
            }

            label = UIFactory.Label(frame, new Vector2(0.5f, 0.5f), Vector2.zero, size, fontSize);
            labelRect = label.rectTransform;
            var outline = UIFactory.Ensure<Outline>(label);
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);
        }


        static Image SoftRoundedImage(RectTransform rect, Color color)
        {
            if (softRoundedSprite == null)
            {
                const int size = 32;
                const float radius = 8f;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                texture.name = "SoftRoundedBar";
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Bilinear;
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float px = x + 0.5f, py = y + 0.5f;
                        float cx = Mathf.Clamp(px, radius, size - radius);
                        float cy = Mathf.Clamp(py, radius, size - radius);
                        float distance = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                        float alpha = Mathf.Clamp01(radius + 0.5f - distance);
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                texture.Apply();
                softRoundedSprite = Sprite.Create(texture, new Rect(0, 0, size, size),
                    new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
                softRoundedSprite.name = "SoftRoundedBar";
            }

            var image = UIFactory.Ensure<Image>(rect);
            image.sprite = softRoundedSprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        // The lane remains reserved while the icon itself is hidden.
        public void SetShieldSlot(float x)
        {
            if (shieldIcon != null) shieldIcon.rectTransform.anchoredPosition = new Vector2(x, -20f);
        }

        public void Set(int hp, int maxHp) => Set(hp, maxHp, 0);

        public void Set(int hp, int maxHp, int shield = 0)
        {
            this.maxHp = Mathf.Max(0, maxHp);
            shieldAmount = supportsShield ? Mathf.Clamp(shield, 0, this.maxHp * 2) : 0;
            float next = this.maxHp > 0 ? Mathf.Clamp01((float)hp / this.maxHp) : 0f;
            if (flashOnLoss && next < target - 0.0001f) flicker = FlashTime;
            target = next;

            // Bars without a prefix (enemies) show only the fill, no numbers.
            if (string.IsNullOrEmpty(prefix)) label.text = "";
            else label.text = supportsShield && shieldAmount > 0
                ? $"{prefix} {hp}/{maxHp} + {shieldAmount}"
                : $"{prefix} {hp}/{maxHp}";

            ApplyShield();
        }

        public void SetFrameColor(Color color) => frameImage.color = color;

        // Resizes the bar in place, for bars that follow the width of the screen.
        public void SetWidth(float width)
        {
            frameRect.sizeDelta = new Vector2(width, frameRect.sizeDelta.y);
            labelRect.sizeDelta = new Vector2(width, labelRect.sizeDelta.y);
        }

        void ApplyShield()
        {
            if (!supportsShield) return;
            bool active = shieldAmount > 0;
            shieldIcon.gameObject.SetActive(active);
            shieldFill.gameObject.SetActive(active);
            frameImage.color = active ? ShieldBlue : Color.white;
            RectTransform shieldRect = shieldFill.rectTransform;
            shieldRect.anchorMin = Vector2.zero;
            shieldRect.anchorMax = new Vector2(maxHp > 0 ? Mathf.Clamp01((float)shieldAmount / maxHp) : 0f, 1f);
        }

        // Jump straight to the value, for when a screen first opens.
        public void Snap()
        {
            shown = target;
            Apply();
            ApplyShield();
        }

        // Call every frame so the bar slides to its new value.
        public void Tick(float deltaTime)
        {
            shown = Mathf.MoveTowards(shown, target, deltaTime * 1.5f);
            Apply();

            if (flicker > 0f)
            {
                flicker = Mathf.Max(0f, flicker - deltaTime);
                bool yellow = flicker > 0f && (int)(flicker / FlashBlink) % 2 == 0;
                if (fillImage != null) fillImage.color = yellow ? FlashYellow : fillColor;
            }
        }

        void Apply()
        {
            fill.gameObject.SetActive(shown > 0f);
            fill.anchorMax = new Vector2(shown, 1f);
        }
    }

    // One enemy's JRPG-style stacked status slot: left-justified name, HP bar, and debuffs.
    public sealed class EnemyBar
    {
        public const int MaxIcons = 5;
        public const float RowHeight = 104f;
        const float NameHeight = 28f, BarHeight = 21f, IconGap = 6f, IconSize = 44f, RowGap = 4f;
        const float FadeIn = 0.15f, Dissolve = 0.25f;
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        static readonly Color Fill = new Color(0.85f, 0.12f, 0.15f, 0.95f);
        static readonly Color Stroke = new Color(0.06f, 0.03f, 0.05f, 0.95f);

        public readonly bool boss;
        public readonly RectTransform rect;
        readonly CanvasGroup group;
        readonly string baseName;
        readonly Text nameLabel;
        readonly HealthBar health;
        readonly RectTransform iconRow;
        readonly List<Image> icons = new List<Image>();
        readonly List<Text> glyphs = new List<Text>();
        float age;
        float dissolveAge = -1f;   // below zero while the enemy is alive

        public EnemyBar(RectTransform panel, string enemyName, bool boss)
        {
            this.boss = boss;
            baseName = string.IsNullOrEmpty(enemyName) ? (boss ? Combat.BossName : "Enemy") : enemyName;

            rect = UIFactory.Rect(panel, boss ? "BossHealthSlot" : "EnemyHealthSlot", TopLeft, Vector2.zero,
                new Vector2(0f, RowHeight));
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, RowHeight);

            group = UIFactory.Ensure<CanvasGroup>(rect);
            group.alpha = 0f;

            // Left-justified enemy name (30% bigger text)
            int nameFont = boss ? 26 : 22;
            nameLabel = UIFactory.Label(rect, TopLeft, Vector2.zero, new Vector2(0f, NameHeight), nameFont);
            nameLabel.rectTransform.anchorMin = new Vector2(0f, 1f);
            nameLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            nameLabel.rectTransform.pivot = TopLeft;
            nameLabel.rectTransform.sizeDelta = new Vector2(0f, NameHeight);
            nameLabel.alignment = TextAnchor.MiddleLeft;
            nameLabel.fontStyle = FontStyle.Bold;
            nameLabel.text = $"{baseName}  -  100%";
            nameLabel.raycastTarget = false;
            var nameOutline = UIFactory.Ensure<Outline>(nameLabel);
            nameOutline.effectColor = Color.black;
            nameOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // Left-justified HP bar spanning the slot width (50% taller)
            float barY = -(NameHeight + RowGap);
            var barHolder = UIFactory.Rect(rect, "BarHolder", TopLeft, new Vector2(0f, barY), new Vector2(0f, BarHeight));
            barHolder.anchorMin = new Vector2(0f, 1f);
            barHolder.anchorMax = new Vector2(1f, 1f);
            barHolder.pivot = TopLeft;
            barHolder.sizeDelta = new Vector2(0f, BarHeight);

            health = new HealthBar(barHolder, TopLeft, Vector2.zero, new Vector2(300f, BarHeight),
                Fill, "", 12, 2f, false, roundedBar: false, softRoundedBar: false);
            health.SetFrameColor(Stroke);
            health.flashOnLoss = true;

            // Stretch the HealthBar frame across the holder so it always matches the panel width.
            var frameTf = barHolder.Find("Bar") as RectTransform;
            if (frameTf != null)
            {
                frameTf.anchorMin = Vector2.zero;
                frameTf.anchorMax = Vector2.one;
                frameTf.pivot = Middle;
                frameTf.offsetMin = Vector2.zero;
                frameTf.offsetMax = Vector2.zero;
            }

            // Left-justified debuff icons with padding below the HP bar (twice as big)
            float iconY = barY - BarHeight - IconGap;
            iconRow = UIFactory.Rect(rect, "Debuffs", TopLeft, new Vector2(0f, iconY), new Vector2(0f, IconSize));
            iconRow.anchorMin = new Vector2(0f, 1f);
            iconRow.anchorMax = new Vector2(1f, 1f);
            iconRow.pivot = TopLeft;
            iconRow.sizeDelta = new Vector2(0f, IconSize);

            for (int i = 0; i < MaxIcons; i++)
            {
                var image = UIFactory.Box(iconRow, "Debuff" + i, TopLeft,
                    new Vector2(i * (IconSize + 6f), 0f),
                    new Vector2(IconSize, IconSize), Color.white);
                image.rectTransform.pivot = TopLeft;
                image.raycastTarget = false;
                glyphs.Add(UIFactory.Label(image.transform, Middle, Vector2.zero, new Vector2(IconSize, IconSize), 18));
                glyphs[i].raycastTarget = false;
                icons.Add(image);
                image.gameObject.SetActive(false);
            }
        }

        public bool Gone => dissolveAge >= Dissolve;

        // Shows the enemy's health, percent label, and debuffs, up to MaxIcons.
        public void Show(CombatantSnapshot enemy)
        {
            health.Set(enemy.hp, enemy.maxHp);
            int pct = enemy.maxHp > 0
                ? Mathf.Clamp(Mathf.RoundToInt(enemy.hp * 100f / enemy.maxHp), 0, 100)
                : 0;
            nameLabel.text = $"{baseName}  -  {pct}%";

            int shown = 0;
            foreach (var effect in enemy.effects)
            {
                var def = EffectsRegistry.Find(effect.id);
                if (def == null || def.kind != EffectKind.Debuff) continue;
                if (shown >= MaxIcons) break;
                var sprite = Resources.Load<Sprite>("Effects/" + effect.id);
                if (sprite != null)
                {
                    icons[shown].sprite = sprite;
                    icons[shown].preserveAspect = true;
                    icons[shown].color = Color.white;
                    glyphs[shown].gameObject.SetActive(false);
                }
                else
                {
                    icons[shown].sprite = null;
                    icons[shown].color = def.iconColor;
                    glyphs[shown].text = def.glyph;
                    glyphs[shown].gameObject.SetActive(true);
                }
                icons[shown].gameObject.SetActive(true);
                shown++;
            }
            for (int i = shown; i < MaxIcons; i++) icons[i].gameObject.SetActive(false);
        }

        // Starts the fade-out animation while keeping the dedicated slot reserved.
        public void Kill()
        {
            if (dissolveAge < 0f) dissolveAge = 0f;
        }

        public void Tick(float deltaTime)
        {
            health.Tick(deltaTime);
            if (dissolveAge >= 0f)
            {
                dissolveAge += deltaTime;
                float t = Mathf.Clamp01(dissolveAge / Dissolve);
                group.alpha = 1f - t;
                return;
            }
            age += deltaTime;
            group.alpha = Mathf.Clamp01(age / FadeIn);
        }
    }
}
