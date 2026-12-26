using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Manages turn-based combat flow. Handles unit ordering, turn execution,
/// and combat resolution. Single instance per scene.
/// </summary>
public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("Settings")]
    public float actionDelay = 0.8f;      // Delay between unit actions
    public float turnDelay = 1.0f;        // Delay between turns
    public bool autoPlay = true;          // Auto-resolve turns without input

    // Combat state
    private List<Unit> activeUnits = new List<Unit>();
    private int currentRound = 0;
    private bool isCombatActive = false;
    private bool isTurnInProgress = false;

    private StringBuilder combatLog = new StringBuilder();

    public event System.Action<int> OnRoundStarted;
    public event System.Action<Unit> OnUnitActed;
    public event System.Action<Unit> OnUnitDied;
    public event System.Action<string[]> OnCombatLogUpdated;
    public event System.Action<Enums.Team> OnCombatEnded;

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
        }
    }

    /// <summary>
    /// Start combat with all units on the board.
    /// </summary>
    public void StartCombat()
    {
        activeUnits = FindUnitsOnBoard();
        if (activeUnits.Count == 0)
        {
            Debug.LogWarning("No units found on board!");
            return;
        }

        isCombatActive = true;
        currentRound = 0;
        combatLog.Clear();
        LogMessage("=== COMBAT STARTED ===");
        LogMessage($"Total units: {activeUnits.Count}");

        StartNextRound();
    }

    /// <summary>
    /// Start a new round (each unit acts once).
    /// </summary>
    private void StartNextRound()
    {
        currentRound++;
        isTurnInProgress = true;

        // Reset all unit states
        foreach (var unit in activeUnits)
        {
            if (unit.IsAlive()) unit.OnTurnStart();
        }

        OnRoundStarted?.Invoke(currentRound);
        LogMessage($"--- Round {currentRound} ---");

        // Sort units by speed (descending), with some randomness for ties
        var actionOrder = GetActionOrder();

        if (actionOrder.Count == 0)
        {
            EndCombat();
            return;
        }

        // Queue up actions
        StartCoroutine(ExecuteActionQueue(actionOrder));
    }

    /// <summary>
    /// Determine the order in which units will act this round.
    /// </summary>
    private List<Unit> GetActionOrder()
    {
        var aliveUnits = activeUnits.Where(u => u.CanAct()).ToList();
        return aliveUnits.OrderByDescending(u => u.GetSpeed() + Random.Range(-1, 2)).ToList();
    }

    /// <summary>
    /// Execute actions in the determined order.
    /// </summary>
    private IEnumerator ExecuteActionQueue(List<Unit> order)
    {
        foreach (var unit in order)
        {
            if (!isCombatActive) yield break;
            if (!unit.IsAlive() || !unit.CanAct()) continue;

            // Small delay for pacing
            yield return new WaitForSeconds(actionDelay);

            // Check if round should end early
            if (!CheckRoundCompletion())
            {
                yield break;
            }

            // Unit takes action
            unit.TakeAction(activeUnits, ref combatLog);
            OnUnitActed?.Invoke(unit);

            // Remove dead units from active list
            activeUnits.RemoveAll(u => !u.IsAlive());

            // Check for combat end
            if (CheckCombatEnd())
            {
                yield break;
            }

            // Check if round is complete
            if (IsRoundComplete())
            {
                yield return new WaitForSeconds(turnDelay);
                LogMessage($"Round {currentRound} complete. {activeUnits.Count(u => u.IsAlive())} units remain.");
                NotifyCombatLog();

                if (!isCombatActive) yield break;
                StartNextRound();
                yield break; // StartNextRound handles its own coroutine
            }
        }
    }

    /// <summary>
    /// Check if the current round is complete.
    /// </summary>
    private bool IsRoundComplete()
    {
        return !activeUnits.Exists(u => u.CanAct());
    }

    /// <summary>
    /// Check if combat should end (one team eliminated).
    /// </summary>
    private bool CheckCombatEnd()
    {
        var playerUnits = activeUnits.Where(u => u.team == Enums.Team.Player && u.IsAlive()).ToList();
        var enemyUnits = activeUnits.Where(u => u.team == Enums.Team.Enemy && u.IsAlive()).ToList();

        if (playerUnits.Count == 0 && enemyUnits.Count > 0)
        {
            LogMessage("=== ENEMIES WIN ===");
            EndCombat(Enums.Team.Enemy);
            return true;
        }

        if (enemyUnits.Count == 0 && playerUnits.Count > 0)
        {
            LogMessage("=== PLAYER WINS ===");
            EndCombat(Enums.Team.Player);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if we should abort the round.
    /// </summary>
    private bool CheckRoundCompletion()
    {
        return isCombatActive;
    }

    /// <summary>
    /// End combat and notify listeners.
    /// </summary>
    private void EndCombat(Enums.Team winner = Enums.Team.Neutral)
    {
        isCombatActive = false;
        isTurnInProgress = false;
        NotifyCombatLog();
        OnCombatEnded?.Invoke(winner);
    }

    /// <summary>
    /// Register a unit for combat. Call when spawning units.
    /// </summary>
    public void RegisterUnit(Unit unit)
    {
        if (!activeUnits.Contains(unit))
        {
            activeUnits.Add(unit);
        }
        unit.OnUnitDied += OnUnitDiedInternal;
    }

    /// <summary>
    /// Unregister a unit from combat.
    /// </summary>
    public void UnregisterUnit(Unit unit)
    {
        activeUnits.Remove(unit);
        unit.OnUnitDied -= OnUnitDiedInternal;
    }

    private void OnUnitDiedInternal(Unit unit)
    {
        OnUnitDied?.Invoke(unit);
    }

    /// <summary>
    /// Find all units on the board.
    /// </summary>
    private List<Unit> FindUnitsOnBoard()
    {
        return FindObjectsOfType<Unit>().ToList();
    }

    /// <summary>
    /// Add a message to the combat log.
    /// </summary>
    public void LogMessage(string message)
    {
        combatLog.AppendLine(message);
        NotifyCombatLog();
    }

    private void NotifyCombatLog()
    {
        var lines = combatLog.ToString().Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
        OnCombatLogUpdated?.Invoke(lines);
    }

    /// <summary>
    /// Check if combat is currently active.
    /// </summary>
    public bool IsCombatActive() => isCombatActive;

    public int GetCurrentRound() => currentRound;

    /// <summary>
    /// Get all currently active units.
    /// </summary>
    public List<Unit> GetActiveUnits() => activeUnits;

    /// <summary>
    /// Stop combat and reset state. Called when restarting a run.
    /// Stops any running coroutines and clears all combat state.
    /// </summary>
    public void StopCombat()
    {
        StopAllCoroutines();
        ClearCombat();
    }

    /// <summary>
    /// Clear all units and reset combat state.
    /// </summary>
    public void ClearCombat()
    {
        foreach (var unit in activeUnits)
        {
            unit.OnUnitDied -= OnUnitDiedInternal;
        }
        activeUnits.Clear();
        isCombatActive = false;
        isTurnInProgress = false;
        currentRound = 0;
        combatLog.Clear();
    }

}
