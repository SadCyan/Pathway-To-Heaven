using UnityEngine;

/// <summary>
/// Represents a single ability that a unit can perform.
/// </summary>
[System.Serializable]
public class Ability
{
    public string name;
    public Enums.AbilityType type;
    public Enums.TargetType targetType;
    public float damageMultiplier = 1f;
    public bool isHeal = false;
    public float healMultiplier = 1f;
    public int cooldownTurns = 0;
    public bool isAoE = false;

    public Ability(string name, Enums.AbilityType type, Enums.TargetType targetType, float damageMultiplier = 1f)
    {
        this.name = name;
        this.type = type;
        this.targetType = targetType;
        this.damageMultiplier = damageMultiplier;
    }

    public static Ability CreateBasicAttack(UnitData data)
    {
        return new Ability("Attack", Enums.AbilityType.BasicAttack, data.targetType, 1f);
    }

    public static Ability CreateSpecialAbility(UnitData data)
    {
        return new Ability(
            data.abilityName,
            Enums.AbilityType.Special,
            data.targetType,
            data.specialMultiplier
        ) { cooldownTurns = data.stats.abilityCooldown };
    }
}
