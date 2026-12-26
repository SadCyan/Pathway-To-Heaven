using UnityEngine;

/// <summary>
/// Central game manager. Coordinates all major systems.
/// Single instance per scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Debug")]
    [Tooltip("Automatically fill the enemy unit pool if empty")]
    public bool autoCreateTestUnits = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeSystems();
    }

    /// <summary>
    /// Initialize or verify all major game systems exist.
    /// </summary>
    private void InitializeSystems()
    {
        // Ensure TurnManager exists
        if (TurnManager.Instance == null)
        {
            GameObject tm = new GameObject("TurnManager");
            tm.AddComponent<TurnManager>();
        }

        // Ensure BoardManager exists
        if (BoardManager.Instance == null)
        {
            GameObject bm = new GameObject("BoardManager");
            bm.AddComponent<BoardManager>();
        }

        // Ensure WaveManager exists
        if (WaveManager.Instance == null)
        {
            GameObject wm = new GameObject("WaveManager");
            wm.AddComponent<WaveManager>();
        }

        // Setup test units if enabled and pool is empty
        if (autoCreateTestUnits && WaveManager.Instance.enemyUnitPool.Count == 0)
        {
            SetupTestUnits();
        }
    }

    /// <summary>
    /// Create basic test unit datas for development.
    /// </summary>
    private void SetupTestUnits()
    {
        Debug.Log("Creating test units...");

        // Warrior (tanky frontline)
        var warrior = CreateUnitData("Warrior", Enums.UnitType.Warrior,
            new UnitStats(150, 12, 5, 4, 1, 4),
            Enums.TargetType.Frontline, "Power Slam", Color.green);

        // Archer (ranged attacker)
        var archer = CreateUnitData("Archer", Enums.UnitType.Archer,
            new UnitStats(80, 18, 2, 7, 2, 3),
            Enums.TargetType.Backline, "Pierce Shot", Color.cyan);

        // Mage (area damage)
        var mage = CreateUnitData("Mage", Enums.UnitType.Mage,
            new UnitStats(70, 25, 1, 5, 2, 4),
            Enums.TargetType.Nearest, "Fireball", Color.purple);

        // Healer (support)
        var healer = CreateUnitData("Healer", Enums.UnitType.Healer,
            new UnitStats(90, 8, 3, 6, 1, 3),
            Enums.TargetType.Random, "Heal", Color.yellow);

        WaveManager.Instance.enemyUnitPool.AddRange(new[] { warrior, archer, mage, healer });
        Debug.Log($"Created {WaveManager.Instance.enemyUnitPool.Count} test units.");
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
    /// Restart the game/run. Stops combat, clears board, and resets all systems.
    /// </summary>
    public void RestartRun()
    {
        // Stop combat first (to cancel any active coroutines)
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.StopCombat();
        }

        // Clear the board
        if (BoardManager.Instance != null)
        {
            BoardManager.Instance.ClearBoard(destroyUnits: true);
        }

        // Start fresh run
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.StartRun();
        }
    }
}
