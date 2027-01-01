using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The pause menu. The pause button at the top right opens it, and it holds the fight still until
    // Resume. Tabs run down the left side and the right side shows the chosen one: Resume closes the
    // menu, the others swap the right side and leave it open. It replaces the old menu button and its
    // dropdown, so Settings, Abandon Run and Main Menu all live here now.
    public partial class GameController
    {
        enum PauseTab { Status, CombatLog, Settings, Abandon, MainMenu }

        const float Edge = 20f;
        const float HpWidth = 720f, HpHeight = 76f, MenuWidth = 88f;
        // The HP bar is centred, so keep clear on both sides for the pause button (top right).
        const float RightReserve = 2f * (Edge + MenuWidth + 24f);

        // Layout, on the 1080x1920 reference screen.
        const float PanelWidth = 1000f, PanelHeight = 1500f;
        const float TabX = -370f, TabWidth = 230f, TabHeight = 170f, TabStep = 190f;
        const float ContentX = 122.5f, ContentWidth = 715f, ContentMargin = 30f;
        const float HeaderHeight = 110f, StatusRowHeight = 120f;
        const string AbandonBody = "Abandon this run? It ends immediately and you will not choose a soulbound item from it.";

        static readonly Color PanelColor = new Color(0.13f, 0.11f, 0.24f);
        static readonly Color TabColor = new Color(0.25f, 0.23f, 0.35f);
        static readonly Color TabSelected = new Color(0.42f, 0.36f, 0.62f);
        static readonly Color ResumeColor = new Color(0.25f, 0.6f, 0.35f);
        static readonly Color PauseHeldColor = new Color(0.85f, 0.6f, 0.1f);
        static readonly Color RowColor = new Color(0.1f, 0.08f, 0.16f, 0.9f);
        static readonly Color BuffOutline = Color.white;
        static readonly Color DebuffOutline = new Color(0.55f, 0.05f, 0.08f);
        static readonly Color NoteColor = new Color(0.8f, 0.8f, 0.9f);
        static readonly Vector2 TopRight = new Vector2(1f, 1f);

        RectTransform overlay, hpFrame, confirmPopup, pauseMenu, pauseContent;
        Button pauseButton, slowerButton, fasterButton, autoButton;
        Text speedValue;
        bool pauseHeld;   // the pause menu is open, and the game with it
        PauseTab pauseTab = PauseTab.Status;   // stays on the last tab chosen
        readonly Dictionary<PauseTab, Button> pauseTabs = new Dictionary<PauseTab, Button>();

        // While one of these is open the game holds still.
        bool Paused => pauseMenu != null || confirmPopup != null || statsPopup != null;

        // Everything stops while a popup is open or the game is paused by hand.
        bool Frozen => Paused || pauseHeld;

        // Places the fixed run screen. Done in code so that a scene baked before this layout
        // gets it too.
        void ApplyRunLayout()
        {
            // Speed and auto-roll moved into Settings.
            foreach (var name in new[] { "SpeedText", "SlowerButton", "FasterButton", "AutoButton" })
                if (root.Find(name) is Transform old)
                {
                    if (Application.isPlaying) Destroy(old.gameObject);
                    else DestroyImmediate(old.gameObject);
                }

            hpFrame = (RectTransform)root.Find("HPBar");
            Place(hpFrame, Top, new Vector2(0, -Edge));
            healthBar?.SetShieldSlot(-hpFrame.sizeDelta.x / 2f - 12f - 38f);
            var xpFrame = (RectTransform)root.Find("XPBar");
            Place(xpFrame, Top, new Vector2(-hpFrame.sizeDelta.x / 2f + 120f, -100));
            var statsBtn = (RectTransform)root.Find("StatsButton");
            if (statsBtn != null)
            {
                Place(statsBtn, Bottom, new Vector2(365, 90));
                statsBtn.sizeDelta = new Vector2(200, 140);
                var statsLabel = statsBtn.GetComponentInChildren<Text>();
                if (statsLabel != null) statsLabel.text = "GEAR";
            }
            var world = root.Find("WorldLabel") as RectTransform;
            if (world != null)
            {
                float xpRight = xpFrame.anchoredPosition.x + xpFrame.sizeDelta.x / 2f;
                float labelWidth = Mathf.Max(1f, root.rect.width / 2f - 20f - xpRight - 12f);
                world.anchorMin = world.anchorMax = world.pivot = new Vector2(1f, 1f);
                world.anchoredPosition = new Vector2(-20f, -100f);
                world.sizeDelta = new Vector2(labelWidth, 28f);
            }
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
        }

        // Built when the game starts rather than baked.
        void BuildOverlay()
        {
            overlay = UIFactory.Rect(root, "RunOverlay", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(overlay);

            // Top right. Parented to the overlay so it stays above the combat dim.
            pauseButton = UIFactory.Button(overlay, TopRight, new Vector2(-Edge, -Edge),
                new Vector2(MenuWidth, HpHeight), "", TogglePause, "PauseButton");
            UIFactory.Rounded(pauseButton.image, TabColor);
            UIFactory.Box(pauseButton.transform, "BarLeft", new Vector2(-12f, 0f), new Vector2(12f, 44f), Color.white);
            UIFactory.Box(pauseButton.transform, "BarRight", new Vector2(12f, 0f), new Vector2(12f, 44f), Color.white);
        }

        void TickRunMenu()
        {
            if (overlay == null) return;
            overlay.SetAsLastSibling();
            pauseButton.gameObject.SetActive(save.run.active && menu == null);

            // On a narrow safe area the HP bar gives way to the pause button.
            float width = Mathf.Max(1f, Mathf.Min(HpWidth, root.rect.width - RightReserve));
            if (!Mathf.Approximately(hpFrame.sizeDelta.x, width))
                hpFrame.sizeDelta = new Vector2(width, HpHeight);
            healthBar?.SetShieldSlot(-width / 2f - 12f - 38f);
            var xpFrame = (RectTransform)root.Find("XPBar");
            xpFrame.anchoredPosition = new Vector2(-width / 2f + 120f, -100f);
            var world = root.Find("WorldLabel") as RectTransform;
            if (world != null)
            {
                float xpRight = xpFrame.anchoredPosition.x + xpFrame.sizeDelta.x / 2f;
                float labelWidth = Mathf.Max(1f, root.rect.width / 2f - 20f - xpRight - 12f);
                world.anchorMin = world.anchorMax = world.pivot = new Vector2(1f, 1f);
                world.anchoredPosition = new Vector2(-20f, -100f);
                world.sizeDelta = new Vector2(labelWidth, 28f);
            }
        }

        // ---------- Opening and closing ----------

        void TogglePause()
        {
            if (!save.run.active) return;
            SetPaused(!pauseHeld);
        }

        // Holds the whole fight, including the animation in progress, until resumed. Opening it shows
        // the pause menu; closing it removes the menu. The pause button itself stays on top, so a
        // second tap on it resumes.
        void SetPaused(bool held)
        {
            pauseHeld = held;
            if (pauseMenu != null) Destroy(pauseMenu.gameObject);
            pauseMenu = null;
            pauseContent = null;
            pauseTabs.Clear();
            speedValue = null;
            slowerButton = fasterButton = autoButton = null;
            if (held) OpenPauseMenu();
            if (pauseButton != null) pauseButton.image.color = held ? PauseHeldColor : TabColor;
            ApplySettings();
        }

        // The dim takes every tap, so the board underneath is never touched. Tapping the dim does not
        // resume, so a stray tap in the middle of a fight does nothing.
        void OpenPauseMenu()
        {
            CloseTooltip();
            pauseMenu = UIFactory.Rect(overlay, "PauseMenu", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(pauseMenu);

            var dim = UIFactory.Box(pauseMenu, "Dim", Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.75f));
            UIFactory.Stretch(dim.rectTransform);

            var panel = UIFactory.Box(pauseMenu, "Panel", Vector2.zero, new Vector2(PanelWidth, PanelHeight),
                PanelColor).rectTransform;
            BuildPauseTabs(panel);
            pauseContent = UIFactory.Rect(panel, "Content", Middle, new Vector2(ContentX, 0f),
                new Vector2(ContentWidth, PanelHeight - 2f * ContentMargin));
            ShowPauseTab(pauseTab);
        }

        // Resume first, then the tabs, top to bottom on the left side.
        void BuildPauseTabs(RectTransform panel)
        {
            pauseTabs.Clear();
            float y = -30f;
            PauseTabButton(panel, ref y, "Resume", () => SetPaused(false), "TabResume").image.color = ResumeColor;
            pauseTabs[PauseTab.Status] = PauseTabButton(panel, ref y, "Status",
                () => ShowPauseTab(PauseTab.Status), "TabStatus");
            pauseTabs[PauseTab.CombatLog] = PauseTabButton(panel, ref y, "Combat Log",
                () => ShowPauseTab(PauseTab.CombatLog), "TabCombatLog");
            pauseTabs[PauseTab.Settings] = PauseTabButton(panel, ref y, "Settings",
                () => ShowPauseTab(PauseTab.Settings), "TabSettings");
            pauseTabs[PauseTab.Abandon] = PauseTabButton(panel, ref y, "Abandon Run",
                () => ShowPauseTab(PauseTab.Abandon), "TabAbandon");
            pauseTabs[PauseTab.MainMenu] = PauseTabButton(panel, ref y, "Main Menu",
                () => ShowPauseTab(PauseTab.MainMenu), "TabMainMenu");
            RefreshPauseTabs();
        }

        Button PauseTabButton(RectTransform panel, ref float y, string caption, Action onTap, string name)
        {
            var button = UIFactory.Button(panel, Top, new Vector2(TabX, y), new Vector2(TabWidth, TabHeight),
                caption, () => onTap(), name);
            button.GetComponentInChildren<Text>().fontSize = 34;
            y -= TabStep;
            return button;
        }

        void RefreshPauseTabs()
        {
            foreach (var pair in pauseTabs)
            {
                bool selected = pair.Key == pauseTab;
                if (pair.Key == PauseTab.Abandon)
                    pair.Value.image.color = selected ? new Color(0.8f, 0.3f, 0.25f) : ConfirmPopup.Warning;
                else
                    pair.Value.image.color = selected ? TabSelected : TabColor;
            }
        }

        // Swaps the right side for the chosen tab. The game stays held throughout.
        void ShowPauseTab(PauseTab tab)
        {
            CloseEffectTooltip();
            pauseTab = tab;
            RefreshPauseTabs();
            if (pauseContent == null) return;

            // Hidden at once so the new page never lays out next to the old one.
            for (int i = pauseContent.childCount - 1; i >= 0; i--)
            {
                var old = pauseContent.GetChild(i).gameObject;
                old.SetActive(false);
                Destroy(old);
            }

            speedValue = null;
            slowerButton = fasterButton = autoButton = null;
            switch (tab)
            {
                case PauseTab.Status: BuildStatus(pauseContent); break;
                case PauseTab.CombatLog: BuildFullLog(pauseContent); break;
                case PauseTab.Settings: BuildSettings(pauseContent); break;
                case PauseTab.Abandon: BuildAbandon(pauseContent); break;
                default: BuildMainMenuTab(pauseContent); break;
            }
        }

        // ---------- Status ----------

        // The hero's buffs and debuffs as they stand now. Only meaningful during a fight, so outside one
        // the page says so.
        void BuildStatus(RectTransform c)
        {
            PauseHeader(c, "Status");
            if (!inCombatFocus)
            {
                PauseNote(c, "Not in combat.\nBuffs and debuffs show here during a fight.", Vector2.zero);
                return;
            }

            var effects = BuffsPanel.StatusOrder(buffs?.Current);
            if (effects.Count == 0)
            {
                PauseNote(c, "No buffs or debuffs right now.", Vector2.zero);
                return;
            }

            var view = ScrollView(c, out var scroll);
            var rows = UIFactory.Rect(view, "Rows", Top, Vector2.zero, Vector2.zero);
            rows.anchorMin = new Vector2(0f, 1f);
            rows.anchorMax = new Vector2(1f, 1f);
            rows.pivot = new Vector2(0.5f, 1f);
            rows.sizeDelta = new Vector2(-30f, 0f);   // inset so the scrollbar sits clear
            rows.anchoredPosition = Vector2.zero;
            var column = UIFactory.Ensure<VerticalLayoutGroup>(rows);
            column.padding = new RectOffset(0, 0, 12, 12);
            column.spacing = 12f;
            column.childControlWidth = true;
            column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;
            UIFactory.Ensure<ContentSizeFitter>(rows).verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = rows;

            foreach (var effect in effects) StatusRow(rows, effect);
            Canvas.ForceUpdateCanvases();
            scroll.verticalNormalizedPosition = 1f;   // the top of the list
        }

        // One effect: its icon, name, what is left of it, and whether it helps or hurts.
        void StatusRow(Transform parent, ActiveEffect effect)
        {
            var def = EffectsRegistry.Find(effect.id);
            bool debuff = def.kind == EffectKind.Debuff;

            var row = UIFactory.Box(parent, "Row", Vector2.zero, Vector2.zero, RowColor).rectTransform;
            var height = UIFactory.Ensure<LayoutElement>(row);
            height.minHeight = StatusRowHeight;
            height.preferredHeight = StatusRowHeight;
            var outline = UIFactory.Ensure<Outline>(row);
            outline.effectColor = debuff ? DebuffOutline : BuffOutline;
            outline.effectDistance = new Vector2(3f, -3f);

            // The icon owns a dedicated left column; text begins well clear of its right edge.
            var tap = UIFactory.Button(row, Middle, Vector2.zero, Vector2.zero, "", () => ShowEffectTooltip(effect), "EffectTap");
            UIFactory.Stretch((RectTransform)tap.transform);
            tap.image.color = new Color(1f, 1f, 1f, 0f);
            tap.transition = Selectable.Transition.None;
            var icon = UIFactory.Box(row, "Icon", new Vector2(0f, 0.5f), new Vector2(58f, 0f),
                new Vector2(84f, 84f), def.iconColor);
            var iconImage = icon.GetComponent<Image>();
            var effectSprite = def.icon;
            var glyph = UIFactory.Label(icon.transform, Middle, Vector2.zero, new Vector2(84f, 84f), 26, "Glyph");
            if (effectSprite != null)
            {
                iconImage.sprite = effectSprite;
                iconImage.preserveAspect = true;
                iconImage.color = Color.white;
                glyph.gameObject.SetActive(false);
            }
            else glyph.text = def.glyph;

            var name = UIFactory.Label(row, new Vector2(0f, 0.5f), new Vector2(158f, 22f),
                new Vector2(360f, 48f), 34, "Name");
            name.alignment = TextAnchor.MiddleLeft;
            name.text = def.name;

            var detail = UIFactory.Label(row, new Vector2(0f, 0.5f), new Vector2(158f, -26f),
                new Vector2(360f, 40f), 26, "Detail");
            detail.alignment = TextAnchor.MiddleLeft;
            detail.color = NoteColor;
            detail.text = EffectDetail(effect);

            var kind = UIFactory.Label(row, new Vector2(1f, 0.5f), new Vector2(-16f, 0f),
                new Vector2(150f, 46f), 26, "Kind");
            kind.alignment = TextAnchor.MiddleRight;
            kind.color = debuff ? new Color(1f, 0.5f, 0.5f) : new Color(0.7f, 1f, 0.75f);
            kind.text = debuff ? "DEBUFF" : "BUFF";
            tap.transform.SetAsLastSibling();
        }

        RectTransform effectTooltip;

        void ShowEffectTooltip(ActiveEffect effect)
        {
            CloseEffectTooltip();
            var def = EffectsRegistry.Find(effect.id);
            if (def == null || pauseMenu == null) return;
            effectTooltip = UIFactory.Box(pauseMenu, "EffectTooltip", Middle, Vector2.zero,
                new Vector2(650f, 430f), PanelColor).rectTransform;
            var outline = UIFactory.Ensure<Outline>(effectTooltip);
            outline.effectColor = def.kind == EffectKind.Debuff ? DebuffOutline : BuffOutline;
            outline.effectDistance = new Vector2(3f, -3f);
            var heading = UIFactory.Label(effectTooltip, new Vector2(0.5f, 1f), new Vector2(0f, -48f),
                new Vector2(570f, 62f), 34, "Title");
            heading.text = def.name;
            heading.alignment = TextAnchor.MiddleCenter;
            var type = UIFactory.Label(effectTooltip, new Vector2(0.5f, 1f), new Vector2(0f, -112f),
                new Vector2(570f, 42f), 24, "Type");
            type.text = def.kind == EffectKind.Debuff ? "DEBUFF" : "BUFF";
            type.color = def.kind == EffectKind.Debuff ? new Color(1f, 0.5f, 0.5f) : new Color(0.7f, 1f, 0.75f);
            type.alignment = TextAnchor.MiddleCenter;
            var body = UIFactory.Label(effectTooltip, Middle, new Vector2(0f, -10f),
                new Vector2(550f, 170f), 25, "Description");
            body.text = EffectDescription(effect.id);
            body.alignment = TextAnchor.MiddleCenter;
            body.color = NoteColor;
            var duration = UIFactory.Label(effectTooltip, new Vector2(0.5f, 0f), new Vector2(0f, 108f),
                new Vector2(550f, 48f), 23, "Duration");
            duration.text = EffectDetail(effect);
            duration.alignment = TextAnchor.MiddleCenter;
            UIFactory.Button(effectTooltip, new Vector2(0.5f, 0f), new Vector2(0f, 42f),
                new Vector2(220f, 76f), "CLOSE", CloseEffectTooltip);
        }

        void CloseEffectTooltip()
        {
            if (effectTooltip != null) Destroy(effectTooltip.gameObject);
            effectTooltip = null;
        }

        static string EffectDescription(string id)
        {
            switch (id)
            {
                case EffectsRegistry.SpiritWolf: return "A Spirit Wolf fights alongside you, dealing damage to your enemies while it remains active.";
                case EffectsRegistry.RiteWolf: return "A Rite Wolf fights alongside you and applies its rite effect while it remains active.";
                case EffectsRegistry.SparkWisp: return "A Spark Wisp supports you with its active summon effect.";
                case EffectsRegistry.HealingTotem: return "A Healing Totem restores your health while it remains active.";
                case EffectsRegistry.StoneTotem: return "A Stone Totem provides defensive support while it remains active.";
                case EffectsRegistry.AvatarOfTheWild: return "The Avatar of the Wild summon empowers you while it remains active.";
                case EffectsRegistry.Shield: return "Absorbs incoming damage before it reduces your health.";
                case EffectsRegistry.Immune: return "Prevents incoming negative status effects while active.";
                case EffectsRegistry.Blind: return "Reduces accuracy, causing attacks to miss more often.";
                case EffectsRegistry.Silence: return "Prevents the use of abilities that require magic.";
                case EffectsRegistry.Frostbite: return "Frostbite deals ongoing cold damage and weakens the target.";
                case EffectsRegistry.Battered: return "Battered leaves the target weakened and more vulnerable.";
                case EffectsRegistry.Exposed: return "Exposed makes the target more vulnerable to incoming attacks.";
                case EffectsRegistry.Dazed: return "Dazed disrupts the target and can cause its action to miss.";
                case EffectsRegistry.DefenseShred: return "Reduces the target's defense.";
                case EffectsRegistry.ContractTarget: return "Marks the target as the focus of your Assassin's Contract.";
                case EffectsRegistry.ArcaneStacks: return "Stores Arcane power used to strengthen your spell effects.";
                case EffectsRegistry.Poison: return "Poison deals damage over time.";
                case EffectsRegistry.Bleed: return "Bleeding causes damage over time.";
                case EffectsRegistry.Burn: return "Burning deals damage over time.";
                case EffectsRegistry.Freeze: return "Frozen prevents normal action while the effect lasts.";
                case EffectsRegistry.Chilled: return "Chilled reduces the target's combat effectiveness.";
                case EffectsRegistry.Shocked: return "Shocked leaves the target vulnerable to electrical effects.";
                case EffectsRegistry.ManaBurn: return "Mana Burn drains or disrupts magical resources.";
                case EffectsRegistry.Hypothermia: return "Hypothermia weakens the target through severe cold.";
                case EffectsRegistry.ExplosiveRune: return "An explosive rune is attached and will trigger its effect.";
                case EffectsRegistry.Stagger: return "Staggered disrupts the target's next action.";
                case EffectsRegistry.SparkMark: return "A Spark Mark primes the target for follow-up spark effects.";
                case EffectsRegistry.SmolderingSpark: return "Smoldering Spark applies its ongoing spark damage effect.";
                case EffectsRegistry.OrbitShred: return "Reduces the target's defense.";
                case EffectsRegistry.DuelistShred: return "Reduces the target's defense.";
                case EffectsRegistry.Momentum: return "Builds momentum, increasing the benefit of your Shadowblade techniques.";
                case EffectsRegistry.Echoes: return "Stores Umbral Echoes for empowered Shadowblade techniques.";
                case EffectsRegistry.Shadows: return "Court Shadows are accumulated for Shadowblade effects.";
                case EffectsRegistry.Contract: return "An Assassin's Contract is active on your current target.";
                case EffectsRegistry.Marked: return "The target is marked for death and is easier to finish.";
                case EffectsRegistry.Zeal: return "Zeal builds power for Paladin attacks and abilities.";
                case EffectsRegistry.Penance: return "Penance stacks empower your Paladin effects.";
                case EffectsRegistry.Radiance: return "Radiance empowers your Paladin support effects.";
                case EffectsRegistry.Charge: return "Stores Charge for a stronger Paladin follow-up.";
                case EffectsRegistry.Trance: return "Trance strengthens your Paladin combat effects.";
                case EffectsRegistry.Crusade: return "Crusade builds power for your Paladin attacks.";
                case EffectsRegistry.Wrathful: return "Wrathful stacks empower your Paladin damage.";
                case EffectsRegistry.Banner: return "Your banner is active and provides its party benefit.";
                case EffectsRegistry.Sanctum: return "Sanctum strengthens your defensive support.";
                case EffectsRegistry.Spirit: return "Spirit empowers your Paladin's spiritual effects.";
                case EffectsRegistry.Stalwart: return "Stalwart strengthens your defenses.";
                case EffectsRegistry.Blessing: return "A blessing is active and provides its associated benefit.";
                case EffectsRegistry.OrbitingBlades: return "Blades orbit you and strike as your Blade Charmer effects trigger.";
                case EffectsRegistry.Tempo: return "Tempo stacks build toward stronger Blade Charmer cadence effects.";
                case EffectsRegistry.Armory: return "Armory stacks strengthen your Blade Charmer weapon and defense effects.";
                case EffectsRegistry.ArcaneTempo: return "Arcane Tempo stacks improve your cadence and arcane effects.";
                case EffectsRegistry.Ward: return "Warding Cadence reduces damage taken.";
                case EffectsRegistry.Sentinel: return "Mirror Sentinel reduces incoming damage for its remaining duration.";
                case EffectsRegistry.Focus: return "Focus builds toward stronger Duelist attacks.";
                case EffectsRegistry.Flow: return "Flow stacks empower your Duelist techniques.";
                case EffectsRegistry.CritDamageStacks: return "Increases the damage dealt by critical hits.";
                case EffectsRegistry.BlindMiss: return "Blinding Dance causes enemies to miss more often.";
                case EffectsRegistry.LastStand: return "Last Stand grants its defensive and recovery effects.";
                default: return "This effect is currently applied to you. Its displayed stacks and remaining turns are shown below.";
            }
        }

        // "3 stacks, 2 turns left", or "Lasts until removed" for an effect with neither.
        static string EffectDetail(ActiveEffect effect)
        {
            var parts = new List<string>();
            if (effect.stacks > 1) parts.Add(effect.stacks + " stacks");
            if (effect.turns > 0) parts.Add(effect.turns == 1 ? "1 turn left" : effect.turns + " turns left");
            return parts.Count == 0 ? "Lasts until removed" : string.Join(", ", parts);
        }

        // ---------- Combat Log ----------

        // The whole record of the current fight, scrolled to the newest line. It is the same record the
        // board shows, so it is frozen while the game is held.
        void BuildFullLog(RectTransform c)
        {
            PauseHeader(c, "Combat Log");
            if (logEntries.Count == 0)
            {
                PauseNote(c, "No combat has been logged yet.", Vector2.zero);
                return;
            }

            var view = ScrollView(c, out var scroll);
            var text = UIFactory.Label(view, Top, Vector2.zero, new Vector2(ContentWidth - 40f, 0f), 28, "FullLogText");
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = string.Join("\n", logEntries);
            var content = text.rectTransform;
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(-40f, 0f);
            content.anchoredPosition = Vector2.zero;
            UIFactory.Ensure<ContentSizeFitter>(text).verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;

            Canvas.ForceUpdateCanvases();
            scroll.verticalNormalizedPosition = 0f;   // 0 is the newest line
        }

        // A clipped, vertically scrolling view under the page header with a slim scrollbar. The caller
        // sets scroll.content.
        RectTransform ScrollView(RectTransform parent, out ScrollRect scroll)
        {
            var view = UIFactory.Rect(parent, "Scroll", Middle, Vector2.zero, Vector2.zero);
            view.anchorMin = Vector2.zero;
            view.anchorMax = Vector2.one;
            view.offsetMin = Vector2.zero;
            view.offsetMax = new Vector2(0f, -HeaderHeight);
            UIFactory.Ensure<Image>(view).color = new Color(0f, 0f, 0f, 0.2f);
            UIFactory.Ensure<RectMask2D>(view);

            scroll = UIFactory.Ensure<ScrollRect>(view);
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.inertia = true;
            scroll.scrollSensitivity = 40f;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            var barRect = UIFactory.Rect(view, "Scrollbar", Middle, Vector2.zero, Vector2.zero);
            barRect.anchorMin = new Vector2(1f, 0f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(1f, 0.5f);
            barRect.sizeDelta = new Vector2(10f, 0f);
            barRect.anchoredPosition = new Vector2(-4f, 0f);
            UIFactory.Ensure<Image>(barRect).color = new Color(1f, 1f, 1f, 0.12f);
            var handle = UIFactory.Rect(barRect, "Handle", Top, Vector2.zero, new Vector2(10f, 90f));
            var handleImage = UIFactory.Ensure<Image>(handle);
            handleImage.color = new Color(0.8f, 0.8f, 0.9f, 0.65f);
            var bar = UIFactory.Ensure<Scrollbar>(barRect);
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.handleRect = handle;
            bar.targetGraphic = handleImage;
            scroll.verticalScrollbar = bar;
            return view;
        }

        // ---------- Settings ----------

        void BuildSettings(RectTransform c)
        {
            PauseHeader(c, "Settings");

            UIFactory.Label(c, Middle, new Vector2(-200f, 170f), new Vector2(260f, 100f), 38, "SpeedLabel").text = "Game Speed";
            slowerButton = UIFactory.Button(c, Middle, new Vector2(20f, 170f), new Vector2(120f, 110f), "-",
                () => ChangeSpeed(-0.5f), "SlowerButton");
            speedValue = UIFactory.Label(c, Middle, new Vector2(150f, 170f), new Vector2(130f, 100f), 40, "SpeedValue");
            fasterButton = UIFactory.Button(c, Middle, new Vector2(280f, 170f), new Vector2(120f, 110f), "+",
                () => ChangeSpeed(0.5f), "FasterButton");

            UIFactory.Label(c, Middle, new Vector2(-200f, 20f), new Vector2(260f, 100f), 38, "AutoLabel").text = "Auto-roll";
            autoButton = UIFactory.Button(c, Middle, new Vector2(150f, 20f), new Vector2(360f, 110f), "",
                ToggleAutoRoll, "AutoRollButton");

            PauseNote(c, "Auto-roll rolls for you whenever you could press Roll, and waits when your input is needed.",
                new Vector2(0f, -120f), 26);
            ApplySettings();
        }

        // 1.0x to 4.0x in half steps.
        void ChangeSpeed(float step)
        {
            save.meta.gameSpeed = Mathf.Clamp(save.meta.gameSpeed + step, 1f, MaxSpeed);
            SaveSystem.Save(save);
            ApplySettings();
        }

        void ToggleAutoRoll()
        {
            save.meta.autoRoll = !save.meta.autoRoll;
            SaveSystem.Save(save);
            ApplySettings();
        }

        // Sets the game speed, or stops time while something is open, and keeps the Settings labels
        // current while that tab is showing.
        void ApplySettings()
        {
            // Every animation and wait runs on game time, so this speeds them all up.
            // The combat overheat multiplier stacks on top of the saved speed; the saved
            // value itself is untouched, so Settings keeps showing the player's choice.
            float combatBoost = BattleArena.Instance != null ? BattleArena.Instance.CombatSpeedMultiplier : 1f;
            Time.timeScale = Frozen ? 0f : save.meta.gameSpeed * combatBoost;
            if (speedValue == null) return;

            speedValue.text = save.meta.gameSpeed.ToString("0.0", CultureInfo.InvariantCulture) + "x";
            slowerButton.interactable = save.meta.gameSpeed > 1f;
            fasterButton.interactable = save.meta.gameSpeed < MaxSpeed;
            autoButton.GetComponentInChildren<Text>().text = save.meta.autoRoll ? "ON" : "OFF";
            autoButton.image.color = save.meta.autoRoll
                ? new Color(0.25f, 0.6f, 0.35f)
                : TabColor;
        }

        // ---------- Abandon Run and Main Menu ----------

        void BuildAbandon(RectTransform c)
        {
            PauseHeader(c, "Abandon Run");
            PauseNote(c, AbandonBody, new Vector2(0f, 120f));
            UIFactory.Button(c, Middle, new Vector2(0f, -180f), new Vector2(600f, 140f), "Abandon Run", () =>
                Ask("Abandon Run", AbandonBody, "Abandon Run", AbandonToMenu), "AbandonButton")
                .image.color = ConfirmPopup.Warning;
        }

        void BuildMainMenuTab(RectTransform c)
        {
            PauseHeader(c, "Main Menu");
            PauseNote(c, "Your run is saved. Continue it from the main menu at any time.", new Vector2(0f, 120f));
            UIFactory.Button(c, Middle, new Vector2(0f, -180f), new Vector2(600f, 140f), "Go to Main Menu",
                LeaveToMenu, "MainMenuButton");
        }

        // act only runs on confirm, after the run screen has been closed down.
        void Ask(string title, string body, string confirm, Action act)
        {
            if (confirmPopup != null) return;
            CloseTooltip();
            confirmPopup = ConfirmPopup.Show(overlay, title, body, confirm, () =>
            {
                CloseRunScreen();
                act();
            }, () =>
            {
                Destroy(confirmPopup.gameObject);
                confirmPopup = null;
                ApplySettings();
            });
            ApplySettings();
        }

        // Closes every popup and stops whatever was animating. The run itself is not touched:
        // anything it was waiting for is still saved and comes back with ShowPending.
        void CloseRunScreen()
        {
            CloseTooltip();
            SetPaused(false);
            SetCombatFocus(false);
            buffs?.Show(null);
            foreach (var open in new[] { shopPopup, boostPopup, skillPopup, eventPopup, statsPopup, confirmPopup })
                if (open != null) Destroy(open.gameObject);
            shopPopup = boostPopup = skillPopup = eventPopup = statsPopup = null;
            confirmPopup = null;

            StopAllCoroutines();
            scrolling = false;
            autoRollWait = 0f;
            glow.gameObject.SetActive(false);
            HideDestinationHighlights();
            SetBoardCenterVisible(true);
            stage.Clear();
            bossWarning.Show = false;
            ShowDice(false);
            logEntries.Clear();
            RenderLog();
            ApplySettings();
        }

        void LeaveToMenu()
        {
            CloseRunScreen();
            SaveSystem.Save(save);
            menuTab = MenuTab.Main;
            ShowMenu();
        }

        void AbandonToMenu()
        {
            RunRules.AbandonRun(save);
            SaveSystem.Save(save);
            RefreshRollCaption();
            menuTab = MenuTab.Main;
            ShowMenu();
        }

        void AskNewRun() =>
            Ask("New Run",
                "Starting a new run ends your current run immediately. You will not choose a soulbound item from it.",
                "New Run", () =>
                {
                    RunRules.AbandonRun(save);
                    StartRun();
                });

        // ---------- Shared page parts ----------

        void PauseHeader(RectTransform c, string title)
        {
            var label = UIFactory.Label(c, Top, new Vector2(0f, -24f), new Vector2(ContentWidth - 40f, 80f), 52, "Header");
            label.text = title;
            label.fontStyle = FontStyle.Bold;
        }

        void PauseNote(RectTransform c, string text, Vector2 position, int fontSize = 34)
        {
            var label = UIFactory.Label(c, Middle, position, new Vector2(ContentWidth - 60f, 200f), fontSize, "Note");
            label.text = text;
            label.color = NoteColor;
        }
    }
}
