using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The characters standing on the landscape: the hero on the left, enemies to the right.
    // A sprite in Assets/Resources/Characters named after the character (Goblin, Hero...) is used
    // if there is one; otherwise a colored square.
    public class BattleStage
    {
        const float Size = 78f;      // hero, and any character without its own height
        const float SpriteScale = 1.3f;   // every character
        const float BigScale = 1.25f;     // extra for the large enemies
        const float Ground = 30f;
        const float HeroX = 100f;
        const float FirstEnemyX = 300f;
        const float EnemySpacing = 90f;   // at least this far apart
        const float EnemyGap = 8f;

        static readonly Color HeroColor = Color.white;
        static readonly Color EnemyColor = new Color(0.85f, 0.12f, 0.15f);

        readonly RectTransform frame;
        readonly RectTransform stageRoot;
        readonly RectTransform enemyBarPanel;
        readonly CanvasGroup enemyBarPanelGroup;
        readonly Image hero;
        readonly BladeVisuals blades;   // conjured blades orbiting and striking
        float combatZoom = 1f;
        float combatZoomTarget = 1f;
        float combatFocusOffsetX = 0f;
        float combatFocusOffsetXTarget = 0f;
        float groundLift = 0f;
        float combatZoomSpeed = 4.5f;
        const float ZoomPadLeft = 40f;
        const float ZoomPadRight = 48f;
        const float MaxZoom = 1.6f;
        bool nightVariant;
        readonly List<Image> enemies = new List<Image>();
        readonly List<EnemyBar> enemyBars = new List<EnemyBar>();   // parallel to enemies
        bool wasWalking;
        Image leaper;       // the character currently up next to its target
        float leaperHome;

        const float PopupLife = 0.8f;   // real seconds, so it stays readable at high game speed
        const float PopupBox = 54f;
        readonly List<Text> popups = new List<Text>();
        readonly List<float> popupAges = new List<float>();

        const float SparkLife = 0.3f;
        readonly List<Image> sparks = new List<Image>();
        readonly List<Vector2> sparkSpeeds = new List<Vector2>();
        readonly List<float> sparkAges = new List<float>();

        // Shared, pixel-art healing effect used only when the hero restores HP in combat.
        const float HealGlowLife = 2.4f;
        readonly List<HealParticle> healParticles = new List<HealParticle>();
        Image healGroundGlow;
        float healGlowAge = HealGlowLife;
        static Sprite healOrbSprite;
        static Sprite healGroundSprite;

        sealed class HealParticle
        {
            public Image image;
            public Vector2 velocity;
            public float age, life, alpha;
        }

        public BattleStage(RectTransform frame)
        {
            this.frame = frame;
            // Remove any stale "Hero" left directly under the baked Landscape frame
            // so only the zoomed Hero inside StageRoot is ever rendered.
            var staleHero = frame.Find("Hero");
            if (staleHero != null)
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(staleHero.gameObject);
                else UnityEngine.Object.DestroyImmediate(staleHero.gameObject);
            }

            stageRoot = UIFactory.Rect(frame, "StageRoot", Vector2.zero, Vector2.zero, Vector2.zero);
            stageRoot.anchorMin = Vector2.zero;
            stageRoot.anchorMax = Vector2.zero;
            stageRoot.pivot = Vector2.zero;
            stageRoot.anchoredPosition = Vector2.zero;

            // Dedicated JRPG-style enemy status panel: right-justified, max 60% width
            // (leaves at least 40% open space on the left near the player character).
            enemyBarPanel = UIFactory.Rect(frame, "EnemyBarPanel", new Vector2(1f, 0f), Vector2.zero, Vector2.zero);
            enemyBarPanel.anchorMin = new Vector2(0.4f, 0f);
            enemyBarPanel.anchorMax = new Vector2(1f, 1f);
            enemyBarPanel.pivot = new Vector2(1f, 0f);
            enemyBarPanel.offsetMin = new Vector2(16f, 16f);
            enemyBarPanel.offsetMax = new Vector2(-16f, 0f);
            enemyBarPanelGroup = UIFactory.Ensure<CanvasGroup>(enemyBarPanel);
            enemyBarPanelGroup.alpha = 0f;
            enemyBarPanelGroup.interactable = false;
            enemyBarPanelGroup.blocksRaycasts = false;

            hero = Actor("Hero", HeroColor, HeroX);
            blades = new BladeVisuals(stageRoot, hero);
        }

        Image Actor(string name, Color color, float x)
        {
            var rect = UIFactory.Rect(stageRoot, name, Vector2.zero, Vector2.zero, new Vector2(Size, Size));
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(x, Ground);
            var image = UIFactory.Ensure<Image>(rect);
            image.color = color;
            UseSprite(image, SpriteNameFor(name), HeightFor(name));
            return image;
        }

        string SpriteNameFor(string name)
        {
            if (name == Combat.BossName && nightVariant) return "ZombieBrawler";
            if (name == "Dire Wolf") return "DireWolf";
            return name;
        }

        public void SetNightVariant(bool isNight)
        {
            nightVariant = isNight;
        }

        static void UseSprite(Image actor, string name, float height)
        {
            var sprite = Load(name);
            if (sprite == null)
            {
                actor.rectTransform.sizeDelta = new Vector2(height, height);
                return;
            }
            sprite.texture.filterMode = FilterMode.Point;   // keep the pixel art sharp
            actor.sprite = sprite;
            actor.color = Color.white;   // untinted; the hit flash still tints it briefly
            actor.rectTransform.sizeDelta = new Vector2(height * sprite.rect.width / sprite.rect.height, height);
        }

        // How tall each character stands. Width follows from the sprite's shape.
        static float HeightFor(string name)
        {
            switch (name)
            {
                case "Goblin": return 58f * SpriteScale;
                case "Brute": return 72f * SpriteScale * BigScale;
                case "Skeleton": return 72f * SpriteScale;
                case "Wolf": return 32f * SpriteScale;
                case "Wraith": return 72f * SpriteScale;
                case "Troll": return 80f * SpriteScale * BigScale;
                case "Ogre": return 84f * SpriteScale * BigScale;
                case "Dire Wolf": return 48f * SpriteScale;
                case "Ghoul": return 74f * SpriteScale;
                case "Banshee": return 84f * SpriteScale;
                case "Spider": return 44f * SpriteScale;
                case "Bat": return 44f * SpriteScale;
                case Combat.BossName: return 135f * SpriteScale * BigScale;
                default: return Size;
            }
        }

        // Works whether the PNG was imported as a sprite or as a plain texture.
        static Sprite Load(string name)
        {
            var sprite = Resources.Load<Sprite>("Characters/" + name);
            if (sprite != null) return sprite;

            var texture = Resources.Load<Texture2D>("Characters/" + name);
            return texture == null ? null : Sprite.Create(texture,
                new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0f));
        }

        // Placeholder look: one color per kind of enemy.
        static Color ColorFor(string name)
        {
            switch (name)
            {
                case "Brute": return new Color(0.55f, 0.05f, 0.08f);
                case "Skeleton": return new Color(0.85f, 0.82f, 0.68f);
                case "Wolf": return new Color(0.45f, 0.45f, 0.5f);
                case "Wraith": return new Color(0.55f, 0.3f, 0.75f);
                case "Troll": return new Color(0.2f, 0.45f, 0.15f);
                case "Ogre": return new Color(0.7f, 0.4f, 0.1f);
                case "Dire Wolf": return new Color(0.22f, 0.28f, 0.35f);
                case "Ghoul": return new Color(0.45f, 0.6f, 0.35f);
                case "Banshee": return new Color(0.65f, 0.85f, 0.9f);
                case "Spider": return new Color(0.3f, 0.15f, 0.35f);
                case "Bat": return new Color(0.3f, 0.25f, 0.4f);
                case Combat.BossName: return new Color(0.4f, 0f, 0.05f);
                default: return EnemyColor;
            }
        }

        // Enemies line up left to right, spaced by how wide they are.
        float EnemyX(int index)
        {
            float x = FirstEnemyX;
            if (enemies.Count > 0) x += Mathf.Max(0f, (Width(enemies[0]) - EnemySpacing) / 2f);
            for (int i = 1; i <= index && i < enemies.Count; i++)
                x += Mathf.Max(EnemySpacing, (Width(enemies[i - 1]) + Width(enemies[i])) / 2f + EnemyGap);
            return x;
        }

        // Computes a camera zoom and horizontal pan so the hero on the left and the last enemy
        // on the right fill the frame width with comfortable padding.
        public void SetCombatZoom(bool active)
        {
            if (!active || enemies.Count == 0 || frame.rect.width <= 1f)
            {
                combatZoomTarget = 1f;
                combatFocusOffsetXTarget = 0f;
                return;
            }

            float leftEdge = HeroX - Width(hero) * 0.5f - ZoomPadLeft;
            int lastIdx = enemies.Count - 1;
            float rightEdge = EnemyX(lastIdx) + Width(enemies[lastIdx]) * 0.5f + ZoomPadRight;
            float span = Mathf.Max(1f, rightEdge - leftEdge);
            float viewWidth = frame.rect.width;

            // Scale so [leftEdge, rightEdge] fits inside viewWidth with padding, without exceeding MaxZoom.
            float zoom = Mathf.Clamp(viewWidth / span, 1f, MaxZoom);

            // Always anchor the hero's left edge comfortably on the left side of the screen
            // instead of centering a narrow 1-enemy span.
            combatZoomTarget = zoom;
            float leftMargin = Mathf.Min(ZoomPadLeft, (viewWidth - span * zoom) * 0.15f);
            if (viewWidth - span * zoom <= 0f) leftMargin = 0f;
            combatFocusOffsetXTarget = leftMargin - leftEdge * zoom;
        }

        // Lifts the actors upward so 40% of the newly expanded landscape height is ground below them
        // and 60% is sky above them.
        public void SetGroundLift(float pixels)
        {
            groundLift = Mathf.Max(0f, pixels);
            UpdateEnemyBarPanelAnchor();
        }

        public void SetEnemyBarsVisible(bool visible)
        {
            if (enemyBarPanelGroup == null) return;
            enemyBarPanelGroup.alpha = visible ? 1f : 0f;
            enemyBarPanelGroup.interactable = visible;
            enemyBarPanelGroup.blocksRaycasts = visible;
        }

        void UpdateEnemyBarPanelAnchor()
        {
            if (enemyBarPanel == null || frame.rect.height <= 1f) return;
            // Top of the ground sits at y = groundLift inside frame; place the panel top 2% below that.
            float panelTopY = groundLift * 0.98f;
            float topInset = Mathf.Max(0f, frame.rect.height - panelTopY);
            enemyBarPanel.offsetMin = new Vector2(16f, 16f);
            enemyBarPanel.offsetMax = new Vector2(-16f, -topInset);
        }

        public void ResetZoomImmediate()
        {
            combatZoom = combatZoomTarget = 1f;
            combatFocusOffsetX = combatFocusOffsetXTarget = 0f;
            groundLift = 0f;
            SetEnemyBarsVisible(false);
            stageRoot.localScale = Vector3.one;
            stageRoot.anchoredPosition = Vector2.zero;
        }

        void TickZoom(float deltaTime)
        {
            float step = Mathf.Clamp01(deltaTime * combatZoomSpeed);
            combatZoom = Mathf.Lerp(combatZoom, combatZoomTarget, step);
            combatFocusOffsetX = Mathf.Lerp(combatFocusOffsetX, combatFocusOffsetXTarget, step);
            if (Mathf.Abs(combatZoom - combatZoomTarget) < 0.002f) combatZoom = combatZoomTarget;
            if (Mathf.Abs(combatFocusOffsetX - combatFocusOffsetXTarget) < 0.2f) combatFocusOffsetX = combatFocusOffsetXTarget;
            stageRoot.localScale = new Vector3(combatZoom, combatZoom, 1f);
            stageRoot.anchoredPosition = new Vector2(combatFocusOffsetX, groundLift);
        }

        // Shrinks a character that would poke out of the top on a short screen.
        void FitToFrame(Image actor)
        {
            float room = frame.rect.height - Ground - 4f;
            var size = actor.rectTransform.sizeDelta;
            if (room > 0f && size.y > room) actor.rectTransform.sizeDelta = size * (room / size.y);
        }

        static float Width(Image actor) => actor.rectTransform.sizeDelta.x;
        static float Height(Image actor) => actor.rectTransform.sizeDelta.y;

        // Small repeated hops that read as walking.
        static float Step() => Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 14f;

        public void Tick(bool walking)
        {
            // Popups and sparks run on real time so they stay readable at high speed, but they hold
            // still while the game is paused.
            float real = Time.timeScale > 0f ? Time.unscaledDeltaTime : 0f;
            TickPopups(real);
            TickSparks(real);
            TickHealing(real);
            TickEnemyBars(Time.deltaTime);
            TickZoom(real);
            blades.Tick(Time.deltaTime);
            if (walking) Place(hero, HeroX, Step());
            else if (wasWalking) Place(hero, HeroX, 0f);
            wasWalking = walking;
        }

        // Damage numbers and "miss" / "dodge": rise from over a character and fade out.
        void Popup(string word, float x, float height, bool crit)
        {
            // Quick successive hits on one character alternate sides so they stay readable.
            int recent = 0;
            for (int i = 0; i < popups.Count; i++)
                if (popupAges[i] < 0.3f && Mathf.Abs(popups[i].rectTransform.anchoredPosition.x - x) < 70f) recent++;
            if (recent > 0) x += recent % 2 == 1 ? 45f : -45f;

            bool damage = word.StartsWith("-");
            if (damage && crit)
            {
                int space = word.IndexOf(' ');
                word = space < 0 ? word + "!" : word.Insert(space, "!");
            }
            float y = Mathf.Min(Ground + height + 4f, frame.rect.height - PopupBox);
            bool healing = word.StartsWith("+");
            var text = UIFactory.Label(stageRoot, Vector2.zero, new Vector2(x, y), new Vector2(260, PopupBox),
                damage ? (crit ? 46 : 32) : healing ? 32 : 28);
            text.rectTransform.pivot = new Vector2(0.5f, 0f);
            text.fontStyle = FontStyle.Bold;
            text.text = word;
            if (damage) text.color = new Color(1f, 0.16f, 0.16f);
            else if (healing) text.color = new Color(0.25f, 1f, 0.4f);
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            popups.Add(text);
            popupAges.Add(0f);
        }

        public void ShowHeal(bool heroTarget, int enemyIndex, int amount)
        {
            if (amount <= 0) return;
            Image target;
            if (heroTarget) target = hero;
            else
            {
                if (enemyIndex < 0 || enemyIndex >= enemies.Count) return;
                target = enemies[enemyIndex];
            }
            if (target == null || !target.gameObject.activeInHierarchy) return;
            float x = heroTarget ? HeroX : EnemyX(enemyIndex);
            Popup($"+{amount}", x, Height(target), false);
            if (heroTarget) StartBasicHealingVfx();
        }

        void StartBasicHealingVfx()
        {
            EnsureHealingSprites();
            healGlowAge = 0f;
            if (healGroundGlow == null)
            {
                var rect = UIFactory.Rect(stageRoot, "Basic Healing Ground Glow", Vector2.zero,
                    new Vector2(hero.rectTransform.anchoredPosition.x, Ground + 1f), new Vector2(66f, 18f));
                rect.pivot = new Vector2(0.5f, 0.5f);
                healGroundGlow = rect.gameObject.AddComponent<Image>();
                healGroundGlow.sprite = healGroundSprite;
                healGroundGlow.color = new Color(0.55f, 1f, 0.58f, 0.48f);
                healGroundGlow.raycastTarget = false;
                // Keep the ground glow behind the hero sprite while remaining above the scenery.
                healGroundGlow.transform.SetSiblingIndex(hero.transform.GetSiblingIndex());
            }
            healGroundGlow.gameObject.SetActive(true);
            healGroundGlow.rectTransform.anchoredPosition =
                new Vector2(hero.rectTransform.anchoredPosition.x, Ground + 1f);

            // Several independently moving orbs make repeated heals read as one soft effect.
            for (int i = 0; i < 7; i++)
            {
                float size = UnityEngine.Random.Range(4.5f, 8.5f);
                float side = UnityEngine.Random.Range(-1f, 1f);
                float x = hero.rectTransform.anchoredPosition.x + side * UnityEngine.Random.Range(12f, 30f);
                float y = Ground + UnityEngine.Random.Range(12f, Mathf.Max(18f, Height(hero) * 0.72f));
                var rect = UIFactory.Rect(stageRoot, "Basic Healing Orb", Vector2.zero,
                    new Vector2(x, y), new Vector2(size, size));
                rect.pivot = new Vector2(0.5f, 0.5f);
                var image = rect.gameObject.AddComponent<Image>();
                image.sprite = healOrbSprite;
                image.color = UnityEngine.Random.value < 0.42f
                    ? new Color(1f, 1f, 0.91f, 0.95f)
                    : new Color(0.69f, 1f, 0.72f, 0.95f);
                image.raycastTarget = false;
                healParticles.Add(new HealParticle
                {
                    image = image,
                    velocity = new Vector2(UnityEngine.Random.Range(-9f, 9f), UnityEngine.Random.Range(24f, 43f)),
                    life = UnityEngine.Random.Range(1.15f, 1.8f),
                    alpha = UnityEngine.Random.Range(0.72f, 1f)
                });
            }
        }

        static void EnsureHealingSprites()
        {
            if (healOrbSprite == null)
                healOrbSprite = PixelSprite(9, 9, (x, y) =>
                {
                    float d = Mathf.Sqrt((x - 4) * (x - 4) + (y - 4) * (y - 4));
                    return d <= 1.5f ? 1f : d <= 2.6f ? 0.78f : d <= 3.6f ? 0.34f : 0f;
                });
            if (healGroundSprite == null)
                healGroundSprite = PixelSprite(25, 9, (x, y) =>
                {
                    float dx = (x - 12f) / 12f, dy = (y - 4f) / 4f;
                    float d = dx * dx + dy * dy;
                    return d <= 0.22f ? 0.8f : d <= 0.55f ? 0.48f : d <= 1f ? 0.16f : 0f;
                });
        }

        static Sprite PixelSprite(int width, int height, Func<int, int, float> alphaAt)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alphaAt(x, y)));
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        void TickHealing(float deltaTime)
        {
            if (healGroundGlow != null && healGlowAge < HealGlowLife)
            {
                healGlowAge += deltaTime;
                float t = Mathf.Clamp01(healGlowAge / HealGlowLife);
                float fade = t < 0.72f ? 1f : 1f - (t - 0.72f) / 0.28f;
                healGroundGlow.rectTransform.anchoredPosition =
                    new Vector2(hero.rectTransform.anchoredPosition.x, Ground + 1f);
                healGroundGlow.canvasRenderer.SetAlpha(0.48f * fade);
                if (healGlowAge >= HealGlowLife)
                    healGroundGlow.gameObject.SetActive(false);
            }

            for (int i = healParticles.Count - 1; i >= 0; i--)
            {
                var particle = healParticles[i];
                particle.age += deltaTime;
                if (particle.age >= particle.life || particle.image == null)
                {
                    if (particle.image != null) UnityEngine.Object.Destroy(particle.image.gameObject);
                    healParticles.RemoveAt(i);
                    continue;
                }
                particle.image.rectTransform.anchoredPosition += particle.velocity * deltaTime;
                float t = particle.age / particle.life;
                particle.image.canvasRenderer.SetAlpha(particle.alpha * (1f - t));
            }
        }

        void ClearHealingVfx()
        {
            if (healGroundGlow != null) UnityEngine.Object.Destroy(healGroundGlow.gameObject);
            healGroundGlow = null;
            foreach (var particle in healParticles)
                if (particle.image != null) UnityEngine.Object.Destroy(particle.image.gameObject);
            healParticles.Clear();
            healGlowAge = HealGlowLife;
        }

        void TickPopups(float deltaTime)
        {
            for (int i = popups.Count - 1; i >= 0; i--)
            {
                popupAges[i] += deltaTime;
                if (popupAges[i] >= PopupLife)
                {
                    UnityEngine.Object.Destroy(popups[i].gameObject);
                    popups.RemoveAt(i);
                    popupAges.RemoveAt(i);
                    continue;
                }
                var position = popups[i].rectTransform.anchoredPosition;
                position.y = Mathf.Min(position.y + 90f * deltaTime, frame.rect.height - PopupBox);
                popups[i].rectTransform.anchoredPosition = position;
                popups[i].canvasRenderer.SetAlpha(1f - popupAges[i] / PopupLife);   // fades outline too
            }
        }

        // A burst of little yellow streaks from the middle of whoever took a crit.
        void Spark(float x, float height)
        {
            const int Rays = 7;
            for (int i = 0; i < Rays; i++)
            {
                float angle = i * 360f / Rays + 12f;
                var direction = (Vector2)(Quaternion.Euler(0, 0, angle) * Vector3.right);
                var rect = UIFactory.Rect(stageRoot, "Spark", Vector2.zero,
                    new Vector2(x, Ground + height / 2f) + direction * 18f, new Vector2(22, 6));
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.localRotation = Quaternion.Euler(0, 0, angle);
                var image = rect.gameObject.AddComponent<Image>();
                image.color = new Color(1f, 0.92f, 0.15f);
                sparks.Add(image);
                sparkSpeeds.Add(direction * 170f);
                sparkAges.Add(0f);
            }
        }

        void TickSparks(float deltaTime)
        {
            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                sparkAges[i] += deltaTime;
                if (sparkAges[i] >= SparkLife)
                {
                    UnityEngine.Object.Destroy(sparks[i].gameObject);
                    sparks.RemoveAt(i);
                    sparkSpeeds.RemoveAt(i);
                    sparkAges.RemoveAt(i);
                    continue;
                }
                sparks[i].rectTransform.anchoredPosition += sparkSpeeds[i] * deltaTime;
                sparks[i].canvasRenderer.SetAlpha(1f - sparkAges[i] / SparkLife);
            }
        }

        static void Place(Image actor, float x, float lift) =>
            actor.rectTransform.anchoredPosition = new Vector2(x, Ground + lift);

        // Each enemy's bar stands under its feet; the boss's bar is pinned across the top right.
        // Bars use game time, so they freeze with the rest of the fight.
        void TickEnemyBars(float deltaTime)
        {
            const float SlotGap = 8f;
            for (int i = 0; i < enemyBars.Count; i++)
            {
                var bar = enemyBars[i];
                if (bar.Gone)
                {
                    bar.rect.gameObject.SetActive(false);   // stays in the list so dedicated slots don't shift
                    continue;
                }
                bar.rect.anchorMin = new Vector2(0f, 1f);
                bar.rect.anchorMax = new Vector2(1f, 1f);
                bar.rect.pivot = new Vector2(0.5f, 1f);
                bar.rect.anchoredPosition = new Vector2(0f, -i * (EnemyBar.RowHeight + SlotGap));
                bar.Tick(deltaTime);
            }
        }

        // Shows each enemy's health and debuffs as the log reaches them.
        public void Sync(List<CombatantSnapshot> snapshot)
        {
            int count = Math.Min(snapshot.Count, enemyBars.Count);
            for (int i = 0; i < count; i++)
            {
                enemyBars[i].Show(snapshot[i]);
                if (!snapshot[i].alive) enemyBars[i].Kill();
            }
        }

        // Removes enemies and stands the hero back up.
        public void Clear()
        {
            ClearHealingVfx();
            blades.Clear();
            foreach (var enemy in enemies) UnityEngine.Object.Destroy(enemy.gameObject);
            enemies.Clear();
            foreach (var bar in enemyBars) UnityEngine.Object.Destroy(bar.rect.gameObject);
            enemyBars.Clear();
            leaper = null;
            Rotate(hero, 0f);
            hero.color = HeroColor;
            Place(hero, HeroX, 0f);
            SetCombatZoom(false);
        }

        public void SpawnEnemies(List<string> names)
        {
            Clear();
            foreach (var name in names)
            {
                var actor = Actor(name, ColorFor(name), 0f);
                FitToFrame(actor);
                enemies.Add(actor);
                bool boss = name == Combat.BossName;
                enemyBars.Add(new EnemyBar(enemyBarPanel, name, boss));
            }
            if (enemyBarPanel != null) enemyBarPanel.SetAsLastSibling();
            Approach(0f);
        }

        // progress 0 = just off the right edge, 1 = in fighting position.
        public void Approach(float progress)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                float start = frame.rect.width + 150f + EnemyX(i) - FirstEnemyX;
                float x = Mathf.Lerp(start, EnemyX(i), progress);
                Place(enemies[i], x, progress < 1f ? Step() : 0f);
            }
        }

        // One attack. The attacker leaps in and hangs there, tilting once per hit, until Retreat.
        // While someone is already in, counters and follow-ups happen without another jump.
        public IEnumerator HeroTick(string popup, Action onImpact)
        {
            Popup(popup, HeroX, Size, false);
            // Delay health bar update until the damage number is visible.
            yield return new WaitForSeconds(0.08f);
            if (onImpact != null) onImpact();
            yield return new WaitForSeconds(0.1f);
        }

        public IEnumerator Attack(bool heroAttacks, int enemyIndex, bool defeated, StrikeKind kind,
            string popup, bool crit, bool counter, Action onImpact)
        {
            var enemy = enemies[enemyIndex];
            var attacker = heroAttacks ? hero : enemy;
            var target = heroAttacks ? enemy : hero;
            bool swings = kind != StrikeKind.Tick;   // bleed and poison have no attacker to move

            // Counters are swung from where the hero stands, at the enemy that leapt in.
            if (swings && leaper != attacker && !counter)
            {
                yield return Retreat();
                yield return Leap(attacker, heroAttacks, enemyIndex, target);
            }

            var rest = target.rectTransform.anchoredPosition;
            float lift = rest.y - Ground;
            var normal = target.color;
            float away = heroAttacks ? 1f : -1f;

            const float SwingTime = 0.16f, FlinchTime = 0.18f, Tilt = 13f;
            // Impact near the peak of the forward swing (3/4 through), not at the midpoint.
            // This keeps health bars from dropping before the blow visually lands.
            float impactAt = swings ? 3f * SwingTime / 4f : 0f;
            bool landed = false;
            for (float time = 0; time < impactAt + FlinchTime; time += Time.deltaTime)
            {
                // Wind back, then tip toward the target.
                if (swings)
                    Rotate(attacker, time < SwingTime ? away * Tilt * Mathf.Sin(time / SwingTime * 2f * Mathf.PI) : 0f);

                if (time >= impactAt)
                {
                    if (!landed) { landed = true; Impact(); }
                    float left = 1f - (time - impactAt) / FlinchTime;
                    // A dodge is a bigger sidestep than a flinch.
                    target.rectTransform.anchoredPosition =
                        rest + Vector2.right * (away * (kind == StrikeKind.Miss ? 45f : 18f) * left);
                }
                yield return null;
            }
            if (!landed) Impact();   // a slow frame skipped the whole swing
            Rotate(attacker, 0f);
            target.color = normal;
            target.rectTransform.anchoredPosition = rest;

            if (!defeated) yield break;
            if (leaper == target) leaper = null;
            if (heroAttacks) enemy.gameObject.SetActive(false);
            else hero.color = Color.gray;

            // The number, spark, flash and HP bar all change as the blow lands.
            void Impact()
            {
                onImpact?.Invoke();
                if (kind != StrikeKind.Miss) target.color = new Color(1f, 0.85f, 0.3f);   // hit flash
                if (!string.IsNullOrEmpty(popup)) Popup(popup, rest.x, Height(target) + lift, crit);
                if (crit && kind != StrikeKind.Miss) Spark(rest.x, Height(target) + lift * 2f);
            }
        }

        // How many conjured blades orbit the hero now.
        public void SetBlades(int count) => blades.SetCount(count);

        // A conjured blade flies out and strikes. Unlike Attack, the hero stays where it is.
        public IEnumerator BladeStrike(string kind, int enemyIndex, bool defeated, StrikeKind strikeKind,
            string popup, bool crit, Action onImpact)
        {
            const float FlinchTime = 0.08f;
            var enemy = enemies[enemyIndex];
            var rest = enemy.rectTransform.anchoredPosition;
            float lift = rest.y - Ground;
            var normal = enemy.color;
            Vector2 aim = rest + new Vector2(0f, Height(enemy) * 0.5f);

            yield return blades.Fly(kind, aim);

            onImpact?.Invoke();
            if (strikeKind != StrikeKind.Miss) enemy.color = new Color(1f, 0.85f, 0.3f);   // hit flash
            if (!string.IsNullOrEmpty(popup)) Popup(popup, rest.x, Height(enemy) + lift, crit);
            if (crit && strikeKind != StrikeKind.Miss) Spark(rest.x, Height(enemy) + lift * 2f);
            for (float time = 0; time < FlinchTime; time += Time.deltaTime)
            {
                enemy.rectTransform.anchoredPosition = rest + Vector2.right * (18f * (1f - time / FlinchTime));
                yield return null;
            }
            enemy.color = normal;
            enemy.rectTransform.anchoredPosition = rest;
            if (defeated) enemy.gameObject.SetActive(false);
        }

        const float LeapTime = 0.15f;   // each way

        IEnumerator Leap(Image attacker, bool heroAttacks, int enemyIndex, Image target)
        {
            float home = heroAttacks ? HeroX : EnemyX(enemyIndex);
            float targetX = heroAttacks ? EnemyX(enemyIndex) : HeroX;
            float side = Mathf.Sign(targetX - home);
            float near = targetX - side * (Width(attacker) + Width(target)) * 0.45f;
            float apex = Mathf.Clamp(frame.rect.height - Ground - Height(attacker), 0f, 55f);

            leaper = attacker;
            leaperHome = home;
            for (float time = 0; time < LeapTime; time += Time.deltaTime)
            {
                float t = time / LeapTime;
                Place(attacker, Mathf.Lerp(home, near, t), Mathf.Sin(t * Mathf.PI / 2f) * apex);
                yield return null;
            }
            Place(attacker, near, apex);
        }

        // Jumps whoever leapt in back to their spot.
        public IEnumerator Retreat()
        {
            if (leaper == null) yield break;

            var from = leaper.rectTransform.anchoredPosition;
            for (float time = 0; time < LeapTime; time += Time.deltaTime)
            {
                float t = time / LeapTime;
                Place(leaper, Mathf.Lerp(from.x, leaperHome, t), (from.y - Ground) * Mathf.Cos(t * Mathf.PI / 2f));
                yield return null;
            }
            Place(leaper, leaperHome, 0f);
            leaper = null;
        }

        static void Rotate(Image actor, float degrees) =>
            actor.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -degrees);
    }
}
