using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The conjured weapon a blade is. Art: Assets/Resources/Blades/conjured_<kind>.png
    public static class BladeVisual
    {
        public const string Sword = "sword", Knife = "knife", Greataxe = "greataxe";
    }

    // The conjured blades in a fight. Blades still orbiting the hero follow the count the log
    // recorded, so each conjure and shatter appears as the fight reaches it. A blade that strikes
    // leaves the orbit, flies to its target and lands; its place in the orbit is back a moment later.
    public sealed class BladeVisuals
    {
        // Orbit around the hero's centre, in stage pixels.
        const float OrbitX = 64f, OrbitY = 20f;
        const float OrbitSpeed = 1.3f;          // radians per second of game time
        const float SpawnTime = 0.25f, ShatterTime = 0.3f, LandFadeTime = 0.2f;
        const float FlightTime = 0.12f, ArcHeight = 24f;
        const float ReturnDelay = 0.25f;        // the orbit blade reappears this long after its strike lands

        // Each art file is drawn tip-down, so a blade with no rotation hangs point-first in the orbit.
        // If a blade flies in tip-first the wrong way in play, change its facing here.
        static readonly Dictionary<string, float> Facing = new Dictionary<string, float>
        {
            { BladeVisual.Sword, -90f }, { BladeVisual.Knife, -90f }, { BladeVisual.Greataxe, -90f }
        };
        static readonly Dictionary<string, float> Heights = new Dictionary<string, float>
        {
            { BladeVisual.Sword, 44f }, { BladeVisual.Knife, 40f }, { BladeVisual.Greataxe, 46f }
        };

        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        enum State { Orbit, Shatter, Flying, Landed }

        sealed class Blade
        {
            public Image image;
            public State state;
            public float baseAngle;   // place around the orbit
            public float age;         // seconds in the current state
            public float hiddenFor;   // orbit blade only: seconds until it shows again after striking
        }

        readonly RectTransform root;
        readonly Image hero;
        readonly List<Blade> orbit = new List<Blade>();
        readonly List<Blade> leaving = new List<Blade>();   // shattering, flying, or landed and fading
        float clock;
        int nextStriker;

        public BladeVisuals(RectTransform root, Image hero)
        {
            this.root = root;
            this.hero = hero;
        }

        // Brings the orbit to count blades. New ones grow in; extra ones shatter.
        public void SetCount(int count)
        {
            while (orbit.Count > count)
            {
                var last = orbit[orbit.Count - 1];
                orbit.RemoveAt(orbit.Count - 1);
                last.state = State.Shatter;
                last.age = 0f;
                leaving.Add(last);
            }
            while (orbit.Count < count)
            {
                var blade = Make(BladeVisual.Sword);
                blade.state = State.Orbit;
                orbit.Add(blade);
            }
            for (int i = 0; i < orbit.Count; i++)
                orbit[i].baseAngle = 2f * Mathf.PI * i / orbit.Count;
        }

        // A blade flies to aim, arcing as it goes, and lands there. Swords leave the orbit in turn
        // (the orbiting one is hidden until it returns). Knives and greataxes are conjured at the hero.
        public IEnumerator Fly(string kind, Vector2 aim)
        {
            Blade source = null;
            if (kind == BladeVisual.Sword && orbit.Count > 0)
            {
                source = orbit[nextStriker++ % orbit.Count];
                source.hiddenFor = FlightTime + ReturnDelay;
            }
            Vector2 from = source != null ? Position(source) : Centre();

            var flyer = Make(kind);
            flyer.state = State.Flying;
            flyer.age = 0f;
            leaving.Add(flyer);

            Vector2 travel = aim - from;
            float heading = Mathf.Atan2(travel.y, travel.x) * Mathf.Rad2Deg;
            float rotation = heading - FacingOf(kind);

            for (float time = 0f; time < FlightTime; time += Time.deltaTime)
            {
                if (flyer.image == null) yield break;   // the stage was cleared mid-flight
                float t = time / FlightTime;
                Vector2 pos = Vector2.Lerp(from, aim, t) + Vector2.up * Mathf.Sin(t * Mathf.PI) * ArcHeight;
                Show(flyer, pos, 1f, 1f, rotation);
                yield return null;
            }
            if (flyer.image == null) yield break;
            flyer.state = State.Landed;
            flyer.age = 0f;
            Show(flyer, aim, 1f, 1f, rotation);
        }

        public void Tick(float deltaTime)
        {
            clock += deltaTime;
            Vector2 centre = Centre();

            foreach (var blade in orbit)
            {
                blade.age += deltaTime;
                blade.hiddenFor = Mathf.Max(0f, blade.hiddenFor - deltaTime);
                float angle = blade.baseAngle + clock * OrbitSpeed;
                Vector2 pos = centre + new Vector2(Mathf.Cos(angle) * OrbitX, Mathf.Sin(angle) * OrbitY);
                float grow = Mathf.Clamp01(blade.age / SpawnTime);
                float shown = blade.hiddenFor > 0f ? 0f : 1f;
                Show(blade, pos, grow, shown, 0f);
            }

            for (int i = leaving.Count - 1; i >= 0; i--)
            {
                var blade = leaving[i];
                blade.age += deltaTime;
                switch (blade.state)
                {
                    case State.Shatter:
                    {
                        float k = blade.age / ShatterTime;
                        if (k >= 1f) { Discard(i); break; }
                        Show(blade, Position(blade), 1f - k, 1f - k, 0f);
                        break;
                    }
                    case State.Landed:
                    {
                        float k = blade.age / LandFadeTime;
                        if (k >= 1f) { Discard(i); break; }
                        blade.image.canvasRenderer.SetAlpha(1f - k);
                        break;
                    }
                }
            }
        }

        public void Clear()
        {
            foreach (var blade in orbit) UnityEngine.Object.Destroy(blade.image.gameObject);
            foreach (var blade in leaving) UnityEngine.Object.Destroy(blade.image.gameObject);
            orbit.Clear();
            leaving.Clear();
            nextStriker = 0;
        }

        void Discard(int index)
        {
            UnityEngine.Object.Destroy(leaving[index].image.gameObject);
            leaving.RemoveAt(index);
        }

        Vector2 Centre() => hero.rectTransform.anchoredPosition + new Vector2(0f, hero.rectTransform.sizeDelta.y * 0.5f);

        static Vector2 Position(Blade blade) => blade.image.rectTransform.anchoredPosition;

        static float FacingOf(string kind) => Facing.TryGetValue(kind, out float facing) ? facing : -90f;

        Blade Make(string kind)
        {
            float height = Heights.TryGetValue(kind, out float h) ? h : 40f;
            var rect = UIFactory.Rect(root, "Conjured " + kind, Vector2.zero, Vector2.zero, new Vector2(height, height));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = UIFactory.Ensure<Image>(rect);
            var sprite = SpriteFor(kind);
            if (sprite != null)
            {
                image.sprite = sprite;
                rect.sizeDelta = new Vector2(height * sprite.rect.width / sprite.rect.height, height);
            }
            else
            {
                image.color = new Color(0.6f, 0.85f, 1f, 0.9f);   // no art yet: a plain blue bar
            }
            return new Blade { image = image };
        }

        static void Show(Blade blade, Vector2 pos, float scale, float alpha, float rotation)
        {
            var rect = blade.image.rectTransform;
            rect.anchoredPosition = pos;
            rect.localScale = Vector3.one * Mathf.Max(0.01f, scale);
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
            blade.image.canvasRenderer.SetAlpha(alpha);
        }

        // Works whether the PNG was imported as a sprite or as a plain texture.
        static Sprite SpriteFor(string kind)
        {
            if (sprites.TryGetValue(kind, out var cached) && cached != null) return cached;
            string path = "Blades/conjured_" + kind;
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
            {
                var texture = Resources.Load<Texture2D>(path);
                if (texture != null)
                    sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            }
            if (sprite == null) return null;
            sprite.texture.filterMode = FilterMode.Point;   // keep the pixel art sharp
            sprites[kind] = sprite;
            return sprite;
        }
    }
}
