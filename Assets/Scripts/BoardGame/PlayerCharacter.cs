using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The player's single character on the board.
/// This character moves around the track and engages in battles.
/// </summary>
public class PlayerCharacter : MonoBehaviour
{
    public static PlayerCharacter Instance { get; private set; }

    [Header("Character Settings")]
    public string name = "Hero";
    public UnitData unitData;

    [Header("Stats")]
    public int currentHp;
    public int maxHp;
    public int attack;
    public int defense;
    public int speed;
    public int gold = 100; // Starting gold

    [Header("Combat")]
    public List<Unit> party = new List<Unit>(); // Units acquired for battles

    private Unit combatUnit; // The player's unit in battle
    private SpriteRenderer spriteRenderer;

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
    /// Initialize the player character.
    /// </summary>
    public void Initialize()
    {
        Debug.Log("[PlayerCharacter] Initializing " + name);

        if (unitData == null)
        {
            // Create default hero stats
            unitData = ScriptableObject.CreateInstance<UnitData>();
            unitData.unitName = "Hero";
            unitData.unitType = Enums.UnitType.Hero;
            unitData.stats = new UnitStats(150, 20, 5, 8, 1, 3);
            unitData.specialMultiplier = 2.5f;
            unitData.targetType = Enums.TargetType.Nearest;
        }

        maxHp = unitData.stats.maxHp;
        currentHp = maxHp;
        attack = unitData.stats.attack;
        defense = unitData.stats.defense;
        speed = unitData.stats.speed;

        // Create combat unit for battles
        combatUnit = CreateCombatUnit();

        // Create visual sprite
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.color = Color.blue;
        spriteRenderer.sortingOrder = 10;
    }

    private Unit CreateCombatUnit()
    {
        GameObject go = new GameObject("PlayerCombatUnit");
        go.SetActive(false); // Only active during combat
        DontDestroyOnLoad(go);

        Unit unit = go.AddComponent<Unit>();
        unit.Initialize(unitData, Enums.Team.Player, 1);
        return unit;
    }

    /// <summary>
    /// Get the player's combat unit for battles.
    /// </summary>
    public Unit GetCombatUnit()
    {
        return combatUnit;
    }

    /// <summary>
    /// Take damage to the player character.
    /// </summary>
    public void TakeDamage(int amount)
    {
        currentHp = Mathf.Max(0, currentHp - amount);
        Debug.Log("[PlayerCharacter] Took " + amount + " damage. HP: " + currentHp + "/" + maxHp);

        if (currentHp <= 0)
        {
            OnDefeated();
        }
    }

    /// <summary>
    /// Heal the player character.
    /// </summary>
    public void Heal(int amount)
    {
        currentHp = Mathf.Min(maxHp, currentHp + amount);
        Debug.Log("[PlayerCharacter] Healed " + amount + ". HP: " + currentHp + "/" + maxHp);
    }

    /// <summary>
    /// Check if player is alive.
    /// </summary>
    public bool IsAlive()
    {
        return currentHp > 0;
    }

    /// <summary>
    /// Get current HP as a percentage.
    /// </summary>
    public float GetHpPercentage()
    {
        return (float)currentHp / maxHp;
    }

    private void OnDefeated()
    {
        Debug.Log("[PlayerCharacter] Player defeated!");
        GameManager.Instance?.EndGame(false);
    }

    /// <summary>
    /// Position the player visual on a board space.
    /// </summary>
    public void MoveToSpace(Space space)
    {
        if (space == null) return;
        if (space.visualTransform == null)
        {
            Debug.LogError("[PlayerCharacter] Space visualTransform is null! Cannot move to space " + (space.index + 1));
            return;
        }

        // Position slightly above the space
        transform.position = space.visualTransform.position;
        transform.position += new Vector3(0, 0, 0.5f);
    }

    /// <summary>
    /// Add gold to the player.
    /// </summary>
    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log("[PlayerCharacter] Gold: " + gold);
        GameUI.Instance?.UpdateGold(gold);
    }

    /// <summary>
    /// Spend gold.
    /// </summary>
    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            GameUI.Instance?.UpdateGold(gold);
            return true;
        }
        Debug.Log("[PlayerCharacter] Not enough gold! Have " + gold + ", need " + amount);
        return false;
    }
}
