using UnityEngine;

/// <summary>
/// Serializable stats for a unit. Used both as base stats in UnitData and
/// for runtime stat modifications.
/// </summary>
[System.Serializable]
public class UnitStats
{
    public int maxHp;
    public int attack;
    public int defense;
    public int speed;       // Determines turn order within a round
    public int range;       // How far the unit can reach (1 = melee, 2+ = ranged)
    public int abilityCooldown; // Turns between special ability uses

    public UnitStats()
    {
        maxHp = 100;
        attack = 10;
        defense = 0;
        speed = 5;
        range = 1;
        abilityCooldown = 3;
    }

    public UnitStats(int maxHp, int attack, int defense, int speed, int range, int abilityCooldown)
    {
        this.maxHp = maxHp;
        this.attack = attack;
        this.defense = defense;
        this.speed = speed;
        this.range = range;
        this.abilityCooldown = abilityCooldown;
    }
}
