using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RogueBoard
{
    // Every piece of UI is made here. The same code serves three cases: building from nothing,
    // baking the scene in the editor, and binding to an already baked scene (Reuse).
    public static class UIFactory
    {
        static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        // While true, a child that already has the asked-for name is used as it is, so a baked
        // scene (and any edits made to it) is kept. Only on while the fixed screen is set up.
        public static bool Reuse;

        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            if (Reuse && parent.Find(name) is RectTransform existing) return existing;

            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        // The component, added first if the object doesn't have it yet.
        public static T Ensure<T>(Component host) where T : Component =>
            host.TryGetComponent<T>(out var found) ? found : host.gameObject.AddComponent<T>();

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static Sprite rounded;
        const int RoundedSize = 64;
        const float RoundedRadius = 31f;

        public static Texture2D CreateRoundedTexture()
        {
            var texture = new Texture2D(RoundedSize, RoundedSize, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < RoundedSize; y++)
                for (int x = 0; x < RoundedSize; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    var nearest = new Vector2(Mathf.Clamp(px, RoundedRadius, RoundedSize - RoundedRadius),
                                              Mathf.Clamp(py, RoundedRadius, RoundedSize - RoundedRadius));
                    float alpha = Mathf.Clamp01(RoundedRadius - Vector2.Distance(new Vector2(px, py), nearest) + 0.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            texture.Apply();
            return texture;
        }

        // Gives an Image rounded corners at any size. The baked scene needs a saved sprite, so
        // the one the baker writes is used when it exists.
        public static void Rounded(Image image, Color color)
        {
            if (rounded == null) rounded = Resources.Load<Sprite>("UI/Rounded");
            if (rounded == null)
                rounded = Sprite.Create(CreateRoundedTexture(), new UnityEngine.Rect(0, 0, RoundedSize, RoundedSize),
                    Center, 100f, 0, SpriteMeshType.FullRect, Vector4.one * RoundedRadius);
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
            image.color = color;
        }

        // A rounded image on rect, left alone if there is one already.
        public static void RoundedImage(RectTransform rect, Color color)
        {
            if (!rect.TryGetComponent<Image>(out _)) Rounded(rect.gameObject.AddComponent<Image>(), color);
        }

        public static Image Box(Transform parent, string name, Vector2 position, Vector2 size, Color color)
            => Box(parent, name, Center, position, size, color);

        public static Image Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            var rect = Rect(parent, name, anchor, position, size);
            if (rect.TryGetComponent<Image>(out var found))
            {
                found.color = color;
                return found;
            }

            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public static Text Label(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize,
            string name = "Label")
        {
            var rect = Rect(parent, name, anchor, position, size);
            if (rect.TryGetComponent<Text>(out var found)) return found;

            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        public static Button Button(Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
            string caption, UnityAction onClick, string name = "Button")
        {
            var rect = Rect(parent, name, anchor, position, size);
            bool baked = rect.TryGetComponent<Button>(out var button);
            if (!baked)
            {
                var image = rect.gameObject.AddComponent<Image>();
                image.color = new Color(0.2f, 0.45f, 0.8f);
                button = rect.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
            }
            button.onClick.AddListener(onClick);   // listeners are never saved in a scene

            var label = Label(rect, Center, Vector2.zero, size, 40);
            if (!baked) label.text = caption;
            return button;
        }
    }
}
