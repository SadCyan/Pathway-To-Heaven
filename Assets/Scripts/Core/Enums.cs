using UnityEngine;

/// <summary>
/// Shared enums for the game.
/// </summary>
public static class Enums
{
    public enum Team
    {
        Player,
        Enemy,
        Neutral
    }

    public enum UnitType
    {
        Warrior,  // Tanky frontline
        Archer,   // Ranged attacker
        Mage,     // Area damage
        Healer    // Support/healing
    }

    public enum TargetType
    {
        Nearest,      // Closest enemy
        Random,       // Random enemy
        Frontline,    // Enemy with most HP
        Backline,     // Enemy with least HP
        Self,         // Target self (for healing/buffs)
        AllyNearest   // Nearest ally (for AoE buffs)
    }

    public enum AbilityType
    {
        BasicAttack,
        Special,
        Passive
    }

    public enum GamePhase
    {
        Idle,           // Between waves
        TeamSetup,      // Player places units on board
        Combat,         // Active turn-based combat
        WaveComplete,   // Between-wave rewards
        GameOver
    }
}
