using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Central game manager for the board game roguelike.
/// Coordinates all major systems. Single instance per scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Debug")]
    [Tooltip("Automatically fill the enemy unit pool if empty")]
    public bool autoCreateTestUnits = true;

    private bool isInitialized = false;
    private Enums.GamePhase currentPhase;
    private List<UnitData> enemyUnitPool = new List<UnitData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        try
        {
            InitializeSystems();
            isInitialized = true;
            Debug.Log("[GameManager] Initialized.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[GameManager] Exception in Start/InitializeSystems: " + e.Message);
            Debug.LogException(e, this);
        }
    }

    public bool IsInitialized() => isInitialized;

    public Enums.GamePhase GetCurrentPhase() => currentPhase;

    public void SetPhase(Enums.GamePhase phase)
    {
        currentPhase = phase;
        Debug.Log("[GameManager] Phase: " + phase);
        GameUI.Instance?.UpdatePhase(phase);
    }

    private void InitializeSystems()
    {
        Debug.Log("[GameManager] InitializeSystems START");

        // Ensure all singleton components exist in scene
        // Note: If ScriptExecutionOrder isn't set, Awake() may not have run yet.
        // We handle this by using FindObjectOfType() fallbacks below.
        EnsureSingleton<BoardMap>("BoardCanvas");
        EnsureSingleton<DiceRoller>("DiceRoller");
        EnsureSingleton<PlayerCharacter>("PlayerCharacter");
        EnsureSingleton<EventManager>("EventManager");
        EnsureSingleton<BattleArena>("BattleArena");
        EnsureSingleton<GameUI>("GameUICanvas");

        // Wait a frame to ensure all Awake() methods have run, then continue
        StartCoroutine(WaitForSingletonsAndInitialize());
    }

    /// <summary>
    /// Coroutine that waits for all singletons to be initialized, then sets up the game.
    /// This handles the case where ScriptExecutionOrder isn't set and GameManager.Start()
    /// runs before other singletons' Awake() methods.
    /// </summary>
    private IEnumerator WaitForSingletonsAndInitialize()
    {
        // Wait up to 10 frames for singletons' Awake() methods to set their Instance properties
        int waitFrames = 0;
        const int maxWait = 20;

        while (waitFrames < maxWait)
        {
            bool allReady = BoardMap.Instance != null &&
                           DiceRoller.Instance != null &&
                           PlayerCharacter.Instance != null &&
                           EventManager.Instance != null &&
                           BattleArena.Instance != null &&
                           GameUI.Instance != null;

            if (allReady)
            {
                Debug.Log("[GameManager] All singletons initialized after " + waitFrames + " frames");
                break;
            }

            waitFrames++;
            yield return null;
        }

        // Log singleton status
        Debug.Log("[GameManager] Singleton status:");
        Debug.Log("  BoardMap.Instance=" + (BoardMap.Instance != null));
        Debug.Log("  DiceRoller.Instance=" + (DiceRoller.Instance != null));
        Debug.Log("  PlayerCharacter.Instance=" + (PlayerCharacter.Instance != null));
        Debug.Log("  EventManager.Instance=" + (EventManager.Instance != null));
        Debug.Log("  BattleArena.Instance=" + (BattleArena.Instance != null));
        Debug.Log("  GameUI.Instance=" + (GameUI.Instance != null));

        // If any singleton is still null after waiting, log detailed error
        // We cannot set Instance directly (private set), but we can use FindObjectOfType as fallback
        bool criticalFailure = false;
        if (BoardMap.Instance == null) { Debug.LogError("[GameManager] BoardMap.Instance is null after waiting! Component found: " + (FindObjectOfType<BoardMap>() != null)); criticalFailure = true; }
        if (DiceRoller.Instance == null) { Debug.LogError("[GameManager] DiceRoller.Instance is null after waiting! Component found: " + (FindObjectOfType<DiceRoller>() != null)); criticalFailure = true; }
        if (PlayerCharacter.Instance == null) { Debug.LogError("[GameManager] PlayerCharacter.Instance is null after waiting! Component found: " + (FindObjectOfType<PlayerCharacter>() != null)); criticalFailure = true; }
        if (EventManager.Instance == null) { Debug.LogError("[GameManager] EventManager.Instance is null after waiting! Component found: " + (FindObjectOfType<EventManager>() != null)); criticalFailure = true; }
        if (BattleArena.Instance == null) { Debug.LogError("[GameManager] BattleArena.Instance is null after waiting! Component found: " + (FindObjectOfType<BattleArena>() != null)); criticalFailure = true; }
        if (GameUI.Instance == null) { Debug.LogError("[GameManager] GameUI.Instance is null after waiting! Component found: " + (FindObjectOfType<GameUI>() != null)); criticalFailure = true; }

        if (criticalFailure)
        {
            Debug.LogError("[GameManager] CRITICAL: One or more singletons failed to initialize. Check script execution order and scene setup.");
            yield break;
        }

        // Create test units
        if (autoCreateTestUnits && enemyUnitPool.Count == 0)
        {
            SetupTestUnits();
        }

        // Initialize board
        if (BoardMap.Instance == null)
        {
            Debug.LogError("[GameManager] BoardMap.Instance is still null! Cannot initialize board.");
            yield break;
        }

        Debug.Log("[GameManager] Initializing BoardMap...");
        BoardMap.Instance.Initialize();

        // Position player on start space
        if (PlayerCharacter.Instance == null)
        {
            Debug.LogError("[GameManager] PlayerCharacter.Instance is still null! Cannot initialize player.");
            yield break;
        }

        Debug.Log("[GameManager] Initializing PlayerCharacter...");
        PlayerCharacter.Instance.Initialize();
        Space startSpace = BoardMap.Instance.GetSpace(0);
        if (startSpace != null)
        {
            Debug.Log("[GameManager] Moving player to start space " + startSpace.index);
            PlayerCharacter.Instance.MoveToSpace(startSpace);
        }
        else
        {
            Debug.LogError("[GameManager] Start space (index 0) is null!");
        }

        // Update UI
        GameUI.Instance?.UpdateGold(PlayerCharacter.Instance?.gold ?? 0);
        GameUI.Instance?.UpdateHp(PlayerCharacter.Instance?.currentHp ?? 0, PlayerCharacter.Instance?.maxHp ?? 0);

        // Start game
        SetPhase(Enums.GamePhase.RollDice);
    }

    private void SetupTestUnits()
    {
        Debug.Log("[GameManager] Creating test units...");

        enemyUnitPool.Add(CreateUnitData("Warrior", Enums.UnitType.Warrior,
            new UnitStats(150, 12, 5, 4, 1, 4),
            Enums.TargetType.Frontline, "Power Slam", Color.green));

        enemyUnitPool.Add(CreateUnitData("Archer", Enums.UnitType.Archer,
            new UnitStats(80, 18, 2, 7, 2, 3),
            Enums.TargetType.Backline, "Pierce Shot", Color.cyan));

        enemyUnitPool.Add(CreateUnitData("Mage", Enums.UnitType.Mage,
            new UnitStats(70, 25, 1, 5, 2, 4),
            Enums.TargetType.Nearest, "Fireball", Color.purple));

        enemyUnitPool.Add(CreateUnitData("Boss", Enums.UnitType.Boss,
            new UnitStats(300, 30, 10, 5, 1, 3),
            Enums.TargetType.Nearest, "Devastate", Color.red));

        Debug.Log("[GameManager] Created " + enemyUnitPool.Count + " enemy unit types.");
    }

    private UnitData CreateUnitData(string name, Enums.UnitType type, UnitStats stats,
        Enums.TargetType targetPref, string abilityName, Color color)
    {
        var data = ScriptableObject.CreateInstance<UnitData>();
        data.unitName = name;
        data.unitType = type;
        data.stats = stats;
        data.targetType = targetPref;
        data.abilityName = abilityName;
        data.teamColor = color;
        data.specialMultiplier = 2f;
        return data;
    }

    /// <summary>
    /// Get enemy unit data by name for spawning.
    /// </summary>
    public UnitData GetEnemyUnitData(string name)
    {
        return enemyUnitPool.Find(u => u.unitName == name);
    }

    /// <summary>
    /// Add gold to player.
    /// </summary>
    public void AddGold(int amount)
    {
        PlayerCharacter.Instance?.AddGold(amount);
    }

    /// <summary>
    /// End the game (win or lose).
    /// </summary>
    public void EndGame(bool won)
    {
        SetPhase(Enums.GamePhase.GameOver);
        GameUI.Instance?.ShowGameOver(won);
    }

    /// <summary>
    /// Restart the game.
    /// </summary>
    public void RestartGame()
    {
        Debug.Log("[GameManager] Restarting game...");

        // Reload scene for clean restart
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Ensure a singleton T exists and its Instance is set. If Instance is null but GameObject exists,
    /// try to get it directly by component. If neither exists, create at runtime.
    /// </summary>
    private void EnsureSingleton<T>(string sceneObjectName) where T : MonoBehaviour
    {
        if (GetInstance<T>() == null)
        {
            // Try to find by component first
            T component = FindObjectOfType<T>();
            if (component == null)
            {
                // Try to find by GameObject name
                GameObject go = GameObject.Find(sceneObjectName);
                if (go != null)
                {
                    component = go.GetComponent<T>();
                }
            }

            if (component != null)
            {
                Debug.LogWarning($"[GameManager] {typeof(T).Name} Instance is null but component found on {component.gameObject.name}. " +
                    "This indicates a script execution order issue - Awake() may not have run yet. Using component directly.");
            }
            else
            {
                Debug.LogWarning($"[GameManager] {typeof(T).Name} not found in scene, creating at runtime");
                GameObject go = new GameObject(sceneObjectName);
                component = go.AddComponent<T>();
            }
        }
    }

    /// <summary>
    /// Generic helper to get static Instance property of a singleton.
    /// </summary>
    private T GetInstance<T>() where T : MonoBehaviour
    {
        var prop = typeof(T).GetProperty("Instance");
        return prop != null ? (T)prop.GetValue(null) : null;
    }
}
