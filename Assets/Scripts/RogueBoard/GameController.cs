using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace RogueBoard
{
    // Add this to one empty GameObject in an empty scene. It builds everything else.
    public partial class GameController : MonoBehaviour
    {
        const float TileStep = 94f;

        enum MenuTab { Classes, Upgrades, Main, Research, Equipment }
        const float MaxSpeed = 4f;
        const float AutoRollDelay = 0.8f;   // pause between turns, in game time

        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

        SaveData save;
        RectTransform root, boardArea, token, menu, boostPopup, shopPopup, skillPopup;
        RectTransform sceneryRect;
        Image combatDim;
        bool inCombatFocus;
        float combatFocusBlend;
        const float CombatFocusSpeed = 4.5f;
        const float NormalSceneryOffsetMinY = 535f;
        const float CombatSceneryOffsetMinY = -20f;
        Text hud, logText;
        RectTransform skillList, tooltip;
        Button rollButton;
        BossWarning bossWarning;
        BuffsPanel buffs;
        float autoRollWait;
        DieView die1, die2;
        CanvasGroup glow;
        readonly CanvasGroup[] destinationGlows = new CanvasGroup[3];
        Text rollTotal, worldLabel, levelHud, goldHud;
        HealthBar healthBar, xpBar;
        LandscapeView landscape;
        BattleStage stage;
        bool scrolling;
        MenuTab menuTab = MenuTab.Main;
        RectTransform statsPopup;
        RectTransform skillTreePopup;
        RectTransform celebrationPopup;
        bool levelCelebrationPending, celebrationRunning;
        RectTransform stashList, classList, researchList;
        float stashScroll, classScroll, researchScroll;
        ResearchScreen researchScreen;
        float researchTickAccum;
        readonly Image[] tiles = new Image[BoardGenerator.Size];
        readonly Text[] tileLabels = new Text[BoardGenerator.Size];

        void Start()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            Screen.orientation = ScreenOrientation.Portrait;
#endif
            save = SaveSystem.Load();
            Equipment.Prepare(save.meta);
            if (save.run.gear == null || save.run.gear.Length != Equipment.SlotCount)
                save.run.gear = new string[Equipment.SlotCount];
            // Older saves have no speed stored.
            if (save.run.skills == null) save.run.skills = new System.Collections.Generic.List<SkillLevel>();
            if (save.run.skillOffers == null) save.run.skillOffers = new System.Collections.Generic.List<string>();
            save.run.level = Mathf.Max(1, save.run.level);
            save.meta.activeClass = Classes.OrDefault(save.meta.activeClass).id;
            save.run.classId = string.IsNullOrEmpty(save.run.classId) ? save.run.classId : Classes.NormalizeId(save.run.classId);
            save.meta.gameSpeed = Mathf.Clamp(save.meta.gameSpeed, 1f, MaxSpeed);
            Equipment.Normalize(save.run);   // item levels for older saves
            ResearchRules.Normalize(save.meta, save.run);
            ResearchRules.SyncRunResearch(save.meta, save.run);
            ResearchRules.Resolve(save.meta, System.DateTime.UtcNow.Ticks);
            SaveSystem.Save(save);
            Application.targetFrameRate = 60;   // keeps movement visible at high speeds
            BuildScreen();
            BuildOverlay();
            ApplySettings();
            ShowMenu();
        }

        // ---------- Screen setup ----------

        // Used by the editor's scene baker (Tools > RogueBoard > Bake Scene).
        public void BuildScreenForBake() => BuildScreen();

        static void EnsureEventSystem()
        {
            var current = EventSystem.current;
            if (current == null)
            {
                current = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
                UIFactory.Ensure<InputSystemUIInputModule>(current).AssignDefaultActions();
                return;
            }

            // A baked EventSystem can lose its default actions, leaving taps dead.
            var module = UIFactory.Ensure<InputSystemUIInputModule>(current);
            if (module.actionsAsset == null) module.AssignDefaultActions();
        }

        void BuildScreen()
        {
            EnsureEventSystem();

            // A baked scene already has the Canvas. Its objects are reused by name.
            var canvasObject = GameObject.Find("Canvas");
            if (canvasObject == null || canvasObject.transform.Find("SafeArea") == null)
            {
                canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080, 1920);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            }
            UIFactory.Reuse = true;   // off again at the end: popups and menus are always new

            var background = UIFactory.Box(canvasObject.transform, "Background", Vector2.zero, Vector2.zero,
                new Color(0.09f, 0.07f, 0.15f));
            UIFactory.Stretch(background.rectTransform);

            // Keep everything clear of notches and rounded corners.
            root = UIFactory.Rect(canvasObject.transform, "SafeArea", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(root);
            var safe = Screen.safeArea;
            root.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            root.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);

            healthBar = new HealthBar(root, Top, new Vector2(0, -20), new Vector2(720, 76),
                new Color(0.85f, 0.12f, 0.15f), "HP", 40, 6f, true);
            // A third as wide as the HP bar.
            xpBar = new HealthBar(root, Top, new Vector2(-165, -100), new Vector2(240, 36),
                new Color(0.95f, 0.75f, 0.1f), "XP", 24, 3f, false, false, false);
            levelHud = UIFactory.Label(root, Top, new Vector2(-5, -100), new Vector2(90, 40), 26, "LevelHud");
            levelHud.alignment = TextAnchor.MiddleCenter;
            ItemIcons.Coin(root, Top, new Vector2(65, -118), 32);
            goldHud = UIFactory.Label(root, Top, new Vector2(160, -100), new Vector2(130, 40), 26, "GoldHud");
            goldHud.alignment = TextAnchor.MiddleLeft;
            worldLabel = UIFactory.Label(root, Top, new Vector2(-20, -114), new Vector2(300, 28), 26, "WorldLabel");
            worldLabel.alignment = TextAnchor.MiddleRight;
            worldLabel.resizeTextForBestFit = true;
            worldLabel.resizeTextMinSize = 14;
            worldLabel.resizeTextMaxSize = 26;
            worldLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            worldLabel.verticalOverflow = VerticalWrapMode.Truncate;
            hud = UIFactory.Label(root, Top, new Vector2(0, -138), new Vector2(1040, 72), 30, "Hud");

            // Fills the gap between the stats and the top of the board on any screen shape.
            sceneryRect = UIFactory.Rect(root, "Landscape", Middle, Vector2.zero, Vector2.zero);
            sceneryRect.anchorMin = new Vector2(0f, 0.5f);
            sceneryRect.anchorMax = new Vector2(1f, 1f);
            sceneryRect.offsetMin = new Vector2(20, NormalSceneryOffsetMinY);
            sceneryRect.offsetMax = new Vector2(-20, -214);
            landscape = new LandscapeView(sceneryRect);
            stage = new BattleStage(sceneryRect);   // after the scenery so it draws in front
            bossWarning = new BossWarning(sceneryRect);

            boardArea = UIFactory.Rect(root, "Board", Middle, Vector2.zero, new Vector2(1040, 1040));
            for (int i = 0; i < BoardGenerator.Size; i++)
            {
                tiles[i] = UIFactory.Box(boardArea, "Space" + i, TilePosition(i), new Vector2(91, 91), Color.gray);
                tileLabels[i] = UIFactory.Label(tiles[i].transform, Middle, Vector2.zero, new Vector2(90, 90), 18);
            }
            // Two soft layers over a tile. Created after the tiles so it draws on top of them.
            var halo = UIFactory.Box(boardArea, "Glow", Vector2.zero, new Vector2(132, 132), new Color(1f, 0.95f, 0.5f, 0.3f));
            UIFactory.Box(halo.transform, "Inner", Vector2.zero, new Vector2(110, 110), new Color(1f, 0.95f, 0.5f, 0.3f));
            glow = UIFactory.Ensure<CanvasGroup>(halo);
            halo.gameObject.SetActive(false);

            // Loaded Dice destination halos are independent of the gold movement glow.
            for (int i = 0; i < destinationGlows.Length; i++)
            {
                var destination = UIFactory.Box(boardArea, "LoadedDiceGlow" + i, Vector2.zero,
                    new Vector2(132, 132), new Color(0.25f, 0.85f, 1f, 0.35f));
                UIFactory.Box(destination.transform, "Inner", Vector2.zero, new Vector2(110, 110),
                    new Color(0.25f, 0.85f, 1f, 0.35f));
                destinationGlows[i] = UIFactory.Ensure<CanvasGroup>(destination);
                destination.gameObject.SetActive(false);
            }

            token = UIFactory.Box(boardArea, "Token", TilePosition(0) + new Vector2(0, 25),
                new Vector2(36, 36), Color.white).rectTransform;

            // Darkens the game board and background during combat focus while keeping HUD/buttons bright.
            combatDim = UIFactory.Box(root, "CombatDim", Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f));
            UIFactory.Stretch(combatDim.rectTransform);
            combatDim.raycastTarget = false;
            combatDim.gameObject.SetActive(false);

            logText = BuildCombatLog(boardArea);
            skillList = UIFactory.Rect(boardArea, "Skills", Middle, new Vector2(0, -335), new Vector2(810, 170));
            rollTotal = UIFactory.Label(boardArea, Middle, new Vector2(0, 110), new Vector2(300, 70), 60, "RollTotal");
            die1 = new DieView(boardArea, "Die1", new Vector2(-90, 220));
            die2 = new DieView(boardArea, "Die2", new Vector2(90, 220));
            ShowDice(false);
            token.SetAsLastSibling();

            rollButton = UIFactory.Button(root, Bottom, new Vector2(0, 90), new Vector2(460, 140), "ROLL", Roll, "RollButton");
            UIFactory.Button(root, Bottom, new Vector2(365, 90), new Vector2(200, 140), "GEAR", ShowRunStats,
                "StatsButton");
            UIFactory.Button(root, Bottom, new Vector2(-365, 90), new Vector2(200, 140), "SKILLS", ShowRunSkillTree,
                "SkillsButton");
            buffs = new BuffsPanel(root, new Vector2(0f, 0.5f), new Vector2(36f, 200f));
            if (combatDim != null) combatDim.transform.SetSiblingIndex(boardArea.GetSiblingIndex() + 1);
            if (sceneryRect != null) sceneryRect.SetAsLastSibling();
            if (rollButton != null) rollButton.transform.SetAsLastSibling();
            var statsBtnOrder = root.Find("StatsButton");
            if (statsBtnOrder != null) statsBtnOrder.SetAsLastSibling();
            var skillsBtnOrder = root.Find("SkillsButton");
            if (skillsBtnOrder != null) skillsBtnOrder.SetAsLastSibling();
            RaiseHud();
            buffs.GetHashCode(); // keep buffs above scenery
            var buffsRoot = root.Find("BuffsPanel");
            if (buffsRoot != null) buffsRoot.SetAsLastSibling();
            UIFactory.Reuse = false;
            ApplyRunLayout();
        }

        // ---------- Auto-roll ----------

        // Rolls only when the player could press ROLL themselves.
        void TickAutoRoll()
        {
            bool ready = save.meta.autoRoll && menu == null && tooltip == null && !Frozen && rollButton.gameObject.activeSelf
                && rollButton.interactable;
            autoRollWait = ready ? autoRollWait + Time.deltaTime : 0f;
            if (autoRollWait < AutoRollDelay) return;

            autoRollWait = 0f;
            Roll();
        }

        void OnEnable() => BattleArena.CombatSpeedChanged += ApplySettings;
        void OnDisable() => BattleArena.CombatSpeedChanged -= ApplySettings;
        void OnDestroy() => Time.timeScale = 1f;

        // Clockwise from the top-left corner.
        static Vector2 TilePosition(int index)
        {
            const int n = BoardGenerator.SideLength;
            int side = index / n, step = index % n;
            int column = side == 0 ? step : side == 1 ? n : side == 2 ? n - step : 0;
            int row = side == 0 ? 0 : side == 1 ? step : side == 2 ? n : n - step;
            return new Vector2((column - n / 2f) * TileStep, (n / 2f - row) * TileStep);
        }

        void Update()
        {
            healthBar?.Tick(Time.deltaTime);
            xpBar?.Tick(Time.deltaTime);
            bossWarning?.Tick(Time.timeScale > 0f ? Time.unscaledDeltaTime : 0f);   // holds still while paused
            buffs?.Tick(Time.deltaTime);
            landscape?.Tick(Time.deltaTime, scrolling);
            stage?.Tick(scrolling);
            TickCombatFocus(Time.timeScale > 0f ? Time.unscaledDeltaTime : 0f);
            TickRunMenu();
            if (rollButton != null) TickAutoRoll();

            // Gentle pulse while the destination is highlighted.
            if (glow != null && glow.gameObject.activeSelf)
                glow.alpha = 0.75f + 0.25f * Mathf.Sin(Time.time * 6f);
            for (int i = 0; i < destinationGlows.Length; i++)
                if (destinationGlows[i] != null && destinationGlows[i].gameObject.activeSelf)
                    destinationGlows[i].alpha = 0.75f + 0.25f * Mathf.Sin(Time.time * 6f);

            if (save != null && save.meta != null)
            {
                researchTickAccum += Time.unscaledDeltaTime;
                if (researchTickAccum >= 1f)
                {
                    researchTickAccum = 0f;
                    long now = System.DateTime.UtcNow.Ticks;
                    var done = ResearchRules.Resolve(save.meta, now);
                    if (done.Count > 0)
                    {
                        ResearchRules.SyncRunResearch(save.meta, save.run);
                        SaveSystem.Save(save);
                        if (menu != null && menuTab == MenuTab.Research) ShowMenu();
                    }
                    else if (menu != null && menuTab == MenuTab.Research)
                    {
                        researchScreen?.Tick(now);
                    }
                }
            }
        }

        void SetCombatFocus(bool active)
        {
            inCombatFocus = active;
            if (!active)
            {
                stage?.SetEnemyBarsVisible(false);
                buffs?.SetCombatAnchor(sceneryRect, 0f, false);
            }
            SetCombatLogPopout(active);
            if (active && sceneryRect != null)
            {
                sceneryRect.SetAsLastSibling();
                var buffsRoot = root.Find("BuffsPanel");
                if (buffsRoot != null) buffsRoot.SetAsLastSibling();
                if (logView != null) logView.SetAsLastSibling();
                if (rollButton != null) rollButton.transform.SetAsLastSibling();
                var statsBtnOrder = root.Find("StatsButton");
                if (statsBtnOrder != null) statsBtnOrder.SetAsLastSibling();
                if (pauseButton != null) pauseButton.transform.SetAsLastSibling();
            }
            RaiseHud();
            stage?.SetCombatZoom(active);
        }

        // HP and XP bars (and the barrier drawn inside HP) stay bright above the combat dim and scenery.
        void RaiseHud()
        {
            if (root == null) return;
            var hp = root.Find("HPBar");
            if (hp != null) hp.SetAsLastSibling();
            var xp = root.Find("XPBar");
            if (xp != null) xp.SetAsLastSibling();
        }

        void TickCombatFocus(float deltaTime)
        {
            float target = inCombatFocus ? 1f : 0f;
            if (Mathf.Approximately(combatFocusBlend, target)) return;
            combatFocusBlend = Mathf.MoveTowards(combatFocusBlend, target, deltaTime * CombatFocusSpeed);

            if (sceneryRect != null)
            {
                float totalExpand = NormalSceneryOffsetMinY - CombatSceneryOffsetMinY;
                float currentExpand = totalExpand * combatFocusBlend;
                float minY = NormalSceneryOffsetMinY - currentExpand;
                sceneryRect.offsetMin = new Vector2(20f, minY);
                // 70% of the new vertical space goes to the ground, 30% to the sky.
                float groundExtra = currentExpand * 0.7f;
                landscape?.SetGroundExtension(groundExtra);
                stage?.SetGroundLift(groundExtra);
                buffs?.SetCombatAnchor(sceneryRect, groundExtra, inCombatFocus);
            }
            if (combatDim != null)
            {
                bool show = combatFocusBlend > 0.005f;
                if (combatDim.gameObject.activeSelf != show) combatDim.gameObject.SetActive(show);
                combatDim.color = new Color(0f, 0f, 0f, 0.72f * combatFocusBlend);
            }
            if (inCombatFocus && combatFocusBlend >= 0.999f)
                stage?.SetEnemyBarsVisible(true);
        }

        // True when a boss lap's Start is within reach of one roll (two dice, at most 12).
        bool BossNear() => save.run.active && Combat.IsBossLap(save.run.lap)
            && save.run.position >= BoardGenerator.Size - 12;

        void ShowGlow(int index)
        {
            ((RectTransform)glow.transform).anchoredPosition = TilePosition(index);
            glow.gameObject.SetActive(true);
        }

        void SetBoardCenterVisible(bool visible)
        {
            SetBattleLogVisible(visible);
            if (skillList != null) skillList.gameObject.SetActive(visible);
        }

        void HideDestinationHighlights()
        {
            for (int i = 0; i < destinationGlows.Length; i++)
                if (destinationGlows[i] != null) destinationGlows[i].gameObject.SetActive(false);
        }

        void ShowLoadedDiceHighlights()
        {
            HideDestinationHighlights();
            int count = 0;
            for (int i = 0; i < save.run.diceOptions.Count && count < destinationGlows.Length; i++)
            {
                int index = RunRules.PreviewDestination(save.run, save.run.diceOptions[i]);
                bool duplicate = false;
                for (int j = 0; j < count; j++)
                    if (((RectTransform)destinationGlows[j].transform).anchoredPosition == TilePosition(index))
                    {
                        duplicate = true;
                        break;
                    }
                if (duplicate) continue;

                ((RectTransform)destinationGlows[count].transform).anchoredPosition = TilePosition(index);
                destinationGlows[count].gameObject.SetActive(true);
                count++;
            }
        }

        // ---------- Run screen ----------

        void ShowRun()
        {
            HideDestinationHighlights();
            SetBoardCenterVisible(true);
            RefreshBoard();
            RefreshHud();
            healthBar.Snap();
            xpBar.Snap();
            stage.Clear();
            PlaceToken(save.run.position);
            RefreshButtons();
            RefreshRollCaption();
            ShowPending();
            bossWarning.Show = BossNear();
        }

        void RefreshBoard()
        {
            var board = RunRules.Board(save.run);
            for (int i = 0; i < board.Length; i++)
            {
                tiles[i].color = ColorFor(board[i]);
                tileLabels[i].text = board[i] == SpaceType.StatBoost ? "Boost" : board[i].ToString();
            }
        }

        static Color ColorFor(SpaceType type)
        {
            switch (type)
            {
                case SpaceType.Battle: return new Color(0.7f, 0.25f, 0.25f);
                case SpaceType.Chance: return new Color(0.8f, 0.5f, 0.15f);
                case SpaceType.StatBoost: return new Color(0.25f, 0.55f, 0.3f);
                default: return new Color(0.35f, 0.35f, 0.55f);   // corners
            }
        }

        void RefreshHud()
        {
            SetHud(TurnLog.Hud(save.run), save.run.hero.hp, save.run.hero.maxHp, 0);
            SetXp(save.run.level, save.run.xp);

            SkillList.Fill(skillList, save.run, ShowTooltip);
            RefreshWorldOverlay();
        }

        void RefreshWorldOverlay()
        {
            if (save?.run == null || worldLabel == null) return;
            worldLabel.text = WorldRules.ZoneName(save.run.lap);
            landscape?.SetWorld(WorldRules.ZoneId(save.run.lap), WorldRules.IsNight(save.run.lap));
        }

        // ---------- Stats ----------

        // The game holds still while the player reads.
        void ShowRunStats()
        {
            if (Paused) return;
            CloseTooltip();
            statsPopup = StatsScreen.ShowRun(overlay, save.run, () =>
            {
                statsPopup = null;
                ApplySettings();
            });
            ApplySettings();
        }

        // Read-only skill tree, opened mid-run. The game holds still while it is open.
        void ShowRunSkillTree()
        {
            if (Paused || skillTreePopup != null || statsPopup != null) return;
            CloseTooltip();
            skillTreePopup = SkillTreeScreen.Show(overlay, save.run, () =>
            {
                skillTreePopup = null;
                ApplySettings();
            });
            ApplySettings();
        }

        // ---------- Skill tooltip ----------

        void ShowTooltip(string skillId)
        {
            CloseTooltip();
            tooltip = SkillList.Tooltip(root, save.run, skillId, CloseTooltip);
        }

        void CloseTooltip()
        {
            if (tooltip != null) Destroy(tooltip.gameObject);
            tooltip = null;
        }

        void SetXp(int level, int xp) => xpBar.Set(xp, RunRules.XpNeeded(level));

        void SetHud(HudSnapshot snapshot, int hp, int maxHp, int shield = 0)
        {
            hud.text = $"Lap {snapshot.lap}";
            if (levelHud != null) levelHud.text = $"Lv {snapshot.level}";
            if (goldHud != null) goldHud.text = snapshot.gold.ToString();
            healthBar.Set(hp, maxHp, shield);
        }

        void RefreshButtons()
        {
            rollButton.gameObject.SetActive(!save.run.active || !RunRules.Waiting(save.run));
            rollButton.interactable = save.run.active;
        }

        void PlaceToken(int index) =>
            token.anchoredPosition = TilePosition(index) + new Vector2(0, 25);

        void Roll()
        {
            if (!save.run.active || Frozen || RunRules.Waiting(save.run)) return;
            rollButton.interactable = false;

            var result = RunRules.TakeTurn(save);
            SaveSystem.Save(save);   // saved first; the animation is only for show
            StartCoroutine(PlayTurn(result));
        }

        IEnumerator PlayTurn(TurnResult result)
        {
            RenderLog("Rolling...");
            yield return RollDice(result.die1, result.die2);
            yield return PlayMove(result);
        }

        // True if the leap should be held for the next blow: more hits from the same attacker
        // this turn, or counters against an enemy that is still in close.
        static bool StaysIn(TurnLog log, int index)
        {
            var now = log.strikes[index];
            bool heroLeapt = now.heroAttacks && !now.counter;
            for (int i = index + 1; i < log.strikes.Count; i++)
            {
                var next = log.strikes[i];
                if (next == null) continue;
                if (next.turn != now.turn || next.kind == StrikeKind.Tick) return false;
                if (next.counter) return true;
                if (next.heroAttacks) return heroLeapt;
                return !heroLeapt && (now.counter || next.enemy == now.enemy);
            }
            return false;
        }

        IEnumerator PlayMove(TurnResult result)
        {
            var log = result.log;
            if (log.enemyCount > 0) BeginBattleLog();   // each fight gets a fresh record
            LogLine(log, 0);
            SetHud(log.huds[0], log.hp[0], log.maxHp[0], log.shield[0]);
            SetXp(log.level[0], log.xp[0]);
            yield return new WaitForSeconds(0.3f);

            if (result.steps > 0) ShowGlow((result.from + result.steps) % BoardGenerator.Size);

            if (log.boss) bossWarning.Show = true;
            stage.SetNightVariant(log.night);
            if (log.enemyCount > 0) stage.SpawnEnemies(log.enemyNames);
            else stage.Clear();
            ShowHeals(log, 0);
            ShowCombatState(log, 0);

            scrolling = result.steps > 0;
            for (int i = 0; i < result.steps; i++)
                yield return Hop((result.from + i) % BoardGenerator.Size, (result.from + i + 1) % BoardGenerator.Size,
                    i, result.steps);

            glow.gameObject.SetActive(false);   // arrived
            scrolling = false;
            stage.Approach(1f);
            if (log.enemyCount > 0) SetCombatFocus(true);
            if (log.boss) bossWarning.Show = false;   // the fight is starting

            // Reveal one message at a time, updating the stats along with it.
            var lines = log.lines;
            for (int i = 1; i < lines.Count; i++)
            {
                LogLine(log, i);
                var strike = log.strikes[i];
                if (strike == null)
                {
                    SetHud(log.huds[i], log.hp[i], log.maxHp[i], log.shield[i]);
                    ShowHeals(log, i);
                    ShowCombatState(log, i);
                    SetXp(log.level[i], log.xp[i]);
                    yield return new WaitForSeconds(0.35f);
                }
                else
                {
                    int line = i;
                    System.Action impact = () =>
                    {
                        SetHud(log.huds[line], log.hp[line], log.maxHp[line], log.shield[line]);
                        ShowHeals(log, line);
                        ShowCombatState(log, line);
                    };
                    if (strike.heroTarget)
                        yield return stage.HeroTick(strike.popup, impact);
                    else if (strike.blade != null)
                        yield return stage.BladeStrike(strike.blade, strike.enemy, strike.defeated, strike.kind,
                            strike.popup, strike.crit, impact);
                    else
                        yield return stage.Attack(strike.heroAttacks, strike.enemy, strike.defeated, strike.kind,
                            strike.popup, strike.crit, strike.counter, impact);
                    if (!StaysIn(log, i)) yield return stage.Retreat();
                    // Blade hits come in quick runs (an orbit wave is several at once), so they pace faster.
                    yield return new WaitForSeconds(strike.blade != null ? 0.04f : 0.1f);
                }
            }

            buffs.Show(null);   // the fight is over
            SetCombatFocus(false);
            RefreshBoard();
            RefreshHud();
            RefreshRollCaption();
            bossWarning.Show = BossNear();

            if (log.level.Count > 1 && log.level[log.level.Count - 1] > log.level[0]
                && save.run.skillOffers != null && save.run.skillOffers.Count > 0)
                levelCelebrationPending = true;

            if (save.run.active || Equipment.Find(save.run.rewardItem) != null || save.run.shopPending)
            {
                ShowPending();
            }
            else
            {
                yield return new WaitForSeconds(2f);
                ShowMenu();
            }
        }

        // ---------- Lap reward ----------

        void ShowHeals(TurnLog log, int line)
        {
            if (line < 0 || line >= log.heals.Count) return;
            foreach (var heal in log.heals[line])
                stage.ShowHeal(heal.hero, heal.enemy, heal.amount);
        }

        void ShowBoostPopup()
        {
            rollButton.gameObject.SetActive(false);

            boostPopup = Popup("BoostPopup", 820, "LAP COMPLETE\nChoose one reward");

            float y = -210;
            string[] stats = { "+25 Max HP", "+4 Attack", "+2 Defense" };
            for (int i = 0; i < stats.Length; i++)
            {
                int stat = i;
                PopupButton(boostPopup, ref y, stats[i], () => FinishLap(() => RunRules.ChooseLapBoost(save, stat)));
            }

            bool any = Skills.Upgradable(save.run).Count > 0;
            var upgrade = UIFactory.Button(boostPopup, Top, new Vector2(0, y - 10), new Vector2(820, 135),
                any ? "Upgrade a skill instead" : "No skills to upgrade", ShowUpgradeMenu);
            upgrade.image.color = new Color(0.25f, 0.6f, 0.35f);
            upgrade.interactable = any;
        }

        // The other lap reward: 1 of up to 3 owned skills gains a level.
        void ShowUpgradeMenu()
        {
            Destroy(boostPopup.gameObject);
            var offers = RunRules.LapUpgradeOffers(save.run);
            boostPopup = Popup("UpgradePopup", 390 + offers.Count * 150, "UPGRADE A SKILL\nChoose one");

            float y = -200;
            foreach (var id in Skills.OrderByTier(offers))
            {
                string picked = id;
                PopupButton(boostPopup, ref y, SkillCaption(picked),
                    () => FinishLap(() => RunRules.ChooseLapUpgrade(save, picked)));
            }

            PopupButton(boostPopup, ref y, "Back", () =>
            {
                Destroy(boostPopup.gameObject);
                ShowBoostPopup();
            });
        }

        // Name, what kind of pick it is, and what it will do at the new rank.
        string SkillCaption(string id)
        {
            var skill = Skills.Find(id);
            int next = Skills.Level(save.run, id) + 1;
            string tag = next > 1 ? $"Rank {next}" : skill.modifies != null ? $"modifies {skill.modifies}" : "NEW";
            return $"{skill.name}  [{tag} · Tier {skill.tier}]\n{skill.Describe(next, HeroPower.SkillProc(save.run))}";
        }

        RectTransform Popup(string name, float height, string title)
        {
            CloseTooltip();
            var panel = UIFactory.Box(root, name, Vector2.zero, new Vector2(900, height),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
            UIFactory.Label(panel, Top, new Vector2(0, -30), new Vector2(840, 150), 48).text = title;
            return panel;
        }

        // Stacks buttons downward from y.
        void PopupButton(RectTransform panel, ref float y, string caption, UnityEngine.Events.UnityAction onClick)
        {
            var button = UIFactory.Button(panel, Top, new Vector2(0, y), new Vector2(820, 135), caption, onClick);
            button.GetComponentInChildren<Text>().fontSize = 30;
            y -= 150;
        }

        void FinishLap(System.Func<TurnResult> choose)
        {
            if (!save.run.boostPending) return;
            Destroy(boostPopup.gameObject);

            var result = choose();
            SaveSystem.Save(save);
            RefreshBoard();
            RefreshHud();
            rollButton.gameObject.SetActive(true);
            rollButton.interactable = false;   // until the move finishes
            StartCoroutine(PlayMove(result));
        }

        // ---------- Level up ----------

        IEnumerator CelebrateLevelUp()
        {
            celebrationRunning = true;
            celebrationPopup = UIFactory.Box(root, "LevelUpCelebration", Vector2.zero, Vector2.zero,
                new Color(0.02f, 0.02f, 0.05f, 0.35f)).rectTransform;
            UIFactory.Stretch(celebrationPopup);
            var group = celebrationPopup.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            celebrationPopup.GetComponent<Image>().raycastTarget = false;
            var title = UIFactory.Label(celebrationPopup, Middle, new Vector2(0, 95), new Vector2(760, 130), 76);
            title.text = "Level Up!";
            title.fontStyle = FontStyle.Bold;
            title.raycastTarget = false;
            title.color = new Color(1f, 0.9f, 0.35f);
            var outline = title.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.25f, 0.12f, 0.02f);
            outline.effectDistance = new Vector2(3, -3);

            const int pieces = 34;
            var images = new Image[pieces];
            var velocities = new Vector2[pieces];
            var rotations = new float[pieces];
            for (int i = 0; i < pieces; i++)
            {
                var piece = UIFactory.Box(celebrationPopup, "Confetti" + i, Middle,
                    new Vector2(Random.Range(-330f, 330f), Random.Range(60f, 360f)),
                    new Vector2(Random.Range(10f, 19f), Random.Range(18f, 30f)),
                    new Color(Random.Range(0.55f, 1f), Random.Range(0.55f, 1f), Random.Range(0.55f, 1f), 1f));
                piece.raycastTarget = false;
                images[i] = piece;
                velocities[i] = new Vector2(Random.Range(-180f, 180f), Random.Range(-40f, -250f));
                rotations[i] = Random.Range(-260f, 260f);
            }

            float elapsed = 0f;
            while (elapsed < 1.05f && celebrationPopup != null)
            {
                if (!Frozen)
                {
                    float dt = Time.unscaledDeltaTime;
                    elapsed += dt;
                    float alpha = Mathf.Clamp01((1.05f - elapsed) / 0.35f);
                    for (int i = 0; i < pieces; i++)
                    {
                        if (images[i] == null) continue;
                        var rect = (RectTransform)images[i].transform;
                        rect.anchoredPosition += velocities[i] * dt;
                        velocities[i] += new Vector2(Mathf.Sin(elapsed * 5f + i) * 14f, -180f) * dt;
                        rect.localRotation = Quaternion.Euler(0, 0, rect.localEulerAngles.z + rotations[i] * dt);
                        var color = images[i].color;
                        color.a = alpha;
                        images[i].color = color;
                    }
                    var titleColor = title.color;
                    titleColor.a = alpha;
                    title.color = titleColor;
                }
                yield return null;
            }

            if (celebrationPopup != null) Destroy(celebrationPopup.gameObject);
            celebrationPopup = null;
            celebrationRunning = false;
            if (save.run.active && save.run.skillOffers != null && save.run.skillOffers.Count > 0)
                ShowSkillPopup();
            else ShowPending();
        }

        void ShowSkillPopup()
        {
            rollButton.gameObject.SetActive(false);
            if (levelCelebrationPending && !celebrationRunning)
            {
                levelCelebrationPending = false;
                rollButton.gameObject.SetActive(false);
                StartCoroutine(CelebrateLevelUp());
                return;
            }
            if (skillPopup != null) Destroy(skillPopup.gameObject);
            var offers = save.run.skillOffers;
            string title = save.run.skills.Count == 0
                ? "NEW RUN\nChoose your first skill"
                : $"LEVEL {save.run.level}\nChoose a skill";
            skillPopup = Popup("SkillPopup", 220 + offers.Count * 150, title);

            float y = -200;
            foreach (var id in Skills.OrderByTier(offers))
            {
                if (Skills.Find(id) == null || !Skills.IsOfferEligible(save.run, id)) continue;
                string picked = id;
                PopupButton(skillPopup, ref y, SkillCaption(picked), () => ChooseSkill(picked));
            }
        }

        void ChooseSkill(string id)
        {
            RunRules.ChooseSkill(save, id);
            SaveSystem.Save(save);
            Destroy(skillPopup.gameObject);
            skillPopup = null;
            RefreshHud();

            ShowPending();
        }

        IEnumerator RollDice(int value1, int value2)
        {
            ShowDice(true);

            // Tumble through random faces, then settle on the real result.
            for (int i = 0; i < 10; i++)
            {
                die1.Show(Random.Range(1, 7));
                die2.Show(Random.Range(1, 7));
                die1.rect.localRotation = Quaternion.Euler(0, 0, Random.Range(-20f, 20f));
                die2.rect.localRotation = Quaternion.Euler(0, 0, Random.Range(-20f, 20f));
                yield return new WaitForSeconds(0.07f);
            }

            die1.Show(value1);
            die2.Show(value2);
            rollTotal.text = (value1 + value2).ToString();
            die1.rect.localRotation = die2.rect.localRotation = Quaternion.identity;
        }

        IEnumerator Hop(int from, int to, int step, int steps)
        {
            const float Duration = 0.22f;
            const float Height = 70f;

            for (float time = 0; time < Duration; time += Time.deltaTime)
            {
                float t = time / Duration;
                stage.Approach((step + t) / steps);   // enemies arrive as the move ends
                PlaceToken(from);
                var start = token.anchoredPosition;
                PlaceToken(to);
                var end = token.anchoredPosition;
                token.anchoredPosition = Vector2.Lerp(start, end, t) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * Height);
                yield return null;
            }

            PlaceToken(to);
            yield return new WaitForSeconds(0.05f);   // brief landing pause
        }

        void ShowDice(bool visible)
        {
            die1.rect.gameObject.SetActive(visible);
            die2.rect.gameObject.SetActive(visible);
            rollTotal.text = "";   // filled in once the dice settle
        }

        // ---------- Shop ----------

        void ShowShop()
        {
            CloseTooltip();
            if (shopPopup != null) Destroy(shopPopup.gameObject);
            shopPopup = ShopPopup.Build(root, save, () =>
            {
                SaveSystem.Save(save);
                RefreshHud();
                ShowShop();   // redraw with the new gold and stock
            }, LeaveShop);
        }

        void LeaveShop()
        {
            if (!save.run.shopPending) return;
            Destroy(shopPopup.gameObject);

            var result = RunRules.LeaveShop(save);
            SaveSystem.Save(save);
            rollButton.gameObject.SetActive(true);
            rollButton.interactable = false;   // until the move finishes
            StartCoroutine(PlayMove(result));
        }

        // ---------- Between-run menu ----------

        void ShowMenu()
        {
            // Remember the stash position so equipping doesn't jump back to the top.
            if (stashList != null) stashScroll = stashList.anchoredPosition.y;
            CloseTooltip();
            if (menu != null) Destroy(menu.gameObject);
            stashList = null;
            if (classList != null) classScroll = classList.anchoredPosition.y;
            classList = null;
            if (researchList != null) researchScroll = researchList.anchoredPosition.y;
            researchList = null;
            researchScreen = null;

            var panel = UIFactory.Box(root, "Menu", Vector2.zero, Vector2.zero, new Color(0.09f, 0.07f, 0.15f));
            menu = panel.rectTransform;
            UIFactory.Stretch(menu);

            if (save.run.keepPending)
            {
                SoulboundScreens.Keep(menu, save, id =>
                {
                    Equipment.Keep(save, id);
                    SaveSystem.Save(save);
                    ShowMenu();
                });
                return;
            }

            BuildTabs();
            if (menuTab == MenuTab.Equipment)
            {
                stashList = EquipmentScreen.Build(menu, save.meta, () =>
                {
                    SaveSystem.Save(save);
                    ShowMenu();
                }, PullGear);
                stashList.anchoredPosition = new Vector2(0, stashScroll);
                if (lastPull != null)
                    EquipmentScreen.ShowPull(menu, save.meta, lastPull, lastBanner, PullGear, () =>
                    {
                        lastPull = null;
                        ShowMenu();
                    });
                return;
            }

            if (menuTab == MenuTab.Classes)
            {
                classList = ClassScreen.Build(menu, save, () =>
                {
                    SaveSystem.Save(save);
                    ShowMenu();
                });
                classList.anchoredPosition = new Vector2(0, classScroll);
                return;
            }

            if (menuTab == MenuTab.Research)
            {
                researchScreen = new ResearchScreen(menu, save.meta, () =>
                {
                    ResearchRules.SyncRunResearch(save.meta, save.run);
                    SaveSystem.Save(save);
                    ShowMenu();
                });
                researchList = researchScreen.CatalogContent;
                if (researchList != null) researchList.anchoredPosition = new Vector2(0, researchScroll);
                return;
            }

            var m = save.meta;
            if (menuTab == MenuTab.Upgrades)
            {
                UIFactory.Label(menu, Top, new Vector2(0, -150), new Vector2(1000, 250), 48).text =
                    $"UPGRADES\nEssence: {m.essence}";

                UpgradeButton(0, $"+{RunRules.HealthUpgradeGain(m.healthLevel).ToString("0.##", CultureInfo.InvariantCulture)} HP", m.healthLevel, 180);
                UpgradeButton(1, $"+{RunRules.AttackUpgradeGain(m.attackLevel).ToString("0.##", CultureInfo.InvariantCulture)} Attack", m.attackLevel, 0);
                UpgradeButton(2, $"+{RunRules.DefenseUpgradeGain(m.defenseLevel).ToString("0.##", CultureInfo.InvariantCulture)} Defense", m.defenseLevel, -180);
                return;
            }

            UIFactory.Label(menu, Top, new Vector2(0, -250), new Vector2(1000, 250), 56).text =
                $"MAIN MENU\nClass: {Classes.OrDefault(m.activeClass).name}\nMost laps completed: {m.bestLap}";

            // Continue shows the class the active run was started with.
            string continueLabel = save.run.active
                ? $"Continue Run — {Classes.OrDefault(save.run.classId).name}" : "Start Run";
            var mainButton = UIFactory.Button(menu, Middle, new Vector2(0, -100), new Vector2(600, 200),
                continueLabel,
                save.run.active ? (UnityEngine.Events.UnityAction)ContinueRun : StartRun);
            // Long class names wrap inside the button instead of running off narrow screens.
            var caption = mainButton.GetComponentInChildren<UnityEngine.UI.Text>();
            if (caption != null)
            {
                caption.horizontalOverflow = UnityEngine.HorizontalWrapMode.Wrap;
                caption.verticalOverflow = UnityEngine.VerticalWrapMode.Truncate;
                caption.resizeTextForBestFit = save.run.active;
                caption.resizeTextMinSize = 24;
                caption.resizeTextMaxSize = 40;
            }
            if (save.run.active)
                UIFactory.Button(menu, Middle, new Vector2(0, -330), new Vector2(600, 150), "New Run", AskNewRun)
                    .image.color = ConfirmPopup.Warning;
        }

        readonly System.Random pullRandom = new System.Random();
        PullResult lastPull;       // shown over the equipment screen until dismissed
        Affinity lastBanner;

        void PullGear(Affinity affinity)
        {
            var pull = GearPulls.Pull(save.meta, affinity, pullRandom);
            if (pull == null) return;
            SaveSystem.Save(save);   // saved before it is shown
            lastPull = pull;
            lastBanner = affinity;
            ShowMenu();
        }

        // Left to right: classes, upgrades, main menu, research, equipment.
        void BuildTabs()
        {
            TabButton("CLASSES", MenuTab.Classes, -420);
            TabButton("UPGRADES", MenuTab.Upgrades, -210);
            TabButton("MAIN", MenuTab.Main, 0);
            TabButton("RESEARCH", MenuTab.Research, 210);
            TabButton("EQUIPMENT", MenuTab.Equipment, 420);
        }

        void TabButton(string caption, MenuTab tab, float x)
        {
            var button = UIFactory.Button(menu, Bottom, new Vector2(x, 20), new Vector2(200, 130), caption, () =>
            {
                menuTab = tab;
                ShowMenu();
            });
            button.GetComponentInChildren<Text>().fontSize = 26;
            if (tab != menuTab) button.image.color = new Color(0.25f, 0.23f, 0.35f);
        }

        void UpgradeButton(int stat, string name, int level, float y)
        {
            int cost = RunRules.UpgradeCost(level);
            var button = UIFactory.Button(menu, Middle, new Vector2(0, y), new Vector2(760, 140),
                $"{name}  (cost {cost})", () =>
                {
                    RunRules.BuyUpgrade(save.meta, stat);
                    SaveSystem.Save(save);
                    ShowMenu();
                });
            button.interactable = save.meta.essence >= cost;
        }

        void ContinueRun()
        {
            Destroy(menu.gameObject);
            RenderLog("Welcome back.");
            ShowRun();
        }

        void StartRun()
        {
            HideDestinationHighlights();
            SetBoardCenterVisible(true);
            RunRules.StartRun(save, System.Environment.TickCount);
            SaveSystem.Save(save);
            Destroy(menu.gameObject);
            RenderLog("Roll to begin.");
            ShowDice(false);
            ShowRun();
        }
    }
}
