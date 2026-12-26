# 2D Turn-Based Roguelike Auto-Battler

A mobile-friendly auto-battler game built in Unity 6.0 with a roguelike progression loop.

## Game Concept

- **Auto-Battler**: Units automatically fight each turn—you watch, don't tap
- **Turn-Based**: Speed determines action order within each round
- **Roguelike**: Waves get harder, you collect gold and units, permadeath on loss
- **Mobile-First**: Simple UI, tap-free combat, portrait-friendly

## Quick Start

The default `SampleScene` already has a camera and light. Just add one component:

1. **Open SampleScene** (`Assets/Scenes/SampleScene.unity`)
2. **Create an empty GameObject** (Right-click hierarchy → Create Empty)
3. **Add the `SceneSetup` component** (Scripts → SceneSetup)
4. **Press Play!**

That's it. `SceneSetup` automatically:
- Creates the `GameManager` (which initializes all other systems)
- Creates a Canvas with UI (wave counter, gold display, combat log)
- Spawns 3 player units and starts the first wave of enemies

You should see colored squares (your units) on the left, enemy squares on the right, and combat resolving automatically with a scrolling combat log.

**UI layout**: Top bar shows wave, kills, and gold. Center shows current round. Bottom shows combat log. Bottom-right has a Restart button to start a new run.

## Project Structure

```
Assets/Scripts/
├── SceneSetup.cs              # Auto-configures a new scene
├── Core/
│   ├── Enums.cs               # Shared enums (Team, UnitType, TargetType, etc.)
│   ├── UnitStats.cs           # Serializable unit stat definitions
│   ├── UnitData.cs            # ScriptableObject blueprint for unit types
│   ├── GameManager.cs         # Central coordinator, initializes systems
│   ├── TurnManager.cs         # Turn-based combat logic (singleton)
│   ├── BoardManager.cs        # Grid board, unit placement (singleton)
│   └── GridInfo.cs            # Marker component for board cells
├── Combat/
│   ├── Unit.cs                # Core unit component: stats, actions, targeting
│   └── Ability.cs             # Ability definitions
├── Roguelike/
│   └── WaveManager.cs         # Wave progression, scaling, run state (singleton)
└── UI/
    ├── GameUI.cs              # Main HUD controller
    └── UnitHPBar.cs           # HP bar above each unit
```

## Core Systems

### Unit System (`Unit.cs`)

Each unit has:
- **Stats**: HP, Attack, Defense, Speed, Range
- **Targeting**: Nearest, Random, Frontline (tankiest), Backline (weakest)
- **Abilities**: Basic attack + special ability with cooldown
- **Auto-action**: Each turn, unit picks target and attacks automatically

Unit action logic:
1. Select target based on unit's targeting preference
2. Use special ability if off-cooldown and could kill target; otherwise basic attack
3. Skip if target out of range

### Turn System (`TurnManager.cs`)

Combat flow:
1. **Round starts**: All units reset, cooldowns tick down
2. **Action order**: Units sorted by speed (with small randomization for ties)
3. **Execute actions**: Each unit acts in order with configurable delay
4. **Round ends**: When all units have acted
5. **Combat ends**: When one team is eliminated

### Board System (`BoardManager.cs`)

- Grid layout: 5 columns × 3 rows
- Row 0: Player side, Row 1: Middle zone, Row 2: Enemy side
- Handles unit placement, collision detection, world-to-grid conversion

### Roguelike Loop (`WaveManager.cs`)

Run progression:
1. Start with 3 player units
2. Each wave spawns more/stronger enemies
3. Clear wave → earn gold
4. Gold can be spent on new units/upgrades (future)
5. Lose all units → run over

Enemy scaling:
- More enemies per wave
- Stats increase by ~15% per wave
- Unit levels increase with wave progress

## Default Unit Types

Created automatically by GameManager for testing:

| Unit | HP | ATK | DEF | SPD | RNG | Role | Targeting |
|------|-----|-----|-----|-----|-----|------|-----------|
| Warrior | 150 | 12 | 5 | 4 | 1 | Tank | Frontline |
| Archer | 80 | 18 | 2 | 7 | 2 | DPS | Backline |
| Mage | 70 | 25 | 1 | 5 | 2 | Burst | Nearest |
| Healer | 90 | 8 | 3 | 6 | 1 | Support | Random |

## Architecture Notes

- **Singleton pattern** used for core managers (GameManager, TurnManager, BoardManager, WaveManager) for easy access
- **Event-driven UI**: Managers raise events, UI subscribes and updates
- **Data-driven unit design**: `UnitData` ScriptableObjects make unit balancing easy
- **Extensible targeting**: Add new targeting strategies by extending `TargetType` enum
- **No hard dependencies** on specific scenes or prefabs

## Next Steps / Ideas to Implement

### Immediate (core polish)
- [x] Restart button between runs
- [ ] Shop system: spend gold between waves
- [ ] Unit merging/leveling (combine 3 same units → level up)
- [ ] Better unit sprites (use simple geometric shapes or free assets)
- [ ] Sound effects and background music
- [ ] Death screen with run stats

### Gameplay depth
- [ ] More abilities: AoE, shields, taunt, poison
- [ ] Buff/debuff system (e.g., "Slowed" = -2 speed for 2 turns)
- [ ] Synergy bonuses (3+ Archers = +20% attack)
- [ ] Terrain effects (e.g., center row gives defense bonus)
- [ ] Boss waves with unique mechanics

### UI/UX
- [ ] Unit card preview showing stats
- [ ] Drag-and-drop unit placement
- [ ] Combat speed slider (1x, 2x, 5x)
- [ ] Visual attack lines/projectiles
- [ ] Mobile touch controls optimization

### Technical
- [ ] Object pooling for units
- [ ] Save/load system for best scores
- [ ] UnitData stored as actual ScriptableObject assets
- [ ] Input system migration (if needed for touch)
- [ ] Performance profiling on target mobile devices

## Known Limitations (POC)

- Units are simple colored squares (no custom sprites)
- No shop or progression choices yet (gold accumulates but isn't spendable)
- Combat is fully automatic with no player input during turns
- UI is basic and auto-generated
- No animations or visual flair

## Dependencies

- Unity 6.0+
- TextMeshPro (included by default)
- UI package (included by default)
- No external packages required

## License

Your project—do with it what you want!
