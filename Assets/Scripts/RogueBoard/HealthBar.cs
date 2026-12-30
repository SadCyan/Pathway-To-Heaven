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

    // One enemy's health: a thin bar standing under its feet, with up to three debuff icons below
    // it. The boss gets a wider bar across the top right of the battle area instead.
    public sealed class EnemyBar
    {
        public const int MaxIcons = 3;
        public const float GroundWidth = 74f;
        const float BarHeight = 6f, IconGap = 2f, GroundIcon = 16f;
        const float BossHeight = 22f, BossIcon = 22f;
        const float FadeIn = 0.15f, Dissolve = 0.25f;
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color Fill = new Color(0.85f, 0.12f, 0.15f, 0.9f);
        static readonly Color Stroke = new Color(0.06f, 0.03f, 0.05f, 0.9f);

        public readonly bool boss;
        public readonly RectTransform rect;
        readonly CanvasGroup group;
        readonly HealthBar health;
        readonly List<Image> icons = new List<Image>();
        readonly List<Text> glyphs = new List<Text>();
        float age;
        float dissolveAge = -1f;   // below zero while the enemy is alive

        public EnemyBar(RectTransform battleArea, bool boss, float width)
        {
            this.boss = boss;
            float barHeight = boss ? BossHeight : BarHeight;
            float icon = boss ? BossIcon : GroundIcon;
            rect = UIFactory.Rect(battleArea, boss ? "BossHealth" : "EnemyHealth", Vector2.zero, Vector2.zero,
                new Vector2(width, barHeight + IconGap + icon));
            // Ground bars hang from the top edge so the bar sits right under the feet.
            if (boss) rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 1f);   // top right of the battle area
            else rect.pivot = new Vector2(0.5f, 1f);
            group = UIFactory.Ensure<CanvasGroup>(rect);
            group.alpha = 0f;   // fades in from nothing

            string caption = boss ? Combat.BossName : "";
            health = new HealthBar(rect, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(width, barHeight),
                Fill, caption, boss ? 14 : 6, boss ? 3f : 1f, false, roundedBar: false, softRoundedBar: false);
            health.SetFrameColor(Stroke);
            health.flashOnLoss = true;

            for (int i = 0; i < MaxIcons; i++)
            {
                var image = UIFactory.Box(rect, "Debuff" + i, new Vector2(0.5f, 1f),
                    new Vector2((i - (MaxIcons - 1) / 2f) * (icon + IconGap), -(barHeight + IconGap)),
                    new Vector2(icon, icon), Color.white);
                image.raycastTarget = false;
                glyphs.Add(UIFactory.Label(image.transform, Middle, Vector2.zero, new Vector2(icon, icon),
                    boss ? 12 : 8));
                glyphs[i].raycastTarget = false;
                icons.Add(image);
                image.gameObject.SetActive(false);
            }
        }

        public bool Gone => dissolveAge >= Dissolve;

        public void SetWidth(float width)
        {
            rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
            health.SetWidth(width);
        }

        // Shows the enemy's health and its debuffs, up to MaxIcons, with no stack numbers.
        public void Show(CombatantSnapshot enemy)
        {
            health.Set(enemy.hp, enemy.maxHp);
            int shown = 0;
            foreach (var effect in enemy.effects)
            {
                var def = EffectsRegistry.Find(effect.id);
                if (def == null || def.kind != EffectKind.Debuff) continue;
                if (shown >= MaxIcons) break;
                icons[shown].color = def.iconColor;
                glyphs[shown].text = def.glyph;
                icons[shown].gameObject.SetActive(true);
                shown++;
            }
            for (int i = shown; i < MaxIcons; i++) icons[i].gameObject.SetActive(false);
        }

        // Starts the death animation: the bar shrinks and fades out.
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
                rect.localScale = new Vector3(1f - t, 1f - t, 1f);
                return;
            }
            age += deltaTime;
            group.alpha = Mathf.Clamp01(age / FadeIn);
        }
    }
}
