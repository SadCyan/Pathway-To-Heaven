using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Spellweaver visual effects for combat.
    // Handles: Arcane stacks, lightning chains, fireballs, frost nova, elemental marks, shields, explosions, etc.
    public sealed class SpellweaverVisuals
    {
        // Constants for timing and sizing
        const float StackGlowLife = 1.2f;
        const float LightningFlightTime = 0.12f;
        const float LightningArcHeight = 24f;
        const float FireballFlightTime = 0.15f;
        const float FireballArcHeight = 32f;
        const float FrostNovaLife = 1.5f;
        const float ExplosionLife = 0.6f;
        const float ShieldGlowLife = 1.0f;

        const float SparkLife = 0.3f;
        const float SparkSpeed = 180f;

        const float PopUpLife = 0.8f;
        const float PopUpBox = 54f;

        // Effect sprites (generated or loaded)
        static Sprite arcaneGlowSprite;
        static Sprite lightningBoltSprite;
        static Sprite fireballSprite;
        static Sprite frostNovaSprite;
        static Sprite explosionSprite;
        static Sprite shieldGlowSprite;
        static Sprite[] elementalMarkSprites3;

        // Arcane stacks visual: a glowing aura around the hero
        class ArcaneGlow
        {
            public Image image;
            public int stacks;
            public float age, life;
            public Color color = new Color(0.55f, 0.4f, 1f, 0.6f);
        }

        // Lightning bolt particle: flies from one enemy to another
        class LightningBolt
        {
            public Image image;
            public Vector2 from, to;
            public float age, life;
            public float arcHeight;
            public Color color;
        }

        // Fireball particle: flies to a target and bursts
        class Fireball
        {
            public Image image;
            public Vector2 from, to;
            public float age, life;
            public float arcHeight;
            public Color color;
        }

        // Frost Nova burst at center of screen
        class FrostNovaEffect
        {
            public Image image;
            public float age, life;
            public Color color = new Color(0.5f, 0.9f, 1f, 0.6f);
            public readonly List<FrostParticle> particles = new List<FrostParticle>();
        }

        // Explosion when burning enemy dies
        class Explosion
        {
            public Image image;
            public Vector2 position;
            public float age, life;
            public Color color = new Color(1f, 0.5f, 0.1f, 0.7f);
            public readonly List<FireParticle> particles = new List<FireParticle>();
        }

        // Shield glow around hero
        class ShieldGlow
        {
            public Image image;
            public float age, life;
            public Color color = new Color(0.35f, 0.78f, 1f, 0.5f);
        }

        // Elemental marks: small icon above enemy head
        class ElementalMark
        {
            public Image image;
            public int targetIndex;
            public Type type; // Fire, Frost, Lightning
            public float age, life;
            public Color color;
        }



        public enum Type { Fire, Frost, Lightning }

        // Lists of active effects
        readonly List<ArcaneGlow> arcaneGlows = new List<ArcaneGlow>();
        readonly List<LightningBolt> lightningBolts = new List<LightningBolt>();
        readonly List<Fireball> fireballs = new List<Fireball>();
        readonly List<FrostNovaEffect> frostNovas = new List<FrostNovaEffect>();
        readonly List<Explosion> explosions = new List<Explosion>();
        readonly List<ShieldGlow> shieldGlow = new List<ShieldGlow>();
        readonly List<ElementalMark> elementalMarks = new List<ElementalMark>();

        readonly List<Image> sparks = new List<Image>();
        readonly List<Vector2> sparkSpeeds = new List<Vector2>();
        readonly List<float> sparkAges = new List<float>();

        readonly RectTransform stageRoot;
        readonly Image hero;

        public SpellweaverVisuals(RectTransform stageRoot, Image hero)
        {
            this.stageRoot = stageRoot;
            this.hero = hero;
        }

        // Initialize effect sprites
        public static void InitializeSprites()
        {
            arcaneGlowSprite = PixelSprite(21, 21, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 10) * (x - 10) + (y - 10) * (y - 10));
                return d <= 3f ? 1f : d <= 6f ? 0.6f : d <= 9f ? 0.3f : 0f;
            });

            lightningBoltSprite = PixelSprite(8, 24, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 4) * (x - 4) + (y - 12) * (y - 12));
                return d <= 1.5f ? 1f : d <= 2.5f ? 0.7f : d <= 3.5f ? 0.4f : 0f;
            });

            fireballSprite = PixelSprite(12, 12, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 6) * (x - 6) + (y - 6) * (y - 6));
                return d <= 2f ? 1f : d <= 3.5f ? 0.7f : d <= 5f ? 0.4f : 0f;
            });

            frostNovaSprite = PixelSprite(16, 16, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 8) * (x - 8) + (y - 8) * (y - 8));
                return d <= 2.5f ? 1f : d <= 4f ? 0.6f : d <= 6f ? 0.3f : 0f;
            });

            explosionSprite = PixelSprite(14, 14, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 7) * (x - 7) + (y - 7) * (y - 7));
                return d <= 2.5f ? 1f : d <= 4f ? 0.7f : d <= 6f ? 0.4f : 0f;
            });

            shieldGlowSprite = PixelSprite(18, 12, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 9) * (x - 9) + (y - 6) * (y - 6));
                return d <= 3f ? 1f : d <= 5f ? 0.6f : d <= 7f ? 0.3f : 0f;
            });

            elementalMarkSprites3 = new Sprite[3];
            elementalMarkSprites3[0] = PixelSprite(8, 8, (x, y) =>
            {
                if (x < 4 || x >= 4) return 0f;
                float dy = y - 4f;
                return Mathf.Abs(dy) <= 2f ? 1f : Mathf.Abs(dy) <= 3.5f ? 0.6f : 0f;
            });
            elementalMarkSprites3[1] = PixelSprite(8, 8, (x, y) =>
            {
                if (x < 4 || x >= 4) return 0f;
                float dy = y - 4f;
                return Mathf.Abs(dy) <= 2f ? 1f : Mathf.Abs(dy) <= 3.5f ? 0.6f : 0f;
            });
            elementalMarkSprites3[2] = PixelSprite(8, 8, (x, y) =>
            {
                if (x < 4 || x >= 4) return 0f;
                float dy = y - 4f;
                return Mathf.Abs(dy) <= 2f ? 1f : Mathf.Abs(dy) <= 3.5f ? 0.6f : 0f;
            });
        }

        // Shared helper: create a sprite from a pixel grid (same as BattleStage.PixelSprite)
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

        public static Sprite GetElementalMarkSprite(Type type)
        {
            switch (type)
            {
                case Type.Fire: return elementalMarkSprites3[0];
                case Type.Frost: return elementalMarkSprites3[1];
                case Type.Lightning: return elementalMarkSprites3[2];
                default: return elementalMarkSprites3[0];
            }
        }

        public static Color GetElementalColor(Type type)
        {
            switch (type)
            {
                case Type.Fire: return new Color(1f, 0.5f, 0.1f);
                case Type.Frost: return new Color(0.5f, 0.9f, 1f);
                case Type.Lightning: return new Color(0.95f, 0.85f, 0.25f);
                default: return new Color(1f, 0.5f, 0.1f);
            }
        }

        // Get the hero's position on screen
        Vector2 HeroPosition()
        {
            return hero.rectTransform.anchoredPosition;
        }

        // Get enemy position on screen
        Vector2 EnemyPosition(int enemyIndex)
        {
            return enemies[enemyIndex].rectTransform.anchoredPosition;
        }

        List<Image> enemies = new List<Image>();

        // Called when battle starts
        public void Reset()
        {
            arcaneGlows.Clear();
            lightningBolts.Clear();
            fireballs.Clear();
            frostNovas.Clear();
            explosions.Clear();
            shieldGlow.Clear();
            elementalMarks.Clear();
            sparks.Clear();
            sparkSpeeds.Clear();
            sparkAges.Clear();

            foreach (var g in arcaneGlows)
                if (g.image != null) UnityEngine.Object.Destroy(g.image.gameObject);
            foreach (var b in lightningBolts)
                if (b.image != null) UnityEngine.Object.Destroy(b.image.gameObject);
            foreach (var f in fireballs)
                if (f.image != null) UnityEngine.Object.Destroy(f.image.gameObject);
            foreach (var fn in frostNovas)
                if (fn.image != null) UnityEngine.Object.Destroy(fn.image.gameObject);
            foreach (var e in explosions)
                if (e.image != null) UnityEngine.Object.Destroy(e.image.gameObject);
            foreach (var s in shieldGlow)
                if (s.image != null) UnityEngine.Object.Destroy(s.image.gameObject);
            foreach (var m in elementalMarks)
                if (m.image != null) UnityEngine.Object.Destroy(m.image.gameObject);
            foreach (var sp in sparks)
                if (sp != null) UnityEngine.Object.Destroy(sp.gameObject);
        }

        // Called when battle ends or phase changes
        public void Clear()
        {
            Reset();
            enemies.Clear();
        }

        // Called when hero gains arcane stacks
        public void ArcaneStacksChanged(int newStacks)
        {
            if (arcaneGlows.Count > 0)
            {
                var glow = arcaneGlows[0];
                glow.stacks = newStacks;
                glow.color = new Color(0.55f, 0.4f, 1f, Mathf.Min(1f, 0.5f + newStacks * 0.05f));
                return;
            }

            var rect = UIFactory.Rect(stageRoot, "Arcane Stack Glow", Vector2.zero,
                HeroPosition(), new Vector2(84f, 84f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = arcaneGlowSprite;
            image.color = new Color(0.55f, 0.4f, 1f, 0.6f);
            image.raycastTarget = false;
            arcaneGlows.Add(new ArcaneGlow
            {
                image = image,
                stacks = newStacks,
                life = StackGlowLife,
                color = image.color
            });
        }

        // Called when a spell trigger occurs (for Spell Echo bonus)
        public void SpellTrigger()
        {
            if (arcaneGlows.Count > 0)
            {
                arcaneGlows[0].age = 0f;
            }
        }

        // Called when Chain Lightning is cast
        public void ChainLightningCasting(int enemyIndex, int jumps, List<int> livingIndices)
        {
            Vector2 from = enemies[enemyIndex].rectTransform.anchoredPosition;
            int current = enemyIndex;
            
            for (int jump = 0; jump < jumps; jump++)
            {
                int next = FindChainTarget(current, livingIndices);
                if (next < 0) break;
                Vector2 to = enemies[next].rectTransform.anchoredPosition;
                
                lightningBolts.Add(new LightningBolt
                {
                    image = CreateBoltSprite(),
                    from = from,
                    to = to,
                    life = LightningFlightTime,
                    arcHeight = LightningArcHeight,
                    color = new Color(0.85f, 0.9f, 1f, 0.9f)
                });
                from = to;
                current = next;
            }
        }

        int FindChainTarget(int fromIndex, List<int> livingIndices)
        {
            var candidates = livingIndices.Where(i => i != fromIndex).ToList();
            if (candidates.Count == 0) return -1;
            return candidates.OrderBy(i => Math.Abs(i - fromIndex)).First();
        }

        Image CreateBoltSprite()
        {
            var rect = UIFactory.Rect(stageRoot, "Lightning Bolt", Vector2.zero,
                Vector2.zero, new Vector2(32f, 96f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = lightningBoltSprite;
            image.color = new Color(0.85f, 0.9f, 1f, 0.9f);
            image.raycastTarget = false;
            return image;
        }

        // Called when Fireball is cast
        public void FireballCasting(int enemyIndex)
        {
            Vector2 from = HeroPosition();
            Vector2 to = EnemyPosition(enemyIndex);

            fireballs.Add(new Fireball
            {
                image = CreateFireballSprite(),
                from = from,
                to = to,
                life = FireballFlightTime,
                arcHeight = FireballArcHeight,
                color = new Color(1f, 0.6f, 0.2f, 0.9f)
            });

            // Create explosion at target
            explosions.Add(new Explosion
            {
                image = CreateExplosionSprite(),
                position = to,
                life = ExplosionLife,
                color = new Color(1f, 0.6f, 0.2f, 0.8f)
            });
        }

        Image CreateFireballSprite()
        {
            var rect = UIFactory.Rect(stageRoot, "Fireball", Vector2.zero,
                Vector2.zero, new Vector2(48f, 48f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = fireballSprite;
            image.color = new Color(1f, 0.6f, 0.2f, 0.9f);
            image.raycastTarget = false;
            return image;
        }

        Image CreateExplosionSprite()
        {
            var rect = UIFactory.Rect(stageRoot, "Explosion", Vector2.zero,
                Vector2.zero, new Vector2(56f, 56f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = explosionSprite;
            image.color = new Color(1f, 0.6f, 0.2f, 0.8f);
            image.raycastTarget = false;
            return image;
        }

        // Called when Frost Nova is cast
        public void FrostNovaCasting()
        {
            Vector2 center = HeroPosition();

            var rect = UIFactory.Rect(stageRoot, "Frost Nova", Vector2.zero,
                center, new Vector2(96f, 96f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = frostNovaSprite;
            image.color = new Color(0.5f, 0.9f, 1f, 0.6f);
            image.raycastTarget = false;

            frostNovas.Add(new FrostNovaEffect
            {
                image = image,
                life = FrostNovaLife,
                color = new Color(0.5f, 0.9f, 1f, 0.6f)
            });

            // Create frost particles radiating outward
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f * Mathf.Deg2Rad;
                float speed = Mathf.Sqrt(UnityEngine.Random.Range(40f, 80f));
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

                var particleRect = UIFactory.Rect(stageRoot, "Frost Particle", Vector2.zero,
                    center, new Vector2(14f, 14f));
                particleRect.pivot = new Vector2(0.5f, 0.5f);
                var particleImage = particleRect.gameObject.AddComponent<Image>();
                particleImage.sprite = frostNovaSprite;
                particleImage.color = new Color(0.5f, 0.9f, 1f, UnityEngine.Random.Range(0.7f, 1f));
                particleImage.raycastTarget = false;

                frostNovas.Last().particles.Add(new FrostParticle
                {
                    image = particleImage,
                    velocity = direction,
                    life = UnityEngine.Random.Range(0.5f, 0.9f)
                });
            }
        }

        class FrostParticle
        {
            public Image image;
            public Vector2 velocity;
            public float life;
        }

        // Called when an enemy with Burn dies
        public void BurnDeath(int enemyIndex)
        {
            Vector2 position = EnemyPosition(enemyIndex);

            explosions.Add(new Explosion
            {
                image = CreateExplosionSprite(),
                position = position,
                life = ExplosionLife,
                color = new Color(1.1f, 0.7f, 0.3f, 0.8f)
            });

            // Fire particles
            for (int i = 0; i < 16; i++)
            {
                float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float speed = Mathf.Sqrt(UnityEngine.Random.Range(50f, 120f));
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

                var rect = UIFactory.Rect(stageRoot, "Fire Particle", Vector2.zero,
                    position, new Vector2(8f, 8f));
                rect.pivot = new Vector2(0.5f, 0.5f);
                var image = rect.gameObject.AddComponent<Image>();
                image.color = new Color(UnityEngine.Random.Range(0.8f, 1f),
                    UnityEngine.Random.Range(0.5f, 0.9f),
                    UnityEngine.Random.Range(0.2f, 0.5f),
                    UnityEngine.Random.Range(0.9f, 1f));
                image.raycastTarget = false;

                explosions.Last().particles.Add(new FireParticle
                {
                    image = image,
                    velocity = direction,
                    life = UnityEngine.Random.Range(0.3f, 0.6f)
                });
            }
        }

        class FireParticle
        {
            public Image image;
            public Vector2 velocity;
            public float life;
        }

        // Called when shield is gained
        public void ShieldGained()
        {
            var rect = UIFactory.Rect(stageRoot, "Shield Glow", Vector2.zero,
                HeroPosition(), new Vector2(72f, 48f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = shieldGlowSprite;
            image.color = new Color(0.35f, 0.78f, 1f, 0.5f);
            image.raycastTarget = false;

            shieldGlow.Add(new ShieldGlow
            {
                image = image,
                life = ShieldGlowLife,
                color = image.color
            });
        }

        // Called when an enemy is marked with elemental mark
        public void ElementalMarkApplied(int enemyIndex, Type type)
        {
            Vector2 position = EnemyPosition(enemyIndex);
            Sprite sprite = GetElementalMarkSprite(type);

            var rect = UIFactory.Rect(stageRoot, "Elemental Mark", Vector2.zero,
                position + new Vector2(0f, -60f), new Vector2(32f, 32f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = GetElementalColor(type);
            image.raycastTarget = false;

            elementalMarks.Add(new ElementalMark
            {
                image = image,
                targetIndex = enemyIndex,
                type = type,
                life = 3f // duration in seconds (visual only)
            });
        }

        // Called for damage (spark effect)
        public void Spark(float x, float height)
        {
            const int Rays = 7;
            for (int i = 0; i < Rays; i++)
            {
                float angle = i * 360f / Rays + 12f;
                var direction = (Vector2)(Quaternion.Euler(0, 0, angle) * Vector3.right);
                var rect = UIFactory.Rect(stageRoot, "Spark", Vector2.zero,
                    new Vector2(x, height), new Vector2(22, 6));
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.localRotation = Quaternion.Euler(0, 0, angle);
                var image = rect.gameObject.AddComponent<Image>();
                image.color = new Color(1f, 0.92f, 0.15f);
                sparks.Add(image);
                sparkSpeeds.Add(direction * SparkSpeed);
                sparkAges.Add(0f);
            }
        }

        // Called for damage text popup
        public void Popup(string word, float x, float y, bool crit)
        {
            bool damage = word.StartsWith("-");
            if (damage && crit)
            {
                int space = word.IndexOf(' ');
                word = space < 0 ? word + "!" : word.Insert(space, "!");
            }

            float actualY = Mathf.Min(y + 4f, stageRoot.rect.height - PopUpBox);
            var text = UIFactory.Label(stageRoot, Vector2.zero, new Vector2(x, actualY),
                new Vector2(260, PopUpBox), damage ? (crit ? 46 : 32) : 28);
            text.rectTransform.pivot = new Vector2(0.5f, 0f);
            text.text = word;
            if (damage) text.color = new Color(1f, 0.16f, 0.16f);
            else text.color = new Color(0.25f, 1f, 0.4f);

            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            popups.Add(text);
            popupAges.Add(0f);
        }

        readonly List<Text> popups = new List<Text>();
        readonly List<float> popupAges = new List<float>();

        // Main tick loop called every frame
        public void Tick(float deltaTime)
        {
            // Arcane stack glow pulse
            if (arcaneGlows.Count > 0)
            {
                var glow = arcaneGlows[0];
                glow.age += deltaTime;
                if (glow.age >= glow.life)
                {
                    glow.image.color = new Color(glow.image.color.r, glow.image.color.g, glow.image.color.b,
                        glow.color.a * (1f - glow.age / glow.life));
                }
                else
                {
                    glow.image.color = new Color(glow.image.color.r, glow.image.color.g, glow.image.color.b,
                        glow.color.a * (0.5f + Mathf.Sin(glow.age * 5f) * 0.3f));
                }
            }

            // Lightning bolts
            for (int i = lightningBolts.Count - 1; i >= 0; i--)
            {
                var bolt = lightningBolts[i];
                bolt.age += deltaTime;
                if (bolt.age >= bolt.life)
                {
                    float a = 1f - bolt.age / bolt.life;
                    bolt.image.color = new Color(bolt.color.r, bolt.color.g, bolt.color.b, a);
                    if (a <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(bolt.image.gameObject);
                        lightningBolts.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    bolt.image.rectTransform.anchoredPosition = LerpPosition(bolt.from, bolt.to, bolt.age / bolt.life, bolt.arcHeight);
                }
            }

            // Fireballs
            for (int i = fireballs.Count - 1; i >= 0; i--)
            {
                var fb = fireballs[i];
                fb.age += deltaTime;
                if (fb.age >= fb.life)
                {
                    float a = 1f - fb.age / fb.life;
                    fb.image.color = new Color(fb.color.r, fb.color.g, fb.color.b, a);
                    if (a <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(fb.image.gameObject);
                        fireballs.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    fb.image.rectTransform.anchoredPosition = LerpPosition(fb.from, fb.to, fb.age / fb.life, fb.arcHeight);
                }
            }

            // Frost Nova
            for (int i = frostNovas.Count - 1; i >= 0; i--)
            {
                var fn = frostNovas[i];
                fn.age += deltaTime;
                if (fn.age >= fn.life)
                {
                    float fadeAlpha = 1f - fn.age / fn.life;
                    fn.image.color = new Color(fn.color.r, fn.color.g, fn.color.b, fadeAlpha);
                    if (fadeAlpha <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(fn.image.gameObject);
                        frostNovas.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    fn.image.color = new Color(fn.color.r, fn.color.g, fn.color.b, 1f - fn.age / fn.life);
                    foreach (var particle in fn.particles)
                    {
                        particle.image.rectTransform.anchoredPosition += particle.velocity * deltaTime;
                        particle.life -= deltaTime;
                        particle.image.color = new Color(particle.image.color.r, particle.image.color.g,
                            particle.image.color.b, particle.life);
                        if (particle.life <= 0)
                        {
                            UnityEngine.Object.Destroy(particle.image.gameObject);
                            fn.particles.Remove(particle);
                        }
                    }
                }
            }

            // Explosions
            for (int i = explosions.Count - 1; i >= 0; i--)
            {
                var exp = explosions[i];
                exp.age += deltaTime;
                if (exp.age >= exp.life)
                {
                    float fadeAlpha = 1f - exp.age / exp.life;
                    exp.image.color = new Color(exp.color.r, exp.color.g, exp.color.b, fadeAlpha);
                    if (fadeAlpha <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(exp.image.gameObject);
                        explosions.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    exp.image.color = new Color(exp.color.r, exp.color.g, exp.color.b, 1f - exp.age / exp.life);
                    foreach (var particle in exp.particles)
                    {
                        particle.image.rectTransform.anchoredPosition += particle.velocity * deltaTime;
                        particle.life -= deltaTime;
                        particle.image.color = new Color(particle.image.color.r, particle.image.color.g,
                            particle.image.color.b, particle.life);
                        if (particle.life <= 0)
                        {
                            UnityEngine.Object.Destroy(particle.image.gameObject);
                            exp.particles.Remove(particle);
                        }
                    }
                }
            }

            // Shield glow
            if (shieldGlow.Count > 0)
            {
                var sg = shieldGlow[0];
                sg.age += deltaTime;
                if (sg.age >= sg.life)
                {
                    float fadeAlpha = sg.color.a * (1f - sg.age / sg.life);
                    sg.image.color = new Color(sg.color.r, sg.color.g, sg.color.b, fadeAlpha);
                    if (fadeAlpha <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(sg.image.gameObject);
                        shieldGlow.RemoveAt(0);
                    }
                }
                else
                {
                    sg.image.color = new Color(sg.color.r, sg.color.g, sg.color.b,
                        sg.color.a * (0.5f + Mathf.Sin(sg.age * 4f) * 0.3f));
                }
            }

            // Elemental marks
            for (int i = elementalMarks.Count - 1; i >= 0; i--)
            {
                var mark = elementalMarks[i];
                mark.age += deltaTime;
                if (mark.age >= mark.life)
                {
                    float fadeAlpha = mark.color.a * (1f - mark.age / mark.life);
                    mark.image.color = new Color(mark.image.color.r, mark.image.color.g,
                        mark.image.color.b, fadeAlpha);
                    if (fadeAlpha <= 0.05f)
                    {
                        UnityEngine.Object.Destroy(mark.image.gameObject);
                        elementalMarks.RemoveAt(i);
                        continue;
                    }
                }
                else
                {
                    mark.image.color = new Color(mark.image.color.r, mark.image.color.g,
                        mark.image.color.b, mark.color.a * (1f - mark.age / mark.life));
                    mark.image.rectTransform.anchoredPosition += new Vector2(0f, -2f * deltaTime);
                }
            }

            // Sparks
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
                sparks[i].color = new Color(sparks[i].color.r, sparks[i].color.g,
                    sparks[i].color.b, 1f - sparkAges[i] / SparkLife);
            }

            // Popups
            for (int i = popups.Count - 1; i >= 0; i--)
            {
                popupAges[i] += deltaTime;
                if (popupAges[i] >= PopUpLife)
                {
                    UnityEngine.Object.Destroy(popups[i].gameObject);
                    popups.RemoveAt(i);
                    popupAges.RemoveAt(i);
                    continue;
                }
                var position = popups[i].rectTransform.anchoredPosition;
                position.y = Mathf.Min(position.y + 90f * deltaTime, stageRoot.rect.height - PopUpBox);
                popups[i].rectTransform.anchoredPosition = position;
                popups[i].color = new Color(popups[i].color.r, popups[i].color.g,
                    popups[i].color.b, 1f - popupAges[i] / PopUpLife);
            }
        }

        Vector2 LerpPosition(Vector2 from, Vector2 to, float t, float arcHeight)
        {
            Vector2 dir = to - from;
            float distance = dir.magnitude;
            if (distance < 0.001f) return from;

            float x = Mathf.Lerp(from.x, to.x, t);
            float y = Mathf.Lerp(from.y, to.y, t) + arcHeight * Mathf.Sin(t * Mathf.PI);

            return new Vector2(x, y);
        }

        // Called when enemies are spawned
        public void OnEnemiesSpawned(List<Image> enemyImages)
        {
            enemies = enemyImages;
        }

        // Called when an enemy is defeated
        public void OnEnemyDefeated(int enemyIndex)
        {
            // Clean up any marks on the defeated enemy
            for (int i = elementalMarks.Count - 1; i >= 0; i--)
            {
                if (elementalMarks[i].targetIndex == enemyIndex)
                {
                    elementalMarks.RemoveAt(i);
                }
            }
        }
    }
}