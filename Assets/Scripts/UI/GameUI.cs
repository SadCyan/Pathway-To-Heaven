using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main game UI controller. Displays wave info, gold, unit stats, and combat log.
/// Assumes a Canvas hierarchy with named children.
/// </summary>
public class GameUI : MonoBehaviour
{
    [Header("Wave Info")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI killsText;

    [Header("Gold")]
    public TextMeshProUGUI goldText;

    [Header("Combat Log")]
    public TextMeshProUGUI combatLogText;
    public int maxLogLines = 50;

    [Header("Round Display")]
    public TextMeshProUGUI roundText;

    [Header("Restart Button")]
    public Button restartButton;

    private void Start()
    {
        // Subscribe to events
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveChanged += UpdateWave;
            WaveManager.Instance.OnGoldChanged += UpdateGold;
            WaveManager.Instance.OnKillsChanged += UpdateKills;
            WaveManager.Instance.OnRunStarted += OnRunStarted;
        }

        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.OnRoundStarted += UpdateRound;
            TurnManager.Instance.OnCombatLogUpdated += UpdateCombatLog;
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        UpdateInitialUI();
    }

    private void OnDestroy()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveChanged -= UpdateWave;
            WaveManager.Instance.OnGoldChanged -= UpdateGold;
            WaveManager.Instance.OnKillsChanged -= UpdateKills;
            WaveManager.Instance.OnRunStarted -= OnRunStarted;
        }

        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.OnRoundStarted -= UpdateRound;
            TurnManager.Instance.OnCombatLogUpdated -= UpdateCombatLog;
        }
    }

    private void UpdateInitialUI()
    {
        UpdateWave(WaveManager.Instance?.GetCurrentWave() ?? 0);
        UpdateGold(WaveManager.Instance?.GetGold() ?? 0);
        UpdateKills(WaveManager.Instance?.GetTotalKills() ?? 0);
    }

    public void UpdateWave(int wave)
    {
        if (waveText != null) waveText.text = $"Wave {wave}";
    }

    public void UpdateGold(int gold)
    {
        if (goldText != null) goldText.text = $"💰 {gold}";
    }

    public void UpdateKills(int kills)
    {
        if (killsText != null) killsText.text = $"⚔️ {kills}";
    }

    public void UpdateRound(int round)
    {
        if (roundText != null) roundText.text = $"Round {round}";
    }

    public void UpdateCombatLog(string[] lines)
    {
        if (combatLogText == null) return;

        // Keep only last N lines
        var recentLines = new List<string>();
        int start = Mathf.Max(0, lines.Length - maxLogLines);
        for (int i = start; i < lines.Length; i++)
        {
            if (!string.IsNullOrEmpty(lines[i]))
            {
                recentLines.Add(lines[i]);
            }
        }

        combatLogText.text = string.Join("\n", recentLines);
    }

    private void OnRunStarted()
    {
        if (combatLogText != null) combatLogText.text = "New run started!\n";
    }

    private void OnRestartClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartRun();
        }
    }
}
