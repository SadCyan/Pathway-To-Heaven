using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The top bar's menu button and what opens from it: the dropdown, Settings and the
    // confirmations. They live on a layer kept above the board, the shop and every popup.
    public partial class GameController
    {
        static readonly Vector2 TopRight = new Vector2(1f, 1f);
        const float Edge = 20f;
        const float HpWidth = 720f, HpHeight = 76f, MenuWidth = 88f, PauseSize = 48f;
        // The HP bar is centred, so keep clear on both sides for the pause and menu buttons (top right).
        const float RightReserve = 2f * (Edge + 2f * MenuWidth + 24f);

        RectTransform overlay, dropdown, settings, confirmPopup, hpFrame, pauseLayer;
        Button menuButton, pauseButton, slowerButton, fasterButton, autoButton;
        Text speedValue;
        bool pauseHeld;   // the pause button is on

        // While one of these is open the game holds still.
        bool Paused => dropdown != null || settings != null || confirmPopup != null || statsPopup != null;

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

            menuButton = UIFactory.Button(overlay, TopRight, new Vector2(-Edge, -Edge),
                new Vector2(MenuWidth, HpHeight), "", OpenDropdown, "MenuButton");
            UIFactory.Rounded(menuButton.image, new Color(0.25f, 0.23f, 0.35f));
            for (int i = 0; i < 3; i++)
                UIFactory.Box(menuButton.transform, "Line" + i, new Vector2(0, 18 - i * 18), new Vector2(50, 8),
                    Color.white);

            // Top right, beside the menu button. Parented to the overlay so it stays above the combat dim.
            pauseButton = UIFactory.Button(overlay, TopRight,
                new Vector2(-(Edge + MenuWidth + 12f), -Edge),
                new Vector2(MenuWidth, HpHeight), "", TogglePause, "PauseButton");
            UIFactory.Rounded(pauseButton.image, new Color(0.25f, 0.23f, 0.35f));
            UIFactory.Box(pauseButton.transform, "BarLeft", new Vector2(-12f, 0f), new Vector2(12f, 44f), Color.white);
            UIFactory.Box(pauseButton.transform, "BarRight", new Vector2(12f, 0f), new Vector2(12f, 44f), Color.white);
        }

        void TickRunMenu()
        {
            if (overlay == null) return;
            overlay.SetAsLastSibling();
            menuButton.gameObject.SetActive(save.run.active && menu == null);
            pauseButton.gameObject.SetActive(save.run.active && menu == null);

            // On a narrow safe area the HP bar gives way to the menu and pause buttons.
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

        // ---------- Dropdown ----------

        void OpenDropdown()
        {
            if (!save.run.active || Paused) return;
            CloseTooltip();

            dropdown = UIFactory.Rect(overlay, "Dropdown", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(dropdown);
            ConfirmPopup.Shade(dropdown, 0.35f, CloseDropdown);

            var panel = UIFactory.Rect(dropdown, "Panel", TopRight, new Vector2(-Edge, -Edge - HpHeight - 8),
                new Vector2(380, 312));
            UIFactory.RoundedImage(panel, new Color(0.13f, 0.11f, 0.24f));

            DropdownRow(panel, 0, "Settings", () =>
            {
                Destroy(dropdown.gameObject);
                dropdown = null;
                OpenSettings();
            });
            DropdownRow(panel, 1, "Abandon Run", () =>
            {
                CloseDropdown();
                Ask("Abandon Run",
                    "Abandon this run? It ends immediately and you will not choose a soulbound item from it.",
                    "Abandon Run", AbandonToMenu);
            }).image.color = ConfirmPopup.Warning;
            DropdownRow(panel, 2, "Main Menu", LeaveToMenu);
            ApplySettings();
        }

        Button DropdownRow(RectTransform panel, int row, string caption, Action onTap)
        {
            var button = UIFactory.Button(panel, Top, new Vector2(0, -8 - row * 100), new Vector2(360, 96),
                caption, () => onTap());
            button.GetComponentInChildren<Text>().fontSize = 34;
            return button;
        }

        void CloseDropdown()
        {
            if (dropdown != null) Destroy(dropdown.gameObject);
            dropdown = null;
            ApplySettings();
        }

        // ---------- Settings ----------

        void OpenSettings()
        {
            settings = UIFactory.Rect(overlay, "Settings", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(settings);
            ConfirmPopup.Shade(settings, 0.75f, CloseSettings);

            var panel = UIFactory.Box(settings, "Panel", Vector2.zero, new Vector2(820, 650),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
            UIFactory.Label(panel, Middle, new Vector2(0, 250), new Vector2(760, 90), 48).text = "Settings";

            UIFactory.Label(panel, Middle, new Vector2(-220, 90), new Vector2(300, 100), 38).text = "Game Speed";
            slowerButton = UIFactory.Button(panel, Middle, new Vector2(30, 90), new Vector2(120, 110), "-",
                () => ChangeSpeed(-0.5f));
            speedValue = UIFactory.Label(panel, Middle, new Vector2(170, 90), new Vector2(150, 100), 40);
            fasterButton = UIFactory.Button(panel, Middle, new Vector2(310, 90), new Vector2(120, 110), "+",
                () => ChangeSpeed(0.5f));

            UIFactory.Label(panel, Middle, new Vector2(-220, -70), new Vector2(300, 100), 38).text = "Auto-roll";
            autoButton = UIFactory.Button(panel, Middle, new Vector2(170, -70), new Vector2(400, 110), "",
                ToggleAutoRoll);

            UIFactory.Button(panel, Middle, new Vector2(0, -235), new Vector2(600, 120), "Close", CloseSettings);
            ApplySettings();
        }

        void CloseSettings()
        {
            if (settings != null) Destroy(settings.gameObject);
            settings = null;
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

        // Sets the game speed, or stops time while something is open, and keeps the Settings
        // labels current.
        void ApplySettings()
        {
            // Every animation and wait runs on game time, so this speeds them all up.
            Time.timeScale = Frozen ? 0f : save.meta.gameSpeed;
            if (settings == null) return;

            speedValue.text = save.meta.gameSpeed.ToString("0.0", CultureInfo.InvariantCulture) + "x";
            slowerButton.interactable = save.meta.gameSpeed > 1f;
            fasterButton.interactable = save.meta.gameSpeed < MaxSpeed;
            autoButton.GetComponentInChildren<Text>().text = save.meta.autoRoll ? "ON" : "OFF";
            autoButton.image.color = save.meta.autoRoll
                ? new Color(0.25f, 0.6f, 0.35f)
                : new Color(0.25f, 0.23f, 0.35f);
        }

        // ---------- Confirming, leaving and abandoning ----------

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
            foreach (var open in new[] { shopPopup, boostPopup, skillPopup, eventPopup, statsPopup, dropdown,
                settings, confirmPopup })
                if (open != null) Destroy(open.gameObject);
            shopPopup = boostPopup = skillPopup = eventPopup = statsPopup = null;
            dropdown = settings = confirmPopup = null;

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

        // ---------- Pause ----------

        void TogglePause()
        {
            if (!save.run.active) return;
            SetPaused(!pauseHeld);
        }

        // Holds the whole fight, including the animation in progress, until resumed. The board stays
        // dimmed to about 30% and the controls still respond.
        void SetPaused(bool held)
        {
            pauseHeld = held;
            if (pauseLayer != null) Destroy(pauseLayer.gameObject);
            pauseLayer = null;
            if (held) OpenPauseLayer();
            if (pauseButton != null)
                pauseButton.image.color = held ? new Color(0.85f, 0.6f, 0.1f) : new Color(0.25f, 0.23f, 0.35f);
            ApplySettings();
        }

        void OpenPauseLayer()
        {
            pauseLayer = UIFactory.Rect(overlay, "PauseLayer", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(pauseLayer);

            var dim = UIFactory.Box(pauseLayer, "Dim", Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.3f));
            UIFactory.Stretch(dim.rectTransform);
            dim.raycastTarget = false;

            var panel = UIFactory.Box(pauseLayer, "Panel", Vector2.zero, new Vector2(560, 420),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
            UIFactory.Label(panel, Middle, new Vector2(0, 120), new Vector2(500, 90), 56).text = "Paused";
            UIFactory.Button(panel, Middle, new Vector2(0, 10), new Vector2(440, 110), "Resume", () => SetPaused(false));
            UIFactory.Button(panel, Middle, new Vector2(0, -130), new Vector2(440, 110), "Main Menu", LeaveToMenu);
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
    }
}
