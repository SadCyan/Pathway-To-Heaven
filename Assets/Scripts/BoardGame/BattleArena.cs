using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages turn-based auto-battler combat encounters.
/// Player's hero vs generated enemies.
/// </summary>
public class BattleArena : MonoBehaviour
{
    public static BattleArena Instance { get; private set; }

    [Header("Arena Layout")]
    public Vector2 arenaPosition = new Vector2(0f, 0f);

    private Canvas arenaCanvas;
    private RectTransform arenaRect;
    private Text turnText;
    private Text statusText;

    private List<Unit> playerUnits = new List<Unit>();
    private List<Unit> enemyUnits = new List<Unit>();

    private System.Action<bool> onBattleComplete;
    private bool isBattleActive = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CreateArenaUI();
    }

    private void CreateArenaUI()
    {
        // Create a WorldSpace canvas for the battle arena
        GameObject canvasObj = new GameObject("BattleArenaCanvas");
        canvasObj.SetActive(false);

        // Add RectTransform FIRST
        arenaRect = canvasObj.AddComponent<RectTransform>();
        arenaRect.position = new Vector3(arenaPosition.x, arenaPosition.y, -10f);
        arenaRect.rotation = Quaternion.identity;
        arenaRect.localScale = Vector3.one;
        arenaRect.anchoredPosition = arenaPosition;
        arenaRect.sizeDelta = new Vector2(900f, 600f);

        // Add Canvas
        arenaCanvas = canvasObj.AddComponent<Canvas>();
        arenaCanvas.renderMode = RenderMode.WorldSpace;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            arenaCanvas.worldCamera = mainCam;
        }
        else
        {
            Debug.LogWarning("[BattleArena] No MainCamera found, creating one");
            Camera cam = new GameObject("ArenaCamera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.15f, 0.1f, 0.2f, 1f);
            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.nearClipPlane = -50f;
            cam.farClipPlane = 50f;
            cam.transform.position = new Vector3(arenaPosition.x, arenaPosition.y, -20f);
            cam.transform.rotation = Quaternion.identity;
            arenaCanvas.worldCamera = cam;
        }

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Background
        Image bg = canvasObj.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.1f, 0.2f, 0.95f);

        // Turn indicator
        GameObject turnObj = new GameObject("TurnIndicator");
        turnObj.transform.SetParent(arenaRect);
        RectTransform turnRect = turnObj.AddComponent<RectTransform>();
        turnRect.anchorMin = new Vector2(0.5f, 1);
        turnRect.anchorMax = new Vector2(0.5f, 1);
        turnRect.anchoredPosition = new Vector2(0, -20f);
        turnRect.sizeDelta = new Vector2(300f, 40f);

        turnText = turnObj.AddComponent<Text>();
        turnText.text = "Combat";
        turnText.fontSize = 20;
        turnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        turnText.alignment = TextAnchor.MiddleCenter;
        turnText.color = Color.white;

        // Status text
        GameObject statusObj = new GameObject("StatusText");
        statusObj.transform.SetParent(arenaRect);
        RectTransform statusRect = statusObj.AddComponent<RectTransform>();
        statusRect.anchorMin = new Vector2(0.5f, 0);
        statusRect.anchorMax = new Vector2(0.5f, 0);
        statusRect.anchoredPosition = new Vector2(0, 20f);
        statusRect.sizeDelta = new Vector2(400f, 60f);

        statusText = statusObj.AddComponent<Text>();
        statusText.text = "";
        statusText.fontSize = 14;
        statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = Color.yellow;
    }

    /// <summary>
    /// Start a new battle with the given enemies.
    /// </summary>
    public void StartBattle(List<UnitData> enemyUnitDatas, int difficulty, System.Action<bool> onComplete)
    {
        if (isBattleActive)
        {
            Debug.LogWarning("[BattleArena] Battle already in progress!");
            return;
        }

        Debug.Log("[BattleArena] Starting battle with " + enemyUnitDatas.Count + " enemies");

        isBattleActive = true;
        onBattleComplete = onComplete;

        // Clear previous units
        ClearUnits();

        // Show arena
        arenaCanvas.gameObject.SetActive(true);

        // Setup player unit
        Unit playerCombat = PlayerCharacter.Instance?.GetCombatUnit();
        if (playerCombat != null)
        {
            playerCombat.gameObject.SetActive(true);
            playerCombat.Initialize(); // Reset HP
            playerCombat.SetTeam(Enums.Team.Player);
            playerCombat.SetPosition(-3f, 0f);
            playerUnits.Add(playerCombat);
        }

        // Setup enemy units
        for (int i = 0; i < enemyUnitDatas.Count; i++)
        {
            GameObject go = new GameObject("Enemy_" + i);
            var enemy = go.AddComponent<Unit>();
            enemy.Initialize(enemyUnitDatas[i], Enums.Team.Enemy, 1);
            enemy.SetPosition(3f, (i - enemyUnitDatas.Count / 2f) * 1.2f);
            enemyUnits.Add(enemy);
        }

        // Start first round
        StartCoroutine(RunBattle());
    }

    private System.Collections.IEnumerator RunBattle()
    {
        int round = 1;
        System.Text.StringBuilder combatLog = new System.Text.StringBuilder();

        while (true)
        {
            turnText.text = "Round " + round;
            combatLog.Clear();

            Debug.Log("[BattleArena] Round " + round);

            // Check alive units
            List<Unit> allUnits = new List<Unit>();
            allUnits.AddRange(playerUnits.FindAll(u => u.IsAlive()));
            allUnits.AddRange(enemyUnits.FindAll(u => u.IsAlive()));

            if (allUnits.Count == 0) break;

            // Sort by speed
            allUnits.Sort((a, b) => b.GetSpeed().CompareTo(a.GetSpeed()));

            // Execute turns
            foreach (Unit unit in allUnits)
            {
                if (!unit.IsAlive() || !unit.CanAct()) continue;

                statusText.text = unit.GetDisplayName() + " attacks!";
                yield return new WaitForSeconds(0.5f);

                unit.TakeAction(allUnits, ref combatLog);
                unit.ResetTurn();

                // Update UI
                foreach (Unit u in playerUnits)
                {
                    if (u.IsAlive()) GameUI.Instance?.UpdateUnitHP(u.GetDisplayName(), u.GetHpPercentage());
                }
            }

            GameUI.Instance?.AddCombatLog(combatLog.ToString());

            // Check win/lose
            bool playersAlive = playerUnits.Exists(u => u.IsAlive());
            bool enemiesAlive = enemyUnits.Exists(u => u.IsAlive());

            if (!enemiesAlive)
            {
                Debug.Log("[BattleArena] Victory!");
                EndBattle(true);
                yield break;
            }
            if (!playersAlive)
            {
                Debug.Log("[BattleArena] Defeat!");
                EndBattle(false);
                yield break;
            }

            round++;
            yield return new WaitForSeconds(1f);
        }
    }

    private void EndBattle(bool playerWon)
    {
        isBattleActive = false;
        arenaCanvas.gameObject.SetActive(false);

        // Cleanup units
        ClearUnits();

        // Sync player HP
        Unit playerUnit = playerUnits.Find(u => u.team == Enums.Team.Player);
        if (playerUnit != null)
        {
            PlayerCharacter.Instance.currentHp = playerUnit.GetCurrentHp();
        }

        statusText.text = "";
        GameUI.Instance?.AddCombatLog(playerWon ? "Battle: Victory!" : "Battle: Defeat!");

        onBattleComplete?.Invoke(playerWon);
    }

    private void ClearUnits()
    {
        foreach (Unit u in playerUnits)
        {
            if (u != null) u.gameObject.SetActive(false);
        }
        foreach (Unit u in enemyUnits)
        {
            if (u != null && u.gameObject != null)
            {
                Destroy(u.gameObject);
            }
        }
        playerUnits.Clear();
        enemyUnits.Clear();
    }
}
