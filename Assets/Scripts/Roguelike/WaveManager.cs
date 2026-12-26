using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages roguelike wave progression. Scales difficulty, spawns enemies,
/// tracks run state.
/// </summary>
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Wave Settings")]
    public int startingPlayerUnits = 3;
    public int unitsPerWave = 1;          // New units added per wave (simplified progression)
    public float difficultyScale = 1.15f; // Enemy stats scale per wave

    [Header("Enemy Unit Pool")]
    public List<UnitData> enemyUnitPool = new List<UnitData>();

    // Run state
    private int currentWave = 0;
    private int playerGold = 50;
    private int totalKills = 0;
    private bool isRunActive = false;

    public event System.Action<int> OnWaveChanged;
    public event System.Action<int> OnGoldChanged;
    public event System.Action<int> OnKillsChanged;
    public event System.Action OnRunStarted;
    public event System.Action<bool> OnRunEnded; // true = won, false = lost

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartRun();
    }

    /// <summary>
    /// Start a new roguelike run.
    /// </summary>
    public void StartRun()
    {
        isRunActive = true;
        currentWave = 0;
        playerGold = 50;
        totalKills = 0;

        BoardManager.Instance?.ClearBoard(destroyUnits: true);

        // Spawn initial player units
        SpawnInitialPlayerUnits();

        OnRunStarted?.Invoke();
        StartNextWave();
    }

    /// <summary>
    /// Spawn the player's starting units.
    /// </summary>
    private void SpawnInitialPlayerUnits()
    {
        for (int i = 0; i < startingPlayerUnits; i++)
        {
            SpawnRandomPlayerUnit();
        }
    }

    /// <summary>
    /// Start the next wave of enemies.
    /// </summary>
    public void StartNextWave()
    {
        if (!isRunActive) return;

        currentWave++;
        OnWaveChanged?.Invoke(currentWave);

        Debug.Log($"=== Wave {currentWave} ===");

        // Clear dead units from previous wave
        ClearDeadUnits();

        // Spawn enemies for this wave
        SpawnWaveEnemies();

        // Start combat
        StartCoroutine(StartCombatAfterDelay(1.0f));
    }

    /// <summary>
    /// Spawn enemies for the current wave.
    /// </summary>
    private void SpawnWaveEnemies()
    {
        // Simple scaling: more enemies per wave
        int enemyCount = Mathf.Min(2 + currentWave, 8);
        float scale = Mathf.Pow(difficultyScale, currentWave - 1);

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemyUnit(scale);
        }
    }

    private void SpawnEnemyUnit(float difficultyScale)
    {
        if (enemyUnitPool == null || enemyUnitPool.Count == 0)
        {
            Debug.LogWarning("No enemy unit pool configured!");
            return;
        }

        // Choose random unit type, weighted toward earlier types
        UnitData data = enemyUnitPool[Random.Range(0, enemyUnitPool.Count)];

        // Scale level based on difficulty
        int level = 1 + (int)(Mathf.Log10(difficultyScale + 1) * 2);

        BoardManager.Instance?.SpawnUnit(data, Enums.Team.Enemy, level);
    }

    /// <summary>
    /// Spawn a random player unit (for progression/rewards).
    /// </summary>
    public void SpawnRandomPlayerUnit()
    {
        if (enemyUnitPool == null || enemyUnitPool.Count == 0)
        {
            Debug.LogWarning("No unit pool configured!");
            return;
        }

        UnitData data = enemyUnitPool[Random.Range(0, enemyUnitPool.Count)];
        int level = 1 + (currentWave / 3); // Units scale with wave progress

        BoardManager.Instance?.SpawnUnit(data, Enums.Team.Player, level);
    }

    /// <summary>
    /// Handle combat end result.
    /// </summary>
    public void OnCombatEnded(Enums.Team winner)
    {
        if (!isRunActive) return;

        totalKills += CountDeadEnemies();

        if (winner == Enums.Team.Player)
        {
            // Wave cleared! Give rewards and start next wave after delay.
            OnKillsChanged?.Invoke(totalKills);

            int goldReward = 10 + currentWave * 5;
            AddGold(goldReward);

            Debug.Log($"Wave {currentWave} cleared! +{goldReward} gold");

            // Auto-start next wave after delay
            Invoke(nameof(ScheduleNextWave), 2.0f);
        }
        else
        {
            // Player lost all units - run over
            EndRun(false);
        }
    }

    private void ScheduleNextWave()
    {
        if (isRunActive)
        {
            StartNextWave();
        }
    }

    /// <summary>
    /// Count dead enemy units.
    /// </summary>
    private int CountDeadEnemies()
    {
        int count = 0;
        var units = TurnManager.Instance?.GetActiveUnits() ?? new List<Unit>();
        foreach (var u in units)
        {
            if (u.team == Enums.Team.Enemy && !u.IsAlive()) count++;
        }
        return count;
    }

    /// <summary>
    /// Clear dead units from the board.
    /// </summary>
    private void ClearDeadUnits()
    {
        var units = TurnManager.Instance?.GetActiveUnits() ?? new List<Unit>();
        foreach (var unit in units)
        {
            if (!unit.IsAlive())
            {
                TurnManager.Instance?.UnregisterUnit(unit);
                BoardManager.Instance?.RemoveUnit(unit);
                Destroy(unit.gameObject);
            }
        }
    }

    /// <summary>
    /// Add gold to player's stash.
    /// </summary>
    public void AddGold(int amount)
    {
        playerGold += amount;
        OnGoldChanged?.Invoke(playerGold);
    }

    /// <summary>
    /// Spend gold. Returns true if successful.
    /// </summary>
    public bool SpendGold(int amount)
    {
        if (playerGold >= amount)
        {
            playerGold -= amount;
            OnGoldChanged?.Invoke(playerGold);
            return true;
        }
        return false;
    }

    public int GetGold() => playerGold;
    public int GetCurrentWave() => currentWave;
    public int GetTotalKills() => totalKills;

    /// <summary>
    /// End the current run.
    /// </summary>
    private void EndRun(bool playerWon)
    {
        isRunActive = false;
        Debug.Log($"Run ended! Waves cleared: {currentWave}, Kills: {totalKills}");
        OnRunEnded?.Invoke(playerWon);
    }

    private IEnumerator StartCombatAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (isRunActive)
        {
            TurnManager.Instance?.StartCombat();
        }
    }
}
