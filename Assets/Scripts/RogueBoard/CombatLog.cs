using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The record of the current fight, in the middle of the board. It scrolls, follows the newest
    // line until the player scrolls up, and starts afresh with every battle.
    public partial class GameController
    {
        const int MaxLogEntries = 300;
        const float LogWidth = 640f, LogHeight = 300f;
        static readonly Vector2 LogPosition = new Vector2(0f, -100f);
        const string DamageTakenColor = "#FF6B6B", DamageDealtColor = "#7CE38B", HealColor = "#7CE38B",
            GoldColor = "#FFD54A", SystemColor = "#EDEDF2";

        readonly List<string> logEntries = new List<string>();
        RectTransform logView;
        RectTransform logHomeParent;
        ScrollRect logScroll;
        Button newEntriesButton;
        bool logFollowing = true;   // false once the player scrolls up; new lines then wait behind a prompt

        // Builds the scrolling view and returns the text that holds the record.
        Text BuildCombatLog(RectTransform parent)
        {
            logHomeParent = parent;
            logView = UIFactory.Rect(parent, "BattleLog", Middle, LogPosition, new Vector2(LogWidth, LogHeight));
            var background = UIFactory.Ensure<Image>(logView);
            background.color = new Color(0f, 0f, 0f, 0.28f);
            UIFactory.Ensure<RectMask2D>(logView);

            var text = UIFactory.Label(logView, Top, Vector2.zero, new Vector2(LogWidth - 24f, 0f), 28, "BattleLogText");
            var content = text.rectTransform;
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(-24f, 0f);
            content.anchoredPosition = Vector2.zero;
            text.alignment = TextAnchor.UpperCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = "";
            // The text grows downward with the record; the view scrolls over it.
            UIFactory.Ensure<ContentSizeFitter>(text).verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            logScroll = UIFactory.Ensure<ScrollRect>(logView);
            logScroll.content = content;
            logScroll.viewport = logView;
            logScroll.horizontal = false;
            logScroll.vertical = true;
            logScroll.inertia = true;
            logScroll.scrollSensitivity = 30f;
            logScroll.movementType = ScrollRect.MovementType.Clamped;
            logScroll.onValueChanged.AddListener(OnLogScrolled);

            // A slim scrollbar on the right, the same as the stats sheet.
            var barRect = UIFactory.Rect(logView, "BattleLogScrollbar", new Vector2(1f, 0.5f), new Vector2(-4f, 0f),
                new Vector2(8f, 0f));
            barRect.anchorMin = new Vector2(1f, 0f);
            barRect.anchorMax = new Vector2(1f, 1f);
            UIFactory.Ensure<Image>(barRect).color = new Color(1f, 1f, 1f, 0.12f);
            var handle = UIFactory.Rect(barRect, "Handle", new Vector2(0.5f, 1f), Vector2.zero, new Vector2(8f, 90f));
            var handleImage = UIFactory.Ensure<Image>(handle);
            handleImage.color = new Color(0.8f, 0.8f, 0.9f, 0.65f);
            var scrollbar = UIFactory.Ensure<Scrollbar>(barRect);
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handleImage;
            logScroll.verticalScrollbar = scrollbar;
            logScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;

            newEntriesButton = UIFactory.Button(logView, new Vector2(0.5f, 0f), new Vector2(0f, 10f),
                new Vector2(240f, 48f), "New entries", JumpToLatest, "NewEntries");
            newEntriesButton.GetComponentInChildren<Text>().fontSize = 26;
            newEntriesButton.gameObject.SetActive(false);
            return text;
        }

        void SetBattleLogVisible(bool visible)
        {
            if (logView != null) logView.gameObject.SetActive(visible);
        }

        // Pops the combat log out above the dimmed board, sitting directly below the expanded
        // combat landscape during fights, and returns it to the middle of the board afterwards.
        void SetCombatLogPopout(bool active)
        {
            if (logView == null || logHomeParent == null) return;
            var bg = logView.GetComponent<Image>();
            if (active)
            {
                logView.SetParent(root, false);
                logView.anchorMin = new Vector2(0f, 0.5f);
                logView.anchorMax = new Vector2(1f, 0.5f);
                logView.pivot = new Vector2(0.5f, 1f);
                logView.anchoredPosition = new Vector2(0f, -34f);
                logView.sizeDelta = new Vector2(0f, 340f);
                if (bg != null) bg.color = new Color(0.04f, 0.03f, 0.08f, 0.97f);
                logView.SetAsLastSibling();
            }
            else
            {
                logView.SetParent(logHomeParent, false);
                logView.anchorMin = logView.anchorMax = logView.pivot = Middle;
                logView.anchoredPosition = LogPosition;
                logView.sizeDelta = new Vector2(LogWidth, LogHeight);
                if (bg != null) bg.color = new Color(0f, 0f, 0f, 0.28f);
            }
            if (logFollowing) FollowLatest();
        }

        // A fight starts a fresh record.
        void BeginBattleLog()
        {
            logEntries.Clear();
            logFollowing = true;
            if (newEntriesButton != null) newEntriesButton.gameObject.SetActive(false);
        }

        // Adds the line at index of the turn's log to the record.
        void LogLine(TurnLog log, int index)
        {
            logEntries.Add(Colored(log.lines[index], log, index));
            if (logEntries.Count > MaxLogEntries) logEntries.RemoveRange(0, logEntries.Count - MaxLogEntries);
            if (!logFollowing && newEntriesButton != null) newEntriesButton.gameObject.SetActive(true);
            RenderLog();
        }

        // Damage taken is red, damage dealt and healing green, gold yellow, the rest plain.
        static string Colored(string line, TurnLog log, int index)
        {
            var strike = index < log.strikes.Count ? log.strikes[index] : null;
            bool healed = index < log.heals.Count && log.heals[index].Count > 0;
            string color = SystemColor;
            if (strike != null && strike.kind != StrikeKind.Miss)
                color = strike.heroTarget ? DamageTakenColor : DamageDealtColor;
            else if (healed) color = HealColor;
            else if (line.Contains("Gold") || line.Contains("gold")) color = GoldColor;
            return $"<color={color}>{line}</color>";
        }

        // Redraws the record, with an optional note that is not kept (such as "Rolling...").
        void RenderLog(string note = null)
        {
            if (logText == null) return;
            string body = string.Join("\n", logEntries);
            if (string.IsNullOrEmpty(note)) logText.text = body;
            else logText.text = body.Length == 0 ? note : body + "\n" + note;
            if (logFollowing) FollowLatest();
        }

        void FollowLatest()
        {
            if (logScroll == null) return;
            Canvas.ForceUpdateCanvases();
            logScroll.verticalNormalizedPosition = 0f;   // 0 is the bottom of the record
        }

        // Following resumes once the player is back at the bottom.
        void OnLogScrolled(Vector2 position)
        {
            logFollowing = position.y <= 0.01f;
            if (logFollowing && newEntriesButton != null) newEntriesButton.gameObject.SetActive(false);
        }

        void JumpToLatest()
        {
            logFollowing = true;
            if (newEntriesButton != null) newEntriesButton.gameObject.SetActive(false);
            FollowLatest();
        }

        // The enemies and the hero's buffs as they stand at a line of the log.
        void ShowCombatState(TurnLog log, int line)
        {
            if (line < log.enemies.Count && log.enemies[line].Count > 0) stage.Sync(log.enemies[line]);
            stage.SetBlades(log.enemyCount > 0 && line < log.blades.Count ? log.blades[line] : 0);
            buffs?.Show(line < log.heroEffects.Count ? log.heroEffects[line] : null);
        }
    }
}
