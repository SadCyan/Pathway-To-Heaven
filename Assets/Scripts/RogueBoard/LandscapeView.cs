using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Placeholder scenery made in code: sky, mountains, hills and a treeline.
    // The layers scroll at different speeds to give a sense of depth.
    public class LandscapeView
    {
        const int Width = 512;    // each layer repeats every 512 pixels
        const int Height = 256;

        readonly RawImage[] layers = new RawImage[3];
        readonly Image sky, orb, groundFill;
        float groundExtension = 0f;
        readonly RectTransform orbRect;
        readonly Texture2D[] forest = new Texture2D[3], rocky = new Texture2D[3];
        int visualZone = -1;
        bool night;
        readonly float[] speeds = { 30f, 90f, 220f };   // pixels per second
        readonly float[] offsets = new float[3];

        public LandscapeView(RectTransform frame)
        {
            sky = UIFactory.Ensure<Image>(frame);
            sky.color = new Color(0.45f, 0.7f, 0.95f);
            UIFactory.Ensure<RectMask2D>(frame);
            orbRect = UIFactory.Rect(frame, "Sun", new Vector2(0.85f, 1f), new Vector2(0, -20), new Vector2(70, 70));
            orb = UIFactory.Ensure<Image>(orbRect);
            UIFactory.RoundedImage(orbRect, new Color(1f, 0.9f, 0.4f));
            var groundRect = UIFactory.Rect(frame, "GroundFill", Vector2.zero, Vector2.zero, Vector2.zero);
            groundRect.anchorMin = Vector2.zero;
            groundRect.anchorMax = new Vector2(1f, 0f);
            groundRect.pivot = new Vector2(0.5f, 0f);
            groundRect.sizeDelta = new Vector2(0f, 0f);
            groundFill = UIFactory.Ensure<Image>(groundRect);
            groundFill.raycastTarget = false;
            for (int i = 0; i < layers.Length; i++) layers[i] = Layer(frame, i);
            SetWorld(0, false);
        }

        static float Wave(int x, int cycles) => Mathf.Sin(x * cycles * 2f * Mathf.PI / Width);

        // Height of a pointed tree at column x.
        static float Tree(int x, int center, float height)
        {
            float distance = Mathf.Abs(x - center);
            return distance < 26 ? height - distance * 2f : 0f;
        }

        // Also used by the scene baker to save each layer as an image.
        public static Texture2D CreateLayerTexture(int index) => CreateLayerTexture(0, index);

        public static Texture2D CreateLayerTexture(int zoneId, int index)
        {
            Color color;
            Func<int, float> heightAt;
            if (zoneId > 0)
            {
                color = index == 0 ? new Color(0.43f, 0.48f, 0.52f) :
                    index == 1 ? new Color(0.38f, 0.34f, 0.29f) : new Color(0.22f, 0.24f, 0.25f);
                if (index == 0) heightAt = x => 110 + 24 * Wave(x, 2) + 30 * Mathf.Max(0, Wave(x, 7));
                else if (index == 1) heightAt = x => 70 + 22 * Wave(x, 3) + 38 * Mathf.Max(0, Wave(x, 9));
                else heightAt = x => Mathf.Max(25, Tree(x, 65, 120), Tree(x, 205, 92), Tree(x, 255, 125), Tree(x, 420, 110));
            }
            else if (index == 0)
            {
                color = new Color(0.45f, 0.48f, 0.7f);
                heightAt = x => 115 + 30 * Wave(x, 2) + 18 * Wave(x, 5);
            }
            else if (index == 1)
            {
                color = new Color(0.35f, 0.62f, 0.35f);
                heightAt = x => 75 + 18 * Wave(x, 3) + 8 * Wave(x, 7);
            }
            else
            {
                color = new Color(0.18f, 0.4f, 0.22f);
                heightAt = x => Mathf.Max(32, Tree(x, 60, 95), Tree(x, 200, 75), Tree(x, 240, 100), Tree(x, 410, 85));
            }

            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Repeat;

            var pixels = new Color[Width * Height];   // starts fully transparent
            for (int x = 0; x < Width; x++)
            {
                int top = Mathf.Min(Height, (int)heightAt(x));
                for (int y = 0; y < top; y++) pixels[y * Width + x] = color;
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        static RawImage Layer(RectTransform frame, int index)
        {
            var rect = UIFactory.Rect(frame, "Layer" + index, Vector2.zero, Vector2.zero, Vector2.zero);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.sizeDelta = new Vector2(0, Height);

            var image = UIFactory.Ensure<RawImage>(rect);
            return image;
        }

        public void SetWorld(int zoneId, bool isNight)
        {
            int visual = zoneId <= 0 ? 0 : 1;
            if (visualZone == visual && night == isNight) return;
            visualZone = visual; night = isNight;
            sky.color = visual == 0
                ? (isNight ? new Color(0.035f, 0.055f, 0.14f) : new Color(0.45f, 0.7f, 0.95f))
                : (isNight ? new Color(0.025f, 0.045f, 0.11f) : new Color(0.43f, 0.53f, 0.62f));
            orb.color = isNight ? new Color(0.78f, 0.84f, 0.96f) :
                (visual == 0 ? new Color(1f, 0.9f, 0.4f) : new Color(1f, 0.78f, 0.48f));
            orbRect.sizeDelta = new Vector2(isNight ? 60 : 70, isNight ? 60 : 70);
            for (int i = 0; i < layers.Length; i++)
            {
                if (visual == 0)
                {
                    if (forest[i] == null) forest[i] = Resources.Load<Texture2D>("UI/Landscape" + i) ?? CreateLayerTexture(0, i);
                    layers[i].texture = forest[i];
                    layers[i].color = isNight ? new Color(0.42f, 0.48f, 0.7f) : Color.white;
                }
                else
                {
                    if (rocky[i] == null) rocky[i] = Resources.Load<Texture2D>("UI/Rocky" + i) ?? CreateLayerTexture(1, i);
                    layers[i].texture = rocky[i];
                    layers[i].color = isNight ? new Color(0.42f, 0.48f, 0.68f) : Color.white;
                }
            }
            if (groundFill != null)
            {
                Color baseGround = visual == 0 ? new Color(0.18f, 0.4f, 0.22f) : new Color(0.22f, 0.24f, 0.25f);
                groundFill.color = isNight
                    ? (visual == 0 ? baseGround * new Color(0.42f, 0.48f, 0.7f, 1f) : baseGround * new Color(0.42f, 0.48f, 0.68f, 1f))
                    : baseGround;
            }
        }

        public void SetGroundExtension(float pixels)
        {
            groundExtension = Mathf.Max(0f, pixels);
            if (groundFill != null)
                groundFill.rectTransform.sizeDelta = new Vector2(0f, groundExtension);
            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i] != null)
                    layers[i].rectTransform.anchoredPosition = new Vector2(0f, groundExtension);
            }
        }

        public void Tick(float deltaTime, bool scrolling)
        {
            for (int i = 0; i < layers.Length; i++)
            {
                if (scrolling) offsets[i] = Mathf.Repeat(offsets[i] + speeds[i] * deltaTime / Width, 1f);
                float repeats = layers[i].rectTransform.rect.width / Width;
                layers[i].uvRect = new Rect(offsets[i], 0f, repeats, 1f);
            }
        }
    }
}
