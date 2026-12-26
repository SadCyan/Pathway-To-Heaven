using UnityEngine;

/// <summary>
/// Blueprint/template for a unit type. Create one per unit archetype.
/// Place these in Resources/Units so they can be loaded at runtime.
/// </summary>
[CreateAssetMenu(fileName = "NewUnitData", menuName = "AutoBattler/Unit Data")]
public class UnitData : ScriptableObject
{
    [Header("Identity")]
    public string unitName = "Unit";
    public Enums.UnitType unitType;

    private void OnEnable()
    {
        // Ensure stats are initialized
        if (stats == null) stats = new UnitStats();
    }

    [Header("Stats")]
    public UnitStats stats;

    [Header("Ability")]
    public Enums.AbilityType abilityType = Enums.AbilityType.BasicAttack;
    public string abilityName = "Attack";
    public Enums.TargetType targetType = Enums.TargetType.Nearest;
    public float specialMultiplier = 2f;  // Special ability damage multiplier
    public float specialCooldownReduction = 1f;

    [Header("Appearance")]
    public Sprite sprite;
    public Color teamColor = Color.white;

    /// <summary>
    /// Create a runtime UnitStats copy with optional level scaling.
    /// </summary>
    public UnitStats GetStatsAtLevel(int level)
    {
        float scale = 1f + (level - 1) * 0.1f; // 10% stat increase per level
        return new UnitStats(
            (int)(stats.maxHp * scale),
            (int)(stats.attack * scale),
            (int)(stats.defense * scale),
            stats.speed,
            stats.range,
            stats.abilityCooldown
        );
    }
}
