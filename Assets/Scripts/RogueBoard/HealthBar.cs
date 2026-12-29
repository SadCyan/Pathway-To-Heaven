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
        float target = 1f, shown = 1f;
        int maxHp, shieldAmount;
        readonly string prefix;

        public HealthBar(Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
            : this(parent, anchor, position, size, new Color(0.85f, 0.12f, 0.15f), "HP", 40, Border, false) { }

        public HealthBar(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color,
            string prefix, int fontSize, float border, bool enableShield = false, bool roundedBar = true,
            bool softRoundedBar = false)
        {
            this.prefix = prefix;
            supportsShield = enableShield && prefix == "HP";
            var frame = UIFactory.Rect(parent, prefix + "Bar", anchor, position, size);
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

            fill = UIFactory.Rect(inside, "Fill", Vector2.zero, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(fill);
            if (roundedBar) UIFactory.RoundedImage(fill, color);
            else if (softRoundedBar) SoftRoundedImage(fill, color);
            else
            {
                var fillImage = UIFactory.Ensure<Image>(fill);
                fillImage.color = color;
                fillImage.sprite = null; // Clear old baked rounded sprites when a square bar is requested.
                fillImage.type = Image.Type.Simple;
            }

            if (supportsShield)
            {
                shieldFill = UIFactory.Ensure<Image>(
                    UIFactory.Rect(inside, "ShieldFill", Vector2.zero, Vector2.zero, Vector2.zero));
                shieldFill.color = new Color(0.35f, 0.78f, 1f, 0.6f);
                shieldFill.raycastTarget = false;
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
            target = this.maxHp > 0 ? Mathf.Clamp01((float)hp / this.maxHp) : 0f;
            label.text = supportsShield && shieldAmount > 0
                ? $"{prefix} {hp}/{maxHp} + {shieldAmount}"
                : $"{prefix} {hp}/{maxHp}";

            ApplyShield();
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
        }

        void Apply()
        {
            fill.gameObject.SetActive(shown > 0f);
            fill.anchorMax = new Vector2(shown, 1f);
        }
    }
}
