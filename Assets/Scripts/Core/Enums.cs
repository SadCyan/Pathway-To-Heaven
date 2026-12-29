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

    /// <summary>
    /// Types of spaces on the board track.
    /// </summary>
    public enum SpaceType
    {
        Start,          // Starting point
        Battle,         // Combat encounter
        Shop,           // Buy items/units
        Rest,           // Heal/recover
        RandomEvent,    // Random good/bad event
        BossBattle,     // Boss fight
        Treasure,       // Find gold/items
        Trap            // Harmful effect
    }

    public enum UnitType
    {
        Hero,     // Player's main character
        Warrior,  // Tanky frontline
        Archer,   // Ranged attacker
        Mage,     // Magic damage
        Boss      // Boss enemy
    }

    public enum TargetType
    {
        Nearest,
        Random,
        Frontline,
        Backline,
        Self,
        AllyNearest
    }

    public enum AbilityType
    {
        BasicAttack,
        Special,
        Passive
    }

    /// <summary>
    /// Game phases for the board game flow.
    /// </summary>
    public enum GamePhase
    {
        Idle,              // Title/menu
        RollDice,          // Player rolls dice
        Moving,            // Player moving along track
        OnSpace,           // Event happening on landed space
        Combat,            // Turn-based battle
        Shop,              // Shop interaction
        Event,             // Random event dialogue
        GameOver           // Win or lose
    }
}
