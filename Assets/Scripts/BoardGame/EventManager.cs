using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles events that occur when the player lands on different spaces.
/// </summary>
public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Handle the event for the space the player landed on.
    /// </summary>
    public void HandleSpaceEvent(Space space)
    {
        if (space == null) return;

        Debug.Log("[EventManager] Handling space event: " + space.data.type);

        switch (space.data.type)
        {
            case Enums.SpaceType.Start:
                HandleStartSpace();
                break;
            case Enums.SpaceType.Battle:
                HandleBattleSpace(space);
                break;
            case Enums.SpaceType.Shop:
                HandleShopSpace(space);
                break;
            case Enums.SpaceType.Rest:
                HandleRestSpace();
                break;
            case Enums.SpaceType.RandomEvent:
                HandleRandomEvent();
                break;
            case Enums.SpaceType.BossBattle:
                HandleBossBattle(space);
                break;
            case Enums.SpaceType.Treasure:
                HandleTreasureSpace(space);
                break;
            case Enums.SpaceType.Trap:
                HandleTrapSpace(space);
                break;
        }
    }

    private void HandleStartSpace()
    {
        Debug.Log("[EventManager] Start space - rest and recover");
        PlayerCharacter.Instance?.Heal(50);
        PlayerCharacter.Instance?.AddGold(20);
        GameUI.Instance?.AddCombatLog("You rested at the Start. +50 HP, +20 Gold");
        EndEvent();
    }

    private void HandleBattleSpace(Space space)
    {
        Debug.Log("[EventManager] Battle space! Difficulty: " + space.data.battleDifficulty);
        GameUI.Instance?.AddCombatLog("Encountered enemies! (Difficulty " + space.data.battleDifficulty + ")");

        // Start combat with generated enemies
        BattleArena.Instance?.StartBattle(
            GenerateBattleEnemies(space.data.battleDifficulty),
            space.data.battleDifficulty,
            OnBattleComplete
        );
    }

    private void HandleShopSpace(Space space)
    {
        Debug.Log("[EventManager] Shop space!");
        GameUI.Instance?.AddCombatLog("You found a shop!");
        GameManager.Instance?.SetPhase(Enums.GamePhase.Shop);
        GameUI.Instance?.ShowMessage("Shop - Rest and recover HP for 30 gold?");
        // For POC: simple auto-heal option
        EndEvent();
    }

    private void HandleRestSpace()
    {
        int healAmount = (int)(PlayerCharacter.Instance.maxHp * 0.5f);
        PlayerCharacter.Instance?.Heal(healAmount);
        GameUI.Instance?.AddCombatLog("You rested and recovered " + healAmount + " HP.");
        EndEvent();
    }

    private void HandleRandomEvent()
    {
        int roll = Random.Range(1, 4);
        switch (roll)
        {
            case 1:
                PlayerCharacter.Instance?.AddGold(50);
                GameUI.Instance?.AddCombatLog("You found a chest! +50 Gold");
                break;
            case 2:
                PlayerCharacter.Instance?.Heal(30);
                GameUI.Instance?.AddCombatLog("A friendly healer restored your health. +30 HP");
                break;
            case 3:
                int dmg = Random.Range(10, 25);
                PlayerCharacter.Instance?.TakeDamage(dmg);
                GameUI.Instance?.AddCombatLog("Ambush! You took " + dmg + " damage.");
                break;
        }
        EndEvent();
    }

    private void HandleBossBattle(Space space)
    {
        Debug.Log("[EventManager] BOSS BATTLE!");
        GameUI.Instance?.AddCombatLog("⚠ BOSS APPROACHES! ⚠");

        BattleArena.Instance?.StartBattle(
            GenerateBossEnemies(),
            10,
            (won) =>
            {
                if (won)
                {
                    GameUI.Instance?.AddCombatLog("Victory! You defeated the boss!");
                    GameManager.Instance?.EndGame(true);
                }
                else
                {
                    GameManager.Instance?.EndGame(false);
                }
            }
        );
    }

    private void HandleTreasureSpace(Space space)
    {
        int gold = space.data.treasureGold;
        PlayerCharacter.Instance?.AddGold(gold);
        GameUI.Instance?.AddCombatLog("Treasure found! +" + gold + " Gold");
        EndEvent();
    }

    private void HandleTrapSpace(Space space)
    {
        int damage = space.data.trapDamage;
        PlayerCharacter.Instance?.TakeDamage(damage);
        GameUI.Instance?.AddCombatLog("You fell into a trap! -" + damage + " HP");
        EndEvent();
    }

    /// <summary>
    /// Generate enemies for a battle space based on difficulty.
    /// </summary>
    private List<UnitData> GenerateBattleEnemies(int difficulty)
    {
        int enemyCount = 1 + Mathf.Min(difficulty / 2, 3);
        List<UnitData> enemies = new List<UnitData>();

        for (int i = 0; i < enemyCount; i++)
        {
            int roll = Random.Range(1, 10);
            string enemyType;
            if (roll <= 4)
                enemyType = "Warrior";
            else if (roll <= 7)
                enemyType = "Archer";
            else
                enemyType = "Mage";

            UnitData data = GameManager.Instance?.GetEnemyUnitData(enemyType);
            if (data != null)
            {
                // Scale stats by difficulty
                data = CreateScaledUnitData(data, difficulty);
                enemies.Add(data);
            }
        }

        Debug.Log("[EventManager] Generated " + enemies.Count + " enemies for difficulty " + difficulty);
        return enemies;
    }

    private List<UnitData> GenerateBossEnemies()
    {
        List<UnitData> enemies = new List<UnitData>();

        // Boss
        UnitData boss = GameManager.Instance?.GetEnemyUnitData("Boss");
        if (boss != null)
        {
            enemies.Add(CreateScaledUnitData(boss, 10));
        }

        // Minions
        for (int i = 0; i < 2; i++)
        {
            UnitData minion = GameManager.Instance?.GetEnemyUnitData("Warrior");
            if (minion != null)
            {
                enemies.Add(CreateScaledUnitData(minion, 6));
            }
        }

        return enemies;
    }

    private UnitData CreateScaledUnitData(UnitData original, int difficulty)
    {
        float scale = 1f + (difficulty - 1) * 0.2f;
        UnitData scaled = ScriptableObject.CreateInstance<UnitData>();
        scaled.unitName = original.unitName;
        scaled.unitType = original.unitType;
        scaled.stats = new UnitStats(
            (int)(original.stats.maxHp * scale),
            (int)(original.stats.attack * scale),
            (int)(original.stats.defense * scale),
            original.stats.speed,
            original.stats.range,
            original.stats.abilityCooldown
        );
        scaled.targetType = original.targetType;
        scaled.specialMultiplier = original.specialMultiplier;
        return scaled;
    }

    /// <summary>
    /// Callback when a battle completes.
    /// </summary>
    private void OnBattleComplete(bool won)
    {
        if (won)
        {
            int goldReward = Random.Range(30, 80);
            PlayerCharacter.Instance?.AddGold(goldReward);
            GameUI.Instance?.AddCombatLog("Victory! +" + goldReward + " Gold");
        }
        else
        {
            GameUI.Instance?.AddCombatLog("Defeat...");
            // Don't end game immediately - player takes damage but continues
            PlayerCharacter.Instance?.TakeDamage((int)(PlayerCharacter.Instance.maxHp * 0.3f));
            GameUI.Instance?.AddCombatLog("You escaped with heavy wounds. -30% HP");
        }
        EndEvent();
    }

    /// <summary>
    /// End the current event and return to normal gameplay.
    /// </summary>
    private void EndEvent()
    {
        GameManager.Instance?.SetPhase(Enums.GamePhase.RollDice);
        DiceRoller.Instance?.SetRollButtonEnabled(PlayerCharacter.Instance?.IsAlive() == true);
        GameUI.Instance?.HideMessage();
    }
}
